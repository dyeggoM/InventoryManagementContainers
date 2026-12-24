# AI Inventory — InventoryManagementContainers / IMCAPI/Services/SubcategoryPlacement.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **15 symbols** across **1 file** (15 C#, 0 Python, 0 JS/TS/Vue) · **79 resolved** in-project call edges, 137 unresolved (framework or dynamic). Analyzer states: {'ok': 15}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/SubcategoryPlacement.cs` — 242 lines, 15 symbols

- `L7` **type** `Services.SubcategoryPlacement`
- `L20` **constructor** `Services.SubcategoryPlacement.#ctor`(ApplicationContext context)
- `L22` **type** `Services.SubcategoryPlacement.Placement`
- `L25` **type** `Services.SubcategoryPlacement.Suggestion`
- `L27` **type** `Services.SubcategoryPlacement.CategoryValue`
- `L29` **type** `Services.SubcategoryPlacement.CategoryMap`
- `L32` **method** `Services.SubcategoryPlacement.Clean`(string? value) → string · ← 25
- `L49` **method** `Services.SubcategoryPlacement.MatchKey`(string? value) → string · → 2 (Services.SubcategoryPlacement.Clean) · ← 16
- `L60` **method** `Services.SubcategoryPlacement.LoadAsync`(int organizationId, CancellationToken cancellationToken) → Task<CategoryMap> · → 14 (Services.SubcategoryPlacement.Clean, Services.SubcategoryPlacement.MatchKey) · ← 2
- `L105` **method** `Services.SubcategoryPlacement.Resolve`(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations) → Placement · → 27 (Services.SubcategoryPlacement.Clean, Services.SubcategoryPlacement.MatchKey, Services.SubcategoryPlacement.SimilaritySuggestion) · ← 24
- `L165` **method** `Services.SubcategoryPlacement.SimilaritySuggestion`(string input, CategoryMap map) → Suggestion? · → 4 (Services.SubcategoryPlacement.JaroWinkler, Services.SubcategoryPlacement.WordGuard) · ← 2
- `L188` **method** `Services.SubcategoryPlacement.WordGuard`(string input, string candidate) → bool · → 6 (Services.SubcategoryPlacement.ContainsWholeWords, Services.SubcategoryPlacement.SharedPrefix) · ← 2
- `L200` **method** `Services.SubcategoryPlacement.SharedPrefix`(string left, string right, int length) → bool · ← 4
- `L204` **method** `Services.SubcategoryPlacement.ContainsWholeWords`(string longer, string shorter) → bool · ← 2
- `L208` **method** `Services.SubcategoryPlacement.JaroWinkler`(string left, string right) → double · ← 2

## Call graph (resolved, in-project)

- `Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)` (IMCAPI/Services/ItemImporter.cs:73) → Services.SubcategoryPlacement.LoadAsync(int organizationId, CancellationToken cancellationToken)`(L82)`
- `Services.ItemImporter.BuildSheet(List<(Placement Placement, ImportItem Item)> Rows, int SkippedSections) ItemImporter.BuildSheet(string name, IEnumerable<RawRow> rows, CategoryMap categories, …)` (IMCAPI/Services/ItemImporter.cs:469) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L486)`
- `Services.ItemImporter.BuildSheet(List<(Placement Placement, ImportItem Item)> Rows, int SkippedSections) ItemImporter.BuildSheet(string name, IEnumerable<RawRow> rows, CategoryMap categories, …)` (IMCAPI/Services/ItemImporter.cs:562) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L581)`
- `Services.SubcategoryPlacement.MatchKey(string? value)` (IMCAPI/Services/SubcategoryPlacement.cs:49) → Services.SubcategoryPlacement.Clean(string? value)`(L51)`
- `Services.SubcategoryPlacement.LoadAsync(int organizationId, CancellationToken cancellationToken)` (IMCAPI/Services/SubcategoryPlacement.cs:60) → Services.SubcategoryPlacement.MatchKey(string? value)`(L76)`, Services.SubcategoryPlacement.Clean(string? value)`(L88)`
- `Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)` (IMCAPI/Services/SubcategoryPlacement.cs:105) → Services.SubcategoryPlacement.MatchKey(string? value)`(L108)`, Services.SubcategoryPlacement.Clean(string? value)`(L111)`, Services.SubcategoryPlacement.SimilaritySuggestion(string input, CategoryMap map)`(L155)`
- `Services.SubcategoryPlacement.SimilaritySuggestion(string input, CategoryMap map)` (IMCAPI/Services/SubcategoryPlacement.cs:165) → Services.SubcategoryPlacement.WordGuard(string input, string candidate)`(L172)`, Services.SubcategoryPlacement.JaroWinkler(string left, string right)`(L173)`
- `Services.SubcategoryPlacement.WordGuard(string input, string candidate)` (IMCAPI/Services/SubcategoryPlacement.cs:188) → Services.SubcategoryPlacement.SharedPrefix(string left, string right, int length)`(L193)`, Services.SubcategoryPlacement.ContainsWholeWords(string longer, string shorter)`(L194)`
- `SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)` (Testing/SubcategoryPlacementTests.cs:46) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L49)`
- `SubcategoryPlacementTests.AccentsDoNotDistinguishTwoNames()` (Testing/SubcategoryPlacementTests.cs:81) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L95)`
- `SubcategoryPlacementTests.AnAliasPointsAtALabelTheConfigurationHas()` (Testing/SubcategoryPlacementTests.cs:106) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L110)`
- `SubcategoryPlacementTests.TheWorkshopsOtherNameForTheBoomStandIsCertain()` (Testing/SubcategoryPlacementTests.cs:121) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L125)`
- `SubcategoryPlacementTests.ATieBetweenEquallyShortCandidatesKeepsTheFilesOwnWords()` (Testing/SubcategoryPlacementTests.cs:166) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L182)`
- `SubcategoryPlacementTests.ACandidateSpanningTwoCategoriesIsNotGuessed()` (Testing/SubcategoryPlacementTests.cs:269) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L284)`
- `SubcategoryPlacementTests.SimilarityPlacesTheProposedConfiguredNameForReview(string source, string label, string category)` (Testing/SubcategoryPlacementTests.cs:294) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L308)`
- `SubcategoryPlacementTests.ADifferentWordIsNotATypo_EvenWhenTheLettersAgree(string source)` (Testing/SubcategoryPlacementTests.cs:321) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L333)`
- `SubcategoryPlacementTests.EquallyPlausibleNamesDoNotGetAProposal()` (Testing/SubcategoryPlacementTests.cs:343) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L352)`
- `SubcategoryPlacementTests.SharedLettersWithoutTheSameObjectDoNotGetAProposal(string source)` (Testing/SubcategoryPlacementTests.cs:356) → Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(L367)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)` ← Services.ItemImporter.BuildSheet(List<(Placement Placement, ImportItem Item)> Rows, int SkippedSections) ItemImporter.BuildSheet(string name, IEnumerable<RawRow> rows, CategoryMap categories, …)`(IMCAPI/Services/ItemImporter.cs:486)`, Services.ItemImporter.BuildSheet(List<(Placement Placement, ImportItem Item)> Rows, int SkippedSections) ItemImporter.BuildSheet(string name, IEnumerable<RawRow> rows, CategoryMap categories, …)`(IMCAPI/Services/ItemImporter.cs:581)`, SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(Testing/SubcategoryPlacementTests.cs:49)`, SubcategoryPlacementTests.AccentsDoNotDistinguishTwoNames()`(Testing/SubcategoryPlacementTests.cs:95)`, SubcategoryPlacementTests.AnAliasPointsAtALabelTheConfigurationHas()`(Testing/SubcategoryPlacementTests.cs:110)`, SubcategoryPlacementTests.TheWorkshopsOtherNameForTheBoomStandIsCertain()`(Testing/SubcategoryPlacementTests.cs:125)` +6 more
- `Services.SubcategoryPlacement.Clean(string? value)` ← Services.SubcategoryPlacement.MatchKey(string? value)`(IMCAPI/Services/SubcategoryPlacement.cs:51)`, Services.SubcategoryPlacement.LoadAsync(int organizationId, CancellationToken cancellationToken)`(IMCAPI/Services/SubcategoryPlacement.cs:88)`, Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(IMCAPI/Services/SubcategoryPlacement.cs:111)`
- `Services.SubcategoryPlacement.MatchKey(string? value)` ← Services.SubcategoryPlacement.LoadAsync(int organizationId, CancellationToken cancellationToken)`(IMCAPI/Services/SubcategoryPlacement.cs:76)`, Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(IMCAPI/Services/SubcategoryPlacement.cs:108)`
- `Services.SubcategoryPlacement.LoadAsync(int organizationId, CancellationToken cancellationToken)` ← Services.ItemImporter.BuildAsync(ImportPreview Preview, List<(string Category, string Group, ImportItem Item)> Rows, int Corrected)> ItemImporter.BuildAsync(Stream stream, int organizationId, …)`(IMCAPI/Services/ItemImporter.cs:82)`
- `Services.SubcategoryPlacement.SimilaritySuggestion(string input, CategoryMap map)` ← Services.SubcategoryPlacement.Resolve(string? subcategory, string sheet, CategoryMap map, SortedSet<string> normalizations)`(IMCAPI/Services/SubcategoryPlacement.cs:155)`
- `Services.SubcategoryPlacement.WordGuard(string input, string candidate)` ← Services.SubcategoryPlacement.SimilaritySuggestion(string input, CategoryMap map)`(IMCAPI/Services/SubcategoryPlacement.cs:172)`
- `Services.SubcategoryPlacement.SharedPrefix(string left, string right, int length)` ← Services.SubcategoryPlacement.WordGuard(string input, string candidate)`(IMCAPI/Services/SubcategoryPlacement.cs:193)`
- `Services.SubcategoryPlacement.ContainsWholeWords(string longer, string shorter)` ← Services.SubcategoryPlacement.WordGuard(string input, string candidate)`(IMCAPI/Services/SubcategoryPlacement.cs:194)`
- `Services.SubcategoryPlacement.JaroWinkler(string left, string right)` ← Services.SubcategoryPlacement.SimilaritySuggestion(string input, CategoryMap map)`(IMCAPI/Services/SubcategoryPlacement.cs:173)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/SubcategoryPlacement.cs` — bool string.IsNullOrWhiteSpace ×8, string[] string.Split ×8, string string.Trim ×6

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 15}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **79** of 216 call sites (36%). Unresolved ones stay `?`-less and are not guessed.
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
