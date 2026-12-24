# AI Inventory — InventoryManagementContainers / imcui/src/services/constants.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **13 symbols** across **1 file** (0 C#, 0 Python, 13 JS/TS/Vue) · **12 resolved** in-project call edges, 4 unresolved (framework or dynamic). Analyzer states: {'ok': 13}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/constants.ts` — 100 lines, 13 symbols

- `L3` **interface** `Constants` — fields: `id:number, code:string|null|undefined, label:string, icon:string, children:Constants[], sortOrder:number, group:string|undefined, parentId:number|null|undefined, description:string|undefined, dataType:string|null|undefined, parent:Constants|undefined`
- `L17` **interface** `CatalogueEntry` — fields: `code:string, label:string`
- `L22` **function** `codeOf`(constant) · ← 4
- `L26` **function** `entryOf`(constant) · → 1 (codeOf) · ← 2
- `L30` **interface** `ConstantsReponse` — fields: `tree:Constants[], panels:Constants[]`
- `L35` **interface** `FlattenedConstant` — fields: `id:number, label:string, hierarchicalLabel:string, depth:number, originalConstant:Constants`
- `L44` **method** `constantsService.getAll`() · ← 1
- `L48` **method** `constantsService.getById`(id)
- `L52` **method** `constantsService.getByGroup`(group) · ← 2
- `L56` **method** `constantsService.create`(constant) · ← 1
- `L60` **method** `constantsService.update`(id, constant)
- `L64` **method** `constantsService.delete`(id)
- `L68` **method** `constantsService.flattenConstants`(constants, parentPath = ..., depth = ...) · → 1 (constantsService.flattenConstants) · ← 2

## Call graph (resolved, in-project)

- `useAttributeCatalogue(options)` (imcui/src/composables/useAttributeCatalogue.ts:13) → codeOf(constant)`(L27)`
- `useAttributeCatalogue.load()` (imcui/src/composables/useAttributeCatalogue.ts:55) → constantsService.getByGroup(group)`(L57)`, constantsService.getAll()`(L58)`, codeOf(constant)`(L67)`, entryOf(constant)`(L76)`
- `useAttributeCatalogue.createValue(attributeCode, label)` (imcui/src/composables/useAttributeCatalogue.ts:91) → codeOf(constant)`(L92)`, constantsService.create(constant)`(L103)`, entryOf(constant)`(L119)`
- `configuration.flatten(nodes)` (imcui/src/pages/index/configuration.vue:159) → constantsService.flattenConstants(constants, parentPath, depth)`(L159)`
- `inventory.loadConstants()` (imcui/src/pages/index/inventory.vue:315) → constantsService.getByGroup(group)`(L319)`
- `entryOf(constant)` (imcui/src/services/constants.ts:26) → codeOf(constant)`(L27)`
- `constantsService.flattenConstants(constants, parentPath, depth)` (imcui/src/services/constants.ts:68) → constantsService.flattenConstants(constants, parentPath, depth)`(L89)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `codeOf(constant)` ← useAttributeCatalogue(options)`(imcui/src/composables/useAttributeCatalogue.ts:27)`, useAttributeCatalogue.load()`(imcui/src/composables/useAttributeCatalogue.ts:67)`, useAttributeCatalogue.createValue(attributeCode, label)`(imcui/src/composables/useAttributeCatalogue.ts:92)`, entryOf(constant)`(imcui/src/services/constants.ts:27)`
- `entryOf(constant)` ← useAttributeCatalogue.load()`(imcui/src/composables/useAttributeCatalogue.ts:76)`, useAttributeCatalogue.createValue(attributeCode, label)`(imcui/src/composables/useAttributeCatalogue.ts:119)`
- `constantsService.getByGroup(group)` ← useAttributeCatalogue.load()`(imcui/src/composables/useAttributeCatalogue.ts:57)`, inventory.loadConstants()`(imcui/src/pages/index/inventory.vue:319)`
- `constantsService.flattenConstants(constants, parentPath, depth)` ← configuration.flatten(nodes)`(imcui/src/pages/index/configuration.vue:159)`, constantsService.flattenConstants(constants, parentPath, depth)`(imcui/src/services/constants.ts:89)`
- `constantsService.getAll()` ← useAttributeCatalogue.load()`(imcui/src/composables/useAttributeCatalogue.ts:58)`
- `constantsService.create(constant)` ← useAttributeCatalogue.createValue(attributeCode, label)`(imcui/src/composables/useAttributeCatalogue.ts:103)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/constants.ts` — push ×2, trim ×1, toSorted ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 13}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **12** of 22 call sites (54%). Unresolved ones stay `?`-less and are not guessed.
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
