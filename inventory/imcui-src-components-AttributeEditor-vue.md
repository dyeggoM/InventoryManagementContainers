# AI Inventory — InventoryManagementContainers / imcui/src/components/AttributeEditor.vue

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **38 symbols** across **1 file** (0 C#, 0 Python, 38 JS/TS/Vue) · **24 resolved** in-project call edges, 40 unresolved (framework or dynamic). Analyzer states: {'ok': 38}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/AttributeEditor.vue` — 587 lines, 38 symbols

- `L1` **component** `AttributeEditor` (SFC) — state: `labelsByCode, focusedIndex, filter, valueFilters, creatingIndex, createError`
- `L253` **interface** `AttributeEditor.ValueSelectHandle` — fields: `visibleRows, availableAttributes`
- `L258` **function** `AttributeEditor.attributeLabel`(row) · ← 3
- `L278` **function** `AttributeEditor.isCustom`(row) · ← 1
- `L282` **function** `AttributeEditor.valueName`(row) · → 1 (AttributeEditor.attributeLabel)
- `L286` **function** `AttributeEditor.labelOptions`(index)
- `L295` **function** `AttributeEditor.listFor`(code) · ← 4
- `L299` **function** `AttributeEditor.valueLabelOf`(row, code) · → 1 (AttributeEditor.listFor) · ← 2
- `L305` **function** `AttributeEditor.valueFilterFor`(index) · ← 2
- `L309` **function** `AttributeEditor.setValueFilter`(index, value) · ← 1
- `L314` **function** `AttributeEditor.onValueFilter`(index, value, update) · → 1 (AttributeEditor.setValueFilter)
- `L322` **function** `AttributeEditor.bindValueSelect`(index, element)
- `L328` **function** `AttributeEditor.restoreValueInput`(index, label) · ← 1
- `L335` **function** `AttributeEditor.clearValueFilter`(index) · ← 3
- `L342` **function** `AttributeEditor.valueOptions`(index) · → 2 (AttributeEditor.listFor, AttributeEditor.valueFilterFor)
- `L354` **function** `AttributeEditor.addCandidate`(index) · → 2 (AttributeEditor.listFor, AttributeEditor.valueFilterFor) · ← 1
- `L368` **function** `AttributeEditor.createFromList`(index) · → 6 (AttributeEditor.addCandidate, AttributeEditor.attributeLabel, AttributeEditor.clearValueFilter, AttributeEditor.restoreValueInput…)
- `L404` **function** `AttributeEditor.setAttributeCode`(index, code) · → 2 (AttributeEditor.clearValueFilter, AttributeEditor.listFor)
- `L412` **function** `AttributeEditor.setValue`(row, code)
- `L416` **function** `AttributeEditor.display`(row, index)
- `L424` **function** `AttributeEditor.onValue`(row, index, value) · → 1 (AttributeEditor.isNumeric)
- `L430` **function** `AttributeEditor.add`()
- `L435` **function** `AttributeEditor.addCustom`()
- `L440` **function** `AttributeEditor.setCustomCode`(index, value)
- `L446` **function** `AttributeEditor.remove`(index)
- `L453` **function** `AttributeEditor.typeOf`(row) · ← 3
- `L457` **function** `AttributeEditor.isNumeric`(row) · → 1 (AttributeEditor.typeOf) · ← 1
- `L462` **function** `AttributeEditor.isLongText`(row) · → 2 (AttributeEditor.isCustom, AttributeEditor.typeOf) · ← 1
- `L467` **function** `AttributeEditor.isDate`(row) · → 1 (AttributeEditor.typeOf) · ← 1
- `L471` **function** `AttributeEditor.inputType`(row) · → 2 (AttributeEditor.isDate, AttributeEditor.isLongText)

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/AttributeEditor.vue) → AttributeEditor.attributeLabel(row)`(L268)`, AttributeEditor.valueLabelOf(row, code)`(L270)`
- `AttributeEditor.valueName(row)` (imcui/src/components/AttributeEditor.vue:282) → AttributeEditor.attributeLabel(row)`(L283)`
- `AttributeEditor.valueLabelOf(row, code)` (imcui/src/components/AttributeEditor.vue:299) → AttributeEditor.listFor(code)`(L301)`
- `AttributeEditor.onValueFilter(index, value, update)` (imcui/src/components/AttributeEditor.vue:314) → AttributeEditor.setValueFilter(index, value)`(L319)`
- `AttributeEditor.valueOptions(index)` (imcui/src/components/AttributeEditor.vue:342) → AttributeEditor.listFor(code)`(L345)`, AttributeEditor.valueFilterFor(index)`(L346)`
- `AttributeEditor.addCandidate(index)` (imcui/src/components/AttributeEditor.vue:354) → AttributeEditor.valueFilterFor(index)`(L358)`, AttributeEditor.listFor(code)`(L361)`
- `AttributeEditor.createFromList(index)` (imcui/src/components/AttributeEditor.vue:368) → AttributeEditor.addCandidate(index)`(L372)`, AttributeEditor.clearValueFilter(index)`(L390)`, AttributeEditor.attributeLabel(row)`(L398)`, AttributeEditor.restoreValueInput(index, label)`(L401)`, AttributeEditor.valueLabelOf(row, code)`(L401)`
- `AttributeEditor.setAttributeCode(index, code)` (imcui/src/components/AttributeEditor.vue:404) → AttributeEditor.clearValueFilter(index)`(L408)`, AttributeEditor.listFor(code)`(L409)`
- `AttributeEditor.onValue(row, index, value)` (imcui/src/components/AttributeEditor.vue:424) → AttributeEditor.isNumeric(row)`(L427)`
- `AttributeEditor.isNumeric(row)` (imcui/src/components/AttributeEditor.vue:457) → AttributeEditor.typeOf(row)`(L458)`
- `AttributeEditor.isLongText(row)` (imcui/src/components/AttributeEditor.vue:462) → AttributeEditor.typeOf(row)`(L463)`, AttributeEditor.isCustom(row)`(L464)`
- `AttributeEditor.isDate(row)` (imcui/src/components/AttributeEditor.vue:467) → AttributeEditor.typeOf(row)`(L468)`
- `AttributeEditor.inputType(row)` (imcui/src/components/AttributeEditor.vue:471) → AttributeEditor.isLongText(row)`(L472)`, AttributeEditor.isDate(row)`(L473)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `AttributeEditor.listFor(code)` ← AttributeEditor.valueLabelOf(row, code)`(imcui/src/components/AttributeEditor.vue:301)`, AttributeEditor.valueOptions(index)`(imcui/src/components/AttributeEditor.vue:345)`, AttributeEditor.addCandidate(index)`(imcui/src/components/AttributeEditor.vue:361)`, AttributeEditor.setAttributeCode(index, code)`(imcui/src/components/AttributeEditor.vue:409)`
- `AttributeEditor.attributeLabel(row)` ← <module>`(imcui/src/components/AttributeEditor.vue:268)`, AttributeEditor.valueName(row)`(imcui/src/components/AttributeEditor.vue:283)`, AttributeEditor.createFromList(index)`(imcui/src/components/AttributeEditor.vue:398)`
- `AttributeEditor.typeOf(row)` ← AttributeEditor.isNumeric(row)`(imcui/src/components/AttributeEditor.vue:458)`, AttributeEditor.isLongText(row)`(imcui/src/components/AttributeEditor.vue:463)`, AttributeEditor.isDate(row)`(imcui/src/components/AttributeEditor.vue:468)`
- `AttributeEditor.valueLabelOf(row, code)` ← <module>`(imcui/src/components/AttributeEditor.vue:270)`, AttributeEditor.createFromList(index)`(imcui/src/components/AttributeEditor.vue:401)`
- `AttributeEditor.valueFilterFor(index)` ← AttributeEditor.valueOptions(index)`(imcui/src/components/AttributeEditor.vue:346)`, AttributeEditor.addCandidate(index)`(imcui/src/components/AttributeEditor.vue:358)`
- `AttributeEditor.clearValueFilter(index)` ← AttributeEditor.createFromList(index)`(imcui/src/components/AttributeEditor.vue:390)`, AttributeEditor.setAttributeCode(index, code)`(imcui/src/components/AttributeEditor.vue:408)`
- `AttributeEditor.isCustom(row)` ← AttributeEditor.isLongText(row)`(imcui/src/components/AttributeEditor.vue:464)`
- `AttributeEditor.setValueFilter(index, value)` ← AttributeEditor.onValueFilter(index, value, update)`(imcui/src/components/AttributeEditor.vue:319)`
- `AttributeEditor.restoreValueInput(index, label)` ← AttributeEditor.createFromList(index)`(imcui/src/components/AttributeEditor.vue:401)`
- `AttributeEditor.addCandidate(index)` ← AttributeEditor.createFromList(index)`(imcui/src/components/AttributeEditor.vue:372)`
- `AttributeEditor.isNumeric(row)` ← AttributeEditor.onValue(row, index, value)`(imcui/src/components/AttributeEditor.vue:427)`
- `AttributeEditor.isLongText(row)` ← AttributeEditor.inputType(row)`(imcui/src/components/AttributeEditor.vue:472)`
- `AttributeEditor.isDate(row)` ← AttributeEditor.inputType(row)`(imcui/src/components/AttributeEditor.vue:473)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/AttributeEditor.vue` — get ×4, some ×4, toLowerCase ×4

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 38}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **24** of 65 call sites (36%). Unresolved ones stay `?`-less and are not guessed.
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
