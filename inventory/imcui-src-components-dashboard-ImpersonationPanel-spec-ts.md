# AI Inventory — InventoryManagementContainers / imcui/src/components/dashboard/ImpersonationPanel.spec.ts

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **15 symbols** across **1 file** (0 C#, 0 Python, 15 JS/TS/Vue) · **78 resolved** in-project call edges, 32 unresolved (framework or dynamic). Analyzer states: {'ok': 15}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `imcui/src/components/dashboard/ImpersonationPanel.spec.ts` — 271 lines, 15 symbols

- `L9` **function** `makeToken`(claims) · → 1 (makeToken.encode) · ← 2
- `L10` **local_function** `makeToken.encode`(value) · ← 1
- `L15` **function** `signedInAs`(role) · → 1 (makeToken) · ← 12
- `L28` **function** `borrowedToken`(role) · → 1 (makeToken)
- `L41` **function** `postedBody`(calls) · ← 2
- `L46` **function** `jsonResponse`(body, status = ...) · ← 9
- `L51` **method** `jsonResponse.json`()
- `L71` **method** `setup.onClick`(event)
- `L82` **method** `default`()
- `L116` **method** `setup`(props)
- `L121` **method** `render`()
- `L125` **function** `mountPanel`() · ← 13
- `L131` **function** `button`(wrapper, label) · ← 14
- `L135` **function** `picker`(wrapper) · ← 18
- `L139` **function** `chooseRole`(wrapper, role) · → 1 (picker) · ← 7

## Call graph (resolved, in-project)

- `<module>` (imcui/src/components/dashboard/ImpersonationPanel.spec.ts) → signedInAs(role)`(L152)`, mountPanel()`(L154)`, picker(wrapper)`(L157)`, jsonResponse(body, status)`(L178)`, chooseRole(wrapper, role)`(L189)`, button(wrapper, label)`(L190)`, postedBody(calls)`(L194)`
- `makeToken(claims)` (imcui/src/components/dashboard/ImpersonationPanel.spec.ts:9) → makeToken.encode(value)`(L12)`
- `signedInAs(role)` (imcui/src/components/dashboard/ImpersonationPanel.spec.ts:15) → makeToken(claims)`(L18)`
- `borrowedToken(role)` (imcui/src/components/dashboard/ImpersonationPanel.spec.ts:28) → makeToken(claims)`(L29)`
- `chooseRole(wrapper, role)` (imcui/src/components/dashboard/ImpersonationPanel.spec.ts:139) → picker(wrapper)`(L140)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `makeToken(claims)` ← signedInAs(role)`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:18)`, borrowedToken(role)`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:29)`
- `picker(wrapper)` ← chooseRole(wrapper, role)`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:140)`, <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:157)`
- `makeToken.encode(value)` ← makeToken(claims)`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:12)`
- `signedInAs(role)` ← <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:152)`
- `postedBody(calls)` ← <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:194)`
- `jsonResponse(body, status)` ← <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:178)`
- `mountPanel()` ← <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:154)`
- `button(wrapper, label)` ← <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:190)`
- `chooseRole(wrapper, role)` ← <module>`(imcui/src/components/dashboard/ImpersonationPanel.spec.ts:189)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `imcui/src/components/dashboard/ImpersonationPanel.spec.ts` — h ×6, floor ×2, now ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 15}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **78** of 117 call sites (66%). Unresolved ones stay `?`-less and are not guessed.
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
