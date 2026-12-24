# AI Inventory — InventoryManagementContainers / imcui/src/services/utilities.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **5 symbols** across **1 file** (0 C#, 0 Python, 5 JS/TS/Vue) · **50 resolved** in-project call edges, 12 unresolved (framework or dynamic). Analyzer states: {'ok': 5}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/utilities.ts` — 52 lines, 5 symbols

- `L1` **function** `fileToBase64`(file)
- `L18` **function** `prettyLabel`(key) · ← 11
- `L22` **function** `asText`(value) · ← 31
- `L40` **function** `formatTimestamp`(value) · ← 8
- `L47` **function** `toDateInputValue`(value)

## Call graph (resolved, in-project)

- `AttributeEditor.attributeLabel(row)` (imcui/src/components/AttributeEditor.vue:258) → prettyLabel(key)`(L259)`
- `SetPieces.labelFor(code)` (imcui/src/components/SetPieces.vue:161) → prettyLabel(key)`(L162)`
- `TreeMasterDetail.labelFor(code)` (imcui/src/components/TreeMasterDetail.vue:460) → prettyLabel(key)`(L461)`
- `<module>` (imcui/src/components/dashboard/ArchivePanel.spec.ts) → formatTimestamp(value)`(L264)`
- `setup(_props, param)` (imcui/src/components/dashboard/ArchivePanel.spec.ts:157) → asText(value)`(L91)`
- `<module>` (imcui/src/components/dashboard/AuditPanel.spec.ts) → formatTimestamp(value)`(L214)`
- `setup(props)` (imcui/src/components/dashboard/AuditPanel.spec.ts:125) → asText(value)`(L86)`
- `setup(_props, param)` (imcui/src/components/dashboard/UsersPanel.spec.ts:215) → asText(value)`(L142)`
- `useAttributeCatalogue.labelOf(code)` (imcui/src/composables/useAttributeCatalogue.ts:46) → prettyLabel(key)`(L47)`
- `toEntry(raw)` (imcui/src/services/archive.ts:67) → asText(value)`(L78)`
- `toEntry.number(value)` (imcui/src/services/archive.ts:68) → asText(value)`(L69)`
- `toEntry.text(value)` (imcui/src/services/archive.ts:70) → asText(value)`(L71)`
- `toEntry(raw)` (imcui/src/services/audit.ts:53) → asText(value)`(L58)`
- `toStatus(value)` (imcui/src/services/import.ts:109) → asText(value)`(L110)`
- `toNumber(value)` (imcui/src/services/import.ts:114) → asText(value)`(L116)`
- `toNullableText(value)` (imcui/src/services/import.ts:120) → asText(value)`(L121)`
- `toReasons(value)` (imcui/src/services/import.ts:125) → asText(value)`(L127)`
- `toStringList(value)` (imcui/src/services/import.ts:130) → asText(value)`(L132)`
- `toRawCells(value)` (imcui/src/services/import.ts:135) → asText(value)`(L139)`
- `toItem(raw, sheet, used)` (imcui/src/services/import.ts:162) → asText(value)`(L172)`
- `toGroup(raw, sheet, used)` (imcui/src/services/import.ts:187) → asText(value)`(L190)`
- `toSheet(raw)` (imcui/src/services/import.ts:213) → asText(value)`(L215)`
- `toIssue(raw)` (imcui/src/services/import.ts:241) → asText(value)`(L244)`
- `toPreview(raw)` (imcui/src/services/import.ts:251) → asText(value)`(L258)`
- `decodeAccessToken(token)` (imcui/src/services/session.ts:93) → asText(value)`(L102)`
- `toUser(raw)` (imcui/src/services/users.ts:39) → asText(value)`(L48)`
- `usersService.impersonate(role)` (imcui/src/services/users.ts:86) → asText(value)`(L88)`
- `<module>` (imcui/src/services/utilities.spec.ts) → prettyLabel(key)`(L6)`, formatTimestamp(value)`(L24)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `asText(value)` ← setup(_props, param)`(imcui/src/components/dashboard/ArchivePanel.spec.ts:91)`, setup(props)`(imcui/src/components/dashboard/AuditPanel.spec.ts:86)`, setup(_props, param)`(imcui/src/components/dashboard/UsersPanel.spec.ts:142)`, toEntry.number(value)`(imcui/src/services/archive.ts:69)`, toEntry.text(value)`(imcui/src/services/archive.ts:71)`, toEntry(raw)`(imcui/src/services/archive.ts:78)` +15 more
- `prettyLabel(key)` ← AttributeEditor.attributeLabel(row)`(imcui/src/components/AttributeEditor.vue:259)`, SetPieces.labelFor(code)`(imcui/src/components/SetPieces.vue:162)`, TreeMasterDetail.labelFor(code)`(imcui/src/components/TreeMasterDetail.vue:461)`, useAttributeCatalogue.labelOf(code)`(imcui/src/composables/useAttributeCatalogue.ts:47)`, <module>`(imcui/src/services/utilities.spec.ts:6)`
- `formatTimestamp(value)` ← <module>`(imcui/src/components/dashboard/ArchivePanel.spec.ts:264)`, <module>`(imcui/src/components/dashboard/AuditPanel.spec.ts:214)`, <module>`(imcui/src/services/utilities.spec.ts:24)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/utilities.ts` — isNaN ×2, getTime ×2, resolve ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 5}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **50** of 62 call sites (80%). Unresolved ones stay `?`-less and are not guessed.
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
