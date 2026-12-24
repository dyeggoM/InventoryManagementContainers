# AI Inventory — InventoryManagementContainers / imcui/src/components/dashboard/ImportPanel.spec.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **30 symbols** across **1 file** (0 C#, 0 Python, 30 JS/TS/Vue) · **662 resolved** in-project call edges, 78 unresolved (framework or dynamic). Analyzer states: {'ok': 30}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/dashboard/ImportPanel.spec.ts` — 1452 lines, 30 symbols

- `L47` **method** `useFeedback`()
- `L120` **method** `setup.onChange`()
- `L139` **method** `setup.onClick`()
- `L155` **method** `setup.onInput`(event)
- `L166` **method** `default`()
- `L200` **function** `passthrough`(name) · ← 9
- `L203` **method** `passthrough.setup`(_props, param)
- `L239` **method** `setup`(props, param) · → 1 (optionLabel)
- `L251` **function** `optionLabel`(option) · ← 1
- `L277` **method** `stubs.render`()
- `L280` **method** `stubs.setup`(_props, param)
- `L286` **function** `previewFixture`() · ← 25
- `L387` **function** `previewWithNote`(note) · → 1 (previewFixture) · ← 9
- `L401` **function** `previewWithSuggestion`(note, suggestion) · → 1 (previewWithNote) · ← 9
- `L410` **function** `outcomeFixture`(overrides = ...) · ← 12
- `L425` **function** `correctedPreview`(label = ...) · → 1 (previewFixture) · ← 14
- `L456` **function** `mountPanel`(mobile = ...) · ← 156
- `L468` **function** `button`(wrapper, startsWith) · ← 101
- `L476` **function** `checkbox`(wrapper, label) · ← 20
- `L484` **function** `chip`(wrapper, label) · ← 20
- `L492` **function** `input`(wrapper, label) · ← 18
- `L500` **function** `itemRows`(wrapper) · ← 76
- `L504` **function** `select`(wrapper, label) · ← 2
- `L512` **function** `attributeRows`(wrapper) · ← 11
- `L517` **function** `attributeRow`(rows, code) · ← 6
- `L521` **function** `setAttributeRows`(wrapper, rows) · ← 3
- `L526` **function** `setAttribute`(wrapper, code, value) · → 2 (attributeRows, setAttributeRows) · ← 2
- `L531` **function** `analyse`(wrapper, file = ...) · → 1 (button) · ← 142
- `L539` **function** `catalogueFixture`() · ← 2
- `L1128` **function** `openRedRow`(wrapper) · → 1 (itemRows) · ← 24

## Call graph (resolved, in-project)

- `<object>` (imcui/src/components/dashboard/ImportPanel.spec.ts) → passthrough(name)`(L174)`
- `<module>` (imcui/src/components/dashboard/ImportPanel.spec.ts) → previewFixture()`(L339)`, outcomeFixture(overrides)`(L340)`, mountPanel(mobile)`(L345)`, button(wrapper, startsWith)`(L347)`, analyse(wrapper, file)`(L368)`, itemRows(wrapper)`(L373)`, previewWithNote(note)`(L444)`, chip(wrapper, label)`(L520)`
- `setup(props, param)` (imcui/src/components/dashboard/ImportPanel.spec.ts:239) → optionLabel(option)`(L192)`
- `previewWithNote(note)` (imcui/src/components/dashboard/ImportPanel.spec.ts:387) → previewFixture()`(L388)`
- `previewWithSuggestion(note, suggestion)` (imcui/src/components/dashboard/ImportPanel.spec.ts:401) → previewWithNote(note)`(L402)`
- `correctedPreview(label)` (imcui/src/components/dashboard/ImportPanel.spec.ts:425) → previewFixture()`(L426)`
- `setAttribute(wrapper, code, value)` (imcui/src/components/dashboard/ImportPanel.spec.ts:526) → attributeRows(wrapper)`(L527)`, setAttributeRows(wrapper, rows)`(L528)`
- `analyse(wrapper, file)` (imcui/src/components/dashboard/ImportPanel.spec.ts:531) → button(wrapper, startsWith)`(L534)`
- `openRedRow(wrapper)` (imcui/src/components/dashboard/ImportPanel.spec.ts:1128) → itemRows(wrapper)`(L1129)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `previewFixture()` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:339)`, previewWithNote(note)`(imcui/src/components/dashboard/ImportPanel.spec.ts:388)`, correctedPreview(label)`(imcui/src/components/dashboard/ImportPanel.spec.ts:426)`
- `previewWithNote(note)` ← previewWithSuggestion(note, suggestion)`(imcui/src/components/dashboard/ImportPanel.spec.ts:402)`, <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:444)`
- `button(wrapper, startsWith)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:347)`, analyse(wrapper, file)`(imcui/src/components/dashboard/ImportPanel.spec.ts:534)`
- `itemRows(wrapper)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:373)`, openRedRow(wrapper)`(imcui/src/components/dashboard/ImportPanel.spec.ts:1129)`
- `attributeRows(wrapper)` ← setAttribute(wrapper, code, value)`(imcui/src/components/dashboard/ImportPanel.spec.ts:527)`, <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1161)`
- `setAttributeRows(wrapper, rows)` ← setAttribute(wrapper, code, value)`(imcui/src/components/dashboard/ImportPanel.spec.ts:528)`, <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1411)`
- `passthrough(name)` ← <object>`(imcui/src/components/dashboard/ImportPanel.spec.ts:174)`
- `optionLabel(option)` ← setup(props, param)`(imcui/src/components/dashboard/ImportPanel.spec.ts:192)`
- `previewWithSuggestion(note, suggestion)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:598)`
- `outcomeFixture(overrides)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:340)`
- `correctedPreview(label)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1214)`
- `mountPanel(mobile)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:345)`
- `checkbox(wrapper, label)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:580)`
- `chip(wrapper, label)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:520)`
- `input(wrapper, label)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1159)`
- `select(wrapper, label)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1160)`
- `attributeRow(rows, code)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1161)`
- `setAttribute(wrapper, code, value)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1390)`
- `analyse(wrapper, file)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:368)`
- `catalogueFixture()` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:551)`
- `openRedRow(wrapper)` ← <module>`(imcui/src/components/dashboard/ImportPanel.spec.ts:1141)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/dashboard/ImportPanel.spec.ts` — h ×18, find ×7, default ×6

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 30}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **662** of 777 call sites (85%). Unresolved ones stay `?`-less and are not guessed.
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
