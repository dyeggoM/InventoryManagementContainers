# AI Inventory — InventoryManagementContainers / Testing/OrganizationImportTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **13 symbols** across **1 file** (13 C#, 0 Python, 0 JS/TS/Vue) · **39 resolved** in-project call edges, 259 unresolved (framework or dynamic). Analyzer states: {'ok': 13}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/OrganizationImportTests.cs` — 267 lines, 13 symbols

- `L16` **type** `OrganizationImportTests` : ApiTestBase — fields: `FreshApiPerTest:bool`
- `L23` **method** `OrganizationImportTests.SendFile`(string route, int? organizationId, HttpClient? client = null, string csv = "DESCRIPCION,SUB CATEGORIA,MARCA,CODIGO\nTARGET IMPORT,BASE TECLADO SENCILLA,YAMAHA,ORG-TEST-001\n", string? corrections = null) → Task<HttpResponseMessage> · ← 12
- `L33` **method** `OrganizationImportTests.Body`(HttpResponseMessage response) → Task<JsonElement> · ← 10
- `L36` **method** `OrganizationImportTests.Print`(string name, HttpResponseMessage response) → Task · → 1 (OrganizationImportTests.OrgClaim) · ← 14
- `L49` **method** `OrganizationImportTests.CorrectionPreviewAndCrossOrganizationImport_KeepDestinationAndBothAuditTrails`() → Task · → 6 (OrganizationImportTests.Body, OrganizationImportTests.SendFile)
- `L109` **method** `OrganizationImportTests.ImportAndPreview_UseOnlyTargetTenant_AuditBoth_AndOverrideDoesNotLeak`() → Task · → 5 (OrganizationImportTests.Body, OrganizationImportTests.Print, OrganizationImportTests.SendFile)
- `L145` **method** `OrganizationImportTests.Validation_MissingUnknownInactive_AndNonAdmin`() → Task · → 8 (OrganizationImportTests.Print, OrganizationImportTests.SendFile)
- `L172` **method** `OrganizationImportTests.ConfigurationAndCodes_AreScopedToDestination`() → Task · → 9 (OrganizationImportTests.Body, OrganizationImportTests.Print, OrganizationImportTests.SendFile)
- `L201` **method** `OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation`() → Task · → 7 (OrganizationImportTests.Body, OrganizationImportTests.OrgClaim, OrganizationImportTests.Print)
- `L229` **method** `OrganizationImportTests.OrgClaim`(string token) → int · ← 2
- `L236` **method** `OrganizationImportTests.ConcurrentSwitches_OnlyOneRotatesTheCookie`() → Task · → 3 (OrganizationImportTests.Body, OrganizationImportTests.Print, OrganizationImportTests.Switch)
- `L245` **local_function** `OrganizationImportTests.Switch` · ← 1

## Call graph (resolved, in-project)

- `OrganizationImportTests.Print(string name, HttpResponseMessage response)` (Testing/OrganizationImportTests.cs:36) → OrganizationImportTests.OrgClaim(string token)`(L42)`
- `OrganizationImportTests.CorrectionPreviewAndCrossOrganizationImport_KeepDestinationAndBothAuditTrails()` (Testing/OrganizationImportTests.cs:49) → OrganizationImportTests.SendFile(string route, int? organizationId, HttpClient? client, string csv, …)`(L55)`, OrganizationImportTests.Body(HttpResponseMessage response)`(L57)`
- `OrganizationImportTests.ImportAndPreview_UseOnlyTargetTenant_AuditBoth_AndOverrideDoesNotLeak()` (Testing/OrganizationImportTests.cs:109) → OrganizationImportTests.SendFile(string route, int? organizationId, HttpClient? client, string csv, …)`(L112)`, OrganizationImportTests.Print(string name, HttpResponseMessage response)`(L113)`, OrganizationImportTests.Body(HttpResponseMessage response)`(L118)`
- `OrganizationImportTests.Validation_MissingUnknownInactive_AndNonAdmin()` (Testing/OrganizationImportTests.cs:145) → OrganizationImportTests.SendFile(string route, int? organizationId, HttpClient? client, string csv, …)`(L150)`, OrganizationImportTests.Print(string name, HttpResponseMessage response)`(L151)`
- `OrganizationImportTests.ConfigurationAndCodes_AreScopedToDestination()` (Testing/OrganizationImportTests.cs:172) → OrganizationImportTests.SendFile(string route, int? organizationId, HttpClient? client, string csv, …)`(L187)`, OrganizationImportTests.Print(string name, HttpResponseMessage response)`(L189)`, OrganizationImportTests.Body(HttpResponseMessage response)`(L193)`
- `OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation()` (Testing/OrganizationImportTests.cs:201) → OrganizationImportTests.Print(string name, HttpResponseMessage response)`(L206)`, OrganizationImportTests.Body(HttpResponseMessage response)`(L212)`, OrganizationImportTests.OrgClaim(string token)`(L213)`
- `OrganizationImportTests.ConcurrentSwitches_OnlyOneRotatesTheCookie()` (Testing/OrganizationImportTests.cs:236) → OrganizationImportTests.Body(HttpResponseMessage response)`(L244)`, OrganizationImportTests.Switch()`(L253)`, OrganizationImportTests.Print(string name, HttpResponseMessage response)`(L254)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `OrganizationImportTests.Body(HttpResponseMessage response)` ← OrganizationImportTests.CorrectionPreviewAndCrossOrganizationImport_KeepDestinationAndBothAuditTrails()`(Testing/OrganizationImportTests.cs:57)`, OrganizationImportTests.ImportAndPreview_UseOnlyTargetTenant_AuditBoth_AndOverrideDoesNotLeak()`(Testing/OrganizationImportTests.cs:118)`, OrganizationImportTests.ConfigurationAndCodes_AreScopedToDestination()`(Testing/OrganizationImportTests.cs:193)`, OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation()`(Testing/OrganizationImportTests.cs:212)`, OrganizationImportTests.ConcurrentSwitches_OnlyOneRotatesTheCookie()`(Testing/OrganizationImportTests.cs:244)`
- `OrganizationImportTests.Print(string name, HttpResponseMessage response)` ← OrganizationImportTests.ImportAndPreview_UseOnlyTargetTenant_AuditBoth_AndOverrideDoesNotLeak()`(Testing/OrganizationImportTests.cs:113)`, OrganizationImportTests.Validation_MissingUnknownInactive_AndNonAdmin()`(Testing/OrganizationImportTests.cs:151)`, OrganizationImportTests.ConfigurationAndCodes_AreScopedToDestination()`(Testing/OrganizationImportTests.cs:189)`, OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation()`(Testing/OrganizationImportTests.cs:206)`, OrganizationImportTests.ConcurrentSwitches_OnlyOneRotatesTheCookie()`(Testing/OrganizationImportTests.cs:254)`
- `OrganizationImportTests.SendFile(string route, int? organizationId, HttpClient? client, string csv, …)` ← OrganizationImportTests.CorrectionPreviewAndCrossOrganizationImport_KeepDestinationAndBothAuditTrails()`(Testing/OrganizationImportTests.cs:55)`, OrganizationImportTests.ImportAndPreview_UseOnlyTargetTenant_AuditBoth_AndOverrideDoesNotLeak()`(Testing/OrganizationImportTests.cs:112)`, OrganizationImportTests.Validation_MissingUnknownInactive_AndNonAdmin()`(Testing/OrganizationImportTests.cs:150)`, OrganizationImportTests.ConfigurationAndCodes_AreScopedToDestination()`(Testing/OrganizationImportTests.cs:187)`
- `OrganizationImportTests.OrgClaim(string token)` ← OrganizationImportTests.Print(string name, HttpResponseMessage response)`(Testing/OrganizationImportTests.cs:42)`, OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation()`(Testing/OrganizationImportTests.cs:213)`
- `OrganizationImportTests.Switch()` ← OrganizationImportTests.ConcurrentSwitches_OnlyOneRotatesTheCookie()`(Testing/OrganizationImportTests.cs:253)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/OrganizationImportTests.cs` — EqualConstraint Is.EqualTo ×42, JsonElement JsonElement.GetProperty ×32, void Assert.That<HttpStatusCode> ×20

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 13}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **39** of 306 call sites (12%). Unresolved ones stay `?`-less and are not guessed.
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
