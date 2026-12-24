# AI Inventory — InventoryManagementContainers / imcui/src/components/FilePreviewDialog.vue

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **16 symbols** across **1 file** (0 C#, 0 Python, 16 JS/TS/Vue) · **16 resolved** in-project call edges, 10 unresolved (framework or dynamic). Analyzer states: {'ok': 16}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/FilePreviewDialog.vue` — 277 lines, 16 symbols

- `L1` **component** `FilePreviewDialog` (SFC) — state: `blob, objectUrl, loading, errorMessage, title, kind`
- `L99` **function** `FilePreviewDialog.extensionOf`(name) · ← 2
- `L142` **function** `FilePreviewDialog.load`() · → 1 (FilePreviewDialog.releaseObjectUrl) · ← 4
- `L167` **function** `FilePreviewDialog.reset`() · → 1 (FilePreviewDialog.releaseObjectUrl) · ← 2
- `L175` **function** `FilePreviewDialog.close`()
- `L179` **function** `FilePreviewDialog.download`()
- `L192` **function** `FilePreviewDialog.releaseObjectUrl`() · ← 4
- `L200` **function** `FilePreviewDialog.pushHistoryEntry`() · ← 2
- `L215` **function** `FilePreviewDialog.dropHistoryEntry`() · ← 2
- `L225` **function** `FilePreviewDialog.onPopState`()

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/FilePreviewDialog.vue) → FilePreviewDialog.extensionOf(name)`(L109)`, FilePreviewDialog.pushHistoryEntry()`(L117)`, FilePreviewDialog.load()`(L118)`, FilePreviewDialog.reset()`(L121)`, FilePreviewDialog.dropHistoryEntry()`(L122)`, FilePreviewDialog.releaseObjectUrl()`(L139)`
- `FilePreviewDialog.load()` (imcui/src/components/FilePreviewDialog.vue:142) → FilePreviewDialog.releaseObjectUrl()`(L143)`
- `FilePreviewDialog.reset()` (imcui/src/components/FilePreviewDialog.vue:167) → FilePreviewDialog.releaseObjectUrl()`(L172)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `FilePreviewDialog.releaseObjectUrl()` ← <module>`(imcui/src/components/FilePreviewDialog.vue:139)`, FilePreviewDialog.load()`(imcui/src/components/FilePreviewDialog.vue:143)`, FilePreviewDialog.reset()`(imcui/src/components/FilePreviewDialog.vue:172)`
- `FilePreviewDialog.extensionOf(name)` ← <module>`(imcui/src/components/FilePreviewDialog.vue:109)`
- `FilePreviewDialog.load()` ← <module>`(imcui/src/components/FilePreviewDialog.vue:118)`
- `FilePreviewDialog.reset()` ← <module>`(imcui/src/components/FilePreviewDialog.vue:121)`
- `FilePreviewDialog.pushHistoryEntry()` ← <module>`(imcui/src/components/FilePreviewDialog.vue:117)`
- `FilePreviewDialog.dropHistoryEntry()` ← <module>`(imcui/src/components/FilePreviewDialog.vue:122)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/FilePreviewDialog.vue` — lastIndexOf ×1, slice ×1, createObjectURL ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 16}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **16** of 28 call sites (57%). Unresolved ones stay `?`-less and are not guessed.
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
