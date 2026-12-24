# AI Inventory — InventoryManagementContainers / Testing/ApiFactory.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **8 symbols** across **1 file** (8 C#, 0 Python, 0 JS/TS/Vue) · **83 resolved** in-project call edges, 20 unresolved (framework or dynamic). Analyzer states: {'ok': 8}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ApiFactory.cs` — 65 lines, 8 symbols

- `L8` **type** `ApiFactory` : WebApplicationFactory<IMCAPI.Program> — fields: `DatabasePath:string, MediaRoot:string`
- `L16` **constructor** `ApiFactory.#ctor`(int? authPermitLimit = null, int? maxDepth = null)
- `L27` **method** `ApiFactory.CreateClient`() → HttpClient · ← 81
- `L29` **method** `ApiFactory.ConfigureWebHost`(IWebHostBuilder builder) → void · → 2 (ApiFactory.Settings)
- `L40` **method** `ApiFactory.Settings`() → Dictionary<string, · ← 2
- `L54` **method** `ApiFactory.Dispose`(bool disposing) → void

## Call graph (resolved, in-project)

- `ApiFactory.ConfigureWebHost(IWebHostBuilder builder)` (Testing/ApiFactory.cs:29) → ApiFactory.Settings()`(L35)`
- `ApiTestBase.StartApi()` (Testing/ApiTestBase.cs:42) → ApiFactory.CreateClient()`(L45)`
- `ApiTestBase.LoginAs(string email, string password)` (Testing/ApiTestBase.cs:91) → ApiFactory.CreateClient()`(L93)`
- `AuditTests.HttpActorAndRequestMetadataPopulateAuditAndCreatedFields()` (Testing/AuditTests.cs:104) → ApiFactory.CreateClient()`(L107)`
- `AuditTests.AuditEndpoint_AdminIsForbiddenAndSuperadminCanRead()` (Testing/AuditTests.cs:138) → ApiFactory.CreateClient()`(L151)`
- `AuditTests.HttpUpdateAuditShowsDifferentPreviousAndCurrentFieldValues()` (Testing/AuditTests.cs:160) → ApiFactory.CreateClient()`(L163)`
- `AuditTests.ArchivedItemDeletionCanBeFoundByDeleteAction()` (Testing/AuditTests.cs:195) → ApiFactory.CreateClient()`(L198)`
- `AuditTests.ClientCannotWriteIdOrAuditMetadataOnCreateOrUpdate()` (Testing/AuditTests.cs:214) → ApiFactory.CreateClient()`(L217)`
- `AuditTests.AuditEndpoint_FiltersAndPaginates()` (Testing/AuditTests.cs:261) → ApiFactory.CreateClient()`(L282)`
- `AuditTests.AuditEndpoint_InvalidDateRangeReturnsProblemDetails()` (Testing/AuditTests.cs:295) → ApiFactory.CreateClient()`(L298)`
- `AuditTests.LoginFailureAndLogoutWriteExplicitAuditRows()` (Testing/AuditTests.cs:317) → ApiFactory.CreateClient()`(L320)`
- `AuthMatrixTests.TokenSignedWithAnotherKey_IsRejected()` (Testing/AuthMatrixTests.cs:165) → ApiFactory.CreateClient()`(L169)`
- `AuthMatrixTests.ExpiredToken_IsRejected()` (Testing/AuthMatrixTests.cs:175) → ApiFactory.CreateClient()`(L179)`
- `AuthMatrixTests.TamperedToken_IsRejected()` (Testing/AuthMatrixTests.cs:185) → ApiFactory.CreateClient()`(L193)`
- `AuthMatrixTests.RotatedRefreshToken_CannotBeReplayed()` (Testing/AuthMatrixTests.cs:199) → ApiFactory.CreateClient()`(L202)`
- `AuthMatrixTests.Refresh_TakesItsDatesFromTheServer_NotFromTheBody()` (Testing/AuthMatrixTests.cs:217) → ApiFactory.CreateClient()`(L220)`
- `AuthMatrixTests.Refresh_WithoutACookie_IsUnauthorized()` (Testing/AuthMatrixTests.cs:252) → ApiFactory.CreateClient()`(L255)`
- `AuthMatrixTests.Login_ForAnAccountWithNoRole_CanStillNotReadBusinessData()` (Testing/AuthMatrixTests.cs:260) → ApiFactory.CreateClient()`(L270)`
- `AuthTests.Refresh_RotatesCookieAndPersistsOnlyTokenHashes()` (Testing/AuthTests.cs:35) → ApiFactory.CreateClient()`(L38)`
- `AuthTests.Logout_RevokesRefreshToken()` (Testing/AuthTests.cs:61) → ApiFactory.CreateClient()`(L64)`
- `AuthTests.ProtectedItemRoute_WithoutToken_ReturnsUnauthorized()` (Testing/AuthTests.cs:80) → ApiFactory.CreateClient()`(L83)`
- `AuthTests.AdminRoute_WithOperatorToken_ReturnsForbidden()` (Testing/AuthTests.cs:87) → ApiFactory.CreateClient()`(L97)`
- `AuthTests.DeclaredAnonymousRoute_WithoutToken_ReturnsOk()` (Testing/AuthTests.cs:105) → ApiFactory.CreateClient()`(L108)`
- `ConstantCatalogAuditTests.TwoSimultaneousConstantCreates_NameTheSameCodeOnce()` (Testing/ConstantCatalogAuditTests.cs:150) → ApiFactory.CreateClient()`(L156)`
- `CorsPreflightTests.EveryVerbTheApiRoutesUses_SurvivesThePreflight()` (Testing/CorsPreflightTests.cs:15) → ApiFactory.CreateClient()`(L31)`
- `CorsPreflightTests.ThePreflightAnswersTheOriginAndTheHeadersTheAppSends()` (Testing/CorsPreflightTests.cs:53) → ApiFactory.CreateClient()`(L56)`
- `ItemArchiveTests.Archive_WithoutToken_ReturnsUnauthorized()` (Testing/ItemArchiveTests.cs:54) → ApiFactory.CreateClient()`(L57)`
- `ItemArchiveTests.ItemsMaxDepthEnvironmentVariableOverridesTheDefault()` (Testing/ItemArchiveTests.cs:119) → ApiFactory.CreateClient()`(L127)`
- `ItemImportTests.Preview_RefusesACallerWithoutACredential()` (Testing/ItemImportTests.cs:115) → ApiFactory.CreateClient()`(L118)`
- `ItemImportWriteTests.Import_RequiresAnAdmin()` (Testing/ItemImportWriteTests.cs:141) → ApiFactory.CreateClient()`(L144)`
- `OrganizationImportTests.ConcurrentSwitches_OnlyOneRotatesTheCookie()` (Testing/OrganizationImportTests.cs:236) → ApiFactory.CreateClient()`(L239)`
- `SecurityRegressionTests.RefreshTokenReuse_KillsTheWholeFamily_NotOnlyTheRetiredToken()` (Testing/SecurityRegressionTests.cs:86) → ApiFactory.CreateClient()`(L89)`
- `StartupInvariantsTests.TheLoginWindowAnswersBeforeAuthenticationDoes()` (Testing/StartupInvariantsTests.cs:101) → ApiFactory.CreateClient()`(L105)`
- `StartupInvariantsTests.TheProbeEndpointAnswersWithoutACredential()` (Testing/StartupInvariantsTests.cs:120) → ApiFactory.CreateClient()`(L124)`
- `StartupInvariantsTests.TwoFactoriesDoNotShareTheirDatabase_AndNeitherWritesToTheProcess()` (Testing/StartupInvariantsTests.cs:138) → ApiFactory.CreateClient()`(L152)`
- `UserAdminTests.Impersonation_IsByRole_ReadOnly_AndCannotImpersonateAgain()` (Testing/UserAdminTests.cs:99) → ApiFactory.CreateClient()`(L134)`
- `UserAdminTests.ResetPassword_ChangesTheUsablePassword_AndRevokesRefreshTokens()` (Testing/UserAdminTests.cs:235) → ApiFactory.CreateClient()`(L253)`
- `UserAdminTests.StopImpersonation_WithoutTheActorsSession_DoesNotHandOutTheActorsToken()` (Testing/UserAdminTests.cs:309) → ApiFactory.CreateClient()`(L318)`
- `UserAdminTests.Impersonation_EndsOnce_AndTheBorrowedTokenDiesWithIt()` (Testing/UserAdminTests.cs:359) → ApiFactory.CreateClient()`(L369)`
- `UserAdminTests.Impersonation_TokenStopsWorkingWhenTheSessionExpires()` (Testing/UserAdminTests.cs:394) → ApiFactory.CreateClient()`(L411)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ApiFactory.CreateClient()` ← ApiTestBase.StartApi()`(Testing/ApiTestBase.cs:45)`, ApiTestBase.LoginAs(string email, string password)`(Testing/ApiTestBase.cs:93)`, AuditTests.HttpActorAndRequestMetadataPopulateAuditAndCreatedFields()`(Testing/AuditTests.cs:107)`, AuditTests.AuditEndpoint_AdminIsForbiddenAndSuperadminCanRead()`(Testing/AuditTests.cs:151)`, AuditTests.HttpUpdateAuditShowsDifferentPreviousAndCurrentFieldValues()`(Testing/AuditTests.cs:163)`, AuditTests.ArchivedItemDeletionCanBeFoundByDeleteAction()`(Testing/AuditTests.cs:198)` +33 more
- `ApiFactory.Settings()` ← ApiFactory.ConfigureWebHost(IWebHostBuilder builder)`(Testing/ApiFactory.cs:35)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ApiFactory.cs` — DirectoryInfo Directory.CreateDirectory ×4, IWebHostBuilder IWebHostBuilder.UseSetting ×4, string int.ToString ×4

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 8}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **83** of 103 call sites (80%). Unresolved ones stay `?`-less and are not guessed.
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
