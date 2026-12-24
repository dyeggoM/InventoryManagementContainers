# AI Inventory — InventoryManagementContainers / Testing/ItemSetTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **23 symbols** across **1 file** (23 C#, 0 Python, 0 JS/TS/Vue) · **44 resolved** in-project call edges, 345 unresolved (framework or dynamic). Analyzer states: {'ok': 23}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ItemSetTests.cs` — 453 lines, 23 symbols

- `L17` **type** `ItemSetTests` : ApiTestBase — fields: `FreshApiPerTest:bool`
- `L23` **method** `ItemSetTests.CreateSet`(int Id, string Json)> ItemSetTests.CreateSet() → Task<(int · ← 8
- `L35` **method** `ItemSetTests.Move`(int parent, params int[] ids) → Task<HttpResponseMessage> · ← 12
- `L38` **method** `ItemSetTests.Row`(int? ParentId, bool IsActive, int TenantId, string? Attributes, string? UpdatedBy, DateTime? UpdatedAt)> ItemSetTests.Row(int id) → Task<(int? · ← 22
- `L47` **method** `ItemSetTests.SelectParents`(int? A, int? B)> ItemSetTests.SelectParents(int a, int b) → Task<(int? · ← 2
- `L69` **method** `ItemSetTests.ConcurrentCrossMovesCannotCreateCycle`() → Task · → 2 (ItemSetTests.Move, ItemSetTests.SelectParents)
- `L88` **method** `ItemSetTests.ConcurrentPutAndMoveCannotCreateCycle`() → Task · → 2 (ItemSetTests.Move, ItemSetTests.SelectParents)
- `L109` **method** `ItemSetTests.ReparentResponseNamesOldParentAndRoot`() → Task · → 3 (ItemSetTests.Move, ItemSetTests.Row)
- `L129` **method** `ItemSetTests.ExistingParentLoopIsReportedAsCorruptInsteadOfBlamingNewChild`() → Task · → 2 (ItemSetTests.Move, ItemSetTests.Row)
- `L149` **method** `ItemSetTests.MoveThreeAndDetachOne_ReadsBackTreeAndKeepsAllPieces`() → Task · → 4 (ItemSetTests.CreateSet, ItemSetTests.Move, ItemSetTests.Row)
- `L184` **method** `ItemSetTests.CycleRefusesWholeBatchWithoutMovingAnyRow`() → Task · → 6 (ItemSetTests.CreateSet, ItemSetTests.Move, ItemSetTests.Row)
- `L200` **method** `ItemSetTests.ForeignChildRefusesWholeBatchAndNamesTheId`() → Task · → 5 (ItemSetTests.CreateSet, ItemSetTests.Move, ItemSetTests.Row)
- `L223` **method** `ItemSetTests.SelfMissingAndDuplicateIdsRefuseWholeBatch`() → Task · → 3 (ItemSetTests.CreateSet, ItemSetTests.Move, ItemSetTests.Row)
- `L237` **method** `ItemSetTests.MoveRefusesToExceedConfiguredHierarchyDepth`() → Task · → 4 (ItemSetTests.CreateSet, ItemSetTests.Move, ItemSetTests.Row)
- `L252` **method** `ItemSetTests.InactiveDescendantsDoNotInflateMoveHeight`() → Task · → 3 (ItemSetTests.Move, ItemSetTests.Row)
- `L271` **method** `ItemSetTests.DetachWrongParentReturnsNotFoundAndDoesNotChangePiece`() → Task · → 2 (ItemSetTests.CreateSet, ItemSetTests.Row)
- `L282` **method** `ItemSetTests.ForeignParentIsNotFoundForBothRoutes`() → Task · → 2 (ItemSetTests.Move, ItemSetTests.Row)
- `L302` **method** `ItemSetTests.LectorCannotAttachOrDetach`() → Task · → 2 (ItemSetTests.CreateSet, ItemSetTests.Row)
- `L314` **method** `ItemSetTests.MoveAndDetachStampTheActorWithoutChangingInventoryFields`() → Task · → 4 (ItemSetTests.CreateSet, ItemSetTests.Row)
- `L355` **method** `ItemSetTests.FreshHostHasSetAndAccessoryWithTenantSpecificTypeParents`() → Task
- `L382` **method** `ItemSetTests.FreshMigrationLeavesCatalogForStartupSeeder`() → void
- `L409` **method** `ItemSetTests.ExistingCatalogMigrationAddsAndDownRemovesBothKinds`() → void

## Call graph (resolved, in-project)

- `ItemSetTests.ConcurrentCrossMovesCannotCreateCycle()` (Testing/ItemSetTests.cs:69) → ItemSetTests.Move(int parent, params int[] ids)`(L76)`, ItemSetTests.SelectParents(int? A, int? B)> ItemSetTests.SelectParents(int a, int b)`(L78)`
- `ItemSetTests.ConcurrentPutAndMoveCannotCreateCycle()` (Testing/ItemSetTests.cs:88) → ItemSetTests.Move(int parent, params int[] ids)`(L97)`, ItemSetTests.SelectParents(int? A, int? B)> ItemSetTests.SelectParents(int a, int b)`(L99)`
- `ItemSetTests.ReparentResponseNamesOldParentAndRoot()` (Testing/ItemSetTests.cs:109) → ItemSetTests.Move(int parent, params int[] ids)`(L116)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L125)`
- `ItemSetTests.ExistingParentLoopIsReportedAsCorruptInsteadOfBlamingNewChild()` (Testing/ItemSetTests.cs:129) → ItemSetTests.Move(int parent, params int[] ids)`(L141)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L146)`
- `ItemSetTests.MoveThreeAndDetachOne_ReadsBackTreeAndKeepsAllPieces()` (Testing/ItemSetTests.cs:149) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L152)`, ItemSetTests.Move(int parent, params int[] ids)`(L154)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L166)`
- `ItemSetTests.CycleRefusesWholeBatchWithoutMovingAnyRow()` (Testing/ItemSetTests.cs:184) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L188)`, ItemSetTests.Move(int parent, params int[] ids)`(L189)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L195)`
- `ItemSetTests.ForeignChildRefusesWholeBatchAndNamesTheId()` (Testing/ItemSetTests.cs:200) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L203)`, ItemSetTests.Move(int parent, params int[] ids)`(L215)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L218)`
- `ItemSetTests.SelfMissingAndDuplicateIdsRefuseWholeBatch()` (Testing/ItemSetTests.cs:223) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L226)`, ItemSetTests.Move(int parent, params int[] ids)`(L230)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L233)`
- `ItemSetTests.MoveRefusesToExceedConfiguredHierarchyDepth()` (Testing/ItemSetTests.cs:237) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L243)`, ItemSetTests.Move(int parent, params int[] ids)`(L245)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L248)`
- `ItemSetTests.InactiveDescendantsDoNotInflateMoveHeight()` (Testing/ItemSetTests.cs:252) → ItemSetTests.Move(int parent, params int[] ids)`(L265)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L267)`
- `ItemSetTests.DetachWrongParentReturnsNotFoundAndDoesNotChangePiece()` (Testing/ItemSetTests.cs:271) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L274)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L279)`
- `ItemSetTests.ForeignParentIsNotFoundForBothRoutes()` (Testing/ItemSetTests.cs:282) → ItemSetTests.Move(int parent, params int[] ids)`(L296)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L299)`
- `ItemSetTests.LectorCannotAttachOrDetach()` (Testing/ItemSetTests.cs:302) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L305)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L311)`
- `ItemSetTests.MoveAndDetachStampTheActorWithoutChangingInventoryFields()` (Testing/ItemSetTests.cs:314) → ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()`(L317)`, ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)`(L325)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ItemSetTests.Row(int? ParentId, bool IsActive, int TenantId, string? Attributes, …)` ← ItemSetTests.ReparentResponseNamesOldParentAndRoot()`(Testing/ItemSetTests.cs:125)`, ItemSetTests.ExistingParentLoopIsReportedAsCorruptInsteadOfBlamingNewChild()`(Testing/ItemSetTests.cs:146)`, ItemSetTests.MoveThreeAndDetachOne_ReadsBackTreeAndKeepsAllPieces()`(Testing/ItemSetTests.cs:166)`, ItemSetTests.CycleRefusesWholeBatchWithoutMovingAnyRow()`(Testing/ItemSetTests.cs:195)`, ItemSetTests.ForeignChildRefusesWholeBatchAndNamesTheId()`(Testing/ItemSetTests.cs:218)`, ItemSetTests.SelfMissingAndDuplicateIdsRefuseWholeBatch()`(Testing/ItemSetTests.cs:233)` +6 more
- `ItemSetTests.Move(int parent, params int[] ids)` ← ItemSetTests.ConcurrentCrossMovesCannotCreateCycle()`(Testing/ItemSetTests.cs:76)`, ItemSetTests.ConcurrentPutAndMoveCannotCreateCycle()`(Testing/ItemSetTests.cs:97)`, ItemSetTests.ReparentResponseNamesOldParentAndRoot()`(Testing/ItemSetTests.cs:116)`, ItemSetTests.ExistingParentLoopIsReportedAsCorruptInsteadOfBlamingNewChild()`(Testing/ItemSetTests.cs:141)`, ItemSetTests.MoveThreeAndDetachOne_ReadsBackTreeAndKeepsAllPieces()`(Testing/ItemSetTests.cs:154)`, ItemSetTests.CycleRefusesWholeBatchWithoutMovingAnyRow()`(Testing/ItemSetTests.cs:189)` +5 more
- `ItemSetTests.CreateSet(int Id, string Json)> ItemSetTests.CreateSet()` ← ItemSetTests.MoveThreeAndDetachOne_ReadsBackTreeAndKeepsAllPieces()`(Testing/ItemSetTests.cs:152)`, ItemSetTests.CycleRefusesWholeBatchWithoutMovingAnyRow()`(Testing/ItemSetTests.cs:188)`, ItemSetTests.ForeignChildRefusesWholeBatchAndNamesTheId()`(Testing/ItemSetTests.cs:203)`, ItemSetTests.SelfMissingAndDuplicateIdsRefuseWholeBatch()`(Testing/ItemSetTests.cs:226)`, ItemSetTests.MoveRefusesToExceedConfiguredHierarchyDepth()`(Testing/ItemSetTests.cs:243)`, ItemSetTests.DetachWrongParentReturnsNotFoundAndDoesNotChangePiece()`(Testing/ItemSetTests.cs:274)` +2 more
- `ItemSetTests.SelectParents(int? A, int? B)> ItemSetTests.SelectParents(int a, int b)` ← ItemSetTests.ConcurrentCrossMovesCannotCreateCycle()`(Testing/ItemSetTests.cs:78)`, ItemSetTests.ConcurrentPutAndMoveCannotCreateCycle()`(Testing/ItemSetTests.cs:99)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ItemSetTests.cs` — EqualConstraint Is.EqualTo ×51, void Assert.That<HttpStatusCode> ×19, void Assert.That<int?> ×19

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 23}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **44** of 424 call sites (10%). Unresolved ones stay `?`-less and are not guessed.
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
