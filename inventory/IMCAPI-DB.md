# AI Inventory — InventoryManagementContainers / IMCAPI/DB

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **32 symbols** across **5 files** (32 C#, 0 Python, 0 JS/TS/Vue) · **25 resolved** in-project call edges, 362 unresolved (framework or dynamic). Analyzer states: {'ok': 32}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/DB/ApplicationContext.cs` — 219 lines, 17 symbols

- `L9` **type** `DB.ApplicationContext` : IdentityDbContext — fields: `CurrentTenantId:int, IsSuperadmin:bool, Items:DbSet<Item>, Attachments:DbSet<Attachment>, Constants:DbSet<Constants>, RefreshTokens:DbSet<RefreshToken>, AuditLogs:DbSet<AuditLog>, UserProfiles:DbSet<UserProfile>, ItemArchives:DbSet<ItemArchive>, ImpersonationSessions:DbSet<ImpersonationSession>`
- `L27` **constructor** `DB.ApplicationContext.#ctor`(DbContextOptions<ApplicationContext> options, TenantScope tenant)
- `L32` **method** `DB.ApplicationContext.OnConfiguring`(DbContextOptionsBuilder optionsBuilder) → void
- `L37` **method** `DB.ApplicationContext.OnModelCreating`(ModelBuilder modelBuilder) → void · → 6 (DB.ApplicationContext.ConfigureAttachment, DB.ApplicationContext.ConfigureConstant, DB.ApplicationContext.ConfigureItem)
- `L129` **method** `DB.ApplicationContext.ConfigureItem`(ModelBuilder modelBuilder) → void · ← 2
- `L152` **method** `DB.ApplicationContext.ConfigureAttachment`(ModelBuilder modelBuilder) → void · ← 2
- `L182` **method** `DB.ApplicationContext.ConfigureConstant`(ModelBuilder modelBuilder) → void · ← 2

### `IMCAPI/DB/CatalogCodesSql.cs` — 48 lines, 1 symbol

- `L3` **type** `DB.CatalogCodesSql`

### `IMCAPI/DB/DatabaseSeeder.cs` — 109 lines, 7 symbols

- `L6` **type** `DB.DatabaseSeeder`
- `L10` **method** `DB.DatabaseSeeder.SeedIdentityAsync`(UserManager<IdentityUser> users, RoleManager<IdentityRole> roles, IConfiguration configuration, CancellationToken cancellationToken = default(CancellationToken)) → Task · → 1 (DB.DatabaseSeeder.EnsureSingleSuperadminAsync) · ← 2
- `L55` **method** `DB.DatabaseSeeder.EnsureSingleSuperadminAsync`(UserManager<IdentityUser> users) → Task · ← 2
- `L62` **method** `DB.DatabaseSeeder.EnsureUserProfilesAsync`(ApplicationContext context, UserManager<IdentityUser> users, CancellationToken cancellationToken = default(CancellationToken)) → Task · ← 2
- `L73` **method** `DB.DatabaseSeeder.SeedConfiguration`(ApplicationContext context, string contentRootPath) → bool · ← 9
- `L86` **method** `DB.DatabaseSeeder.BackfillAttributeTypesAsync`(ApplicationContext context, CancellationToken cancellationToken = default(CancellationToken)) → Task<int> · ← 2
- `L95` **method** `DB.DatabaseSeeder.BackfillAttachmentsAsync`(ApplicationContext context, AttachmentStorage storage, CancellationToken cancellationToken = default(CancellationToken)) → Task<int> · ← 2

### `IMCAPI/DB/OrganizationConfiguration.cs` — 30 lines, 1 symbol

- `L3` **type** `DB.OrganizationConfiguration`

### `IMCAPI/DB/TenantQueries.cs` — 24 lines, 6 symbols

- `L6` **type** `DB.ITenantScoped` — fields: `TenantId:int`
- `L11` **type** `DB.TenantQueries`
- `L13` **method** `DB.TenantQueries.ForOrganization`(IQueryable<T> query, int tenantId) → IQueryable<T>
- `L17` **method** `DB.TenantQueries.ForOrganizationIncludingShared`(IQueryable<T> query, int tenantId) → IQueryable<T>
- `L21` **method** `DB.TenantQueries.AcrossOrganizations`(IQueryable<T> query) → IQueryable<T>

## Call graph (resolved, in-project)

- `DB.ApplicationContext.OnModelCreating(ModelBuilder modelBuilder)` (IMCAPI/DB/ApplicationContext.cs:37) → DB.ApplicationContext.ConfigureItem(ModelBuilder modelBuilder)`(L116)`, DB.ApplicationContext.ConfigureAttachment(ModelBuilder modelBuilder)`(L118)`, DB.ApplicationContext.ConfigureConstant(ModelBuilder modelBuilder)`(L120)`
- `DB.DatabaseSeeder.SeedIdentityAsync(UserManager<IdentityUser> users, RoleManager<IdentityRole> roles, IConfiguration configuration, CancellationToken cancellationToken)` (IMCAPI/DB/DatabaseSeeder.cs:10) → DB.DatabaseSeeder.EnsureSingleSuperadminAsync(UserManager<IdentityUser> users)`(L52)`
- `Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)` (IMCAPI/Startup/StartupTasks.cs:10) → DB.DatabaseSeeder.SeedConfiguration(ApplicationContext context, string contentRootPath)`(L19)`, DB.DatabaseSeeder.SeedIdentityAsync(UserManager<IdentityUser> users, RoleManager<IdentityRole> roles, IConfiguration configuration, CancellationToken cancellationToken)`(L22)`, DB.DatabaseSeeder.EnsureUserProfilesAsync(ApplicationContext context, UserManager<IdentityUser> users, CancellationToken cancellationToken)`(L23)`, DB.DatabaseSeeder.BackfillAttachmentsAsync(ApplicationContext context, AttachmentStorage storage, CancellationToken cancellationToken)`(L28)`, DB.DatabaseSeeder.BackfillAttributeTypesAsync(ApplicationContext context, CancellationToken cancellationToken)`(L34)`
- `AuthTests.StartupInvariant_RejectsMoreThanOneSuperadmin()` (Testing/AuthTests.cs:134) → DB.DatabaseSeeder.EnsureSingleSuperadminAsync(UserManager<IdentityUser> users)`(L144)`
- `ConstantCatalogTests.FreshMigrationLeavesEveryCodeEqualToTheFormerLabelAndSpanishLabels()` (Testing/ConstantCatalogTests.cs:163) → DB.DatabaseSeeder.SeedConfiguration(ApplicationContext context, string contentRootPath)`(L175)`
- `ConstantCatalogTests.AnUpgradedDatabaseEndsUpIdenticalToAFreshOne()` (Testing/ConstantCatalogTests.cs:204) → DB.DatabaseSeeder.SeedConfiguration(ApplicationContext context, string contentRootPath)`(L218)`
- `ItemSetTests.FreshMigrationLeavesCatalogForStartupSeeder()` (Testing/ItemSetTests.cs:382) → DB.DatabaseSeeder.SeedConfiguration(ApplicationContext context, string contentRootPath)`(L396)`
- `ItemSetTests.ExistingCatalogMigrationAddsAndDownRemovesBothKinds()` (Testing/ItemSetTests.cs:409) → DB.DatabaseSeeder.SeedConfiguration(ApplicationContext context, string contentRootPath)`(L423)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `DB.DatabaseSeeder.SeedConfiguration(ApplicationContext context, string contentRootPath)` ← Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)`(IMCAPI/Startup/StartupTasks.cs:19)`, ConstantCatalogTests.FreshMigrationLeavesEveryCodeEqualToTheFormerLabelAndSpanishLabels()`(Testing/ConstantCatalogTests.cs:175)`, ConstantCatalogTests.AnUpgradedDatabaseEndsUpIdenticalToAFreshOne()`(Testing/ConstantCatalogTests.cs:218)`, ItemSetTests.FreshMigrationLeavesCatalogForStartupSeeder()`(Testing/ItemSetTests.cs:396)`, ItemSetTests.ExistingCatalogMigrationAddsAndDownRemovesBothKinds()`(Testing/ItemSetTests.cs:423)`
- `DB.DatabaseSeeder.EnsureSingleSuperadminAsync(UserManager<IdentityUser> users)` ← DB.DatabaseSeeder.SeedIdentityAsync(UserManager<IdentityUser> users, RoleManager<IdentityRole> roles, IConfiguration configuration, CancellationToken cancellationToken)`(IMCAPI/DB/DatabaseSeeder.cs:52)`, AuthTests.StartupInvariant_RejectsMoreThanOneSuperadmin()`(Testing/AuthTests.cs:144)`
- `DB.ApplicationContext.ConfigureItem(ModelBuilder modelBuilder)` ← DB.ApplicationContext.OnModelCreating(ModelBuilder modelBuilder)`(IMCAPI/DB/ApplicationContext.cs:116)`
- `DB.ApplicationContext.ConfigureAttachment(ModelBuilder modelBuilder)` ← DB.ApplicationContext.OnModelCreating(ModelBuilder modelBuilder)`(IMCAPI/DB/ApplicationContext.cs:118)`
- `DB.ApplicationContext.ConfigureConstant(ModelBuilder modelBuilder)` ← DB.ApplicationContext.OnModelCreating(ModelBuilder modelBuilder)`(IMCAPI/DB/ApplicationContext.cs:120)`
- `DB.DatabaseSeeder.SeedIdentityAsync(UserManager<IdentityUser> users, RoleManager<IdentityRole> roles, IConfiguration configuration, CancellationToken cancellationToken)` ← Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)`(IMCAPI/Startup/StartupTasks.cs:22)`
- `DB.DatabaseSeeder.EnsureUserProfilesAsync(ApplicationContext context, UserManager<IdentityUser> users, CancellationToken cancellationToken)` ← Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)`(IMCAPI/Startup/StartupTasks.cs:23)`
- `DB.DatabaseSeeder.BackfillAttributeTypesAsync(ApplicationContext context, CancellationToken cancellationToken)` ← Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)`(IMCAPI/Startup/StartupTasks.cs:34)`
- `DB.DatabaseSeeder.BackfillAttachmentsAsync(ApplicationContext context, AttachmentStorage storage, CancellationToken cancellationToken)` ← Startup.StartupTasks.RunStartupTasksAsync(WebApplication app)`(IMCAPI/Startup/StartupTasks.cs:28)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/DB/ApplicationContext.cs` — PropertyBuilder<string?> PropertyBuilder<string?>.HasMaxLength ×33, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×24, PropertyBuilder<string> PropertyBuilder<string>.IsRequired ×18
- `IMCAPI/DB/DatabaseSeeder.cs` — int DatabaseFacade.ExecuteSqlRaw ×6, Task<int> DbContext.SaveChangesAsync ×5, string string.Join ×3
- `IMCAPI/DB/TenantQueries.cs` — IQueryable<T> IQueryable<T>.IgnoreQueryFilters<T> ×3, IQueryable<T> IQueryable<T>.Where<T> ×2

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 32}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **25** of 391 call sites (6%). Unresolved ones stay `?`-less and are not guessed.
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
