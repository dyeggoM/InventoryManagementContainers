# AI Inventory — InventoryManagementContainers / imcui/src/services/attachment.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **8 symbols** across **1 file** (0 C#, 0 Python, 8 JS/TS/Vue) · **10 resolved** in-project call edges, 5 unresolved (framework or dynamic). Analyzer states: {'ok': 8}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/attachment.ts` — 47 lines, 8 symbols

- `L3` **interface** `Attachment` — fields: `id:number, itemId:number, type:string|null, fileName:string|null, filePath:string|null, thumbnailBase64:string|null, uploadBase64:string|null, attributes:string|null`
- `L15` **method** `attachmentsService.getAll`()
- `L19` **method** `attachmentsService.getById`(id)
- `L23` **method** `attachmentsService.getAllByItemId`(id) · ← 1
- `L27` **method** `attachmentsService.create`(attachment)
- `L31` **method** `attachmentsService.upload`(itemId, file, type) · ← 1
- `L40` **method** `attachmentsService.delete`(id) · ← 1
- `L44` **method** `attachmentsService.fetchFile`(id) · ← 7

## Call graph (resolved, in-project)

- `FilePreviewDialog.load()` (imcui/src/components/FilePreviewDialog.vue:142) → attachmentsService.fetchFile(id)`(L155)`
- `inventory.afterSave(id)` (imcui/src/pages/index/inventory.vue:215) → attachmentsService.upload(itemId, file, type)`(L223)`
- `inventory.loadAttachments(id)` (imcui/src/pages/index/inventory.vue:333) → attachmentsService.getAllByItemId(id)`(L335)`
- `inventory.removeAttachment(index)` (imcui/src/pages/index/inventory.vue:359) → attachmentsService.delete(id)`(L371)`
- `<module>` (imcui/src/services/attachment.spec.ts) → attachmentsService.fetchFile(id)`(L34)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `attachmentsService.fetchFile(id)` ← FilePreviewDialog.load()`(imcui/src/components/FilePreviewDialog.vue:155)`, <module>`(imcui/src/services/attachment.spec.ts:34)`
- `attachmentsService.getAllByItemId(id)` ← inventory.loadAttachments(id)`(imcui/src/pages/index/inventory.vue:335)`
- `attachmentsService.upload(itemId, file, type)` ← inventory.afterSave(id)`(imcui/src/pages/index/inventory.vue:223)`
- `attachmentsService.delete(id)` ← inventory.removeAttachment(index)`(imcui/src/pages/index/inventory.vue:371)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/attachment.ts` — append ×4, String ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 8}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **10** of 22 call sites (45%). Unresolved ones stay `?`-less and are not guessed.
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
