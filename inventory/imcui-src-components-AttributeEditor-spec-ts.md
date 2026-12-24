# AI Inventory — InventoryManagementContainers / imcui/src/components/AttributeEditor.spec.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **14 symbols** across **1 file** (0 C#, 0 Python, 14 JS/TS/Vue) · **206 resolved** in-project call edges, 34 unresolved (framework or dynamic). Analyzer states: {'ok': 14}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/AttributeEditor.spec.ts` — 444 lines, 14 symbols

- `L27` **function** `optionText`(option) · ← 1
- `L39` **method** `default`()
- `L93` **method** `render.onClick`(e)
- `L115` **method** `render`() · → 1 (optionText)
- `L146` **function** `rowsFixture`(extra = ...) · ← 57
- `L150` **interface** `MountOverrides` — fields: `types:Record<string,string>, lists:Record<string,CatalogueEntry[]>, createValue:(attributeCode:string,label:string)=>Pro, readonly:boolean, entries:CatalogueEntry[]`
- `L158` **function** `mountEditor`(rows, overrides = ...) · ← 57
- `L168` **method** `mountEditor.onUpdate:modelValue`(value)
- `L177` **function** `valueInput`(wrapper, rowIndex) · ← 21
- `L183` **function** `valueSelect`(wrapper, rowIndex) · ← 25
- `L189` **function** `currentRows`(wrapper) · ← 22
- `L193` **function** `typeIntoValueList`(wrapper, rowIndex, text) · → 2 (valueSelect) · ← 18
- `L252` **function** `nameOf`(wrapper) · ← 2
- `L380` **function** `resolveWrite`() · ← 3

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/AttributeEditor.spec.ts) → mountEditor(rows, overrides)`(L109)`, rowsFixture(extra)`(L109)`, valueInput(wrapper, rowIndex)`(L111)`, currentRows(wrapper)`(L139)`, nameOf(wrapper)`(L255)`, valueSelect(wrapper, rowIndex)`(L261)`, typeIntoValueList(wrapper, rowIndex, text)`(L280)`, resolveWrite()`(L322)`
- `render()` (imcui/src/components/AttributeEditor.spec.ts:115) → optionText(option)`(L63)`
- `typeIntoValueList(wrapper, rowIndex, text)` (imcui/src/components/AttributeEditor.spec.ts:193) → valueSelect(wrapper, rowIndex)`(L194)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `valueSelect(wrapper, rowIndex)` ← typeIntoValueList(wrapper, rowIndex, text)`(imcui/src/components/AttributeEditor.spec.ts:194)`, <module>`(imcui/src/components/AttributeEditor.spec.ts:261)`
- `optionText(option)` ← render()`(imcui/src/components/AttributeEditor.spec.ts:63)`
- `rowsFixture(extra)` ← <module>`(imcui/src/components/AttributeEditor.spec.ts:109)`
- `mountEditor(rows, overrides)` ← <module>`(imcui/src/components/AttributeEditor.spec.ts:109)`
- `valueInput(wrapper, rowIndex)` ← <module>`(imcui/src/components/AttributeEditor.spec.ts:111)`
- `currentRows(wrapper)` ← <module>`(imcui/src/components/AttributeEditor.spec.ts:139)`
- `typeIntoValueList(wrapper, rowIndex, text)` ← <module>`(imcui/src/components/AttributeEditor.spec.ts:280)`
- `nameOf(wrapper)` ← <module>`(imcui/src/components/AttributeEditor.spec.ts:255)`
- `resolveWrite()` ← <module>`(imcui/src/components/AttributeEditor.spec.ts:322)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/AttributeEditor.spec.ts` — h ×10, findAll ×3, String ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 14}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **206** of 240 call sites (85%). Unresolved ones stay `?`-less and are not guessed.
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
