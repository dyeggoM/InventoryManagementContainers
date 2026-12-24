# AI Inventory — InventoryManagementContainers / imcui/src/services/users.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **14 symbols** across **1 file** (0 C#, 0 Python, 14 JS/TS/Vue) · **22 resolved** in-project call edges, 8 unresolved (framework or dynamic). Analyzer states: {'ok': 14}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/users.ts` — 104 lines, 14 symbols

- `L5` **interface** `ManagedUser` — fields: `id:string, email:string, roles:Role[], isActive:boolean, lastAccessUtc:string|null`
- `L13` **interface** `CreateUserRequest` — fields: `email:string, password:string, roles:Role[]`
- `L19` **interface** `CreatedUser` — fields: `initialPassword:string|null`
- `L23` **interface** `ImpersonationSession` — fields: `access_token:string, expires_at_utc:string|null, role:Role, scope:string, impersonated_by:{id:string;email:string}|null`
- `L31` **interface** `PasswordResetResult` — fields: `initialPassword:string|null`
- `L35` **interface** `UserListResponse` — fields: `items:ManagedUser[]`
- `L39` **function** `toUser`(raw) · ← 2
- `L56` **function** `initialPasswordOf`(raw) · ← 2
- `L62` **method** `usersService.list`() · → 1 (toUser) · ← 1
- `L68` **method** `usersService.create`(request) · → 2 (initialPasswordOf, toUser) · ← 5
- `L73` **method** `usersService.updateRoles`(id, roles) · ← 1
- `L77` **method** `usersService.resetPassword`(id, password) · → 1 (initialPasswordOf) · ← 7
- `L86` **method** `usersService.impersonate`(role) · ← 3
- `L101` **method** `usersService.deactivate`(id) · ← 1

## Call graph (resolved, in-project)

- `UsersPanel.load()` (imcui/src/components/dashboard/UsersPanel.vue:349) → usersService.list()`(L354)`
- `UsersPanel.create()` (imcui/src/components/dashboard/UsersPanel.vue:375) → usersService.create(request)`(L384)`
- `UsersPanel.submitReset()` (imcui/src/components/dashboard/UsersPanel.vue:410) → usersService.resetPassword(id, password)`(L416)`
- `UsersPanel.changeRoles(user, roles)` (imcui/src/components/dashboard/UsersPanel.vue:450) → usersService.updateRoles(id, roles)`(L454)`
- `UsersPanel.deactivate(user)` (imcui/src/components/dashboard/UsersPanel.vue:465) → usersService.deactivate(id)`(L469)`
- `<module>` (imcui/src/services/users.spec.ts) → usersService.create(request)`(L51)`, usersService.resetPassword(id, password)`(L91)`, usersService.impersonate(role)`(L125)`
- `usersService.list()` (imcui/src/services/users.ts:62) → toUser(raw)`(L65)`
- `usersService.create(request)` (imcui/src/services/users.ts:68) → toUser(raw)`(L70)`, initialPasswordOf(raw)`(L70)`
- `usersService.resetPassword(id, password)` (imcui/src/services/users.ts:77) → initialPasswordOf(raw)`(L83)`
- `impersonate(role)` (imcui/src/stores/auth-store.ts:196) → usersService.impersonate(role)`(L213)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `toUser(raw)` ← usersService.list()`(imcui/src/services/users.ts:65)`, usersService.create(request)`(imcui/src/services/users.ts:70)`
- `initialPasswordOf(raw)` ← usersService.create(request)`(imcui/src/services/users.ts:70)`, usersService.resetPassword(id, password)`(imcui/src/services/users.ts:83)`
- `usersService.create(request)` ← UsersPanel.create()`(imcui/src/components/dashboard/UsersPanel.vue:384)`, <module>`(imcui/src/services/users.spec.ts:51)`
- `usersService.resetPassword(id, password)` ← UsersPanel.submitReset()`(imcui/src/components/dashboard/UsersPanel.vue:416)`, <module>`(imcui/src/services/users.spec.ts:91)`
- `usersService.impersonate(role)` ← <module>`(imcui/src/services/users.spec.ts:125)`, impersonate(role)`(imcui/src/stores/auth-store.ts:213)`
- `usersService.list()` ← UsersPanel.load()`(imcui/src/components/dashboard/UsersPanel.vue:354)`
- `usersService.updateRoles(id, roles)` ← UsersPanel.changeRoles(user, roles)`(imcui/src/components/dashboard/UsersPanel.vue:454)`
- `usersService.deactivate(id)` ← UsersPanel.deactivate(user)`(imcui/src/components/dashboard/UsersPanel.vue:469)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/users.ts` — encodeURIComponent ×3, isArray ×2, map ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 14}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **22** of 44 call sites (50%). Unresolved ones stay `?`-less and are not guessed.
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
