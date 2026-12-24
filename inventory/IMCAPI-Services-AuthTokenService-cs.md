# AI Inventory — InventoryManagementContainers / IMCAPI/Services/AuthTokenService.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **8 symbols** across **1 file** (8 C#, 0 Python, 0 JS/TS/Vue) · **35 resolved** in-project call edges, 35 unresolved (framework or dynamic). Analyzer states: {'ok': 8}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Services/AuthTokenService.cs` — 75 lines, 8 symbols

- `L11` **type** `Services.AuthTokenService`
- `L16` **constructor** `Services.AuthTokenService.#ctor`(UserManager<IdentityUser> users, IConfiguration configuration)
- `L22` **method** `Services.AuthTokenService.CreateAccessTokenAsync`(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId = 900001) → Task<(string · → 1 (Services.AuthTokenService.CreateTokenAsync) · ← 7
- `L27` **method** `Services.AuthTokenService.CreateImpersonationTokenAsync`(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateImpersonationTokenAsync(IdentityUser actor, string role, string sessionId, DateTime? expiresAtUtc = null, int organizationId = 900001) → Task<(string · → 1 (Services.AuthTokenService.CreateTokenAsync) · ← 2
- `L33` **method** `Services.AuthTokenService.CreateTokenAsync`(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateTokenAsync(IdentityUser user, IdentityUser? actor, string? targetRole, bool impersonation, string? impersonationSessionId = null, DateTime? impersonationExpiresAtUtc = null, int organizationId = 900001) → Task<(string · → 2 (Services.AuthTokenService.GetSetting) · ← 2
- `L68` **method** `Services.AuthTokenService.NewRefreshToken`() → string · ← 5
- `L70` **method** `Services.AuthTokenService.HashRefreshToken`(string token) → string · ← 17
- `L72` **method** `Services.AuthTokenService.GetSetting`(string configKey, string environmentKey) → string · ← 2

## Call graph (resolved, in-project)

- `Controllers.AuthController.Login(LoginRequest request)` (IMCAPI/Controllers/AuthController.cs:38) → Services.AuthTokenService.NewRefreshToken()`(L68)`, Services.AuthTokenService.HashRefreshToken(string token)`(L73)`, Services.AuthTokenService.CreateAccessTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId)`(L80)`
- `Controllers.AuthController.Refresh()` (IMCAPI/Controllers/AuthController.cs:84) → Services.AuthTokenService.HashRefreshToken(string token)`(L90)`, Services.AuthTokenService.NewRefreshToken()`(L126)`, Services.AuthTokenService.CreateAccessTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId)`(L141)`
- `Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)` (IMCAPI/Controllers/AuthController.cs:145) → Services.AuthTokenService.HashRefreshToken(string token)`(L163)`, Services.AuthTokenService.NewRefreshToken()`(L166)`, Services.AuthTokenService.CreateAccessTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId)`(L191)`
- `Controllers.AuthController.Logout()` (IMCAPI/Controllers/AuthController.cs:195) → Services.AuthTokenService.HashRefreshToken(string token)`(L203)`
- `Controllers.AuthController.StopImpersonation(CancellationToken cancellationToken)` (IMCAPI/Controllers/AuthController.cs:218) → Services.AuthTokenService.HashRefreshToken(string token)`(L248)`, Services.AuthTokenService.CreateAccessTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId)`(L255)`
- `Controllers.UserController.Impersonate(ImpersonateRequest request, CancellationToken cancellationToken)` (IMCAPI/Controllers/UserController.cs:158) → Services.AuthTokenService.CreateImpersonationTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateImpersonationTokenAsync(IdentityUser actor, string role, string sessionId, …)`(L190)`
- `Services.AuthTokenService.CreateAccessTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId)` (IMCAPI/Services/AuthTokenService.cs:22) → Services.AuthTokenService.CreateTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateTokenAsync(IdentityUser user, IdentityUser? actor, string? targetRole, …)`(L24)`
- `Services.AuthTokenService.CreateImpersonationTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateImpersonationTokenAsync(IdentityUser actor, string role, string sessionId, …)` (IMCAPI/Services/AuthTokenService.cs:27) → Services.AuthTokenService.CreateTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateTokenAsync(IdentityUser user, IdentityUser? actor, string? targetRole, …)`(L30)`
- `Services.AuthTokenService.CreateTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateTokenAsync(IdentityUser user, IdentityUser? actor, string? targetRole, …)` (IMCAPI/Services/AuthTokenService.cs:33) → Services.AuthTokenService.GetSetting(string configKey, string environmentKey)`(L37)`
- `AuthTests.Refresh_RotatesCookieAndPersistsOnlyTokenHashes()` (Testing/AuthTests.cs:35) → Services.AuthTokenService.HashRefreshToken(string token)`(L54)`
- `OrganizationAuditTests.RefreshReuseInPersona_LeavesLiveRoomChainValid()` (Testing/OrganizationAuditTests.cs:154) → Services.AuthTokenService.HashRefreshToken(string token)`(L183)`
- `OrganizationAuditTests.Switch_CommittedRefreshRowWorksOnNextRefresh()` (Testing/OrganizationAuditTests.cs:305) → Services.AuthTokenService.HashRefreshToken(string token)`(L311)`
- `OrganizationImportTests.ConcurrentSwitches_OnlyOneRotatesTheCookie()` (Testing/OrganizationImportTests.cs:236) → Services.AuthTokenService.HashRefreshToken(string token)`(L259)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Services.AuthTokenService.HashRefreshToken(string token)` ← Controllers.AuthController.Login(LoginRequest request)`(IMCAPI/Controllers/AuthController.cs:73)`, Controllers.AuthController.Refresh()`(IMCAPI/Controllers/AuthController.cs:90)`, Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)`(IMCAPI/Controllers/AuthController.cs:163)`, Controllers.AuthController.Logout()`(IMCAPI/Controllers/AuthController.cs:203)`, Controllers.AuthController.StopImpersonation(CancellationToken cancellationToken)`(IMCAPI/Controllers/AuthController.cs:248)`, AuthTests.Refresh_RotatesCookieAndPersistsOnlyTokenHashes()`(Testing/AuthTests.cs:54)` +3 more
- `Services.AuthTokenService.CreateAccessTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId)` ← Controllers.AuthController.Login(LoginRequest request)`(IMCAPI/Controllers/AuthController.cs:80)`, Controllers.AuthController.Refresh()`(IMCAPI/Controllers/AuthController.cs:141)`, Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)`(IMCAPI/Controllers/AuthController.cs:191)`, Controllers.AuthController.StopImpersonation(CancellationToken cancellationToken)`(IMCAPI/Controllers/AuthController.cs:255)`
- `Services.AuthTokenService.NewRefreshToken()` ← Controllers.AuthController.Login(LoginRequest request)`(IMCAPI/Controllers/AuthController.cs:68)`, Controllers.AuthController.Refresh()`(IMCAPI/Controllers/AuthController.cs:126)`, Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)`(IMCAPI/Controllers/AuthController.cs:166)`
- `Services.AuthTokenService.CreateTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateTokenAsync(IdentityUser user, IdentityUser? actor, string? targetRole, …)` ← Services.AuthTokenService.CreateAccessTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateAccessTokenAsync(IdentityUser user, int organizationId)`(IMCAPI/Services/AuthTokenService.cs:24)`, Services.AuthTokenService.CreateImpersonationTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateImpersonationTokenAsync(IdentityUser actor, string role, string sessionId, …)`(IMCAPI/Services/AuthTokenService.cs:30)`
- `Services.AuthTokenService.CreateImpersonationTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateImpersonationTokenAsync(IdentityUser actor, string role, string sessionId, …)` ← Controllers.UserController.Impersonate(ImpersonateRequest request, CancellationToken cancellationToken)`(IMCAPI/Controllers/UserController.cs:190)`
- `Services.AuthTokenService.GetSetting(string configKey, string environmentKey)` ← Services.AuthTokenService.CreateTokenAsync(string Token, DateTime ExpiresAtUtc)> AuthTokenService.CreateTokenAsync(IdentityUser user, IdentityUser? actor, string? targetRole, …)`(IMCAPI/Services/AuthTokenService.cs:37)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Services/AuthTokenService.cs` — void List<Claim>.Add ×7, byte[] Encoding.GetBytes ×4, DateTime DateTime.AddMinutes ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 8}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **35** of 70 call sites (50%). Unresolved ones stay `?`-less and are not guessed.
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
