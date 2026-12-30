using IMCAPI.DB;
using IMCAPI.DB.Entities;
using IMCAPI.DB.Repositories;
using IMCAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace IMCAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConstantsController : BaseController<Constants>
{
    IRepository<Constants> _repository;
    private readonly ApplicationContext _context;
    private readonly IdempotencyStore _idempotency;

    private static readonly HashSet<string> KnownGroups = new(StringComparer.Ordinal)
    {
        "Amplifiers", "AttachmentType", "Attribute", "Brand", "CONSOLA DIGITAL", "CONSOLAS", "Cables",
        "Category", "Classification", "Cymbals", "Drums", "Estructura", "FieldType", "Hardware",
        "Herramientas", "Instruments", "MEDICION", "Muebles", "Other", "Organization", "Percusion",
        "RF", "Sonido", "Toys", "Type", "Vehiculos",
    };

    public ConstantsController(IRepository<Constants> repository, ILogger<BaseController<Constants>> logger, ApplicationContext context, IdempotencyStore idempotency) : base(repository, logger)
    {
        _repository = repository;
        _context = context;
        _idempotency = idempotency;
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public override Task<IActionResult> Get(int id) => base.Get(id);

    [HttpPost]
    [Authorize(Policy = "RequiereAdmin")]
    public override async Task<IActionResult> Post(Constants data)
    {
        var key = _idempotency.CleanKey(Request.Headers["Idempotency-Key"].FirstOrDefault());
        if (key is { Length: > IdempotencyStore.MaxKeyLength }) return _idempotency.KeyTooLong();
        var userId = IdempotencyStore.UserIdOf(User);
        if (key is not null && await _idempotency.FindAsync(key, userId, IdempotencyStore.ScopeConstants) is
                { StatusCode: >= StatusCodes.Status200OK } stored)
            return _idempotency.Replay(stored);
        var (claim, early) = await _idempotency.ClaimAsync(key, userId, IdempotencyStore.ScopeConstants);
        if (early is not null) return early;
        IActionResult result;
        try
        {
            result = await PostLocked(data);
        }
        catch
        {
            if (claim is not null) await _idempotency.ReleaseAsync(claim);
            throw;
        }
        return await _idempotency.CompleteAsync(claim, result) ?? result;
    }

    private async Task<IActionResult> PostLocked(Constants data)
    {
        if (string.IsNullOrWhiteSpace(data.Group) || !KnownGroups.Contains(data.Group))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Unknown group",
                Detail = "group must be one of the groups this application knows."
            });
        }

        if (data.Group == "Organization")
        {
            if (!User.IsInRole("superadmin"))
                return Forbid();
        }
        else if (TenantScope.IsShared(data))
        {
            return SharedVocabularyProblem();
        }

        if (await ValidateParent(data.ParentId) is { } refusal) return refusal;

        var tenant = TenantScope.IsShared(data) ? 0 : _context.CurrentTenantId;
        var existing = await _context.Constants.ForOrganization(tenant)
            .Where(row => row.Group == data.Group)
            .Select(row => new { row.Code, row.Label })
            .ToListAsync();
        var taken = existing.Select(row => row.Code).ToList();

        if (string.IsNullOrWhiteSpace(data.Code))
        {
            var seed = data.Label.Trim();
            if (seed.Length == 0) seed = "Constant";
            var used = new HashSet<string>(taken, StringComparer.Ordinal);
            data.Code = seed;
            if (!used.Add(seed))
            {
                for (var suffix = 2; ; suffix++)
                {
                    var candidate = $"{seed} {suffix}";
                    if (used.Add(candidate))
                    {
                        data.Code = candidate;
                        break;
                    }
                }
            }
        }
        else
        {
            data.Code = data.Code.Trim();
            if (taken.Contains(data.Code, StringComparer.Ordinal))
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Duplicate code",
                    Detail = $"A constant with code '{data.Code}' already exists in group '{data.Group}'."
                });
        }

        if (existing.Any(row => row.Label == data.Label))
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Duplicate label",
                Detail = $"A constant with label '{data.Label}' already exists in group '{data.Group}'."
            });

        try
        {
            await _repository.Add(data);
            return Ok(data);
        }
        catch (DbUpdateException e) when (CatalogIndex(e) is { } index)
        {
            var label = index == CatalogIndexKind.Code;
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = label ? "Duplicate code" : "Duplicate label",
                Detail = label
                    ? $"A constant with code '{data.Code}' already exists in group '{data.Group}'."
                    : $"A constant with label '{data.Label}' already exists in group '{data.Group}'."
            });
        }
    }

    private enum CatalogIndexKind { Code, Label }

    private static CatalogIndexKind? CatalogIndex(DbUpdateException exception)
    {
        var message = exception.InnerException?.Message ?? exception.Message;
        if (!message.Contains("UNIQUE constraint failed", StringComparison.Ordinal)) return null;
        if (message.Contains("IX_Constants_TenantId_Group_Code", StringComparison.Ordinal)
            || message.Contains("Constants.TenantId", StringComparison.Ordinal)
                && message.Contains("Constants.Group", StringComparison.Ordinal)
                && message.Contains("Constants.Code", StringComparison.Ordinal))
            return CatalogIndexKind.Code;
        if (message.Contains("IX_Constants_TenantId_Group_Label", StringComparison.Ordinal)
            || message.Contains("Constants.TenantId", StringComparison.Ordinal)
                && message.Contains("Constants.Group", StringComparison.Ordinal)
                && message.Contains("Constants.Label", StringComparison.Ordinal))
            return CatalogIndexKind.Label;
        return null;
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "RequiereAdmin")]
    public override async Task<IActionResult> Delete(int id)
    {
        var persisted = await _context.Constants.AcrossOrganizations().AsNoTracking()
            .Where(row => row.Id == id)
            .Select(row => new { row.TenantId, row.Group, row.Code, row.Label })
            .SingleOrDefaultAsync();

        if (persisted is { TenantId: 0 })
        {
            if (!User.IsInRole("superadmin"))
            {
                return persisted.Group == "Organization" ? Forbid() : SharedVocabularyProblem();
            }
        }
        else if (persisted is not null)
        {
            var usage = await CountCodeUsageAsync(persisted.TenantId, persisted.Code, persisted.Label);
            if (usage is not null && (usage.Value.Item1 > 0 || usage.Value.Item2 > 0))
            {
                var parts = new List<string>();
                if (usage.Value.Item1 > 0) parts.Add($"{usage.Value.Item1} item(s) via attribute '{usage.Value.Item3}'");
                if (usage.Value.Item2 > 0) parts.Add($"{usage.Value.Item2} archived item(s) pending restore via attribute '{usage.Value.Item3}'");
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Code in use",
                    Detail = $"The code '{persisted.Code}' is still used by {string.Join(" and ", parts)}. " +
                        "Delete or edit those items first."
                });
            }
        }

        return await base.Delete(id);
    }

    private async Task<(int Items, int Archives, string Attribute)?> CountCodeUsageAsync(
        int tenantId, string code, string label)
    {
        var needles = new[] { code, label }
            .Where(needle => !string.IsNullOrWhiteSpace(needle))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        if (needles.Length == 0) return null;
        var attribute = code;

        var itemRows = await _context.Items.ForOrganization(tenantId).AsNoTracking()
            .Where(item => item.IsActive && item.Attributes != null
                && needles.Any(needle => item.Attributes.Contains(needle)))
            .Select(item => item.Attributes)
            .ToListAsync();
        var archiveRows = await _context.ItemArchives.AsNoTracking()
            .Where(archive => archive.TenantId == tenantId && archive.RestoredAtUtc == null
                && archive.Attributes != null
                && needles.Any(needle => archive.Attributes.Contains(needle)))
            .Select(archive => archive.Attributes)
            .ToListAsync();

        var usedByItems = 0;
        var usedByArchives = 0;
        foreach (var attributes in itemRows)
            if (NamesConstant(attributes!, needles, out var attributeName))
            {
                usedByItems++;
                attribute = attributeName;
            }
        foreach (var attributes in archiveRows)
            if (NamesConstant(attributes!, needles, out var archiveAttribute))
            {
                usedByArchives++;
                attribute = archiveAttribute;
            }

        return usedByItems + usedByArchives > 0 ? (usedByItems, usedByArchives, attribute) : null;
    }

    private static bool NamesConstant(string attributes, string[] needles, out string attribute)
    {
        attribute = needles[0];
        try
        {
            using var document = JsonDocument.Parse(attributes);
            if (document.RootElement.ValueKind != JsonValueKind.Object) return false;
            foreach (var property in document.RootElement.EnumerateObject())
            {
                if (property.Value.ValueKind != JsonValueKind.String) continue;
                var value = property.Value.GetString() ?? string.Empty;
                if (needles.Any(needle => string.Equals(needle, value, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(needle, property.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    attribute = property.Name;
                    return true;
                }
            }
        }
        catch (JsonException)
        {
        }
        return false;
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "RequiereAdmin")]
    public override async Task<IActionResult> Put(int id, Constants data)
    {
        if (id != data.Id) return BadRequest();

        var persisted = await _context.Constants.AcrossOrganizations().AsNoTracking()
            .Where(row => row.Id == id)
            .Select(row => new { row.TenantId, row.Group, row.Code })
            .SingleOrDefaultAsync();

        if (persisted is null || persisted.TenantId != 0 && persisted.TenantId != _context.CurrentTenantId)
            return NotFound();
        if (string.IsNullOrWhiteSpace(data.Group) || !KnownGroups.Contains(data.Group))
            return BadRequest("group must be one of the groups this application knows.");

        data.Code = persisted.Code;

        if (await _context.Constants.ForOrganization(persisted.TenantId)
                .AnyAsync(row => row.Group == data.Group
                    && row.Label == data.Label && row.Id != id))
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Duplicate label",
                Detail = $"A constant with label '{data.Label}' already exists in group '{data.Group}'."
            });

        if (persisted is not null && data.Group != persisted.Group)
            return BadRequest("Changing the group of a constant is not supported.");

        if (persisted is { TenantId: 0 })
        {
            if (persisted.Group != "Organization")
                return SharedVocabularyProblem();
            if (!User.IsInRole("superadmin"))
                return Forbid();
        }

        if (data.ParentId is int proposedParentId)
        {
            if (await ValidateParent(proposedParentId) is { } refusal) return refusal;

            var visited = new HashSet<int>();
            var currentId = proposedParentId;
            var reachedRoot = false;
            for (var depth = 0; depth < 10000 && visited.Add(currentId); depth++)
            {
                if (currentId == id)
                    return BadRequest("Un registro no puede ser padre de sí mismo ni de uno de sus descendientes.");
                var parentId = await _context.Constants.ForOrganizationIncludingShared(_context.CurrentTenantId)
                    .Where(x => x.Id == currentId)
                    .Select(x => x.ParentId)
                    .SingleOrDefaultAsync();
                if (parentId is not int nextId)
                {
                    reachedRoot = true;
                    break;
                }
                currentId = nextId;
            }
            if (!reachedRoot)
                return BadRequest("Un registro no puede ser padre de sí mismo ni de uno de sus descendientes.");
        }

        return await base.Put(id, data);
    }

    [AllowAnonymous]
    public override async Task<IActionResult> Get()
    {
        try
        {
            if (await base.Get() is OkObjectResult okResult)
            {
                var data = okResult.Value as List<Constants>;
                var dto = data?.Select(x => new ConstantsDTO(x));

                var tree = dto?.Where(x => x.ParentId == null)?.ToList();
                var panels = data?.Select(x => new ConstantsDTO(x.Id, x.Group, x.Label, x.Description, x.SortOrder, x.ParentId, null, new(), x.DataType, x.Code, x.UpdatedAt));

                return Ok(new { tree,panels});
            }
            throw new HttpRequestException();
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet("group/{group}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByConstantByGroup(string group)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(group)) return BadRequest();
            var data = await _context.Constants.AsNoTracking()
                .Where(x => x.Group == group && x.ParentId != null)
                .ToListAsync();
            if (data.Count == 0) return NoContent();
            foreach (var row in data)
            {
                row.UpdatedAt = UtcTimestamps.Of(row.UpdatedAt);
            }
            List<Constants> orderedData;
            if (data.All(x => x.SortOrder == 0))
            {
                orderedData = data.OrderBy(x => x.Label).ToList();
            }
            else
            {
                orderedData = data.OrderBy(x => x.SortOrder).ToList();
            }
            return Ok(orderedData);
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    private async Task<IActionResult?> ValidateParent(int? parentId)
    {
        if (parentId is not int proposed) return null;
        var parent = await _context.Constants.AcrossOrganizations().AsNoTracking()
            .Where(row => row.Id == proposed)
            .Select(row => new { row.TenantId })
            .SingleOrDefaultAsync();
        if (parent is not null && (parent.TenantId == _context.CurrentTenantId || parent.TenantId == 0))
            return null;
        return BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid parentId",
            Detail = "parentId must name a constant of this organization or of the shared vocabulary."
        });
    }

    private ConflictObjectResult SharedVocabularyProblem() => Conflict(new ProblemDetails
    {
        Status = StatusCodes.Status409Conflict,
        Title = "Shared vocabulary",
        Detail = "This constant is part of the application's vocabulary: it belongs to no organization and cannot be changed from a request."
    });
}
