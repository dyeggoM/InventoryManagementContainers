# AI Inventory — InventoryManagementContainers / imcui/src/pages

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **82 symbols** across **9 files** (0 C#, 0 Python, 82 JS/TS/Vue) · **119 resolved** in-project call edges, 93 unresolved (framework or dynamic). Analyzer states: {'ok': 82}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/pages/[...path].vue` — 19 lines, 1 symbol

- `L1` **component** `[...path]` (SFC)

### `imcui/src/pages/index.spec.ts` — 154 lines, 7 symbols

- `L10` **function** `passthrough`(name) · ← 19
- `L13` **method** `passthrough.setup`(_props, param)
- `L59` **method** `setup`(props)
- `L85` **function** `mountPage`() · ← 6
- `L90` **method** `mountPage.render`()
- `L97` **function** `themeButton`(wrapper) · ← 10
- `L101` **function** `themeOption`(wrapper, label) · ← 13

### `imcui/src/pages/index.vue` — 167 lines, 11 symbols

- `L1` **component** `index` (SFC)
- `L104` **interface** `index.Section` — fields: `to:string, label:string, icon:string`
- `L110` **interface** `index.ThemeOption` — fields: `themeOption, themeAriaLabel, sections, rolesText, currentSection, leftDrawerOpen`
- `L153` **function** `index.toggleLeftDrawer`()
- `L157` **function** `index.signOut`()

### `imcui/src/pages/index/(index).vue` — 12 lines, 1 symbol

- `L1` **component** `` (SFC)

### `imcui/src/pages/index/configuration.vue` — 169 lines, 8 symbols

- `L1` **component** `configuration` (SFC) — state: `canWrite, isAttributeDefinition, typeHint`
- `L92` **local_function** `configuration.blank`() · ← 1
- `L157` **method** `configuration.addNew`() · → 1 (configuration.blank)
- `L159` **method** `configuration.flatten`(nodes)
- `L163` **method** `configuration.dirtySnapshot`(entry)

### `imcui/src/pages/index/dashboard.spec.ts` — 158 lines, 9 symbols

- `L8` **function** `makeToken`(claims) · → 1 (makeToken.encode) · ← 1
- `L9` **local_function** `makeToken.encode`(value) · ← 1
- `L36` **function** `passthrough`(name) · ← 26
- `L39` **method** `passthrough.setup`(_props, param)
- `L57` **method** `setup`(_props, param)
- `L74` **method** `stubs.setup`(props)
- `L85` **function** `mountPage`(mobile = ..., roles = ...) · → 1 (makeToken) · ← 12
- `L101` **function** `tabs`(wrapper) · ← 8
- `L105` **function** `labels`(wrapper) · → 1 (tabs) · ← 6

### `imcui/src/pages/index/dashboard.vue` — 118 lines, 5 symbols

- `L1` **component** `dashboard` (SFC) — state: `canImport, canImpersonate, tab, subtitle`

### `imcui/src/pages/index/inventory.vue` — 386 lines, 32 symbols

- `L1` **component** `inventory` (SFC) — state: `canWrite, attributes, attributeCodes, attachmentTypes, attachments, canManageConfiguration, isSet, pieces, candidates, piecesBusy`
- `L109` **method** `inventory.onRefreshError`(error)
- `L118` **local_function** `inventory.blank`() · ← 2
- `L129` **function** `inventory.blankAttributes`() · ← 3
- `L133` **function** `inventory.rowsFrom`(raw) · ← 2
- `L166` **method** `inventory.addNew`() · → 1 (inventory.blank)
- `L168` **method** `inventory.flatten`(nodes)
- `L172` **method** `inventory.dirtySnapshot`(entry)
- `L183` **method** `inventory.onSelect`(entry) · → 3 (inventory.blankAttributes, inventory.loadAttachments, inventory.rowsFrom)
- `L192` **method** `inventory.onDuplicate`(source) · → 1 (inventory.rowsFrom)
- `L196` **method** `inventory.onReset`() · → 1 (inventory.blankAttributes)
- `L200` **method** `inventory.validate`()
- `L212` **method** `inventory.beforeSave`(entry)
- `L215` **method** `inventory.afterSave`(id)
- `L250` **function** `inventory.createSet`() · → 1 (inventory.blank)
- `L283` **function** `inventory.attachPieces`(ids)
- `L299` **function** `inventory.removePiece`(childId)
- `L315` **function** `inventory.loadConstants`() · → 1 (inventory.blankAttributes) · ← 6
- `L333` **function** `inventory.loadAttachments`(id) · ← 2
- `L341` **function** `inventory.attributeValue`(raw, code) · ← 1
- `L345` **function** `inventory.addAttachment`()
- `L359` **function** `inventory.removeAttachment`(index) · → 1 (inventory.loadAttachments)

### `imcui/src/pages/login.vue` — 135 lines, 8 symbols

- `L1` **component** `login` (SFC) — state: `email, password, showPassword, localError, message, expired`
- `L105` **function** `login.submit`()

## Call graph (resolved, in-project)

- `<object>` (imcui/src/pages/index.spec.ts) → passthrough(name)`(L65)`
- `<module>` (imcui/src/pages/index.spec.ts) → mountPage()`(L116)`, themeButton(wrapper)`(L118)`, themeOption(wrapper, label)`(L122)`
- `configuration.addNew()` (imcui/src/pages/index/configuration.vue:157) → configuration.blank()`(L157)`
- `<object>` (imcui/src/pages/index/dashboard.spec.ts) → passthrough(name)`(L63)`
- `<module>` (imcui/src/pages/index/dashboard.spec.ts) → mountPage(mobile, roles)`(L115)`, labels(wrapper)`(L117)`, tabs(wrapper)`(L137)`
- `makeToken(claims)` (imcui/src/pages/index/dashboard.spec.ts:8) → makeToken.encode(value)`(L11)`
- `mountPage(mobile, roles)` (imcui/src/pages/index/dashboard.spec.ts:85) → makeToken(claims)`(L88)`
- `labels(wrapper)` (imcui/src/pages/index/dashboard.spec.ts:105) → tabs(wrapper)`(L106)`
- `<module>` (imcui/src/pages/index/inventory.vue) → inventory.attributeValue(raw, code)`(L236)`, inventory.loadConstants()`(L245)`
- `inventory.addNew()` (imcui/src/pages/index/inventory.vue:166) → inventory.blank()`(L166)`
- `inventory.onSelect(entry)` (imcui/src/pages/index/inventory.vue:183) → inventory.rowsFrom(raw)`(L185)`, inventory.loadAttachments(id)`(L186)`, inventory.blankAttributes()`(L188)`
- `inventory.onDuplicate(source)` (imcui/src/pages/index/inventory.vue:192) → inventory.rowsFrom(raw)`(L193)`
- `inventory.onReset()` (imcui/src/pages/index/inventory.vue:196) → inventory.blankAttributes()`(L197)`
- `inventory.createSet()` (imcui/src/pages/index/inventory.vue:250) → inventory.blank()`(L263)`
- `inventory.loadConstants()` (imcui/src/pages/index/inventory.vue:315) → inventory.blankAttributes()`(L322)`
- `inventory.removeAttachment(index)` (imcui/src/pages/index/inventory.vue:359) → inventory.loadAttachments(id)`(L373)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `inventory.blankAttributes()` ← inventory.onSelect(entry)`(imcui/src/pages/index/inventory.vue:188)`, inventory.onReset()`(imcui/src/pages/index/inventory.vue:197)`, inventory.loadConstants()`(imcui/src/pages/index/inventory.vue:322)`
- `tabs(wrapper)` ← labels(wrapper)`(imcui/src/pages/index/dashboard.spec.ts:106)`, <module>`(imcui/src/pages/index/dashboard.spec.ts:137)`
- `inventory.blank()` ← inventory.addNew()`(imcui/src/pages/index/inventory.vue:166)`, inventory.createSet()`(imcui/src/pages/index/inventory.vue:263)`
- `inventory.rowsFrom(raw)` ← inventory.onSelect(entry)`(imcui/src/pages/index/inventory.vue:185)`, inventory.onDuplicate(source)`(imcui/src/pages/index/inventory.vue:193)`
- `inventory.loadAttachments(id)` ← inventory.onSelect(entry)`(imcui/src/pages/index/inventory.vue:186)`, inventory.removeAttachment(index)`(imcui/src/pages/index/inventory.vue:373)`
- `passthrough(name)` ← <object>`(imcui/src/pages/index.spec.ts:65)`
- `mountPage()` ← <module>`(imcui/src/pages/index.spec.ts:116)`
- `themeButton(wrapper)` ← <module>`(imcui/src/pages/index.spec.ts:118)`
- `themeOption(wrapper, label)` ← <module>`(imcui/src/pages/index.spec.ts:122)`
- `configuration.blank()` ← configuration.addNew()`(imcui/src/pages/index/configuration.vue:157)`
- `makeToken(claims)` ← mountPage(mobile, roles)`(imcui/src/pages/index/dashboard.spec.ts:88)`
- `makeToken.encode(value)` ← makeToken(claims)`(imcui/src/pages/index/dashboard.spec.ts:11)`
- `passthrough(name)` ← <object>`(imcui/src/pages/index/dashboard.spec.ts:63)`
- `mountPage(mobile, roles)` ← <module>`(imcui/src/pages/index/dashboard.spec.ts:115)`
- `labels(wrapper)` ← <module>`(imcui/src/pages/index/dashboard.spec.ts:117)`
- `inventory.loadConstants()` ← <module>`(imcui/src/pages/index/inventory.vue:245)`
- `inventory.attributeValue(raw, code)` ← <module>`(imcui/src/pages/index/inventory.vue:236)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/pages/index.spec.ts` — h ×6, default ×5, find ×2
- `imcui/src/pages/index.vue` — signOut ×1, replace ×1
- `imcui/src/pages/index/configuration.vue` — stringify ×1
- `imcui/src/pages/index/dashboard.spec.ts` — h ×5, default ×3, replace ×1
- `imcui/src/pages/index/inventory.vue` — error ×10, success ×4, map ×3
- `imcui/src/pages/login.vue` — trim ×2, login ×1, replace ×1

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 82}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **119** of 226 call sites (52%). Unresolved ones stay `?`-less and are not guessed.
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
