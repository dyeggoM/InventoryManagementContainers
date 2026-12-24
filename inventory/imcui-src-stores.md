# AI Inventory — InventoryManagementContainers / imcui/src/stores

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **34 symbols** across **5 files** (0 C#, 0 Python, 34 JS/TS/Vue) · **269 resolved** in-project call edges, 23 unresolved (framework or dynamic). Analyzer states: {'ok': 34}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/stores/auth-store.spec.ts` — 545 lines, 11 symbols

- `L7` **function** `jsonResponse`(body, status = ...) · ← 65
- `L12` **method** `jsonResponse.json`()
- `L16` **function** `emptyResponse`(status = ...) · ← 32
- `L21` **method** `emptyResponse.json`()
- `L25` **function** `makeToken`(claims) · → 1 (makeToken.encode) · ← 10
- `L26` **local_function** `makeToken.encode`(value) · ← 1
- `L31` **function** `superadminToken`(exp = ...) · → 1 (makeToken) · ← 54
- `L41` **function** `postedBody`(calls) · ← 3
- `L201` **function** `signedInAs`(roles) · → 1 (makeToken) · ← 31
- `L206` **function** `borrowedToken`(role) · → 1 (makeToken) · ← 6
- `L219` **function** `impersonationAnswer`(role) · → 1 (borrowedToken) · ← 24

### `imcui/src/stores/auth-store.ts` — 293 lines, 14 symbols

- `L22` **interface** `TokenResponse` — fields: `access_token:string, expires_at_utc:string`
- `L29` **interface** `StoredImpersonation` — fields: `role:Role, actor:{id:string;email:string}|null, originalToken:string|null`
- `L35` **function** `readStoredImpersonation`() · ← 3
- `L57` **function** `writeStoredImpersonation`(value) · ← 2
- `L67` **function** `isImpersonationToken`(token) · ← 3
- `L119` **function** `clearImpersonation`() · → 1 (writeStoredImpersonation) · ← 6
- `L126` **function** `applyToken`(value) · → 1 (clearImpersonation) · ← 17
- `L133` **function** `hasRole`(...wanted)
- `L137` **function** `login`(emailAddress, password) · → 1 (applyToken)
- `L166` **function** `refresh`() · → 3 (applyToken)
- `L183` **function** `logout`() · ← 1
- `L191` **function** `signOut`() · → 2 (applyToken, logout)
- `L196` **function** `impersonate`(role) · → 2 (applyToken, writeStoredImpersonation)
- `L236` **function** `stopImpersonation`() · → 2 (applyToken, clearImpersonation)

### `imcui/src/stores/example-store.ts` — 21 lines, 3 symbols

- `L4` **method** `state`()
- `L9` **method** `doubleCount`(state)
- `L13` **method** `increment`()

### `imcui/src/stores/index.ts` — 13 lines, 1 symbol

- `L6` **interface** `PiniaCustomProperties` — eslint-disable-next-line @typescript-eslint/no-empty-object-type

### `imcui/src/stores/theme-store.ts` — 55 lines, 5 symbols

- `L11` **function** `isThemeMode`(value) · ← 1
- `L15` **function** `readStoredThemeMode`() · → 1 (isThemeMode) · ← 4
- `L24` **function** `persistThemeMode`(mode) · ← 1
- `L33` **function** `applyThemeMode`(mode) · ← 5
- `L44` **function** `setMode`(next) · → 2 (applyThemeMode, persistThemeMode)

## Call graph (resolved, in-project)

- `<module>` (imcui/src/boot/theme.ts) → applyThemeMode(mode)`(L4)`, readStoredThemeMode()`(L4)`
- `<module>` (imcui/src/stores/auth-store.spec.ts) → jsonResponse(body, status)`(L53)`, superadminToken(exp)`(L59)`, emptyResponse(status)`(L80)`, makeToken(claims)`(L143)`, signedInAs(roles)`(L194)`, impersonationAnswer(role)`(L273)`, postedBody(calls)`(L287)`, borrowedToken(role)`(L342)`
- `makeToken(claims)` (imcui/src/stores/auth-store.spec.ts:25) → makeToken.encode(value)`(L28)`
- `superadminToken(exp)` (imcui/src/stores/auth-store.spec.ts:31) → makeToken(claims)`(L32)`
- `signedInAs(roles)` (imcui/src/stores/auth-store.spec.ts:201) → makeToken(claims)`(L202)`
- `borrowedToken(role)` (imcui/src/stores/auth-store.spec.ts:206) → makeToken(claims)`(L207)`
- `impersonationAnswer(role)` (imcui/src/stores/auth-store.spec.ts:219) → borrowedToken(role)`(L221)`
- `<module>` (imcui/src/stores/auth-store.ts) → readStoredImpersonation()`(L78)`, isImpersonationToken(token)`(L80)`, applyToken(value)`(L148)`, clearImpersonation()`(L254)`
- `clearImpersonation()` (imcui/src/stores/auth-store.ts:119) → writeStoredImpersonation(value)`(L123)`
- `applyToken(value)` (imcui/src/stores/auth-store.ts:126) → clearImpersonation()`(L130)`
- `login(emailAddress, password)` (imcui/src/stores/auth-store.ts:137) → applyToken(value)`(L153)`
- `refresh()` (imcui/src/stores/auth-store.ts:166) → applyToken(value)`(L172)`
- `signOut()` (imcui/src/stores/auth-store.ts:191) → logout()`(L192)`, applyToken(value)`(L193)`
- `impersonate(role)` (imcui/src/stores/auth-store.ts:196) → writeStoredImpersonation(value)`(L221)`, applyToken(value)`(L226)`
- `stopImpersonation()` (imcui/src/stores/auth-store.ts:236) → clearImpersonation()`(L248)`, applyToken(value)`(L249)`
- `<module>` (imcui/src/stores/theme-store.ts) → readStoredThemeMode()`(L38)`, applyThemeMode(mode)`(L40)`
- `readStoredThemeMode()` (imcui/src/stores/theme-store.ts:15) → isThemeMode(value)`(L18)`
- `setMode(next)` (imcui/src/stores/theme-store.ts:44) → persistThemeMode(mode)`(L46)`, applyThemeMode(mode)`(L47)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `applyToken(value)` ← <module>`(imcui/src/stores/auth-store.ts:148)`, login(emailAddress, password)`(imcui/src/stores/auth-store.ts:153)`, refresh()`(imcui/src/stores/auth-store.ts:172)`, signOut()`(imcui/src/stores/auth-store.ts:193)`, impersonate(role)`(imcui/src/stores/auth-store.ts:226)`, stopImpersonation()`(imcui/src/stores/auth-store.ts:249)`
- `makeToken(claims)` ← superadminToken(exp)`(imcui/src/stores/auth-store.spec.ts:32)`, <module>`(imcui/src/stores/auth-store.spec.ts:143)`, signedInAs(roles)`(imcui/src/stores/auth-store.spec.ts:202)`, borrowedToken(role)`(imcui/src/stores/auth-store.spec.ts:207)`
- `clearImpersonation()` ← applyToken(value)`(imcui/src/stores/auth-store.ts:130)`, stopImpersonation()`(imcui/src/stores/auth-store.ts:248)`, <module>`(imcui/src/stores/auth-store.ts:254)`
- `applyThemeMode(mode)` ← <module>`(imcui/src/boot/theme.ts:4)`, <module>`(imcui/src/stores/theme-store.ts:40)`, setMode(next)`(imcui/src/stores/theme-store.ts:47)`
- `borrowedToken(role)` ← impersonationAnswer(role)`(imcui/src/stores/auth-store.spec.ts:221)`, <module>`(imcui/src/stores/auth-store.spec.ts:342)`
- `writeStoredImpersonation(value)` ← clearImpersonation()`(imcui/src/stores/auth-store.ts:123)`, impersonate(role)`(imcui/src/stores/auth-store.ts:221)`
- `readStoredThemeMode()` ← <module>`(imcui/src/boot/theme.ts:4)`, <module>`(imcui/src/stores/theme-store.ts:38)`
- `jsonResponse(body, status)` ← <module>`(imcui/src/stores/auth-store.spec.ts:53)`
- `emptyResponse(status)` ← <module>`(imcui/src/stores/auth-store.spec.ts:80)`
- `makeToken.encode(value)` ← makeToken(claims)`(imcui/src/stores/auth-store.spec.ts:28)`
- `superadminToken(exp)` ← <module>`(imcui/src/stores/auth-store.spec.ts:59)`
- `postedBody(calls)` ← <module>`(imcui/src/stores/auth-store.spec.ts:287)`
- `signedInAs(roles)` ← <module>`(imcui/src/stores/auth-store.spec.ts:194)`
- `impersonationAnswer(role)` ← <module>`(imcui/src/stores/auth-store.spec.ts:273)`
- `readStoredImpersonation()` ← <module>`(imcui/src/stores/auth-store.ts:78)`
- `isImpersonationToken(token)` ← <module>`(imcui/src/stores/auth-store.ts:80)`
- `logout()` ← signOut()`(imcui/src/stores/auth-store.ts:192)`
- `isThemeMode(value)` ← readStoredThemeMode()`(imcui/src/stores/theme-store.ts:18)`
- `persistThemeMode(mode)` ← setMode(next)`(imcui/src/stores/theme-store.ts:46)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/stores/auth-store.spec.ts` — floor ×2, now ×2, resolve ×1
- `imcui/src/stores/auth-store.ts` — getItem ×1, parse ×1, setItem ×1
- `imcui/src/stores/theme-store.ts` — includes ×1, getItem ×1, setItem ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 34}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **269** of 304 call sites (88%). Unresolved ones stay `?`-less and are not guessed.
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
