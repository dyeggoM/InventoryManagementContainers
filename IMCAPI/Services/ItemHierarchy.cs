using IMCAPI.DB;
using Microsoft.EntityFrameworkCore;

namespace IMCAPI.Services;

/// <summary>Why a proposed hierarchy change cannot land, or that it can.</summary>
public enum HierarchyProblem
{
    None,
    /// <summary>The proposed parent does not exist in this organization.</summary>
    ParentMissing,
    /// <summary>The parent's own chain already loops; nothing can hang under it.</summary>
    ExistingCycle,
    /// <summary>The assignment itself would close a cycle.</summary>
    ProposedCycle,
    /// <summary>The resulting tree would reach a level past the depth bound.</summary>
    DepthExceeded,
}

/// <summary>A hierarchy decision the HTTP layer translates into its answer.</summary>
/// <param name="Problem">What refuses the change, or <c>None</c> when it may proceed.</param>
/// <param name="AttemptedLevel">The level the tree would reach, when <c>Problem</c> is <c>DepthExceeded</c>.</param>
/// <param name="ParentId">The parent the analysis walked, when <c>Problem</c> is <c>ParentMissing</c>.</param>
public sealed record HierarchyVerdict(HierarchyProblem Problem, int AttemptedLevel = 0, int ParentId = 0)
{
    public static readonly HierarchyVerdict Ok = new(HierarchyProblem.None);
}

/// <summary>What walking a proposed parent's own chain found.</summary>
public sealed record ParentChainAnalysis(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel);

/// <summary>
/// The cycle and depth policy for item hierarchy writes: it walks parent chains, measures subtree
/// heights and answers a domain verdict instead of an HTTP result, so the routes translate the
/// verdict into their own answers and the rules are testable without a controller.
/// </summary>
public sealed class ItemHierarchy
{
    private readonly ApplicationContext _context;

    /// <summary>The same bound the importer and the JSON serializer resolve; one bound, three readers.</summary>
    public int MaxDepth { get; }

    public ItemHierarchy(ApplicationContext context, IConfiguration configuration)
    {
        _context = context;
        MaxDepth = ItemHierarchyLimits.ResolveMaxDepth(configuration);
    }

    /// <summary>
    /// A record that hangs under <paramref name="proposedParentId"/> becomes a leaf at level
    /// <c>ParentLevel + 1 + extraLevels</c> (a subtree moved whole carries its height in
    /// <paramref name="extraLevels"/>), so that is where the depth bound bites.
    /// </summary>
    public async Task<HierarchyVerdict> ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels = 0)
    {
        var analysis = await AnalyzeParentChain(itemId, proposedParentId);
        return Evaluate(analysis, extraLevels, proposedParentId);
    }

    /// <summary>The depth policy applied to one analysis the caller already holds.</summary>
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

    /// <summary>A pure depth check for callers that measured the tree themselves.</summary>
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
        if (!visiting.Add(rootId)) return 0; // Historical corrupt cycles cannot recurse forever.
        if (visiting.Count > maxDepth)
        {
            visiting.Remove(rootId);
            return maxDepth + 1; // A corrupted/imported chain cannot overflow the process stack.
        }
        var height = 1;
        if (childrenByParent.TryGetValue(rootId, out var children))
            foreach (var childId in children)
                height = Math.Max(height, 1 + GetSubtreeHeight(childId, childrenByParent, heights, visiting, maxDepth));
        visiting.Remove(rootId);
        return heights[rootId] = height;
    }
}
