# AI Inventory — InventoryManagementContainers / imcui/src/services/session.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **11 symbols** across **1 file** (0 C#, 0 Python, 11 JS/TS/Vue) · **29 resolved** in-project call edges, 13 unresolved (framework or dynamic). Analyzer states: {'ok': 11}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/session.ts` — 114 lines, 11 symbols

- `L6` **interface** `SessionUser` — fields: `id:string, email:string, name:string, roles:Role[]`
- `L33` **function** `storage`() · ← 2
- `L41` **function** `getStoredToken`() · → 1 (storage) · ← 5
- `L45` **function** `storeToken`(token) · → 1 (storage) · ← 3
- `L52` **function** `clearStoredToken`() · → 1 (storeToken) · ← 1
- `L56` **function** `decodeBase64Url`(segment) · ← 1
- `L66` **function** `decodeTokenPayload`(token) · → 1 (decodeBase64Url) · ← 3
- `L79` **function** `claim`(payload, names) · ← 4
- `L87` **function** `claimList`(value) · ← 1
- `L93` **function** `decodeAccessToken`(token) · → 6 (claim, claimList, decodeTokenPayload) · ← 5
- `L109` **function** `isTokenExpired`(token, skewSeconds = ...) · → 1 (decodeTokenPayload) · ← 4

## Call graph (resolved, in-project)

- `expireSession()` (imcui/src/services/api.ts:81) → clearStoredToken()`(L82)`
- `performRefresh()` (imcui/src/services/api.ts:98) → storeToken(token)`(L111)`
- `send(endpoint, options, isFormData)` (imcui/src/services/api.ts:119) → getStoredToken()`(L124)`
- `getStoredToken()` (imcui/src/services/session.ts:41) → storage()`(L42)`
- `storeToken(token)` (imcui/src/services/session.ts:45) → storage()`(L46)`
- `clearStoredToken()` (imcui/src/services/session.ts:52) → storeToken(token)`(L53)`
- `decodeTokenPayload(token)` (imcui/src/services/session.ts:66) → decodeBase64Url(segment)`(L69)`
- `decodeAccessToken(token)` (imcui/src/services/session.ts:93) → decodeTokenPayload(token)`(L94)`, claim(payload, names)`(L97)`, claimList(value)`(L99)`
- `isTokenExpired(token, skewSeconds)` (imcui/src/services/session.ts:109) → decodeTokenPayload(token)`(L110)`
- `<module>` (imcui/src/stores/auth-store.ts) → getStoredToken()`(L26)`, decodeAccessToken(token)`(L27)`, isTokenExpired(token, skewSeconds)`(L37)`
- `isImpersonationToken(token)` (imcui/src/stores/auth-store.ts:67) → decodeTokenPayload(token)`(L68)`
- `applyToken(value)` (imcui/src/stores/auth-store.ts:126) → decodeAccessToken(token)`(L128)`, storeToken(token)`(L129)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `storeToken(token)` ← performRefresh()`(imcui/src/services/api.ts:111)`, clearStoredToken()`(imcui/src/services/session.ts:53)`, applyToken(value)`(imcui/src/stores/auth-store.ts:129)`
- `decodeTokenPayload(token)` ← decodeAccessToken(token)`(imcui/src/services/session.ts:94)`, isTokenExpired(token, skewSeconds)`(imcui/src/services/session.ts:110)`, isImpersonationToken(token)`(imcui/src/stores/auth-store.ts:68)`
- `storage()` ← getStoredToken()`(imcui/src/services/session.ts:42)`, storeToken(token)`(imcui/src/services/session.ts:46)`
- `getStoredToken()` ← send(endpoint, options, isFormData)`(imcui/src/services/api.ts:124)`, <module>`(imcui/src/stores/auth-store.ts:26)`
- `decodeAccessToken(token)` ← <module>`(imcui/src/stores/auth-store.ts:27)`, applyToken(value)`(imcui/src/stores/auth-store.ts:128)`
- `clearStoredToken()` ← expireSession()`(imcui/src/services/api.ts:82)`
- `decodeBase64Url(segment)` ← decodeTokenPayload(token)`(imcui/src/services/session.ts:69)`
- `claim(payload, names)` ← decodeAccessToken(token)`(imcui/src/services/session.ts:97)`
- `claimList(value)` ← decodeAccessToken(token)`(imcui/src/services/session.ts:99)`
- `isTokenExpired(token, skewSeconds)` ← <module>`(imcui/src/stores/auth-store.ts:37)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/session.ts` — split ×2, getItem ×1, setItem ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 11}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **29** of 44 call sites (65%). Unresolved ones stay `?`-less and are not guessed.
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
