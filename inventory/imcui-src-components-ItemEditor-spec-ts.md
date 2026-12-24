# AI Inventory — InventoryManagementContainers / imcui/src/components/ItemEditor.spec.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **12 symbols** across **1 file** (0 C#, 0 Python, 12 JS/TS/Vue) · **51 resolved** in-project call edges, 25 unresolved (framework or dynamic). Analyzer states: {'ok': 12}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/ItemEditor.spec.ts` — 317 lines, 12 symbols

- `L33` **method** `setup.onInput`(event)
- `L44` **method** `default`()
- `L85` **method** `setup`(props, param) · → 1 (optionLabel)
- `L89` **method** `setup.onClick`(event)
- `L108` **method** `render`()
- `L110` **function** `optionLabel`(option) · ← 1
- `L127` **function** `rowsFixture`() · ← 1
- `L135` **interface** `MountOverrides` — fields: `mode:'tree'|'group', label:string, parent:string|number|null, parentOptions:{label:string;value:string|number|null}[, readonly:boolean, copy:Record<string,string>, labelRule:(value:string)=>boolean|string`
- `L145` **function** `mountEditor`(overrides = ...) · → 1 (rowsFixture) · ← 15
- `L165` **function** `nameInput`(wrapper, label = ...) · ← 12
- `L173` **function** `parentSelect`(wrapper) · ← 22
- `L266` **function** `required`(value)

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/ItemEditor.spec.ts) → mountEditor(overrides)`(L183)`, nameInput(wrapper, label)`(L185)`, parentSelect(wrapper)`(L186)`
- `setup(props, param)` (imcui/src/components/ItemEditor.spec.ts:85) → optionLabel(option)`(L70)`
- `mountEditor(overrides)` (imcui/src/components/ItemEditor.spec.ts:145) → rowsFixture()`(L150)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `optionLabel(option)` ← setup(props, param)`(imcui/src/components/ItemEditor.spec.ts:70)`
- `rowsFixture()` ← mountEditor(overrides)`(imcui/src/components/ItemEditor.spec.ts:150)`
- `mountEditor(overrides)` ← <module>`(imcui/src/components/ItemEditor.spec.ts:183)`
- `nameInput(wrapper, label)` ← <module>`(imcui/src/components/ItemEditor.spec.ts:185)`
- `parentSelect(wrapper)` ← <module>`(imcui/src/components/ItemEditor.spec.ts:186)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/ItemEditor.spec.ts` — h ×10, emit ×2, String ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 12}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **51** of 79 call sites (64%). Unresolved ones stay `?`-less and are not guessed.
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
