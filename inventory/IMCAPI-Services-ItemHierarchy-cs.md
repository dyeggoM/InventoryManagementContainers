# AI Inventory — InventoryManagementContainers / IMCAPI/Services/ItemHierarchy.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **12 symbols** across **1 file** (12 C#, 0 Python, 0 JS/TS/Vue) · **13 resolved** in-project call edges, 19 unresolved (framework or dynamic). Analyzer states: {'ok': 12}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/ItemHierarchy.cs` — 102 lines, 12 symbols

- `L6` **type** `Services.HierarchyProblem`
- `L15` **type** `Services.HierarchyVerdict`
- `L20` **type** `Services.ParentChainAnalysis`
- `L22` **type** `Services.ItemHierarchy` — fields: `MaxDepth:int`
- `L28` **constructor** `Services.ItemHierarchy.#ctor`(ApplicationContext context, IConfiguration configuration)
- `L34` **method** `Services.ItemHierarchy.ValidatePlacementAsync`(int itemId, int proposedParentId, int extraLevels = 0) → Task<HierarchyVerdict> · → 2 (Services.ItemHierarchy.AnalyzeParentChain, Services.ItemHierarchy.Evaluate) · ← 3
- `L40` **method** `Services.ItemHierarchy.Evaluate`(ParentChainAnalysis analysis, int extraLevels, int proposedParentId) → HierarchyVerdict · → 1 (Services.ItemHierarchy.CheckDepth) · ← 2
- `L52` **method** `Services.ItemHierarchy.CheckDepth`(int attemptedLevel) → HierarchyVerdict · ← 1
- `L56` **method** `Services.ItemHierarchy.AnalyzeParentChain`(int itemId, int proposedParentId) → Task<ParentChainAnalysis> · ← 2
- `L76` **method** `Services.ItemHierarchy.LoadChildrenByParent`() → Task<Dictionary<int, · ← 2
- `L85` **method** `Services.ItemHierarchy.GetSubtreeHeight`(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, int> heights, HashSet<int> visiting, int maxDepth) → int · → 1 (Services.ItemHierarchy.GetSubtreeHeight) · ← 3

## Call graph (resolved, in-project)

- `Controllers.ItemController.PostLocked(Item data)` (IMCAPI/Controllers/ItemController.cs:53) → Services.ItemHierarchy.ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels)`(L57)`
- `Controllers.ItemController.PutLocked(int id, Item data)` (IMCAPI/Controllers/ItemController.cs:83) → Services.ItemHierarchy.LoadChildrenByParent()`(L92)`, Services.ItemHierarchy.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(L93)`, Services.ItemHierarchy.ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels)`(L96)`
- `Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)` (IMCAPI/Controllers/ItemController.cs:118) → Services.ItemHierarchy.LoadChildrenByParent()`(L126)`, Services.ItemHierarchy.AnalyzeParentChain(int itemId, int proposedParentId)`(L134)`, Services.ItemHierarchy.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(L135)`, Services.ItemHierarchy.Evaluate(ParentChainAnalysis analysis, int extraLevels, int proposedParentId)`(L136)`
- `Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)` (IMCAPI/Controllers/ItemController.cs:417) → Services.ItemHierarchy.ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels)`(L431)`
- `Services.ItemHierarchy.ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels)` (IMCAPI/Services/ItemHierarchy.cs:34) → Services.ItemHierarchy.AnalyzeParentChain(int itemId, int proposedParentId)`(L36)`, Services.ItemHierarchy.Evaluate(ParentChainAnalysis analysis, int extraLevels, int proposedParentId)`(L37)`
- `Services.ItemHierarchy.Evaluate(ParentChainAnalysis analysis, int extraLevels, int proposedParentId)` (IMCAPI/Services/ItemHierarchy.cs:40) → Services.ItemHierarchy.CheckDepth(int attemptedLevel)`(L49)`
- `Services.ItemHierarchy.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)` (IMCAPI/Services/ItemHierarchy.cs:85) → Services.ItemHierarchy.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(L98)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.ItemHierarchy.ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:57)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:96)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:431)`
- `Services.ItemHierarchy.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)` ← Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:93)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:135)`, Services.ItemHierarchy.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(IMCAPI/Services/ItemHierarchy.cs:98)`
- `Services.ItemHierarchy.Evaluate(ParentChainAnalysis analysis, int extraLevels, int proposedParentId)` ← Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:136)`, Services.ItemHierarchy.ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels)`(IMCAPI/Services/ItemHierarchy.cs:37)`
- `Services.ItemHierarchy.AnalyzeParentChain(int itemId, int proposedParentId)` ← Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:134)`, Services.ItemHierarchy.ValidatePlacementAsync(int itemId, int proposedParentId, int extraLevels)`(IMCAPI/Services/ItemHierarchy.cs:36)`
- `Services.ItemHierarchy.LoadChildrenByParent()` ← Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:92)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:126)`
- `Services.ItemHierarchy.CheckDepth(int attemptedLevel)` ← Services.ItemHierarchy.Evaluate(ParentChainAnalysis analysis, int extraLevels, int proposedParentId)`(IMCAPI/Services/ItemHierarchy.cs:49)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/ItemHierarchy.cs` — bool HashSet<int>.Add ×2, IQueryable<Item> IQueryable<Item>.AsNoTracking<Item> ×2, bool HashSet<int>.Remove ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 12}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **13** of 33 call sites (39%). Unresolved ones stay `?`-less and are not guessed.
- C#: no `new`-constructor, property-access or field/event edges; reflection/`dynamic` unresolved. A call through an interface resolves to the **interface member** (the contract), not to every implementation — search the symbol by name to find the classes that implement it.
- JS/TS: member calls on unknown receivers, computed access, barrel re-exports and dynamic `require` stay unresolved. Object-literal methods are indexed; `<script>` blocks only — template expressions (e.g. `@click="fn"`) are not.
- Purposes come from doc comments in the source; blank means the code has none (a comment-free repo renders blanks by design). Do not treat a blank purpose as 'unknown' behaviour — read the file.
- analyzer warning: error: js: analyzer exited 1: node:internal/modules/cjs/loader:1433
  throw err;
  ^

Error: Cannot find module '@babel/parser'
Require stack:
- /home/lilith/.hermes/skills/software-development/code-inventory/analyzers/js/analyze.js
    at Function._resolveFilename (node:internal/modules/cjs/loader:1430:15)
    at defaultResolve
