# AI Inventory — InventoryManagementContainers / imcui/src/services/api.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **25 symbols** across **1 file** (0 C#, 0 Python, 25 JS/TS/Vue) · **133 resolved** in-project call edges, 25 unresolved (framework or dynamic). Analyzer states: {'ok': 25}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/services/api.ts` — 260 lines, 25 symbols

- `L6` **class** `ApiError`
- `L7` **constructor** `ApiError.constructor`(param, param, param, message)
- `L18` **function** `isApiPending`(error) · ← 15
- `L22` **function** `serverMessage`(data) · ← 1
- `L33` **function** `getErrorMessage`(error) · ← 12
- `L39` **function** `isAuthEndpoint`(endpoint) · ← 1
- `L48` **function** `onSessionEvent`(listener) · ← 5
- `L55` **function** `emitSessionEvent`(event) · ← 2
- `L61` **function** `setLoginRedirect`(handler) · ← 11
- `L65` **function** `currentPath`() · ← 1
- `L70` **function** `defaultLoginRedirect`(returnTo)
- `L81` **function** `expireSession`() · → 2 (currentPath, emitSessionEvent) · ← 1
- `L89` **function** `refreshAccessToken`() · → 1 (performRefresh) · ← 1
- `L98` **function** `performRefresh`() · → 1 (emitSessionEvent) · ← 1
- `L119` **function** `send`(endpoint, options, isFormData) · ← 2
- `L145` **function** `sendWithSession`(endpoint, options, isFormData) · → 6 (expireSession, isAuthEndpoint, refreshAccessToken, send…) · ← 2
- `L180` **function** `request`(endpoint, options = ...) · → 1 (sendWithSession) · ← 6
- `L191` **function** `requestBlob`(endpoint, options) · → 1 (sendWithSession) · ← 1
- `L197` **method** `api.get`(endpoint, options) · → 1 (request) · ← 37
- `L204` **method** `api.getBlob`(endpoint, options) · → 1 (requestBlob) · ← 1
- `L211` **method** `api.postForm`(endpoint, form) · → 1 (request) · ← 3
- `L215` **method** `api.post`(endpoint, body, options) · → 1 (request) · ← 17
- `L228` **method** `api.put`(endpoint, body, options) · → 1 (request) · ← 3
- `L241` **method** `api.patch`(endpoint, body, options) · → 1 (request) · ← 1
- `L254` **method** `api.delete`(endpoint, options) · → 1 (request) · ← 9

## Call graph (resolved, in-project)

- `FilePreviewDialog.load()` (imcui/src/components/FilePreviewDialog.vue:142) → getErrorMessage(error)`(L161)`
- `AuditPanel.load()` (imcui/src/components/dashboard/AuditPanel.vue:221) → isApiPending(error)`(L242)`
- `<module>` (imcui/src/components/dashboard/ImpersonationPanel.spec.ts) → setLoginRedirect(handler)`(L147)`
- `ImportPanel.applyCorrections(list, message)` (imcui/src/components/dashboard/ImportPanel.vue:916) → getErrorMessage(error)`(L938)`
- `ImportPanel.analyse()` (imcui/src/components/dashboard/ImportPanel.vue:1092) → getErrorMessage(error)`(L1110)`
- `ImportPanel.runImport()` (imcui/src/components/dashboard/ImportPanel.vue:1117) → getErrorMessage(error)`(L1142)`
- `UsersPanel.load()` (imcui/src/components/dashboard/UsersPanel.vue:349) → isApiPending(error)`(L356)`, getErrorMessage(error)`(L360)`
- `UsersPanel.create()` (imcui/src/components/dashboard/UsersPanel.vue:375) → isApiPending(error)`(L395)`, getErrorMessage(error)`(L397)`
- `UsersPanel.submitReset()` (imcui/src/components/dashboard/UsersPanel.vue:410) → isApiPending(error)`(L420)`, getErrorMessage(error)`(L422)`
- `UsersPanel.changeRoles(user, roles)` (imcui/src/components/dashboard/UsersPanel.vue:450) → isApiPending(error)`(L457)`, getErrorMessage(error)`(L459)`
- `UsersPanel.deactivate(user)` (imcui/src/components/dashboard/UsersPanel.vue:465) → isApiPending(error)`(L472)`, getErrorMessage(error)`(L474)`
- `useFeedback.error(err, fallback)` (imcui/src/composables/useFeedback.ts:11) → getErrorMessage(error)`(L12)`
- `<module>` (imcui/src/router/index.ts) → setLoginRedirect(handler)`(L41)`
- `<module>` (imcui/src/services/api.spec.ts) → setLoginRedirect(handler)`(L17)`, api.get(endpoint, options)`(L29)`, isApiPending(error)`(L45)`, api.post(endpoint, body, options)`(L50)`, api.delete(endpoint, options)`(L73)`
- `expireSession()` (imcui/src/services/api.ts:81) → emitSessionEvent(event)`(L83)`, currentPath()`(L84)`
- `refreshAccessToken()` (imcui/src/services/api.ts:89) → performRefresh()`(L91)`
- `performRefresh()` (imcui/src/services/api.ts:98) → emitSessionEvent(event)`(L112)`
- `sendWithSession(endpoint, options, isFormData)` (imcui/src/services/api.ts:145) → send(endpoint, options, isFormData)`(L150)`, isAuthEndpoint(endpoint)`(L152)`, refreshAccessToken()`(L153)`, expireSession()`(L156)`, serverMessage(data)`(L174)`
- `request(endpoint, options)` (imcui/src/services/api.ts:180) → sendWithSession(endpoint, options, isFormData)`(L182)`
- `requestBlob(endpoint, options)` (imcui/src/services/api.ts:191) → sendWithSession(endpoint, options, isFormData)`(L192)`
- `api.get(endpoint, options)` (imcui/src/services/api.ts:197) → request(endpoint, options)`(L198)`
- `api.getBlob(endpoint, options)` (imcui/src/services/api.ts:204) → requestBlob(endpoint, options)`(L205)`
- `api.postForm(endpoint, form)` (imcui/src/services/api.ts:211) → request(endpoint, options)`(L212)`
- `api.post(endpoint, body, options)` (imcui/src/services/api.ts:215) → request(endpoint, options)`(L225)`
- `api.put(endpoint, body, options)` (imcui/src/services/api.ts:228) → request(endpoint, options)`(L238)`
- `api.patch(endpoint, body, options)` (imcui/src/services/api.ts:241) → request(endpoint, options)`(L251)`
- `api.delete(endpoint, options)` (imcui/src/services/api.ts:254) → request(endpoint, options)`(L255)`
- `<module>` (imcui/src/services/archive.spec.ts) → isApiPending(error)`(L167)`
- `archiveService.list(query)` (imcui/src/services/archive.ts:97) → api.get(endpoint, options)`(L100)`
- `archiveService.restore(itemId)` (imcui/src/services/archive.ts:118) → api.patch(endpoint, body, options)`(L119)`
- `<module>` (imcui/src/services/attachment.spec.ts) → setLoginRedirect(handler)`(L19)`
- `attachmentsService.getAll()` (imcui/src/services/attachment.ts:15) → api.get(endpoint, options)`(L16)`
- `attachmentsService.getById(id)` (imcui/src/services/attachment.ts:19) → api.get(endpoint, options)`(L20)`
- `attachmentsService.getAllByItemId(id)` (imcui/src/services/attachment.ts:23) → api.get(endpoint, options)`(L24)`
- `attachmentsService.create(attachment)` (imcui/src/services/attachment.ts:27) → api.post(endpoint, body, options)`(L28)`
- `attachmentsService.upload(itemId, file, type)` (imcui/src/services/attachment.ts:31) → api.postForm(endpoint, form)`(L37)`
- `attachmentsService.delete(id)` (imcui/src/services/attachment.ts:40) → api.delete(endpoint, options)`(L41)`
- `attachmentsService.fetchFile(id)` (imcui/src/services/attachment.ts:44) → api.getBlob(endpoint, options)`(L45)`
- `auditService.search(query)` (imcui/src/services/audit.ts:77) → api.get(endpoint, options)`(L80)`
- `constantsService.getAll()` (imcui/src/services/constants.ts:44) → api.get(endpoint, options)`(L45)`
- `constantsService.getById(id)` (imcui/src/services/constants.ts:48) → api.get(endpoint, options)`(L49)`
- `constantsService.getByGroup(group)` (imcui/src/services/constants.ts:52) → api.get(endpoint, options)`(L53)`
- `constantsService.create(constant)` (imcui/src/services/constants.ts:56) → api.post(endpoint, body, options)`(L57)`
- `constantsService.update(id, constant)` (imcui/src/services/constants.ts:60) → api.put(endpoint, body, options)`(L61)`
- `constantsService.delete(id)` (imcui/src/services/constants.ts:64) → api.delete(endpoint, options)`(L65)`
- `importService.preview(file, corrections)` (imcui/src/services/import.ts:405) → api.postForm(endpoint, form)`(L407)`
- `importService.run(file, request)` (imcui/src/services/import.ts:411) → api.postForm(endpoint, form)`(L412)`
- `itemsService.getAll()` (imcui/src/services/items.ts:39) → api.get(endpoint, options)`(L40)`
- `itemsService.getById(id)` (imcui/src/services/items.ts:43) → api.get(endpoint, options)`(L44)`
- `itemsService.create(item)` (imcui/src/services/items.ts:47) → api.post(endpoint, body, options)`(L48)`
- `itemsService.update(id, item)` (imcui/src/services/items.ts:51) → api.put(endpoint, body, options)`(L52)`
- `itemsService.delete(id)` (imcui/src/services/items.ts:55) → api.delete(endpoint, options)`(L56)`
- `itemsService.attachChildren(parentId, ids)` (imcui/src/services/items.ts:59) → api.post(endpoint, body, options)`(L60)`
- `itemsService.detachChild(parentId, childId)` (imcui/src/services/items.ts:63) → api.delete(endpoint, options)`(L64)`
- `usersService.list()` (imcui/src/services/users.ts:62) → api.get(endpoint, options)`(L63)`
- `usersService.create(request)` (imcui/src/services/users.ts:68) → api.post(endpoint, body, options)`(L69)`
- `usersService.updateRoles(id, roles)` (imcui/src/services/users.ts:73) → api.put(endpoint, body, options)`(L74)`
- `usersService.resetPassword(id, password)` (imcui/src/services/users.ts:77) → api.post(endpoint, body, options)`(L79)`
- `usersService.impersonate(role)` (imcui/src/services/users.ts:86) → api.post(endpoint, body, options)`(L87)`
- `usersService.deactivate(id)` (imcui/src/services/users.ts:101) → api.delete(endpoint, options)`(L102)`
- `<module>` (imcui/src/stores/auth-store.spec.ts) → setLoginRedirect(handler)`(L47)`, api.get(endpoint, options)`(L155)`
- `<module>` (imcui/src/stores/auth-store.ts) → onSessionEvent(listener)`(L147)`
- `login(emailAddress, password)` (imcui/src/stores/auth-store.ts:137) → api.post(endpoint, body, options)`(L141)`, getErrorMessage(error)`(L159)`
- `refresh()` (imcui/src/stores/auth-store.ts:166) → api.post(endpoint, body, options)`(L168)`
- `logout()` (imcui/src/stores/auth-store.ts:183) → api.post(endpoint, body, options)`(L185)`
- `impersonate(role)` (imcui/src/stores/auth-store.ts:196) → getErrorMessage(error)`(L229)`
- `stopImpersonation()` (imcui/src/stores/auth-store.ts:236) → api.post(endpoint, body, options)`(L241)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `api.get(endpoint, options)` ← <module>`(imcui/src/services/api.spec.ts:29)`, archiveService.list(query)`(imcui/src/services/archive.ts:100)`, attachmentsService.getAll()`(imcui/src/services/attachment.ts:16)`, attachmentsService.getById(id)`(imcui/src/services/attachment.ts:20)`, attachmentsService.getAllByItemId(id)`(imcui/src/services/attachment.ts:24)`, auditService.search(query)`(imcui/src/services/audit.ts:80)` +7 more
- `getErrorMessage(error)` ← FilePreviewDialog.load()`(imcui/src/components/FilePreviewDialog.vue:161)`, ImportPanel.applyCorrections(list, message)`(imcui/src/components/dashboard/ImportPanel.vue:938)`, ImportPanel.analyse()`(imcui/src/components/dashboard/ImportPanel.vue:1110)`, ImportPanel.runImport()`(imcui/src/components/dashboard/ImportPanel.vue:1142)`, UsersPanel.load()`(imcui/src/components/dashboard/UsersPanel.vue:360)`, UsersPanel.create()`(imcui/src/components/dashboard/UsersPanel.vue:397)` +6 more
- `api.post(endpoint, body, options)` ← <module>`(imcui/src/services/api.spec.ts:50)`, attachmentsService.create(attachment)`(imcui/src/services/attachment.ts:28)`, constantsService.create(constant)`(imcui/src/services/constants.ts:57)`, itemsService.create(item)`(imcui/src/services/items.ts:48)`, itemsService.attachChildren(parentId, ids)`(imcui/src/services/items.ts:60)`, usersService.create(request)`(imcui/src/services/users.ts:69)` +6 more
- `isApiPending(error)` ← AuditPanel.load()`(imcui/src/components/dashboard/AuditPanel.vue:242)`, UsersPanel.load()`(imcui/src/components/dashboard/UsersPanel.vue:356)`, UsersPanel.create()`(imcui/src/components/dashboard/UsersPanel.vue:395)`, UsersPanel.submitReset()`(imcui/src/components/dashboard/UsersPanel.vue:420)`, UsersPanel.changeRoles(user, roles)`(imcui/src/components/dashboard/UsersPanel.vue:457)`, UsersPanel.deactivate(user)`(imcui/src/components/dashboard/UsersPanel.vue:472)` +2 more
- `request(endpoint, options)` ← api.get(endpoint, options)`(imcui/src/services/api.ts:198)`, api.postForm(endpoint, form)`(imcui/src/services/api.ts:212)`, api.post(endpoint, body, options)`(imcui/src/services/api.ts:225)`, api.put(endpoint, body, options)`(imcui/src/services/api.ts:238)`, api.patch(endpoint, body, options)`(imcui/src/services/api.ts:251)`, api.delete(endpoint, options)`(imcui/src/services/api.ts:255)`
- `api.delete(endpoint, options)` ← <module>`(imcui/src/services/api.spec.ts:73)`, attachmentsService.delete(id)`(imcui/src/services/attachment.ts:41)`, constantsService.delete(id)`(imcui/src/services/constants.ts:65)`, itemsService.delete(id)`(imcui/src/services/items.ts:56)`, itemsService.detachChild(parentId, childId)`(imcui/src/services/items.ts:64)`, usersService.deactivate(id)`(imcui/src/services/users.ts:102)`
- `setLoginRedirect(handler)` ← <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:147)`, <module>`(imcui/src/router/index.ts:41)`, <module>`(imcui/src/services/api.spec.ts:17)`, <module>`(imcui/src/services/attachment.spec.ts:19)`, <module>`(imcui/src/stores/auth-store.spec.ts:47)`
- `api.postForm(endpoint, form)` ← attachmentsService.upload(itemId, file, type)`(imcui/src/services/attachment.ts:37)`, importService.preview(file, corrections)`(imcui/src/services/import.ts:407)`, importService.run(file, request)`(imcui/src/services/import.ts:412)`
- `api.put(endpoint, body, options)` ← constantsService.update(id, constant)`(imcui/src/services/constants.ts:61)`, itemsService.update(id, item)`(imcui/src/services/items.ts:52)`, usersService.updateRoles(id, roles)`(imcui/src/services/users.ts:74)`
- `emitSessionEvent(event)` ← expireSession()`(imcui/src/services/api.ts:83)`, performRefresh()`(imcui/src/services/api.ts:112)`
- `sendWithSession(endpoint, options, isFormData)` ← request(endpoint, options)`(imcui/src/services/api.ts:182)`, requestBlob(endpoint, options)`(imcui/src/services/api.ts:192)`
- `serverMessage(data)` ← sendWithSession(endpoint, options, isFormData)`(imcui/src/services/api.ts:174)`
- `isAuthEndpoint(endpoint)` ← sendWithSession(endpoint, options, isFormData)`(imcui/src/services/api.ts:152)`
- `onSessionEvent(listener)` ← <module>`(imcui/src/stores/auth-store.ts:147)`
- `currentPath()` ← expireSession()`(imcui/src/services/api.ts:84)`
- `expireSession()` ← sendWithSession(endpoint, options, isFormData)`(imcui/src/services/api.ts:156)`
- `refreshAccessToken()` ← sendWithSession(endpoint, options, isFormData)`(imcui/src/services/api.ts:153)`
- `performRefresh()` ← refreshAccessToken()`(imcui/src/services/api.ts:91)`
- `send(endpoint, options, isFormData)` ← sendWithSession(endpoint, options, isFormData)`(imcui/src/services/api.ts:150)`
- `requestBlob(endpoint, options)` ← api.getBlob(endpoint, options)`(imcui/src/services/api.ts:205)`
- `api.getBlob(endpoint, options)` ← attachmentsService.fetchFile(id)`(imcui/src/services/attachment.ts:45)`
- `api.patch(endpoint, body, options)` ← archiveService.restore(itemId)`(imcui/src/services/archive.ts:119)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/services/api.ts` — startsWith ×3, json ×3, stringify ×3

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 25}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **133** of 161 call sites (82%). Unresolved ones stay `?`-less and are not guessed.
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
