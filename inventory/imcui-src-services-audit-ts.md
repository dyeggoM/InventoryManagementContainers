# AI Inventory — InventoryManagementContainers / imcui/src/services/audit.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **11 symbols** across **1 file** (0 C#, 0 Python, 11 JS/TS/Vue) · **42 resolved** in-project call edges, 17 unresolved (framework or dynamic). Analyzer states: {'ok': 11}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/audit.ts` — 151 lines, 11 symbols

- `L4` **interface** `AuditEntry` — fields: `id:string|number, occurredAtUtc:string, actorEmail:string, action:string, entity:string, entityId:string|number|null, before:unknown, after:unknown`
- `L15` **interface** `AuditQuery` — fields: `actor:string|null, entity:string|null, action:string|null, from:string|null, to:string|null, page:number, pageSize:number`
- `L25` **interface** `AuditPage` — fields: `items:AuditEntry[], total:number|null, page:number, pageSize:number, hasMore:boolean|undefined`
- `L33` **function** `buildAuditQuery`(query) · → 7 (buildAuditQuery.assign) · ← 4
- `L35` **local_function** `buildAuditQuery.assign`(key, value) · ← 7
- `L53` **function** `toEntry`(raw) · ← 2
- `L68` **function** `totalOf`(response) · ← 1
- `L77` **method** `auditService.search`(query = ...) · → 4 (buildAuditQuery, toEntry, totalOf) · ← 1
- `L102` **function** `csvCell`(value) · ← 8
- `L108` **function** `auditToCsv`(entries) · → 8 (csvCell) · ← 8
- `L137` **function** `formatAuditPayload`(value) · ← 11

## Call graph (resolved, in-project)

- `AuditPanel.load()` (imcui/src/components/dashboard/AuditPanel.vue:221) → auditService.search(query)`(L226)`
- `AuditPanel.exportCsv()` (imcui/src/components/dashboard/AuditPanel.vue:278) → auditToCsv(entries)`(L279)`
- `<module>` (imcui/src/services/audit.spec.ts) → buildAuditQuery(query)`(L17)`, auditToCsv(entries)`(L37)`, formatAuditPayload(value)`(L62)`
- `buildAuditQuery(query)` (imcui/src/services/audit.ts:33) → buildAuditQuery.assign(key, value)`(L41)`
- `auditService.search(query)` (imcui/src/services/audit.ts:77) → buildAuditQuery(query)`(L80)`, toEntry(raw)`(L83)`, totalOf(response)`(L94)`
- `auditToCsv(entries)` (imcui/src/services/audit.ts:108) → csvCell(value)`(L123)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `buildAuditQuery(query)` ← <module>`(imcui/src/services/audit.spec.ts:17)`, auditService.search(query)`(imcui/src/services/audit.ts:80)`
- `auditToCsv(entries)` ← AuditPanel.exportCsv()`(imcui/src/components/dashboard/AuditPanel.vue:279)`, <module>`(imcui/src/services/audit.spec.ts:37)`
- `buildAuditQuery.assign(key, value)` ← buildAuditQuery(query)`(imcui/src/services/audit.ts:41)`
- `toEntry(raw)` ← auditService.search(query)`(imcui/src/services/audit.ts:83)`
- `totalOf(response)` ← auditService.search(query)`(imcui/src/services/audit.ts:94)`
- `auditService.search(query)` ← AuditPanel.load()`(imcui/src/components/dashboard/AuditPanel.vue:226)`
- `csvCell(value)` ← auditToCsv(entries)`(imcui/src/services/audit.ts:123)`
- `formatAuditPayload(value)` ← <module>`(imcui/src/services/audit.spec.ts:62)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/audit.ts` — stringify ×3, join ×3, map ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 11}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **42** of 64 call sites (65%). Unresolved ones stay `?`-less and are not guessed.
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
