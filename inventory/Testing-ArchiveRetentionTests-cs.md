# AI Inventory — InventoryManagementContainers / Testing/ArchiveRetentionTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **9 symbols** across **1 file** (9 C#, 0 Python, 0 JS/TS/Vue) · **18 resolved** in-project call edges, 211 unresolved (framework or dynamic). Analyzer states: {'ok': 9}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ArchiveRetentionTests.cs` — 165 lines, 9 symbols

- `L14` **type** `ArchiveRetentionTests` : ApiTestBase
- `L17` **method** `ArchiveRetentionTests.ArchivePage_CountsOnceAndEveryPageSaysWhetherAnotherExists`() → Task · → 6 (ArchiveRetentionTests.AddArchiveRow, ArchiveRetentionTests.GetArchive)
- `L40` **method** `ArchiveRetentionTests.Purge_RemovesOnlyTheRowsOlderThanTheCutoff_AndIsAudited`() → Task · → 4 (ArchiveRetentionTests.AddArchiveRow)
- `L63` **method** `ArchiveRetentionTests.Purge_WithNoQueryValueUsesTheOneMonthDefault`() → Task · → 4 (ArchiveRetentionTests.AddArchiveRow)
- `L87` **method** `ArchiveRetentionTests.TheSweeperPurgesWhatTheEndpointWould`() → Task · → 4 (ArchiveRetentionTests.AddArchiveRow)
- `L112` **method** `ArchiveRetentionTests.TheAgeResolvesInTheDocumentedOrder`() → void
- `L128` **method** `ArchiveRetentionTests.Purge_IsSuperadminOnly`() → Task
- `L143` **method** `ArchiveRetentionTests.GetArchive`(int page, int pageSize) → Task<JsonElement> · ← 4
- `L150` **method** `ArchiveRetentionTests.AddArchiveRow`(string label, DateTime deletedAtUtc) → Task · ← 14

## Call graph (resolved, in-project)

- `ArchiveRetentionTests.ArchivePage_CountsOnceAndEveryPageSaysWhetherAnotherExists()` (Testing/ArchiveRetentionTests.cs:17) → ArchiveRetentionTests.AddArchiveRow(string label, DateTime deletedAtUtc)`(L20)`, ArchiveRetentionTests.GetArchive(int page, int pageSize)`(L22)`
- `ArchiveRetentionTests.Purge_RemovesOnlyTheRowsOlderThanTheCutoff_AndIsAudited()` (Testing/ArchiveRetentionTests.cs:40) → ArchiveRetentionTests.AddArchiveRow(string label, DateTime deletedAtUtc)`(L43)`
- `ArchiveRetentionTests.Purge_WithNoQueryValueUsesTheOneMonthDefault()` (Testing/ArchiveRetentionTests.cs:63) → ArchiveRetentionTests.AddArchiveRow(string label, DateTime deletedAtUtc)`(L66)`
- `ArchiveRetentionTests.TheSweeperPurgesWhatTheEndpointWould()` (Testing/ArchiveRetentionTests.cs:87) → ArchiveRetentionTests.AddArchiveRow(string label, DateTime deletedAtUtc)`(L90)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ArchiveRetentionTests.AddArchiveRow(string label, DateTime deletedAtUtc)` ← ArchiveRetentionTests.ArchivePage_CountsOnceAndEveryPageSaysWhetherAnotherExists()`(Testing/ArchiveRetentionTests.cs:20)`, ArchiveRetentionTests.Purge_RemovesOnlyTheRowsOlderThanTheCutoff_AndIsAudited()`(Testing/ArchiveRetentionTests.cs:43)`, ArchiveRetentionTests.Purge_WithNoQueryValueUsesTheOneMonthDefault()`(Testing/ArchiveRetentionTests.cs:66)`, ArchiveRetentionTests.TheSweeperPurgesWhatTheEndpointWould()`(Testing/ArchiveRetentionTests.cs:90)`
- `ArchiveRetentionTests.GetArchive(int page, int pageSize)` ← ArchiveRetentionTests.ArchivePage_CountsOnceAndEveryPageSaysWhetherAnotherExists()`(Testing/ArchiveRetentionTests.cs:22)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ArchiveRetentionTests.cs` — EqualConstraint Is.EqualTo ×26, void Assert.That<bool> ×22, void Assert.That<int> ×19

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 9}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **18** of 247 call sites (7%). Unresolved ones stay `?`-less and are not guessed.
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
