using System.Security.Claims;
using System.Text.Json;
using IMCAPI.DB;
using IMCAPI.DB.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace IMCAPI.Services;

public sealed class IdempotencyStore(ApplicationContext context, IOptions<Microsoft.AspNetCore.Mvc.JsonOptions> json)
{
    public const int MaxKeyLength = 200;
    public const string ScopeItem = "item";
    public const string ScopeConstants = "constants";
    public const int InProgressTimeoutMilliseconds = 5000;
    public const int InProgressPollMilliseconds = 50;
    public static readonly TimeSpan AbandonedClaimThreshold = TimeSpan.FromSeconds(60);

    public string? CleanKey(string? header)
    {
        if (string.IsNullOrWhiteSpace(header)) return null;
        var key = header.Trim();
        return key.Length == 0 ? null : key;
    }

    public static string? UserIdOf(ClaimsPrincipal user) =>
        user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst("sub")?.Value;

    public IActionResult KeyTooLong() => new BadRequestObjectResult(new ProblemDetails
    {
        Status = StatusCodes.Status400BadRequest,
        Title = "Idempotency key too long",
        Detail = $"The Idempotency-Key header must hold at most {MaxKeyLength} characters."
    });

    public Task<IdempotencyRecord?> FindAsync(string key, string? userId, string scope) => userId is null
        ? Task.FromResult<IdempotencyRecord?>(null)
        : context.IdempotencyRecords.AsNoTracking()
            .SingleOrDefaultAsync(record =>
                record.UserId == userId && record.Scope == scope && record.Key == key);

    public IActionResult Replay(IdempotencyRecord record) => record.StatusCode == StatusCodes.Status204NoContent
        ? new StatusCodeResult(record.StatusCode)
        : new ContentResult
        {
            Content = record.Body,
            ContentType = "application/json; charset=utf-8",
            StatusCode = record.StatusCode
        };

    public async Task<(IdempotencyRecord? Claim, IActionResult? Early)> ClaimAsync(
        string? key, string? userId, string scope)
    {
        if (key is null || userId is null) return (null, null);
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var claim = new IdempotencyRecord
            {
                TenantId = context.CurrentTenantId,
                UserId = userId,
                Scope = scope,
                Key = key,
                StatusCode = 0,
                Body = string.Empty,
                CreatedAt = DateTime.UtcNow
            };
            try
            {
                context.IdempotencyRecords.Add(claim);
                await context.SaveChangesAsync();
                return (claim, null);
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqliteException
                { SqliteErrorCode: 19 })
            {
                context.ChangeTracker.Clear();
                var stored = await FindAsync(key, userId, scope);
                if (stored is not null)
                {
                    if (stored.StatusCode >= StatusCodes.Status200OK) return (null, Replay(stored));
                    if (stored.CreatedAt < DateTime.UtcNow - AbandonedClaimThreshold)
                    {
                        await DeleteAbandonedAsync(stored);
                    }
                    else
                    {
                        var (released, completed) = await AwaitCompletionAsync(key, userId, scope);
                        if (completed is not null) return (null, Replay(completed));
                        if (!released) return (null, InProgress());
                    }
                }
            }
        }

        return (null, InProgress());
    }

    public async Task<IActionResult?> CompleteAsync(IdempotencyRecord? claim, IActionResult result)
    {
        if (claim is null) return null;
        var (status, body) = BodyOf(result);
        if (status is < 200 or > 299)
        {
            await ReleaseAsync(claim);
            return null;
        }

        var stored = await ReadClaimAsync(claim);
        if (stored is null) return null;
        stored.StatusCode = status;
        stored.Body = body;
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            context.ChangeTracker.Clear();
        }
        return null;
    }

    public async Task ReleaseAsync(IdempotencyRecord claim)
    {
        var stored = await ReadClaimAsync(claim);
        if (stored is null) return;
        try
        {
            context.IdempotencyRecords.Remove(stored);
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            context.ChangeTracker.Clear();
        }
    }

    private async Task<bool> DeleteAbandonedAsync(IdempotencyRecord stored)
    {
        var cutoff = DateTime.UtcNow - AbandonedClaimThreshold;
        var deleted = await context.IdempotencyRecords
            .Where(record => record.Id == stored.Id && record.StatusCode == 0 && record.CreatedAt < cutoff)
            .ExecuteDeleteAsync();
        context.ChangeTracker.Clear();
        return deleted == 1;
    }

    private async Task<IdempotencyRecord?> ReadClaimAsync(IdempotencyRecord claim) => claim.Id == 0
        ? claim
        : await context.IdempotencyRecords.SingleOrDefaultAsync(record => record.Id == claim.Id);

    private async Task<(bool Released, IdempotencyRecord? Completed)> AwaitCompletionAsync(
        string key, string? userId, string scope)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(InProgressTimeoutMilliseconds);
        while (DateTime.UtcNow < deadline)
        {
            await Task.Delay(InProgressPollMilliseconds);
            var record = await FindAsync(key, userId, scope);
            if (record is null) return (true, null);
            if (record.StatusCode >= StatusCodes.Status200OK) return (false, record);
        }

        return (false, null);
    }

    private (int Status, string Body) BodyOf(IActionResult result)
    {
        var status = result switch
        {
            ObjectResult objectResult => objectResult.StatusCode ?? StatusCodes.Status200OK,
            StatusCodeResult statusCodeResult => statusCodeResult.StatusCode,
            ContentResult contentResult => contentResult.StatusCode ?? StatusCodes.Status200OK,
            JsonResult => StatusCodes.Status200OK,
            _ => StatusCodes.Status200OK
        };
        var body = result is ObjectResult { Value: { } value }
            ? JsonSerializer.Serialize(value, json.Value.JsonSerializerOptions)
            : string.Empty;
        return (status, body);
    }

    private IActionResult InProgress() => new InProgressResult(json.Value.JsonSerializerOptions);

    private sealed class InProgressResult(JsonSerializerOptions options) : IActionResult
    {
        public async Task ExecuteResultAsync(ActionContext actionContext)
        {
            var response = actionContext.HttpContext.Response;
            response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            response.Headers["Retry-After"] = "1";
            response.ContentType = "application/problem+json";
            await response.WriteAsync(JsonSerializer.Serialize(new ProblemDetails
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = "Idempotent request in progress",
                Detail = "Another request with this Idempotency-Key is still running; retry after the delay."
            }, options));
        }
    }
}
