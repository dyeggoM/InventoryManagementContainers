# AI Inventory — InventoryManagementContainers / IMCAPI/Services/AuditSaveChangesInterceptor.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **18 symbols** across **1 file** (18 C#, 0 Python, 0 JS/TS/Vue) · **46 resolved** in-project call edges, 186 unresolved (framework or dynamic). Analyzer states: {'ok': 18}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/AuditSaveChangesInterceptor.cs` — 331 lines, 18 symbols

- `L17` **type** `Services.AuditSaveChangesInterceptor` : SaveChangesInterceptor
- `L22` **method** `Services.AuditSaveChangesInterceptor.SavingChanges`(DbContextEventData eventData, InterceptionResult<int> result) → InterceptionResult<int> · → 1 (Services.AuditSaveChangesInterceptor.Prepare)
- `L28` **method** `Services.AuditSaveChangesInterceptor.SavingChangesAsync`(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default(CancellationToken)) → ValueTask<InterceptionResult<int>> · → 1 (Services.AuditSaveChangesInterceptor.Prepare)
- `L35` **method** `Services.AuditSaveChangesInterceptor.SavedChanges`(SaveChangesCompletedEventData eventData, int result) → int · → 1 (Services.AuditSaveChangesInterceptor.Persist)
- `L41` **method** `Services.AuditSaveChangesInterceptor.SavedChangesAsync`(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default(CancellationToken)) → ValueTask<int> · → 1 (Services.AuditSaveChangesInterceptor.Persist)
- `L48` **method** `Services.AuditSaveChangesInterceptor.SaveChangesFailed`(DbContextErrorEventData eventData) → void · → 1 (Services.AuditSaveChangesInterceptor.Rollback)
- `L50` **method** `Services.AuditSaveChangesInterceptor.SaveChangesFailedAsync`(DbContextErrorEventData eventData, CancellationToken cancellationToken = default(CancellationToken)) → Task · → 1 (Services.AuditSaveChangesInterceptor.RollbackAsync)
- `L55` **method** `Services.AuditSaveChangesInterceptor.Prepare`(DbContext? context, bool async, CancellationToken ct) → Task · → 8 (Services.AuditSaveChangesInterceptor.Rollback, Services.AuditSaveChangesInterceptor.RollbackAsync, Services.AuditSaveChangesInterceptor.Serialize) · ← 2
- `L168` **method** `Services.AuditSaveChangesInterceptor.Serialize`(EntityEntry entry, bool original) → Dictionary<string, · → 2 (Services.AuditSaveChangesInterceptor.Sensitive) · ← 4
- `L175` **method** `Services.AuditSaveChangesInterceptor.Sensitive`(string property, Type type) → bool · ← 4
- `L184` **method** `Services.AuditSaveChangesInterceptor.Persist`(DbContext? context, bool async, CancellationToken ct) → Task · → 4 (Services.AuditSaveChangesInterceptor.InsertLog, Services.AuditSaveChangesInterceptor.Sensitive) · ← 2
- `L243` **method** `Services.AuditSaveChangesInterceptor.InsertLog`(DbContext context, AuditLog log, bool async, CancellationToken cancellationToken) → Task · ← 2
- `L272` **method** `Services.AuditSaveChangesInterceptor.Rollback`(DbContext? context) → void · ← 3
- `L280` **method** `Services.AuditSaveChangesInterceptor.RollbackAsync`(DbContext? context, CancellationToken cancellationToken) → Task · ← 3
- `L295` **type** `Services.AuditSaveChangesInterceptor.Pending`
- `L296` **type** `Services.AuditSaveChangesInterceptor.Change`
- `L302` **type** `Services.AuditLogWriter`
- `L304` **method** `Services.AuditLogWriter.WriteAsync`(string action, string? entity = null, string? entityId = null, string? actorUserId = null, string? actorEmail = null, CancellationToken cancellationToken = default(CancellationToken), string? impersonatedUserId = null, string? beforeJson = null, string? afterJson = null, string? impersonationSessionId = null) → Task · ← 26

## Call graph (resolved, in-project)

- `Controllers.AuthController.Login(LoginRequest request)` (IMCAPI/Controllers/AuthController.cs:38) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L44)`
- `Controllers.AuthController.Refresh()` (IMCAPI/Controllers/AuthController.cs:84) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L101)`
- `Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)` (IMCAPI/Controllers/AuthController.cs:145) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L181)`
- `Controllers.AuthController.Logout()` (IMCAPI/Controllers/AuthController.cs:195) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L214)`
- `Controllers.AuthController.StopImpersonation(CancellationToken cancellationToken)` (IMCAPI/Controllers/AuthController.cs:218) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L241)`
- `Controllers.UserController.UpdateRoles(string id, UpdateRolesRequest request, CancellationToken cancellationToken)` (IMCAPI/Controllers/UserController.cs:84) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L121)`
- `Controllers.UserController.Impersonate(ImpersonateRequest request, CancellationToken cancellationToken)` (IMCAPI/Controllers/UserController.cs:158) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L187)`
- `Controllers.UserController.ResetPassword(string id, PasswordRequest? request, CancellationToken cancellationToken)` (IMCAPI/Controllers/UserController.cs:199) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L213)`
- `Services.ArchiveRetention.PurgeAsync(DateTime cutoffUtc, int ageDays, string actor, CancellationToken cancellationToken)` (IMCAPI/Services/ArchiveRetention.cs:32) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L49)`
- `Services.AuditSaveChangesInterceptor.SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:22) → Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)`(L24)`
- `Services.AuditSaveChangesInterceptor.SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:28) → Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)`(L31)`
- `Services.AuditSaveChangesInterceptor.SavedChanges(SaveChangesCompletedEventData eventData, int result)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:35) → Services.AuditSaveChangesInterceptor.Persist(DbContext? context, bool async, CancellationToken ct)`(L37)`
- `Services.AuditSaveChangesInterceptor.SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:41) → Services.AuditSaveChangesInterceptor.Persist(DbContext? context, bool async, CancellationToken ct)`(L44)`
- `Services.AuditSaveChangesInterceptor.SaveChangesFailed(DbContextErrorEventData eventData)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:48) → Services.AuditSaveChangesInterceptor.Rollback(DbContext? context)`(L48)`
- `Services.AuditSaveChangesInterceptor.SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:50) → Services.AuditSaveChangesInterceptor.RollbackAsync(DbContext? context, CancellationToken cancellationToken)`(L52)`
- `Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:55) → Services.AuditSaveChangesInterceptor.Serialize(EntityEntry entry, bool original)`(L154)`, Services.AuditSaveChangesInterceptor.RollbackAsync(DbContext? context, CancellationToken cancellationToken)`(L162)`, Services.AuditSaveChangesInterceptor.Rollback(DbContext? context)`(L163)`
- `Services.AuditSaveChangesInterceptor.Serialize(EntityEntry entry, bool original)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:168) → Services.AuditSaveChangesInterceptor.Sensitive(string property, Type type)`(L171)`
- `Services.AuditSaveChangesInterceptor.Persist(DbContext? context, bool async, CancellationToken ct)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:184) → Services.AuditSaveChangesInterceptor.Sensitive(string property, Type type)`(L199)`, Services.AuditSaveChangesInterceptor.InsertLog(DbContext context, AuditLog log, bool async, CancellationToken cancellationToken)`(L216)`
- `Services.ItemImporter.ImportAsync(Stream stream, int organizationId, int actingOrganizationId, ImportFormat format, …)` (IMCAPI/Services/ItemImporter.cs:297) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L312)`
- `Services.ItemImporter.ImportForTenantAsync(ImportResult Result, string? AuditJson)> ItemImporter.ImportForTenantAsync(Stream stream, int organizationId, int actingOrganizationId, …)` (IMCAPI/Services/ItemImporter.cs:319) → Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)`(L413)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.AuditLogWriter.WriteAsync(string action, string? entity, string? entityId, string? actorUserId, …)` ← Controllers.AuthController.Login(LoginRequest request)`(IMCAPI/Controllers/AuthController.cs:44)`, Controllers.AuthController.Refresh()`(IMCAPI/Controllers/AuthController.cs:101)`, Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)`(IMCAPI/Controllers/AuthController.cs:181)`, Controllers.AuthController.Logout()`(IMCAPI/Controllers/AuthController.cs:214)`, Controllers.AuthController.StopImpersonation(CancellationToken cancellationToken)`(IMCAPI/Controllers/AuthController.cs:241)`, Controllers.UserController.UpdateRoles(string id, UpdateRolesRequest request, CancellationToken cancellationToken)`(IMCAPI/Controllers/UserController.cs:121)` +5 more
- `Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)` ← Services.AuditSaveChangesInterceptor.SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:24)`, Services.AuditSaveChangesInterceptor.SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:31)`
- `Services.AuditSaveChangesInterceptor.Sensitive(string property, Type type)` ← Services.AuditSaveChangesInterceptor.Serialize(EntityEntry entry, bool original)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:171)`, Services.AuditSaveChangesInterceptor.Persist(DbContext? context, bool async, CancellationToken ct)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:199)`
- `Services.AuditSaveChangesInterceptor.Persist(DbContext? context, bool async, CancellationToken ct)` ← Services.AuditSaveChangesInterceptor.SavedChanges(SaveChangesCompletedEventData eventData, int result)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:37)`, Services.AuditSaveChangesInterceptor.SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:44)`
- `Services.AuditSaveChangesInterceptor.Rollback(DbContext? context)` ← Services.AuditSaveChangesInterceptor.SaveChangesFailed(DbContextErrorEventData eventData)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:48)`, Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:163)`
- `Services.AuditSaveChangesInterceptor.RollbackAsync(DbContext? context, CancellationToken cancellationToken)` ← Services.AuditSaveChangesInterceptor.SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:52)`, Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:162)`
- `Services.AuditSaveChangesInterceptor.Serialize(EntityEntry entry, bool original)` ← Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:154)`
- `Services.AuditSaveChangesInterceptor.InsertLog(DbContext context, AuditLog log, bool async, CancellationToken cancellationToken)` ← Services.AuditSaveChangesInterceptor.Persist(DbContext? context, bool async, CancellationToken ct)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:216)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/AuditSaveChangesInterceptor.cs` — PropertyEntry EntityEntry.Property ×21, Claim? ClaimsPrincipal.FindFirst ×20, nameof ×17

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 18}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **46** of 238 call sites (19%). Unresolved ones stay `?`-less and are not guessed.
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
