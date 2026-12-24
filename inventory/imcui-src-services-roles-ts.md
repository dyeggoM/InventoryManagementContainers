# AI Inventory — InventoryManagementContainers / imcui/src/services/roles.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **5 symbols** across **1 file** (0 C#, 0 Python, 5 JS/TS/Vue) · **26 resolved** in-project call edges, 15 unresolved (framework or dynamic). Analyzer states: {'ok': 5}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/roles.ts` — 47 lines, 5 symbols

- `L19` **function** `impersonatableRoles`(callerRoles) · ← 3
- `L27` **function** `isRole`(value) · ← 3
- `L31` **function** `normalizeRoles`(raw) · → 1 (isRole) · ← 3
- `L40` **function** `roleLabel`(role) · → 1 (isRole) · ← 3
- `L45` **function** `hasAnyRole`(roles, wanted) · ← 14

## Call graph (resolved, in-project)

- `<module>` (imcui/src/pages/index.vue) → roleLabel(role)`(L104)`
- `resolveNavigation(context)` (imcui/src/router/guards.ts:49) → hasAnyRole(roles, wanted)`(L62)`
- `normalizeRoles(raw)` (imcui/src/services/roles.ts:31) → isRole(value)`(L35)`
- `roleLabel(role)` (imcui/src/services/roles.ts:40) → isRole(value)`(L42)`
- `decodeAccessToken(token)` (imcui/src/services/session.ts:93) → normalizeRoles(raw)`(L99)`
- `toUser(raw)` (imcui/src/services/users.ts:39) → normalizeRoles(raw)`(L50)`
- `usersService.impersonate(role)` (imcui/src/services/users.ts:86) → normalizeRoles(raw)`(L88)`
- `<module>` (imcui/src/stores/auth-store.ts) → hasAnyRole(roles, wanted)`(L45)`, impersonatableRoles(callerRoles)`(L105)`
- `readStoredImpersonation()` (imcui/src/stores/auth-store.ts:35) → isRole(value)`(L45)`
- `hasRole(...wanted)` (imcui/src/stores/auth-store.ts:133) → hasAnyRole(roles, wanted)`(L134)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `isRole(value)` ← normalizeRoles(raw)`(imcui/src/services/roles.ts:35)`, roleLabel(role)`(imcui/src/services/roles.ts:42)`, readStoredImpersonation()`(imcui/src/stores/auth-store.ts:45)`
- `normalizeRoles(raw)` ← decodeAccessToken(token)`(imcui/src/services/session.ts:99)`, toUser(raw)`(imcui/src/services/users.ts:50)`, usersService.impersonate(role)`(imcui/src/services/users.ts:88)`
- `hasAnyRole(roles, wanted)` ← resolveNavigation(context)`(imcui/src/router/guards.ts:62)`, <module>`(imcui/src/stores/auth-store.ts:45)`, hasRole(...wanted)`(imcui/src/stores/auth-store.ts:134)`
- `impersonatableRoles(callerRoles)` ← <module>`(imcui/src/stores/auth-store.ts:105)`
- `roleLabel(role)` ← <module>`(imcui/src/pages/index.vue:104)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/roles.ts` — includes ×3, filter ×2, toLowerCase ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 5}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **26** of 41 call sites (63%). Unresolved ones stay `?`-less and are not guessed.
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
