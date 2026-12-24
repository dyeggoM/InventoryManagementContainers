# AI Inventory — InventoryManagementContainers / Testing/AttachmentTrashTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **10 symbols** across **1 file** (10 C#, 0 Python, 0 JS/TS/Vue) · **30 resolved** in-project call edges, 370 unresolved (framework or dynamic). Analyzer states: {'ok': 10}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/AttachmentTrashTests.cs` — 229 lines, 10 symbols

- `L15` **type** `AttachmentTrashTests` : ApiTestBase
- `L18` **method** `AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger`() → Task · → 8 (AttachmentTrashTests.Live, AttachmentTrashTests.PhotoBytes, AttachmentTrashTests.Trashed, AttachmentTrashTests.UploadAsync)
- `L48` **method** `AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack`() → Task · → 8 (AttachmentTrashTests.Live, AttachmentTrashTests.PhotoBytes, AttachmentTrashTests.Trashed, AttachmentTrashTests.UploadAsync)
- `L88` **method** `AttachmentTrashTests.Purge_DestroysTheFilesTheLedgerWasHolding`() → Task · → 8 (AttachmentTrashTests.PhotoBytes, AttachmentTrashTests.Trashed, AttachmentTrashTests.UploadAsync)
- `L116` **method** `AttachmentTrashTests.Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost`() → Task · → 6 (AttachmentTrashTests.PhotoBytes, AttachmentTrashTests.Trashed, AttachmentTrashTests.UploadAsync)
- `L146` **method** `AttachmentTrashTests.TrashOperations_RefuseAPathThatEscapesTheMediaRoot`() → void
- `L186` **method** `AttachmentTrashTests.UploadAsync`(int itemId, string fileName, byte[] bytes) → Task<JsonElement> · ← 8
- `L202` **method** `AttachmentTrashTests.Live`(string relativePath) → string · ← 4
- `L205` **method** `AttachmentTrashTests.Trashed`(string relativePath) → string · ← 10
- `L215` **method** `AttachmentTrashTests.PhotoBytes`() → byte[] · ← 8

## Call graph (resolved, in-project)

- `AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()` (Testing/AttachmentTrashTests.cs:18) → AttachmentTrashTests.PhotoBytes()`(L22)`, AttachmentTrashTests.UploadAsync(int itemId, string fileName, byte[] bytes)`(L23)`, AttachmentTrashTests.Live(string relativePath)`(L25)`, AttachmentTrashTests.Trashed(string relativePath)`(L26)`
- `AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack()` (Testing/AttachmentTrashTests.cs:48) → AttachmentTrashTests.PhotoBytes()`(L52)`, AttachmentTrashTests.UploadAsync(int itemId, string fileName, byte[] bytes)`(L53)`, AttachmentTrashTests.Live(string relativePath)`(L66)`, AttachmentTrashTests.Trashed(string relativePath)`(L67)`
- `AttachmentTrashTests.Purge_DestroysTheFilesTheLedgerWasHolding()` (Testing/AttachmentTrashTests.cs:88) → AttachmentTrashTests.UploadAsync(int itemId, string fileName, byte[] bytes)`(L92)`, AttachmentTrashTests.PhotoBytes()`(L92)`, AttachmentTrashTests.Trashed(string relativePath)`(L95)`
- `AttachmentTrashTests.Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost()` (Testing/AttachmentTrashTests.cs:116) → AttachmentTrashTests.UploadAsync(int itemId, string fileName, byte[] bytes)`(L120)`, AttachmentTrashTests.PhotoBytes()`(L120)`, AttachmentTrashTests.Trashed(string relativePath)`(L123)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `AttachmentTrashTests.UploadAsync(int itemId, string fileName, byte[] bytes)` ← AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()`(Testing/AttachmentTrashTests.cs:23)`, AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack()`(Testing/AttachmentTrashTests.cs:53)`, AttachmentTrashTests.Purge_DestroysTheFilesTheLedgerWasHolding()`(Testing/AttachmentTrashTests.cs:92)`, AttachmentTrashTests.Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost()`(Testing/AttachmentTrashTests.cs:120)`
- `AttachmentTrashTests.Trashed(string relativePath)` ← AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()`(Testing/AttachmentTrashTests.cs:26)`, AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack()`(Testing/AttachmentTrashTests.cs:67)`, AttachmentTrashTests.Purge_DestroysTheFilesTheLedgerWasHolding()`(Testing/AttachmentTrashTests.cs:95)`, AttachmentTrashTests.Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost()`(Testing/AttachmentTrashTests.cs:123)`
- `AttachmentTrashTests.PhotoBytes()` ← AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()`(Testing/AttachmentTrashTests.cs:22)`, AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack()`(Testing/AttachmentTrashTests.cs:52)`, AttachmentTrashTests.Purge_DestroysTheFilesTheLedgerWasHolding()`(Testing/AttachmentTrashTests.cs:92)`, AttachmentTrashTests.Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost()`(Testing/AttachmentTrashTests.cs:120)`
- `AttachmentTrashTests.Live(string relativePath)` ← AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()`(Testing/AttachmentTrashTests.cs:25)`, AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack()`(Testing/AttachmentTrashTests.cs:66)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/AttachmentTrashTests.cs` — EqualConstraint Is.EqualTo ×38, void Assert.That<bool> ×30, JsonElement JsonElement.GetProperty ×22

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 10}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **30** of 422 call sites (7%). Unresolved ones stay `?`-less and are not guessed.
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
