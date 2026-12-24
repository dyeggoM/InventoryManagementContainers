# AI Inventory — InventoryManagementContainers / Testing/ApiTestBase.cs

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **28 symbols** across **1 file** (28 C#, 0 Python, 0 JS/TS/Vue) · **563 resolved** in-project call edges, 122 unresolved (framework or dynamic). Analyzer states: {'ok': 28}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## Symbols by file

### `Testing/ApiTestBase.cs` — 184 lines, 28 symbols

- `L13` **type** `ApiTestBase` — fields: `Factory:ApiFactory, Client:HttpClient, SignsInAtStartup:bool, FreshApiPerTest:bool`
- `L33` **method** `ApiTestBase.CreateFactory`() → ApiFactory · ← 2
- `L35` **method** `ApiTestBase.PersonaScope`() → IServiceScope · ← 119
- `L42` **method** `ApiTestBase.StartApi`() → Task · → 4 (ApiTestBase.Authenticate, ApiTestBase.CreateFactory) · ← 6
- `L49` **method** `ApiTestBase.StopApi`() → void · ← 6
- `L57` **method** `ApiTestBase.StartFixture`() → Task · → 2 (ApiTestBase.StartApi)
- `L63` **method** `ApiTestBase.StopFixture`() → void · → 2 (ApiTestBase.StopApi)
- `L69` **method** `ApiTestBase.StartTestApi`() → Task · → 2 (ApiTestBase.StartApi)
- `L75` **method** `ApiTestBase.StopTestApi`() → void · → 2 (ApiTestBase.StopApi)
- `L81` **method** `ApiTestBase.Authenticate`(HttpClient client, string email, string password = "AuthTest!Secure123") → Task · ← 26
- `L91` **method** `ApiTestBase.LoginAs`(string email, string password = "AuthTest!Secure123") → Task<HttpClient> · → 2 (ApiTestBase.Authenticate) · ← 22
- `L98` **method** `ApiTestBase.LoginAsSuperadmin`() → Task<HttpClient> · → 2 (ApiTestBase.LoginAs) · ← 55
- `L100` **method** `ApiTestBase.CreateAccountAndLogin`(string email, string role, string password = "AuthTest!Secure123") → Task<HttpClient> · → 4 (ApiTestBase.LoginAs, ApiTestBase.PersonaScope) · ← 20
- `L115` **method** `ApiTestBase.CreateItem`(HttpClient client, string label, int? parentId = null) → Task<int> · ← 18
- `L126` **method** `ApiTestBase.CreateItem`(string label, int? parentId = null) → Task<int> · → 2 (ApiTestBase.CreateItem) · ← 78
- `L128` **method** `ApiTestBase.CountItems`() → Task<int> · → 2 (ApiTestBase.PersonaScope) · ← 22
- `L135` **method** `ApiTestBase.FixturePath`(string name) → string · ← 11
- `L138` **method** `ApiTestBase.PostFixture`(string route, string fixture, string contentType) → Task<HttpResponseMessage> · → 2 (ApiTestBase.FixturePath) · ← 6
- `L148` **method** `ApiTestBase.Preview`(string fixture, string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet") → Task<JsonElement> · → 2 (ApiTestBase.PostFixture) · ← 48
- `L155` **method** `ApiTestBase.PostImport`(string fixture, string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", bool? includeYellow = true, IEnumerable<string>? skipCodes = null) → Task<HttpResponseMessage> · → 2 (ApiTestBase.FixturePath) · ← 8
- `L168` **method** `ApiTestBase.Import`(string fixture, string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", bool includeYellow = true, string[]? skipCodes = null) → Task<JsonElement> · → 2 (ApiTestBase.PostImport) · ← 26
- `L176` **method** `ApiTestBase.Items`(JsonElement preview) → IEnumerable<JsonElement> · ← 48
- `L179` **method** `ApiTestBase.ItemsOfSheet`(JsonElement sheet) → IEnumerable<JsonElement> · ← 2
- `L183` **method** `ApiTestBase.Label`(JsonElement item) → string? · ← 40

## Call graph (resolved, in-project)

- `ApiTestBase.StartApi()` (Testing/ApiTestBase.cs:42) → ApiTestBase.CreateFactory()`(L44)`, ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L46)`
- `ApiTestBase.StartFixture()` (Testing/ApiTestBase.cs:57) → ApiTestBase.StartApi()`(L60)`
- `ApiTestBase.StopFixture()` (Testing/ApiTestBase.cs:63) → ApiTestBase.StopApi()`(L66)`
- `ApiTestBase.StartTestApi()` (Testing/ApiTestBase.cs:69) → ApiTestBase.StartApi()`(L72)`
- `ApiTestBase.StopTestApi()` (Testing/ApiTestBase.cs:75) → ApiTestBase.StopApi()`(L78)`
- `ApiTestBase.LoginAs(string email, string password)` (Testing/ApiTestBase.cs:91) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L94)`
- `ApiTestBase.LoginAsSuperadmin()` (Testing/ApiTestBase.cs:98) → ApiTestBase.LoginAs(string email, string password)`(L98)`
- `ApiTestBase.CreateAccountAndLogin(string email, string role, string password)` (Testing/ApiTestBase.cs:100) → ApiTestBase.PersonaScope()`(L102)`, ApiTestBase.LoginAs(string email, string password)`(L112)`
- `ApiTestBase.CreateItem(string label, int? parentId)` (Testing/ApiTestBase.cs:126) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L126)`
- `ApiTestBase.CountItems()` (Testing/ApiTestBase.cs:128) → ApiTestBase.PersonaScope()`(L130)`
- `ApiTestBase.PostFixture(string route, string fixture, string contentType)` (Testing/ApiTestBase.cs:138) → ApiTestBase.FixturePath(string name)`(L141)`
- `ApiTestBase.Preview(string fixture, string contentType)` (Testing/ApiTestBase.cs:148) → ApiTestBase.PostFixture(string route, string fixture, string contentType)`(L150)`
- `ApiTestBase.PostImport(string fixture, string contentType, bool? includeYellow, IEnumerable<string>? skipCodes)` (Testing/ApiTestBase.cs:155) → ApiTestBase.FixturePath(string name)`(L159)`
- `ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)` (Testing/ApiTestBase.cs:168) → ApiTestBase.PostImport(string fixture, string contentType, bool? includeYellow, IEnumerable<string>? skipCodes)`(L171)`
- `ApiTests.GetConstants_ReturnsTheSeededCatalogueWithDataTypes()` (Testing/ApiTests.cs:250) → ApiTestBase.LoginAsSuperadmin()`(L253)`
- `ApiTests.GetItems_SurvivesAThreeNodeCycleThatReachedTheDatabase()` (Testing/ApiTests.cs:576) → ApiTestBase.PersonaScope()`(L583)`
- `ArchiveRetentionTests.Purge_RemovesOnlyTheRowsOlderThanTheCutoff_AndIsAudited()` (Testing/ArchiveRetentionTests.cs:40) → ApiTestBase.PersonaScope()`(L51)`
- `ArchiveRetentionTests.Purge_WithNoQueryValueUsesTheOneMonthDefault()` (Testing/ArchiveRetentionTests.cs:63) → ApiTestBase.PersonaScope()`(L73)`
- `ArchiveRetentionTests.TheSweeperPurgesWhatTheEndpointWould()` (Testing/ArchiveRetentionTests.cs:87) → ApiTestBase.PersonaScope()`(L96)`
- `ArchiveRetentionTests.Purge_IsSuperadminOnly()` (Testing/ArchiveRetentionTests.cs:128) → ApiTestBase.LoginAs(string email, string password)`(L136)`
- `ArchiveRetentionTests.AddArchiveRow(string label, DateTime deletedAtUtc)` (Testing/ArchiveRetentionTests.cs:150) → ApiTestBase.PersonaScope()`(L152)`
- `AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()` (Testing/AttachmentTrashTests.cs:18) → ApiTestBase.CreateItem(string label, int? parentId)`(L21)`, ApiTestBase.PersonaScope()`(L32)`
- `AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack()` (Testing/AttachmentTrashTests.cs:48) → ApiTestBase.CreateItem(string label, int? parentId)`(L51)`
- `AttachmentTrashTests.Purge_DestroysTheFilesTheLedgerWasHolding()` (Testing/AttachmentTrashTests.cs:88) → ApiTestBase.CreateItem(string label, int? parentId)`(L91)`, ApiTestBase.PersonaScope()`(L97)`
- `AttachmentTrashTests.Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost()` (Testing/AttachmentTrashTests.cs:116) → ApiTestBase.CreateItem(string label, int? parentId)`(L119)`
- `AuditTests.Interceptor_RecordsBeforeAndAfterOnUpdate()` (Testing/AuditTests.cs:23) → ApiTestBase.PersonaScope()`(L26)`
- `AuditTests.Interceptor_RecordsDeletedEntityBeforeValues()` (Testing/AuditTests.cs:49) → ApiTestBase.PersonaScope()`(L52)`
- `AuditTests.Interceptor_RedactsPasswordSecurityStampAndRefreshTokenHash()` (Testing/AuditTests.cs:68) → ApiTestBase.PersonaScope()`(L71)`
- `AuditTests.HttpActorAndRequestMetadataPopulateAuditAndCreatedFields()` (Testing/AuditTests.cs:104) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L108)`, ApiTestBase.PersonaScope()`(L109)`
- `AuditTests.AuditEndpoint_AdminIsForbiddenAndSuperadminCanRead()` (Testing/AuditTests.cs:138) → ApiTestBase.PersonaScope()`(L141)`, ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L152)`
- `AuditTests.HttpUpdateAuditShowsDifferentPreviousAndCurrentFieldValues()` (Testing/AuditTests.cs:160) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L164)`
- `AuditTests.ArchivedItemDeletionCanBeFoundByDeleteAction()` (Testing/AuditTests.cs:195) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L199)`
- `AuditTests.ClientCannotWriteIdOrAuditMetadataOnCreateOrUpdate()` (Testing/AuditTests.cs:214) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L218)`, ApiTestBase.PersonaScope()`(L230)`
- `AuditTests.AuditEndpoint_FiltersAndPaginates()` (Testing/AuditTests.cs:261) → ApiTestBase.PersonaScope()`(L265)`, ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L283)`
- `AuditTests.AuditEndpoint_InvalidDateRangeReturnsProblemDetails()` (Testing/AuditTests.cs:295) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L299)`
- `AuditTests.LoginFailureAndLogoutWriteExplicitAuditRows()` (Testing/AuditTests.cs:317) → ApiTestBase.PersonaScope()`(L327)`
- `AuditTests.RefreshingAnAlreadyRotatedTokenWritesRefreshReuseAudit()` (Testing/AuditTests.cs:335) → ApiTestBase.PersonaScope()`(L350)`
- `AuthMatrixTests.StartApi()` (Testing/AuthMatrixTests.cs:22) → ApiTestBase.StartApi()`(L24)`, ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L25)`, ApiTestBase.LoginAsSuperadmin()`(L28)`
- `AuthMatrixTests.StopApi()` (Testing/AuthMatrixTests.cs:31) → ApiTestBase.StopApi()`(L37)`
- `AuthMatrixTests.Refresh_TakesItsDatesFromTheServer_NotFromTheBody()` (Testing/AuthMatrixTests.cs:217) → ApiTestBase.PersonaScope()`(L237)`
- `AuthMatrixTests.Login_ForAnAccountWithNoRole_CanStillNotReadBusinessData()` (Testing/AuthMatrixTests.cs:260) → ApiTestBase.PersonaScope()`(L263)`
- `AuthTests.Refresh_RotatesCookieAndPersistsOnlyTokenHashes()` (Testing/AuthTests.cs:35) → ApiTestBase.PersonaScope()`(L48)`
- `AuthTests.AdminRoute_WithOperatorToken_ReturnsForbidden()` (Testing/AuthTests.cs:87) → ApiTestBase.PersonaScope()`(L90)`
- `AuthTests.StartupInvariant_RejectsMoreThanOneSuperadmin()` (Testing/AuthTests.cs:134) → ApiTestBase.PersonaScope()`(L137)`
- `ConstantCatalogAuditTests.BrandAttributeId()` (Testing/ConstantCatalogAuditTests.cs:17) → ApiTestBase.PersonaScope()`(L19)`
- `ConstantCatalogAuditTests.Import_MarksAnUnknownBrandRed_AndWritesNothing()` (Testing/ConstantCatalogAuditTests.cs:25) → ApiTestBase.Preview(string fixture, string contentType)`(L28)`, ApiTestBase.Items(JsonElement preview)`(L30)`, ApiTestBase.Label(JsonElement item)`(L30)`, ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L41)`
- `ConstantCatalogAuditTests.ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten()` (Testing/ConstantCatalogAuditTests.cs:63) → ApiTestBase.Preview(string fixture, string contentType)`(L66)`, ApiTestBase.Items(JsonElement preview)`(L67)`, ApiTestBase.FixturePath(string name)`(L77)`, ApiTestBase.Label(JsonElement item)`(L84)`, ApiTestBase.CountItems()`(L92)`
- `ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator()` (Testing/ConstantCatalogAuditTests.cs:113) → ApiTestBase.Preview(string fixture, string contentType)`(L123)`, ApiTestBase.Items(JsonElement preview)`(L124)`, ApiTestBase.Label(JsonElement item)`(L124)`, ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L133)`, ApiTestBase.PersonaScope()`(L136)`
- `ConstantCatalogAuditTests.TwoSimultaneousConstantCreates_NameTheSameCodeOnce()` (Testing/ConstantCatalogAuditTests.cs:150) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L158)`
- `ConstantCatalogAuditTests.DeletingAConstantInUse_IsRefusedUntilTheItemsLetItGo()` (Testing/ConstantCatalogAuditTests.cs:269) → ApiTestBase.PersonaScope()`(L272)`
- `ConstantCatalogAuditTests.Activate_RefusesAnArchiveWithUnknownAttributes_AndKeepsItArchived()` (Testing/ConstantCatalogAuditTests.cs:365) → ApiTestBase.PersonaScope()`(L378)`, ApiTestBase.CountItems()`(L386)`
- `ConstantCatalogTests.BrandAttributeId()` (Testing/ConstantCatalogTests.cs:22) → ApiTestBase.PersonaScope()`(L24)`
- `ConstantCatalogTests.AnUnknownCodeIsRefusedAndTheItemDoesNotChange()` (Testing/ConstantCatalogTests.cs:60) → ApiTestBase.CountItems()`(L63)`, ApiTestBase.CreateItem(string label, int? parentId)`(L75)`
- `ItemArchiveTests.Delete_ArchivesItemAndAttachmentsAndRemovesItFromReads()` (Testing/ItemArchiveTests.cs:17) → ApiTestBase.CreateItem(string label, int? parentId)`(L20)`, ApiTestBase.PersonaScope()`(L23)`
- `ItemArchiveTests.Activate_RestoresMostRecentArchiveAndRecordsRestoreAudit()` (Testing/ItemArchiveTests.cs:62) → ApiTestBase.CreateItem(string label, int? parentId)`(L65)`, ApiTestBase.PersonaScope()`(L81)`
- `ItemArchiveTests.Activate_WhenArchivedParentNoLongerExists_RestoresAsRoot()` (Testing/ItemArchiveTests.cs:98) → ApiTestBase.CreateItem(string label, int? parentId)`(L101)`, ApiTestBase.PersonaScope()`(L104)`
- `ItemArchiveTests.ItemsMaxDepthEnvironmentVariableOverridesTheDefault()` (Testing/ItemArchiveTests.cs:119) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L128)`
- `ItemHierarchyHardeningTests.Activate_UnderAnAlreadyLoopingParent_IsRefusedWithTheSameMessageAsPostAndPut()` (Testing/ItemHierarchyHardeningTests.cs:19) → ApiTestBase.CreateItem(string label, int? parentId)`(L22)`, ApiTestBase.PersonaScope()`(L26)`
- `ItemHierarchyHardeningTests.Delete_WithAChildOfAnotherOrganization_AnswersConflictAndSaysHowMany()` (Testing/ItemHierarchyHardeningTests.cs:47) → ApiTestBase.CreateItem(string label, int? parentId)`(L50)`, ApiTestBase.PersonaScope()`(L69)`
- `ItemHierarchyRaceTests.ConcurrentCreateAndMoveNeverExceedDepthFour()` (Testing/ItemHierarchyRaceTests.cs:22) → ApiTestBase.CreateItem(string label, int? parentId)`(L27)`, ApiTestBase.PersonaScope()`(L35)`
- `ItemHierarchyRaceTests.ConcurrentDeleteAndAttachNeverReturnsServerErrorOrHalfArchives()` (Testing/ItemHierarchyRaceTests.cs:58) → ApiTestBase.CreateItem(string label, int? parentId)`(L63)`, ApiTestBase.PersonaScope()`(L70)`
- `ItemHierarchyRaceTests.DeleteWithExistingChildStillReturnsConflictAndDoesNotTouchFilesOrArchive()` (Testing/ItemHierarchyRaceTests.cs:111) → ApiTestBase.CreateItem(string label, int? parentId)`(L114)`, ApiTestBase.PersonaScope()`(L117)`
- `ItemHierarchyRaceTests.AnExternalWriterHoldingTheLockDoesNotTurnDetachOrActivateIntoAServerError()` (Testing/ItemHierarchyRaceTests.cs:146) → ApiTestBase.CreateItem(string label, int? parentId)`(L149)`
- `ItemHierarchyRaceTests.AnExternalWriterHoldingTheLockForTenSecondsIsWaitedOutNotRefused()` (Testing/ItemHierarchyRaceTests.cs:189) → ApiTestBase.CreateItem(string label, int? parentId)`(L192)`
- `ItemHierarchyRaceTests.AnExternalWriterHoldingTheLockForFortySecondsFailsHonestlyWithoutAPartialWrite()` (Testing/ItemHierarchyRaceTests.cs:232) → ApiTestBase.CreateItem(string label, int? parentId)`(L235)`, ApiTestBase.PersonaScope()`(L253)`
- `ItemHierarchyRaceTests.ThirtyConcurrentMovesAllSucceedWithoutAServerError()` (Testing/ItemHierarchyRaceTests.cs:266) → ApiTestBase.CreateItem(string label, int? parentId)`(L269)`, ApiTestBase.PersonaScope()`(L283)`
- `ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)` (Testing/ItemImportCorrectionTests.cs:17) → ApiTestBase.FixturePath(string name)`(L20)`
- `ItemImportCorrectionTests.RawAndHeaders_AreSourceSpecificAndGreenHasNoRaw()` (Testing/ItemImportCorrectionTests.cs:34) → ApiTestBase.Items(JsonElement preview)`(L38)`
- `ItemImportCorrectionTests.CorrectedDescription_RejudgesAndImportsIntoCorrectGroup()` (Testing/ItemImportCorrectionTests.cs:46) → ApiTestBase.Items(JsonElement preview)`(L50)`, ApiTestBase.Label(JsonElement item)`(L56)`
- `ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest()` (Testing/ItemImportCorrectionTests.cs:106) → ApiTestBase.Items(JsonElement preview)`(L111)`, ApiTestBase.Label(JsonElement item)`(L121)`
- `ItemImportCorrectionTests.SourceQualifiedCorrection_OnlyChangesItsSheet()` (Testing/ItemImportCorrectionTests.cs:137) → ApiTestBase.Items(JsonElement preview)`(L144)`, ApiTestBase.Label(JsonElement item)`(L147)`
- `ItemImportCorrectionTests.DuplicateCode_OnlyFreeCorrectionClearsRed()` (Testing/ItemImportCorrectionTests.cs:211) → ApiTestBase.Items(JsonElement preview)`(L215)`
- `ItemImportCorrectionTests.ExtraAttribute_MergesWithFileAttributesOnImport()` (Testing/ItemImportCorrectionTests.cs:255) → ApiTestBase.Items(JsonElement preview)`(L259)`, ApiTestBase.Label(JsonElement item)`(L261)`
- `ItemImportCorrectionTests.AttributeDescription_RepairsMissingDescription()` (Testing/ItemImportCorrectionTests.cs:280) → ApiTestBase.Items(JsonElement preview)`(L284)`, ApiTestBase.Label(JsonElement item)`(L290)`
- `ItemImportCorrectionTests.NullKeepsAndEmptyRemovesFileAttribute(string? replacement, bool retained)` (Testing/ItemImportCorrectionTests.cs:299) → ApiTestBase.Items(JsonElement preview)`(L304)`, ApiTestBase.Label(JsonElement item)`(L314)`
- `ItemImportCorrectionTests.ConflictingAttributeCode_ReportsIssueAndStoresExplicitCode()` (Testing/ItemImportCorrectionTests.cs:320) → ApiTestBase.Items(JsonElement preview)`(L324)`, ApiTestBase.Label(JsonElement item)`(L331)`
- `ItemImportCsvTests.Preview_JudgesTheCsvRowsExactlyLikeTheEquivalentWorkbook()` (Testing/ItemImportCsvTests.cs:12) → ApiTestBase.Preview(string fixture, string contentType)`(L15)`, ApiTestBase.Items(JsonElement preview)`(L16)`, ApiTestBase.Label(JsonElement item)`(L17)`
- `ItemImportCsvTests.Preview_SummarisesTheCsvTheSameWayAsTheWorkbookSheetItMirrors()` (Testing/ItemImportCsvTests.cs:29) → ApiTestBase.Preview(string fixture, string contentType)`(L32)`
- `ItemImportCsvTests.Preview_ReportsTheSubcategoryCorrection_AndTheSectionTitle()` (Testing/ItemImportCsvTests.cs:49) → ApiTestBase.Preview(string fixture, string contentType)`(L52)`
- `ItemImportCsvTests.Preview_ReadsAQuotedSemicolonAndCommaAsOneField()` (Testing/ItemImportCsvTests.cs:69) → ApiTestBase.Preview(string fixture, string contentType)`(L72)`, ApiTestBase.Items(JsonElement preview)`(L73)`, ApiTestBase.Label(JsonElement item)`(L73)`
- `ItemImportCsvTests.Preview_KeepsAMultilineQuotedFieldInOneRow()` (Testing/ItemImportCsvTests.cs:85) → ApiTestBase.Preview(string fixture, string contentType)`(L88)`, ApiTestBase.Items(JsonElement preview)`(L89)`, ApiTestBase.Label(JsonElement item)`(L89)`
- `ItemImportCsvTests.Preview_PlacesACsvByItsSubcategory_NotByItsFileName()` (Testing/ItemImportCsvTests.cs:99) → ApiTestBase.Preview(string fixture, string contentType)`(L102)`
- `ItemImportCsvTests.Preview_ReadsACommaExportWithItsHeaderOnTheFirstRow()` (Testing/ItemImportCsvTests.cs:114) → ApiTestBase.Preview(string fixture, string contentType)`(L117)`, ApiTestBase.ItemsOfSheet(JsonElement sheet)`(L119)`, ApiTestBase.Label(JsonElement item)`(L125)`
- `ItemImportCsvTests.Preview_RefusesACsvThatOnlyHasAHeader()` (Testing/ItemImportCsvTests.cs:132) → ApiTestBase.PostFixture(string route, string fixture, string contentType)`(L135)`
- `ItemImportCsvTests.Preview_RefusesAnEmptyCsv()` (Testing/ItemImportCsvTests.cs:142) → ApiTestBase.PostFixture(string route, string fixture, string contentType)`(L145)`
- `ItemImportCsvWriteTests.Import_BuildsTheTreeTheCsvDescribes()` (Testing/ItemImportCsvTests.cs:158) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L161)`
- `ItemImportCsvWriteTests.Import_RefusesACsvWithNoDataRows_AndWritesNothing()` (Testing/ItemImportCsvTests.cs:189) → ApiTestBase.PostImport(string fixture, string contentType, bool? includeYellow, IEnumerable<string>? skipCodes)`(L192)`, ApiTestBase.CountItems()`(L195)`
- `ItemImportDepthTests.PreviewRejectsEveryRowThatWouldLandPastTheBoundAndSaysWhy()` (Testing/ItemImportDepthTests.cs:16) → ApiTestBase.Preview(string fixture, string contentType)`(L19)`, ApiTestBase.Items(JsonElement preview)`(L20)`
- `ItemImportDepthTests.ImportWritesNothingWhenEveryRowWouldLandPastTheBound()` (Testing/ItemImportDepthTests.cs:39) → ApiTestBase.Preview(string fixture, string contentType)`(L42)`, ApiTestBase.Items(JsonElement preview)`(L43)`, ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L45)`, ApiTestBase.CountItems()`(L55)`
- `ItemImportDepthBoundTests.OneLevelOfRoomIsEnoughForTheSameFileToImport()` (Testing/ItemImportDepthTests.cs:67) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L70)`
- `ItemImportPlacementTests.Preview_PlacesEveryRowUnderTheCategoryThatOwnsItsSubcategory()` (Testing/ItemImportPlacementTests.cs:21) → ApiTestBase.Preview(string fixture, string contentType)`(L25)`
- `ItemImportPlacementTests.Preview_OnlyCallsAPlacementGreenWhenTheConfigurationNamedIt()` (Testing/ItemImportPlacementTests.cs:47) → ApiTestBase.Preview(string fixture, string contentType)`(L51)`
- `ItemImportPlacementTests.AnAccentedSubcategoryFindsTheConfigurationEntryThatHasNoAccent()` (Testing/ItemImportPlacementTests.cs:83) → ApiTestBase.Preview(string fixture, string contentType)`(L87)`
- `ItemImportPlacementTests.Preview_PlacesYellowSimilarityProposalsUnderConfiguredNames()` (Testing/ItemImportPlacementTests.cs:101) → ApiTestBase.Preview(string fixture, string contentType)`(L105)`
- `ItemImportPlacementTests.Import_WritesProposedYellowRowsUnderTheirConfiguredGroups()` (Testing/ItemImportPlacementTests.cs:160) → ApiTestBase.PostImport(string fixture, string contentType, bool? includeYellow, IEnumerable<string>? skipCodes)`(L164)`
- `ItemImportPlacementTests.Import_WritesTheConfigurationTree_NotTheSheetNames()` (Testing/ItemImportPlacementTests.cs:189) → ApiTestBase.PostImport(string fixture, string contentType, bool? includeYellow, IEnumerable<string>? skipCodes)`(L193)`, ApiTestBase.PersonaScope()`(L196)`
- `ItemImportTests.Preview_SortsEveryRowIntoGreenYellowOrRed()` (Testing/ItemImportTests.cs:10) → ApiTestBase.Preview(string fixture, string contentType)`(L13)`
- `ItemImportTests.Preview_ExplainsEveryYellowRow()` (Testing/ItemImportTests.cs:29) → ApiTestBase.Preview(string fixture, string contentType)`(L32)`, ApiTestBase.Items(JsonElement preview)`(L33)`, ApiTestBase.Label(JsonElement item)`(L35)`
- `ItemImportTests.Preview_MarksBothRowsOfARepeatedCode_Red()` (Testing/ItemImportTests.cs:56) → ApiTestBase.Preview(string fixture, string contentType)`(L59)`, ApiTestBase.Items(JsonElement preview)`(L60)`
- `ItemImportTests.Preview_ReportsTheSubcategoryCorrections()` (Testing/ItemImportTests.cs:69) → ApiTestBase.Preview(string fixture, string contentType)`(L72)`
- `ItemImportTests.Preview_SkipsSectionTitlesInsteadOfCallingThemRecords()` (Testing/ItemImportTests.cs:80) → ApiTestBase.Preview(string fixture, string contentType)`(L83)`
- `ItemImportTests.Preview_ReadsASheetWhoseHeaderIsTheFirstRow_AndRefusesOneWithoutHeader()` (Testing/ItemImportTests.cs:93) → ApiTestBase.Preview(string fixture, string contentType)`(L96)`, ApiTestBase.Items(JsonElement preview)`(L97)`, ApiTestBase.Label(JsonElement item)`(L97)`
- `ItemImportTests.Preview_WritesNothing()` (Testing/ItemImportTests.cs:107) → ApiTestBase.Preview(string fixture, string contentType)`(L111)`
- `ItemImportTests.Preview_RefusesACredentialWithoutTheAdminRole()` (Testing/ItemImportTests.cs:125) → ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L128)`, ApiTestBase.FixturePath(string name)`(L131)`
- `ItemImportWriteTests.Import_BuildsTheTreeTheFileDescribes()` (Testing/ItemImportWriteTests.cs:16) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L19)`
- `ItemImportWriteTests.Import_KeepsTheCodeAndTheBrandInTheAttributes()` (Testing/ItemImportWriteTests.cs:50) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L53)`, ApiTestBase.PersonaScope()`(L55)`
- `ItemImportWriteTests.Import_NeverWritesARedRow()` (Testing/ItemImportWriteTests.cs:68) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L71)`, ApiTestBase.PersonaScope()`(L73)`
- `ItemImportWriteTests.Import_CanLeaveTheYellowRowsOut()` (Testing/ItemImportWriteTests.cs:86) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L89)`
- `ItemImportWriteTests.Import_HonoursTheCodesTheUserDeselected()` (Testing/ItemImportWriteTests.cs:98) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L101)`
- `ItemImportWriteTests.Import_Twice_CreatesNothingTheSecondTime()` (Testing/ItemImportWriteTests.cs:107) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L110)`, ApiTestBase.CountItems()`(L111)`
- `ItemImportWriteTests.Import_LeavesOneAuditRowWithTheCounts()` (Testing/ItemImportWriteTests.cs:125) → ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(L128)`, ApiTestBase.PersonaScope()`(L130)`
- `ItemImportWriteTests.Import_RequiresAnAdmin()` (Testing/ItemImportWriteTests.cs:141) → ApiTestBase.FixturePath(string name)`(L146)`
- `ItemPayloadDepthTests.SeedChain()` (Testing/ItemPayloadDepthTests.cs:18) → ApiTestBase.PersonaScope()`(L20)`
- `ItemPayloadDepthLimitTests.SeedChain()` (Testing/ItemPayloadDepthTests.cs:66) → ApiTestBase.PersonaScope()`(L68)`
- `ItemSetTests.ConcurrentCrossMovesCannotCreateCycle()` (Testing/ItemSetTests.cs:69) → ApiTestBase.CreateItem(string label, int? parentId)`(L74)`
- `ItemSetTests.ConcurrentPutAndMoveCannotCreateCycle()` (Testing/ItemSetTests.cs:88) → ApiTestBase.CreateItem(string label, int? parentId)`(L93)`
- `ItemSetTests.ReparentResponseNamesOldParentAndRoot()` (Testing/ItemSetTests.cs:109) → ApiTestBase.CreateItem(string label, int? parentId)`(L112)`
- `ItemSetTests.ExistingParentLoopIsReportedAsCorruptInsteadOfBlamingNewChild()` (Testing/ItemSetTests.cs:129) → ApiTestBase.CreateItem(string label, int? parentId)`(L132)`
- `ItemSetTests.MoveThreeAndDetachOne_ReadsBackTreeAndKeepsAllPieces()` (Testing/ItemSetTests.cs:149) → ApiTestBase.CreateItem(string label, int? parentId)`(L153)`
- `ItemSetTests.CycleRefusesWholeBatchWithoutMovingAnyRow()` (Testing/ItemSetTests.cs:184) → ApiTestBase.CreateItem(string label, int? parentId)`(L187)`
- `ItemSetTests.ForeignChildRefusesWholeBatchAndNamesTheId()` (Testing/ItemSetTests.cs:200) → ApiTestBase.CreateItem(string label, int? parentId)`(L204)`
- `ItemSetTests.SelfMissingAndDuplicateIdsRefuseWholeBatch()` (Testing/ItemSetTests.cs:223) → ApiTestBase.CreateItem(string label, int? parentId)`(L227)`
- `ItemSetTests.MoveRefusesToExceedConfiguredHierarchyDepth()` (Testing/ItemSetTests.cs:237) → ApiTestBase.CreateItem(string label, int? parentId)`(L240)`
- `ItemSetTests.InactiveDescendantsDoNotInflateMoveHeight()` (Testing/ItemSetTests.cs:252) → ApiTestBase.CreateItem(string label, int? parentId)`(L255)`
- `ItemSetTests.DetachWrongParentReturnsNotFoundAndDoesNotChangePiece()` (Testing/ItemSetTests.cs:271) → ApiTestBase.CreateItem(string label, int? parentId)`(L275)`
- `ItemSetTests.ForeignParentIsNotFoundForBothRoutes()` (Testing/ItemSetTests.cs:282) → ApiTestBase.CreateItem(string label, int? parentId)`(L285)`
- `ItemSetTests.LectorCannotAttachOrDetach()` (Testing/ItemSetTests.cs:302) → ApiTestBase.CreateItem(string label, int? parentId)`(L306)`, ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L307)`
- `ItemSetTests.MoveAndDetachStampTheActorWithoutChangingInventoryFields()` (Testing/ItemSetTests.cs:314) → ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L326)`
- `OrganizationAuditTests.ItemPut_WithAttachment_IsRefusedBeforeWritingAnyFileOrRow()` (Testing/OrganizationAuditTests.cs:23) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L26)`
- `OrganizationAuditTests.CrossOrganizationPut_AnswersNotFoundForConstantsAttachmentsAndItems()` (Testing/OrganizationAuditTests.cs:73) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L76)`
- `OrganizationAuditTests.AttachmentPut_RejectsForeignAndMissingItem_WithoutChangingTheRow()` (Testing/OrganizationAuditTests.cs:192) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L195)`
- `OrganizationAuditTests.AuditGuardThrow_LeavesNoOpenTransaction()` (Testing/OrganizationAuditTests.cs:279) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L282)`
- `OrganizationImportTests.ImportAndPreview_UseOnlyTargetTenant_AuditBoth_AndOverrideDoesNotLeak()` (Testing/OrganizationImportTests.cs:109) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L138)`
- `OrganizationImportTests.Validation_MissingUnknownInactive_AndNonAdmin()` (Testing/OrganizationImportTests.cs:145) → ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L166)`
- `OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation()` (Testing/OrganizationImportTests.cs:201) → ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L204)`, ApiTestBase.LoginAsSuperadmin()`(L224)`
- `OrganizationIsolationTests.HttpCreatedItem_IsInvisibleToAnotherOrganizationsRepository()` (Testing/OrganizationIsolationTests.cs:35) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L38)`
- `OrganizationIsolationTests.Tree_Detail_Create_AndSwitch_DoNotCrossOrganizations()` (Testing/OrganizationIsolationTests.cs:56) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L66)`, ApiTestBase.LoginAsSuperadmin()`(L67)`
- `OrganizationIsolationTests.Archive_Restore_Attachment_AndConstants_DoNotCrossOrganizations()` (Testing/OrganizationIsolationTests.cs:86) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L89)`
- `OrganizationIsolationTests.CycleGuard_AndDeletePath_IgnoreFiltersButNotTenant()` (Testing/OrganizationIsolationTests.cs:106) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L109)`
- `OrganizationIsolationTests.Switch_RotatesRefresh_KeepsOldToken_AndBorrowedTokenCannotSwitch()` (Testing/OrganizationIsolationTests.cs:123) → ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L126)`, ApiTestBase.LoginAsSuperadmin()`(L127)`
- `RateLimitTests.BusinessRoutes_AreOutsideTheLoginWindow()` (Testing/RateLimitTests.cs:36) → ApiTestBase.Authenticate(HttpClient client, string email, string password)`(L39)`
- `SecurityRegressionTests.Upload_ToAMissingRecord_IsRefusedBeforeAnythingIsWrittenToDisk()` (Testing/SecurityRegressionTests.cs:25) → ApiTestBase.LoginAsSuperadmin()`(L28)`
- `SecurityRegressionTests.Upload_DoesNotKeepAClientSuppliedHostileExtension()` (Testing/SecurityRegressionTests.cs:46) → ApiTestBase.LoginAsSuperadmin()`(L49)`, ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L50)`
- `SecurityRegressionTests.Logs_RejectsASegmentThatIsNotADate()` (Testing/SecurityRegressionTests.cs:70) → ApiTestBase.LoginAsSuperadmin()`(L73)`
- `SecurityRegressionTests.Delete_ReachedTheRowBehindTheQueryFilter_SoASoftDeletedRowCanBeRemovedForGood()` (Testing/SecurityRegressionTests.cs:111) → ApiTestBase.LoginAsSuperadmin()`(L114)`, ApiTestBase.PersonaScope()`(L121)`
- `SecurityRegressionTests.JsonUpload_ToAMissingRecord_IsRefusedBeforeTheFileIsWritten()` (Testing/SecurityRegressionTests.cs:131) → ApiTestBase.LoginAsSuperadmin()`(L134)`
- `SecurityRegressionTests.JsonUpload_WhenTheInsertFails_RemovesTheFileItJustWrote()` (Testing/SecurityRegressionTests.cs:148) → ApiTestBase.LoginAsSuperadmin()`(L151)`, ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)`(L152)`, ApiTestBase.PersonaScope()`(L154)`
- `SecurityRegressionTests.SecondDelete_OfAParentWithLiveChildren_DoesNotAnswer500()` (Testing/SecurityRegressionTests.cs:179) → ApiTestBase.LoginAsSuperadmin()`(L182)`, ApiTestBase.PersonaScope()`(L190)`
- `SecurityRegressionTests.Logs_ReturnsTheFileTheWriterActuallyCreates()` (Testing/SecurityRegressionTests.cs:197) → ApiTestBase.PersonaScope()`(L200)`, ApiTestBase.LoginAsSuperadmin()`(L208)`
- `SecurityRegressionTests.SharedVocabulary_CannotBeRenamedFilledOrDeletedByAnOrganization()` (Testing/SecurityRegressionTests.cs:219) → ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L222)`, ApiTestBase.PersonaScope()`(L236)`
- `SecurityRegressionTests.AnOrganizationCannotBeMintedByAnAdmin_AndAnUnknownGroupIsRefused()` (Testing/SecurityRegressionTests.cs:248) → ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L251)`, ApiTestBase.LoginAsSuperadmin()`(L264)`
- `SecurityRegressionTests.AConstantCannotBeHungFromAnotherOrganizationsParent()` (Testing/SecurityRegressionTests.cs:272) → ApiTestBase.LoginAsSuperadmin()`(L287)`, ApiTestBase.PersonaScope()`(L297)`
- `SecurityRegressionTests.IdentityEventsAtTheSystemTenant_HaveAReaderForTheSuperadmin()` (Testing/SecurityRegressionTests.cs:303) → ApiTestBase.PersonaScope()`(L307)`, ApiTestBase.LoginAsSuperadmin()`(L324)`, ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(L335)`
- `SecurityRegressionTests.Delete_OfAMissingRow_Is404_AndASuperadminCanDeleteASharedRow()` (Testing/SecurityRegressionTests.cs:341) → ApiTestBase.LoginAsSuperadmin()`(L344)`, ApiTestBase.PersonaScope()`(L352)`
- `TokenHardeningTests.BootstrapClaims(string Subject, string Stamp)> TokenHardeningTests.BootstrapClaims()` (Testing/TokenHardeningTests.cs:39) → ApiTestBase.PersonaScope()`(L41)`
- `TokenHardeningTests.TwoStopsAtOnce_EndTheBorrowOnce_AndAuditItOnce()` (Testing/TokenHardeningTests.cs:77) → ApiTestBase.PersonaScope()`(L92)`
- `UserAdminTests.Superadmin_CreatesAndListsUser_AndDuplicateEmailConflicts()` (Testing/UserAdminTests.cs:20) → ApiTestBase.LoginAsSuperadmin()`(L23)`, ApiTestBase.PersonaScope()`(L44)`
- `UserAdminTests.RoleChanges_RejectSelfAndSuperadminAssignment_AndAreAudited()` (Testing/UserAdminTests.cs:50) → ApiTestBase.LoginAsSuperadmin()`(L53)`, ApiTestBase.PersonaScope()`(L54)`
- `UserAdminTests.Delete_SoftDeactivatesUserAndCannotDeleteSoleSuperadmin()` (Testing/UserAdminTests.cs:77) → ApiTestBase.LoginAsSuperadmin()`(L80)`, ApiTestBase.PersonaScope()`(L81)`
- `UserAdminTests.Impersonation_IsByRole_ReadOnly_AndCannotImpersonateAgain()` (Testing/UserAdminTests.cs:99) → ApiTestBase.LoginAsSuperadmin()`(L102)`, ApiTestBase.PersonaScope()`(L121)`
- `UserAdminTests.Impersonation_FollowsTheHierarchy_AndNeverTargetsSuperadmin()` (Testing/UserAdminTests.cs:173) → ApiTestBase.LoginAsSuperadmin()`(L176)`
- `UserAdminTests.CreateUser_WithOrWithoutPassword_ProducesAnAccountThatCanLogIn()` (Testing/UserAdminTests.cs:203) → ApiTestBase.LoginAsSuperadmin()`(L206)`, ApiTestBase.LoginAs(string email, string password)`(L218)`
- `UserAdminTests.ResetPassword_ChangesTheUsablePassword_AndRevokesRefreshTokens()` (Testing/UserAdminTests.cs:235) → ApiTestBase.LoginAsSuperadmin()`(L238)`, ApiTestBase.LoginAs(string email, string password)`(L245)`, ApiTestBase.PersonaScope()`(L257)`
- `UserAdminTests.RoleChange_RotatesTheSecurityStamp_SoTheOldTokenStopsWorking()` (Testing/UserAdminTests.cs:282) → ApiTestBase.LoginAsSuperadmin()`(L285)`, ApiTestBase.LoginAs(string email, string password)`(L292)`
- `UserAdminTests.StopImpersonation_WithoutTheActorsSession_DoesNotHandOutTheActorsToken()` (Testing/UserAdminTests.cs:309) → ApiTestBase.LoginAsSuperadmin()`(L312)`
- `UserAdminTests.StopImpersonation_WithTheActorsOwnSession_ReturnsTheirToken()` (Testing/UserAdminTests.cs:334) → ApiTestBase.LoginAsSuperadmin()`(L337)`
- `UserAdminTests.Impersonation_EndsOnce_AndTheBorrowedTokenDiesWithIt()` (Testing/UserAdminTests.cs:359) → ApiTestBase.LoginAsSuperadmin()`(L362)`, ApiTestBase.PersonaScope()`(L387)`
- `UserAdminTests.Impersonation_TokenStopsWorkingWhenTheSessionExpires()` (Testing/UserAdminTests.cs:394) → ApiTestBase.LoginAsSuperadmin()`(L397)`, ApiTestBase.PersonaScope()`(L403)`
- `UserAdminTests.Impersonation_AuditNamesTheSessionThatFramedIt()` (Testing/UserAdminTests.cs:416) → ApiTestBase.LoginAsSuperadmin()`(L419)`, ApiTestBase.PersonaScope()`(L429)`
- `UserAdminTests.CreateAndLogin(HttpClient root, string role, string password)` (Testing/UserAdminTests.cs:444) → ApiTestBase.LoginAs(string email, string password)`(L449)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `ApiTestBase.PersonaScope()` ← ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(Testing/ApiTestBase.cs:102)`, ApiTestBase.CountItems()`(Testing/ApiTestBase.cs:130)`, ApiTests.GetItems_SurvivesAThreeNodeCycleThatReachedTheDatabase()`(Testing/ApiTests.cs:583)`, ArchiveRetentionTests.Purge_RemovesOnlyTheRowsOlderThanTheCutoff_AndIsAudited()`(Testing/ArchiveRetentionTests.cs:51)`, ArchiveRetentionTests.Purge_WithNoQueryValueUsesTheOneMonthDefault()`(Testing/ArchiveRetentionTests.cs:73)`, ArchiveRetentionTests.TheSweeperPurgesWhatTheEndpointWould()`(Testing/ArchiveRetentionTests.cs:96)` +56 more
- `ApiTestBase.LoginAsSuperadmin()` ← ApiTests.GetConstants_ReturnsTheSeededCatalogueWithDataTypes()`(Testing/ApiTests.cs:253)`, AuthMatrixTests.StartApi()`(Testing/AuthMatrixTests.cs:28)`, OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation()`(Testing/OrganizationImportTests.cs:224)`, OrganizationIsolationTests.Tree_Detail_Create_AndSwitch_DoNotCrossOrganizations()`(Testing/OrganizationIsolationTests.cs:67)`, OrganizationIsolationTests.Switch_RotatesRefresh_KeepsOldToken_AndBorrowedTokenCannotSwitch()`(Testing/OrganizationIsolationTests.cs:127)`, SecurityRegressionTests.Upload_ToAMissingRecord_IsRefusedBeforeAnythingIsWrittenToDisk()`(Testing/SecurityRegressionTests.cs:28)` +24 more
- `ApiTestBase.CreateItem(string label, int? parentId)` ← AttachmentTrashTests.Delete_MovesTheFileToTheTrashAndKeepsItInTheLedger()`(Testing/AttachmentTrashTests.cs:21)`, AttachmentTrashTests.Restore_BringsTheFileAndTheRowBack()`(Testing/AttachmentTrashTests.cs:51)`, AttachmentTrashTests.Purge_DestroysTheFilesTheLedgerWasHolding()`(Testing/AttachmentTrashTests.cs:91)`, AttachmentTrashTests.Restore_WhenTheTrashedFileIsGone_SucceedsAndSaysHowManyAreLost()`(Testing/AttachmentTrashTests.cs:119)`, ConstantCatalogTests.AnUnknownCodeIsRefusedAndTheItemDoesNotChange()`(Testing/ConstantCatalogTests.cs:75)`, ItemArchiveTests.Delete_ArchivesItemAndAttachmentsAndRemovesItFromReads()`(Testing/ItemArchiveTests.cs:20)` +24 more
- `ApiTestBase.Preview(string fixture, string contentType)` ← ConstantCatalogAuditTests.Import_MarksAnUnknownBrandRed_AndWritesNothing()`(Testing/ConstantCatalogAuditTests.cs:28)`, ConstantCatalogAuditTests.ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten()`(Testing/ConstantCatalogAuditTests.cs:66)`, ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator()`(Testing/ConstantCatalogAuditTests.cs:123)`, ItemImportCsvTests.Preview_JudgesTheCsvRowsExactlyLikeTheEquivalentWorkbook()`(Testing/ItemImportCsvTests.cs:15)`, ItemImportCsvTests.Preview_SummarisesTheCsvTheSameWayAsTheWorkbookSheetItMirrors()`(Testing/ItemImportCsvTests.cs:32)`, ItemImportCsvTests.Preview_ReportsTheSubcategoryCorrection_AndTheSectionTitle()`(Testing/ItemImportCsvTests.cs:52)` +17 more
- `ApiTestBase.Items(JsonElement preview)` ← ConstantCatalogAuditTests.Import_MarksAnUnknownBrandRed_AndWritesNothing()`(Testing/ConstantCatalogAuditTests.cs:30)`, ConstantCatalogAuditTests.ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten()`(Testing/ConstantCatalogAuditTests.cs:67)`, ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator()`(Testing/ConstantCatalogAuditTests.cs:124)`, ItemImportCorrectionTests.RawAndHeaders_AreSourceSpecificAndGreenHasNoRaw()`(Testing/ItemImportCorrectionTests.cs:38)`, ItemImportCorrectionTests.CorrectedDescription_RejudgesAndImportsIntoCorrectGroup()`(Testing/ItemImportCorrectionTests.cs:50)`, ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest()`(Testing/ItemImportCorrectionTests.cs:111)` +14 more
- `ApiTestBase.Label(JsonElement item)` ← ConstantCatalogAuditTests.Import_MarksAnUnknownBrandRed_AndWritesNothing()`(Testing/ConstantCatalogAuditTests.cs:30)`, ConstantCatalogAuditTests.ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten()`(Testing/ConstantCatalogAuditTests.cs:84)`, ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator()`(Testing/ConstantCatalogAuditTests.cs:124)`, ItemImportCorrectionTests.CorrectedDescription_RejudgesAndImportsIntoCorrectGroup()`(Testing/ItemImportCorrectionTests.cs:56)`, ItemImportCorrectionTests.AmbiguousCorrection_ReportsRowWithoutChangingEitherSheet_AndImportsTheRest()`(Testing/ItemImportCorrectionTests.cs:121)`, ItemImportCorrectionTests.SourceQualifiedCorrection_OnlyChangesItsSheet()`(Testing/ItemImportCorrectionTests.cs:147)` +10 more
- `ApiTestBase.CreateItem(HttpClient client, string label, int? parentId)` ← ApiTestBase.CreateItem(string label, int? parentId)`(Testing/ApiTestBase.cs:126)`, OrganizationAuditTests.ItemPut_WithAttachment_IsRefusedBeforeWritingAnyFileOrRow()`(Testing/OrganizationAuditTests.cs:26)`, OrganizationAuditTests.CrossOrganizationPut_AnswersNotFoundForConstantsAttachmentsAndItems()`(Testing/OrganizationAuditTests.cs:76)`, OrganizationAuditTests.AttachmentPut_RejectsForeignAndMissingItem_WithoutChangingTheRow()`(Testing/OrganizationAuditTests.cs:195)`, OrganizationAuditTests.AuditGuardThrow_LeavesNoOpenTransaction()`(Testing/OrganizationAuditTests.cs:282)`, OrganizationImportTests.ImportAndPreview_UseOnlyTargetTenant_AuditBoth_AndOverrideDoesNotLeak()`(Testing/OrganizationImportTests.cs:138)` +7 more
- `ApiTestBase.Authenticate(HttpClient client, string email, string password)` ← ApiTestBase.StartApi()`(Testing/ApiTestBase.cs:46)`, ApiTestBase.LoginAs(string email, string password)`(Testing/ApiTestBase.cs:94)`, AuditTests.HttpActorAndRequestMetadataPopulateAuditAndCreatedFields()`(Testing/AuditTests.cs:108)`, AuditTests.AuditEndpoint_AdminIsForbiddenAndSuperadminCanRead()`(Testing/AuditTests.cs:152)`, AuditTests.HttpUpdateAuditShowsDifferentPreviousAndCurrentFieldValues()`(Testing/AuditTests.cs:164)`, AuditTests.ArchivedItemDeletionCanBeFoundByDeleteAction()`(Testing/AuditTests.cs:199)` +6 more
- `ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)` ← ConstantCatalogAuditTests.Import_MarksAnUnknownBrandRed_AndWritesNothing()`(Testing/ConstantCatalogAuditTests.cs:41)`, ConstantCatalogAuditTests.ABrandCreatedThroughTheApi_IsKnownByPreviewAndValidator()`(Testing/ConstantCatalogAuditTests.cs:133)`, ItemImportCsvWriteTests.Import_BuildsTheTreeTheCsvDescribes()`(Testing/ItemImportCsvTests.cs:161)`, ItemImportDepthTests.ImportWritesNothingWhenEveryRowWouldLandPastTheBound()`(Testing/ItemImportDepthTests.cs:45)`, ItemImportDepthBoundTests.OneLevelOfRoomIsEnoughForTheSameFileToImport()`(Testing/ItemImportDepthTests.cs:70)`, ItemImportWriteTests.Import_BuildsTheTreeTheFileDescribes()`(Testing/ItemImportWriteTests.cs:19)` +6 more
- `ApiTestBase.CreateAccountAndLogin(string email, string role, string password)` ← AuthMatrixTests.StartApi()`(Testing/AuthMatrixTests.cs:25)`, ItemImportTests.Preview_RefusesACredentialWithoutTheAdminRole()`(Testing/ItemImportTests.cs:128)`, ItemSetTests.LectorCannotAttachOrDetach()`(Testing/ItemSetTests.cs:307)`, ItemSetTests.MoveAndDetachStampTheActorWithoutChangingInventoryFields()`(Testing/ItemSetTests.cs:326)`, OrganizationImportTests.Validation_MissingUnknownInactive_AndNonAdmin()`(Testing/OrganizationImportTests.cs:166)`, OrganizationImportTests.Switching_AuthorizesRolesAndImpersonation()`(Testing/OrganizationImportTests.cs:204)` +3 more
- `ApiTestBase.LoginAs(string email, string password)` ← ApiTestBase.LoginAsSuperadmin()`(Testing/ApiTestBase.cs:98)`, ApiTestBase.CreateAccountAndLogin(string email, string role, string password)`(Testing/ApiTestBase.cs:112)`, ArchiveRetentionTests.Purge_IsSuperadminOnly()`(Testing/ArchiveRetentionTests.cs:136)`, UserAdminTests.CreateUser_WithOrWithoutPassword_ProducesAnAccountThatCanLogIn()`(Testing/UserAdminTests.cs:218)`, UserAdminTests.ResetPassword_ChangesTheUsablePassword_AndRevokesRefreshTokens()`(Testing/UserAdminTests.cs:245)`, UserAdminTests.RoleChange_RotatesTheSecurityStamp_SoTheOldTokenStopsWorking()`(Testing/UserAdminTests.cs:292)` +1 more
- `ApiTestBase.CountItems()` ← ConstantCatalogAuditTests.ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten()`(Testing/ConstantCatalogAuditTests.cs:92)`, ConstantCatalogAuditTests.Activate_RefusesAnArchiveWithUnknownAttributes_AndKeepsItArchived()`(Testing/ConstantCatalogAuditTests.cs:386)`, ConstantCatalogTests.AnUnknownCodeIsRefusedAndTheItemDoesNotChange()`(Testing/ConstantCatalogTests.cs:63)`, ItemImportCsvWriteTests.Import_RefusesACsvWithNoDataRows_AndWritesNothing()`(Testing/ItemImportCsvTests.cs:195)`, ItemImportDepthTests.ImportWritesNothingWhenEveryRowWouldLandPastTheBound()`(Testing/ItemImportDepthTests.cs:55)`, ItemImportWriteTests.Import_Twice_CreatesNothingTheSecondTime()`(Testing/ItemImportWriteTests.cs:111)`
- `ApiTestBase.FixturePath(string name)` ← ApiTestBase.PostFixture(string route, string fixture, string contentType)`(Testing/ApiTestBase.cs:141)`, ApiTestBase.PostImport(string fixture, string contentType, bool? includeYellow, IEnumerable<string>? skipCodes)`(Testing/ApiTestBase.cs:159)`, ConstantCatalogAuditTests.ACorrectionNamingAnUnknownBrand_IsRedAndNeverWritten()`(Testing/ConstantCatalogAuditTests.cs:77)`, ItemImportCorrectionTests.Send(string route, string? corrections, byte[]? workbook)`(Testing/ItemImportCorrectionTests.cs:20)`, ItemImportTests.Preview_RefusesACredentialWithoutTheAdminRole()`(Testing/ItemImportTests.cs:131)`, ItemImportWriteTests.Import_RequiresAnAdmin()`(Testing/ItemImportWriteTests.cs:146)`
- `ApiTestBase.PostImport(string fixture, string contentType, bool? includeYellow, IEnumerable<string>? skipCodes)` ← ApiTestBase.Import(string fixture, string contentType, bool includeYellow, string[]? skipCodes)`(Testing/ApiTestBase.cs:171)`, ItemImportCsvWriteTests.Import_RefusesACsvWithNoDataRows_AndWritesNothing()`(Testing/ItemImportCsvTests.cs:192)`, ItemImportPlacementTests.Import_WritesProposedYellowRowsUnderTheirConfiguredGroups()`(Testing/ItemImportPlacementTests.cs:164)`, ItemImportPlacementTests.Import_WritesTheConfigurationTree_NotTheSheetNames()`(Testing/ItemImportPlacementTests.cs:193)`
- `ApiTestBase.StartApi()` ← ApiTestBase.StartFixture()`(Testing/ApiTestBase.cs:60)`, ApiTestBase.StartTestApi()`(Testing/ApiTestBase.cs:72)`, AuthMatrixTests.StartApi()`(Testing/AuthMatrixTests.cs:24)`
- `ApiTestBase.StopApi()` ← ApiTestBase.StopFixture()`(Testing/ApiTestBase.cs:66)`, ApiTestBase.StopTestApi()`(Testing/ApiTestBase.cs:78)`, AuthMatrixTests.StopApi()`(Testing/AuthMatrixTests.cs:37)`
- `ApiTestBase.PostFixture(string route, string fixture, string contentType)` ← ApiTestBase.Preview(string fixture, string contentType)`(Testing/ApiTestBase.cs:150)`, ItemImportCsvTests.Preview_RefusesACsvThatOnlyHasAHeader()`(Testing/ItemImportCsvTests.cs:135)`, ItemImportCsvTests.Preview_RefusesAnEmptyCsv()`(Testing/ItemImportCsvTests.cs:145)`
- `ApiTestBase.CreateFactory()` ← ApiTestBase.StartApi()`(Testing/ApiTestBase.cs:44)`
- `ApiTestBase.ItemsOfSheet(JsonElement sheet)` ← ItemImportCsvTests.Preview_ReadsACommaExportWithItsHeaderOnTheFirstRow()`(Testing/ItemImportCsvTests.cs:119)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `Testing/ApiTestBase.cs` — JsonElement JsonElement.GetProperty ×12, void MultipartFormDataContent.Add ×12, void Assert.That<HttpStatusCode> ×8

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 28}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **563** of 691 call sites (81%). Unresolved ones stay `?`-less and are not guessed.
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
