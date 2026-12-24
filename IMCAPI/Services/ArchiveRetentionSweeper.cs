using IMCAPI.DB;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

public sealed class ArchiveRetentionSweeper : BackgroundService
{
    public static readonly TimeSpan FirstRunDelay = TimeSpan.FromMinutes(1);
    public static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    private readonly IServiceScopeFactory _scopes;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ArchiveRetentionSweeper> _logger;

    public ArchiveRetentionSweeper(IServiceScopeFactory scopes, IConfiguration configuration,
        ILogger<ArchiveRetentionSweeper> logger)
    {
        _scopes = scopes;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(FirstRunDelay, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            await SweepOnceAsync(stoppingToken);
            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    public async Task<int> SweepOnceAsync(CancellationToken cancellationToken = default)
    {
        var ageDays = ArchiveRetention.ResolveDays(null, _configuration);
        if (ageDays < 1)
        {
            _logger.LogInformation("Archive retention sweep is disabled (age {Age} days).", ageDays);
            return 0;
        }

        try
        {
            using var scope = _scopes.CreateScope();
            var tenant = scope.ServiceProvider.GetRequiredService<TenantScope>();
            var db = scope.ServiceProvider.GetRequiredService<IMCAPI.DB.ApplicationContext>();
            var organizations = await db.Constants.ForOrganization(0)
                .Where(row => row.Group == "Organization" && row.IsActive)
                .Select(row => row.Id).ToListAsync(cancellationToken);
            var retention = scope.ServiceProvider.GetRequiredService<ArchiveRetention>();
            var cutoff = DateTime.UtcNow.AddDays(-ageDays);
            var deleted = 0;
            foreach (var organizationId in organizations)
            {
                tenant.SelectSystemTenant(organizationId);
                var result = await retention.PurgeAsync(cutoff, ageDays, "archive-retention", cancellationToken);
                deleted += result.Deleted;
                if (result.Deleted > 0)
                _logger.LogInformation(
                    "Archive retention removed {Deleted} ledger rows older than {Cutoff} and {Files} files.",
                    result.Deleted, cutoff, result.DestroyedAttachments);
            }
            return deleted;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogError(exception, "Archive retention sweep failed; it will try again in {Interval}.", Interval);
            return 0;
        }
    }
}
