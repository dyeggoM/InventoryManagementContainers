# AI Inventory — InventoryManagementContainers / imcui/src/services/search.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **6 symbols** across **1 file** (0 C#, 0 Python, 6 JS/TS/Vue) · **57 resolved** in-project call edges, 19 unresolved (framework or dynamic). Analyzer states: {'ok': 6}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/search.ts` — 85 lines, 6 symbols

- `L3` **interface** `MatchedPair` — fields: `code:string, value:string`
- `L8` **function** `normalizeKey`(value) · ← 2
- `L16` **function** `attributeMatch`(node, needle, attributeLabel) · → 2 (normalizeKey) · ← 12
- `L54` **function** `filterTree`(nodes, needle, attributeLabel) · → 2 (attributeMatch, filterTree) · ← 22
- `L75` **function** `countMatches`(nodes) · → 1 (countMatches) · ← 15
- `L82` **function** `shortValue`(value, max = ...) · ← 6

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/SetPieces.vue) → filterTree(nodes, needle, attributeLabel)`(L167)`, countMatches(nodes)`(L170)`
- `<module>` (imcui/src/components/TreeMasterDetail.vue) → filterTree(nodes, needle, attributeLabel)`(L363)`, countMatches(nodes)`(L366)`
- `<module>` (imcui/src/services/search.spec.ts) → attributeMatch(node, needle, attributeLabel)`(L21)`, filterTree(nodes, needle, attributeLabel)`(L49)`, countMatches(nodes)`(L80)`, shortValue(value, max)`(L89)`
- `attributeMatch(node, needle, attributeLabel)` (imcui/src/services/search.ts:16) → normalizeKey(value)`(L32)`
- `filterTree(nodes, needle, attributeLabel)` (imcui/src/services/search.ts:54) → filterTree(nodes, needle, attributeLabel)`(L63)`, attributeMatch(node, needle, attributeLabel)`(L65)`
- `countMatches(nodes)` (imcui/src/services/search.ts:75) → countMatches(nodes)`(L77)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `filterTree(nodes, needle, attributeLabel)` ← <module>`(imcui/src/components/SetPieces.vue:167)`, <module>`(imcui/src/components/TreeMasterDetail.vue:363)`, <module>`(imcui/src/services/search.spec.ts:49)`, filterTree(nodes, needle, attributeLabel)`(imcui/src/services/search.ts:63)`
- `countMatches(nodes)` ← <module>`(imcui/src/components/SetPieces.vue:170)`, <module>`(imcui/src/components/TreeMasterDetail.vue:366)`, <module>`(imcui/src/services/search.spec.ts:80)`, countMatches(nodes)`(imcui/src/services/search.ts:77)`
- `attributeMatch(node, needle, attributeLabel)` ← <module>`(imcui/src/services/search.spec.ts:21)`, filterTree(nodes, needle, attributeLabel)`(imcui/src/services/search.ts:65)`
- `normalizeKey(value)` ← attributeMatch(node, needle, attributeLabel)`(imcui/src/services/search.ts:32)`
- `shortValue(value, max)` ← <module>`(imcui/src/services/search.spec.ts:89)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/search.ts` — toLowerCase ×5, includes ×3, replace ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 6}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **57** of 76 call sites (75%). Unresolved ones stay `?`-less and are not guessed.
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
