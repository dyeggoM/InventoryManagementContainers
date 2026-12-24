using IMCAPI.DB;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

public enum HierarchyProblem
{
    None,
    ParentMissing,
    ExistingCycle,
    ProposedCycle,
    DepthExceeded,
}

public sealed record HierarchyVerdict(HierarchyProblem Problem, int AttemptedLevel = 0, int ParentId = 0)
{
    public static readonly HierarchyVerdict Ok = new(HierarchyProblem.None);
}

public sealed record ParentChainAnalysis(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel);

public sealed class ItemHierarchy
{
    private readonly ApplicationContext _context;

    public int MaxDepth { get; }

    public ItemHierarchy(ApplicationContext context, IConfiguration configuration)
    {
        _context = context;
        MaxDepth = ItemHierarchyLimits.ResolveMaxDepth(configuration);
    }

    public async Task<HierarchyVerdict> ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels = 0)
    {
        var analysis = await AnalyzeParentChain(itemId, proposedParentId);
        return Evaluate(analysis, extraLevels, proposedParentId);
    }

    public HierarchyVerdict Evaluate(ParentChainAnalysis analysis, int extraLevels, int proposedParentId)
    {
        if (analysis.AlreadyLooping)
            return new HierarchyVerdict(HierarchyProblem.ExistingCycle);
        if (analysis.Cycle)
            return new HierarchyVerdict(HierarchyProblem.ProposedCycle);
        if (!analysis.ParentExists)
            return new HierarchyVerdict(HierarchyProblem.ParentMissing, ParentId: proposedParentId);
        var attemptedLevel = analysis.ParentLevel + 1 + extraLevels;
        return CheckDepth(attemptedLevel);
    }

    public HierarchyVerdict CheckDepth(int attemptedLevel) => attemptedLevel > MaxDepth
        ? new HierarchyVerdict(HierarchyProblem.DepthExceeded, attemptedLevel)
        : HierarchyVerdict.Ok;

    public async Task<ParentChainAnalysis> AnalyzeParentChain(int itemId, int proposedParentId)
    {
        var visited = new HashSet<int>();
        var currentId = proposedParentId;
        var parentLevel = 0;
        while (visited.Add(currentId))
        {
            if (itemId != 0 && currentId == itemId) return new ParentChainAnalysis(true, false, true, parentLevel);
            var parent = await _context.Items.ForOrganization(_context.CurrentTenantId).AsNoTracking()
                .Where(item => item.Id == currentId)
                .Select(item => new { item.ParentId })
                .SingleOrDefaultAsync();
            if (parent is null) return new ParentChainAnalysis(false, false, false, parentLevel);
            parentLevel++;
            if (parent.ParentId is not int nextId) return new ParentChainAnalysis(false, false, true, parentLevel);
            currentId = nextId;
        }
        return new ParentChainAnalysis(false, true, true, parentLevel);
    }

    public async Task<Dictionary<int, int[]>> LoadChildrenByParent()
    {
        var items = await _context.Items.AsNoTracking()
            .Select(item => new { item.Id, item.ParentId }).ToListAsync();
        return items.Where(item => item.ParentId is not null)
            .GroupBy(item => item.ParentId!.Value)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Id).ToArray());
    }

    public static int GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent,
        Dictionary<int, int> heights, HashSet<int> visiting, int maxDepth)
    {
        if (heights.TryGetValue(rootId, out var cached)) return cached;
        if (!visiting.Add(rootId)) return 0;
        if (visiting.Count > maxDepth)
        {
            visiting.Remove(rootId);
            return maxDepth + 1;
        }
        var height = 1;
        if (childrenByParent.TryGetValue(rootId, out var children))
            foreach (var childId in children)
                height = Math.Max(height, 1 + GetSubtreeHeight(childId, childrenByParent, heights, visiting, maxDepth));
        visiting.Remove(rootId);
        return heights[rootId] = height;
    }
}
