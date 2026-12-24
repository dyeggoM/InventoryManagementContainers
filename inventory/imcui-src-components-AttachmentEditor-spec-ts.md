# AI Inventory — InventoryManagementContainers / imcui/src/components/AttachmentEditor.spec.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **8 symbols** across **1 file** (0 C#, 0 Python, 8 JS/TS/Vue) · **69 resolved** in-project call edges, 10 unresolved (framework or dynamic). Analyzer states: {'ok': 8}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/AttachmentEditor.spec.ts` — 214 lines, 8 symbols

- `L6` **interface** `AttachmentRow` — fields: `id:number, itemId:number, type:string|null, fileName:string|null, filePath:string|null, thumbnailBase64:string|null, uploadBase64:string|null, file:File|null`
- `L45` **method** `render.onClick`(e)
- `L52` **method** `default`()
- `L82` **method** `render`()
- `L89` **function** `row`(overrides = ...) · ← 29
- `L93` **function** `currentRows`(wrapper) · ← 8
- `L102` **function** `mountEditor`(rows, types = ...) · ← 32
- `L108` **method** `mountEditor.onUpdate:modelValue`(value)

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/AttachmentEditor.spec.ts) → mountEditor(rows, types)`(L104)`, row(overrides)`(L104)`, currentRows(wrapper)`(L148)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `row(overrides)` ← <module>`(imcui/src/components/AttachmentEditor.spec.ts:104)`
- `currentRows(wrapper)` ← <module>`(imcui/src/components/AttachmentEditor.spec.ts:148)`
- `mountEditor(rows, types)` ← <module>`(imcui/src/components/AttachmentEditor.spec.ts:104)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/AttachmentEditor.spec.ts` — h ×6, $emit ×1, props ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 8}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **69** of 79 call sites (87%). Unresolved ones stay `?`-less and are not guessed.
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
