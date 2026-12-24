# AI Inventory — InventoryManagementContainers / IMCAPI/Services/TenantScope.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **9 symbols** across **1 file** (9 C#, 0 Python, 0 JS/TS/Vue) · **46 resolved** in-project call edges, 0 unresolved (framework or dynamic). Analyzer states: {'ok': 9}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/TenantScope.cs` — 48 lines, 9 symbols

- `L6` **type** `Services.TenantScope` — fields: `WriteTenantOverride:int?, TenantId:int`
- `L15` **method** `Services.TenantScope.SetWriteTenant`(int tenantId) → IDisposable · ← 7
- `L26` **type** `Services.TenantScope.WriteScope` : IDisposable — fields: `IsSuperadmin:bool`
- `L30` **method** `Services.TenantScope.WriteScope.Dispose`() → void
- `L40` **method** `Services.TenantScope.SelectSystemTenant`(int tenantId) → void · ← 29
- `L47` **method** `Services.TenantScope.IsShared`(Constants constant) → bool · ← 10

## Call graph (resolved, in-project)

- `Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)` (IMCAPI/Controllers/AuthController.cs:145) → Services.TenantScope.SetWriteTenant(int tenantId)`(L185)`
- `Controllers.ConstantsController.Post(Constants data)` (IMCAPI/Controllers/ConstantsController.cs:37) → Services.TenantScope.IsShared(Constants constant)`(L56)`
- `DB.Repositories.BaseRepository.AssignTenant(T entity)` (IMCAPI/DB/Repositories/BaseRepository.cs:183) → Services.TenantScope.IsShared(Constants constant)`(L185)`
- `Services.ArchiveRetentionSweeper.SweepOnceAsync(CancellationToken cancellationToken)` (IMCAPI/Services/ArchiveRetentionSweeper.cs:49) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L71)`
- `Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)` (IMCAPI/Services/AuditSaveChangesInterceptor.cs:55) → Services.TenantScope.IsShared(Constants constant)`(L65)`
- `Services.ItemImporter.ImportAsync(Stream stream, int organizationId, int actingOrganizationId, ImportFormat format, …)` (IMCAPI/Services/ItemImporter.cs:297) → Services.TenantScope.SetWriteTenant(int tenantId)`(L305)`
- `Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)` (IMCAPI/Startup/StartupTasks.cs:10) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L26)`
- `ApiTestBase.PersonaScope()` (Testing/ApiTestBase.cs:35) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L38)`
- `AuditTests.LoginFailureAndLogoutWriteExplicitAuditRows()` (Testing/AuditTests.cs:317) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L328)`
- `AuditTests.RefreshingAnAlreadyRotatedTokenWritesRefreshReuseAudit()` (Testing/AuditTests.cs:335) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L351)`
- `BaseRepositoryTests.CreateContext()` (Testing/BaseRepositoryTests.cs:80) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L87)`
- `ItemHierarchyHardeningTests.Delete_WithAChildOfAnotherOrganization_AnswersConflictAndSaysHowMany()` (Testing/ItemHierarchyHardeningTests.cs:47) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L53)`
- `ItemSetTests.ForeignChildRefusesWholeBatchAndNamesTheId()` (Testing/ItemSetTests.cs:200) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L208)`
- `ItemSetTests.ForeignParentIsNotFoundForBothRoutes()` (Testing/ItemSetTests.cs:282) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L289)`
- `OrganizationAuditTests.CrossOrganizationPut_AnswersNotFoundForConstantsAttachmentsAndItems()` (Testing/OrganizationAuditTests.cs:73) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L80)`
- `OrganizationAuditTests.AttachmentPut_RejectsForeignAndMissingItem_WithoutChangingTheRow()` (Testing/OrganizationAuditTests.cs:192) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L205)`
- `OrganizationAuditTests.ConstantsPut_ForeignGroupDoesNotRevealWhetherRowExists()` (Testing/OrganizationAuditTests.cs:242) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L248)`
- `OrganizationAuditTests.AuditGuardThrow_LeavesNoOpenTransaction()` (Testing/OrganizationAuditTests.cs:279) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L284)`
- `OrganizationAuditTests.WriteScope_NestedSameDestinationRestoresPrevious_AndRejectsDifferentDestination()` (Testing/OrganizationAuditTests.cs:328) → Services.TenantScope.SetWriteTenant(int tenantId)`(L335)`
- `OrganizationImportTests.ConfigurationAndCodes_AreScopedToDestination()` (Testing/OrganizationImportTests.cs:172) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L177)`
- `OrganizationIsolationTests.HttpCreatedItem_IsInvisibleToAnotherOrganizationsRepository()` (Testing/OrganizationIsolationTests.cs:35) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L40)`
- `OrganizationIsolationTests.Archive_Restore_Attachment_AndConstants_DoNotCrossOrganizations()` (Testing/OrganizationIsolationTests.cs:86) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L93)`
- `OrganizationIsolationTests.CycleGuard_AndDeletePath_IgnoreFiltersButNotTenant()` (Testing/OrganizationIsolationTests.cs:106) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L116)`
- `SecurityRegressionTests.AConstantCannotBeHungFromAnotherOrganizationsParent()` (Testing/SecurityRegressionTests.cs:272) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L279)`
- `StartupInvariantsTests.TwoFactoriesDoNotShareTheirDatabase_AndNeitherWritesToTheProcess()` (Testing/StartupInvariantsTests.cs:138) → Services.TenantScope.SelectSystemTenant(int tenantId)`(L158)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.TenantScope.SelectSystemTenant(int tenantId)` ← Services.ArchiveRetentionSweeper.SweepOnceAsync(CancellationToken cancellationToken)`(IMCAPI/Services/ArchiveRetentionSweeper.cs:71)`, Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)`(IMCAPI/Startup/StartupTasks.cs:26)`, ApiTestBase.PersonaScope()`(Testing/ApiTestBase.cs:38)`, AuditTests.LoginFailureAndLogoutWriteExplicitAuditRows()`(Testing/AuditTests.cs:328)`, AuditTests.RefreshingAnAlreadyRotatedTokenWritesRefreshReuseAudit()`(Testing/AuditTests.cs:351)`, BaseRepositoryTests.CreateContext()`(Testing/BaseRepositoryTests.cs:87)` +13 more
- `Services.TenantScope.SetWriteTenant(int tenantId)` ← Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)`(IMCAPI/Controllers/AuthController.cs:185)`, Services.ItemImporter.ImportAsync(Stream stream, int organizationId, int actingOrganizationId, ImportFormat format, …)`(IMCAPI/Services/ItemImporter.cs:305)`, OrganizationAuditTests.WriteScope_NestedSameDestinationRestoresPrevious_AndRejectsDifferentDestination()`(Testing/OrganizationAuditTests.cs:335)`
- `Services.TenantScope.IsShared(Constants constant)` ← Controllers.ConstantsController.Post(Constants data)`(IMCAPI/Controllers/ConstantsController.cs:56)`, DB.Repositories.BaseRepository.AssignTenant(T entity)`(IMCAPI/DB/Repositories/BaseRepository.cs:185)`, Services.AuditSaveChangesInterceptor.Prepare(DbContext? context, bool async, CancellationToken ct)`(IMCAPI/Services/AuditSaveChangesInterceptor.cs:65)`

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 9}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **46** of 46 call sites (100%). Unresolved ones stay `?`-less and are not guessed.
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
