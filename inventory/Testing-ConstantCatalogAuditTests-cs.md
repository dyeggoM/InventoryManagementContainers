# AI Inventory — InventoryManagementContainers / Testing/ConstantCatalogAuditTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **13 symbols** across **1 file** (13 C#, 0 Python, 0 JS/TS/Vue) · **16 resolved** in-project call edges, 627 unresolved (framework or dynamic). Analyzer states: {'ok': 13}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ConstantCatalogAuditTests.cs` — 408 lines, 13 symbols

- `L13` **type** `ConstantCatalogAuditTests` : ApiTestBase — fields: `FreshApiPerTest:bool`
- `L17` **method** `ConstantCatalogAuditTests.BrandAttributeId`() → int · ← 16
- `L25` **method** `ConstantCatalogAuditTests.Import_MarksAnUnknownBrandRed_AndWritesNothing`() → Task
- `L63` **method** `ConstantCatalogAuditTests.ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten`() → Task
- `L113` **method** `ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator`() → Task · → 2 (ConstantCatalogAuditTests.BrandAttributeId)
- `L150` **method** `ConstantCatalogAuditTests.TwoSimultaneousConstantCreates_NameTheSameCodeOnce`() → Task · → 2 (ConstantCatalogAuditTests.BrandAttributeId)
- `L178` **method** `ConstantCatalogAuditTests.TwoCodesMayNotShareALabel`() → Task · → 6 (ConstantCatalogAuditTests.BrandAttributeId)
- `L205` **method** `ConstantCatalogAuditTests.PutWithoutTheAttributeBag_KeepsTheOnesTheItemHad`() → Task
- `L231` **method** `ConstantCatalogAuditTests.AValueSpelledAsALabel_IsStoredAsItsCode`() → Task · → 2 (ConstantCatalogAuditTests.BrandAttributeId)
- `L269` **method** `ConstantCatalogAuditTests.DeletingAConstantInUse_IsRefusedUntilTheItemsLetItGo`() → Task · → 2 (ConstantCatalogAuditTests.BrandAttributeId)
- `L338` **method** `ConstantCatalogAuditTests.DeletingAnAttributeWhoseKeyIsInUse_IsRefused`() → Task · → 2 (ConstantCatalogAuditTests.BrandAttributeId)
- `L365` **method** `ConstantCatalogAuditTests.Activate_RefusesAnArchiveWithUnknownAttributes_AndKeepsItArchived`() → Task

## Call graph (resolved, in-project)

- `ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator()` (Testing/ConstantCatalogAuditTests.cs:113) → ConstantCatalogAuditTests.BrandAttributeId()`(L119)`
- `ConstantCatalogAuditTests.TwoSimultaneousConstantCreates_NameTheSameCodeOnce()` (Testing/ConstantCatalogAuditTests.cs:150) → ConstantCatalogAuditTests.BrandAttributeId()`(L163)`
- `ConstantCatalogAuditTests.TwoCodesMayNotShareALabel()` (Testing/ConstantCatalogAuditTests.cs:178) → ConstantCatalogAuditTests.BrandAttributeId()`(L184)`
- `ConstantCatalogAuditTests.AValueSpelledAsALabel_IsStoredAsItsCode()` (Testing/ConstantCatalogAuditTests.cs:231) → ConstantCatalogAuditTests.BrandAttributeId()`(L237)`
- `ConstantCatalogAuditTests.DeletingAConstantInUse_IsRefusedUntilTheItemsLetItGo()` (Testing/ConstantCatalogAuditTests.cs:269) → ConstantCatalogAuditTests.BrandAttributeId()`(L332)`
- `ConstantCatalogAuditTests.DeletingAnAttributeWhoseKeyIsInUse_IsRefused()` (Testing/ConstantCatalogAuditTests.cs:338) → ConstantCatalogAuditTests.BrandAttributeId()`(L348)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ConstantCatalogAuditTests.BrandAttributeId()` ← ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator()`(Testing/ConstantCatalogAuditTests.cs:119)`, ConstantCatalogAuditTests.TwoSimultaneousConstantCreates_NameTheSameCodeOnce()`(Testing/ConstantCatalogAuditTests.cs:163)`, ConstantCatalogAuditTests.TwoCodesMayNotShareALabel()`(Testing/ConstantCatalogAuditTests.cs:184)`, ConstantCatalogAuditTests.AValueSpelledAsALabel_IsStoredAsItsCode()`(Testing/ConstantCatalogAuditTests.cs:237)`, ConstantCatalogAuditTests.DeletingAConstantInUse_IsRefusedUntilTheItemsLetItGo()`(Testing/ConstantCatalogAuditTests.cs:332)`, ConstantCatalogAuditTests.DeletingAnAttributeWhoseKeyIsInUse_IsRefused()`(Testing/ConstantCatalogAuditTests.cs:348)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ConstantCatalogAuditTests.cs` — EqualConstraint Is.EqualTo ×77, JsonElement JsonElement.GetProperty ×59, void Assert.That<HttpStatusCode> ×44

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 13}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **16** of 701 call sites (2%). Unresolved ones stay `?`-less and are not guessed.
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
