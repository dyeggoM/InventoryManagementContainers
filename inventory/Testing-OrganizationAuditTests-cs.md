# AI Inventory — InventoryManagementContainers / Testing/OrganizationAuditTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **17 symbols** across **1 file** (17 C#, 0 Python, 0 JS/TS/Vue) · **15 resolved** in-project call edges, 268 unresolved (framework or dynamic). Analyzer states: {'ok': 17}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/OrganizationAuditTests.cs` — 352 lines, 17 symbols

- `L17` **type** `OrganizationAuditTests` : ApiTestBase — fields: `FreshApiPerTest:bool`
- `L23` **method** `OrganizationAuditTests.ItemPut_WithAttachment_IsRefusedBeforeWritingAnyFileOrRow`() → Task · → 2 (OrganizationAuditTests.Listing)
- `L31` **local_function** `OrganizationAuditTests.Listing` · ← 2
- `L73` **method** `OrganizationAuditTests.CrossOrganizationPut_AnswersNotFoundForConstantsAttachmentsAndItems`() → Task
- `L115` **method** `OrganizationAuditTests.RelabellingAConstantIntoSharedOrUnknownGroups_IsRefused`() → Task
- `L135` **method** `OrganizationAuditTests.Switch_IsRecordedInBothOrganizations`() → Task
- `L154` **method** `OrganizationAuditTests.RefreshReuseInPersona_LeavesLiveRoomChainValid`() → Task · → 4 (OrganizationAuditTests.Cookie, OrganizationAuditTests.RefreshWith)
- `L169` **local_function** `OrganizationAuditTests.RefreshWith` · ← 2
- `L189` **method** `OrganizationAuditTests.Cookie`(HttpResponseMessage response) → string · ← 3
- `L192` **method** `OrganizationAuditTests.AttachmentPut_RejectsForeignAndMissingItem_WithoutChangingTheRow`() → Task · → 3 (OrganizationAuditTests.TryPut)
- `L212` **local_function** `OrganizationAuditTests.TryPut` · ← 3
- `L242` **method** `OrganizationAuditTests.ConstantsPut_ForeignGroupDoesNotRevealWhetherRowExists`() → Task · → 5 (OrganizationAuditTests.TryPut)
- `L255` **local_function** `OrganizationAuditTests.TryPut` · ← 5
- `L279` **method** `OrganizationAuditTests.AuditGuardThrow_LeavesNoOpenTransaction`() → Task
- `L305` **method** `OrganizationAuditTests.Switch_CommittedRefreshRowWorksOnNextRefresh`() → Task · → 1 (OrganizationAuditTests.Cookie)
- `L328` **method** `OrganizationAuditTests.WriteScope_NestedSameDestinationRestoresPrevious_AndRejectsDifferentDestination`() → void

## Call graph (resolved, in-project)

- `OrganizationAuditTests.ItemPut_WithAttachment_IsRefusedBeforeWritingAnyFileOrRow()` (Testing/OrganizationAuditTests.cs:23) → OrganizationAuditTests.Listing(string path)`(L34)`
- `OrganizationAuditTests.RefreshReuseInPersona_LeavesLiveRoomChainValid()` (Testing/OrganizationAuditTests.cs:154) → OrganizationAuditTests.Cookie(HttpResponseMessage response)`(L160)`, OrganizationAuditTests.RefreshWith(string cookie)`(L175)`
- `OrganizationAuditTests.AttachmentPut_RejectsForeignAndMissingItem_WithoutChangingTheRow()` (Testing/OrganizationAuditTests.cs:192) → OrganizationAuditTests.TryPut(int itemId)`(L220)`
- `OrganizationAuditTests.ConstantsPut_ForeignGroupDoesNotRevealWhetherRowExists()` (Testing/OrganizationAuditTests.cs:242) → OrganizationAuditTests.TryPut(int id, string group)`(L263)`
- `OrganizationAuditTests.Switch_CommittedRefreshRowWorksOnNextRefresh()` (Testing/OrganizationAuditTests.cs:305) → OrganizationAuditTests.Cookie(HttpResponseMessage response)`(L310)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `OrganizationAuditTests.Cookie(HttpResponseMessage response)` ← OrganizationAuditTests.RefreshReuseInPersona_LeavesLiveRoomChainValid()`(Testing/OrganizationAuditTests.cs:160)`, OrganizationAuditTests.Switch_CommittedRefreshRowWorksOnNextRefresh()`(Testing/OrganizationAuditTests.cs:310)`
- `OrganizationAuditTests.Listing(string path)` ← OrganizationAuditTests.ItemPut_WithAttachment_IsRefusedBeforeWritingAnyFileOrRow()`(Testing/OrganizationAuditTests.cs:34)`
- `OrganizationAuditTests.RefreshWith(string cookie)` ← OrganizationAuditTests.RefreshReuseInPersona_LeavesLiveRoomChainValid()`(Testing/OrganizationAuditTests.cs:175)`
- `OrganizationAuditTests.TryPut(int itemId)` ← OrganizationAuditTests.AttachmentPut_RejectsForeignAndMissingItem_WithoutChangingTheRow()`(Testing/OrganizationAuditTests.cs:220)`
- `OrganizationAuditTests.TryPut(int id, string group)` ← OrganizationAuditTests.ConstantsPut_ForeignGroupDoesNotRevealWhetherRowExists()`(Testing/OrganizationAuditTests.cs:263)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/OrganizationAuditTests.cs` — EqualConstraint Is.EqualTo ×36, IServiceScope IServiceProvider.CreateScope ×14, ApplicationContext IServiceProvider.GetRequiredService<ApplicationContext> ×14

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 17}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **15** of 296 call sites (5%). Unresolved ones stay `?`-less and are not guessed.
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
