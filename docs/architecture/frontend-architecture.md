# Angular client architecture

**Proposal · Q2, Q13–Q18, Q25–Q28, Q34–Q51, Q60–Q64, Q67, Q75, Q84.** One Angular 22 standalone application. [ADR-009](../adr/ADR-009-angular-state.md) explains the state boundary. CS-005 owns visual design and prototype approval before page implementation.

## Composition

Keep `client/src/main.ts` and standalone bootstrap. Use a single HTTP provider chain, lazy route families with loadChildren/loadComponent and role-specific shells. A session initializer resolves the current server session before guarded routes. Route guards improve navigation only. Individual reads and commands always use the [server policies](authentication-authorisation.md).

| Proposed area under client/src/app | Ownership |
| --- | --- |
| core/session, core/http, core/realtime | Session bootstrap, antiforgery, same-origin clients, Problem Details, transport, reconnect and session disposal |
| features/account, customer, agent, admin | Lazy routes, view models, Reactive Forms, role-specific orchestration and filter state |
| features/conversations | Shared authorised case facade, pagination, composer, receipts and per-case signal state |
| shared/ui | Stateless display, Angular Material controls, CDK focus, overlay, layout and shared SCSS tokens |
| shared/contracts | Typed request and response shapes checked against the [API catalogue](api-contracts.md). No secrets or domain decisions. |

**Component boundaries.** ConversationList renders ConversationListItem with UnreadBadge. WaitingQueue consumes strictly limited previews. ChatWindow assembles MessageList, MessageBubble, MessageComposer and ConnectionStatus. CustomerDetails appears only after authorised context retrieval. Admin transcript reuses presentation without composer, participant service or read effects. ConfirmationDialog, ErrorState and LoadingState serve all shells. Use inputs and outputs for view actions. Constrain search and paging to the actor’s server permissions. Show agent activation, reactivation and name edit controls only in the administrator shell. A facade owns I/O and reconciliation.

## Route map

All routes below are browser routes. P0 entries grow with P1 functionality. P1-only routes must stay absent or inaccessible until delivered.

| View | Feature and purpose | Proposed route | First release and guard |
| --- | --- | --- | --- |
| UI-001 | Account · customer login | /login | P0 public |
| UI-002 | Account · registration | /register | P0 public Customer only |
| UI-003 | Account · staff login | /staff/login | P0 public staff entry |
| UI-004 | Account · forgot password | /account/forgot | P1 public |
| UI-005 | Account · reset password | /account/reset | P1 valid action proof |
| UI-006 | Account · email verification | /account/verify | P1 valid action proof |
| UI-007 | Account · activation | /account/activate | P1 invited Agent |
| UI-008 | Customer · home | /customer | P0 Customer |
| UI-009 | Customer · new enquiry | /customer/new | P0 Customer without unfinished case |
| UI-010 | Customer · chat | /customer/chat/:caseId | P0 owner, read-only when terminal |
| UI-011 | Customer · history | /customer/history | P1 Customer |
| UI-012 | Customer · profile | /customer/profile | P1 self |
| UI-013 | Agent · default inbox | /agent/inbox | P0 Agent |
| UI-014 | Agent · queue | /agent/queue | P0 Agent previews |
| UI-015 | Agent · chat | /agent/chat/:caseId | P0 current assignment or final assignee on Closed, read-only after closure |
| UI-016 | Agent · history | /agent/history | P1 Agent |
| UI-017 | Agent · profile | /agent/profile | P1 self |
| UI-018 | Admin · overview | /admin | P1 Admin |
| UI-019 | Admin · agent list | /admin/agents | P1 Admin |
| UI-020 | Admin · create agent | /admin/agents/new | P1 Admin |
| UI-021 | Admin · agent details | /admin/agents/:agentId | P1 Admin |
| UI-022 | Admin · conversation list | /admin/conversations | P1 Admin |
| UI-023 | Admin · transcript | /admin/conversations/:caseId | P1 audited Admin access |
| UI-024 | Admin · analytics | /admin/analytics | P1 Admin |
| UI-025 | Admin · audit logs | /admin/audit | P1 Admin |
| UI-026 | Admin · profile | /admin/profile | P1 self |

## State and failure handling

| Owner | State and rules |
| --- | --- |
| Component Signals | Local busy/error/empty flags, focused panel and keyboard layout. Reactive Forms own validation, submission state and confirmation. |
| Feature services | Immutable signal snapshots keyed by session and case, calculated Start/Continue, effective counts, cursor windows and draft text with stable logical ID. Never merge data across actors. |
| RxJS | Route/filter changes, cancellation, SignalR event buffering, retry timers, focus and visibility. Use switchMap for superseded reads, exhaust duplicate submits and reconcile uncertain writes rather than cancelling and replaying them. |
| Server | Identity and grants, deadlines, history, assignment, read positions, audit and authoritative metrics. No localStorage credentials. |
| URL | Selected authorised route, non-sensitive status/category, sort, page and date presets. Keep personal search terms, order references, action proofs and drafts out of durable URLs. |

A session-scoped connection owner registers handlers before start. Abort starts and retries on logout, remove handlers on disposal and ignore late completions from an earlier session generation. Use takeUntilDestroyed or template subscriptions. Route change releases case subscriptions, cancels old reads and resets selection. Logout stops the transport even when reconnecting, clears stores, drafts and cached queries, and navigates to the correct portal. Independent devices retain their own sessions unless disabled. Renew with a single in-flight request. No automatic unsafe retry. [Recovery and read rules](realtime-messaging.md) cover loss, cursor ordering and cross-tab convergence.

Use relative HTTPS paths and Angular XSRF handling. Map 400 field errors into forms, 401 to session recovery or login, 403/404 to access reset, 409 to refresh and reconciliation, 429 to bounded wait and server failure to a safe trace reference. Always release busy indicators. Retain failed text for a manual retry. A session-ending denial takes precedence over draft recovery.

### Access, recovery and transcript navigation

- **Registration** — UI-002 shows one neutral acknowledgement for every accepted submission. No account-specific message, redirect, automatic sign-in or existence probe. Offer the same sign-in path in both cases. Show only account-independent validation errors.
- **Terminal access** — on closure, UI-010 and UI-015 keep the known case URL, remove write controls and end live participation. Reauthorise both detail and transcript on refresh. Only the owner and final assigned agent retain direct Closed access. On requeue or denial evict former-agent data and reject late responses. UI-011 and UI-016 remain P1 browsing features.
- **Bounded reload** — P0 shows the latest window with an explicit Earlier action while earlier messages remain. Keep the continuation on failure and allow retry. Never label an incomplete transcript as complete. P1 adds automatic upward-scroll paging with anchor preservation. Neither mode advances read state from the latest fetched sequence.
- **P1 reading** — track actual visible incoming items for the selected case and interval. Preserve the first unread gap even if a newer page is rendered. Apply the [contiguous cursor protocol](realtime-messaging.md#read-semantics-for-review) and refresh counts on other tabs without treating a background render as a view.
- **Sleep and expiry** — pause sensitive rendering, socket recovery and writes on wake until the server revalidates the session. Coordinate P1 renewal across tabs and recheck session state before another attempt. Renewing HTTP credentials requires a fresh socket handshake and authorised subscriptions. P0 ticket lapse or P1 renewal denial returns to sign-in. Never replay a pending send automatically.

## Layout and accessibility

Use shared SCSS and Material theming, CDK layout observation for behaviour and CSS for structure. Below 768 px show a single pane, bottom navigation (Home, Chat, History, Profile or Inbox, Queue, History, Profile as released), Back in chat and a composer above the keyboard. At 768–1199 use two panes and a details drawer, 1200–1439 compact three panes, 1440+ full three panes. Keep desktop and mobile task parity without page-wide horizontal scrolling. Restore focus, selection and scroll on touch navigation. Preserve the scroll anchor when prepending older messages. Avoid forcing scroll on every change detection cycle.

Use light theme and Australian English, labelled controls, text status, keyboard focus management, live announcements without duplicate screen-reader output, offline/loading/empty/error states and chart equivalents. P1 requires the [browser and WCAG gates](../releases/release-quality-gates.md). A dedicated store library would duplicate feature ownership today. Reassess only if cross-route effects become difficult to trace or test.
