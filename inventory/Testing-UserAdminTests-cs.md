# AI Inventory — InventoryManagementContainers / Testing/UserAdminTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **17 symbols** across **1 file** (17 C#, 0 Python, 0 JS/TS/Vue) · **15 resolved** in-project call edges, 672 unresolved (framework or dynamic). Analyzer states: {'ok': 17}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/UserAdminTests.cs` — 452 lines, 17 symbols

- `L16` **type** `UserAdminTests` : ApiTestBase — fields: `SignsInAtStartup:bool`
- `L20` **method** `UserAdminTests.Superadmin_CreatesAndListsUser_AndDuplicateEmailConflicts`() → Task
- `L50` **method** `UserAdminTests.RoleChanges_RejectSelfAndSuperadminAssignment_AndAreAudited`() → Task
- `L77` **method** `UserAdminTests.Delete_SoftDeactivatesUserAndCannotDeleteSoleSuperadmin`() → Task
- `L99` **method** `UserAdminTests.Impersonation_IsByRole_ReadOnly_AndCannotImpersonateAgain`() → Task · → 7 (UserAdminTests.Claim)
- `L118` **local_function** `UserAdminTests.Claim` · ← 7
- `L173` **method** `UserAdminTests.Impersonation_FollowsTheHierarchy_AndNeverTargetsSuperadmin`() → Task · → 6 (UserAdminTests.CreateAndLogin)
- `L203` **method** `UserAdminTests.CreateUser_WithOrWithoutPassword_ProducesAnAccountThatCanLogIn`() → Task
- `L235` **method** `UserAdminTests.ResetPassword_ChangesTheUsablePassword_AndRevokesRefreshTokens`() → Task · → 2 (UserAdminTests.CreateAndLogin)
- `L282` **method** `UserAdminTests.RoleChange_RotatesTheSecurityStamp_SoTheOldTokenStopsWorking`() → Task
- `L309` **method** `UserAdminTests.StopImpersonation_WithoutTheActorsSession_DoesNotHandOutTheActorsToken`() → Task
- `L334` **method** `UserAdminTests.StopImpersonation_WithTheActorsOwnSession_ReturnsTheirToken`() → Task
- `L359` **method** `UserAdminTests.Impersonation_EndsOnce_AndTheBorrowedTokenDiesWithIt`() → Task
- `L394` **method** `UserAdminTests.Impersonation_TokenStopsWorkingWhenTheSessionExpires`() → Task
- `L416` **method** `UserAdminTests.Impersonation_AuditNamesTheSessionThatFramedIt`() → Task
- `L444` **method** `UserAdminTests.CreateAndLogin`(HttpClient root, string role, string password) → Task<HttpClient> · ← 8

## Call graph (resolved, in-project)

- `UserAdminTests.Impersonation_IsByRole_ReadOnly_AndCannotImpersonateAgain()` (Testing/UserAdminTests.cs:99) → UserAdminTests.Claim(string type)`(L126)`
- `UserAdminTests.Impersonation_FollowsTheHierarchy_AndNeverTargetsSuperadmin()` (Testing/UserAdminTests.cs:173) → UserAdminTests.CreateAndLogin(HttpClient root, string role, string password)`(L186)`
- `UserAdminTests.ResetPassword_ChangesTheUsablePassword_AndRevokesRefreshTokens()` (Testing/UserAdminTests.cs:235) → UserAdminTests.CreateAndLogin(HttpClient root, string role, string password)`(L277)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `UserAdminTests.CreateAndLogin(HttpClient root, string role, string password)` ← UserAdminTests.Impersonation_FollowsTheHierarchy_AndNeverTargetsSuperadmin()`(Testing/UserAdminTests.cs:186)`, UserAdminTests.ResetPassword_ChangesTheUsablePassword_AndRevokesRefreshTokens()`(Testing/UserAdminTests.cs:277)`
- `UserAdminTests.Claim(string type)` ← UserAdminTests.Impersonation_IsByRole_ReadOnly_AndCannotImpersonateAgain()`(Testing/UserAdminTests.cs:126)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/UserAdminTests.cs` — EqualConstraint Is.EqualTo ×127, void Assert.That<HttpStatusCode> ×96, JsonElement JsonElement.GetProperty ×42

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 17}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **15** of 749 call sites (2%). Unresolved ones stay `?`-less and are not guessed.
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
