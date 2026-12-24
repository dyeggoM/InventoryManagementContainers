# AI Inventory — InventoryManagementContainers

Generated 2026-12-24 17:46 UTC by `code-inventory` / `ai_inventory.py`. Do not hand-edit.

This index routes you to 116 module documents. Indexed: **1809 symbols** across **178 files**.

## How to use this file — mandatory protocol

You are an AI agent working in this repository. This index is the map; the module files are the territory. Follow these rules in order, they exist because skipping them is expensive:

1. **Start here, not in the code.** Read this index, pick the module below that owns your change, and open **only** that module file. Loading every module is the same mistake as reading the whole repo.
2. **Then the range, not the file.** Every symbol carries `path:line`. Open that range plus ~10 lines of context. Do not open a 700-line controller to look at one method.
3. **Reuse before writing.** Search the module for the symbol, route or DTO you need. If it exists, extend or call it; a second implementation of the same concern is a defect.
4. **Read Impact before changing a signature.** Every caller listed must be updated in the same change, including callers in other modules (they carry their own `path:line`). Walk one level at a time for transitive impact.
5. **Never copy the inventory or a source file into the conversation as "context".** Cite `path:line` instead and read what you actually need. The document is a map, quoted into the prompt it becomes dead weight that is re-sent on every turn.
6. **One symbol, one question? Use the CLI, not a document:**

```bash
python3 <skill>/scripts/ai_inventory.py --root . --context SYMBOL_NAME --budget 8000
python3 <skill>/scripts/inventory.py impact --root . --symbol SYMBOL_NAME --depth 2  # who breaks
python3 <skill>/scripts/inventory.py delta  --root . --base origin/main --worktree  # review pack
python3 <skill>/scripts/inventory.py check  --root .                                  # is the map current
```

7. **Absence is not proof.** Dynamic dispatch, reflection, generated code and unsupported languages are not indexed. Grep before concluding that something is unused.

## Modules

- **IMCAPI** — 1 file, 2 symbols, 3 KB → [`inventory/IMCAPI.md`](inventory/IMCAPI.md) · `Program`, `Main`
- **IMCAPI/Controllers** — 10 files, 112 symbols, 52 KB → [`inventory/IMCAPI-Controllers.md`](inventory/IMCAPI-Controllers.md) · `AttachmentController`, `.ctor`, `Post`, `Upload`, `Put`
- **IMCAPI/DB** — 5 files, 32 symbols, 11 KB → [`inventory/IMCAPI-DB.md`](inventory/IMCAPI-DB.md) · `ApplicationContext`, `CurrentTenantId`, `IsSuperadmin`, `Items`, `Attachments`
- **IMCAPI/DB/Entities/AuditLog.cs** — 1 file, 16 symbols, 3 KB → [`inventory/IMCAPI-DB-Entities-AuditLog-cs.md`](inventory/IMCAPI-DB-Entities-AuditLog-cs.md) · `AuditLog`, `Id`, `TenantId`, `TimestampUtc`, `ActorUserId`
- **IMCAPI/DB/Entities/DTOs.cs** — 1 file, 40 symbols, 5 KB → [`inventory/IMCAPI-DB-Entities-DTOs-cs.md`](inventory/IMCAPI-DB-Entities-DTOs-cs.md) · `ItemDTO`, `Id`, `Label`, `Icon`, `ParentId`
- **IMCAPI/DB/Entities/ImpersonationSession.cs** — 1 file, 10 symbols, 3 KB → [`inventory/IMCAPI-DB-Entities-ImpersonationSession-cs.md`](inventory/IMCAPI-DB-Entities-ImpersonationSession-cs.md) · `ImpersonationSession`, `Id`, `TenantId`, `ActorUserId`, `ActorEmail`
- **IMCAPI/DB/Entities/ItemArchive.cs** — 1 file, 19 symbols, 3 KB → [`inventory/IMCAPI-DB-Entities-ItemArchive-cs.md`](inventory/IMCAPI-DB-Entities-ItemArchive-cs.md) · `ItemArchive`, `ArchiveId`, `TenantId`, `ItemId`, `Label`
- **IMCAPI/DB/Entities/Models.cs** — 1 file, 40 symbols, 4 KB → [`inventory/IMCAPI-DB-Entities-Models-cs.md`](inventory/IMCAPI-DB-Entities-Models-cs.md) · `Base`, `Id`, `TenantId`, `IsActive`, `CreatedAt`
- **IMCAPI/DB/Entities/RefreshToken.cs** — 1 file, 9 symbols, 3 KB → [`inventory/IMCAPI-DB-Entities-RefreshToken-cs.md`](inventory/IMCAPI-DB-Entities-RefreshToken-cs.md) · `RefreshToken`, `Id`, `TenantId`, `UserId`, `TokenHash`
- **IMCAPI/DB/Entities/UserProfile.cs** — 1 file, 4 symbols, 3 KB → [`inventory/IMCAPI-DB-Entities-UserProfile-cs.md`](inventory/IMCAPI-DB-Entities-UserProfile-cs.md) · `UserProfile`, `UserId`, `IsActive`, `LastAccessUtc`
- **IMCAPI/DB/Repositories** — 1 file, 26 symbols, 14 KB → [`inventory/IMCAPI-DB-Repositories.md`](inventory/IMCAPI-DB-Repositories.md) · `IRepository`, `GetAll`, `GetById`, `GetAllByCondition`, `Add`
- **IMCAPI/Migrations** — 25 files, 50 symbols, 16 KB → [`inventory/IMCAPI-Migrations.md`](inventory/IMCAPI-Migrations.md) · `Initial`, `BuildTargetModel`, `Up`, `Down`, `AttachmentThumbnail`
- **IMCAPI/Services/ArchiveRetention.cs** — 1 file, 7 symbols, 6 KB → [`inventory/IMCAPI-Services-ArchiveRetention-cs.md`](inventory/IMCAPI-Services-ArchiveRetention-cs.md) · `ArchiveRetention`, `.ctor`, `ResolveDays`, `PurgeAsync`, `PurgeResult`
- **IMCAPI/Services/ArchiveRetentionSweeper.cs** — 1 file, 4 symbols, 4 KB → [`inventory/IMCAPI-Services-ArchiveRetentionSweeper-cs.md`](inventory/IMCAPI-Services-ArchiveRetentionSweeper-cs.md) · `ArchiveRetentionSweeper`, `.ctor`, `ExecuteAsync`, `SweepOnceAsync`
- **IMCAPI/Services/AttachmentStorage.cs** — 1 file, 22 symbols, 21 KB → [`inventory/IMCAPI-Services-AttachmentStorage-cs.md`](inventory/IMCAPI-Services-AttachmentStorage-cs.md) · `AttachmentStorage`, `.ctor`, `StoredAttachment`, `ApplyUploadAsync`, `SaveAsync`
- **IMCAPI/Services/AuditActions.cs** — 1 file, 3 symbols, 5 KB → [`inventory/IMCAPI-Services-AuditActions-cs.md`](inventory/IMCAPI-Services-AuditActions-cs.md) · `AuditActions`, `Canonical`, `ForChange`
- **IMCAPI/Services/AuditSaveChangesInterceptor.cs** — 1 file, 18 symbols, 15 KB → [`inventory/IMCAPI-Services-AuditSaveChangesInterceptor-cs.md`](inventory/IMCAPI-Services-AuditSaveChangesInterceptor-cs.md) · `AuditSaveChangesInterceptor`, `SavingChanges`, `SavingChangesAsync`, `SavedChanges`, `SavedChangesAsync`
- **IMCAPI/Services/AuthTokenService.cs** — 1 file, 8 symbols, 11 KB → [`inventory/IMCAPI-Services-AuthTokenService-cs.md`](inventory/IMCAPI-Services-AuthTokenService-cs.md) · `AuthTokenService`, `.ctor`, `CreateAccessTokenAsync`, `CreateImpersonationTokenAsync`, `CreateTokenAsync`
- **IMCAPI/Services/CsvSheetReader.cs** — 1 file, 6 symbols, 6 KB → [`inventory/IMCAPI-Services-CsvSheetReader-cs.md`](inventory/IMCAPI-Services-CsvSheetReader-cs.md) · `CsvSheetReader`, `Read`, `Decode`, `DetectDelimiter`, `Parse`
- **IMCAPI/Services/FileLoggerProvider.cs** — 1 file, 11 symbols, 5 KB → [`inventory/IMCAPI-Services-FileLoggerProvider-cs.md`](inventory/IMCAPI-Services-FileLoggerProvider-cs.md) · `FileLoggerProvider`, `.ctor`, `CreateLogger`, `Dispose`, `ProcessQueueAsync`
- **IMCAPI/Services/ImportFileException.cs** — 1 file, 2 symbols, 3 KB → [`inventory/IMCAPI-Services-ImportFileException-cs.md`](inventory/IMCAPI-Services-ImportFileException-cs.md) · `ImportFileException`, `.ctor`
- **IMCAPI/Services/ImportFormat.cs** — 1 file, 1 symbols, 3 KB → [`inventory/IMCAPI-Services-ImportFormat-cs.md`](inventory/IMCAPI-Services-ImportFormat-cs.md) · `ImportFormat`
- **IMCAPI/Services/ImportSourceReader.cs** — 1 file, 12 symbols, 14 KB → [`inventory/IMCAPI-Services-ImportSourceReader-cs.md`](inventory/IMCAPI-Services-ImportSourceReader-cs.md) · `RawRow`, `ImportSourceReader`, `ReadSource`, `ReadWorkbook`, `ReadCsv`
- **IMCAPI/Services/ItemAttributes.cs** — 1 file, 5 symbols, 5 KB → [`inventory/IMCAPI-Services-ItemAttributes-cs.md`](inventory/IMCAPI-Services-ItemAttributes-cs.md) · `AttributeRefusal`, `ItemAttributes`, `.ctor`, `NormalizeAsync`, `ResolveAsync`
- **IMCAPI/Services/ItemHierarchy.cs** — 1 file, 12 symbols, 9 KB → [`inventory/IMCAPI-Services-ItemHierarchy-cs.md`](inventory/IMCAPI-Services-ItemHierarchy-cs.md) · `HierarchyProblem`, `HierarchyVerdict`, `ParentChainAnalysis`, `ItemHierarchy`, `MaxDepth`
- **IMCAPI/Services/ItemHierarchyLimits.cs** — 1 file, 3 symbols, 5 KB → [`inventory/IMCAPI-Services-ItemHierarchyLimits-cs.md`](inventory/IMCAPI-Services-ItemHierarchyLimits-cs.md) · `ItemHierarchyLimits`, `ResolveMaxDepth`, `JsonDepthFor`
- **IMCAPI/Services/ItemImporter.cs** — 1 file, 42 symbols, 31 KB → [`inventory/IMCAPI-Services-ItemImporter-cs.md`](inventory/IMCAPI-Services-ItemImporter-cs.md) · `RawRow`, `ItemImporter`, `.ctor`, `ImportResult`, `ImportItem`
- **IMCAPI/Services/SubcategoryPlacement.cs** — 1 file, 15 symbols, 13 KB → [`inventory/IMCAPI-Services-SubcategoryPlacement-cs.md`](inventory/IMCAPI-Services-SubcategoryPlacement-cs.md) · `SubcategoryPlacement`, `.ctor`, `Placement`, `Suggestion`, `CategoryValue`
- **IMCAPI/Services/TenantScope.cs** — 1 file, 9 symbols, 9 KB → [`inventory/IMCAPI-Services-TenantScope-cs.md`](inventory/IMCAPI-Services-TenantScope-cs.md) · `TenantScope`, `WriteTenantOverride`, `TenantId`, `SetWriteTenant`, `WriteScope`
- **IMCAPI/Startup** — 8 files, 21 symbols, 9 KB → [`inventory/IMCAPI-Startup.md`](inventory/IMCAPI-Startup.md) · `ApiServices`, `AddApiServices`, `AuthSetup`, `AddJwtAuthentication`, `ValidateTokenAsync`
- **Testing/ApiFactory.cs** — 1 file, 8 symbols, 10 KB → [`inventory/Testing-ApiFactory-cs.md`](inventory/Testing-ApiFactory-cs.md) · `ApiFactory`, `.ctor`, `DatabasePath`, `MediaRoot`, `CreateClient`
- **Testing/ApiTestBase.cs** — 1 file, 28 symbols, 49 KB → [`inventory/Testing-ApiTestBase-cs.md`](inventory/Testing-ApiTestBase-cs.md) · `ApiTestBase`, `Factory`, `Client`, `SignsInAtStartup`, `FreshApiPerTest`
- **Testing/ApiTests.cs** — 1 file, 35 symbols, 15 KB → [`inventory/Testing-ApiTests-cs.md`](inventory/Testing-ApiTests-cs.md) · `ApiTests`, `Unique`, `PostItem`, `GetItems_ReturnsARootTreeAndPanels`, `PostAndGetById_ReturnTheRecordWithItsChildren`
- **Testing/ArchiveRetentionTests.cs** — 1 file, 9 symbols, 6 KB → [`inventory/Testing-ArchiveRetentionTests-cs.md`](inventory/Testing-ArchiveRetentionTests-cs.md) · `ArchiveRetentionTests`, `ArchivePage_CountsOnceAndEveryPageSaysWhetherAnotherExists`, `Purge_RemovesOnlyTheRowsOlderThanTheCutoff_AndIsAudited`, `Purge_WithNoQueryValueUsesTheOneMonthDefault`, `TheSweeperPurgesWhatTheEndpointWould`
- **Testing/AttachmentStorageTests.cs** — 1 file, 16 symbols, 5 KB → [`inventory/Testing-AttachmentStorageTests-cs.md`](inventory/Testing-AttachmentStorageTests-cs.md) · `AttachmentStorageTests`, `TempEnvironment`, `ContentRootPath`, `ContentRootFileProvider`, `EnvironmentName`
- **Testing/AttachmentTrashTests.cs** — 1 file, 10 symbols, 8 KB → [`inventory/Testing-AttachmentTrashTests-cs.md`](inventory/Testing-AttachmentTrashTests-cs.md) · `AttachmentTrashTests`, `Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger`, `Restore_BringsTheFileAndTheRowBack`, `Purge_DestroysTheFilesTheLedgerWasHolding`, `Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost`
- **Testing/AuditTests.cs** — 1 file, 15 symbols, 4 KB → [`inventory/Testing-AuditTests-cs.md`](inventory/Testing-AuditTests-cs.md) · `AuditTests`, `SignsInAtStartup`, `Interceptor_RecordsBeforeAndAfterOnUpdate`, `Interceptor_RecordsDeletedEntityBeforeValues`, `Interceptor_RedactsPasswordSecurityStampAndRefreshTokenHash`
- **Testing/AuditVocabularyTests.cs** — 1 file, 9 symbols, 4 KB → [`inventory/Testing-AuditVocabularyTests-cs.md`](inventory/Testing-AuditVocabularyTests-cs.md) · `AuditVocabularyTests`, `DeclaredActions`, `AuditFilterAcceptsEveryDeclaredAction`, `AuditFilterIsCaseInsensitive`, `AuditFilterRefusesAnActionOutsideTheVocabulary`
- **Testing/AuthMatrixTests.cs** — 1 file, 17 symbols, 7 KB → [`inventory/Testing-AuthMatrixTests-cs.md`](inventory/Testing-AuthMatrixTests-cs.md) · `AuthMatrixTests`, `SignsInAtStartup`, `StartApi`, `StopApi`, `Request`
- **Testing/AuthTests.cs** — 1 file, 12 symbols, 4 KB → [`inventory/Testing-AuthTests-cs.md`](inventory/Testing-AuthTests-cs.md) · `AuthTests`, `SignsInAtStartup`, `Login_WithValidCredentials_ReturnsAccessTokenAndRefreshCookie`, `Refresh_RotatesCookieAndPersistsOnlyTokenHashes`, `Logout_RevokesRefreshToken`
- **Testing/BaseRepositoryTests.cs** — 1 file, 7 symbols, 4 KB → [`inventory/Testing-BaseRepositoryTests-cs.md`](inventory/Testing-BaseRepositoryTests-cs.md) · `BaseRepositoryTests`, `CreateContext`, `Setup`, `TearDown`, `GetAll_ReturnsAllActiveEntities`
- **Testing/ConstantCatalogAuditTests.cs** — 1 file, 13 symbols, 6 KB → [`inventory/Testing-ConstantCatalogAuditTests-cs.md`](inventory/Testing-ConstantCatalogAuditTests-cs.md) · `ConstantCatalogAuditTests`, `FreshApiPerTest`, `BrandAttributeId`, `Import_MarksAnUnknownBrandRed_AndWritesNothing`, `ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten`
- **Testing/ConstantCatalogTests.cs** — 1 file, 10 symbols, 5 KB → [`inventory/Testing-ConstantCatalogTests-cs.md`](inventory/Testing-ConstantCatalogTests-cs.md) · `ConstantCatalogTests`, `BrandAttributeId`, `RenamingTheLabelDoesNotBreakTheStoredItems`, `AnUnknownCodeIsRefusedAndTheItemDoesNotChange`, `AnUnknownAttributeKeyIsRefused`
- **Testing/CorsPreflightTests.cs** — 1 file, 4 symbols, 3 KB → [`inventory/Testing-CorsPreflightTests-cs.md`](inventory/Testing-CorsPreflightTests-cs.md) · `CorsPreflightTests`, `SignsInAtStartup`, `EveryVerbTheApiRoutesUses_SurvivesThePreflight`, `ThePreflightAnswersTheOriginAndTheHeadersTheAppSends`
- **Testing/DevCorsOriginTests.cs** — 1 file, 3 symbols, 3 KB → [`inventory/Testing-DevCorsOriginTests-cs.md`](inventory/Testing-DevCorsOriginTests-cs.md) · `DevCorsOriginTests`, `SignsInAtStartup`, `OnlyLocalOriginsAreReflected`
- **Testing/ItemArchiveTests.cs** — 1 file, 9 symbols, 4 KB → [`inventory/Testing-ItemArchiveTests-cs.md`](inventory/Testing-ItemArchiveTests-cs.md) · `ItemArchiveTests`, `Delete_ArchivesItemAndAttachmentsAndRemovesItFromReads`, `Archive_WithoutToken_ReturnsUnauthorized`, `Activate_RestoresMostRecentArchiveAndRecordsRestoreAudit`, `Activate_WhenArchivedParentNoLongerExists_RestoresAsRoot`
- **Testing/ItemHierarchyHardeningTests.cs** — 1 file, 8 symbols, 4 KB → [`inventory/Testing-ItemHierarchyHardeningTests-cs.md`](inventory/Testing-ItemHierarchyHardeningTests-cs.md) · `ItemHierarchyHardeningTests`, `FreshApiPerTest`, `Activate_UnderAnAlreadyLoopingParent_IsRefusedWithTheSameMessageAsPostAndPut`, `Delete_WithAChildOfAnotherOrganization_AnswersConflictAndSaysHowMany`, `TheBusyTimeoutPragmaDoesNotBoundTheWaitButTheConnectionTimeoutDoes`
- **Testing/ItemHierarchyRaceTests.cs** — 1 file, 11 symbols, 4 KB → [`inventory/Testing-ItemHierarchyRaceTests-cs.md`](inventory/Testing-ItemHierarchyRaceTests-cs.md) · `ItemHierarchyRaceTests`, `FreshApiPerTest`, `CreateFactory`, `ConcurrentCreateAndMoveNeverExceedDepthFour`, `ConcurrentDeleteAndAttachNeverReturnsServerErrorOrHalfArchives`
- **Testing/ItemImportCorrectionTests.cs** — 1 file, 19 symbols, 12 KB → [`inventory/Testing-ItemImportCorrectionTests-cs.md`](inventory/Testing-ItemImportCorrectionTests-cs.md) · `ItemImportCorrectionTests`, `FreshApiPerTest`, `Send`, `PreviewWith`, `RawAndHeaders_AreSourceSpecificAndGreenHasNoRaw`
- **Testing/ItemImportCsvTests.cs** — 1 file, 14 symbols, 4 KB → [`inventory/Testing-ItemImportCsvTests-cs.md`](inventory/Testing-ItemImportCsvTests-cs.md) · `ItemImportCsvTests`, `Preview_JudgesTheCsvRowsExactlyLikeTheEquivalentWorkbook`, `Preview_SummarisesTheCsvTheSameWayAsTheWorkbookSheetItMirrors`, `Preview_ReportsTheSubcategoryCorrection_AndTheSectionTitle`, `Preview_ReadsAQuotedSemicolonAndCommaAsOneField`
- **Testing/ItemImportDepthTests.cs** — 1 file, 10 symbols, 4 KB → [`inventory/Testing-ItemImportDepthTests-cs.md`](inventory/Testing-ItemImportDepthTests-cs.md) · `ItemImportDepthTests`, `FreshApiPerTest`, `CreateFactory`, `Reasons`, `PreviewRejectsEveryRowThatWouldLandPastTheBoundAndSaysWhy`
- **Testing/ItemImportPlacementTests.cs** — 1 file, 9 symbols, 5 KB → [`inventory/Testing-ItemImportPlacementTests-cs.md`](inventory/Testing-ItemImportPlacementTests-cs.md) · `ItemImportPlacementTests`, `Tree`, `Preview_PlacesEveryRowUnderTheCategoryThatOwnsItsSubcategory`, `Preview_OnlyCallsAPlacementGreenWhenTheConfigurationNamedIt`, `AnAccentedSubcategoryFindsTheConfigurationEntryThatHasNoAccent`
- **Testing/ItemImportTests.cs** — 1 file, 13 symbols, 5 KB → [`inventory/Testing-ItemImportTests-cs.md`](inventory/Testing-ItemImportTests-cs.md) · `ItemImportTests`, `Preview_SortsEveryRowIntoGreenYellowOrRed`, `Preview_ExplainsEveryYellowRow`, `Preview_MarksBothRowsOfARepeatedCode_Red`, `Preview_ReportsTheSubcategoryCorrections`
- **Testing/ItemImportWriteTests.cs** — 1 file, 10 symbols, 4 KB → [`inventory/Testing-ItemImportWriteTests-cs.md`](inventory/Testing-ItemImportWriteTests-cs.md) · `ItemImportWriteTests`, `FreshApiPerTest`, `Import_BuildsTheTreeTheFileDescribes`, `Import_KeepsTheCodeAndTheBrandInTheAttributes`, `Import_NeverWritesARedRow`
- **Testing/ItemPayloadDepthTests.cs** — 1 file, 9 symbols, 5 KB → [`inventory/Testing-ItemPayloadDepthTests-cs.md`](inventory/Testing-ItemPayloadDepthTests-cs.md) · `ItemPayloadDepthTests`, `FreshApiPerTest`, `CreateFactory`, `SeedChain`, `ADeepButLegalTreeComesBackAsOneCompleteJsonDocument`
- **Testing/ItemSetTests.cs** — 1 file, 23 symbols, 12 KB → [`inventory/Testing-ItemSetTests-cs.md`](inventory/Testing-ItemSetTests-cs.md) · `ItemSetTests`, `FreshApiPerTest`, `CreateSet`, `Move`, `Row`
- **Testing/OrganizationAuditTests.cs** — 1 file, 17 symbols, 7 KB → [`inventory/Testing-OrganizationAuditTests-cs.md`](inventory/Testing-OrganizationAuditTests-cs.md) · `OrganizationAuditTests`, `FreshApiPerTest`, `ItemPut_WithAttachment_IsRefusedBeforeWritingAnyFileOrRow`, `Listing`, `CrossOrganizationPut_AnswersNotFoundForConstantsAttachmentsAndItems`
- **Testing/OrganizationImportTests.cs** — 1 file, 13 symbols, 10 KB → [`inventory/Testing-OrganizationImportTests-cs.md`](inventory/Testing-OrganizationImportTests-cs.md) · `OrganizationImportTests`, `FreshApiPerTest`, `SendFile`, `Body`, `Print`
- **Testing/OrganizationIsolationTests.cs** — 1 file, 9 symbols, 6 KB → [`inventory/Testing-OrganizationIsolationTests-cs.md`](inventory/Testing-OrganizationIsolationTests-cs.md) · `OrganizationIsolationTests`, `FreshApiPerTest`, `RequestlessWrites_RequireAnExplicitTenant`, `HttpCreatedItem_IsInvisibleToAnotherOrganizationsRepository`, `Switch`
- **Testing/RateLimitTests.cs** — 1 file, 6 symbols, 3 KB → [`inventory/Testing-RateLimitTests-cs.md`](inventory/Testing-RateLimitTests-cs.md) · `RateLimitTests`, `SignsInAtStartup`, `FreshApiPerTest`, `CreateFactory`, `Login_IsThrottled_AndAnswers429OnceTheWindowIsSpent`
- **Testing/SecurityRegressionTests.cs** — 1 file, 19 symbols, 6 KB → [`inventory/Testing-SecurityRegressionTests-cs.md`](inventory/Testing-SecurityRegressionTests-cs.md) · `SecurityRegressionTests`, `SignsInAtStartup`, `Upload_ToAMissingRecord_IsRefusedBeforeAnythingIsWrittenToDisk`, `Upload_DoesNotKeepAClientSuppliedHostileExtension`, `Logs_RejectsASegmentThatIsNotADate`
- **Testing/StartupInvariantsTests.cs** — 1 file, 12 symbols, 7 KB → [`inventory/Testing-StartupInvariantsTests-cs.md`](inventory/Testing-StartupInvariantsTests-cs.md) · `StartupInvariantsTests`, `Host`, `Boot`, `OutsideDevelopment_ThePublishedDevelopmentKeyIsRefused`, `OutsideDevelopment_AnEmptyCorsListIsRefused`
- **Testing/SubcategoryPlacementTests.cs** — 1 file, 25 symbols, 12 KB → [`inventory/Testing-SubcategoryPlacementTests-cs.md`](inventory/Testing-SubcategoryPlacementTests-cs.md) · `SubcategoryPlacementTests`, `Map`, `Key`, `Add`, `Resolve`
- **Testing/TenantQueryGuardTests.cs** — 1 file, 3 symbols, 4 KB → [`inventory/Testing-TenantQueryGuardTests-cs.md`](inventory/Testing-TenantQueryGuardTests-cs.md) · `TenantQueryGuardTests`, `IgnoreQueryFilters_IsConfinedToTheNamedHelpers`, `FindApiRoot`
- **Testing/TokenHardeningTests.cs** — 1 file, 7 symbols, 5 KB → [`inventory/Testing-TokenHardeningTests-cs.md`](inventory/Testing-TokenHardeningTests-cs.md) · `TokenHardeningTests`, `Forge`, `B64`, `BootstrapClaims`, `ATokenWithoutTheSecurityStamp_IsRefused`
- **Testing/UserAdminTests.cs** — 1 file, 17 symbols, 6 KB → [`inventory/Testing-UserAdminTests-cs.md`](inventory/Testing-UserAdminTests-cs.md) · `UserAdminTests`, `SignsInAtStartup`, `Superadmin_CreatesAndListsUser_AndDuplicateEmailConflicts`, `RoleChanges_RejectSelfAndSuperadminAssignment_AndAreAudited`, `Delete_SoftDeactivatesUserAndCannotDeleteSoleSuperadmin`
- **imcui** — 1 file, 2 symbols, 3 KB → [`inventory/imcui.md`](inventory/imcui.md) · `ImportMetaEnv`, `ImportMeta`
- **imcui/src** — 2 files, 14 symbols, 4 KB → [`inventory/imcui-src.md`](inventory/imcui-src.md) · `App`, `MemoryStorage`, `length`, `clear`, `getItem`
- **imcui/src-pwa** — 1 file, 1 symbols, 3 KB → [`inventory/imcui-src-pwa.md`](inventory/imcui-src-pwa.md) · `registerServiceWorker`
- **imcui/src/boot** — 1 file, 1 symbols, 3 KB → [`inventory/imcui-src-boot.md`](inventory/imcui-src-boot.md) · `handler`
- **imcui/src/components/AttachmentEditor.spec.ts** — 1 file, 8 symbols, 4 KB → [`inventory/imcui-src-components-AttachmentEditor-spec-ts.md`](inventory/imcui-src-components-AttachmentEditor-spec-ts.md) · `AttachmentRow`, `onClick`, `default`, `render`, `row`
- **imcui/src/components/AttachmentEditor.vue** — 1 file, 10 symbols, 4 KB → [`inventory/imcui-src-components-AttachmentEditor-vue.md`](inventory/imcui-src-components-AttachmentEditor-vue.md) · `AttachmentEditor`, `AttachmentRow`, `previewing`, `openOriginal`, `isPhoto`
- **imcui/src/components/AttributeEditor.spec.ts** — 1 file, 14 symbols, 6 KB → [`inventory/imcui-src-components-AttributeEditor-spec-ts.md`](inventory/imcui-src-components-AttributeEditor-spec-ts.md) · `optionText`, `default`, `onClick`, `render`, `rowsFixture`
- **imcui/src/components/AttributeEditor.vue** — 1 file, 38 symbols, 10 KB → [`inventory/imcui-src-components-AttributeEditor-vue.md`](inventory/imcui-src-components-AttributeEditor-vue.md) · `AttributeEditor`, `labelsByCode`, `focusedIndex`, `filter`, `valueFilters`
- **imcui/src/components/FilePreviewDialog.spec.ts** — 1 file, 6 symbols, 4 KB → [`inventory/imcui-src-components-FilePreviewDialog-spec-ts.md`](inventory/imcui-src-components-FilePreviewDialog-spec-ts.md) · `render`, `setup`, `onClick`, `imageBlob`, `mountDialog`
- **imcui/src/components/FilePreviewDialog.vue** — 1 file, 16 symbols, 5 KB → [`inventory/imcui-src-components-FilePreviewDialog-vue.md`](inventory/imcui-src-components-FilePreviewDialog-vue.md) · `FilePreviewDialog`, `blob`, `objectUrl`, `loading`, `errorMessage`
- **imcui/src/components/ImpersonationBanner.vue** — 1 file, 3 symbols, 3 KB → [`inventory/imcui-src-components-ImpersonationBanner-vue.md`](inventory/imcui-src-components-ImpersonationBanner-vue.md) · `ImpersonationBanner`, `stopping`, `stop`
- **imcui/src/components/ItemEditor.spec.ts** — 1 file, 12 symbols, 5 KB → [`inventory/imcui-src-components-ItemEditor-spec-ts.md`](inventory/imcui-src-components-ItemEditor-spec-ts.md) · `onInput`, `default`, `setup`, `onClick`, `render`
- **imcui/src/components/ItemEditor.vue** — 1 file, 1 symbols, 3 KB → [`inventory/imcui-src-components-ItemEditor-vue.md`](inventory/imcui-src-components-ItemEditor-vue.md) · `ItemEditor`
- **imcui/src/components/SetPieces.spec.ts** — 1 file, 17 symbols, 6 KB → [`inventory/imcui-src-components-SetPieces-spec-ts.md`](inventory/imcui-src-components-SetPieces-spec-ts.md) · `onClick`, `onInput`, `default`, `onChange`, `passthrough`
- **imcui/src/components/SetPieces.vue** — 1 file, 13 symbols, 4 KB → [`inventory/imcui-src-components-SetPieces-vue.md`](inventory/imcui-src-components-SetPieces-vue.md) · `SetPieces`, `picker`, `query`, `chosen`, `searchable`
- **imcui/src/components/TreeMasterDetail.vue** — 1 file, 13 symbols, 4 KB → [`inventory/imcui-src-components-TreeMasterDetail-vue.md`](inventory/imcui-src-components-TreeMasterDetail-vue.md) · `TreeMasterDetail`, `treePane`, `detailPane`, `paneStyle`, `measurePanes`
- **imcui/src/components/dashboard/ArchivePanel.spec.ts** — 1 file, 10 symbols, 4 KB → [`inventory/imcui-src-components-dashboard-ArchivePanel-spec-ts.md`](inventory/imcui-src-components-dashboard-ArchivePanel-spec-ts.md) · `useFeedback`, `onClick`, `default`, `setup`, `render`
- **imcui/src/components/dashboard/ArchivePanel.vue** — 1 file, 23 symbols, 5 KB → [`inventory/imcui-src-components-dashboard-ArchivePanel-vue.md`](inventory/imcui-src-components-dashboard-ArchivePanel-vue.md) · `ArchivePanel`, `rows`, `total`, `hasMore`, `page`
- **imcui/src/components/dashboard/AuditPanel.spec.ts** — 1 file, 11 symbols, 4 KB → [`inventory/imcui-src-components-dashboard-AuditPanel-spec-ts.md`](inventory/imcui-src-components-dashboard-AuditPanel-spec-ts.md) · `onInput`, `onClick`, `default`, `passthrough`, `setup`
- **imcui/src/components/dashboard/AuditPanel.vue** — 1 file, 18 symbols, 4 KB → [`inventory/imcui-src-components-dashboard-AuditPanel-vue.md`](inventory/imcui-src-components-dashboard-AuditPanel-vue.md) · `AuditPanel`, `rows`, `total`, `hasMore`, `page`
- **imcui/src/components/dashboard/ImpersonationPanel.spec.ts** — 1 file, 15 symbols, 6 KB → [`inventory/imcui-src-components-dashboard-ImpersonationPanel-spec-ts.md`](inventory/imcui-src-components-dashboard-ImpersonationPanel-spec-ts.md) · `makeToken`, `encode`, `signedInAs`, `borrowedToken`, `postedBody`
- **imcui/src/components/dashboard/ImpersonationPanel.vue** — 1 file, 9 symbols, 3 KB → [`inventory/imcui-src-components-dashboard-ImpersonationPanel-vue.md`](inventory/imcui-src-components-dashboard-ImpersonationPanel-vue.md) · `ImpersonationPanel`, `selectedRole`, `starting`, `stopping`, `errorMessage`
- **imcui/src/components/dashboard/ImportPanel.spec.ts** — 1 file, 30 symbols, 9 KB → [`inventory/imcui-src-components-dashboard-ImportPanel-spec-ts.md`](inventory/imcui-src-components-dashboard-ImportPanel-spec-ts.md) · `useFeedback`, `onChange`, `onClick`, `onInput`, `default`
- **imcui/src/components/dashboard/ImportPanel.vue** — 1 file, 85 symbols, 16 KB → [`inventory/imcui-src-components-dashboard-ImportPanel-vue.md`](inventory/imcui-src-components-dashboard-ImportPanel-vue.md) · `ImportPanel`, `Counts`, `FlatRow`, `VisibleGroup`, `VisibleSheet`
- **imcui/src/components/dashboard/UsersPanel.spec.ts** — 1 file, 13 symbols, 5 KB → [`inventory/imcui-src-components-dashboard-UsersPanel-spec-ts.md`](inventory/imcui-src-components-dashboard-UsersPanel-spec-ts.md) · `makeToken`, `encode`, `onInput`, `onClick`, `onSubmit`
- **imcui/src/components/dashboard/UsersPanel.vue** — 1 file, 29 symbols, 5 KB → [`inventory/imcui-src-components-dashboard-UsersPanel-vue.md`](inventory/imcui-src-components-dashboard-UsersPanel-vue.md) · `UsersPanel`, `users`, `loading`, `pending`, `errorMessage`
- **imcui/src/composables** — 4 files, 54 symbols, 14 KB → [`inventory/imcui-src-composables.md`](inventory/imcui-src-composables.md) · `useAttributeCatalogue`, `groupCode`, `labelOf`, `labelOfValue`, `load`
- **imcui/src/pages** — 9 files, 82 symbols, 11 KB → [`inventory/imcui-src-pages.md`](inventory/imcui-src-pages.md) · `[...path]`, `passthrough`, `setup`, `setup`, `mountPage`
- **imcui/src/router** — 3 files, 12 symbols, 6 KB → [`inventory/imcui-src-router.md`](inventory/imcui-src-router.md) · `GuardContext`, `GuardDecision`, `normalizePath`, `isPublic`, `requiredRoles`
- **imcui/src/services/api.spec.ts** — 1 file, 3 symbols, 3 KB → [`inventory/imcui-src-services-api-spec-ts.md`](inventory/imcui-src-services-api-spec-ts.md) · `jsonResponse`, `json`, `json`
- **imcui/src/services/api.ts** — 1 file, 25 symbols, 17 KB → [`inventory/imcui-src-services-api-ts.md`](inventory/imcui-src-services-api-ts.md) · `ApiError`, `constructor`, `isApiPending`, `serverMessage`, `getErrorMessage`
- **imcui/src/services/archive.spec.ts** — 1 file, 4 symbols, 4 KB → [`inventory/imcui-src-services-archive-spec-ts.md`](inventory/imcui-src-services-archive-spec-ts.md) · `jsonResponse`, `json`, `row`, `captureFetch`
- **imcui/src/services/archive.ts** — 1 file, 11 symbols, 6 KB → [`inventory/imcui-src-services-archive-ts.md`](inventory/imcui-src-services-archive-ts.md) · `ArchiveEntry`, `ArchiveQuery`, `ArchivePage`, `RestoredItem`, `buildArchiveQuery`
- **imcui/src/services/attachment.spec.ts** — 1 file, 5 symbols, 4 KB → [`inventory/imcui-src-services-attachment-spec-ts.md`](inventory/imcui-src-services-attachment-spec-ts.md) · `blobResponse`, `json`, `blob`, `json`, `blob`
- **imcui/src/services/attachment.ts** — 1 file, 8 symbols, 5 KB → [`inventory/imcui-src-services-attachment-ts.md`](inventory/imcui-src-services-attachment-ts.md) · `Attachment`, `getAll`, `getById`, `getAllByItemId`, `create`
- **imcui/src/services/attributes.ts** — 1 file, 4 symbols, 5 KB → [`inventory/imcui-src-services-attributes-ts.md`](inventory/imcui-src-services-attributes-ts.md) · `readAttributeMap`, `blankRows`, `attributeRows`, `attributesJson`
- **imcui/src/services/audit.ts** — 1 file, 11 symbols, 6 KB → [`inventory/imcui-src-services-audit-ts.md`](inventory/imcui-src-services-audit-ts.md) · `AuditEntry`, `AuditQuery`, `AuditPage`, `buildAuditQuery`, `assign`
- **imcui/src/services/constants.ts** — 1 file, 13 symbols, 7 KB → [`inventory/imcui-src-services-constants-ts.md`](inventory/imcui-src-services-constants-ts.md) · `Constants`, `CatalogueEntry`, `codeOf`, `entryOf`, `ConstantsReponse`
- **imcui/src/services/import.spec.ts** — 1 file, 7 symbols, 4 KB → [`inventory/imcui-src-services-import-spec-ts.md`](inventory/imcui-src-services-import-spec-ts.md) · `jsonResponse`, `json`, `captureFetch`, `form`, `correctionsOf`
- **imcui/src/services/import.ts** — 1 file, 38 symbols, 14 KB → [`inventory/imcui-src-services-import-ts.md`](inventory/imcui-src-services-import-ts.md) · `ImportItem`, `ImportCorrection`, `ImportSuggestion`, `ImportGroup`, `ImportSheet`
- **imcui/src/services/items.spec.ts** — 1 file, 4 symbols, 4 KB → [`inventory/imcui-src-services-items-spec-ts.md`](inventory/imcui-src-services-items-spec-ts.md) · `jsonResponse`, `json`, `captureFetch`, `item`
- **imcui/src/services/items.ts** — 1 file, 15 symbols, 7 KB → [`inventory/imcui-src-services-items-ts.md`](inventory/imcui-src-services-items-ts.md) · `Item`, `ItemReponse`, `Attributes`, `FlattenedItem`, `MoveChildrenResult`
- **imcui/src/services/roles.ts** — 1 file, 5 symbols, 5 KB → [`inventory/imcui-src-services-roles-ts.md`](inventory/imcui-src-services-roles-ts.md) · `impersonatableRoles`, `isRole`, `normalizeRoles`, `roleLabel`, `hasAnyRole`
- **imcui/src/services/search.spec.ts** — 1 file, 2 symbols, 3 KB → [`inventory/imcui-src-services-search-spec-ts.md`](inventory/imcui-src-services-search-spec-ts.md) · `node`, `labelOf`
- **imcui/src/services/search.ts** — 1 file, 6 symbols, 5 KB → [`inventory/imcui-src-services-search-ts.md`](inventory/imcui-src-services-search-ts.md) · `MatchedPair`, `normalizeKey`, `attributeMatch`, `filterTree`, `countMatches`
- **imcui/src/services/session.ts** — 1 file, 11 symbols, 6 KB → [`inventory/imcui-src-services-session-ts.md`](inventory/imcui-src-services-session-ts.md) · `SessionUser`, `storage`, `getStoredToken`, `storeToken`, `clearStoredToken`
- **imcui/src/services/users.spec.ts** — 1 file, 4 symbols, 4 KB → [`inventory/imcui-src-services-users-spec-ts.md`](inventory/imcui-src-services-users-spec-ts.md) · `jsonResponse`, `json`, `stubApi`, `bodyOf`
- **imcui/src/services/users.ts** — 1 file, 14 symbols, 7 KB → [`inventory/imcui-src-services-users-ts.md`](inventory/imcui-src-services-users-ts.md) · `ManagedUser`, `CreateUserRequest`, `CreatedUser`, `ImpersonationSession`, `PasswordResetResult`
- **imcui/src/services/utilities.ts** — 1 file, 5 symbols, 7 KB → [`inventory/imcui-src-services-utilities-ts.md`](inventory/imcui-src-services-utilities-ts.md) · `fileToBase64`, `prettyLabel`, `asText`, `formatTimestamp`, `toDateInputValue`
- **imcui/src/stores** — 5 files, 34 symbols, 10 KB → [`inventory/imcui-src-stores.md`](inventory/imcui-src-stores.md) · `jsonResponse`, `json`, `emptyResponse`, `json`, `makeToken`
- **Functions** — 1216 callables, one line each, longest first at the end → [`inventory/FUNCTIONS.md`](inventory/FUNCTIONS.md)

## Cross-module calls (who depends on whom)

- `IMCAPI/Controllers` → `IMCAPI/Services` — 97 calls
- `Testing/UserAdminTests.cs` → `Testing` — 62 calls
- `Testing/ConstantCatalogAuditTests.cs` → `Testing` — 58 calls
- `Testing/SecurityRegressionTests.cs` → `Testing` — 58 calls
- `Testing/AuditTests.cs` → `Testing` — 50 calls
- `IMCAPI/Services/ItemImporter.cs` → `IMCAPI/Services` — 49 calls
- `Testing/ItemImportCsvTests.cs` → `Testing` — 48 calls
- `Testing/ItemHierarchyRaceTests.cs` → `Testing` — 38 calls
- `Testing/ItemImportTests.cs` → `Testing` — 36 calls
- `Testing/AuthMatrixTests.cs` → `Testing` — 32 calls
- `Testing/ItemImportCorrectionTests.cs` → `Testing` — 31 calls
- `Testing/ItemImportWriteTests.cs` → `Testing` — 30 calls
- `Testing/ItemSetTests.cs` → `Testing` — 30 calls
- `IMCAPI/Controllers` → `IMCAPI/DB` — 26 calls
- `Testing/SubcategoryPlacementTests.cs` → `IMCAPI/Services` — 20 calls
- `Testing/AttachmentStorageTests.cs` → `IMCAPI/Services` — 19 calls
- `imcui/src/components/dashboard/UsersPanel.vue` → `imcui/src` — 15 calls
- `imcui/src/services/import.ts` → `imcui/src` — 15 calls
- `Testing/AttachmentTrashTests.cs` → `Testing` — 14 calls
- `Testing/ItemImportDepthTests.cs` → `Testing` — 14 calls
- `Testing/ItemImportPlacementTests.cs` → `Testing` — 14 calls
- `imcui/src/pages` → `imcui/src` — 14 calls
- `imcui/src/services/users.ts` → `imcui/src` — 14 calls
- `Testing/ItemArchiveTests.cs` → `Testing` — 12 calls
- `imcui/src/stores` → `imcui/src` — 12 calls
- `IMCAPI/Startup` → `IMCAPI/DB` — 10 calls
- `Testing/ArchiveRetentionTests.cs` → `Testing` — 10 calls
- `Testing/ItemHierarchyHardeningTests.cs` → `Testing` — 10 calls
- `imcui/src/composables` → `imcui/src` — 10 calls
- `Testing/OrganizationAuditTests.cs` → `IMCAPI/Services` — 9 calls
- `Testing/OrganizationIsolationTests.cs` → `Testing` — 9 calls
- `IMCAPI/Startup` → `IMCAPI/Services` — 8 calls
- `Testing/ArchiveRetentionTests.cs` → `IMCAPI/Services` — 8 calls
- `Testing/AttachmentTrashTests.cs` → `IMCAPI/Services` — 8 calls
- `Testing/AuthTests.cs` → `Testing` — 8 calls
- `Testing/ConstantCatalogTests.cs` → `Testing` — 8 calls
- `Testing/StartupInvariantsTests.cs` → `Testing` — 8 calls
- `imcui/src/components/dashboard/ImportPanel.vue` → `imcui/src` — 7 calls
- `imcui/src/services/attachment.ts` → `imcui/src` — 7 calls
- `imcui/src/services/items.ts` → `imcui/src` — 7 calls

## Coverage & caveats

- 5122 in-project call edges of 34264 call sites; the rest are framework/dynamic.
- Purposes come from doc comments only; blank means none (comment-free repo = all blank). Absence of a symbol is not proof it does not exist (dynamic dispatch, generated code and unsupported languages are not indexed).
- analyzer warning: error: js: analyzer exited 1: node:internal/modules/cjs/loader:1433
  throw err;
  ^

Error: Cannot find module '@babel/parser'
Require stack:
- /home/lilith/.hermes/skills/software-development/code-inventory/analyzers/js/analyze.js
    at Function._resolveFilename (node:internal/modules/cjs/loader:1430:15)
    at defaultResolve

## Regenerate

```bash
python3 <skill>/scripts/inventory.py sync --root . --lang py   # or cs / js
python3 <skill>/scripts/ai_inventory.py --root .
```
