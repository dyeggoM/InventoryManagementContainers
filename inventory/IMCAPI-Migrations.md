# AI Inventory — InventoryManagementContainers / IMCAPI/Migrations

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **50 symbols** across **25 files** (50 C#, 0 Python, 0 JS/TS/Vue) · **0 resolved** in-project call edges, 5421 unresolved (framework or dynamic). Analyzer states: {'ok': 50}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `IMCAPI/Migrations/20260826080801_Initial.Designer.cs` — 460 lines, 2 symbols

- `L15` **type** `Migrations.Initial`
- `L18` **method** `Migrations.Initial.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20260826080801_Initial.cs` — 358 lines, 2 symbols

- `L12` **method** `Migrations.Initial.Up`(MigrationBuilder migrationBuilder) → void
- `L325` **method** `Migrations.Initial.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261109205314_AttachmentThumbnail.Designer.cs` — 460 lines, 2 symbols

- `L15` **type** `Migrations.AttachmentThumbnail`
- `L18` **method** `Migrations.AttachmentThumbnail.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261109205314_AttachmentThumbnail.cs` — 28 lines, 2 symbols

- `L11` **method** `Migrations.AttachmentThumbnail.Up`(MigrationBuilder migrationBuilder) → void
- `L20` **method** `Migrations.AttachmentThumbnail.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261109224047_AttributeDataType.Designer.cs` — 463 lines, 2 symbols

- `L15` **type** `Migrations.AttributeDataType`
- `L18` **method** `Migrations.AttributeDataType.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261109224047_AttributeDataType.cs` — 28 lines, 2 symbols

- `L11` **method** `Migrations.AttributeDataType.Up`(MigrationBuilder migrationBuilder) → void
- `L21` **method** `Migrations.AttributeDataType.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261110062651_AddRefreshTokens.Designer.cs` — 509 lines, 2 symbols

- `L15` **type** `Migrations.AddRefreshTokens`
- `L18` **method** `Migrations.AddRefreshTokens.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261110062651_AddRefreshTokens.cs` — 57 lines, 2 symbols

- `L12` **method** `Migrations.AddRefreshTokens.Up`(MigrationBuilder migrationBuilder) → void
- `L51` **method** `Migrations.AddRefreshTokens.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261110101216_AddAuditLogAndCreatedMetadata.Designer.cs` — 588 lines, 2 symbols

- `L15` **type** `Migrations.AddAuditLogAndCreatedMetadata`
- `L18` **method** `Migrations.AddAuditLogAndCreatedMetadata.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261110101216_AddAuditLogAndCreatedMetadata.cs` — 116 lines, 2 symbols

- `L12` **method** `Migrations.AddAuditLogAndCreatedMetadata.Up`(MigrationBuilder migrationBuilder) → void
- `L86` **method** `Migrations.AddAuditLogAndCreatedMetadata.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261110105356_AddUserProfiles.Designer.cs` — 614 lines, 2 symbols

- `L15` **type** `Migrations.AddUserProfiles`
- `L18` **method** `Migrations.AddUserProfiles.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261110105356_AddUserProfiles.cs` — 41 lines, 2 symbols

- `L12` **method** `Migrations.AddUserProfiles.Up`(MigrationBuilder migrationBuilder) → void
- `L35` **method** `Migrations.AddUserProfiles.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261110111538_AddItemArchive.Designer.cs` — 688 lines, 2 symbols

- `L15` **type** `Migrations.AddItemArchive`
- `L18` **method** `Migrations.AddItemArchive.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261110111538_AddItemArchive.cs` — 65 lines, 2 symbols

- `L12` **method** `Migrations.AddItemArchive.Up`(MigrationBuilder migrationBuilder) → void
- `L59` **method** `Migrations.AddItemArchive.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261111142916_WidenAuditLogAndIndexArchiveLabel.Designer.cs` — 690 lines, 2 symbols

- `L15` **type** `Migrations.WidenAuditLogAndIndexArchiveLabel`
- `L18` **method** `Migrations.WidenAuditLogAndIndexArchiveLabel.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261111142916_WidenAuditLogAndIndexArchiveLabel.cs` — 32 lines, 2 symbols

- `L11` **method** `Migrations.WidenAuditLogAndIndexArchiveLabel.Up`(MigrationBuilder migrationBuilder) → void
- `L25` **method** `Migrations.WidenAuditLogAndIndexArchiveLabel.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261115173510_AddImpersonationSessions.Designer.cs` — 733 lines, 2 symbols

- `L15` **type** `Migrations.AddImpersonationSessions`
- `L18` **method** `Migrations.AddImpersonationSessions.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261115173510_AddImpersonationSessions.cs` — 55 lines, 2 symbols

- `L12` **method** `Migrations.AddImpersonationSessions.Up`(MigrationBuilder migrationBuilder) → void
- `L45` **method** `Migrations.AddImpersonationSessions.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261117022147_Organizations.Designer.cs` — 766 lines, 2 symbols

- `L15` **type** `Migrations.Organizations`
- `L18` **method** `Migrations.Organizations.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261117022147_Organizations.cs` — 200 lines, 2 symbols

- `L11` **method** `Migrations.Organizations.Up`(MigrationBuilder migrationBuilder) → void
- `L121` **method** `Migrations.Organizations.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261117123026_ItemSetKinds.Designer.cs` — 766 lines, 2 symbols

- `L15` **type** `Migrations.ItemSetKinds`
- `L18` **method** `Migrations.ItemSetKinds.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261117123026_ItemSetKinds.cs` — 36 lines, 2 symbols

- `L7` **method** `Migrations.ItemSetKinds.Up`(MigrationBuilder migrationBuilder) → void
- `L29` **method** `Migrations.ItemSetKinds.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/20261120022615_ConstantCodes.Designer.cs` — 775 lines, 2 symbols

- `L15` **type** `Migrations.ConstantCodes`
- `L18` **method** `Migrations.ConstantCodes.BuildTargetModel`(ModelBuilder modelBuilder) → void

### `IMCAPI/Migrations/20261120022615_ConstantCodes.cs` — 86 lines, 2 symbols

- `L11` **method** `Migrations.ConstantCodes.Up`(MigrationBuilder migrationBuilder) → void
- `L35` **method** `Migrations.ConstantCodes.Down`(MigrationBuilder migrationBuilder) → void

### `IMCAPI/Migrations/ApplicationContextModelSnapshot.cs` — 772 lines, 2 symbols

- `L13` **type** `Migrations.ApplicationContextModelSnapshot` : ModelSnapshot
- `L15` **method** `Migrations.ApplicationContextModelSnapshot.BuildModel`(ModelBuilder modelBuilder) → void

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Migrations/20260826080801_Initial.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×44, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×44, ModelBuilder ModelBuilder.Entity ×20
- `IMCAPI/Migrations/20260826080801_Initial.cs` — OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<string> ×44, OperationBuilder<CreateIndexOperation> MigrationBuilder.CreateIndex ×15, OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<int> ×11
- `IMCAPI/Migrations/20261109205314_AttachmentThumbnail.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×44, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×44, ModelBuilder ModelBuilder.Entity ×20
- `IMCAPI/Migrations/20261109205314_AttachmentThumbnail.cs` — OperationBuilder<RenameColumnOperation> MigrationBuilder.RenameColumn ×2
- `IMCAPI/Migrations/20261109224047_AttributeDataType.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×45, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×45, ModelBuilder ModelBuilder.Entity ×20
- `IMCAPI/Migrations/20261109224047_AttributeDataType.cs` — OperationBuilder<AddColumnOperation> MigrationBuilder.AddColumn<string> ×1, OperationBuilder<DropColumnOperation> MigrationBuilder.DropColumn ×1
- `IMCAPI/Migrations/20261110062651_AddRefreshTokens.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×48, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×48, ModelBuilder ModelBuilder.Entity ×22
- `IMCAPI/Migrations/20261110062651_AddRefreshTokens.cs` — OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<string> ×3, OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<DateTime> ×3, OperationBuilder<CreateIndexOperation> MigrationBuilder.CreateIndex ×2
- `IMCAPI/Migrations/20261110101216_AddAuditLogAndCreatedMetadata.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×62, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×62, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×25
- `IMCAPI/Migrations/20261110101216_AddAuditLogAndCreatedMetadata.cs` — OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<string> ×11, OperationBuilder<DropColumnOperation> MigrationBuilder.DropColumn ×6, OperationBuilder<AddColumnOperation> MigrationBuilder.AddColumn<DateTime> ×3
- `IMCAPI/Migrations/20261110105356_AddUserProfiles.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×63, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×63, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×26
- `IMCAPI/Migrations/20261110105356_AddUserProfiles.cs` — CreateTableBuilder<<anonymous type: OperationBuilder<AddColumnOperation> UserId, OperationBuilder<AddColumnOperation> IsActive, OperationBuilder<AddColumnOperation> LastAccessUtc>> MigrationBuilder.CreateTable<<anonymous type: OperationBuilder<AddColumnOperation> UserId, OperationBuilder<AddColumnOperation> IsActive, OperationBuilder<AddColumnOperation> LastAccessUtc>> ×1, OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<string> ×1, OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<bool> ×1
- `IMCAPI/Migrations/20261110111538_AddItemArchive.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×72, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×72, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×33
- `IMCAPI/Migrations/20261110111538_AddItemArchive.cs` — OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<string> ×9, OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<DateTime> ×4, OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<int> ×3
- `IMCAPI/Migrations/20261111142916_WidenAuditLogAndIndexArchiveLabel.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×72, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×72, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×33
- `IMCAPI/Migrations/20261111142916_WidenAuditLogAndIndexArchiveLabel.cs` — OperationBuilder<CreateIndexOperation> MigrationBuilder.CreateIndex ×1, OperationBuilder<DropIndexOperation> MigrationBuilder.DropIndex ×1
- `IMCAPI/Migrations/20261115173510_AddImpersonationSessions.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×78, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×78, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×38
- `IMCAPI/Migrations/20261115173510_AddImpersonationSessions.cs` — OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<string> ×5, OperationBuilder<AddColumnOperation> ColumnsBuilder.Column<DateTime> ×3, OperationBuilder<AddColumnOperation> MigrationBuilder.AddColumn<string> ×1
- `IMCAPI/Migrations/20261117022147_Organizations.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×78, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×78, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×38
- `IMCAPI/Migrations/20261117022147_Organizations.cs` — OperationBuilder<DropIndexOperation> MigrationBuilder.DropIndex ×8, OperationBuilder<CreateIndexOperation> MigrationBuilder.CreateIndex ×8, OperationBuilder<AddColumnOperation> MigrationBuilder.AddColumn<int> ×7
- `IMCAPI/Migrations/20261117123026_ItemSetKinds.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×78, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×78, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×38
- `IMCAPI/Migrations/20261117123026_ItemSetKinds.cs` — OperationBuilder<SqlOperation> MigrationBuilder.Sql ×2
- `IMCAPI/Migrations/20261120022615_ConstantCodes.Designer.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×79, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×79, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×39
- `IMCAPI/Migrations/20261120022615_ConstantCodes.cs` — OperationBuilder<SqlOperation> MigrationBuilder.Sql ×2, OperationBuilder<AddColumnOperation> MigrationBuilder.AddColumn<string> ×1, OperationBuilder<CreateIndexOperation> MigrationBuilder.CreateIndex ×1
- `IMCAPI/Migrations/ApplicationContextModelSnapshot.cs` — PropertyBuilder<string> PropertyBuilder<string>.HasColumnType<string> ×79, PropertyBuilder<string> EntityTypeBuilder.Property<string> ×79, PropertyBuilder<string> PropertyBuilder<string>.HasMaxLength ×39

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 50}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **0** of 5421 call sites (0%). Unresolved ones stay `?`-less and are not guessed.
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
