using IMCAPI.DB;
using IMCAPI.DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

public sealed class ArchiveRetention
{
    public const int DefaultDays = 30;

    private readonly ApplicationContext _context;
    private readonly AttachmentStorage _attachments;
    private readonly AuditLogWriter _audit;

    public ArchiveRetention(ApplicationContext context, AttachmentStorage attachments, AuditLogWriter audit)
    {
        _context = context;
        _attachments = attachments;
        _audit = audit;
    }

    public static int ResolveDays(int? requested, Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        if (requested is { } explicitDays) return explicitDays;
        if (int.TryParse(Environment.GetEnvironmentVariable("ARCHIVE_RETENTION_DAYS"), out var fromEnvironment)
            && fromEnvironment >= 0) return fromEnvironment;
        if (int.TryParse(configuration["Archive:Retention:Days"], out var fromConfiguration)
            && fromConfiguration >= 0) return fromConfiguration;
        return DefaultDays;
    }

    public async Task<PurgeResult> PurgeAsync(DateTime cutoffUtc, int ageDays, string actor,
        CancellationToken cancellationToken = default)
    {
        var expired = await _context.ItemArchives
            .Where(row => row.DeletedAtUtc < cutoffUtc)
            .ToListAsync(cancellationToken);
        if (expired.Count == 0) return new PurgeResult(0, 0, cutoffUtc, ageDays);

        var files = expired
            .SelectMany(row => ReadAttachmentPaths(row.AttachmentsJson))
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .ToArray();

        _context.ItemArchives.RemoveRange(expired);
        await _context.SaveChangesAsync(cancellationToken);
        _attachments.DeleteFromTrash(files);

        await _audit.WriteAsync(AuditActions.ArchivePurge, "ItemArchive", cutoffUtc.ToString("O"),
            cancellationToken: cancellationToken,
            afterJson: System.Text.Json.JsonSerializer.Serialize(new
            {
                organizationId = _context.CurrentTenantId, deleted = expired.Count, cutoffUtc, olderThanDays = ageDays,
                destroyedAttachments = files.Length, by = actor
            }));

        return new PurgeResult(expired.Count, files.Length, cutoffUtc, ageDays);
    }

    public sealed record PurgeResult(int Deleted, int DestroyedAttachments, DateTime CutoffUtc, int OlderThanDays);

    private static IEnumerable<string?> ReadAttachmentPaths(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) yield break;
        List<AttachmentSnapshot>? snapshot = null;
        try
        {
            snapshot = System.Text.Json.JsonSerializer.Deserialize<List<AttachmentSnapshot>>(json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (System.Text.Json.JsonException)
        {
        }

        foreach (var attachment in snapshot ?? new List<AttachmentSnapshot>())
            yield return attachment.FilePath;
    }

    private sealed record AttachmentSnapshot(string? FilePath);
}
