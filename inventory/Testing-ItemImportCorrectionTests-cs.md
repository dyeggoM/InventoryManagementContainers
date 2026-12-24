# AI Inventory — InventoryManagementContainers / Testing/ItemImportCorrectionTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **19 symbols** across **1 file** (19 C#, 0 Python, 0 JS/TS/Vue) · **35 resolved** in-project call edges, 371 unresolved (framework or dynamic). Analyzer states: {'ok': 19}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ItemImportCorrectionTests.cs` — 358 lines, 19 symbols

- `L13` **type** `ItemImportCorrectionTests` : ApiTestBase — fields: `FreshApiPerTest:bool`
- `L17` **method** `ItemImportCorrectionTests.Send`(string route, string? corrections = null, byte[]? workbook = null) → Task<HttpResponseMessage> · ← 10
- `L27` **method** `ItemImportCorrectionTests.PreviewWith`(string? corrections = null, byte[]? workbook = null) → Task<JsonElement> · → 1 (ItemImportCorrectionTests.Send) · ← 18
- `L34` **method** `ItemImportCorrectionTests.RawAndHeaders_AreSourceSpecificAndGreenHasNoRaw`() → Task · → 1 (ItemImportCorrectionTests.PreviewWith)
- `L46` **method** `ItemImportCorrectionTests.CorrectedDescription_RejudgesAndImportsIntoCorrectGroup`() → Task · → 3 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.Send)
- `L85` **method** `ItemImportCorrectionTests.UnknownAndMalformedCorrections_LeaveVerdictsUntouched`() → Task · → 3 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.Send)
- `L106` **method** `ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest`() → Task · → 4 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.Send, ItemImportCorrectionTests.TwoSheetWorkbook)
- `L137` **method** `ItemImportCorrectionTests.SourceQualifiedCorrection_OnlyChangesItsSheet`() → Task · → 3 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.TwoSheetWorkbook)
- `L154` **method** `ItemImportCorrectionTests.TwoSheetWorkbook`() → byte[] · → 5 (ItemImportCorrectionTests.Add) · ← 2
- `L159` **local_function** `ItemImportCorrectionTests.Add` · ← 5
- `L203` **method** `ItemImportCorrectionTests.InvalidField_ReportsCorrectionSeparately`() → Task · → 1 (ItemImportCorrectionTests.PreviewWith)
- `L211` **method** `ItemImportCorrectionTests.DuplicateCode_OnlyFreeCorrectionClearsRed`() → Task · → 3 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.Send)
- `L240` **method** `ItemImportCorrectionTests.Limits_RejectExcessEntriesAndOversizedFieldsOnBothRoutes`() → Task · → 1 (ItemImportCorrectionTests.Send)
- `L255` **method** `ItemImportCorrectionTests.ExtraAttribute_MergesWithFileAttributesOnImport`() → Task · → 2 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.Send)
- `L280` **method** `ItemImportCorrectionTests.AttributeDescription_RepairsMissingDescription`() → Task · → 2 (ItemImportCorrectionTests.PreviewWith)
- `L299` **method** `ItemImportCorrectionTests.NullKeepsAndEmptyRemovesFileAttribute`(string? replacement, bool retained) → Task · → 2 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.Send)
- `L320` **method** `ItemImportCorrectionTests.ConflictingAttributeCode_ReportsIssueAndStoresExplicitCode`() → Task · → 3 (ItemImportCorrectionTests.PreviewWith, ItemImportCorrectionTests.Send)
- `L342` **method** `ItemImportCorrectionTests.AttributeBounds_RejectOnBothRoutes`() → Task · → 1 (ItemImportCorrectionTests.Send)

## Call graph (resolved, in-project)

- `ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)` (Testing/ItemImportCorrectionTests.cs:27) → ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L29)`
- `ItemImportCorrectionTests.RawAndHeaders_AreSourceSpecificAndGreenHasNoRaw()` (Testing/ItemImportCorrectionTests.cs:34) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L37)`
- `ItemImportCorrectionTests.CorrectedDescription_RejudgesAndImportsIntoCorrectGroup()` (Testing/ItemImportCorrectionTests.cs:46) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L49)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L66)`
- `ItemImportCorrectionTests.UnknownAndMalformedCorrections_LeaveVerdictsUntouched()` (Testing/ItemImportCorrectionTests.cs:85) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L88)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L99)`
- `ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest()` (Testing/ItemImportCorrectionTests.cs:106) → ItemImportCorrectionTests.TwoSheetWorkbook()`(L109)`, ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L110)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L126)`
- `ItemImportCorrectionTests.SourceQualifiedCorrection_OnlyChangesItsSheet()` (Testing/ItemImportCorrectionTests.cs:137) → ItemImportCorrectionTests.TwoSheetWorkbook()`(L140)`, ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L141)`
- `ItemImportCorrectionTests.TwoSheetWorkbook()` (Testing/ItemImportCorrectionTests.cs:154) → ItemImportCorrectionTests.Add(ZipArchive zip, string path, string xml)`(L164)`
- `ItemImportCorrectionTests.InvalidField_ReportsCorrectionSeparately()` (Testing/ItemImportCorrectionTests.cs:203) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L206)`
- `ItemImportCorrectionTests.DuplicateCode_OnlyFreeCorrectionClearsRed()` (Testing/ItemImportCorrectionTests.cs:211) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L214)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L231)`
- `ItemImportCorrectionTests.Limits_RejectExcessEntriesAndOversizedFieldsOnBothRoutes()` (Testing/ItemImportCorrectionTests.cs:240) → ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L249)`
- `ItemImportCorrectionTests.ExtraAttribute_MergesWithFileAttributesOnImport()` (Testing/ItemImportCorrectionTests.cs:255) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L258)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L267)`
- `ItemImportCorrectionTests.AttributeDescription_RepairsMissingDescription()` (Testing/ItemImportCorrectionTests.cs:280) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L283)`
- `ItemImportCorrectionTests.NullKeepsAndEmptyRemovesFileAttribute(string? replacement, bool retained)` (Testing/ItemImportCorrectionTests.cs:299) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L303)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L310)`
- `ItemImportCorrectionTests.ConflictingAttributeCode_ReportsIssueAndStoresExplicitCode()` (Testing/ItemImportCorrectionTests.cs:320) → ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(L323)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L333)`
- `ItemImportCorrectionTests.AttributeBounds_RejectOnBothRoutes()` (Testing/ItemImportCorrectionTests.cs:342) → ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(L352)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)` ← ItemImportCorrectionTests.RawAndHeaders_AreSourceSpecificAndGreenHasNoRaw()`(Testing/ItemImportCorrectionTests.cs:37)`, ItemImportCorrectionTests.CorrectedDescription_RejudgesAndImportsIntoCorrectGroup()`(Testing/ItemImportCorrectionTests.cs:49)`, ItemImportCorrectionTests.UnknownAndMalformedCorrections_LeaveVerdictsUntouched()`(Testing/ItemImportCorrectionTests.cs:88)`, ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest()`(Testing/ItemImportCorrectionTests.cs:110)`, ItemImportCorrectionTests.SourceQualifiedCorrection_OnlyChangesItsSheet()`(Testing/ItemImportCorrectionTests.cs:141)`, ItemImportCorrectionTests.InvalidField_ReportsCorrectionSeparately()`(Testing/ItemImportCorrectionTests.cs:206)` +5 more
- `ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)` ← ItemImportCorrectionTests.PreviewWith(string? corrections, byte[]? workbook)`(Testing/ItemImportCorrectionTests.cs:29)`, ItemImportCorrectionTests.CorrectedDescription_RejudgesAndImportsIntoCorrectGroup()`(Testing/ItemImportCorrectionTests.cs:66)`, ItemImportCorrectionTests.UnknownAndMalformedCorrections_LeaveVerdictsUntouched()`(Testing/ItemImportCorrectionTests.cs:99)`, ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest()`(Testing/ItemImportCorrectionTests.cs:126)`, ItemImportCorrectionTests.DuplicateCode_OnlyFreeCorrectionClearsRed()`(Testing/ItemImportCorrectionTests.cs:231)`, ItemImportCorrectionTests.Limits_RejectExcessEntriesAndOversizedFieldsOnBothRoutes()`(Testing/ItemImportCorrectionTests.cs:249)` +4 more
- `ItemImportCorrectionTests.TwoSheetWorkbook()` ← ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest()`(Testing/ItemImportCorrectionTests.cs:109)`, ItemImportCorrectionTests.SourceQualifiedCorrection_OnlyChangesItsSheet()`(Testing/ItemImportCorrectionTests.cs:140)`
- `ItemImportCorrectionTests.Add(ZipArchive zip, string path, string xml)` ← ItemImportCorrectionTests.TwoSheetWorkbook()`(Testing/ItemImportCorrectionTests.cs:164)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ItemImportCorrectionTests.cs` — JsonElement JsonElement.GetProperty ×71, string? JsonElement.GetString ×44, EqualConstraint Is.EqualTo ×29

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 19}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **35** of 437 call sites (8%). Unresolved ones stay `?`-less and are not guessed.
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
