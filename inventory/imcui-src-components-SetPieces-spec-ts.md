# AI Inventory — InventoryManagementContainers / imcui/src/components/SetPieces.spec.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **17 symbols** across **1 file** (0 C#, 0 Python, 17 JS/TS/Vue) · **50 resolved** in-project call edges, 34 unresolved (framework or dynamic). Analyzer states: {'ok': 17}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/SetPieces.spec.ts` — 342 lines, 17 symbols

- `L25` **method** `setup.onClick`(event)
- `L62` **method** `setup.onInput`(event)
- `L73` **method** `default`()
- `L84` **method** `setup.onChange`()
- `L95` **function** `passthrough`(name) · ← 6
- `L98` **method** `passthrough.setup`(_props, param)
- `L126` **method** `setup`(_props, param)
- `L144` **method** `stubs.render`()
- `L148` **function** `item`(id, label, attributes) · ← 5
- `L163` **interface** `MountOverrides` — fields: `pieces:Item[], candidates:Item[], readonly:boolean, busy:boolean`
- `L170` **function** `mountSection`(overrides = ...) · ← 12
- `L185` **function** `button`(wrapper, label) · ← 5
- `L193` **function** `addButton`(wrapper) · → 1 (button) · ← 3
- `L197` **function** `openPicker`(wrapper) · → 1 (addButton) · ← 7
- `L201` **function** `searchInput`(wrapper) · ← 5
- `L207` **function** `rows`(wrapper) · ← 3
- `L211` **function** `rowLabels`(wrapper) · → 1 (rows) · ← 4

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/SetPieces.spec.ts) → passthrough(name)`(L116)`, item(id, label, attributes)`(L153)`, mountSection(overrides)`(L217)`, addButton(wrapper)`(L236)`, openPicker(wrapper)`(L267)`, rowLabels(wrapper)`(L269)`, searchInput(wrapper)`(L281)`, rows(wrapper)`(L290)`
- `<object>` (imcui/src/components/SetPieces.spec.ts) → passthrough(name)`(L137)`
- `addButton(wrapper)` (imcui/src/components/SetPieces.spec.ts:193) → button(wrapper, label)`(L194)`
- `openPicker(wrapper)` (imcui/src/components/SetPieces.spec.ts:197) → addButton(wrapper)`(L198)`
- `rowLabels(wrapper)` (imcui/src/components/SetPieces.spec.ts:211) → rows(wrapper)`(L212)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `passthrough(name)` ← <module>`(imcui/src/components/SetPieces.spec.ts:116)`, <object>`(imcui/src/components/SetPieces.spec.ts:137)`
- `button(wrapper, label)` ← addButton(wrapper)`(imcui/src/components/SetPieces.spec.ts:194)`, <module>`(imcui/src/components/SetPieces.spec.ts:297)`
- `addButton(wrapper)` ← openPicker(wrapper)`(imcui/src/components/SetPieces.spec.ts:198)`, <module>`(imcui/src/components/SetPieces.spec.ts:236)`
- `rows(wrapper)` ← rowLabels(wrapper)`(imcui/src/components/SetPieces.spec.ts:212)`, <module>`(imcui/src/components/SetPieces.spec.ts:290)`
- `item(id, label, attributes)` ← <module>`(imcui/src/components/SetPieces.spec.ts:153)`
- `mountSection(overrides)` ← <module>`(imcui/src/components/SetPieces.spec.ts:217)`
- `openPicker(wrapper)` ← <module>`(imcui/src/components/SetPieces.spec.ts:267)`
- `searchInput(wrapper)` ← <module>`(imcui/src/components/SetPieces.spec.ts:281)`
- `rowLabels(wrapper)` ← <module>`(imcui/src/components/SetPieces.spec.ts:269)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/SetPieces.spec.ts` — h ×10, default ×4, emit ×3

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 17}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **50** of 84 call sites (59%). Unresolved ones stay `?`-less and are not guessed.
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
