# AI Inventory — InventoryManagementContainers / IMCAPI/Controllers

Generated 2026-12-24 17:46 UTC from `582e4a6` by `code-inventory` / `ai_inventory.py`. Do not hand-edit: regenerate with `sync` + this script.

Part of a split inventory (116 parts). Entry point and cross-module summary: `AI_INVENTORY.md`.

Indexed: **112 symbols** across **10 files** (112 C#, 0 Python, 0 JS/TS/Vue) · **195 resolved** in-project call edges, 1236 unresolved (framework or dynamic). Analyzer states: {'ok': 112}.

## How to use this file

1. **Look before you write.** Search this file for the symbol name/route you need. If it exists, extend or call it — do not re-implement it in another file.
2. **Fetch code by range, not by repo.** Every entry carries `path:line`; open only that file (or that range plus ~10 lines) and only the files listed under *Impact* for the symbol you touch.
3. **Before changing a signature, read its Impact line** — every listed caller must be updated in the same change. Transitive impact = walk *Impact* up one level at a time.
4. **Notation:** `→` calls, `←` called by, `(Lnn)` source line, `kind` is one of `method|constructor|property|type|interface|object|component|function`. A listed call without a target (`?`) is framework/dynamic and cannot be traced statically.
5. **Absence is not proof.** Dynamic dispatch, reflection, templates, generated code and unsupported languages are not indexed (see *Coverage*). Grep before concluding a symbol is unused.
6. **Never paste this document or a whole source file into the conversation as "context".** Cite `path:line` and read only what the change needs: anything quoted into the prompt is re-sent on every later turn.

## HTTP routes

- `POST   /api/attachment` — `AttachmentController.Post`
- `POST   /api/attachment/upload` — `AttachmentController.Upload`
- `PUT    /api/attachment/{id:int}` — `AttachmentController.Put`
- `DELETE /api/attachment/{id:int}` — `AttachmentController.Delete`
- `GET    /api/attachment/{id:int}/file` — `AttachmentController.GetFile`
- `GET    /api/attachment/item/{id:int}` — `AttachmentController.GetByItemId`
- `GET    /api/attachment/test` — `AttachmentController.TestEndpoint`
- `GET    /api/attachment` — `AttachmentController.Get`
- `GET    /api/audit` — `AuditController.Get`
- `POST   /api/auth/login` — `AuthController.Login`
- `POST   /api/auth/refresh` — `AuthController.Refresh`
- `POST   /api/auth/switch-organization` — `AuthController.SwitchOrganization`
- `POST   /api/auth/logout` — `AuthController.Logout`
- `POST   /api/auth/stop-impersonation` — `AuthController.StopImpersonation`
- `GET    /api/constants/{id:int}` — `ConstantsController.Get`
- `POST   /api/constants` — `ConstantsController.Post`
- `DELETE /api/constants/{id:int}` — `ConstantsController.Delete`
- `PUT    /api/constants/{id:int}` — `ConstantsController.Put`
- `GET    /api/constants/group/{group}` — `ConstantsController.GetByConstantByGroup`
- `GET    /api/constants/test` — `ConstantsController.TestEndpoint`
- `POST   /api/import/preview` — `ImportController.Preview`
- `POST   /api/import` — `ImportController.Import`
- `POST   /api/item` — `ItemController.Post`
- `PUT    /api/item/{id:int}` — `ItemController.Put`
- `POST   /api/item/{id:int}/children` — `ItemController.MoveChildren`
- `DELETE /api/item/{id:int}/children/{childId:int}` — `ItemController.DetachChild`
- `DELETE /api/item/{id:int}` — `ItemController.Delete`
- `GET    /api/item/archive` — `ItemController.GetArchive`
- `POST   /api/item/archive/purge` — `ItemController.PurgeArchive`
- `PATCH  /api/item/{id:int}/activate` — `ItemController.Activate`
- `GET    /api/item/test` — `ItemController.TestEndpoint`
- `GET    /api/item` — `ItemController.Get`
- `GET    /api/logs/{date}` — `LogsController.Logs`
- `GET    /api/organization` — `OrganizationController.Get`
- `GET    /api/users` — `UserController.GetUsers`
- `POST   /api/users` — `UserController.CreateUser`
- `PUT    /api/users/{id}/roles` — `UserController.UpdateRoles`
- `DELETE /api/users/{id}` — `UserController.DeactivateUser`
- `POST   /api/users/impersonate` — `UserController.Impersonate`
- `POST   /api/users/{id}/password` — `UserController.ResetPassword`

## Symbols by file

### `IMCAPI/Controllers/AttachmentController.cs` — 165 lines, 8 symbols

- `L13` **type** `Controllers.AttachmentController` : BaseController<Attachment>
- `L19` **constructor** `Controllers.AttachmentController.#ctor`(IRepository<Attachment> repository, ILogger<BaseController<Attachment>> logger, AttachmentStorage storage, ApplicationContext context)
- `L27` **method** `Controllers.AttachmentController.Post`(Attachment data) → Task<IActionResult>
- `L51` **method** `Controllers.AttachmentController.Upload`(int itemId, string? type, string? fileName, IFormFile? file) → Task<IActionResult>
- `L97` **method** `Controllers.AttachmentController.Put`(int id, Attachment data) → Task<IActionResult> · → 2 (Controllers.BaseController.Put)
- `L107` **method** `Controllers.AttachmentController.Delete`(int id) → Task<IActionResult> · → 2 (Controllers.BaseController.Delete)
- `L121` **method** `Controllers.AttachmentController.GetFile`(int id) → Task<IActionResult>
- `L144` **method** `Controllers.AttachmentController.GetByItemId`(int id) → Task<IActionResult>

### `IMCAPI/Controllers/AuditController.cs` — 52 lines, 2 symbols

- `L11` **type** `Controllers.AuditController` : ControllerBase
- `L13` **method** `Controllers.AuditController.Get`(string? actor = null, string? entity = null, string? entityId = null, string? action = null, DateTimeOffset? from = null, DateTimeOffset? to = null, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default(CancellationToken)) → Task<IActionResult>

### `IMCAPI/Controllers/AuthController.cs` — 267 lines, 11 symbols

- `L14` **type** `Controllers.AuthController` : ControllerBase
- `L25` **constructor** `Controllers.AuthController.#ctor`(SignInManager<IdentityUser> signIn, UserManager<IdentityUser> users, ApplicationContext context, AuthTokenService tokens, IHostEnvironment environment, AuditLogWriter audit, TenantScope tenant)
- `L38` **method** `Controllers.AuthController.Login`(LoginRequest request) → Task<IActionResult> · → 1 (Controllers.AuthController.SetRefreshCookie)
- `L84` **method** `Controllers.AuthController.Refresh`() → Task<IActionResult> · → 8 (Controllers.AuthController.DeleteRefreshCookie, Controllers.AuthController.SetRefreshCookie)
- `L145` **method** `Controllers.AuthController.SwitchOrganization`(SwitchOrganizationRequest request) → Task<IActionResult> · → 2 (Controllers.AuthController.SetRefreshCookie)
- `L195` **method** `Controllers.AuthController.Logout`() → Task<IActionResult> · → 2 (Controllers.AuthController.DeleteRefreshCookie)
- `L218` **method** `Controllers.AuthController.StopImpersonation`(CancellationToken cancellationToken) → Task<IActionResult>
- `L259` **method** `Controllers.AuthController.SetRefreshCookie`(string token, DateTime expires) → void · ← 5
- `L262` **method** `Controllers.AuthController.DeleteRefreshCookie`() → void · ← 8
- `L265` **type** `Controllers.AuthController.LoginRequest`
- `L266` **type** `Controllers.AuthController.SwitchOrganizationRequest`

### `IMCAPI/Controllers/BaseController.cs` — 198 lines, 8 symbols

- `L11` **type** `Controllers.BaseController`
- `L16` **constructor** `Controllers.BaseController.#ctor`(IRepository<T> repository, ILogger<BaseController<T>> logger)
- `L22` **method** `Controllers.BaseController.TestEndpoint`() → IActionResult
- `L49` **method** `Controllers.BaseController.Get`() → Task<IActionResult> · ← 4
- `L76` **method** `Controllers.BaseController.Get`(int id) → Task<IActionResult> · ← 2
- `L107` **method** `Controllers.BaseController.Put`(int id, T data) → Task<IActionResult> · ← 6
- `L144` **method** `Controllers.BaseController.Post`(T data) → Task<IActionResult> · ← 2
- `L171` **method** `Controllers.BaseController.Delete`(int id) → Task<IActionResult> · ← 4

### `IMCAPI/Controllers/ConstantsController.cs` — 394 lines, 14 symbols

- `L14` **type** `Controllers.ConstantsController` : BaseController<Constants>
- `L27` **constructor** `Controllers.ConstantsController.#ctor`(IRepository<Constants> repository, ILogger<BaseController<Constants>> logger, ApplicationContext context)
- `L33` **method** `Controllers.ConstantsController.Get`(int id) → Task<IActionResult> · → 2 (Controllers.BaseController.Get)
- `L37` **method** `Controllers.ConstantsController.Post`(Constants data) → Task<IActionResult> · → 6 (Controllers.ConstantsController.CatalogIndex, Controllers.ConstantsController.SharedVocabularyProblem, Controllers.ConstantsController.ValidateParent)
- `L128` **type** `Controllers.ConstantsController.CatalogIndexKind`
- `L130` **method** `Controllers.ConstantsController.CatalogIndex`(DbUpdateException exception) → CatalogIndexKind? · ← 2
- `L147` **method** `Controllers.ConstantsController.Delete`(int id) → Task<IActionResult> · → 6 (Controllers.BaseController.Delete, Controllers.ConstantsController.CountCodeUsageAsync, Controllers.ConstantsController.SharedVocabularyProblem)
- `L184` **method** `Controllers.ConstantsController.CountCodeUsageAsync`(int Items, int Archives, string Attribute)?> ConstantsController.CountCodeUsageAsync(int tenantId, string code, string label) → Task<(int · → 4 (Controllers.ConstantsController.NamesConstant) · ← 2
- `L224` **method** `Controllers.ConstantsController.NamesConstant`(string attributes, string[] needles, out string attribute) → bool · ← 4
- `L249` **method** `Controllers.ConstantsController.Put`(int id, Constants data) → Task<IActionResult> · → 6 (Controllers.BaseController.Put, Controllers.ConstantsController.SharedVocabularyProblem, Controllers.ConstantsController.ValidateParent)
- `L317` **method** `Controllers.ConstantsController.Get`() → Task<IActionResult> · → 2 (Controllers.BaseController.Get)
- `L340` **method** `Controllers.ConstantsController.GetByConstantByGroup`(string group) → Task<IActionResult>
- `L371` **method** `Controllers.ConstantsController.ValidateParent`(int? parentId) → Task<IActionResult?> · ← 4
- `L388` **method** `Controllers.ConstantsController.SharedVocabularyProblem`() → ConflictObjectResult · ← 6

### `IMCAPI/Controllers/ImportController.cs` — 241 lines, 10 symbols

- `L13` **type** `Controllers.ImportController` : ControllerBase
- `L21` **constructor** `Controllers.ImportController.#ctor`(ItemImporter importer, ILogger<ImportController> log, ApplicationContext context)
- `L28` **method** `Controllers.ImportController.Preview`(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken) → Task<IActionResult> · → 20 (Controllers.ImportController.FormatOf, Controllers.ImportController.HumanList, Controllers.ImportController.ParseCorrections, Controllers.ImportController.Problem…)
- `L68` **method** `Controllers.ImportController.Import`(IFormFile? file, int? organizationId, bool includeYellow = true, List<string>? skipCodes = null, string? corrections = null, CancellationToken cancellationToken = default(CancellationToken)) → Task<IActionResult> · → 19 (Controllers.ImportController.FormatOf, Controllers.ImportController.HumanList, Controllers.ImportController.ParseCorrections, Controllers.ImportController.Problem…)
- `L112` **method** `Controllers.ImportController.ParseCorrections`(string? json, out List<ImportCorrection> parsed, out List<string> messages, out string? error) → bool · ← 4
- `L208` **method** `Controllers.ImportController.ValidateDestination`(int? organizationId, CancellationToken cancellationToken) → Task<IActionResult?> · → 4 (Controllers.ImportController.Problem) · ← 4
- `L221` **method** `Controllers.ImportController.FormatOf`(string extension) → ImportFormat · ← 4
- `L224` **method** `Controllers.ImportController.SheetName`(string fileName, ImportFormat format) → string? · ← 4
- `L231` **method** `Controllers.ImportController.HumanList`(IReadOnlyList<string> values) → string · ← 4
- `L235` **method** `Controllers.ImportController.Problem`(string title, string detail) → ProblemDetails · ← 23

### `IMCAPI/Controllers/ItemController.cs` — 565 lines, 36 symbols

- `L18` **type** `Controllers.ItemController` : BaseController<Item>
- `L30` **constructor** `Controllers.ItemController.#ctor`(IRepository<Item> repository, ILogger<BaseController<Item>> logger, AttachmentStorage attachments, ApplicationContext context, ItemHierarchy hierarchy, ItemAttributes attributes, AuditLogWriter audit, IConfiguration configuration, ArchiveRetention retention, ILogger<ItemController> log, IOptions<JsonOptions> json)
- `L30` **constructor** `Controllers.ItemController.#ctor`(IRepository<Item> repository, ILogger<BaseController<Item>> logger, AttachmentStorage attachments, ApplicationContext context, IConfiguration configuration, AuditLogWriter audit, ArchiveRetention retention, ILogger<ItemController> log, IOptions<JsonOptions> json)
- `L47` **method** `Controllers.ItemController.Post`(Item data) → Task<IActionResult> · → 3 (Controllers.ItemController.PostLocked, Controllers.ItemController.WithHierarchyWriteLock)
- `L53` **method** `Controllers.ItemController.PostLocked`(Item data) → Task<IActionResult> · → 10 (Controllers.BaseController.Post, Controllers.ItemController.AnalyzeParentChain, Controllers.ItemController.BadRequestAttributes, Controllers.ItemController.DepthExceeded…) · ← 2
- `L78` **method** `Controllers.ItemController.Put`(int id, Item data) → Task<IActionResult> · → 4 (Controllers.ItemController.PutLocked, Controllers.ItemController.WithHierarchyWriteLock)
- `L83` **method** `Controllers.ItemController.PutLocked`(int id, Item data) → Task<IActionResult> · → 14 (Controllers.BaseController.Put, Controllers.ItemController.AnalyzeParentChain, Controllers.ItemController.BadRequestAttributes, Controllers.ItemController.DepthExceeded…) · ← 2
- `L111` **type** `Controllers.ItemController.MoveChildrenRequest`
- `L113` **method** `Controllers.ItemController.MoveChildren`(int id, MoveChildrenRequest request) → Task<IActionResult> · → 4 (Controllers.ItemController.MoveChildrenLocked, Controllers.ItemController.WithHierarchyWriteLock)
- `L118` **method** `Controllers.ItemController.MoveChildrenLocked`(int id, MoveChildrenRequest request) → Task<IActionResult> · → 11 (Controllers.ItemController.AnalyzeParentChain, Controllers.ItemController.DepthExceeded, Controllers.ItemController.GetSubtreeHeight, Controllers.ItemController.HierarchyRefusal…) · ← 2
- `L153` **method** `Controllers.ItemController.NormalizeAttributesAsync`(Item data) → Task<IActionResult?> · → 1 (Controllers.ItemController.ResolveAttributesAsync) · ← 2
- `L155` **method** `Controllers.ItemController.DetachChild`(int id, int childId) → Task<IActionResult> · → 4 (Controllers.ItemController.DetachChildLocked, Controllers.ItemController.WithHierarchyWriteLock)
- `L160` **method** `Controllers.ItemController.DetachChildLocked`(int id, int childId) → Task<IActionResult> · ← 2
- `L166` **method** `Controllers.ItemController.ResolveAttributesAsync`(IActionResult? Refusal, string Attributes)> ItemController.ResolveAttributesAsync(string? attributes) → Task<(IActionResult? · ← 2
- `L172` **method** `Controllers.ItemController.WithHierarchyWriteLock`(Func<Task<IActionResult>> action) → Task<IActionResult> · → 2 (Controllers.ItemController.IsSqliteBusy) · ← 11
- `L219` **method** `Controllers.ItemController.IsSqliteBusy`(Exception ex) → bool · → 2 (Controllers.ItemController.IsSqliteBusy) · ← 4
- `L223` **method** `Controllers.ItemController.InvalidHierarchy`(string detail) → BadRequestObjectResult · ← 19
- `L230` **method** `Controllers.ItemController.HierarchyRefusal`(HierarchyVerdict verdict, Func<int, string>? cycleMessage = null) → IActionResult · → 4 (Controllers.ItemController.DepthExceeded, Controllers.ItemController.InvalidHierarchy) · ← 4
- `L241` **method** `Controllers.ItemController.BadRequestAttributes`(AttributeRefusal refusal) → BadRequestObjectResult · ← 3
- `L249` **method** `Controllers.ItemController.DepthExceeded`(int attemptedLevel) → BadRequestObjectResult · → 2 (Controllers.ItemController.InvalidHierarchy) · ← 7
- `L252` **method** `Controllers.ItemController.ChildrenPreventDelete`(int count, bool possiblyFromAnotherOrganization = false) → ObjectResult · ← 4
- `L261` **method** `Controllers.ItemController.ApplyAttachmentCount`(ItemDTO node, Dictionary<int, int> counts) → void · → 2 (Controllers.ItemController.ApplyAttachmentCount) · ← 2
- `L266` **method** `Controllers.ItemController.ApplyAttachmentCount`(ItemDTO node, Dictionary<int, int> counts, HashSet<int> visited) → void · → 2 (Controllers.ItemController.ApplyAttachmentCount) · ← 4
- `L276` **type** `Controllers.ItemController.ArchivedAttachment`
- `L283` **method** `Controllers.ItemController.ReadArchivedAttachments`(string? json) → List<ArchivedAttachment> · ← 2
- `L301` **method** `Controllers.ItemController.Delete`(int id) → Task<IActionResult> · → 6 (Controllers.ItemController.ChildrenPreventDelete, Controllers.ItemController.DeleteLocked, Controllers.ItemController.WithHierarchyWriteLock)
- `L302` **method** `Controllers.ItemController.AnalyzeParentChain`(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel)> ItemController.AnalyzeParentChain(int itemId, int proposedParentId) → Task<(bool · ← 4
- `L322` **method** `Controllers.ItemController.LoadChildrenByParent`() → Task<Dictionary<int, · ← 2
- `L327` **method** `Controllers.ItemController.DeleteLocked`(IActionResult Response, string?[]? FilePaths)> ItemController.DeleteLocked(int id) → Task<(IActionResult · → 2 (Controllers.ItemController.ChildrenPreventDelete) · ← 2
- `L331` **method** `Controllers.ItemController.GetSubtreeHeight`(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, int> heights, HashSet<int> visiting, int maxDepth) → int · → 1 (Controllers.ItemController.GetSubtreeHeight) · ← 3
- `L360` **method** `Controllers.ItemController.GetArchive`(DateTimeOffset? from, DateTimeOffset? to, string? actor, string? label, int page = 1, int pageSize = 25, CancellationToken cancellationToken = default(CancellationToken)) → Task<IActionResult>
- `L389` **method** `Controllers.ItemController.PurgeArchive`(int? olderThanDays, CancellationToken cancellationToken = default(CancellationToken)) → Task<IActionResult>
- `L412` **method** `Controllers.ItemController.Activate`(int id, CancellationToken cancellationToken) → Task<IActionResult> · → 4 (Controllers.ItemController.ActivateLocked, Controllers.ItemController.WithHierarchyWriteLock)
- `L417` **method** `Controllers.ItemController.ActivateLocked`(int id, CancellationToken cancellationToken) → Task<IActionResult> · → 9 (Controllers.ItemController.AnalyzeParentChain, Controllers.ItemController.BadRequestAttributes, Controllers.ItemController.DepthExceeded, Controllers.ItemController.HierarchyRefusal…) · ← 2
- `L506` **method** `Controllers.ItemController.Get`() → Task<IActionResult> · → 6 (Controllers.BaseController.Get, Controllers.ItemController.ApplyAttachmentCount, Controllers.ItemController.JsonBody)
- `L540` **method** `Controllers.ItemController.JsonBody`(object payload) → IActionResult · ← 2

### `IMCAPI/Controllers/LogsController.cs` — 67 lines, 3 symbols

- `L11` **type** `Controllers.LogsController` : ControllerBase
- `L15` **constructor** `Controllers.LogsController.#ctor`(ILogger<LogsController> logger, IHostEnvironment env)
- `L21` **method** `Controllers.LogsController.Logs`(string date) → IActionResult

### `IMCAPI/Controllers/OrganizationController.cs` — 22 lines, 2 symbols

- `L11` **type** `Controllers.OrganizationController` : ControllerBase
- `L13` **method** `Controllers.OrganizationController.Get`(CancellationToken cancellationToken) → Task<IActionResult>

### `IMCAPI/Controllers/UserController.cs` — 272 lines, 18 symbols

- `L18` **type** `Controllers.UserController` : ControllerBase
- `L28` **constructor** `Controllers.UserController.#ctor`(UserManager<IdentityUser> users, RoleManager<IdentityRole> roles, ApplicationContext context, AuthTokenService tokens, AuditLogWriter audit)
- `L38` **method** `Controllers.UserController.GetUsers`(CancellationToken cancellationToken) → Task<IActionResult>
- `L54` **method** `Controllers.UserController.CreateUser`(CreateUserRequest request, CancellationToken cancellationToken) → Task<IActionResult> · → 3 (Controllers.UserController.GeneratePassword, Controllers.UserController.ToSummaryAsync, Controllers.UserController.ValidateRolesAsync)
- `L84` **method** `Controllers.UserController.UpdateRoles`(string id, UpdateRolesRequest request, CancellationToken cancellationToken) → Task<IActionResult> · → 1 (Controllers.UserController.ValidateRolesAsync)
- `L128` **method** `Controllers.UserController.DeactivateUser`(string id, CancellationToken cancellationToken) → Task<IActionResult>
- `L158` **method** `Controllers.UserController.Impersonate`(ImpersonateRequest request, CancellationToken cancellationToken) → Task<IActionResult>
- `L199` **method** `Controllers.UserController.ResetPassword`(string id, PasswordRequest? request, CancellationToken cancellationToken) → Task<IActionResult> · → 2 (Controllers.UserController.GeneratePassword)
- `L217` **method** `Controllers.UserController.ValidateRolesAsync`(string[] Roles, string? Error)> UserController.ValidateRolesAsync(string[]? requested) → Task<(string[] · ← 2
- `L233` **method** `Controllers.UserController.ToSummaryAsync`(IdentityUser user) → Task<UserSummary> · ← 1
- `L240` **method** `Controllers.UserController.GeneratePassword`() → string · → 10 (Controllers.UserController.Pick) · ← 3
- `L260` **local_function** `Controllers.UserController.Pick` · ← 10
- `L263` **type** `Controllers.UserController.CreateUserRequest`
- `L264` **type** `Controllers.UserController.PasswordRequest`
- `L265` **type** `Controllers.UserController.ImpersonateRequest`
- `L266` **type** `Controllers.UserController.CreatedUser`
- `L269` **type** `Controllers.UserController.UpdateRolesRequest`
- `L270` **type** `Controllers.UserController.UserSummary`

## Call graph (resolved, in-project)

- `Controllers.AttachmentController.Put(int id, Attachment data)` (IMCAPI/Controllers/AttachmentController.cs:97) → Controllers.BaseController.Put(int id, T data)`(L104)`
- `Controllers.AttachmentController.Delete(int id)` (IMCAPI/Controllers/AttachmentController.cs:107) → Controllers.BaseController.Delete(int id)`(L112)`
- `Controllers.AuthController.Login(LoginRequest request)` (IMCAPI/Controllers/AuthController.cs:38) → Controllers.AuthController.SetRefreshCookie(string token, DateTime expires)`(L79)`
- `Controllers.AuthController.Refresh()` (IMCAPI/Controllers/AuthController.cs:84) → Controllers.AuthController.DeleteRefreshCookie()`(L104)`, Controllers.AuthController.SetRefreshCookie(string token, DateTime expires)`(L140)`
- `Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)` (IMCAPI/Controllers/AuthController.cs:145) → Controllers.AuthController.SetRefreshCookie(string token, DateTime expires)`(L190)`
- `Controllers.AuthController.Logout()` (IMCAPI/Controllers/AuthController.cs:195) → Controllers.AuthController.DeleteRefreshCookie()`(L213)`
- `Controllers.ConstantsController.Get(int id)` (IMCAPI/Controllers/ConstantsController.cs:33) → Controllers.BaseController.Get(int id)`(L35)`
- `Controllers.ConstantsController.Post(Constants data)` (IMCAPI/Controllers/ConstantsController.cs:37) → Controllers.ConstantsController.SharedVocabularyProblem()`(L58)`, Controllers.ConstantsController.ValidateParent(int? parentId)`(L61)`, Controllers.ConstantsController.CatalogIndex(DbUpdateException exception)`(L114)`
- `Controllers.ConstantsController.Delete(int id)` (IMCAPI/Controllers/ConstantsController.cs:147) → Controllers.ConstantsController.SharedVocabularyProblem()`(L160)`, Controllers.ConstantsController.CountCodeUsageAsync(int Items, int Archives, string Attribute)?> ConstantsController.CountCodeUsageAsync(int tenantId, string code, …)`(L165)`, Controllers.BaseController.Delete(int id)`(L181)`
- `Controllers.ConstantsController.CountCodeUsageAsync(int Items, int Archives, string Attribute)?> ConstantsController.CountCodeUsageAsync(int tenantId, string code, …)` (IMCAPI/Controllers/ConstantsController.cs:184) → Controllers.ConstantsController.NamesConstant(string attributes, string[] needles, out string attribute)`(L209)`
- `Controllers.ConstantsController.Put(int id, Constants data)` (IMCAPI/Controllers/ConstantsController.cs:249) → Controllers.ConstantsController.SharedVocabularyProblem()`(L283)`, Controllers.ConstantsController.ValidateParent(int? parentId)`(L290)`, Controllers.BaseController.Put(int id, T data)`(L314)`
- `Controllers.ConstantsController.Get()` (IMCAPI/Controllers/ConstantsController.cs:317) → Controllers.BaseController.Get()`(L322)`
- `Controllers.ImportController.Preview(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken)` (IMCAPI/Controllers/ImportController.cs:28) → Controllers.ImportController.Problem(string title, string detail)`(L37)`, Controllers.ImportController.HumanList(IReadOnlyList<string> values)`(L42)`, Controllers.ImportController.ValidateDestination(int? organizationId, CancellationToken cancellationToken)`(L44)`, Controllers.ImportController.FormatOf(string extension)`(L46)`, Controllers.ImportController.ParseCorrections(string? json, out List<ImportCorrection> parsed, out List<string> messages, out string? error)`(L47)`, Controllers.ImportController.SheetName(string fileName, ImportFormat format)`(L53)`
- `Controllers.ImportController.Import(IFormFile? file, int? organizationId, bool includeYellow, List<string>? skipCodes, …)` (IMCAPI/Controllers/ImportController.cs:68) → Controllers.ImportController.Problem(string title, string detail)`(L78)`, Controllers.ImportController.HumanList(IReadOnlyList<string> values)`(L83)`, Controllers.ImportController.ValidateDestination(int? organizationId, CancellationToken cancellationToken)`(L85)`, Controllers.ImportController.FormatOf(string extension)`(L87)`, Controllers.ImportController.ParseCorrections(string? json, out List<ImportCorrection> parsed, out List<string> messages, out string? error)`(L88)`, Controllers.ImportController.SheetName(string fileName, ImportFormat format)`(L94)`
- `Controllers.ImportController.ValidateDestination(int? organizationId, CancellationToken cancellationToken)` (IMCAPI/Controllers/ImportController.cs:208) → Controllers.ImportController.Problem(string title, string detail)`(L211)`
- `Controllers.ItemController.Post(Item data)` (IMCAPI/Controllers/ItemController.cs:47) → Controllers.ItemController.PostLocked(Item data)`(L50)`, Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)`(L51)`
- `Controllers.ItemController.PostLocked(Item data)` (IMCAPI/Controllers/ItemController.cs:53) → Controllers.ItemController.AnalyzeParentChain(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel)> ItemController.AnalyzeParentChain(int itemId, …)`(L57)`, Controllers.ItemController.InvalidHierarchy(string detail)`(L59)`, Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)`(L59)`, Controllers.ItemController.BadRequestAttributes(AttributeRefusal refusal)`(L63)`, Controllers.ItemController.DepthExceeded(int attemptedLevel)`(L66)`, Controllers.ItemController.NormalizeAttributesAsync(Item data)`(L70)`, Controllers.BaseController.Post(T data)`(L75)`
- `Controllers.ItemController.Put(int id, Item data)` (IMCAPI/Controllers/ItemController.cs:78) → Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)`(L81)`, Controllers.ItemController.PutLocked(int id, Item data)`(L81)`
- `Controllers.ItemController.PutLocked(int id, Item data)` (IMCAPI/Controllers/ItemController.cs:83) → Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)`(L98)`, Controllers.ItemController.DepthExceeded(int attemptedLevel)`(L102)`, Controllers.ItemController.BadRequestAttributes(AttributeRefusal refusal)`(L106)`, Controllers.ItemController.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(L107)`, Controllers.ItemController.LoadChildrenByParent()`(L107)`, Controllers.BaseController.Put(int id, T data)`(L108)`, Controllers.ItemController.AnalyzeParentChain(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel)> ItemController.AnalyzeParentChain(int itemId, …)`(L110)`, Controllers.ItemController.InvalidHierarchy(string detail)`(L112)`
- `Controllers.ItemController.MoveChildren(int id, MoveChildrenRequest request)` (IMCAPI/Controllers/ItemController.cs:113) → Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)`(L116)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(L116)`
- `Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)` (IMCAPI/Controllers/ItemController.cs:118) → Controllers.ItemController.InvalidHierarchy(string detail)`(L122)`, Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)`(L139)`, Controllers.ItemController.LoadChildrenByParent()`(L252)`, Controllers.ItemController.AnalyzeParentChain(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel)> ItemController.AnalyzeParentChain(int itemId, …)`(L260)`, Controllers.ItemController.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(L265)`, Controllers.ItemController.DepthExceeded(int attemptedLevel)`(L267)`
- `Controllers.ItemController.NormalizeAttributesAsync(Item data)` (IMCAPI/Controllers/ItemController.cs:153) → Controllers.ItemController.ResolveAttributesAsync(IActionResult? Refusal, string Attributes)> ItemController.ResolveAttributesAsync(string? attributes)`(L155)`
- `Controllers.ItemController.DetachChild(int id, int childId)` (IMCAPI/Controllers/ItemController.cs:155) → Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)`(L158)`, Controllers.ItemController.DetachChildLocked(int id, int childId)`(L158)`
- `Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)` (IMCAPI/Controllers/ItemController.cs:172) → Controllers.ItemController.IsSqliteBusy(Exception ex)`(L193)`
- `Controllers.ItemController.IsSqliteBusy(Exception ex)` (IMCAPI/Controllers/ItemController.cs:219) → Controllers.ItemController.IsSqliteBusy(Exception ex)`(L221)`
- `Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)` (IMCAPI/Controllers/ItemController.cs:230) → Controllers.ItemController.InvalidHierarchy(string detail)`(L233)`, Controllers.ItemController.DepthExceeded(int attemptedLevel)`(L237)`
- `Controllers.ItemController.DepthExceeded(int attemptedLevel)` (IMCAPI/Controllers/ItemController.cs:249) → Controllers.ItemController.InvalidHierarchy(string detail)`(L249)`
- `Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts)` (IMCAPI/Controllers/ItemController.cs:261) → Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts, HashSet<int> visited)`(L263)`
- `Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts, HashSet<int> visited)` (IMCAPI/Controllers/ItemController.cs:266) → Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts, HashSet<int> visited)`(L272)`
- `Controllers.ItemController.Delete(int id)` (IMCAPI/Controllers/ItemController.cs:301) → Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)`(L308)`, Controllers.ItemController.DeleteLocked(IActionResult Response, string?[]? FilePaths)> ItemController.DeleteLocked(int id)`(L310)`, Controllers.ItemController.ChildrenPreventDelete(int count, bool possiblyFromAnotherOrganization)`(L322)`
- `Controllers.ItemController.DeleteLocked(IActionResult Response, string?[]? FilePaths)> ItemController.DeleteLocked(int id)` (IMCAPI/Controllers/ItemController.cs:327) → Controllers.ItemController.ChildrenPreventDelete(int count, bool possiblyFromAnotherOrganization)`(L336)`
- `Controllers.ItemController.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)` (IMCAPI/Controllers/ItemController.cs:331) → Controllers.ItemController.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(L344)`
- `Controllers.ItemController.Activate(int id, CancellationToken cancellationToken)` (IMCAPI/Controllers/ItemController.cs:412) → Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)`(L415)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(L415)`
- `Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)` (IMCAPI/Controllers/ItemController.cs:417) → Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)`(L433)`, Controllers.ItemController.BadRequestAttributes(AttributeRefusal refusal)`(L437)`, Controllers.ItemController.ReadArchivedAttachments(string? json)`(L453)`, Controllers.ItemController.AnalyzeParentChain(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel)> ItemController.AnalyzeParentChain(int itemId, …)`(L664)`, Controllers.ItemController.InvalidHierarchy(string detail)`(L668)`, Controllers.ItemController.DepthExceeded(int attemptedLevel)`(L671)`, Controllers.ItemController.ResolveAttributesAsync(IActionResult? Refusal, string Attributes)> ItemController.ResolveAttributesAsync(string? attributes)`(L679)`
- `Controllers.ItemController.Get()` (IMCAPI/Controllers/ItemController.cs:506) → Controllers.BaseController.Get()`(L511)`, Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts)`(L523)`, Controllers.ItemController.JsonBody(object payload)`(L529)`
- `Controllers.UserController.CreateUser(CreateUserRequest request, CancellationToken cancellationToken)` (IMCAPI/Controllers/UserController.cs:54) → Controllers.UserController.ValidateRolesAsync(string[] Roles, string? Error)> UserController.ValidateRolesAsync(string[]? requested)`(L61)`, Controllers.UserController.GeneratePassword()`(L67)`, Controllers.UserController.ToSummaryAsync(IdentityUser user)`(L79)`
- `Controllers.UserController.UpdateRoles(string id, UpdateRolesRequest request, CancellationToken cancellationToken)` (IMCAPI/Controllers/UserController.cs:84) → Controllers.UserController.ValidateRolesAsync(string[] Roles, string? Error)> UserController.ValidateRolesAsync(string[]? requested)`(L88)`
- `Controllers.UserController.ResetPassword(string id, PasswordRequest? request, CancellationToken cancellationToken)` (IMCAPI/Controllers/UserController.cs:199) → Controllers.UserController.GeneratePassword()`(L205)`
- `Controllers.UserController.GeneratePassword()` (IMCAPI/Controllers/UserController.cs:240) → Controllers.UserController.Pick(string alphabet)`(L248)`

## Impact — who calls what

Changing a symbol means checking every symbol on its right-hand side.

- `Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)` ← Controllers.ItemController.Post(Item data)`(IMCAPI/Controllers/ItemController.cs:51)`, Controllers.ItemController.Put(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:81)`, Controllers.ItemController.MoveChildren(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:116)`, Controllers.ItemController.DetachChild(int id, int childId)`(IMCAPI/Controllers/ItemController.cs:158)`, Controllers.ItemController.Delete(int id)`(IMCAPI/Controllers/ItemController.cs:308)`, Controllers.ItemController.Activate(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:415)`
- `Controllers.ItemController.InvalidHierarchy(string detail)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:59)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:112)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:122)`, Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)`(IMCAPI/Controllers/ItemController.cs:233)`, Controllers.ItemController.DepthExceeded(int attemptedLevel)`(IMCAPI/Controllers/ItemController.cs:249)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:668)`
- `Controllers.ItemController.DepthExceeded(int attemptedLevel)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:66)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:102)`, Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)`(IMCAPI/Controllers/ItemController.cs:237)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:267)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:671)`
- `Controllers.ItemController.HierarchyRefusal(HierarchyVerdict verdict, Func<int, string>? cycleMessage)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:59)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:98)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:139)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:433)`
- `Controllers.ItemController.AnalyzeParentChain(bool Cycle, bool AlreadyLooping, bool ParentExists, int ParentLevel)> ItemController.AnalyzeParentChain(int itemId, …)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:57)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:110)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:260)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:664)`
- `Controllers.AuthController.SetRefreshCookie(string token, DateTime expires)` ← Controllers.AuthController.Login(LoginRequest request)`(IMCAPI/Controllers/AuthController.cs:79)`, Controllers.AuthController.Refresh()`(IMCAPI/Controllers/AuthController.cs:140)`, Controllers.AuthController.SwitchOrganization(SwitchOrganizationRequest request)`(IMCAPI/Controllers/AuthController.cs:190)`
- `Controllers.BaseController.Put(int id, T data)` ← Controllers.AttachmentController.Put(int id, Attachment data)`(IMCAPI/Controllers/AttachmentController.cs:104)`, Controllers.ConstantsController.Put(int id, Constants data)`(IMCAPI/Controllers/ConstantsController.cs:314)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:108)`
- `Controllers.ConstantsController.SharedVocabularyProblem()` ← Controllers.ConstantsController.Post(Constants data)`(IMCAPI/Controllers/ConstantsController.cs:58)`, Controllers.ConstantsController.Delete(int id)`(IMCAPI/Controllers/ConstantsController.cs:160)`, Controllers.ConstantsController.Put(int id, Constants data)`(IMCAPI/Controllers/ConstantsController.cs:283)`
- `Controllers.ImportController.Problem(string title, string detail)` ← Controllers.ImportController.Preview(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken)`(IMCAPI/Controllers/ImportController.cs:37)`, Controllers.ImportController.Import(IFormFile? file, int? organizationId, bool includeYellow, List<string>? skipCodes, …)`(IMCAPI/Controllers/ImportController.cs:78)`, Controllers.ImportController.ValidateDestination(int? organizationId, CancellationToken cancellationToken)`(IMCAPI/Controllers/ImportController.cs:211)`
- `Controllers.ItemController.BadRequestAttributes(AttributeRefusal refusal)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:63)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:106)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:437)`
- `Controllers.ItemController.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)` ← Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:107)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:265)`, Controllers.ItemController.GetSubtreeHeight(int rootId, Dictionary<int, int[]> childrenByParent, Dictionary<int, …)`(IMCAPI/Controllers/ItemController.cs:344)`
- `Controllers.AuthController.DeleteRefreshCookie()` ← Controllers.AuthController.Refresh()`(IMCAPI/Controllers/AuthController.cs:104)`, Controllers.AuthController.Logout()`(IMCAPI/Controllers/AuthController.cs:213)`
- `Controllers.BaseController.Get()` ← Controllers.ConstantsController.Get()`(IMCAPI/Controllers/ConstantsController.cs:322)`, Controllers.ItemController.Get()`(IMCAPI/Controllers/ItemController.cs:511)`
- `Controllers.BaseController.Delete(int id)` ← Controllers.AttachmentController.Delete(int id)`(IMCAPI/Controllers/AttachmentController.cs:112)`, Controllers.ConstantsController.Delete(int id)`(IMCAPI/Controllers/ConstantsController.cs:181)`
- `Controllers.ConstantsController.ValidateParent(int? parentId)` ← Controllers.ConstantsController.Post(Constants data)`(IMCAPI/Controllers/ConstantsController.cs:61)`, Controllers.ConstantsController.Put(int id, Constants data)`(IMCAPI/Controllers/ConstantsController.cs:290)`
- `Controllers.ImportController.ParseCorrections(string? json, out List<ImportCorrection> parsed, out List<string> messages, out string? error)` ← Controllers.ImportController.Preview(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken)`(IMCAPI/Controllers/ImportController.cs:47)`, Controllers.ImportController.Import(IFormFile? file, int? organizationId, bool includeYellow, List<string>? skipCodes, …)`(IMCAPI/Controllers/ImportController.cs:88)`
- `Controllers.ImportController.ValidateDestination(int? organizationId, CancellationToken cancellationToken)` ← Controllers.ImportController.Preview(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken)`(IMCAPI/Controllers/ImportController.cs:44)`, Controllers.ImportController.Import(IFormFile? file, int? organizationId, bool includeYellow, List<string>? skipCodes, …)`(IMCAPI/Controllers/ImportController.cs:85)`
- `Controllers.ImportController.FormatOf(string extension)` ← Controllers.ImportController.Preview(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken)`(IMCAPI/Controllers/ImportController.cs:46)`, Controllers.ImportController.Import(IFormFile? file, int? organizationId, bool includeYellow, List<string>? skipCodes, …)`(IMCAPI/Controllers/ImportController.cs:87)`
- `Controllers.ImportController.SheetName(string fileName, ImportFormat format)` ← Controllers.ImportController.Preview(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken)`(IMCAPI/Controllers/ImportController.cs:53)`, Controllers.ImportController.Import(IFormFile? file, int? organizationId, bool includeYellow, List<string>? skipCodes, …)`(IMCAPI/Controllers/ImportController.cs:94)`
- `Controllers.ImportController.HumanList(IReadOnlyList<string> values)` ← Controllers.ImportController.Preview(IFormFile? file, int? organizationId, string? corrections, CancellationToken cancellationToken)`(IMCAPI/Controllers/ImportController.cs:42)`, Controllers.ImportController.Import(IFormFile? file, int? organizationId, bool includeYellow, List<string>? skipCodes, …)`(IMCAPI/Controllers/ImportController.cs:83)`
- `Controllers.ItemController.NormalizeAttributesAsync(Item data)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:70)`, Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:129)`
- `Controllers.ItemController.ResolveAttributesAsync(IActionResult? Refusal, string Attributes)> ItemController.ResolveAttributesAsync(string? attributes)` ← Controllers.ItemController.NormalizeAttributesAsync(Item data)`(IMCAPI/Controllers/ItemController.cs:155)`, Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:679)`
- `Controllers.ItemController.IsSqliteBusy(Exception ex)` ← Controllers.ItemController.WithHierarchyWriteLock(Func<Task<IActionResult>> action)`(IMCAPI/Controllers/ItemController.cs:193)`, Controllers.ItemController.IsSqliteBusy(Exception ex)`(IMCAPI/Controllers/ItemController.cs:221)`
- `Controllers.ItemController.ChildrenPreventDelete(int count, bool possiblyFromAnotherOrganization)` ← Controllers.ItemController.Delete(int id)`(IMCAPI/Controllers/ItemController.cs:322)`, Controllers.ItemController.DeleteLocked(IActionResult Response, string?[]? FilePaths)> ItemController.DeleteLocked(int id)`(IMCAPI/Controllers/ItemController.cs:336)`
- `Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts, HashSet<int> visited)` ← Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts)`(IMCAPI/Controllers/ItemController.cs:263)`, Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts, HashSet<int> visited)`(IMCAPI/Controllers/ItemController.cs:272)`
- `Controllers.ItemController.LoadChildrenByParent()` ← Controllers.ItemController.PutLocked(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:107)`, Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:252)`
- `Controllers.UserController.ValidateRolesAsync(string[] Roles, string? Error)> UserController.ValidateRolesAsync(string[]? requested)` ← Controllers.UserController.CreateUser(CreateUserRequest request, CancellationToken cancellationToken)`(IMCAPI/Controllers/UserController.cs:61)`, Controllers.UserController.UpdateRoles(string id, UpdateRolesRequest request, CancellationToken cancellationToken)`(IMCAPI/Controllers/UserController.cs:88)`
- `Controllers.UserController.GeneratePassword()` ← Controllers.UserController.CreateUser(CreateUserRequest request, CancellationToken cancellationToken)`(IMCAPI/Controllers/UserController.cs:67)`, Controllers.UserController.ResetPassword(string id, PasswordRequest? request, CancellationToken cancellationToken)`(IMCAPI/Controllers/UserController.cs:205)`
- `Controllers.BaseController.Get(int id)` ← Controllers.ConstantsController.Get(int id)`(IMCAPI/Controllers/ConstantsController.cs:35)`
- `Controllers.BaseController.Post(T data)` ← Controllers.ItemController.PostLocked(Item data)`(IMCAPI/Controllers/ItemController.cs:75)`
- `Controllers.ConstantsController.CatalogIndex(DbUpdateException exception)` ← Controllers.ConstantsController.Post(Constants data)`(IMCAPI/Controllers/ConstantsController.cs:114)`
- `Controllers.ConstantsController.CountCodeUsageAsync(int Items, int Archives, string Attribute)?> ConstantsController.CountCodeUsageAsync(int tenantId, string code, …)` ← Controllers.ConstantsController.Delete(int id)`(IMCAPI/Controllers/ConstantsController.cs:165)`
- `Controllers.ConstantsController.NamesConstant(string attributes, string[] needles, out string attribute)` ← Controllers.ConstantsController.CountCodeUsageAsync(int Items, int Archives, string Attribute)?> ConstantsController.CountCodeUsageAsync(int tenantId, string code, …)`(IMCAPI/Controllers/ConstantsController.cs:209)`
- `Controllers.ItemController.PostLocked(Item data)` ← Controllers.ItemController.Post(Item data)`(IMCAPI/Controllers/ItemController.cs:50)`
- `Controllers.ItemController.PutLocked(int id, Item data)` ← Controllers.ItemController.Put(int id, Item data)`(IMCAPI/Controllers/ItemController.cs:81)`
- `Controllers.ItemController.MoveChildrenLocked(int id, MoveChildrenRequest request)` ← Controllers.ItemController.MoveChildren(int id, MoveChildrenRequest request)`(IMCAPI/Controllers/ItemController.cs:116)`
- `Controllers.ItemController.DetachChildLocked(int id, int childId)` ← Controllers.ItemController.DetachChild(int id, int childId)`(IMCAPI/Controllers/ItemController.cs:158)`
- `Controllers.ItemController.ApplyAttachmentCount(ItemDTO node, Dictionary<int, int> counts)` ← Controllers.ItemController.Get()`(IMCAPI/Controllers/ItemController.cs:523)`
- `Controllers.ItemController.ReadArchivedAttachments(string? json)` ← Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:453)`
- `Controllers.ItemController.DeleteLocked(IActionResult Response, string?[]? FilePaths)> ItemController.DeleteLocked(int id)` ← Controllers.ItemController.Delete(int id)`(IMCAPI/Controllers/ItemController.cs:310)`
- `Controllers.ItemController.ActivateLocked(int id, CancellationToken cancellationToken)` ← Controllers.ItemController.Activate(int id, CancellationToken cancellationToken)`(IMCAPI/Controllers/ItemController.cs:415)`
- `Controllers.ItemController.JsonBody(object payload)` ← Controllers.ItemController.Get()`(IMCAPI/Controllers/ItemController.cs:529)`
- `Controllers.UserController.ToSummaryAsync(IdentityUser user)` ← Controllers.UserController.CreateUser(CreateUserRequest request, CancellationToken cancellationToken)`(IMCAPI/Controllers/UserController.cs:79)`
- `Controllers.UserController.Pick(string alphabet)` ← Controllers.UserController.GeneratePassword()`(IMCAPI/Controllers/UserController.cs:248)`

## Framework / dynamic calls (unresolved)

These call sites have no in-project target: framework APIs, interface dispatch or dynamic code. Useful to know what a file depends on, not for impact analysis.

- `IMCAPI/Controllers/AttachmentController.cs` — BadRequestObjectResult ControllerBase.BadRequest ×15, Task<bool> IQueryable<Item>.AnyAsync<Item> ×6, OkObjectResult ControllerBase.Ok ×6
- `IMCAPI/Controllers/AuditController.cs` — IQueryable<AuditLog> IQueryable<AuditLog>.Where<AuditLog> ×14, bool string.IsNullOrWhiteSpace ×9, ObjectResult ControllerBase.Problem ×4
- `IMCAPI/Controllers/AuthController.cs` — UnauthorizedResult ControllerBase.Unauthorized ×16, Task<int> DbContext.SaveChangesAsync ×12, ForbidResult ControllerBase.Forbid ×12
- `IMCAPI/Controllers/BaseController.cs` — void ILogger.Log ×38, StatusCodeResult ControllerBase.StatusCode ×14, Type object.GetType ×12
- `IMCAPI/Controllers/ConstantsController.cs` — bool string.Contains ×22, ConflictObjectResult ControllerBase.Conflict ×12, BadRequestObjectResult ControllerBase.BadRequest ×11
- `IMCAPI/Controllers/ImportController.cs` — BadRequestObjectResult ControllerBase.BadRequest ×23, void List<string>.Add ×6, ObjectEnumerator JsonElement.EnumerateObject ×5
- `IMCAPI/Controllers/ItemController.cs` — BadRequestObjectResult ControllerBase.BadRequest ×14, bool string.IsNullOrWhiteSpace ×14, Claim? ClaimsPrincipal.FindFirst ×14
- `IMCAPI/Controllers/LogsController.cs` — void ILogger.Log ×4, BadRequestObjectResult ControllerBase.BadRequest ×4, string Path.GetFullPath ×3
- `IMCAPI/Controllers/OrganizationController.cs` — Task<List<<anonymous type: int id, string label>>> IQueryable<<anonymous type: int id, string label>>.ToListAsync<<anonymous type: int id, string label>> ×1, IQueryable<<anonymous type: int id, string label>> IQueryable<Constants>.Select<Constants, <anonymous type: int id, string label>> ×1, IOrderedQueryable<Constants> IQueryable<Constants>.OrderBy<Constants, int> ×1
- `IMCAPI/Controllers/UserController.cs` — BadRequestObjectResult ControllerBase.BadRequest ×16, IEnumerable<string> IEnumerable<IdentityError>.Select<IdentityError, string> ×8, string string.Trim ×7

## Regenerate

```bash
# after changing code (incremental; add --full to force)
python3 <skill>/scripts/inventory.py sync --root . --lang js
python3 <skill>/scripts/inventory.py sync --root <csharp-project> --lang cs
python3 <skill>/scripts/ai_inventory.py --root .
```

## Coverage & caveats

- Index states: {'ok': 112}. Files not marked `ok` were not analysed.
- In-project call edges resolved: **195** of 1554 call sites (12%). Unresolved ones stay `?`-less and are not guessed.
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
