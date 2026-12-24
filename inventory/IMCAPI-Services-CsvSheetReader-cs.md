# AI Inventory — InventoryManagementContainers / IMCAPI/Services/CsvSheetReader.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **6 symbols** across **1 file** (6 C#, 0 Python, 0 JS/TS/Vue) · **14 resolved** in-project call edges, 20 unresolved (framework or dynamic). Analyzer states: {'ok': 6}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/CsvSheetReader.cs` — 142 lines, 6 symbols

- `L5` **type** `Services.CsvSheetReader`
- `L11` **method** `Services.CsvSheetReader.Read`(Stream stream) → List<IReadOnlyList<string>> · → 6 (Services.CsvSheetReader.Decode, Services.CsvSheetReader.DetectDelimiter, Services.CsvSheetReader.Parse) · ← 2
- `L17` **method** `Services.CsvSheetReader.Decode`(Stream stream) → string · ← 2
- `L25` **method** `Services.CsvSheetReader.DetectDelimiter`(string text) → char · ← 2
- `L81` **method** `Services.CsvSheetReader.Parse`(string text, char delimiter) → List<IReadOnlyList<string>> · → 6 (Services.CsvSheetReader.EndField) · ← 2
- `L89` **local_function** `Services.CsvSheetReader.EndField` · ← 6

## Call graph (resolved, in-project)

- `Services.CsvSheetReader.Read(Stream stream)` (IMCAPI/Services/CsvSheetReader.cs:11) → Services.CsvSheetReader.Decode(Stream stream)`(L13)`, Services.CsvSheetReader.Parse(string text, char delimiter)`(L14)`, Services.CsvSheetReader.DetectDelimiter(string text)`(L14)`
- `Services.CsvSheetReader.Parse(string text, char delimiter)` (IMCAPI/Services/CsvSheetReader.cs:81) → Services.CsvSheetReader.EndField()`(L117)`
- `Services.ImportSourceReader.ReadCsv(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName)` (IMCAPI/Services/ImportSourceReader.cs:21) → Services.CsvSheetReader.Read(Stream stream)`(L28)`
- `Services.ItemImporter.ReadCsv(string Name, List<RawRow> Rows)> ItemImporter.ReadCsv(Stream stream, string? sourceName)` (IMCAPI/Services/ItemImporter.cs:710) → Services.CsvSheetReader.Read(Stream stream)`(L717)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.CsvSheetReader.Read(Stream stream)` ← Services.ImportSourceReader.ReadCsv(string Name, List<RawRow> Rows)> ImportSourceReader.ReadCsv(Stream stream, string? sourceName)`(IMCAPI/Services/ImportSourceReader.cs:28)`, Services.ItemImporter.ReadCsv(string Name, List<RawRow> Rows)> ItemImporter.ReadCsv(Stream stream, string? sourceName)`(IMCAPI/Services/ItemImporter.cs:717)`
- `Services.CsvSheetReader.Decode(Stream stream)` ← Services.CsvSheetReader.Read(Stream stream)`(IMCAPI/Services/CsvSheetReader.cs:13)`
- `Services.CsvSheetReader.DetectDelimiter(string text)` ← Services.CsvSheetReader.Read(Stream stream)`(IMCAPI/Services/CsvSheetReader.cs:14)`
- `Services.CsvSheetReader.Parse(string text, char delimiter)` ← Services.CsvSheetReader.Read(Stream stream)`(IMCAPI/Services/CsvSheetReader.cs:14)`
- `Services.CsvSheetReader.EndField()` ← Services.CsvSheetReader.Parse(string text, char delimiter)`(IMCAPI/Services/CsvSheetReader.cs:117)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/CsvSheetReader.cs` — StringBuilder StringBuilder.Append ×6, void List<IReadOnlyList<string>>.Add ×4, string StreamReader.ReadToEnd ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 6}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **14** of 34 call sites (41%). Unresolved ones stay `?`-less and are not guessed.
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
