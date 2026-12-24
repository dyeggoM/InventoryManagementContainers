# AI Inventory — InventoryManagementContainers / Testing/ItemImportPlacementTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **9 symbols** across **1 file** (9 C#, 0 Python, 0 JS/TS/Vue) · **14 resolved** in-project call edges, 386 unresolved (framework or dynamic). Analyzer states: {'ok': 9}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ItemImportPlacementTests.cs` — 226 lines, 9 symbols

- `L11` **type** `ItemImportPlacementTests` : ApiTestBase
- `L13` **method** `ItemImportPlacementTests.Tree`(JsonElement preview) → Dictionary<string, · ← 4
- `L21` **method** `ItemImportPlacementTests.Preview_PlacesEveryRowUnderTheCategoryThatOwnsItsSubcategory`() → Task · → 2 (ItemImportPlacementTests.Tree)
- `L47` **method** `ItemImportPlacementTests.Preview_OnlyCallsAPlacementGreenWhenTheConfigurationNamedIt`() → Task
- `L83` **method** `ItemImportPlacementTests.AnAccentedSubcategoryFindsTheConfigurationEntryThatHasNoAccent`() → Task · → 2 (ItemImportPlacementTests.Tree)
- `L101` **method** `ItemImportPlacementTests.Preview_PlacesYellowSimilarityProposalsUnderConfiguredNames`() → Task
- `L160` **method** `ItemImportPlacementTests.Import_WritesProposedYellowRowsUnderTheirConfiguredGroups`() → Task
- `L189` **method** `ItemImportPlacementTests.Import_WritesTheConfigurationTree_NotTheSheetNames`() → Task · → 10 (ItemImportPlacementTests.ParentOf)
- `L200` **local_function** `ItemImportPlacementTests.ParentOf` · ← 10

## Call graph (resolved, in-project)

- `ItemImportPlacementTests.Preview_PlacesEveryRowUnderTheCategoryThatOwnsItsSubcategory()` (Testing/ItemImportPlacementTests.cs:21) → ItemImportPlacementTests.Tree(JsonElement preview)`(L25)`
- `ItemImportPlacementTests.AnAccentedSubcategoryFindsTheConfigurationEntryThatHasNoAccent()` (Testing/ItemImportPlacementTests.cs:83) → ItemImportPlacementTests.Tree(JsonElement preview)`(L87)`
- `ItemImportPlacementTests.Import_WritesTheConfigurationTree_NotTheSheetNames()` (Testing/ItemImportPlacementTests.cs:189) → ItemImportPlacementTests.ParentOf(string label)`(L211)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ItemImportPlacementTests.Tree(JsonElement preview)` ← ItemImportPlacementTests.Preview_PlacesEveryRowUnderTheCategoryThatOwnsItsSubcategory()`(Testing/ItemImportPlacementTests.cs:25)`, ItemImportPlacementTests.AnAccentedSubcategoryFindsTheConfigurationEntryThatHasNoAccent()`(Testing/ItemImportPlacementTests.cs:87)`
- `ItemImportPlacementTests.ParentOf(string label)` ← ItemImportPlacementTests.Import_WritesTheConfigurationTree_NotTheSheetNames()`(Testing/ItemImportPlacementTests.cs:211)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ItemImportPlacementTests.cs` — JsonElement JsonElement.GetProperty ×61, EqualConstraint Is.EqualTo ×53, string? JsonElement.GetString ×34

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 9}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **14** of 414 call sites (3%). Unresolved ones stay `?`-less and are not guessed.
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
