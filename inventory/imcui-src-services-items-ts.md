# AI Inventory — InventoryManagementContainers / imcui/src/services/items.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **15 symbols** across **1 file** (0 C#, 0 Python, 15 JS/TS/Vue) · **19 resolved** in-project call edges, 5 unresolved (framework or dynamic). Analyzer states: {'ok': 15}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/items.ts` — 108 lines, 15 symbols

- `L4` **interface** `Item` — fields: `id:number, label:string, icon:string, children:Item[], parentId:number|null|undefined, attributes:string|undefined, parent:Item|undefined, attachments:Attachment[]|undefined, attachmentCount:number|undefined`
- `L16` **interface** `ItemReponse` — fields: `tree:Item[], panels:Item[]`
- `L21` **interface** `Attributes` — fields: `code:string, value:string`
- `L26` **interface** `FlattenedItem` — fields: `id:number, label:string, hierarchicalLabel:string, depth:number, originalItem:Item`
- `L34` **interface** `MoveChildrenResult` — fields: `moved:number`
- `L39` **method** `itemsService.getAll`()
- `L43` **method** `itemsService.getById`(id)
- `L47` **method** `itemsService.create`(item) · ← 1
- `L51` **method** `itemsService.update`(id, item)
- `L55` **method** `itemsService.delete`(id)
- `L59` **method** `itemsService.attachChildren`(parentId, ids) · ← 5
- `L63` **method** `itemsService.detachChild`(parentId, childId) · ← 3
- `L67` **method** `itemsService.findItem`(nodes, id) · → 1 (itemsService.findItem) · ← 6
- `L76` **method** `itemsService.rootCandidates`(tree, setId) · ← 2
- `L80` **method** `itemsService.flattenItems`(items, parentPath = ..., depth = ...) · → 1 (itemsService.flattenItems) · ← 2

## Call graph (resolved, in-project)

- `<module>` (imcui/src/pages/index/inventory.vue) → itemsService.findItem(nodes, id)`(L243)`, itemsService.rootCandidates(tree, setId)`(L246)`
- `inventory.flatten(nodes)` (imcui/src/pages/index/inventory.vue:168) → itemsService.flattenItems(items, parentPath, depth)`(L168)`
- `inventory.createSet()` (imcui/src/pages/index/inventory.vue:250) → itemsService.create(item)`(L262)`, itemsService.findItem(nodes, id)`(L269)`
- `inventory.attachPieces(ids)` (imcui/src/pages/index/inventory.vue:283) → itemsService.attachChildren(parentId, ids)`(L289)`
- `inventory.removePiece(childId)` (imcui/src/pages/index/inventory.vue:299) → itemsService.detachChild(parentId, childId)`(L305)`
- `<module>` (imcui/src/services/items.spec.ts) → itemsService.attachChildren(parentId, ids)`(L40)`, itemsService.detachChild(parentId, childId)`(L85)`, itemsService.findItem(nodes, id)`(L105)`, itemsService.rootCandidates(tree, setId)`(L119)`
- `itemsService.findItem(nodes, id)` (imcui/src/services/items.ts:67) → itemsService.findItem(nodes, id)`(L70)`
- `itemsService.flattenItems(items, parentPath, depth)` (imcui/src/services/items.ts:80) → itemsService.flattenItems(items, parentPath, depth)`(L97)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `itemsService.findItem(nodes, id)` ← <module>`(imcui/src/pages/index/inventory.vue:243)`, inventory.createSet()`(imcui/src/pages/index/inventory.vue:269)`, <module>`(imcui/src/services/items.spec.ts:105)`, itemsService.findItem(nodes, id)`(imcui/src/services/items.ts:70)`
- `itemsService.attachChildren(parentId, ids)` ← inventory.attachPieces(ids)`(imcui/src/pages/index/inventory.vue:289)`, <module>`(imcui/src/services/items.spec.ts:40)`
- `itemsService.detachChild(parentId, childId)` ← inventory.removePiece(childId)`(imcui/src/pages/index/inventory.vue:305)`, <module>`(imcui/src/services/items.spec.ts:85)`
- `itemsService.rootCandidates(tree, setId)` ← <module>`(imcui/src/pages/index/inventory.vue:246)`, <module>`(imcui/src/services/items.spec.ts:119)`
- `itemsService.flattenItems(items, parentPath, depth)` ← inventory.flatten(nodes)`(imcui/src/pages/index/inventory.vue:168)`, itemsService.flattenItems(items, parentPath, depth)`(imcui/src/services/items.ts:97)`
- `itemsService.create(item)` ← inventory.createSet()`(imcui/src/pages/index/inventory.vue:262)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/items.ts` — push ×2, filter ×1, toSorted ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 15}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **19** of 31 call sites (61%). Unresolved ones stay `?`-less and are not guessed.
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
