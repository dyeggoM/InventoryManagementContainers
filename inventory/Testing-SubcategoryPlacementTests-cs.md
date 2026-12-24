# AI Inventory — InventoryManagementContainers / Testing/SubcategoryPlacementTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **25 symbols** across **1 file** (25 C#, 0 Python, 0 JS/TS/Vue) · **68 resolved** in-project call edges, 272 unresolved (framework or dynamic). Analyzer states: {'ok': 25}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/SubcategoryPlacementTests.cs` — 385 lines, 25 symbols

- `L6` **type** `SubcategoryPlacementTests`
- `L8` **method** `SubcategoryPlacementTests.Map`() → CategoryMap · → 28 (SubcategoryPlacementTests.Add) · ← 14
- `L10` **local_function** `SubcategoryPlacementTests.Key` · ← 2
- `L17` **local_function** `SubcategoryPlacementTests.Add` · ← 28
- `L46` **method** `SubcategoryPlacementTests.Resolve`(string? subcategory, out SortedSet<string> notes) → Placement · → 2 (SubcategoryPlacementTests.Map) · ← 24
- `L52` **method** `SubcategoryPlacementTests.AnExactNameIsPlacedWithoutADoubt`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L67` **method** `SubcategoryPlacementTests.PunctuationAndSpacingDoNotDistinguishTwoNames`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L81` **method** `SubcategoryPlacementTests.AccentsDoNotDistinguishTwoNames`() → void
- `L106` **method** `SubcategoryPlacementTests.AnAliasPointsAtALabelTheConfigurationHas`() → void · → 2 (SubcategoryPlacementTests.Map)
- `L121` **method** `SubcategoryPlacementTests.TheWorkshopsOtherNameForTheBoomStandIsCertain`() → void · → 2 (SubcategoryPlacementTests.Map)
- `L138` **method** `SubcategoryPlacementTests.ANameTheFileShortensIsCompletedAndSaysSo`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L154` **method** `SubcategoryPlacementTests.TheShortestNameThatContainsTheRowWins`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L166` **method** `SubcategoryPlacementTests.ATieBetweenEquallyShortCandidatesKeepsTheFilesOwnWords`() → void
- `L194` **method** `SubcategoryPlacementTests.ASingularFindsItsPlural`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L207` **method** `SubcategoryPlacementTests.ANameTheFileExtendsFallsBackToTheShorterOne`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L219` **method** `SubcategoryPlacementTests.AValueThatIsItselfACategoryHangsOffTheRoot`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L232` **method** `SubcategoryPlacementTests.AnExactMatchWinsOverACloserLookingOne`() → void · → 4 (SubcategoryPlacementTests.Resolve)
- `L242` **method** `SubcategoryPlacementTests.SomethingTheConfigurationDoesNotKnowLandsInTheCatchAll_AndSaysWhy`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L256` **method** `SubcategoryPlacementTests.ARowWithoutASubcategoryIsGroupedByItsSheet`() → void · → 2 (SubcategoryPlacementTests.Resolve)
- `L269` **method** `SubcategoryPlacementTests.ACandidateSpanningTwoCategoriesIsNotGuessed`() → void
- `L294` **method** `SubcategoryPlacementTests.SimilarityPlacesTheProposedConfiguredNameForReview`(string source, string label, string category) → void · → 2 (SubcategoryPlacementTests.Map)
- `L321` **method** `SubcategoryPlacementTests.ADifferentWordIsNotATypo_EvenWhenTheLettersAgree`(string source) → void · → 2 (SubcategoryPlacementTests.Map)
- `L343` **method** `SubcategoryPlacementTests.EquallyPlausibleNamesDoNotGetAProposal`() → void · → 2 (SubcategoryPlacementTests.Map)
- `L356` **method** `SubcategoryPlacementTests.SharedLettersWithoutTheSameObjectDoNotGetAProposal`(string source) → void · → 2 (SubcategoryPlacementTests.Map)
- `L372` **method** `SubcategoryPlacementTests.ExactAndAliasAreStillCertainAndNeverSuggested`() → void · → 2 (SubcategoryPlacementTests.Resolve)

## Call graph (resolved, in-project)

- `SubcategoryPlacementTests.Map()` (Testing/SubcategoryPlacementTests.cs:8) → SubcategoryPlacementTests.Add(string category, string label)`(L23)`
- `SubcategoryPlacementTests.Add(string category, string label)` (Testing/SubcategoryPlacementTests.cs:17) → SubcategoryPlacementTests.Key(string label)`(L19)`
- `SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)` (Testing/SubcategoryPlacementTests.cs:46) → SubcategoryPlacementTests.Map()`(L49)`
- `SubcategoryPlacementTests.AnExactNameIsPlacedWithoutADoubt()` (Testing/SubcategoryPlacementTests.cs:52) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L55)`
- `SubcategoryPlacementTests.PunctuationAndSpacingDoNotDistinguishTwoNames()` (Testing/SubcategoryPlacementTests.cs:67) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L70)`
- `SubcategoryPlacementTests.AnAliasPointsAtALabelTheConfigurationHas()` (Testing/SubcategoryPlacementTests.cs:106) → SubcategoryPlacementTests.Map()`(L110)`
- `SubcategoryPlacementTests.TheWorkshopsOtherNameForTheBoomStandIsCertain()` (Testing/SubcategoryPlacementTests.cs:121) → SubcategoryPlacementTests.Map()`(L125)`
- `SubcategoryPlacementTests.ANameTheFileShortensIsCompletedAndSaysSo()` (Testing/SubcategoryPlacementTests.cs:138) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L141)`
- `SubcategoryPlacementTests.TheShortestNameThatContainsTheRowWins()` (Testing/SubcategoryPlacementTests.cs:154) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L157)`
- `SubcategoryPlacementTests.ASingularFindsItsPlural()` (Testing/SubcategoryPlacementTests.cs:194) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L197)`
- `SubcategoryPlacementTests.ANameTheFileExtendsFallsBackToTheShorterOne()` (Testing/SubcategoryPlacementTests.cs:207) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L210)`
- `SubcategoryPlacementTests.AValueThatIsItselfACategoryHangsOffTheRoot()` (Testing/SubcategoryPlacementTests.cs:219) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L222)`
- `SubcategoryPlacementTests.AnExactMatchWinsOverACloserLookingOne()` (Testing/SubcategoryPlacementTests.cs:232) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L235)`
- `SubcategoryPlacementTests.SomethingTheConfigurationDoesNotKnowLandsInTheCatchAll_AndSaysWhy()` (Testing/SubcategoryPlacementTests.cs:242) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L245)`
- `SubcategoryPlacementTests.ARowWithoutASubcategoryIsGroupedByItsSheet()` (Testing/SubcategoryPlacementTests.cs:256) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L259)`
- `SubcategoryPlacementTests.SimilarityPlacesTheProposedConfiguredNameForReview(string source, string label, string category)` (Testing/SubcategoryPlacementTests.cs:294) → SubcategoryPlacementTests.Map()`(L307)`
- `SubcategoryPlacementTests.ADifferentWordIsNotATypo_EvenWhenTheLettersAgree(string source)` (Testing/SubcategoryPlacementTests.cs:321) → SubcategoryPlacementTests.Map()`(L333)`
- `SubcategoryPlacementTests.EquallyPlausibleNamesDoNotGetAProposal()` (Testing/SubcategoryPlacementTests.cs:343) → SubcategoryPlacementTests.Map()`(L351)`
- `SubcategoryPlacementTests.SharedLettersWithoutTheSameObjectDoNotGetAProposal(string source)` (Testing/SubcategoryPlacementTests.cs:356) → SubcategoryPlacementTests.Map()`(L368)`
- `SubcategoryPlacementTests.ExactAndAliasAreStillCertainAndNeverSuggested()` (Testing/SubcategoryPlacementTests.cs:372) → SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(L377)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)` ← SubcategoryPlacementTests.AnExactNameIsPlacedWithoutADoubt()`(Testing/SubcategoryPlacementTests.cs:55)`, SubcategoryPlacementTests.PunctuationAndSpacingDoNotDistinguishTwoNames()`(Testing/SubcategoryPlacementTests.cs:70)`, SubcategoryPlacementTests.ANameTheFileShortensIsCompletedAndSaysSo()`(Testing/SubcategoryPlacementTests.cs:141)`, SubcategoryPlacementTests.TheShortestNameThatContainsTheRowWins()`(Testing/SubcategoryPlacementTests.cs:157)`, SubcategoryPlacementTests.ASingularFindsItsPlural()`(Testing/SubcategoryPlacementTests.cs:197)`, SubcategoryPlacementTests.ANameTheFileExtendsFallsBackToTheShorterOne()`(Testing/SubcategoryPlacementTests.cs:210)` +5 more
- `SubcategoryPlacementTests.Map()` ← SubcategoryPlacementTests.Resolve(string? subcategory, out SortedSet<string> notes)`(Testing/SubcategoryPlacementTests.cs:49)`, SubcategoryPlacementTests.AnAliasPointsAtALabelTheConfigurationHas()`(Testing/SubcategoryPlacementTests.cs:110)`, SubcategoryPlacementTests.TheWorkshopsOtherNameForTheBoomStandIsCertain()`(Testing/SubcategoryPlacementTests.cs:125)`, SubcategoryPlacementTests.SimilarityPlacesTheProposedConfiguredNameForReview(string source, string label, string category)`(Testing/SubcategoryPlacementTests.cs:307)`, SubcategoryPlacementTests.ADifferentWordIsNotATypo_EvenWhenTheLettersAgree(string source)`(Testing/SubcategoryPlacementTests.cs:333)`, SubcategoryPlacementTests.EquallyPlausibleNamesDoNotGetAProposal()`(Testing/SubcategoryPlacementTests.cs:351)` +1 more
- `SubcategoryPlacementTests.Key(string label)` ← SubcategoryPlacementTests.Add(string category, string label)`(Testing/SubcategoryPlacementTests.cs:19)`
- `SubcategoryPlacementTests.Add(string category, string label)` ← SubcategoryPlacementTests.Map()`(Testing/SubcategoryPlacementTests.cs:23)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/SubcategoryPlacementTests.cs` — EqualConstraint Is.EqualTo ×70, void Assert.That<string> ×66, void Assert.Multiple ×34

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 25}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **68** of 360 call sites (18%). Unresolved ones stay `?`-less and are not guessed.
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
