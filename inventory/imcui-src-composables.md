# AI Inventory — InventoryManagementContainers / imcui/src/composables

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **54 symbols** across **4 files** (0 C#, 0 Python, 54 JS/TS/Vue) · **158 resolved** in-project call edges, 102 unresolved (framework or dynamic). Analyzer states: {'ok': 54}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/composables/useAttributeCatalogue.ts` — 123 lines, 7 symbols

- `L13` **function** `useAttributeCatalogue`(options = ...) · ← 4
- `L41` **function** `useAttributeCatalogue.groupCode`(group) · ← 2
- `L46` **function** `useAttributeCatalogue.labelOf`(code) · ← 1
- `L50` **function** `useAttributeCatalogue.labelOfValue`(attributeCode, valueCode) · → 1 (useAttributeCatalogue.labelOf)
- `L55` **function** `useAttributeCatalogue.load`() · → 1 (useAttributeCatalogue.groupCode) · ← 1
- `L84` **function** `useAttributeCatalogue.nextSortOrder`(parentId) · ← 1
- `L91` **function** `useAttributeCatalogue.createValue`(attributeCode, label) · → 3 (useAttributeCatalogue.groupCode, useAttributeCatalogue.load, useAttributeCatalogue.nextSortOrder)

### `imcui/src/composables/useFeedback.ts` — 94 lines, 10 symbols

- `L4` **function** `useFeedback`() · ← 20
- `L7` **function** `useFeedback.success`(message)
- `L11` **function** `useFeedback.error`(err, fallback = ...)
- `L21` **function** `useFeedback.info`(message)
- `L25` **function** `useFeedback.confirmDelete`(message) · → 3 (useFeedback.confirmDiscard.done)
- `L28` **local_function** `useFeedback.confirmDelete.done`(value)
- `L47` **function** `useFeedback.prompt`(title, label, message) · → 3 (useFeedback.confirmDiscard.done)
- `L50` **local_function** `useFeedback.prompt.done`(value)
- `L71` **function** `useFeedback.confirmDiscard`(message = ...) · → 3 (useFeedback.confirmDiscard.done)
- `L74` **local_function** `useFeedback.confirmDiscard.done`(value) · ← 9

### `imcui/src/composables/useTreeEditor.spec.ts` — 302 lines, 18 symbols

- `L15` **method** `useQuasar`()
- `L16` **method** `useFeedback`()
- `L20` **interface** `Row` — fields: `attributes:string`
- `L24` **interface** `Captured` — fields: `duplicate:Row, select:Row, reset:number`
- `L30` **function** `makeEditor`(captured) · → 1 (useTreeEditor) · ← 44
- `L52` **method** `makeEditor.addNew`()
- `L53` **method** `makeEditor.blank`()
- `L54` **method** `makeEditor.flatten`(nodes)
- `L73` **method** `makeEditor.onSelect`(entry)
- `L76` **method** `makeEditor.onReset`()
- `L79` **method** `makeEditor.onDuplicate`(source)
- `L82` **method** `makeEditor.dirtySnapshot`(entry)
- `L88` **function** `newCaptured`() · ← 44
- `L191` **method** `validate`()
- `L286` **method** `addNew`()
- `L287` **method** `blank`()
- `L288` **method** `flatten`()
- `L291` **method** `dirtySnapshot`(entry)

### `imcui/src/composables/useTreeEditor.ts` — 260 lines, 19 symbols

- `L5` **interface** `TreeEntry` — fields: `id:number, label:string, icon:string, children:TreeEntry[], parentId:number|null|undefined, attachmentCount:number|undefined, attributes:string|null|undefined, match:{code:string;value:string}|null, hit:boolean`
- `L17` **interface** `FlatEntry` — fields: `id:number, label:string, hierarchicalLabel:string, depth:number`
- `L24` **interface** `TreeService`
- `L31` **interface** `TreeEditorOptions` — fields: `service:TreeService<T>, addNew:()=>T, blank:()=>T, flatten:(nodes:T[])=>FlatEntry[], emptyMessage:string, deleteHint:string, splitter:number, onSelect:(entry:T)=>void|Promise<void>, onDuplicate:(source:T)=>void, onReset:()=>void, beforeSave:(entry:T)=>void, afterSave:(id:number)=>void|Promise<void>, validate:(entry:T)=>string|null, dirtySnapshot:(entry:T)=>string`
- `L48` **function** `useTreeEditor`(options) · → 1 (useFeedback) · ← 17
- `L71` **function** `useTreeEditor.markClean`() · ← 3
- `L78` **function** `useTreeEditor.collectExpandable`(nodes, acc = ...) · → 1 (useTreeEditor.collectExpandable) · ← 2
- `L89` **function** `useTreeEditor.findById`(nodes, id) · → 1 (useTreeEditor.findById) · ← 2
- `L98` **function** `useTreeEditor.loadData`() · → 1 (useTreeEditor.collectExpandable) · ← 2
- `L113` **function** `useTreeEditor.selectData`(id) · → 2 (useTreeEditor.findById, useTreeEditor.markClean)
- `L125` **function** `useTreeEditor.resetTreeItem`() · → 1 (useTreeEditor.markClean) · ← 3
- `L132` **function** `useTreeEditor.createEntry`() · → 1 (useTreeEditor.resetTreeItem) · ← 2
- `L139` **function** `useTreeEditor.createChildEntry`() · → 2 (useTreeEditor.createEntry, useTreeEditor.markClean)
- `L147` **function** `useTreeEditor.duplicateEntry`() · → 1 (useTreeEditor.createEntry)
- `L157` **function** `useTreeEditor.sendTreeItem`() · → 2 (useTreeEditor.loadData, useTreeEditor.resetTreeItem) · ← 1
- `L189` **function** `useTreeEditor.submitDialog`() · → 1 (useTreeEditor.sendTreeItem)
- `L197` **function** `useTreeEditor.deleteTreeItem`() · → 2 (useTreeEditor.loadData, useTreeEditor.resetTreeItem)
- `L214` **function** `useTreeEditor.parentOptions`()
- `L231` **local_function** `useTreeEditor.labelRule`(value)

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/TreeMasterDetail.vue) → useFeedback()`(L308)`
- `<module>` (imcui/src/components/dashboard/ArchivePanel.vue) → useFeedback()`(L167)`
- `<module>` (imcui/src/components/dashboard/ImportPanel.vue) → useFeedback()`(L320)`, useAttributeCatalogue(options)`(L577)`
- `useAttributeCatalogue.labelOfValue(attributeCode, valueCode)` (imcui/src/composables/useAttributeCatalogue.ts:50) → useAttributeCatalogue.labelOf(code)`(L52)`
- `useAttributeCatalogue.load()` (imcui/src/composables/useAttributeCatalogue.ts:55) → useAttributeCatalogue.groupCode(group)`(L75)`
- `useAttributeCatalogue.createValue(attributeCode, label)` (imcui/src/composables/useAttributeCatalogue.ts:91) → useAttributeCatalogue.groupCode(group)`(L97)`, useAttributeCatalogue.nextSortOrder(parentId)`(L108)`, useAttributeCatalogue.load()`(L118)`
- `useFeedback.confirmDelete(message)` (imcui/src/composables/useFeedback.ts:25) → useFeedback.confirmDiscard.done(value)`(L41)`
- `useFeedback.prompt(title, label, message)` (imcui/src/composables/useFeedback.ts:47) → useFeedback.confirmDiscard.done(value)`(L65)`
- `useFeedback.confirmDiscard(message)` (imcui/src/composables/useFeedback.ts:71) → useFeedback.confirmDiscard.done(value)`(L87)`
- `<module>` (imcui/src/composables/useTreeEditor.spec.ts) → makeEditor(captured)`(L99)`, newCaptured()`(L99)`, useTreeEditor(options)`(L184)`
- `makeEditor(captured)` (imcui/src/composables/useTreeEditor.spec.ts:30) → useTreeEditor(options)`(L50)`
- `useTreeEditor(options)` (imcui/src/composables/useTreeEditor.ts:48) → useFeedback()`(L49)`
- `useTreeEditor.collectExpandable(nodes, acc)` (imcui/src/composables/useTreeEditor.ts:78) → useTreeEditor.collectExpandable(nodes, acc)`(L83)`
- `useTreeEditor.findById(nodes, id)` (imcui/src/composables/useTreeEditor.ts:89) → useTreeEditor.findById(nodes, id)`(L92)`
- `useTreeEditor.loadData()` (imcui/src/composables/useTreeEditor.ts:98) → useTreeEditor.collectExpandable(nodes, acc)`(L108)`
- `useTreeEditor.selectData(id)` (imcui/src/composables/useTreeEditor.ts:113) → useTreeEditor.findById(nodes, id)`(L114)`, useTreeEditor.markClean()`(L118)`
- `useTreeEditor.resetTreeItem()` (imcui/src/composables/useTreeEditor.ts:125) → useTreeEditor.markClean()`(L129)`
- `useTreeEditor.createEntry()` (imcui/src/composables/useTreeEditor.ts:132) → useTreeEditor.resetTreeItem()`(L133)`
- `useTreeEditor.createChildEntry()` (imcui/src/composables/useTreeEditor.ts:139) → useTreeEditor.createEntry()`(L142)`, useTreeEditor.markClean()`(L144)`
- `useTreeEditor.duplicateEntry()` (imcui/src/composables/useTreeEditor.ts:147) → useTreeEditor.createEntry()`(L150)`
- `useTreeEditor.sendTreeItem()` (imcui/src/composables/useTreeEditor.ts:157) → useTreeEditor.resetTreeItem()`(L178)`, useTreeEditor.loadData()`(L179)`
- `useTreeEditor.submitDialog()` (imcui/src/composables/useTreeEditor.ts:189) → useTreeEditor.sendTreeItem()`(L190)`
- `useTreeEditor.deleteTreeItem()` (imcui/src/composables/useTreeEditor.ts:197) → useTreeEditor.resetTreeItem()`(L207)`, useTreeEditor.loadData()`(L208)`
- `<module>` (imcui/src/pages/index/configuration.vue) → useTreeEditor(options)`(L138)`
- `<module>` (imcui/src/pages/index/inventory.vue) → useFeedback()`(L77)`, useAttributeCatalogue(options)`(L92)`, useTreeEditor(options)`(L141)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `useFeedback()` ← <module>`(imcui/src/components/TreeMasterDetail.vue:308)`, <module>`(imcui/src/components/dashboard/ArchivePanel.vue:167)`, <module>`(imcui/src/components/dashboard/ImportPanel.vue:320)`, useTreeEditor(options)`(imcui/src/composables/useTreeEditor.ts:49)`, <module>`(imcui/src/pages/index/inventory.vue:77)`
- `useTreeEditor(options)` ← makeEditor(captured)`(imcui/src/composables/useTreeEditor.spec.ts:50)`, <module>`(imcui/src/composables/useTreeEditor.spec.ts:184)`, <module>`(imcui/src/pages/index/configuration.vue:138)`, <module>`(imcui/src/pages/index/inventory.vue:141)`
- `useFeedback.confirmDiscard.done(value)` ← useFeedback.confirmDelete(message)`(imcui/src/composables/useFeedback.ts:41)`, useFeedback.prompt(title, label, message)`(imcui/src/composables/useFeedback.ts:65)`, useFeedback.confirmDiscard(message)`(imcui/src/composables/useFeedback.ts:87)`
- `useTreeEditor.markClean()` ← useTreeEditor.selectData(id)`(imcui/src/composables/useTreeEditor.ts:118)`, useTreeEditor.resetTreeItem()`(imcui/src/composables/useTreeEditor.ts:129)`, useTreeEditor.createChildEntry()`(imcui/src/composables/useTreeEditor.ts:144)`
- `useTreeEditor.resetTreeItem()` ← useTreeEditor.createEntry()`(imcui/src/composables/useTreeEditor.ts:133)`, useTreeEditor.sendTreeItem()`(imcui/src/composables/useTreeEditor.ts:178)`, useTreeEditor.deleteTreeItem()`(imcui/src/composables/useTreeEditor.ts:207)`
- `useAttributeCatalogue(options)` ← <module>`(imcui/src/components/dashboard/ImportPanel.vue:577)`, <module>`(imcui/src/pages/index/inventory.vue:92)`
- `useAttributeCatalogue.groupCode(group)` ← useAttributeCatalogue.load()`(imcui/src/composables/useAttributeCatalogue.ts:75)`, useAttributeCatalogue.createValue(attributeCode, label)`(imcui/src/composables/useAttributeCatalogue.ts:97)`
- `useTreeEditor.collectExpandable(nodes, acc)` ← useTreeEditor.collectExpandable(nodes, acc)`(imcui/src/composables/useTreeEditor.ts:83)`, useTreeEditor.loadData()`(imcui/src/composables/useTreeEditor.ts:108)`
- `useTreeEditor.findById(nodes, id)` ← useTreeEditor.findById(nodes, id)`(imcui/src/composables/useTreeEditor.ts:92)`, useTreeEditor.selectData(id)`(imcui/src/composables/useTreeEditor.ts:114)`
- `useTreeEditor.loadData()` ← useTreeEditor.sendTreeItem()`(imcui/src/composables/useTreeEditor.ts:179)`, useTreeEditor.deleteTreeItem()`(imcui/src/composables/useTreeEditor.ts:208)`
- `useTreeEditor.createEntry()` ← useTreeEditor.createChildEntry()`(imcui/src/composables/useTreeEditor.ts:142)`, useTreeEditor.duplicateEntry()`(imcui/src/composables/useTreeEditor.ts:150)`
- `useAttributeCatalogue.labelOf(code)` ← useAttributeCatalogue.labelOfValue(attributeCode, valueCode)`(imcui/src/composables/useAttributeCatalogue.ts:52)`
- `useAttributeCatalogue.load()` ← useAttributeCatalogue.createValue(attributeCode, label)`(imcui/src/composables/useAttributeCatalogue.ts:118)`
- `useAttributeCatalogue.nextSortOrder(parentId)` ← useAttributeCatalogue.createValue(attributeCode, label)`(imcui/src/composables/useAttributeCatalogue.ts:108)`
- `makeEditor(captured)` ← <module>`(imcui/src/composables/useTreeEditor.spec.ts:99)`
- `newCaptured()` ← <module>`(imcui/src/composables/useTreeEditor.spec.ts:99)`
- `useTreeEditor.sendTreeItem()` ← useTreeEditor.submitDialog()`(imcui/src/composables/useTreeEditor.ts:190)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/composables/useAttributeCatalogue.ts` — ref ×5, set ×3, find ×3
- `imcui/src/composables/useFeedback.ts` — notify ×3, resolve ×3, onDismiss ×3
- `imcui/src/composables/useTreeEditor.spec.ts` — stringify ×2, concat ×1, flatMap ×1
- `imcui/src/composables/useTreeEditor.ts` — ref ×11, error ×4, blank ×3

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 54}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **158** of 270 call sites (58%). Unresolved ones stay `?`-less and are not guessed.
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
