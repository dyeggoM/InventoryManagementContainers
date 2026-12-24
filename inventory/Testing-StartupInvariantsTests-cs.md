# AI Inventory — InventoryManagementContainers / Testing/StartupInvariantsTests.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **12 symbols** across **1 file** (12 C#, 0 Python, 0 JS/TS/Vue) · **18 resolved** in-project call edges, 171 unresolved (framework or dynamic). Analyzer states: {'ok': 12}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/StartupInvariantsTests.cs` — 196 lines, 12 symbols

- `L15` **type** `StartupInvariantsTests`
- `L20` **method** `StartupInvariantsTests.Host`(string environment, Dictionary<string, string?> settings) → WebApplicationFactory<Program> · ← 8
- `L40` **method** `StartupInvariantsTests.Boot`(WebApplicationFactory<Program> factory) → string · ← 6
- `L48` **method** `StartupInvariantsTests.OutsideDevelopment_ThePublishedDevelopmentKeyIsRefused`() → void · → 4 (StartupInvariantsTests.Boot, StartupInvariantsTests.Host)
- `L59` **method** `StartupInvariantsTests.OutsideDevelopment_AnEmptyCorsListIsRefused`() → void · → 4 (StartupInvariantsTests.Boot, StartupInvariantsTests.Host)
- `L69` **method** `StartupInvariantsTests.OutsideDevelopment_TurningAuthorizationOffIsRefused`() → void · → 4 (StartupInvariantsTests.Boot, StartupInvariantsTests.Host)
- `L80` **method** `StartupInvariantsTests.InDevelopment_TheSamePiecesAreAccepted`() → Task · → 2 (StartupInvariantsTests.Host)
- `L92` **method** `StartupInvariantsTests.SignIn`(HttpClient client) → Task · ← 4
- `L101` **method** `StartupInvariantsTests.TheLoginWindowAnswersBeforeAuthenticationDoes`() → Task
- `L120` **method** `StartupInvariantsTests.TheProbeEndpointAnswersWithoutACredential`() → Task
- `L138` **method** `StartupInvariantsTests.TwoFactoriesDoNotShareTheirDatabase_AndNeitherWritesToTheProcess`() → Task · → 4 (StartupInvariantsTests.SignIn)
- `L174` **method** `StartupInvariantsTests.TheServiceLifetimesAreTheOnesTheApiDependsOn`() → Task

## Call graph (resolved, in-project)

- `StartupInvariantsTests.OutsideDevelopment_ThePublishedDevelopmentKeyIsRefused()` (Testing/StartupInvariantsTests.cs:48) → StartupInvariantsTests.Host(string environment, Dictionary<string, string?> settings)`(L51)`, StartupInvariantsTests.Boot(WebApplicationFactory<Program> factory)`(L53)`
- `StartupInvariantsTests.OutsideDevelopment_AnEmptyCorsListIsRefused()` (Testing/StartupInvariantsTests.cs:59) → StartupInvariantsTests.Host(string environment, Dictionary<string, string?> settings)`(L62)`, StartupInvariantsTests.Boot(WebApplicationFactory<Program> factory)`(L64)`
- `StartupInvariantsTests.OutsideDevelopment_TurningAuthorizationOffIsRefused()` (Testing/StartupInvariantsTests.cs:69) → StartupInvariantsTests.Host(string environment, Dictionary<string, string?> settings)`(L72)`, StartupInvariantsTests.Boot(WebApplicationFactory<Program> factory)`(L74)`
- `StartupInvariantsTests.InDevelopment_TheSamePiecesAreAccepted()` (Testing/StartupInvariantsTests.cs:80) → StartupInvariantsTests.Host(string environment, Dictionary<string, string?> settings)`(L83)`
- `StartupInvariantsTests.TwoFactoriesDoNotShareTheirDatabase_AndNeitherWritesToTheProcess()` (Testing/StartupInvariantsTests.cs:138) → StartupInvariantsTests.SignIn(HttpClient client)`(L154)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `StartupInvariantsTests.Host(string environment, Dictionary<string, string?> settings)` ← StartupInvariantsTests.OutsideDevelopment_ThePublishedDevelopmentKeyIsRefused()`(Testing/StartupInvariantsTests.cs:51)`, StartupInvariantsTests.OutsideDevelopment_AnEmptyCorsListIsRefused()`(Testing/StartupInvariantsTests.cs:62)`, StartupInvariantsTests.OutsideDevelopment_TurningAuthorizationOffIsRefused()`(Testing/StartupInvariantsTests.cs:72)`, StartupInvariantsTests.InDevelopment_TheSamePiecesAreAccepted()`(Testing/StartupInvariantsTests.cs:83)`
- `StartupInvariantsTests.Boot(WebApplicationFactory<Program> factory)` ← StartupInvariantsTests.OutsideDevelopment_ThePublishedDevelopmentKeyIsRefused()`(Testing/StartupInvariantsTests.cs:53)`, StartupInvariantsTests.OutsideDevelopment_AnEmptyCorsListIsRefused()`(Testing/StartupInvariantsTests.cs:64)`, StartupInvariantsTests.OutsideDevelopment_TurningAuthorizationOffIsRefused()`(Testing/StartupInvariantsTests.cs:74)`
- `StartupInvariantsTests.SignIn(HttpClient client)` ← StartupInvariantsTests.TwoFactoriesDoNotShareTheirDatabase_AndNeitherWritesToTheProcess()`(Testing/StartupInvariantsTests.cs:154)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/StartupInvariantsTests.cs` — IWebHostBuilder IWebHostBuilder.UseSetting ×14, void Assert.That<string> ×10, ContainsConstraint Does.Contain ×8

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 12}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **18** of 199 call sites (9%). Unresolved ones stay `?`-less and are not guessed.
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
