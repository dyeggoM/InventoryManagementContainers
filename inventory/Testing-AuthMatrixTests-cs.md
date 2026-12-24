# AI Inventory — InventoryManagementContainers / Testing/AuthMatrixTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **17 symbols** across **1 file** (17 C#, 0 Python, 0 JS/TS/Vue) · **14 resolved** in-project call edges, 192 unresolved (framework or dynamic). Analyzer states: {'ok': 17}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/AuthMatrixTests.cs` — 294 lines, 17 symbols

- `L18` **type** `AuthMatrixTests` : ApiTestBase — fields: `SignsInAtStartup:bool`
- `L22` **method** `AuthMatrixTests.StartApi`() → Task
- `L31` **method** `AuthMatrixTests.StopApi`() → void
- `L71` **method** `AuthMatrixTests.Request`(string method, string path) → HttpRequestMessage · ← 6
- `L89` **method** `AuthMatrixTests.RolesBelow`(string minimum) → IEnumerable<string> · ← 2
- `L98` **method** `AuthMatrixTests.EveryProtectedRoute_WithoutACredential_IsUnauthorized`() → Task · → 2 (AuthMatrixTests.Request)
- `L115` **method** `AuthMatrixTests.EveryProtectedRoute_RejectsTheRolesBelowItsMinimum`() → Task · → 4 (AuthMatrixTests.Request, AuthMatrixTests.RolesBelow)
- `L141` **method** `AuthMatrixTests.EveryProtectedRoute_AcceptsTheRoleAtItsMinimum`() → Task · → 2 (AuthMatrixTests.Request)
- `L165` **method** `AuthMatrixTests.TokenSignedWithAnotherKey_IsRejected`() → Task · → 2 (AuthMatrixTests.MintToken)
- `L175` **method** `AuthMatrixTests.ExpiredToken_IsRejected`() → Task · → 2 (AuthMatrixTests.MintToken)
- `L185` **method** `AuthMatrixTests.TamperedToken_IsRejected`() → Task · → 2 (AuthMatrixTests.MintToken)
- `L199` **method** `AuthMatrixTests.RotatedRefreshToken_CannotBeReplayed`() → Task
- `L217` **method** `AuthMatrixTests.Refresh_TakesItsDatesFromTheServer_NotFromTheBody`() → Task
- `L252` **method** `AuthMatrixTests.Refresh_WithoutACookie_IsUnauthorized`() → Task
- `L260` **method** `AuthMatrixTests.Login_ForAnAccountWithNoRole_CanStillNotReadBusinessData`() → Task
- `L281` **method** `AuthMatrixTests.MintToken`(string SigningKey, DateTime expires, string role) → string · ← 6

## Call graph (resolved, in-project)

- `AuthMatrixTests.EveryProtectedRoute_WithoutACredential_IsUnauthorized()` (Testing/AuthMatrixTests.cs:98) → AuthMatrixTests.Request(string method, string path)`(L104)`
- `AuthMatrixTests.EveryProtectedRoute_RejectsTheRolesBelowItsMinimum()` (Testing/AuthMatrixTests.cs:115) → AuthMatrixTests.RolesBelow(string minimum)`(L128)`, AuthMatrixTests.Request(string method, string path)`(L130)`
- `AuthMatrixTests.EveryProtectedRoute_AcceptsTheRoleAtItsMinimum()` (Testing/AuthMatrixTests.cs:141) → AuthMatrixTests.Request(string method, string path)`(L155)`
- `AuthMatrixTests.TokenSignedWithAnotherKey_IsRejected()` (Testing/AuthMatrixTests.cs:165) → AuthMatrixTests.MintToken(string SigningKey, DateTime expires, string role)`(L168)`
- `AuthMatrixTests.ExpiredToken_IsRejected()` (Testing/AuthMatrixTests.cs:175) → AuthMatrixTests.MintToken(string SigningKey, DateTime expires, string role)`(L178)`
- `AuthMatrixTests.TamperedToken_IsRejected()` (Testing/AuthMatrixTests.cs:185) → AuthMatrixTests.MintToken(string SigningKey, DateTime expires, string role)`(L188)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `AuthMatrixTests.Request(string method, string path)` ← AuthMatrixTests.EveryProtectedRoute_WithoutACredential_IsUnauthorized()`(Testing/AuthMatrixTests.cs:104)`, AuthMatrixTests.EveryProtectedRoute_RejectsTheRolesBelowItsMinimum()`(Testing/AuthMatrixTests.cs:130)`, AuthMatrixTests.EveryProtectedRoute_AcceptsTheRoleAtItsMinimum()`(Testing/AuthMatrixTests.cs:155)`
- `AuthMatrixTests.MintToken(string SigningKey, DateTime expires, string role)` ← AuthMatrixTests.TokenSignedWithAnotherKey_IsRejected()`(Testing/AuthMatrixTests.cs:168)`, AuthMatrixTests.ExpiredToken_IsRejected()`(Testing/AuthMatrixTests.cs:178)`, AuthMatrixTests.TamperedToken_IsRejected()`(Testing/AuthMatrixTests.cs:188)`
- `AuthMatrixTests.RolesBelow(string minimum)` ← AuthMatrixTests.EveryProtectedRoute_RejectsTheRolesBelowItsMinimum()`(Testing/AuthMatrixTests.cs:128)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/AuthMatrixTests.cs` — void Assert.That<HttpStatusCode> ×22, EqualConstraint Is.EqualTo ×22, DateTime DateTime.AddMinutes ×14

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 17}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **14** of 238 call sites (5%). Unresolved ones stay `?`-less and are not guessed.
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
