# AI Inventory — InventoryManagementContainers / Testing/ApiTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **35 symbols** across **1 file** (35 C#, 0 Python, 0 JS/TS/Vue) · **180 resolved** in-project call edges, 1024 unresolved (framework or dynamic). Analyzer states: {'ok': 35}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ApiTests.cs` — 721 lines, 35 symbols

- `L15` **type** `ApiTests` : ApiTestBase
- `L17` **method** `ApiTests.Unique`(string prefix) → string · ← 76
- `L19` **method** `ApiTests.PostItem`(string label, int? parentId = null, string? attributes = null) → Task<JsonElement> · ← 80
- `L35` **method** `ApiTests.GetItems_ReturnsARootTreeAndPanels`() → Task · → 4 (ApiTests.PostItem, ApiTests.Unique)
- `L65` **method** `ApiTests.PostAndGetById_ReturnTheRecordWithItsChildren`() → Task · → 8 (ApiTests.PostItem, ApiTests.Unique)
- `L83` **method** `ApiTests.PutItem_UpdatesTheAttributesTheFormSends`() → Task · → 4 (ApiTests.PostItem, ApiTests.Unique)
- `L111` **method** `ApiTests.PutItem_CannotSetAChildAsItsParent_AndTreeRemainsReadable`() → Task · → 8 (ApiTests.PostItem, ApiTests.Unique)
- `L141` **method** `ApiTests.DeleteItem_TakesItOutOfTheList`() → Task · → 4 (ApiTests.PostItem, ApiTests.Unique)
- `L157` **method** `ApiTests.PostAttachment_StoresTheFileAndServesTheSameBytesBack`() → Task · → 6 (ApiTests.Png, ApiTests.PostItem, ApiTests.Unique)
- `L199` **method** `ApiTests.AttachmentCount_FollowsTheFilesTheRecordCarries`() → Task · → 10 (ApiTests.Png, ApiTests.PostItem, ApiTests.TreeAttachmentCount, ApiTests.Unique)
- `L220` **method** `ApiTests.DeleteAttachment_RemovesTheRowAndTheFile`() → Task · → 6 (ApiTests.Png, ApiTests.PostItem, ApiTests.Unique)
- `L250` **method** `ApiTests.GetConstants_ReturnsTheSeededCatalogueWithDataTypes`() → Task
- `L287` **method** `ApiTests.PostItem_WithoutALabel_IsRejected`() → Task
- `L303` **method** `ApiTests.GetItemById_UnknownId_Returns404`() → Task
- `L311` **method** `ApiTests.PutItem_WithAMismatchedId_Returns400`() → Task · → 4 (ApiTests.PostItem, ApiTests.Unique)
- `L330` **method** `ApiTests.DeleteItem_AlsoDeletesItsAttachmentsAndFiles`() → Task · → 6 (ApiTests.Png, ApiTests.PostItem, ApiTests.Unique)
- `L362` **method** `ApiTests.GetAttachmentFile_SupportsARangeRequest`() → Task · → 6 (ApiTests.Png, ApiTests.PostItem, ApiTests.Unique)
- `L393` **method** `ApiTests.GetAttachmentsByItem_ReturnsTheRows_OrNoContent`() → Task · → 8 (ApiTests.PostItem, ApiTests.Unique)
- `L420` **method** `ApiTests.GetConstantsByGroup_ReturnsOnlyThatGroup`() → Task
- `L431` **method** `ApiTests.PostItem_WithALabelBeyondTheColumn_IsRejected`() → Task
- `L447` **method** `ApiTests.PostAttachment_WithoutAPayload_IsRejected`() → Task · → 4 (ApiTests.PostItem, ApiTests.Unique)
- `L464` **method** `ApiTests.PostAttachmentMultipart_StoresTheFileAndServesItBack`() → Task · → 6 (ApiTests.Png, ApiTests.PostItem, ApiTests.Unique)
- `L499` **method** `ApiTests.PostAttachmentMultipart_WithoutAFile_IsRejected`() → Task · → 4 (ApiTests.PostItem, ApiTests.Unique)
- `L516` **method** `ApiTests.PostAttachmentMultipart_AboveTheLimit_IsRejected`() → Task · → 4 (ApiTests.PostItem, ApiTests.Unique)
- `L541` **method** `ApiTests.TreeAttachmentCount`(int itemId) → Task<int> · → 2 (ApiTests.FindCount) · ← 4
- `L547` **method** `ApiTests.FindCount`(JsonElement nodes, int itemId) → int · → 2 (ApiTests.FindCount) · ← 4
- `L567` **method** `ApiTests.Png`(int width, int height) → byte[] · ← 12
- `L576` **method** `ApiTests.GetItems_SurvivesAThreeNodeCycleThatReachedTheDatabase`() → Task · → 14 (ApiTests.CollectIds, ApiTests.PostItem, ApiTests.Unique)
- `L604` **method** `ApiTests.GetItems_RendersTheParentOfAChild`() → Task · → 8 (ApiTests.PostItem, ApiTests.Unique)
- `L621` **method** `ApiTests.DeleteItem_WithChildrenReturnsConflictAndLeavesTheTreeIntact`() → Task · → 12 (ApiTests.PostItem, ApiTests.Unique)
- `L640` **method** `ApiTests.PutItem_RejectsSelfParentAndThreeNodeCycle`() → Task · → 12 (ApiTests.PostItem, ApiTests.Unique)
- `L653` **method** `ApiTests.PutItem_RejectsFourNodeCycleAndMovingSubtreeUnderItsDescendant`() → Task · → 16 (ApiTests.PostItem, ApiTests.Unique)
- `L667` **method** `ApiTests.ItemDepth_DefaultLimitAcceptsDiegosNineLevelChainAndRejectsThirteen`() → Task · → 4 (ApiTests.PostItem)
- `L692` **method** `ApiTests.PutItem_RejectsMovingSubtreePastMaximumDepth`() → Task · → 16 (ApiTests.PostItem, ApiTests.Unique)
- `L710` **method** `ApiTests.CollectIds`(JsonElement nodes, List<int> ids) → void · → 2 (ApiTests.CollectIds) · ← 4

## Call graph (resolved, in-project)

- `ApiTests.GetItems_ReturnsARootTreeAndPanels()` (Testing/ApiTests.cs:35) → ApiTests.Unique(string prefix)`(L38)`, ApiTests.PostItem(string label, int? parentId, string? attributes)`(L39)`
- `ApiTests.PostAndGetById_ReturnTheRecordWithItsChildren()` (Testing/ApiTests.cs:65) → ApiTests.Unique(string prefix)`(L68)`, ApiTests.PostItem(string label, int? parentId, string? attributes)`(L69)`
- `ApiTests.PutItem_UpdatesTheAttributesTheFormSends()` (Testing/ApiTests.cs:83) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L86)`, ApiTests.Unique(string prefix)`(L86)`
- `ApiTests.PutItem_CannotSetAChildAsItsParent_AndTreeRemainsReadable()` (Testing/ApiTests.cs:111) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L114)`, ApiTests.Unique(string prefix)`(L114)`
- `ApiTests.DeleteItem_TakesItOutOfTheList()` (Testing/ApiTests.cs:141) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L144)`, ApiTests.Unique(string prefix)`(L144)`
- `ApiTests.PostAttachment_StoresTheFileAndServesTheSameBytesBack()` (Testing/ApiTests.cs:157) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L160)`, ApiTests.Unique(string prefix)`(L160)`, ApiTests.Png(int width, int height)`(L162)`
- `ApiTests.AttachmentCount_FollowsTheFilesTheRecordCarries()` (Testing/ApiTests.cs:199) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L202)`, ApiTests.Unique(string prefix)`(L202)`, ApiTests.TreeAttachmentCount(int itemId)`(L205)`, ApiTests.Png(int width, int height)`(L213)`
- `ApiTests.DeleteAttachment_RemovesTheRowAndTheFile()` (Testing/ApiTests.cs:220) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L223)`, ApiTests.Unique(string prefix)`(L223)`, ApiTests.Png(int width, int height)`(L231)`
- `ApiTests.PutItem_WithAMismatchedId_Returns400()` (Testing/ApiTests.cs:311) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L314)`, ApiTests.Unique(string prefix)`(L314)`
- `ApiTests.DeleteItem_AlsoDeletesItsAttachmentsAndFiles()` (Testing/ApiTests.cs:330) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L333)`, ApiTests.Unique(string prefix)`(L333)`, ApiTests.Png(int width, int height)`(L341)`
- `ApiTests.GetAttachmentFile_SupportsARangeRequest()` (Testing/ApiTests.cs:362) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L365)`, ApiTests.Unique(string prefix)`(L365)`, ApiTests.Png(int width, int height)`(L367)`
- `ApiTests.GetAttachmentsByItem_ReturnsTheRows_OrNoContent()` (Testing/ApiTests.cs:393) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L396)`, ApiTests.Unique(string prefix)`(L396)`
- `ApiTests.PostAttachment_WithoutAPayload_IsRejected()` (Testing/ApiTests.cs:447) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L450)`, ApiTests.Unique(string prefix)`(L450)`
- `ApiTests.PostAttachmentMultipart_StoresTheFileAndServesItBack()` (Testing/ApiTests.cs:464) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L467)`, ApiTests.Unique(string prefix)`(L467)`, ApiTests.Png(int width, int height)`(L469)`
- `ApiTests.PostAttachmentMultipart_WithoutAFile_IsRejected()` (Testing/ApiTests.cs:499) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L502)`, ApiTests.Unique(string prefix)`(L502)`
- `ApiTests.PostAttachmentMultipart_AboveTheLimit_IsRejected()` (Testing/ApiTests.cs:516) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L519)`, ApiTests.Unique(string prefix)`(L519)`
- `ApiTests.TreeAttachmentCount(int itemId)` (Testing/ApiTests.cs:541) → ApiTests.FindCount(JsonElement nodes, int itemId)`(L544)`
- `ApiTests.FindCount(JsonElement nodes, int itemId)` (Testing/ApiTests.cs:547) → ApiTests.FindCount(JsonElement nodes, int itemId)`(L559)`
- `ApiTests.GetItems_SurvivesAThreeNodeCycleThatReachedTheDatabase()` (Testing/ApiTests.cs:576) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L579)`, ApiTests.Unique(string prefix)`(L579)`, ApiTests.CollectIds(JsonElement nodes, List<int> ids)`(L599)`
- `ApiTests.GetItems_RendersTheParentOfAChild()` (Testing/ApiTests.cs:604) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L607)`, ApiTests.Unique(string prefix)`(L607)`
- `ApiTests.DeleteItem_WithChildrenReturnsConflictAndLeavesTheTreeIntact()` (Testing/ApiTests.cs:621) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L624)`, ApiTests.Unique(string prefix)`(L624)`
- `ApiTests.PutItem_RejectsSelfParentAndThreeNodeCycle()` (Testing/ApiTests.cs:640) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L643)`, ApiTests.Unique(string prefix)`(L643)`
- `ApiTests.PutItem_RejectsFourNodeCycleAndMovingSubtreeUnderItsDescendant()` (Testing/ApiTests.cs:653) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L656)`, ApiTests.Unique(string prefix)`(L656)`
- `ApiTests.ItemDepth_DefaultLimitAcceptsDiegosNineLevelChainAndRejectsThirteen()` (Testing/ApiTests.cs:667) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L675)`
- `ApiTests.PutItem_RejectsMovingSubtreePastMaximumDepth()` (Testing/ApiTests.cs:692) → ApiTests.PostItem(string label, int? parentId, string? attributes)`(L695)`, ApiTests.Unique(string prefix)`(L695)`
- `ApiTests.CollectIds(JsonElement nodes, List<int> ids)` (Testing/ApiTests.cs:710) → ApiTests.CollectIds(JsonElement nodes, List<int> ids)`(L717)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ApiTests.PostItem(string label, int? parentId, string? attributes)` ← ApiTests.GetItems_ReturnsARootTreeAndPanels()`(Testing/ApiTests.cs:39)`, ApiTests.PostAndGetById_ReturnTheRecordWithItsChildren()`(Testing/ApiTests.cs:69)`, ApiTests.PutItem_UpdatesTheAttributesTheFormSends()`(Testing/ApiTests.cs:86)`, ApiTests.PutItem_CannotSetAChildAsItsParent_AndTreeRemainsReadable()`(Testing/ApiTests.cs:114)`, ApiTests.DeleteItem_TakesItOutOfTheList()`(Testing/ApiTests.cs:144)`, ApiTests.PostAttachment_StoresTheFileAndServesTheSameBytesBack()`(Testing/ApiTests.cs:160)` +17 more
- `ApiTests.Unique(string prefix)` ← ApiTests.GetItems_ReturnsARootTreeAndPanels()`(Testing/ApiTests.cs:38)`, ApiTests.PostAndGetById_ReturnTheRecordWithItsChildren()`(Testing/ApiTests.cs:68)`, ApiTests.PutItem_UpdatesTheAttributesTheFormSends()`(Testing/ApiTests.cs:86)`, ApiTests.PutItem_CannotSetAChildAsItsParent_AndTreeRemainsReadable()`(Testing/ApiTests.cs:114)`, ApiTests.DeleteItem_TakesItOutOfTheList()`(Testing/ApiTests.cs:144)`, ApiTests.PostAttachment_StoresTheFileAndServesTheSameBytesBack()`(Testing/ApiTests.cs:160)` +16 more
- `ApiTests.Png(int width, int height)` ← ApiTests.PostAttachment_StoresTheFileAndServesTheSameBytesBack()`(Testing/ApiTests.cs:162)`, ApiTests.AttachmentCount_FollowsTheFilesTheRecordCarries()`(Testing/ApiTests.cs:213)`, ApiTests.DeleteAttachment_RemovesTheRowAndTheFile()`(Testing/ApiTests.cs:231)`, ApiTests.DeleteItem_AlsoDeletesItsAttachmentsAndFiles()`(Testing/ApiTests.cs:341)`, ApiTests.GetAttachmentFile_SupportsARangeRequest()`(Testing/ApiTests.cs:367)`, ApiTests.PostAttachmentMultipart_StoresTheFileAndServesItBack()`(Testing/ApiTests.cs:469)`
- `ApiTests.FindCount(JsonElement nodes, int itemId)` ← ApiTests.TreeAttachmentCount(int itemId)`(Testing/ApiTests.cs:544)`, ApiTests.FindCount(JsonElement nodes, int itemId)`(Testing/ApiTests.cs:559)`
- `ApiTests.CollectIds(JsonElement nodes, List<int> ids)` ← ApiTests.GetItems_SurvivesAThreeNodeCycleThatReachedTheDatabase()`(Testing/ApiTests.cs:599)`, ApiTests.CollectIds(JsonElement nodes, List<int> ids)`(Testing/ApiTests.cs:717)`
- `ApiTests.TreeAttachmentCount(int itemId)` ← ApiTests.AttachmentCount_FollowsTheFilesTheRecordCarries()`(Testing/ApiTests.cs:205)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ApiTests.cs` — JsonElement JsonElement.GetProperty ×176, EqualConstraint Is.EqualTo ×105, int JsonElement.GetInt32 ×102

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 35}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **180** of 1208 call sites (14%). Unresolved ones stay `?`-less and are not guessed.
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
