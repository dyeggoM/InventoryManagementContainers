using System.Data;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using IMCAPI.DB;
using IMCAPI.DB.Entities;
using IMCAPI.DB.Repositories;
using IMCAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;

namespace IMCAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ItemController : BaseController<Item>
{
    private readonly AttachmentStorage _attachments;
    private readonly ApplicationContext _context;
    private readonly ItemHierarchy _hierarchy;
    private readonly ItemAttributes _attributes;
    private readonly AuditLogWriter _audit;
    private readonly IConfiguration _configuration;
    private readonly ArchiveRetention _retention;
    private readonly ILogger<ItemController> _log;
    private readonly IOptions<JsonOptions> _json;
    private readonly IdempotencyStore _idempotency;

    public ItemController(IRepository<Item> repository, ILogger<BaseController<Item>> logger, AttachmentStorage attachments,
        ApplicationContext context, ItemHierarchy hierarchy, ItemAttributes attributes, AuditLogWriter audit,
        IConfiguration configuration, ArchiveRetention retention, ILogger<ItemController> log,
        IOptions<JsonOptions> json, IdempotencyStore idempotency)
        : base(repository, logger)
    {
        _attachments = attachments;
        _context = context;
        _hierarchy = hierarchy;
        _attributes = attributes;
        _audit = audit;
        _configuration = configuration;
        _retention = retention;
        _log = log;
        _json = json;
        _idempotency = idempotency;
    }

    [HttpPost]
    [Authorize(Policy = "RequiereEscritura")]
    public override async Task<IActionResult> Post(Item data) => await Idempotent(IdempotencyStore.ScopeItem,
        () => data.ParentId is null
            ? PostLocked(data)
            : WithHierarchyWriteLock(() => PostLocked(data)));

    private async Task<IActionResult> Idempotent(string scope, Func<Task<IActionResult>> action)
    {
        var key = _idempotency.CleanKey(Request.Headers["Idempotency-Key"].FirstOrDefault());
        if (key is { Length: > IdempotencyStore.MaxKeyLength }) return _idempotency.KeyTooLong();
        var userId = IdempotencyStore.UserIdOf(User);
        if (key is not null && await _idempotency.FindAsync(key, userId, scope) is
                { StatusCode: >= StatusCodes.Status200OK } stored)
            return _idempotency.Replay(stored);
        var (claim, early) = await _idempotency.ClaimAsync(key, userId, scope);
        if (early is not null) return early;
        IActionResult result;
        try
        {
            result = await action();
        }
        catch
        {
            if (claim is not null) await _idempotency.ReleaseAsync(claim);
            throw;
        }
        return await _idempotency.CompleteAsync(claim, result) ?? result;
    }

    private async Task<IActionResult> PostLocked(Item data)
    {
        if (data.ParentId is int parentId)
        {
            if (await _hierarchy.ValidatePlacementAsync(0, parentId) is
                    { Problem: not HierarchyProblem.None } verdict)
                return HierarchyRefusal(verdict);
        }

        if (await _attributes.NormalizeAsync(data) is { } attributeRefusal)
            return BadRequestAttributes(attributeRefusal);

        data.IsActive = true;
        if (data.Attachments is { Count: > 0 })
        {
            foreach (var attachment in data.Attachments)
            {
                var error = await _attachments.ApplyUploadAsync(attachment);
                if (error is not null) return BadRequest(error);
            }
        }

        return await base.Post(data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "RequiereEscritura")]
    public override async Task<IActionResult> Put(int id, Item data)
    {
        if (ExpectedUpdatedAtOf(Request.Query["expectedUpdatedAt"].FirstOrDefault(), out var expected) is { } refusal)
            return refusal;
        return await WithHierarchyWriteLock(() => PutLocked(id, data, expected));
    }

    private async Task<IActionResult> PutLocked(int id, Item data, DateTime? expected)
    {
        if (id != data.Id) return BadRequest();
        var existing = await _context.Items.ForOrganization(_context.CurrentTenantId).SingleOrDefaultAsync(item => item.Id == id);
        if (existing is null) return NotFound();
        if (await VersionConflictAsync(expected, existing) is { } stale) return stale;
        if (data.Attachments is { Count: > 0 })
            return BadRequest("Attachments cannot be added through item PUT; use /api/attachment.");
        data.IsActive = existing.IsActive;
        if (data.Attributes is null) data.Attributes = existing.Attributes;
        var childrenByParent = await _hierarchy.LoadChildrenByParent();
        var subtreeHeight = ItemHierarchy.GetSubtreeHeight(id, childrenByParent, new Dictionary<int, int>(), new HashSet<int>(), _hierarchy.MaxDepth);
        if (data.ParentId is int proposedParentId)
        {
            if (await _hierarchy.ValidatePlacementAsync(id, proposedParentId, subtreeHeight - 1) is
                    { Problem: not HierarchyProblem.None } verdict)
                return HierarchyRefusal(verdict);
        }
        else if (subtreeHeight > _hierarchy.MaxDepth)
        {
            return DepthExceeded(subtreeHeight);
        }

        if (await _attributes.NormalizeAsync(data) is { } attributeRefusal)
            return BadRequestAttributes(attributeRefusal);

        return await base.Put(id, data);
    }

    public sealed record MoveChildrenRequest(int[]? Ids);

    [HttpPost("{id:int}/children")]
    [Authorize(Policy = "RequiereEscritura")]
    public async Task<IActionResult> MoveChildren(int id, [FromBody] MoveChildrenRequest request, string? expectedUpdatedAt)
    {
        if (ExpectedUpdatedAtOf(expectedUpdatedAt, out var expected) is { } refusal) return refusal;
        return await WithHierarchyWriteLock(() => MoveChildrenLocked(id, request, expected));
    }

    private async Task<IActionResult> MoveChildrenLocked(int id, MoveChildrenRequest request, DateTime? expected)
    {
        var parent = await _context.Items.SingleOrDefaultAsync(item => item.Id == id);
        if (parent is null) return NotFound();
        if (await VersionConflictAsync(expected, parent) is { } stale) return stale;
        if (request.Ids is null || request.Ids.Length == 0)
            return InvalidHierarchy("Supply at least one child id.");

        var children = await _context.Items.Where(item => request.Ids.Contains(item.Id))
            .ToDictionaryAsync(item => item.Id);
        var childrenByParent = await _hierarchy.LoadChildrenByParent();
        var heights = new Dictionary<int, int>();
        var visited = new HashSet<int>();
        foreach (var childId in request.Ids)
        {
            if (childId == id || !visited.Add(childId) || !children.ContainsKey(childId))
                return InvalidHierarchy($"Child item {childId} does not exist, is repeated, or is the parent.");

            var analysis = await _hierarchy.AnalyzeParentChain(childId, id);
            var height = ItemHierarchy.GetSubtreeHeight(childId, childrenByParent, heights, new HashSet<int>(), _hierarchy.MaxDepth);
            var verdict = _hierarchy.Evaluate(analysis, height - 1, id);
            if (verdict.Problem is HierarchyProblem.ExistingCycle or HierarchyProblem.ProposedCycle
                or HierarchyProblem.DepthExceeded)
                return HierarchyRefusal(verdict, cycleMessage: _ => $"Child item {childId} would create a cycle.");
        }

        var reparented = request.Ids.Select(childId => new { id = childId, @from = children[childId].ParentId }).ToArray();
        foreach (var child in children.Values)
        {
            child.ParentId = id;
            child.UpdatedAt = DateTime.UtcNow;
        }
        await _context.SaveChangesAsync();
        return new JsonResult(new { moved = children.Count, reparented }, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.Never
        });
    }

    [HttpDelete("{id:int}/children/{childId:int}")]
    [Authorize(Policy = "RequiereEscritura")]
    public async Task<IActionResult> DetachChild(int id, int childId, string? expectedUpdatedAt)
    {
        if (ExpectedUpdatedAtOf(expectedUpdatedAt, out var expected) is { } refusal) return refusal;
        return await WithHierarchyWriteLock(() => DetachChildLocked(id, childId, expected));
    }

    private async Task<IActionResult> DetachChildLocked(int id, int childId, DateTime? expected)
    {
        var parent = await _context.Items.SingleOrDefaultAsync(item => item.Id == id);
        if (parent is null) return NotFound();
        if (await VersionConflictAsync(expected, parent) is { } stale) return stale;
        var child = await _context.Items.SingleOrDefaultAsync(item => item.Id == childId && item.ParentId == id);
        if (child is null) return NotFound();

        child.ParentId = null;
        child.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<IActionResult> WithHierarchyWriteLock(Func<Task<IActionResult>> action)
    {
        //
        var sqlite = _context.Database.GetDbConnection() as SqliteConnection;
        var previousConnectionTimeout = sqlite?.DefaultTimeout;
        if (sqlite is not null) sqlite.DefaultTimeout = HierarchyLockAttemptSeconds;
        var previousCommandTimeout = _context.Database.GetCommandTimeout();
        _context.Database.SetCommandTimeout(HierarchyCommandTimeoutSeconds);
        try
        {
            for (var attempt = 0; ; attempt++)
            {
                await _context.Database.OpenConnectionAsync();
                try
                {
                    await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                    var result = await action();
                    if (result is not ObjectResult { StatusCode: >= 500 })
                        await tx.CommitAsync();
                    return result;
                }
                catch (Exception ex) when (IsSqliteBusy(ex) && attempt < HierarchyLockAttempts - 1)
                {
                    _context.ChangeTracker.Clear();
                    await Task.Delay(HierarchyLockRetryDelayMilliseconds * (attempt + 1));
                }
                finally
                {
                    await _context.Database.CloseConnectionAsync();
                }
            }
        }
        finally
        {
            if (sqlite is not null && previousConnectionTimeout is int restore) sqlite.DefaultTimeout = restore;
            _context.Database.SetCommandTimeout(previousCommandTimeout);
        }
    }

    private const int HierarchyLockAttemptSeconds = 2;

    private const int HierarchyLockAttempts = 10;

    private const int HierarchyLockRetryDelayMilliseconds = 25;

    private const int HierarchyCommandTimeoutSeconds = 15;

    private static bool IsSqliteBusy(Exception ex) =>
        ex is SqliteException sqlite && sqlite.SqliteErrorCode is 5 or 6
        || ex.InnerException is not null && IsSqliteBusy(ex.InnerException);

    private IActionResult? ExpectedUpdatedAtOf(string? raw, out DateTime? expected)
    {
        expected = null;
        if (raw is null) return null;
        if (!DateTime.TryParse(raw, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
            return new BadRequestObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid expectedUpdatedAt",
                Detail = $"expectedUpdatedAt must be an ISO-8601 date time: '{raw}' does not parse as one."
            });
        expected = parsed;
        return null;
    }

    private async Task<IActionResult?> VersionConflictAsync(DateTime? expected, Item row)
    {
        if (expected is not { } wanted || row.UpdatedAt == wanted) return null;
        await _context.Items.ToListAsync();
        var current = new ItemDTO(row);
        ApplyAttachmentCount(current, await AttachmentCountsAsync());
        return StaleVersion(current);
    }

    private async Task<ItemDTO> ArchivedCurrentAsync(ItemArchive archive)
    {
        var children = (await _context.Items.ToListAsync())
            .Where(item => item.ParentId == archive.ItemId)
            .Select(item => new ItemDTO(item))
            .ToList();
        var counts = await AttachmentCountsAsync();
        foreach (var child in children)
        {
            ApplyAttachmentCount(child, counts);
        }
        var current = new ItemDTO(archive.ItemId, archive.Label, archive.Attributes,
            archive.ParentId, new List<Attachment>(), archive.UpdatedAt);
        current.Children = children;
        current.AttachmentCount = counts.TryGetValue(archive.ItemId, out var count) ? count : 0;
        return current;
    }

    private async Task<Dictionary<int, int>> AttachmentCountsAsync() =>
        await _context.Attachments.Where(x => x.IsActive)
            .GroupBy(x => x.ItemId)
            .Select(group => new { ItemId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(x => x.ItemId, x => x.Count);

    private IActionResult StaleVersion(ItemDTO current)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Stale version",
            Detail = "The item changed since your last read; the stored version is in the current extension."
        };
        problem.Extensions["current"] = current;
        return Conflict(problem);
    }

    private BadRequestObjectResult InvalidHierarchy(string detail) => BadRequest(new ProblemDetails
    {
        Status = StatusCodes.Status400BadRequest,
        Title = "Invalid item hierarchy",
        Detail = detail
    });

    private IActionResult HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage = null) =>
        verdict.Problem switch
        {
            HierarchyProblem.ExistingCycle => InvalidHierarchy("The parent hierarchy already contains a cycle."),
            HierarchyProblem.ProposedCycle => InvalidHierarchy(cycleMessage?.Invoke(verdict.ParentId)
                ?? "The parent assignment creates a cycle."),
            HierarchyProblem.ParentMissing => InvalidHierarchy($"Parent item {verdict.ParentId} does not exist."),
            HierarchyProblem.DepthExceeded => DepthExceeded(verdict.AttemptedLevel),
            _ => null!
        };

    private BadRequestObjectResult BadRequestAttributes(AttributeRefusal refusal) =>
        BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = refusal.Title,
            Detail = refusal.Detail
        });

    private BadRequestObjectResult DepthExceeded(int attemptedLevel) => InvalidHierarchy(
        $"The requested hierarchy would reach level {attemptedLevel}; the maximum allowed depth is {_hierarchy.MaxDepth}.");

    private static ObjectResult ChildrenPreventDelete(int count, bool possiblyFromAnotherOrganization = false) => new(new ProblemDetails
    {
        Status = StatusCodes.Status409Conflict,
        Title = "Item has children",
        Detail = possiblyFromAnotherOrganization
            ? $"This item has {count} child item(s), possibly from another organization: the refusing constraint has no organization filter. Move or delete them before deleting this item."
            : $"This item has {count} child item(s). Move or delete them before deleting this item."
    }) { StatusCode = StatusCodes.Status409Conflict };

    private static void ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts)
    {
        ApplyAttachmentCount(node, counts, new HashSet<int>());
    }

    private static void ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts, HashSet<int> visited)
    {
        if (!visited.Add(node.Id)) return;
        node.AttachmentCount = counts.TryGetValue(node.Id, out var count) ? count : 0;
        foreach (var child in node.Children)
        {
            ApplyAttachmentCount(child, counts, visited);
        }
    }

    private sealed record ArchivedAttachment(string? FileName, string? Type, string? FilePath);

    private static readonly System.Text.Json.JsonSerializerOptions ArchivedJson = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static List<ArchivedAttachment> ReadArchivedAttachments(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<ArchivedAttachment>();
        }

        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<List<ArchivedAttachment>>(json, ArchivedJson)
                ?? new List<ArchivedAttachment>();
        }
        catch (System.Text.Json.JsonException)
        {
            return new List<ArchivedAttachment>();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "RequiereAdmin")]
    public override async Task<IActionResult> Delete(int id)
    {
        if (ExpectedUpdatedAtOf(Request.Query["expectedUpdatedAt"].FirstOrDefault(), out var expected) is { } refusal)
            return refusal;
        string?[]? filePaths = null;
        try
        {
            var result = await WithHierarchyWriteLock(async () =>
            {
                var (response, paths) = await DeleteLocked(id, expected);
                filePaths = paths;
                return response;
            });
            if (filePaths is not null) _attachments.MoveToTrash(filePaths);
            return result;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            _context.ChangeTracker.Clear();
            var childCount = await _context.Items.AcrossOrganizations()
                .CountAsync(child => child.ParentId == id);
            if (childCount > 0) return ChildrenPreventDelete(childCount, possiblyFromAnotherOrganization: true);
            throw;
        }
    }

    private async Task<(IActionResult Response, string?[]? FilePaths)> DeleteLocked(int id, DateTime? expected)
    {
        var item = await _context.Items.ForOrganization(_context.CurrentTenantId).SingleOrDefaultAsync(row => row.Id == id);
        if (item is null) return (NotFound(), null);
        if (await VersionConflictAsync(expected, item) is { } stale) return (stale, null);

        var attachments = await _context.Attachments.ForOrganization(_context.CurrentTenantId)
            .Where(attachment => attachment.ItemId == id).ToListAsync();
        var childCount = await _context.Items.ForOrganization(_context.CurrentTenantId)
            .CountAsync(child => child.ParentId == id);
        if (childCount > 0) return (ChildrenPreventDelete(childCount), null);
        var actorId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;
        var actorEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var now = DateTime.UtcNow;
        var archive = new ItemArchive
        {
            TenantId = _context.CurrentTenantId,
            ItemId = item.Id, Label = item.Label, Icon = item.Icon, ParentId = item.ParentId,
            Attributes = item.Attributes, IsActive = item.IsActive, CreatedAt = item.CreatedAt,
            CreatedBy = item.CreatedBy, UpdatedAt = item.UpdatedAt, UpdatedBy = item.UpdatedBy,
            DeletedAtUtc = now, DeletedById = actorId, DeletedBy = actorEmail,
            AttachmentsJson = attachments.Count == 0 ? null : System.Text.Json.JsonSerializer.Serialize(
                attachments.Select(attachment => new { attachment.FileName, attachment.Type, attachment.FilePath }))
        };
        var filePaths = attachments.Select(attachment => attachment.FilePath).ToArray();

        _context.ItemArchives.Add(archive);
        _context.Attachments.RemoveRange(attachments);
        _context.Items.Remove(item);
        await _context.SaveChangesAsync();
        return (NoContent(), filePaths);
    }

    [HttpGet("archive")]
    [Authorize(Policy = "RequiereSuperadmin")]
    public async Task<IActionResult> GetArchive([FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to,
        [FromQuery] string? actor, [FromQuery] string? label, [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25, CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100 || from > to)
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid archive filters",
                Detail = "Use page >= 1, pageSize between 1 and 100, and a from value no later than to."
            });

        var query = _context.ItemArchives.AsNoTracking().AsQueryable();
        if (from is not null) query = query.Where(row => row.DeletedAtUtc >= from.Value.UtcDateTime);
        if (to is not null) query = query.Where(row => row.DeletedAtUtc <= to.Value.UtcDateTime);
        if (!string.IsNullOrWhiteSpace(actor))
            query = query.Where(row => row.DeletedById == actor || row.DeletedBy == actor || row.DeletedBy!.Contains(actor));
        if (!string.IsNullOrWhiteSpace(label)) query = query.Where(row => row.Label.Contains(label));
        var total = page == 1 ? await query.CountAsync(cancellationToken) : (int?)null;
        var offset = Math.Min((long)(page - 1) * pageSize, int.MaxValue);
        var rows = await query.OrderByDescending(row => row.DeletedAtUtc).ThenByDescending(row => row.ArchiveId)
            .Skip((int)offset).Take(pageSize + 1).ToListAsync(cancellationToken);
        var hasMore = rows.Count > pageSize;
        if (hasMore) rows.RemoveAt(rows.Count - 1);
        return Ok(new { items = rows, page, pageSize, total, hasMore });
    }

    [HttpPost("archive/purge")]
    [Authorize(Policy = "RequiereSuperadmin")]
    public async Task<IActionResult> PurgeArchive([FromQuery] int? olderThanDays, CancellationToken cancellationToken = default)
    {
        var age = ArchiveRetention.ResolveDays(olderThanDays, _configuration);
        if (age < 1)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Archive retention is disabled",
                Detail = "Pass olderThanDays, or set Archive:Retention:Days (ARCHIVE_RETENTION_DAYS) above zero."
            });
        }

        var cutoff = DateTime.UtcNow.AddDays(-age);
        var actorId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;
        var result = await _retention.PurgeAsync(cutoff, age, actorId ?? "superadmin", cancellationToken);

        return Ok(new { deleted = result.Deleted, cutoffUtc = result.CutoffUtc, olderThanDays = result.OlderThanDays });
    }

    [HttpPatch("{id:int}/activate")]
    [Authorize(Policy = "RequiereAdmin")]
    public async Task<IActionResult> Activate(int id, CancellationToken cancellationToken, string? expectedUpdatedAt)
    {
        if (ExpectedUpdatedAtOf(expectedUpdatedAt, out var expected) is { } refusal) return refusal;
        return await WithHierarchyWriteLock(() => ActivateLocked(id, cancellationToken, expected));
    }

    private async Task<IActionResult> ActivateLocked(int id, CancellationToken cancellationToken, DateTime? expected)
    {
        var archive = await _context.ItemArchives.Where(row => row.ItemId == id && row.RestoredAtUtc == null)
            .OrderByDescending(row => row.DeletedAtUtc).ThenByDescending(row => row.ArchiveId)
            .FirstOrDefaultAsync(cancellationToken);
        if (archive is null) return NotFound();
        if (expected is { } wanted && archive.UpdatedAt != wanted)
            return StaleVersion(await ArchivedCurrentAsync(archive));

        var idIsFree = !await _context.Items.AcrossOrganizations().AnyAsync(item => item.Id == id, cancellationToken);
        var parentId = archive.ParentId;
        if (parentId is not null && !await _context.Items.ForOrganization(_context.CurrentTenantId)
                .AnyAsync(item => item.Id == parentId.Value, cancellationToken))
            parentId = null;
        if (parentId is not null)
        {
            if (await _hierarchy.ValidatePlacementAsync(archive.ItemId, parentId.Value) is
                    { Problem: not HierarchyProblem.None } verdict)
                return HierarchyRefusal(verdict, cycleMessage: _ => "The restore would create a cycle.");
        }

        var (restoreRefusal, restoredAttributes) = await _attributes.ResolveAsync(archive.Attributes);
        if (restoreRefusal is not null) return BadRequestAttributes(restoreRefusal);

        var restored = new Item
        {
            TenantId = _context.CurrentTenantId,
            Id = idIsFree ? archive.ItemId : 0,
            Label = archive.Label, Icon = archive.Icon, ParentId = parentId,
            Attributes = string.IsNullOrWhiteSpace(restoredAttributes) ? archive.Attributes : restoredAttributes,
            IsActive = true, CreatedAt = archive.CreatedAt, CreatedBy = archive.CreatedBy,
            UpdatedAt = archive.UpdatedAt, UpdatedBy = archive.UpdatedBy
        };
        archive.RestoredAtUtc = DateTime.UtcNow;
        archive.RestoredById = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;
        HttpContext.Items["ItemArchiveRestore"] = true;

        var archivedAttachments = ReadArchivedAttachments(archive.AttachmentsJson);
        var storedPaths = archivedAttachments
            .Select(attachment => attachment.FilePath)
            .Where(filePath => !string.IsNullOrWhiteSpace(filePath))
            .Select(filePath => filePath!)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var missing = _attachments.RestoreFromTrash(storedPaths);
        var returned = storedPaths.Except(missing, StringComparer.Ordinal).ToArray();

        var attachments = archivedAttachments
            .Where(attachment => string.IsNullOrWhiteSpace(attachment.FilePath)
                || returned.Contains(attachment.FilePath, StringComparer.Ordinal))
            .Select(attachment => new Attachment
            {
                TenantId = _context.CurrentTenantId,
                ItemId = restored.Id,
                FileName = attachment.FileName ?? string.Empty,
                Type = attachment.Type ?? "Photo",
                FilePath = attachment.FilePath,
                IsActive = true,
            })
            .ToList();

        try
        {
            _context.Items.Add(restored);
            await _context.SaveChangesAsync(cancellationToken);
            if (attachments.Count > 0)
            {
                foreach (var attachment in attachments) attachment.ItemId = restored.Id;
                _context.Attachments.AddRange(attachments);
                await _context.SaveChangesAsync(cancellationToken);
            }

        }
        catch
        {
            _attachments.MoveToTrash(returned);
            throw;
        }

        Response.Headers["X-Restored-Attachments"] = attachments.Count.ToString();
        if (missing.Count > 0)
        {
            Response.Headers["X-Missing-Attachments"] = missing.Count.ToString();
            _log.LogWarning("Restored item {ItemId} without {MissingCount} attachment file(s): {MissingPaths}",
                restored.Id, missing.Count, string.Join(", ", missing));
        }

        return Ok(restored);
    }

    [Authorize(Policy = "RequiereLectura")]
    public override async Task<IActionResult> Get()
    {
        try
        {
            if (await base.Get() is OkObjectResult okResult)
            {
                var data = okResult.Value as List<Item>;
                var dto = data?.Select(x => new ItemDTO(x)).ToList();

                var counts = await AttachmentCountsAsync();
                foreach (var node in dto ?? new List<ItemDTO>())
                {
                    ApplyAttachmentCount(node, counts);
                }

                var tree = dto?.Where(x => x.ParentId == null)?.ToList();
                var panels = data?.Select(x => new ItemDTO(x.Id,x.Label,x.Attributes,x.ParentId, x.Attachments, x.UpdatedAt));

                return JsonBody(new { tree, panels });
            }
            throw new HttpRequestException();
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "ItemController.Get could not read the tree");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    private IActionResult JsonBody(object payload)
    {
        var options = _json.Value.JsonSerializerOptions;
        try
        {
            return new ContentResult
            {
                Content = JsonSerializer.Serialize(payload, options),
                ContentType = "application/json; charset=utf-8",
                StatusCode = StatusCodes.Status200OK
            };
        }
        catch (JsonException ex)
        {
            _log.LogError(ex, "The item tree is deeper than the serializer allows (MaxDepth {MaxDepth})", options.MaxDepth);
            return new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Item tree cannot be serialized",
                Detail = $"The item tree is deeper than the JSON depth this API allows (MaxDepth {options.MaxDepth}). "
                    + "The stored hierarchy is outside the depth the write routes enforce."
            })
            { StatusCode = StatusCodes.Status500InternalServerError };
        }
    }
}
