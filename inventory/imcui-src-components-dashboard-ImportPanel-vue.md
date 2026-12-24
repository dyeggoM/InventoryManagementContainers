# AI Inventory — InventoryManagementContainers / imcui/src/components/dashboard/ImportPanel.vue

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **85 symbols** across **1 file** (0 C#, 0 Python, 85 JS/TS/Vue) · **79 resolved** in-project call edges, 62 unresolved (framework or dynamic). Analyzer states: {'ok': 85}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/dashboard/ImportPanel.vue` — 1425 lines, 85 symbols

- `L1` **component** `ImportPanel` (SFC) · → 3 (ImportPanel.emptyCounts, ImportPanel.skippedSectionsOf)
- `L495` **interface** `ImportPanel.Counts` — fields: `green:number, yellow:number, red:number`
- `L501` **interface** `ImportPanel.FlatRow` — fields: `sheet:string, groupIndex:number, group:string, groupNote:string|null, groupSuggestion:ImportSuggestion|null, item:ImportItem`
- `L510` **interface** `ImportPanel.VisibleGroup` — fields: `key:string, name:string, note:string|null, suggestion:ImportSuggestion|null, counts:Counts, rows:FlatRow[]`
- `L519` **interface** `ImportPanel.VisibleSheet` — fields: `key:string, name:string, skippedSections:number, counts:Counts, groups:VisibleGroup[]`
- `L527` **interface** `ImportPanel.Baseline` — fields: `label:string, code:string, subcategory:string, attributes:Record<string,string>`
- `L534` **interface** `ImportPanel.Draft` — fields: `label:string, subcategory:string, attributes:Attributes[]`
- `L540` **interface** `ImportPanel.Editor` — fields: `file, preview, result, lastSkipped, analysing, importing, saving, errorMessage, notice, skippedKeys, corrections, editorOpen, editor, canManageConfiguration, onlyRed, onlyYellow, onlyWithCode, onlyWithoutCode, search, rows, summary, correctionIssues, totals, codeTotals, visibleRows, visibleSheets, correctionList, groupOptions, yellowSelected, importCount, importLabel, skipCodes, resultFacts`
- `L578` **method** `ImportPanel.onRefreshError`(error)
- `L594` **local_function** `ImportPanel.descriptionRule`(value)
- `L641` **function** `ImportPanel.emptyCounts`() · ← 7
- `L657` **function** `ImportPanel.matchesStatus`(status) · ← 5
- `L662` **function** `ImportPanel.matchesCode`(item) · ← 5
- `L667` **function** `ImportPanel.matchesText`(row) · ← 5
- `L681` **function** `ImportPanel.skippedSectionsOf`(sheetName) · ← 1
- `L726` **function** `ImportPanel.statusOf`(counts) · ← 2
- `L732` **function** `ImportPanel.statusColour`(counts) · → 2 (ImportPanel.statusColourOf, ImportPanel.statusOf)
- `L736` **function** `ImportPanel.statusColourOf`(status) · ← 1
- `L740` **function** `ImportPanel.statusLabel`(counts) · → 1 (ImportPanel.statusOf)
- `L744` **function** `ImportPanel.suggestionLabel`(suggestion)
- `L748` **function** `ImportPanel.isSkipped`(row) · ← 10
- `L752` **function** `ImportPanel.setIncluded`(row, included)
- `L759` **function** `ImportPanel.correctionKey`(source, row) · ← 4
- `L763` **function** `ImportPanel.isEditable`(row) · ← 1
- `L767` **function** `ImportPanel.isCorrected`(item) · → 1 (ImportPanel.correctionKey)
- `L771` **function** `ImportPanel.fileHeadersOf`(item) · ← 1
- `L777` **function** `ImportPanel.sortedCorrections`(list) · ← 3
- `L785` **function** `ImportPanel.fileLabelOf`(item) · ← 3
- `L789` **function** `ImportPanel.attributeCodesFor`(item, saved) · → 3 (ImportPanel.add) · ← 1
- `L792` **local_function** `ImportPanel.attributeCodesFor.add`(code)
- `L803` **function** `ImportPanel.valueFromRow`(item, cells, code) · → 2 (ImportPanel.cellForHeader, ImportPanel.derivedValue) · ← 1
- `L810` **function** `ImportPanel.derivedValue`(item, code) · → 1 (ImportPanel.fileLabelOf) · ← 1
- `L831` **function** `ImportPanel.cellForHeader`(cells, code, label) · → 2 (ImportPanel.fold) · ← 1
- `L839` **function** `ImportPanel.fold`(text) · ← 2
- `L847` **function** `ImportPanel.attributeRowsOf`(item, saved = ...) · → 2 (ImportPanel.attributeCodesFor, ImportPanel.valueFromRow) · ← 2
- `L855` **function** `ImportPanel.baselineOf`(item) · → 1 (ImportPanel.attributeRowsOf) · ← 1
- `L869` **local_function** `ImportPanel.add`(name) · ← 9
- `L886` **function** `ImportPanel.openEditor`(row) · → 5 (ImportPanel.attributeRowsOf, ImportPanel.baselineOf, ImportPanel.correctionKey, ImportPanel.fileHeadersOf…)
- `L911` **function** `ImportPanel.closeEditor`() · ← 7
- `L916` **function** `ImportPanel.applyCorrections`(list, message) · → 2 (ImportPanel.correctionKey, ImportPanel.sortedCorrections) · ← 3
- `L946` **function** `ImportPanel.saveEditor`() · → 4 (ImportPanel.applyCorrections, ImportPanel.closeEditor, ImportPanel.correctionOf)
- `L972` **function** `ImportPanel.attributeValue`(rows, code) · ← 1
- `L976` **function** `ImportPanel.changedAttributes`(current) · ← 1
- `L988` **function** `ImportPanel.correctionOf`(current) · → 2 (ImportPanel.attributeValue, ImportPanel.changedAttributes) · ← 1
- `L1010` **function** `ImportPanel.undoCorrection`(item) · → 3 (ImportPanel.applyCorrections, ImportPanel.closeEditor, ImportPanel.correctionKey)
- `L1024` **function** `ImportPanel.undoEditor`() · → 2 (ImportPanel.applyCorrections, ImportPanel.closeEditor)
- `L1057` **function** `ImportPanel.toggleCodeFilter`(which)
- `L1074` **function** `ImportPanel.formatSize`(bytes)
- `L1080` **function** `ImportPanel.onFile`(value) · → 1 (ImportPanel.closeEditor)
- `L1092` **function** `ImportPanel.analyse`() · → 1 (ImportPanel.closeEditor)
- `L1117` **function** `ImportPanel.runImport`()
- `L1149` **function** `ImportPanel.reset`() · → 1 (ImportPanel.closeEditor)

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/dashboard/ImportPanel.vue) → ImportPanel.emptyCounts()`(L395)`, ImportPanel.matchesStatus(status)`(L427)`, ImportPanel.matchesCode(item)`(L427)`, ImportPanel.matchesText(row)`(L427)`, ImportPanel.isSkipped(row)`(L501)`, ImportPanel.sortedCorrections(list)`(L783)`, ImportPanel.add(name)`(L876)`
- `<object>` (imcui/src/components/dashboard/ImportPanel.vue) → ImportPanel.fileLabelOf(item)`(L857)`
- `ImportPanel` (imcui/src/components/dashboard/ImportPanel.vue:1) → ImportPanel.skippedSectionsOf(sheetName)`(L696)`, ImportPanel.emptyCounts()`(L697)`
- `ImportPanel.statusColour(counts)` (imcui/src/components/dashboard/ImportPanel.vue:732) → ImportPanel.statusColourOf(status)`(L733)`, ImportPanel.statusOf(counts)`(L733)`
- `ImportPanel.statusLabel(counts)` (imcui/src/components/dashboard/ImportPanel.vue:740) → ImportPanel.statusOf(counts)`(L741)`
- `ImportPanel.isCorrected(item)` (imcui/src/components/dashboard/ImportPanel.vue:767) → ImportPanel.correctionKey(source, row)`(L768)`
- `ImportPanel.attributeCodesFor(item, saved)` (imcui/src/components/dashboard/ImportPanel.vue:789) → ImportPanel.add(name)`(L797)`
- `ImportPanel.valueFromRow(item, cells, code)` (imcui/src/components/dashboard/ImportPanel.vue:803) → ImportPanel.derivedValue(item, code)`(L804)`, ImportPanel.cellForHeader(cells, code, label)`(L806)`
- `ImportPanel.derivedValue(item, code)` (imcui/src/components/dashboard/ImportPanel.vue:810) → ImportPanel.fileLabelOf(item)`(L813)`
- `ImportPanel.cellForHeader(cells, code, label)` (imcui/src/components/dashboard/ImportPanel.vue:831) → ImportPanel.fold(text)`(L832)`
- `ImportPanel.attributeRowsOf(item, saved)` (imcui/src/components/dashboard/ImportPanel.vue:847) → ImportPanel.attributeCodesFor(item, saved)`(L849)`, ImportPanel.valueFromRow(item, cells, code)`(L851)`
- `ImportPanel.baselineOf(item)` (imcui/src/components/dashboard/ImportPanel.vue:855) → ImportPanel.attributeRowsOf(item, saved)`(L862)`
- `ImportPanel.openEditor(row)` (imcui/src/components/dashboard/ImportPanel.vue:886) → ImportPanel.isEditable(row)`(L887)`, ImportPanel.correctionKey(source, row)`(L889)`, ImportPanel.baselineOf(item)`(L891)`, ImportPanel.fileHeadersOf(item)`(L899)`, ImportPanel.attributeRowsOf(item, saved)`(L905)`
- `ImportPanel.applyCorrections(list, message)` (imcui/src/components/dashboard/ImportPanel.vue:916) → ImportPanel.sortedCorrections(list)`(L923)`, ImportPanel.correctionKey(source, row)`(L928)`
- `ImportPanel.saveEditor()` (imcui/src/components/dashboard/ImportPanel.vue:946) → ImportPanel.correctionOf(current)`(L953)`, ImportPanel.closeEditor()`(L959)`, ImportPanel.applyCorrections(list, message)`(L964)`
- `ImportPanel.correctionOf(current)` (imcui/src/components/dashboard/ImportPanel.vue:988) → ImportPanel.attributeValue(rows, code)`(L996)`, ImportPanel.changedAttributes(current)`(L1002)`
- `ImportPanel.undoCorrection(item)` (imcui/src/components/dashboard/ImportPanel.vue:1010) → ImportPanel.correctionKey(source, row)`(L1011)`, ImportPanel.closeEditor()`(L1017)`, ImportPanel.applyCorrections(list, message)`(L1018)`
- `ImportPanel.undoEditor()` (imcui/src/components/dashboard/ImportPanel.vue:1024) → ImportPanel.closeEditor()`(L1027)`, ImportPanel.applyCorrections(list, message)`(L1030)`
- `ImportPanel.onFile(value)` (imcui/src/components/dashboard/ImportPanel.vue:1080) → ImportPanel.closeEditor()`(L1087)`
- `ImportPanel.analyse()` (imcui/src/components/dashboard/ImportPanel.vue:1092) → ImportPanel.closeEditor()`(L1100)`
- `ImportPanel.reset()` (imcui/src/components/dashboard/ImportPanel.vue:1149) → ImportPanel.closeEditor()`(L1156)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ImportPanel.closeEditor()` ← ImportPanel.saveEditor()`(imcui/src/components/dashboard/ImportPanel.vue:959)`, ImportPanel.undoCorrection(item)`(imcui/src/components/dashboard/ImportPanel.vue:1017)`, ImportPanel.undoEditor()`(imcui/src/components/dashboard/ImportPanel.vue:1027)`, ImportPanel.onFile(value)`(imcui/src/components/dashboard/ImportPanel.vue:1087)`, ImportPanel.analyse()`(imcui/src/components/dashboard/ImportPanel.vue:1100)`, ImportPanel.reset()`(imcui/src/components/dashboard/ImportPanel.vue:1156)`
- `ImportPanel.correctionKey(source, row)` ← ImportPanel.isCorrected(item)`(imcui/src/components/dashboard/ImportPanel.vue:768)`, ImportPanel.openEditor(row)`(imcui/src/components/dashboard/ImportPanel.vue:889)`, ImportPanel.applyCorrections(list, message)`(imcui/src/components/dashboard/ImportPanel.vue:928)`, ImportPanel.undoCorrection(item)`(imcui/src/components/dashboard/ImportPanel.vue:1011)`
- `ImportPanel.applyCorrections(list, message)` ← ImportPanel.saveEditor()`(imcui/src/components/dashboard/ImportPanel.vue:964)`, ImportPanel.undoCorrection(item)`(imcui/src/components/dashboard/ImportPanel.vue:1018)`, ImportPanel.undoEditor()`(imcui/src/components/dashboard/ImportPanel.vue:1030)`
- `ImportPanel.emptyCounts()` ← <module>`(imcui/src/components/dashboard/ImportPanel.vue:395)`, ImportPanel`(imcui/src/components/dashboard/ImportPanel.vue:697)`
- `ImportPanel.statusOf(counts)` ← ImportPanel.statusColour(counts)`(imcui/src/components/dashboard/ImportPanel.vue:733)`, ImportPanel.statusLabel(counts)`(imcui/src/components/dashboard/ImportPanel.vue:741)`
- `ImportPanel.sortedCorrections(list)` ← <module>`(imcui/src/components/dashboard/ImportPanel.vue:783)`, ImportPanel.applyCorrections(list, message)`(imcui/src/components/dashboard/ImportPanel.vue:923)`
- `ImportPanel.fileLabelOf(item)` ← ImportPanel.derivedValue(item, code)`(imcui/src/components/dashboard/ImportPanel.vue:813)`, <object>`(imcui/src/components/dashboard/ImportPanel.vue:857)`
- `ImportPanel.attributeRowsOf(item, saved)` ← ImportPanel.baselineOf(item)`(imcui/src/components/dashboard/ImportPanel.vue:862)`, ImportPanel.openEditor(row)`(imcui/src/components/dashboard/ImportPanel.vue:905)`
- `ImportPanel.add(name)` ← ImportPanel.attributeCodesFor(item, saved)`(imcui/src/components/dashboard/ImportPanel.vue:797)`, <module>`(imcui/src/components/dashboard/ImportPanel.vue:876)`
- `ImportPanel.matchesStatus(status)` ← <module>`(imcui/src/components/dashboard/ImportPanel.vue:427)`
- `ImportPanel.matchesCode(item)` ← <module>`(imcui/src/components/dashboard/ImportPanel.vue:427)`
- `ImportPanel.matchesText(row)` ← <module>`(imcui/src/components/dashboard/ImportPanel.vue:427)`
- `ImportPanel.skippedSectionsOf(sheetName)` ← ImportPanel`(imcui/src/components/dashboard/ImportPanel.vue:696)`
- `ImportPanel.statusColourOf(status)` ← ImportPanel.statusColour(counts)`(imcui/src/components/dashboard/ImportPanel.vue:733)`
- `ImportPanel.isSkipped(row)` ← <module>`(imcui/src/components/dashboard/ImportPanel.vue:501)`
- `ImportPanel.isEditable(row)` ← ImportPanel.openEditor(row)`(imcui/src/components/dashboard/ImportPanel.vue:887)`
- `ImportPanel.fileHeadersOf(item)` ← ImportPanel.openEditor(row)`(imcui/src/components/dashboard/ImportPanel.vue:899)`
- `ImportPanel.attributeCodesFor(item, saved)` ← ImportPanel.attributeRowsOf(item, saved)`(imcui/src/components/dashboard/ImportPanel.vue:849)`
- `ImportPanel.valueFromRow(item, cells, code)` ← ImportPanel.attributeRowsOf(item, saved)`(imcui/src/components/dashboard/ImportPanel.vue:851)`
- `ImportPanel.derivedValue(item, code)` ← ImportPanel.valueFromRow(item, cells, code)`(imcui/src/components/dashboard/ImportPanel.vue:804)`
- `ImportPanel.cellForHeader(cells, code, label)` ← ImportPanel.valueFromRow(item, cells, code)`(imcui/src/components/dashboard/ImportPanel.vue:806)`
- `ImportPanel.fold(text)` ← ImportPanel.cellForHeader(cells, code, label)`(imcui/src/components/dashboard/ImportPanel.vue:832)`
- `ImportPanel.baselineOf(item)` ← ImportPanel.openEditor(row)`(imcui/src/components/dashboard/ImportPanel.vue:891)`
- `ImportPanel.attributeValue(rows, code)` ← ImportPanel.correctionOf(current)`(imcui/src/components/dashboard/ImportPanel.vue:996)`
- `ImportPanel.changedAttributes(current)` ← ImportPanel.correctionOf(current)`(imcui/src/components/dashboard/ImportPanel.vue:1002)`
- `ImportPanel.correctionOf(current)` ← ImportPanel.saveEditor()`(imcui/src/components/dashboard/ImportPanel.vue:953)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/dashboard/ImportPanel.vue` — trim ×17, error ×4, keys ×4

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 85}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **79** of 148 call sites (53%). Unresolved ones stay `?`-less and are not guessed.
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
