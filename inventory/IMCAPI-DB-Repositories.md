# AI Inventory — InventoryManagementContainers / IMCAPI/DB/Repositories

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **26 symbols** across **1 file** (26 C#, 0 Python, 0 JS/TS/Vue) · **48 resolved** in-project call edges, 75 unresolved (framework or dynamic). Analyzer states: {'ok': 26}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/DB/Repositories/BaseRepository.cs` — 191 lines, 26 symbols

- `L8` **type** `DB.Repositories.IRepository` : Base
- `L10` **method** `DB.Repositories.IRepository.GetAll`() → Task<List<T>> · ← 2
- `L11` **method** `DB.Repositories.IRepository.GetById`(int id) → Task<T?> · ← 8
- `L12` **method** `DB.Repositories.IRepository.GetAllByCondition`(Expression<Func<T, bool>> condition) → Task<List<T>> · ← 4
- `L14` **method** `DB.Repositories.IRepository.Add`(T entity) → Task · ← 8
- `L15` **method** `DB.Repositories.IRepository.AddRange`(IEnumerable<T> entities) → Task
- `L17` **method** `DB.Repositories.IRepository.Delete`(int id) → Task<bool> · ← 2
- `L18` **method** `DB.Repositories.IRepository.DeleteRange`(IEnumerable<int> ids) → Task
- `L20` **method** `DB.Repositories.IRepository.Update`(T entity) → void
- `L21` **method** `DB.Repositories.IRepository.UpdateAsync`(int id, T entity) → Task<bool> · ← 2
- `L22` **method** `DB.Repositories.IRepository.UpdateRangeAsync`(IEnumerable<int> ids, IEnumerable<T> entities) → Task
- `L25` **type** `DB.Repositories.BaseRepository` : IRepository<T> where T : Base
- `L29` **constructor** `DB.Repositories.BaseRepository.#ctor`(ApplicationContext context)
- `L35` **method** `DB.Repositories.BaseRepository.GetAll`() → Task<List<T>> · ← 2
- `L40` **method** `DB.Repositories.BaseRepository.GetById`(int id) → Task<T?> · ← 3
- `L53` **method** `DB.Repositories.BaseRepository.GetAllByCondition`(Expression<Func<T, bool>> condition) → Task<List<T>>
- `L58` **method** `DB.Repositories.BaseRepository.Add`(T entity) → Task · → 2 (DB.Repositories.BaseRepository.AssignTenant)
- `L66` **method** `DB.Repositories.BaseRepository.AddRange`(IEnumerable<T> entities) → Task · → 2 (DB.Repositories.BaseRepository.AssignTenant)
- `L79` **method** `DB.Repositories.BaseRepository.Delete`(int id) → Task<bool> · → 4 (DB.Repositories.BaseRepository.FindDeletableRow, DB.Repositories.BaseRepository.Update) · ← 1
- `L103` **method** `DB.Repositories.BaseRepository.DeleteRange`(IEnumerable<int> ids) → Task · → 2 (DB.Repositories.BaseRepository.FindDeletableRow)
- `L131` **method** `DB.Repositories.BaseRepository.Update`(T entity) → void · → 2 (DB.Repositories.BaseRepository.CopyClientValues) · ← 2
- `L138` **method** `DB.Repositories.BaseRepository.UpdateAsync`(int id, T entity) → Task<bool> · → 2 (DB.Repositories.BaseRepository.CopyClientValues)
- `L146` **method** `DB.Repositories.BaseRepository.UpdateRangeAsync`(IEnumerable<int> ids, IEnumerable<T> entities) → Task · → 2 (DB.Repositories.BaseRepository.CopyClientValues)
- `L158` **method** `DB.Repositories.BaseRepository.FindDeletableRow`(int id) → Task<T?> · ← 4
- `L173` **method** `DB.Repositories.BaseRepository.CopyClientValues`(T source, T persisted) → void · ← 6
- `L183` **method** `DB.Repositories.BaseRepository.AssignTenant`(T entity) → void · ← 4

## Call graph (resolved, in-project)

- `Controllers.AttachmentController.Post(Attachment data)` (IMCAPI/Controllers/AttachmentController.cs:27) → DB.Repositories.IRepository.Add(T entity)`(L41)`
- `Controllers.AttachmentController.Upload(int itemId, string? type, string? fileName, IFormFile? file)` (IMCAPI/Controllers/AttachmentController.cs:51) → DB.Repositories.IRepository.Add(T entity)`(L86)`
- `Controllers.AttachmentController.Delete(int id)` (IMCAPI/Controllers/AttachmentController.cs:107) → DB.Repositories.IRepository.GetById(int id)`(L111)`
- `Controllers.AttachmentController.GetFile(int id)` (IMCAPI/Controllers/AttachmentController.cs:121) → DB.Repositories.IRepository.GetById(int id)`(L129)`
- `Controllers.AttachmentController.GetByItemId(int id)` (IMCAPI/Controllers/AttachmentController.cs:144) → DB.Repositories.IRepository.GetAllByCondition(Expression<Func<T, bool>> condition)`(L156)`
- `Controllers.BaseController.Get()` (IMCAPI/Controllers/BaseController.cs:49) → DB.Repositories.IRepository.GetAll()`(L60)`
- `Controllers.BaseController.Get(int id)` (IMCAPI/Controllers/BaseController.cs:76) → DB.Repositories.IRepository.GetById(int id)`(L88)`
- `Controllers.BaseController.Put(int id, T data)` (IMCAPI/Controllers/BaseController.cs:107) → DB.Repositories.IRepository.UpdateAsync(int id, T entity)`(L121)`, DB.Repositories.IRepository.GetById(int id)`(L128)`
- `Controllers.BaseController.Post(T data)` (IMCAPI/Controllers/BaseController.cs:144) → DB.Repositories.IRepository.Add(T entity)`(L155)`
- `Controllers.BaseController.Delete(int id)` (IMCAPI/Controllers/BaseController.cs:171) → DB.Repositories.IRepository.Delete(int id)`(L182)`
- `Controllers.ConstantsController.Post(Constants data)` (IMCAPI/Controllers/ConstantsController.cs:37) → DB.Repositories.IRepository.Add(T entity)`(L111)`
- `Controllers.ConstantsController.GetByConstantByGroup(string group)` (IMCAPI/Controllers/ConstantsController.cs:340) → DB.Repositories.IRepository.GetAllByCondition(Expression<Func<T, bool>> condition)`(L352)`
- `DB.Repositories.BaseRepository.Add(T entity)` (IMCAPI/DB/Repositories/BaseRepository.cs:58) → DB.Repositories.BaseRepository.AssignTenant(T entity)`(L61)`
- `DB.Repositories.BaseRepository.AddRange(IEnumerable<T> entities)` (IMCAPI/DB/Repositories/BaseRepository.cs:66) → DB.Repositories.BaseRepository.AssignTenant(T entity)`(L72)`
- `DB.Repositories.BaseRepository.Delete(int id)` (IMCAPI/DB/Repositories/BaseRepository.cs:79) → DB.Repositories.BaseRepository.FindDeletableRow(int id)`(L81)`, DB.Repositories.BaseRepository.Update(T entity)`(L87)`
- `DB.Repositories.BaseRepository.DeleteRange(IEnumerable<int> ids)` (IMCAPI/DB/Repositories/BaseRepository.cs:103) → DB.Repositories.BaseRepository.FindDeletableRow(int id)`(L108)`
- `DB.Repositories.BaseRepository.Update(T entity)` (IMCAPI/DB/Repositories/BaseRepository.cs:131) → DB.Repositories.BaseRepository.CopyClientValues(T source, T persisted)`(L135)`
- `DB.Repositories.BaseRepository.UpdateAsync(int id, T entity)` (IMCAPI/DB/Repositories/BaseRepository.cs:138) → DB.Repositories.BaseRepository.CopyClientValues(T source, T persisted)`(L142)`
- `DB.Repositories.BaseRepository.UpdateRangeAsync(IEnumerable<int> ids, IEnumerable<T> entities)` (IMCAPI/DB/Repositories/BaseRepository.cs:146) → DB.Repositories.BaseRepository.CopyClientValues(T source, T persisted)`(L153)`
- `BaseRepositoryTests.GetAll_ReturnsAllActiveEntities(int count)` (Testing/BaseRepositoryTests.cs:116) → DB.Repositories.BaseRepository.GetAll()`(L122)`
- `BaseRepositoryTests.GetById_ReturnsEntity(int id, string name, string attributes, int? parentId, …)` (Testing/BaseRepositoryTests.cs:128) → DB.Repositories.BaseRepository.GetById(int id)`(L135)`
- `BaseRepositoryTests.GetById_ReturnsChildEntities(int id, int? parentId, int? childrenNumber, int typeId)` (Testing/BaseRepositoryTests.cs:150) → DB.Repositories.BaseRepository.GetById(int id)`(L161)`
- `OrganizationIsolationTests.HttpCreatedItem_IsInvisibleToAnotherOrganizationsRepository()` (Testing/OrganizationIsolationTests.cs:35) → DB.Repositories.BaseRepository.GetAll()`(L43)`, DB.Repositories.BaseRepository.GetById(int id)`(L44)`
- `OrganizationIsolationTests.CycleGuard_AndDeletePath_IgnoreFiltersButNotTenant()` (Testing/OrganizationIsolationTests.cs:106) → DB.Repositories.BaseRepository.Delete(int id)`(L118)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `DB.Repositories.IRepository.GetById(int id)` ← Controllers.AttachmentController.Delete(int id)`(IMCAPI/Controllers/AttachmentController.cs:111)`, Controllers.AttachmentController.GetFile(int id)`(IMCAPI/Controllers/AttachmentController.cs:129)`, Controllers.BaseController.Get(int id)`(IMCAPI/Controllers/BaseController.cs:88)`, Controllers.BaseController.Put(int id, T data)`(IMCAPI/Controllers/BaseController.cs:128)`
- `DB.Repositories.IRepository.Add(T entity)` ← Controllers.AttachmentController.Post(Attachment data)`(IMCAPI/Controllers/AttachmentController.cs:41)`, Controllers.AttachmentController.Upload(int itemId, string? type, string? fileName, IFormFile? file)`(IMCAPI/Controllers/AttachmentController.cs:86)`, Controllers.BaseController.Post(T data)`(IMCAPI/Controllers/BaseController.cs:155)`, Controllers.ConstantsController.Post(Constants data)`(IMCAPI/Controllers/ConstantsController.cs:111)`
- `DB.Repositories.BaseRepository.GetById(int id)` ← BaseRepositoryTests.GetById_ReturnsEntity(int id, string name, string attributes, int? parentId, …)`(Testing/BaseRepositoryTests.cs:135)`, BaseRepositoryTests.GetById_ReturnsChildEntities(int id, int? parentId, int? childrenNumber, int typeId)`(Testing/BaseRepositoryTests.cs:161)`, OrganizationIsolationTests.HttpCreatedItem_IsInvisibleToAnotherOrganizationsRepository()`(Testing/OrganizationIsolationTests.cs:44)`
- `DB.Repositories.BaseRepository.CopyClientValues(T source, T persisted)` ← DB.Repositories.BaseRepository.Update(T entity)`(IMCAPI/DB/Repositories/BaseRepository.cs:135)`, DB.Repositories.BaseRepository.UpdateAsync(int id, T entity)`(IMCAPI/DB/Repositories/BaseRepository.cs:142)`, DB.Repositories.BaseRepository.UpdateRangeAsync(IEnumerable<int> ids, IEnumerable<T> entities)`(IMCAPI/DB/Repositories/BaseRepository.cs:153)`
- `DB.Repositories.IRepository.GetAllByCondition(Expression<Func<T, bool>> condition)` ← Controllers.AttachmentController.GetByItemId(int id)`(IMCAPI/Controllers/AttachmentController.cs:156)`, Controllers.ConstantsController.GetByConstantByGroup(string group)`(IMCAPI/Controllers/ConstantsController.cs:352)`
- `DB.Repositories.BaseRepository.GetAll()` ← BaseRepositoryTests.GetAll_ReturnsAllActiveEntities(int count)`(Testing/BaseRepositoryTests.cs:122)`, OrganizationIsolationTests.HttpCreatedItem_IsInvisibleToAnotherOrganizationsRepository()`(Testing/OrganizationIsolationTests.cs:43)`
- `DB.Repositories.BaseRepository.FindDeletableRow(int id)` ← DB.Repositories.BaseRepository.Delete(int id)`(IMCAPI/DB/Repositories/BaseRepository.cs:81)`, DB.Repositories.BaseRepository.DeleteRange(IEnumerable<int> ids)`(IMCAPI/DB/Repositories/BaseRepository.cs:108)`
- `DB.Repositories.BaseRepository.AssignTenant(T entity)` ← DB.Repositories.BaseRepository.Add(T entity)`(IMCAPI/DB/Repositories/BaseRepository.cs:61)`, DB.Repositories.BaseRepository.AddRange(IEnumerable<T> entities)`(IMCAPI/DB/Repositories/BaseRepository.cs:72)`
- `DB.Repositories.IRepository.GetAll()` ← Controllers.BaseController.Get()`(IMCAPI/Controllers/BaseController.cs:60)`
- `DB.Repositories.IRepository.Delete(int id)` ← Controllers.BaseController.Delete(int id)`(IMCAPI/Controllers/BaseController.cs:182)`
- `DB.Repositories.IRepository.UpdateAsync(int id, T entity)` ← Controllers.BaseController.Put(int id, T data)`(IMCAPI/Controllers/BaseController.cs:121)`
- `DB.Repositories.BaseRepository.Delete(int id)` ← OrganizationIsolationTests.CycleGuard_AndDeletePath_IgnoreFiltersButNotTenant()`(Testing/OrganizationIsolationTests.cs:118)`
- `DB.Repositories.BaseRepository.Update(T entity)` ← DB.Repositories.BaseRepository.Delete(int id)`(IMCAPI/DB/Repositories/BaseRepository.cs:87)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/DB/Repositories/BaseRepository.cs` — Task<int> DbContext.SaveChangesAsync ×12, EntityEntry<T> DbContext.Entry<T> ×10, Task<T?> IQueryable<T>.FirstOrDefaultAsync<T> ×8

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 26}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **48** of 125 call sites (38%). Unresolved ones stay `?`-less and are not guessed.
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
