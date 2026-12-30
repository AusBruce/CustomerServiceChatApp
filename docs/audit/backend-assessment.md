# Backend assessment

Paths below are under `API/`. The Web SDK project has useful internal boundaries, with most workflow decisions still in transport handlers.

## Request and persistence boundaries

1. `Program.cs` calls `Extensions/ApplicationServiceExtensions.AddApplicationServices` and `IdentityServiceExtensions.AddIdentityServices`. Controllers, AutoMapper assembly scanning, CORS, SQL Server, Identity and SignalR share one host. Context, three repositories, unit of work, photo/token services and activity filter are scoped. PresenceTracker is singleton.
2. Exception middleware wraps CORS, authentication, authorisation, default/static files, controllers, hubs and SPA fallback. `BaseApiController` supplies API conventions, controller-name routes and `LogUserActivity`. The latter resolves IUnitOfWork from request services **after** action execution, loads the authenticated user, updates LastActive and saves all pending tracked changes. Even a read can write. A failed activity save can also mask the action result.
3. `Program.cs` separately migrates, deletes connection rows and calls `Data/Seed.SeedUsers` before serving. A caught migration/setup exception is logged and execution continues. Separate deployment migrations, explicit development seed and readiness checks before adding replicas.
4. `Data/UnitOfWork.Complete` delegates to SaveChangesAsync and returns whether rows changed. It shares one context across repositories. No explicit transaction spans multiple saves, role edits, external image operations or hub sends. An unchanged profile can reach the failure response in `UsersController.UpdateUser`. Test no-op semantics.

## Responsibility and test seams

| Source | Verified behaviour | Consequence and next step |
|---|---|---|
| `Controllers/AccountController.cs`, `AdminController.cs` | Identity calls, validation, role changes and response construction. Role additions precede removals in separate calls. | Test partial failure and define atomic role-change semantics. Keep token issuance behind ITokenService. |
| `Controllers/UserController.cs` (UsersController), `Services/PhotoService.cs` | Profile writes, ownership checks, main selection, Cloudinary upload/crop/delete before local save. | IPhotoService is a useful fake boundary. Reconcile remote success with local failure. |
| `Controllers/MessagesController.cs`, `SignalR/MessageHub.cs` | Duplicate sender/recipient validation and Message creation, different notification and read effects. | Extract one send operation with caller identity, access checks and a commit result. Keep HTTP and SignalR as adapters. |
| `Data/*Repository.cs`, `Interfaces/IUnitOfWork.cs` | Repositories own projections and queries. Unit of work exposes all three plus change tracking. | Consumers depend on unrelated capabilities. Keep shared saves where useful, inject narrower operations for isolated features. Avoid another generic CRUD layer. |
| `DTOs`, `Helpers/AutoMapperProfiles.cs` | RegisterDto annotations and API model validation, string-to-DateOnly parsing, age, main-photo projections and UTC kind assignment. | Test invalid dates, absent main photos, nullable wire fields and date conversion. Setting DateTime kind alone does not convert clock time. |
| `Middleware/ExceptionMiddleware.cs`, `Errors/ApiException.cs` | Logs exceptions and writes JSON 500. Controllers also return strings and Identity errors. | Standardise safe error contracts with trace IDs. Verify UI handling against each status. |

EF and network operations generally use async/await. `MessageRepository.GetMessageThread` materialises unread rows synchronously and `BuggyController` uses synchronous Find. No end-to-end CancellationToken propagation from request abort or hub disconnect through repositories. Start with long reads, then define cancellation boundaries around committed sends.

Constructor injection aids isolation, but static presence reads bypass DI and filter service location obscures saves. The existing project can support cohesive account, conversation and media modules. Independent deployments or separate command and query infrastructure have no measured justification here. See [query details](database-assessment.md) and [message semantics](signalr-assessment.md).
