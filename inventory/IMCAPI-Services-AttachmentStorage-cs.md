# AI Inventory — InventoryManagementContainers / IMCAPI/Services/AttachmentStorage.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **22 symbols** across **1 file** (22 C#, 0 Python, 0 JS/TS/Vue) · **103 resolved** in-project call edges, 156 unresolved (framework or dynamic). Analyzer states: {'ok': 22}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/AttachmentStorage.cs` — 424 lines, 22 symbols

- `L5` **type** `Services.AttachmentStorage`
- `L14` **constructor** `Services.AttachmentStorage.#ctor`(IWebHostEnvironment environment, IConfiguration configuration)
- `L21` **type** `Services.AttachmentStorage.StoredAttachment`
- `L23` **method** `Services.AttachmentStorage.ApplyUploadAsync`(Attachment attachment, CancellationToken cancellationToken = default(CancellationToken)) → Task<string?> · → 4 (Services.AttachmentStorage.DecodePayload, Services.AttachmentStorage.SaveAsync) · ← 8
- `L55` **method** `Services.AttachmentStorage.SaveAsync`(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken = default(CancellationToken)) → Task<StoredAttachment> · → 4 (Services.AttachmentStorage.CreateThumbnail, Services.AttachmentStorage.DetectExtension) · ← 7
- `L76` **method** `Services.AttachmentStorage.DecodePayload`(string? payload) → byte[]? · ← 9
- `L98` **method** `Services.AttachmentStorage.ToAbsolute`(string relativePath) → string · → 2 (Services.AttachmentStorage.ResolveLive) · ← 5
- `L100` **method** `Services.AttachmentStorage.Delete`(string? relativePath) → void · → 4 (Services.AttachmentStorage.DeleteFile, Services.AttachmentStorage.ResolveLive) · ← 14
- `L102` **method** `Services.AttachmentStorage.MoveToTrash`(IEnumerable<string?> relativePaths) → void · → 8 (Services.AttachmentStorage.RemoveEmptyFolder, Services.AttachmentStorage.ResolveLive, Services.AttachmentStorage.ResolveTrash) · ← 6
- `L139` **method** `Services.AttachmentStorage.RestoreFromTrash`(IEnumerable<string?> relativePaths) → IReadOnlyList<string> · → 6 (Services.AttachmentStorage.RemoveEmptyFolder, Services.AttachmentStorage.ResolveLive, Services.AttachmentStorage.ResolveTrash) · ← 2
- `L182` **method** `Services.AttachmentStorage.DeleteFromTrash`(IEnumerable<string?> relativePaths) → void · → 4 (Services.AttachmentStorage.DeleteFile, Services.AttachmentStorage.ResolveTrash) · ← 4
- `L190` **method** `Services.AttachmentStorage.DeleteFile`(string? absolute) → void · → 2 (Services.AttachmentStorage.RemoveEmptyFolder) · ← 4
- `L214` **method** `Services.AttachmentStorage.RemoveEmptyFolder`(string? folder) → void · ← 8
- `L236` **method** `Services.AttachmentStorage.ResolveLive`(string? relativePath) → string? · → 4 (Services.AttachmentStorage.ResolveUnderMedia, Services.AttachmentStorage.SafeSegments) · ← 8
- `L238` **method** `Services.AttachmentStorage.ResolveTrash`(string? relativePath) → string? · → 4 (Services.AttachmentStorage.ResolveUnderMedia, Services.AttachmentStorage.SafeSegments) · ← 6
- `L259` **method** `Services.AttachmentStorage.ResolveUnderMedia`(string[]? segments) → string? · → 2 (Services.AttachmentStorage.IsInside) · ← 4
- `L271` **method** `Services.AttachmentStorage.IsInside`(string candidate, string root) → bool · → 4 (Services.AttachmentStorage.RealPath) · ← 2
- `L297` **method** `Services.AttachmentStorage.RealPath`(string absolute) → string · ← 4
- `L327` **method** `Services.AttachmentStorage.SafeSegments`(string? relativePath) → string[]? · ← 4
- `L360` **method** `Services.AttachmentStorage.ContentTypeFor`(string path) → string · ← 2
- `L373` **method** `Services.AttachmentStorage.CreateThumbnail`(byte[] content) → string? · ← 4
- `L405` **method** `Services.AttachmentStorage.DetectExtension`(byte[] content) → string · ← 2

## Call graph (resolved, in-project)

- `Controllers.AttachmentController.Post(Attachment data)` (IMCAPI/Controllers/AttachmentController.cs:27) → Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)`(L36)`, Services.AttachmentStorage.Delete(string? relativePath)`(L46)`
- `Controllers.AttachmentController.Upload(int itemId, string? type, string? fileName, IFormFile? file)` (IMCAPI/Controllers/AttachmentController.cs:51) → Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)`(L72)`, Services.AttachmentStorage.Delete(string? relativePath)`(L90)`
- `Controllers.AttachmentController.Delete(int id)` (IMCAPI/Controllers/AttachmentController.cs:107) → Services.AttachmentStorage.Delete(string? relativePath)`(L115)`
- `Controllers.AttachmentController.GetFile(int id)` (IMCAPI/Controllers/AttachmentController.cs:121) → Services.AttachmentStorage.ToAbsolute(string relativePath)`(L132)`, Services.AttachmentStorage.ContentTypeFor(string path)`(L135)`
- `Controllers.ItemController.PostLocked(Item data)` (IMCAPI/Controllers/ItemController.cs:53) → Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)`(L70)`
- `Controllers.ItemController.Delete(int id)` (IMCAPI/Controllers/ItemController.cs:301) → Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)`(L314)`
- `Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)` (IMCAPI/Controllers/ItemController.cs:417) → Services.AttachmentStorage.RestoreFromTrash(IEnumerable<string?> relativePaths)`(L460)`, Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)`(L491)`
- `DB.DatabaseSeeder.BackfillAttachmentsAsync(ApplicationContext context, AttachmentStorage storage, CancellationToken cancellationToken)` (IMCAPI/DB/DatabaseSeeder.cs:95) → Services.AttachmentStorage.DecodePayload(string? payload)`(L100)`, Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)`(L102)`
- `Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)` (IMCAPI/Services/ArchiveRetention.cs:32) → Services.AttachmentStorage.DeleteFromTrash(IEnumerable<string?> relativePaths)`(L47)`
- `Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)` (IMCAPI/Services/AttachmentStorage.cs:23) → Services.AttachmentStorage.DecodePayload(string? payload)`(L31)`, Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)`(L42)`
- `Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)` (IMCAPI/Services/AttachmentStorage.cs:55) → Services.AttachmentStorage.DetectExtension(byte[] content)`(L65)`, Services.AttachmentStorage.CreateThumbnail(byte[] content)`(L68)`
- `Services.AttachmentStorage.ToAbsolute(string relativePath)` (IMCAPI/Services/AttachmentStorage.cs:98) → Services.AttachmentStorage.ResolveLive(string? relativePath)`(L98)`
- `Services.AttachmentStorage.Delete(string? relativePath)` (IMCAPI/Services/AttachmentStorage.cs:100) → Services.AttachmentStorage.DeleteFile(string? absolute)`(L100)`, Services.AttachmentStorage.ResolveLive(string? relativePath)`(L100)`
- `Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)` (IMCAPI/Services/AttachmentStorage.cs:102) → Services.AttachmentStorage.ResolveLive(string? relativePath)`(L106)`, Services.AttachmentStorage.ResolveTrash(string? relativePath)`(L107)`, Services.AttachmentStorage.RemoveEmptyFolder(string? folder)`(L117)`
- `Services.AttachmentStorage.RestoreFromTrash(IEnumerable<string?> relativePaths)` (IMCAPI/Services/AttachmentStorage.cs:139) → Services.AttachmentStorage.ResolveTrash(string? relativePath)`(L144)`, Services.AttachmentStorage.ResolveLive(string? relativePath)`(L145)`, Services.AttachmentStorage.RemoveEmptyFolder(string? folder)`(L167)`
- `Services.AttachmentStorage.DeleteFromTrash(IEnumerable<string?> relativePaths)` (IMCAPI/Services/AttachmentStorage.cs:182) → Services.AttachmentStorage.DeleteFile(string? absolute)`(L186)`, Services.AttachmentStorage.ResolveTrash(string? relativePath)`(L186)`
- `Services.AttachmentStorage.DeleteFile(string? absolute)` (IMCAPI/Services/AttachmentStorage.cs:190) → Services.AttachmentStorage.RemoveEmptyFolder(string? folder)`(L204)`
- `Services.AttachmentStorage.ResolveLive(string? relativePath)` (IMCAPI/Services/AttachmentStorage.cs:236) → Services.AttachmentStorage.ResolveUnderMedia(string[]? segments)`(L236)`, Services.AttachmentStorage.SafeSegments(string? relativePath)`(L236)`
- `Services.AttachmentStorage.ResolveTrash(string? relativePath)` (IMCAPI/Services/AttachmentStorage.cs:238) → Services.AttachmentStorage.SafeSegments(string? relativePath)`(L240)`, Services.AttachmentStorage.ResolveUnderMedia(string[]? segments)`(L256)`
- `Services.AttachmentStorage.ResolveUnderMedia(string[]? segments)` (IMCAPI/Services/AttachmentStorage.cs:259) → Services.AttachmentStorage.IsInside(string candidate, string root)`(L268)`
- `Services.AttachmentStorage.IsInside(string candidate, string root)` (IMCAPI/Services/AttachmentStorage.cs:271) → Services.AttachmentStorage.RealPath(string absolute)`(L275)`
- `AttachmentStorageTests.ThumbnailIsAJpegDataUrlNoLargerThanTheEdge()` (Testing/AttachmentStorageTests.cs:45) → Services.AttachmentStorage.CreateThumbnail(byte[] content)`(L48)`, Services.AttachmentStorage.DecodePayload(string? payload)`(L53)`
- `AttachmentStorageTests.AFileThatIsNotAnImageGetsNoThumbnail()` (Testing/AttachmentStorageTests.cs:64) → Services.AttachmentStorage.CreateThumbnail(byte[] content)`(L67)`
- `AttachmentStorageTests.PayloadDecodingAcceptsDataUrlsAndBareBase64()` (Testing/AttachmentStorageTests.cs:70) → Services.AttachmentStorage.DecodePayload(string? payload)`(L75)`
- `AttachmentStorageTests.SavingWritesTheOriginalAndDeleteRemovesIt()` (Testing/AttachmentStorageTests.cs:82) → Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)`(L88)`, Services.AttachmentStorage.ToAbsolute(string relativePath)`(L92)`, Services.AttachmentStorage.Delete(string? relativePath)`(L96)`
- `AttachmentStorageTests.UploadIsMovedToDiskAndLeavesOnlyThePreviewInTheRow()` (Testing/AttachmentStorageTests.cs:108) → Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)`(L121)`, Services.AttachmentStorage.ToAbsolute(string relativePath)`(L127)`
- `AttachmentStorageTests.AnInvalidPayloadIsRejectedWithoutWritingAnything()` (Testing/AttachmentStorageTests.cs:130) → Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)`(L137)`
- `AttachmentTrashTests.TrashOperations_RefuseAPathThatEscapesTheMediaRoot()` (Testing/AttachmentTrashTests.cs:146) → Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)`(L170)`, Services.AttachmentStorage.DeleteFromTrash(IEnumerable<string?> relativePaths)`(L171)`, Services.AttachmentStorage.Delete(string? relativePath)`(L172)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.AttachmentStorage.Delete(string? relativePath)` ← Controllers.AttachmentController.Post(Attachment data)`(IMCAPI/Controllers/AttachmentController.cs:46)`, Controllers.AttachmentController.Upload(int itemId, string? type, string? fileName, IFormFile? file)`(IMCAPI/Controllers/AttachmentController.cs:90)`, Controllers.AttachmentController.Delete(int id)`(IMCAPI/Controllers/AttachmentController.cs:115)`, AttachmentStorageTests.SavingWritesTheOriginalAndDeleteRemovesIt()`(Testing/AttachmentStorageTests.cs:96)`, AttachmentTrashTests.TrashOperations_RefuseAPathThatEscapesTheMediaRoot()`(Testing/AttachmentTrashTests.cs:172)`
- `Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)` ← Controllers.AttachmentController.Post(Attachment data)`(IMCAPI/Controllers/AttachmentController.cs:36)`, Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:70)`, AttachmentStorageTests.UploadIsMovedToDiskAndLeavesOnlyThePreviewInTheRow()`(Testing/AttachmentStorageTests.cs:121)`, AttachmentStorageTests.AnInvalidPayloadIsRejectedWithoutWritingAnything()`(Testing/AttachmentStorageTests.cs:137)`
- `Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)` ← Controllers.AttachmentController.Upload(int itemId, string? type, string? fileName, IFormFile? file)`(IMCAPI/Controllers/AttachmentController.cs:72)`, DB.DatabaseSeeder.BackfillAttachmentsAsync(ApplicationContext context, AttachmentStorage storage, CancellationToken cancellationToken)`(IMCAPI/DB/DatabaseSeeder.cs:102)`, Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)`(IMCAPI/Services/AttachmentStorage.cs:42)`, AttachmentStorageTests.SavingWritesTheOriginalAndDeleteRemovesIt()`(Testing/AttachmentStorageTests.cs:88)`
- `Services.AttachmentStorage.DecodePayload(string? payload)` ← DB.DatabaseSeeder.BackfillAttachmentsAsync(ApplicationContext context, AttachmentStorage storage, CancellationToken cancellationToken)`(IMCAPI/DB/DatabaseSeeder.cs:100)`, Services.AttachmentStorage.ApplyUploadAsync(Attachment attachment, CancellationToken cancellationToken)`(IMCAPI/Services/AttachmentStorage.cs:31)`, AttachmentStorageTests.ThumbnailIsAJpegDataUrlNoLargerThanTheEdge()`(Testing/AttachmentStorageTests.cs:53)`, AttachmentStorageTests.PayloadDecodingAcceptsDataUrlsAndBareBase64()`(Testing/AttachmentStorageTests.cs:75)`
- `Services.AttachmentStorage.ResolveLive(string? relativePath)` ← Services.AttachmentStorage.ToAbsolute(string relativePath)`(IMCAPI/Services/AttachmentStorage.cs:98)`, Services.AttachmentStorage.Delete(string? relativePath)`(IMCAPI/Services/AttachmentStorage.cs:100)`, Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:106)`, Services.AttachmentStorage.RestoreFromTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:145)`
- `Services.AttachmentStorage.ToAbsolute(string relativePath)` ← Controllers.AttachmentController.GetFile(int id)`(IMCAPI/Controllers/AttachmentController.cs:132)`, AttachmentStorageTests.SavingWritesTheOriginalAndDeleteRemovesIt()`(Testing/AttachmentStorageTests.cs:92)`, AttachmentStorageTests.UploadIsMovedToDiskAndLeavesOnlyThePreviewInTheRow()`(Testing/AttachmentStorageTests.cs:127)`
- `Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)` ← Controllers.ItemController.Delete(int id)`(IMCAPI/Controllers/ItemController.cs:314)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:491)`, AttachmentTrashTests.TrashOperations_RefuseAPathThatEscapesTheMediaRoot()`(Testing/AttachmentTrashTests.cs:170)`
- `Services.AttachmentStorage.RemoveEmptyFolder(string? folder)` ← Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:117)`, Services.AttachmentStorage.RestoreFromTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:167)`, Services.AttachmentStorage.DeleteFile(string? absolute)`(IMCAPI/Services/AttachmentStorage.cs:204)`
- `Services.AttachmentStorage.ResolveTrash(string? relativePath)` ← Services.AttachmentStorage.MoveToTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:107)`, Services.AttachmentStorage.RestoreFromTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:144)`, Services.AttachmentStorage.DeleteFromTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:186)`
- `Services.AttachmentStorage.CreateThumbnail(byte[] content)` ← Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)`(IMCAPI/Services/AttachmentStorage.cs:68)`, AttachmentStorageTests.ThumbnailIsAJpegDataUrlNoLargerThanTheEdge()`(Testing/AttachmentStorageTests.cs:48)`, AttachmentStorageTests.AFileThatIsNotAnImageGetsNoThumbnail()`(Testing/AttachmentStorageTests.cs:67)`
- `Services.AttachmentStorage.DeleteFromTrash(IEnumerable<string?> relativePaths)` ← Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)`(IMCAPI/Services/ArchiveRetention.cs:47)`, AttachmentTrashTests.TrashOperations_RefuseAPathThatEscapesTheMediaRoot()`(Testing/AttachmentTrashTests.cs:171)`
- `Services.AttachmentStorage.DeleteFile(string? absolute)` ← Services.AttachmentStorage.Delete(string? relativePath)`(IMCAPI/Services/AttachmentStorage.cs:100)`, Services.AttachmentStorage.DeleteFromTrash(IEnumerable<string?> relativePaths)`(IMCAPI/Services/AttachmentStorage.cs:186)`
- `Services.AttachmentStorage.ResolveUnderMedia(string[]? segments)` ← Services.AttachmentStorage.ResolveLive(string? relativePath)`(IMCAPI/Services/AttachmentStorage.cs:236)`, Services.AttachmentStorage.ResolveTrash(string? relativePath)`(IMCAPI/Services/AttachmentStorage.cs:256)`
- `Services.AttachmentStorage.SafeSegments(string? relativePath)` ← Services.AttachmentStorage.ResolveLive(string? relativePath)`(IMCAPI/Services/AttachmentStorage.cs:236)`, Services.AttachmentStorage.ResolveTrash(string? relativePath)`(IMCAPI/Services/AttachmentStorage.cs:240)`
- `Services.AttachmentStorage.RestoreFromTrash(IEnumerable<string?> relativePaths)` ← Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:460)`
- `Services.AttachmentStorage.IsInside(string candidate, string root)` ← Services.AttachmentStorage.ResolveUnderMedia(string[]? segments)`(IMCAPI/Services/AttachmentStorage.cs:268)`
- `Services.AttachmentStorage.RealPath(string absolute)` ← Services.AttachmentStorage.IsInside(string candidate, string root)`(IMCAPI/Services/AttachmentStorage.cs:275)`
- `Services.AttachmentStorage.ContentTypeFor(string path)` ← Controllers.AttachmentController.GetFile(int id)`(IMCAPI/Controllers/AttachmentController.cs:135)`
- `Services.AttachmentStorage.DetectExtension(byte[] content)` ← Services.AttachmentStorage.SaveAsync(int itemId, string? fileName, byte[] content, CancellationToken cancellationToken)`(IMCAPI/Services/AttachmentStorage.cs:65)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/AttachmentStorage.cs` — string Path.Combine ×14, string? Path.GetDirectoryName ×12, void List<string>.Add ×8

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 22}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **103** of 259 call sites (39%). Unresolved ones stay `?`-less and are not guessed.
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
