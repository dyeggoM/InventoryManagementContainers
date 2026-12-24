# AI Inventory — InventoryManagementContainers / IMCAPI/Startup

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **21 symbols** across **8 files** (21 C#, 0 Python, 0 JS/TS/Vue) · **13 resolved** in-project call edges, 268 unresolved (framework or dynamic). Analyzer states: {'ok': 21}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Startup/ApiServices.cs` — 49 lines, 2 symbols

- `L10` **type** `Startup.ApiServices`
- `L12` **method** `Startup.ApiServices.AddApiServices`(WebApplicationBuilder builder) → void

### `IMCAPI/Startup/AuthSetup.cs` — 110 lines, 3 symbols

- `L10` **type** `Startup.AuthSetup`
- `L12` **method** `Startup.AuthSetup.AddJwtAuthentication`(WebApplicationBuilder builder) → void · → 2 (Startup.AuthSetup.ValidateTokenAsync)
- `L57` **method** `Startup.AuthSetup.ValidateTokenAsync`(TokenValidatedContext context) → Task · ← 2

### `IMCAPI/Startup/AuthorizationSetup.cs` — 31 lines, 4 symbols

- `L5` **type** `Startup.AuthorizationSetup`
- `L7` **method** `Startup.AuthorizationSetup.AddAppAuthorization`(WebApplicationBuilder builder) → void · → 5 (Startup.AuthorizationSetup.AddRolePolicy, Startup.AuthorizationSetup.IsEnforced)
- `L19` **method** `Startup.AuthorizationSetup.IsEnforced`(IConfiguration configuration) → bool · ← 3
- `L22` **method** `Startup.AuthorizationSetup.AddRolePolicy`(AuthorizationOptions options, string name, string[] roles, bool enforce, bool allowImpersonationRead = false) → void · ← 4

### `IMCAPI/Startup/BootWarnings.cs` — 29 lines, 2 symbols

- `L3` **type** `Startup.BootWarnings`
- `L5` **method** `Startup.BootWarnings.LogConfigurationWarnings`(WebApplication app) → void · → 4 (Startup.AuthorizationSetup.IsEnforced, Startup.CorsSetup.AllowsAnyOrigin)

### `IMCAPI/Startup/CorsSetup.cs` — 69 lines, 4 symbols

- `L3` **type** `Startup.CorsSetup`
- `L5` **method** `Startup.CorsSetup.AddConfiguredCors`(WebApplicationBuilder builder) → void · → 2 (Startup.CorsSetup.IsLocalDevelopmentOrigin)
- `L46` **method** `Startup.CorsSetup.AllowsAnyOrigin`(IConfiguration configuration) → bool · ← 2
- `L51` **method** `Startup.CorsSetup.IsLocalDevelopmentOrigin`(string origin) → bool · ← 2

### `IMCAPI/Startup/ImpersonationSetup.cs` — 24 lines, 2 symbols

- `L3` **type** `Startup.ImpersonationSetup`
- `L5` **method** `Startup.ImpersonationSetup.UseReadOnlyImpersonation`(WebApplication app) → void

### `IMCAPI/Startup/RateLimitingSetup.cs` — 26 lines, 2 symbols

- `L3` **type** `Startup.RateLimitingSetup`
- `L5` **method** `Startup.RateLimitingSetup.AddAuthRateLimiting`(WebApplicationBuilder builder) → void

### `IMCAPI/Startup/StartupTasks.cs` — 41 lines, 2 symbols

- `L8` **type** `Startup.StartupTasks`
- `L10` **method** `Startup.StartupTasks.RunStartupTasksAsync`(WebApplication app) → Task

## Call graph (resolved, in-project)

- `Startup.AuthSetup.AddJwtAuthentication(WebApplicationBuilder builder)` (IMCAPI/Startup/AuthSetup.cs:12) → Startup.AuthSetup.ValidateTokenAsync(TokenValidatedContext context)`(L52)`
- `Startup.AuthorizationSetup.AddAppAuthorization(WebApplicationBuilder builder)` (IMCAPI/Startup/AuthorizationSetup.cs:7) → Startup.AuthorizationSetup.IsEnforced(IConfiguration configuration)`(L9)`, Startup.AuthorizationSetup.AddRolePolicy(AuthorizationOptions options, string name, string[] roles, bool enforce, …)`(L12)`
- `Startup.BootWarnings.LogConfigurationWarnings(WebApplication app)` (IMCAPI/Startup/BootWarnings.cs:5) → Startup.AuthorizationSetup.IsEnforced(IConfiguration configuration)`(L7)`, Startup.CorsSetup.AllowsAnyOrigin(IConfiguration configuration)`(L8)`
- `Startup.CorsSetup.AddConfiguredCors(WebApplicationBuilder builder)` (IMCAPI/Startup/CorsSetup.cs:5) → Startup.CorsSetup.IsLocalDevelopmentOrigin(string origin)`(L27)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Startup.AuthorizationSetup.IsEnforced(IConfiguration configuration)` ← Startup.AuthorizationSetup.AddAppAuthorization(WebApplicationBuilder builder)`(IMCAPI/Startup/AuthorizationSetup.cs:9)`, Startup.BootWarnings.LogConfigurationWarnings(WebApplication app)`(IMCAPI/Startup/BootWarnings.cs:7)`
- `Startup.AuthSetup.ValidateTokenAsync(TokenValidatedContext context)` ← Startup.AuthSetup.AddJwtAuthentication(WebApplicationBuilder builder)`(IMCAPI/Startup/AuthSetup.cs:52)`
- `Startup.AuthorizationSetup.AddRolePolicy(AuthorizationOptions options, string name, string[] roles, bool enforce, …)` ← Startup.AuthorizationSetup.AddAppAuthorization(WebApplicationBuilder builder)`(IMCAPI/Startup/AuthorizationSetup.cs:12)`
- `Startup.CorsSetup.AllowsAnyOrigin(IConfiguration configuration)` ← Startup.BootWarnings.LogConfigurationWarnings(WebApplication app)`(IMCAPI/Startup/BootWarnings.cs:8)`
- `Startup.CorsSetup.IsLocalDevelopmentOrigin(string origin)` ← Startup.CorsSetup.AddConfiguredCors(WebApplicationBuilder builder)`(IMCAPI/Startup/CorsSetup.cs:27)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Startup/ApiServices.cs` — int Math.Max ×2, IServiceCollection IServiceCollection.AddEndpointsApiExplorer ×2, IServiceCollection IServiceCollection.AddSwaggerGen ×2
- `IMCAPI/Startup/AuthSetup.cs` — Claim? ClaimsPrincipal.FindFirst ×12, void ResultContext<JwtBearerOptions>.Fail ×10, bool string.Equals ×6
- `IMCAPI/Startup/AuthorizationSetup.cs` — bool bool.TryParse ×2, void AuthorizationOptions.AddPolicy ×2, AuthorizationPolicyBuilder AuthorizationPolicyBuilder.RequireAssertion ×2
- `IMCAPI/Startup/BootWarnings.cs` — void ILogger.LogWarning ×4, bool IHostEnvironment.IsDevelopment ×4
- `IMCAPI/Startup/CorsSetup.cs` — bool IEnumerable<string>.Contains<string> ×5, bool IHostEnvironment.IsDevelopment ×4, CorsPolicyBuilder CorsPolicyBuilder.SetIsOriginAllowed ×4
- `IMCAPI/Startup/ImpersonationSetup.cs` — bool string.Equals ×4, IApplicationBuilder IApplicationBuilder.Use ×2, bool ClaimsPrincipal.HasClaim ×2
- `IMCAPI/Startup/RateLimitingSetup.cs` — int? IConfiguration.GetValue<int?> ×4, IServiceCollection IServiceCollection.AddRateLimiter ×2, RateLimiterOptions RateLimiterOptions.AddPolicy<string> ×2
- `IMCAPI/Startup/StartupTasks.cs` — int TaskAwaiter<int>.GetResult ×4, TaskAwaiter<int> Task<int>.GetAwaiter ×4, void TaskAwaiter.GetResult ×3

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 21}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **13** of 299 call sites (4%). Unresolved ones stay `?`-less and are not guessed.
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
