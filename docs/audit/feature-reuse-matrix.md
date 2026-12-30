# Feature reuse matrix

Source paths are relative to `API` and `client/src/app`. Verified means a source path exists. Actions apply to future tickets only. KEEP preserves a capability subject to regression testing.

| Current responsibility and evidence | Action | Future responsibility | Dependencies and migration risk |
|---|---|---|---|
| Home, sign-up and dating fields · home, register, AccountController.Register | REPLACE | Minimal customer enrolment and controlled staff provisioning | Identity and RegisterDto. Preserve IDs and decide role defaults. |
| Login, restore and logout · nav, AccountService, TokenService | REFACTOR | Customer and agent sessions | JWT, storage and presence. Existing sessions can retain old roles. |
| Profile display/edit and dirty guard · members/member-edit, UsersController, MemberDto | REFACTOR | Contact details and staff identity | Mapping, cache and optional photos. Remove demographic requirements safely. |
| Member discovery, age/gender ordering and cards · member-list, member-card, UserRepository | REPLACE | Authorised customer lookup and queue view | UserParams and pagination. Avoid exposing a public directory. |
| Avatar upload, main selection and deletion · photo-editor, PhotoService | INVESTIGATE | Optional staff avatars | Cloudinary and uploader peers. Check rights, retention and orphan cleanup. |
| Profile gallery · member-detail and ng-gallery | REMOVE | Separate chat from profile tabs | Preserve deep links and chat teardown first. |
| Toggle likes and list IDs · LikesController, LikesService | REMOVE | No service equivalent | AccountService loads IDs on session start. Decouple before removal. |
| Liked, liked-by and mutual lists · lists, LikesRepository.GetUserLikes | REMOVE | Retire reciprocal matching | Directed likes and historical data. No separate matching engine found. |
| Inbox, outbox and unread · MessagesComponent, MessageRepository | REFACTOR | Conversation worklist | Preserve page headers and unread semantics while adding ownership. |
| Private thread and send · member-messages, MessageHub, MessagesController | REFACTOR | Durable case messaging | Pair names, photos, two send paths. Reconcile old history first. |
| Read indicators and delete · MessageService, MessagesController.DeleteMessage | REPLACE | Participant receipts and retention policy | Group heuristics and two flags lose multi-party context. |
| Online indicators and toast · PresenceHub, PresenceService | REFACTOR | Scoped availability and alerts | Tab counts and member links. Online alone cannot establish capacity. |
| Role list/edit · admin/user-management, roles-modal, AdminController | REFACTOR | Audited staff access | Identity policies and claim lifetime. Preserve privilege boundaries. |
| Photo moderation · admin/photo-management, GetPhotosForModeration | INVESTIGATE | Decide whether media review is needed | Placeholder only. No review queue or approval persistence found. |
| Pagination contract · HttpExtensions and paginationHelper.ts | KEEP | Bounded worklists | Test header exposure, casing and page limits. |
| Shared form controls, confirmation and busy feedback · _forms, modals/confirm-dialog, BusyService | KEEP | Common workspace interactions | Verify accessibility and library compatibility. |
| SPA fallback and error views · FallbackController, errors, error.interceptor | REFACTOR | Resilient navigation and safe support errors | Preserve deep links and remove diagnostic details. |
| Sample weather and error exercises · WeatherForecastController, BuggyController, errors/test-errors | REMOVE | Keep diagnostics in tests | Check manual dependencies and links before retirement. |

**Missing in this baseline** — dedicated portal and agent workspace, durable conversation status, queues, assignments, case attachments, human handover, analytics dashboard, AI support and order/inventory adapters. Admin tabs provide limited role management. They do not implement operational reporting.
