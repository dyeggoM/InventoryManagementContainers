# AI Inventory — InventoryManagementContainers / IMCAPI/Services/ImportSourceReader.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **12 symbols** across **1 file** (12 C#, 0 Python, 0 JS/TS/Vue) · **44 resolved** in-project call edges, 23 unresolved (framework or dynamic). Analyzer states: {'ok': 12}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/ImportSourceReader.cs` — 139 lines, 12 symbols

- `L6` **type** `Services.RawRow`
- `L10` **type** `Services.ImportSourceReader`
- `L12` **method** `Services.ImportSourceReader.ReadSource`(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSource(Stream stream, ImportFormat format, string? sourceName) → List<(string · → 2 (Services.ImportSourceReader.ReadCsv, Services.ImportSourceReader.ReadWorkbook) · ← 1
- `L15` **method** `Services.ImportSourceReader.ReadWorkbook`(string Name, List<RawRow> Rows)> ImportSourceReader.ReadWorkbook(Stream stream) → List<(string · → 1 (Services.ImportSourceReader.ReadSheets) · ← 1
- `L21` **method** `Services.ImportSourceReader.ReadCsv`(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName) → List<(string · → 2 (Services.ImportSourceReader.Normalize, Services.ImportSourceReader.RawRowAt) · ← 1
- `L37` **method** `Services.ImportSourceReader.RawRowAt`(int rowNumber, string sheet, IEnumerable<string?> values) → RawRow? · ← 2
- `L52` **method** `Services.ImportSourceReader.ReadSheets`(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSheets(IExcelDataReader reader) → List<(string · → 1 (Services.ImportSourceReader.RawRowAt) · ← 1
- `L86` **method** `Services.ImportSourceReader.HeaderMap`(IReadOnlyDictionary<string, string> headerCells) → Dictionary<string, · → 2 (Services.ImportSourceReader.Normalize) · ← 4
- `L109` **method** `Services.ImportSourceReader.MapCells`(RawRow row, IReadOnlyDictionary<string, string> header, IReadOnlyList<string> sourceHeader) → RawRow · ← 2
- `L125` **method** `Services.ImportSourceReader.Normalize`(string? value) → string · ← 9
- `L132` **method** `Services.ImportSourceReader.Clean`(string? value) → string · → 1 (Services.ImportSourceReader.Normalize) · ← 6
- `L134` **method** `Services.ImportSourceReader.CleanOrNull`(string? value) → string? · → 1 (Services.ImportSourceReader.Normalize) · ← 17

## Call graph (resolved, in-project)

- `Services.ImportSourceReader.ReadSource(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSource(Stream stream, ImportFormat format, string? sourceName)` (IMCAPI/Services/ImportSourceReader.cs:12) → Services.ImportSourceReader.ReadCsv(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName)`(L13)`, Services.ImportSourceReader.ReadWorkbook(string Name, List<RawRow> Rows)> ImportSourceReader.ReadWorkbook(Stream stream)`(L13)`
- `Services.ImportSourceReader.ReadWorkbook(string Name, List<RawRow> Rows)> ImportSourceReader.ReadWorkbook(Stream stream)` (IMCAPI/Services/ImportSourceReader.cs:15) → Services.ImportSourceReader.ReadSheets(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSheets(IExcelDataReader reader)`(L18)`
- `Services.ImportSourceReader.ReadCsv(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName)` (IMCAPI/Services/ImportSourceReader.cs:21) → Services.ImportSourceReader.Normalize(string? value)`(L23)`, Services.ImportSourceReader.RawRowAt(int rowNumber, string sheet, IEnumerable<string?> values)`(L31)`
- `Services.ImportSourceReader.ReadSheets(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSheets(IExcelDataReader reader)` (IMCAPI/Services/ImportSourceReader.cs:52) → Services.ImportSourceReader.RawRowAt(int rowNumber, string sheet, IEnumerable<string?> values)`(L66)`
- `Services.ImportSourceReader.HeaderMap(IReadOnlyDictionary<string, string> headerCells)` (IMCAPI/Services/ImportSourceReader.cs:86) → Services.ImportSourceReader.Normalize(string? value)`(L91)`
- `Services.ImportSourceReader.Clean(string? value)` (IMCAPI/Services/ImportSourceReader.cs:132) → Services.ImportSourceReader.Normalize(string? value)`(L132)`
- `Services.ImportSourceReader.CleanOrNull(string? value)` (IMCAPI/Services/ImportSourceReader.cs:134) → Services.ImportSourceReader.Normalize(string? value)`(L136)`
- `Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)` (IMCAPI/Services/ItemImporter.cs:73) → Services.ImportSourceReader.ReadSource(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSource(Stream stream, ImportFormat format, string? sourceName)`(L92)`, Services.ImportSourceReader.HeaderMap(IReadOnlyDictionary<string, string> headerCells)`(L110)`, Services.ImportSourceReader.CleanOrNull(string? value)`(L114)`, Services.ImportSourceReader.MapCells(RawRow row, IReadOnlyDictionary<string, string> header, IReadOnlyList<string> sourceHeader)`(L114)`, Services.ImportSourceReader.Clean(string? value)`(L182)`
- `Services.ItemImporter.ImportForTenantAsync(ImportResult Result, string? AuditJson)> ItemImporter.ImportForTenantAsync(Stream stream, int organizationId, int actingOrganizationId, …)` (IMCAPI/Services/ItemImporter.cs:319) → Services.ImportSourceReader.Normalize(string? value)`(L389)`
- `Services.ItemImporter.ItemAttributes(ImportItem source, IReadOnlyDictionary<string, string>? brandCodes)` (IMCAPI/Services/ItemImporter.cs:436) → Services.ImportSourceReader.Clean(string? value)`(L446)`
- `Services.ItemImporter.Same(string? left, string? right)` (IMCAPI/Services/ItemImporter.cs:458) → Services.ImportSourceReader.Normalize(string? value)`(L459)`
- `Services.ItemImporter.ExistingPairsAsync(int?, string)>> ItemImporter.ExistingPairsAsync(int organizationId, CancellationToken cancellationToken)` (IMCAPI/Services/ItemImporter.cs:461) → Services.ImportSourceReader.Normalize(string? value)`(L466)`
- `Services.ItemImporter.BuildSheet(List<(Placement Placement, ImportItem Item)> Rows, int SkippedSections) ItemImporter.BuildSheet(string name, IEnumerable<RawRow> rows, CategoryMap categories, …)` (IMCAPI/Services/ItemImporter.cs:469) → Services.ImportSourceReader.Clean(string? value)`(L479)`, Services.ImportSourceReader.CleanOrNull(string? value)`(L489)`
- `Services.ItemImporter.Judge(string sheet, RawRow row, string description, IReadOnlyDictionary<string, …)` (IMCAPI/Services/ItemImporter.cs:518) → Services.ImportSourceReader.CleanOrNull(string? value)`(L532)`, Services.ImportSourceReader.Clean(string? value)`(L563)`
- `Services.ItemImporter.KnownBrandsAsync(int organizationId, CancellationToken cancellationToken)` (IMCAPI/Services/ItemImporter.cs:592) → Services.ImportSourceReader.Normalize(string? value)`(L603)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.ImportSourceReader.Normalize(string? value)` ← Services.ImportSourceReader.ReadCsv(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName)`(IMCAPI/Services/ImportSourceReader.cs:23)`, Services.ImportSourceReader.HeaderMap(IReadOnlyDictionary<string, string> headerCells)`(IMCAPI/Services/ImportSourceReader.cs:91)`, Services.ImportSourceReader.Clean(string? value)`(IMCAPI/Services/ImportSourceReader.cs:132)`, Services.ImportSourceReader.CleanOrNull(string? value)`(IMCAPI/Services/ImportSourceReader.cs:136)`, Services.ItemImporter.ImportForTenantAsync(ImportResult Result, string? AuditJson)> ItemImporter.ImportForTenantAsync(Stream stream, int organizationId, int actingOrganizationId, …)`(IMCAPI/Services/ItemImporter.cs:389)`, Services.ItemImporter.Same(string? left, string? right)`(IMCAPI/Services/ItemImporter.cs:459)` +2 more
- `Services.ImportSourceReader.Clean(string? value)` ← Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)`(IMCAPI/Services/ItemImporter.cs:182)`, Services.ItemImporter.ItemAttributes(ImportItem source, IReadOnlyDictionary<string, string>? brandCodes)`(IMCAPI/Services/ItemImporter.cs:446)`, Services.ItemImporter.BuildSheet(List<(Placement Placement, ImportItem Item)> Rows, int SkippedSections) ItemImporter.BuildSheet(string name, IEnumerable<RawRow> rows, CategoryMap categories, …)`(IMCAPI/Services/ItemImporter.cs:479)`, Services.ItemImporter.Judge(string sheet, RawRow row, string description, IReadOnlyDictionary<string, …)`(IMCAPI/Services/ItemImporter.cs:563)`
- `Services.ImportSourceReader.CleanOrNull(string? value)` ← Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)`(IMCAPI/Services/ItemImporter.cs:114)`, Services.ItemImporter.BuildSheet(List<(Placement Placement, ImportItem Item)> Rows, int SkippedSections) ItemImporter.BuildSheet(string name, IEnumerable<RawRow> rows, CategoryMap categories, …)`(IMCAPI/Services/ItemImporter.cs:489)`, Services.ItemImporter.Judge(string sheet, RawRow row, string description, IReadOnlyDictionary<string, …)`(IMCAPI/Services/ItemImporter.cs:532)`
- `Services.ImportSourceReader.RawRowAt(int rowNumber, string sheet, IEnumerable<string?> values)` ← Services.ImportSourceReader.ReadCsv(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName)`(IMCAPI/Services/ImportSourceReader.cs:31)`, Services.ImportSourceReader.ReadSheets(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSheets(IExcelDataReader reader)`(IMCAPI/Services/ImportSourceReader.cs:66)`
- `Services.ImportSourceReader.ReadSource(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSource(Stream stream, ImportFormat format, string? sourceName)` ← Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)`(IMCAPI/Services/ItemImporter.cs:92)`
- `Services.ImportSourceReader.ReadWorkbook(string Name, List<RawRow> Rows)> ImportSourceReader.ReadWorkbook(Stream stream)` ← Services.ImportSourceReader.ReadSource(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSource(Stream stream, ImportFormat format, string? sourceName)`(IMCAPI/Services/ImportSourceReader.cs:13)`
- `Services.ImportSourceReader.ReadCsv(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName)` ← Services.ImportSourceReader.ReadSource(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSource(Stream stream, ImportFormat format, string? sourceName)`(IMCAPI/Services/ImportSourceReader.cs:13)`
- `Services.ImportSourceReader.ReadSheets(string Name, List<RawRow> Rows)> ImportSourceReader.ReadSheets(IExcelDataReader reader)` ← Services.ImportSourceReader.ReadWorkbook(string Name, List<RawRow> Rows)> ImportSourceReader.ReadWorkbook(Stream stream)`(IMCAPI/Services/ImportSourceReader.cs:18)`
- `Services.ImportSourceReader.HeaderMap(IReadOnlyDictionary<string, string> headerCells)` ← Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)`(IMCAPI/Services/ItemImporter.cs:110)`
- `Services.ImportSourceReader.MapCells(RawRow row, IReadOnlyDictionary<string, string> header, IReadOnlyList<string> sourceHeader)` ← Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)`(IMCAPI/Services/ItemImporter.cs:114)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/ImportSourceReader.cs` — string string.Trim ×4, void List<RawRow>.Add ×2, bool string.IsNullOrWhiteSpace ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 12}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **44** of 68 call sites (64%). Unresolved ones stay `?`-less and are not guessed.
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
