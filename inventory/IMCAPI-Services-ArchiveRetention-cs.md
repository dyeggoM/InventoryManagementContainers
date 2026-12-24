# AI Inventory — InventoryManagementContainers / IMCAPI/Services/ArchiveRetention.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **7 symbols** across **1 file** (7 C#, 0 Python, 0 JS/TS/Vue) · **16 resolved** in-project call edges, 30 unresolved (framework or dynamic). Analyzer states: {'ok': 7}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/ArchiveRetention.cs` — 80 lines, 7 symbols

- `L7` **type** `Services.ArchiveRetention`
- `L15` **constructor** `Services.ArchiveRetention.#ctor`(ApplicationContext context, AttachmentStorage attachments, AuditLogWriter audit)
- `L22` **method** `Services.ArchiveRetention.ResolveDays`(int? requested, IConfiguration configuration) → int · ← 10
- `L32` **method** `Services.ArchiveRetention.PurgeAsync`(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken = default(CancellationToken)) → Task<PurgeResult> · → 2 (Services.ArchiveRetention.ReadAttachmentPaths) · ← 4
- `L60` **type** `Services.ArchiveRetention.PurgeResult`
- `L62` **method** `Services.ArchiveRetention.ReadAttachmentPaths`(string? json) → IEnumerable<string?> · ← 2
- `L79` **type** `Services.ArchiveRetention.AttachmentSnapshot`

## Call graph (resolved, in-project)

- `Controllers.ItemController.PurgeArchive(int? olderThanDays, CancellationToken cancellationToken)` (IMCAPI/Controllers/ItemController.cs:389) → Services.ArchiveRetention.ResolveDays(int? requested, IConfiguration configuration)`(L393)`, Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)`(L407)`
- `Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)` (IMCAPI/Services/ArchiveRetention.cs:32) → Services.ArchiveRetention.ReadAttachmentPaths(string? json)`(L41)`
- `Services.ArchiveRetentionSweeper.SweepOnceAsync(CancellationToken cancellationToken)` (IMCAPI/Services/ArchiveRetentionSweeper.cs:49) → Services.ArchiveRetention.ResolveDays(int? requested, IConfiguration configuration)`(L51)`, Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)`(L72)`
- `ArchiveRetentionTests.TheAgeResolvesInTheDocumentedOrder()` (Testing/ArchiveRetentionTests.cs:112) → Services.ArchiveRetention.ResolveDays(int? requested, IConfiguration configuration)`(L119)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.ArchiveRetention.ResolveDays(int? requested, IConfiguration configuration)` ← Controllers.ItemController.PurgeArchive(int? olderThanDays, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:393)`, Services.ArchiveRetentionSweeper.SweepOnceAsync(CancellationToken cancellationToken)`(IMCAPI/Services/ArchiveRetentionSweeper.cs:51)`, ArchiveRetentionTests.TheAgeResolvesInTheDocumentedOrder()`(Testing/ArchiveRetentionTests.cs:119)`
- `Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)` ← Controllers.ItemController.PurgeArchive(int? olderThanDays, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:407)`, Services.ArchiveRetentionSweeper.SweepOnceAsync(CancellationToken cancellationToken)`(IMCAPI/Services/ArchiveRetentionSweeper.cs:72)`
- `Services.ArchiveRetention.ReadAttachmentPaths(string? json)` ← Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)`(IMCAPI/Services/ArchiveRetention.cs:41)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/ArchiveRetention.cs` — bool int.TryParse ×4, bool string.IsNullOrWhiteSpace ×4, string? Environment.GetEnvironmentVariable ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 7}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **16** of 50 call sites (32%). Unresolved ones stay `?`-less and are not guessed.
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
