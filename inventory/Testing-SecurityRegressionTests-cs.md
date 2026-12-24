# AI Inventory — InventoryManagementContainers / Testing/SecurityRegressionTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **19 symbols** across **1 file** (19 C#, 0 Python, 0 JS/TS/Vue) · **16 resolved** in-project call edges, 538 unresolved (framework or dynamic). Analyzer states: {'ok': 19}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/SecurityRegressionTests.cs` — 443 lines, 19 symbols

- `L21` **type** `SecurityRegressionTests` : ApiTestBase — fields: `SignsInAtStartup:bool`
- `L25` **method** `SecurityRegressionTests.Upload_ToAMissingRecord_IsRefusedBeforeAnythingIsWrittenToDisk`() → Task
- `L46` **method** `SecurityRegressionTests.Upload_DoesNotKeepAClientSuppliedHostileExtension`() → Task
- `L70` **method** `SecurityRegressionTests.Logs_RejectsASegmentThatIsNotADate`() → Task
- `L86` **method** `SecurityRegressionTests.RefreshTokenReuse_KillsTheWholeFamily_NotOnlyTheRetiredToken`() → Task
- `L111` **method** `SecurityRegressionTests.Delete_ReachedTheRowBehindTheQueryFilter_SoASoftDeletedRowCanBeRemovedForGood`() → Task
- `L131` **method** `SecurityRegressionTests.JsonUpload_ToAMissingRecord_IsRefusedBeforeTheFileIsWritten`() → Task
- `L148` **method** `SecurityRegressionTests.JsonUpload_WhenTheInsertFails_RemovesTheFileItJustWrote`() → Task
- `L179` **method** `SecurityRegressionTests.SecondDelete_OfAParentWithLiveChildren_DoesNotAnswer500`() → Task · → 4 (SecurityRegressionTests.CreateConstant)
- `L197` **method** `SecurityRegressionTests.Logs_ReturnsTheFileTheWriterActuallyCreates`() → Task
- `L219` **method** `SecurityRegressionTests.SharedVocabulary_CannotBeRenamedFilledOrDeletedByAnOrganization`() → Task
- `L248` **method** `SecurityRegressionTests.AnOrganizationCannotBeMintedByAnAdmin_AndAnUnknownGroupIsRefused`() → Task
- `L272` **method** `SecurityRegressionTests.AConstantCannotBeHungFromAnotherOrganizationsParent`() → Task · → 2 (SecurityRegressionTests.CreateConstant)
- `L303` **method** `SecurityRegressionTests.IdentityEventsAtTheSystemTenant_HaveAReaderForTheSuperadmin`() → Task
- `L341` **method** `SecurityRegressionTests.Delete_OfAMissingRow_Is404_AndASuperadminCanDeleteASharedRow`() → Task
- `L369` **method** `SecurityRegressionTests.OrganizationsMigration_DownRuns_AndMigratesForwardAgain`() → void · → 10 (SecurityRegressionTests.Scalar)
- `L418` **method** `SecurityRegressionTests.Scalar`(ApplicationContext context, string sql) → int · ← 10
- `L435` **method** `SecurityRegressionTests.CreateConstant`(HttpClient client, string label, int? parentId) → Task<int> · ← 6

## Call graph (resolved, in-project)

- `SecurityRegressionTests.SecondDelete_OfAParentWithLiveChildren_DoesNotAnswer500()` (Testing/SecurityRegressionTests.cs:179) → SecurityRegressionTests.CreateConstant(HttpClient client, string label, int? parentId)`(L183)`
- `SecurityRegressionTests.AConstantCannotBeHungFromAnotherOrganizationsParent()` (Testing/SecurityRegressionTests.cs:272) → SecurityRegressionTests.CreateConstant(HttpClient client, string label, int? parentId)`(L292)`
- `SecurityRegressionTests.OrganizationsMigration_DownRuns_AndMigratesForwardAgain()` (Testing/SecurityRegressionTests.cs:369) → SecurityRegressionTests.Scalar(ApplicationContext context, string sql)`(L393)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `SecurityRegressionTests.CreateConstant(HttpClient client, string label, int? parentId)` ← SecurityRegressionTests.SecondDelete_OfAParentWithLiveChildren_DoesNotAnswer500()`(Testing/SecurityRegressionTests.cs:183)`, SecurityRegressionTests.AConstantCannotBeHungFromAnotherOrganizationsParent()`(Testing/SecurityRegressionTests.cs:292)`
- `SecurityRegressionTests.Scalar(ApplicationContext context, string sql)` ← SecurityRegressionTests.OrganizationsMigration_DownRuns_AndMigratesForwardAgain()`(Testing/SecurityRegressionTests.cs:393)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/SecurityRegressionTests.cs` — EqualConstraint Is.EqualTo ×72, void Assert.That<HttpStatusCode> ×59, Task<string> HttpContent.ReadAsStringAsync ×34

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 19}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **16** of 614 call sites (2%). Unresolved ones stay `?`-less and are not guessed.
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
