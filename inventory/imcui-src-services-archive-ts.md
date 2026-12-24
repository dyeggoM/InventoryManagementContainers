# AI Inventory — InventoryManagementContainers / imcui/src/services/archive.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **11 symbols** across **1 file** (0 C#, 0 Python, 11 JS/TS/Vue) · **45 resolved** in-project call edges, 8 unresolved (framework or dynamic). Analyzer states: {'ok': 11}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/archive.ts` — 121 lines, 11 symbols

- `L4` **interface** `ArchiveEntry` — fields: `archiveId:number, itemId:number, label:string, icon:string, parentId:number|null, attributes:string|null, isActive:boolean, createdAt:string|null, createdBy:string|null, updatedAt:string|null, updatedBy:string|null, deletedAtUtc:string|null, deletedById:string|null, deletedBy:string|null, attachmentsJson:string|null, restoredAtUtc:string|null, restoredById:string|null`
- `L24` **interface** `ArchiveQuery` — fields: `page:number, pageSize:number, from:string|null, to:string|null, actor:string|null, label:string|null`
- `L33` **interface** `ArchivePage` — fields: `items:ArchiveEntry[], page:number, pageSize:number, total:number|null, hasMore:boolean|undefined`
- `L41` **interface** `RestoredItem` — fields: `id:number, label:string, icon:string, parentId:number|null`
- `L48` **function** `buildArchiveQuery`(query) · → 6 (buildArchiveQuery.assign) · ← 6
- `L50` **local_function** `buildArchiveQuery.assign`(key, value) · ← 6
- `L67` **function** `toEntry`(raw) · → 13 (toEntry.number, toEntry.text) · ← 1
- `L68` **local_function** `toEntry.number`(value) · ← 2
- `L70` **local_function** `toEntry.text`(value) · ← 11
- `L97` **method** `archiveService.list`(query = ...) · → 2 (buildArchiveQuery, toEntry) · ← 12
- `L118` **method** `archiveService.restore`(itemId) · ← 7

## Call graph (resolved, in-project)

- `ArchivePanel.load()` (imcui/src/components/dashboard/ArchivePanel.vue:279) → archiveService.list(query)`(L283)`
- `ArchivePanel.confirmRestore()` (imcui/src/components/dashboard/ArchivePanel.vue:337) → archiveService.restore(itemId)`(L346)`
- `<module>` (imcui/src/services/archive.spec.ts) → buildArchiveQuery(query)`(L54)`, archiveService.list(query)`(L81)`, archiveService.restore(itemId)`(L152)`
- `buildArchiveQuery(query)` (imcui/src/services/archive.ts:48) → buildArchiveQuery.assign(key, value)`(L56)`
- `toEntry(raw)` (imcui/src/services/archive.ts:67) → toEntry.number(value)`(L76)`, toEntry.text(value)`(L81)`
- `archiveService.list(query)` (imcui/src/services/archive.ts:97) → buildArchiveQuery(query)`(L101)`, toEntry(raw)`(L104)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `buildArchiveQuery(query)` ← <module>`(imcui/src/services/archive.spec.ts:54)`, archiveService.list(query)`(imcui/src/services/archive.ts:101)`
- `archiveService.list(query)` ← ArchivePanel.load()`(imcui/src/components/dashboard/ArchivePanel.vue:283)`, <module>`(imcui/src/services/archive.spec.ts:81)`
- `archiveService.restore(itemId)` ← ArchivePanel.confirmRestore()`(imcui/src/components/dashboard/ArchivePanel.vue:346)`, <module>`(imcui/src/services/archive.spec.ts:152)`
- `buildArchiveQuery.assign(key, value)` ← buildArchiveQuery(query)`(imcui/src/services/archive.ts:56)`
- `toEntry(raw)` ← archiveService.list(query)`(imcui/src/services/archive.ts:104)`
- `toEntry.number(value)` ← toEntry(raw)`(imcui/src/services/archive.ts:76)`
- `toEntry.text(value)` ← toEntry(raw)`(imcui/src/services/archive.ts:81)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/archive.ts` — isFinite ×2, trim ×1, String ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 11}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **45** of 59 call sites (76%). Unresolved ones stay `?`-less and are not guessed.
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
