# AI Inventory — InventoryManagementContainers / Testing/TokenHardeningTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **7 symbols** across **1 file** (7 C#, 0 Python, 0 JS/TS/Vue) · **17 resolved** in-project call edges, 81 unresolved (framework or dynamic). Analyzer states: {'ok': 7}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/TokenHardeningTests.cs` — 106 lines, 7 symbols

- `L15` **type** `TokenHardeningTests` : ApiTestBase
- `L20` **method** `TokenHardeningTests.Forge`(string subject, string? stamp, string role = "superadmin") → string · → 5 (TokenHardeningTests.B64) · ← 8
- `L22` **local_function** `TokenHardeningTests.B64` · ← 5
- `L39` **method** `TokenHardeningTests.BootstrapClaims`(string Subject, string Stamp)> TokenHardeningTests.BootstrapClaims() → Task<(string · ← 4
- `L47` **method** `TokenHardeningTests.ATokenWithoutTheSecurityStamp_IsRefused`() → Task · → 8 (TokenHardeningTests.BootstrapClaims, TokenHardeningTests.Forge)
- `L68` **method** `TokenHardeningTests.AStaleStamp_IsRefused`() → Task · → 4 (TokenHardeningTests.BootstrapClaims, TokenHardeningTests.Forge)
- `L77` **method** `TokenHardeningTests.TwoStopsAtOnce_EndTheBorrowOnce_AndAuditItOnce`() → Task

## Call graph (resolved, in-project)

- `TokenHardeningTests.Forge(string subject, string? stamp, string role)` (Testing/TokenHardeningTests.cs:20) → TokenHardeningTests.B64(byte[] bytes)`(L23)`
- `TokenHardeningTests.ATokenWithoutTheSecurityStamp_IsRefused()` (Testing/TokenHardeningTests.cs:47) → TokenHardeningTests.BootstrapClaims(string Subject, string Stamp)> TokenHardeningTests.BootstrapClaims()`(L50)`, TokenHardeningTests.Forge(string subject, string? stamp, string role)`(L53)`
- `TokenHardeningTests.AStaleStamp_IsRefused()` (Testing/TokenHardeningTests.cs:68) → TokenHardeningTests.BootstrapClaims(string Subject, string Stamp)> TokenHardeningTests.BootstrapClaims()`(L71)`, TokenHardeningTests.Forge(string subject, string? stamp, string role)`(L73)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `TokenHardeningTests.Forge(string subject, string? stamp, string role)` ← TokenHardeningTests.ATokenWithoutTheSecurityStamp_IsRefused()`(Testing/TokenHardeningTests.cs:53)`, TokenHardeningTests.AStaleStamp_IsRefused()`(Testing/TokenHardeningTests.cs:73)`
- `TokenHardeningTests.BootstrapClaims(string Subject, string Stamp)> TokenHardeningTests.BootstrapClaims()` ← TokenHardeningTests.ATokenWithoutTheSecurityStamp_IsRefused()`(Testing/TokenHardeningTests.cs:50)`, TokenHardeningTests.AStaleStamp_IsRefused()`(Testing/TokenHardeningTests.cs:71)`
- `TokenHardeningTests.B64(byte[] bytes)` ← TokenHardeningTests.Forge(string subject, string? stamp, string role)`(Testing/TokenHardeningTests.cs:23)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/TokenHardeningTests.cs` — Task<HttpResponseMessage> HttpClient.SendAsync ×10, EqualConstraint Is.EqualTo ×10, void Assert.That<HttpStatusCode> ×8

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 7}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **17** of 102 call sites (16%). Unresolved ones stay `?`-less and are not guessed.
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
