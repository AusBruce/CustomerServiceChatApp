# REST contracts

**Proposed v1 catalogue** under `/api/v1`. Use HTTPS, JSON, UTC ISO 8601 instants with Z and opaque string representations for bigint IDs and sequences to avoid JavaScript precision loss. Business commands have one entry point. SignalR carries [invalidations](realtime-messaging.md). See [ADR-004](../adr/ADR-004-rest-signalr.md).

## Shared contract

C = authenticated Customer, A = Agent, D = Admin, S = any live signed-in account, Public = no prior session. Every protected operation checks account and session now, plus the resource rule shown. Enforce [CSRF and origin rules](authentication-authorisation.md) on all unsafe browser requests, including login. A dash means no body. DTO names below describe the proposed wire shapes. Reject unknown privileged fields.

All rows inherit 400 invalid input, 401 absent/expired session where protected, 403 wrong role or failed antiforgery, 404 concealed or missing protected object, 409 business conflict, 429 throttled, 500 safe unexpected failure and 503 unavailable store or uncertain outcome as applicable. Return `application/problem+json` with stable type URI, title, status, safe detail, instance without query, code, traceId and field errors when relevant. Examples of codes include CaseAlreadyOpen, StateChanged, CapacityReached and LogicalIdMismatch. No stack traces, recipient details, raw database messages or account enumeration. Return 401/403 directly to API clients without HTML redirects. Set private responses no-store. Never automatically replay unsafe commands after 401 or timeout.

**Pagination** — `Page<T>` contains items and nextCursor or numbered page, pageSize and total for explicitly numbered lists. Bind opaque validated cursors to authorised resource, direction, sort and filters. Repeat permission checks on every page. Use a stable unique tie-breaker. Unknown or mixed cursor parameters give 400. Historical messages seek by case sequence. Queue sorts by current queue entry then CaseId. Live lists can change between pages, so refresh the first page on invalidation.

## Identity and sessions

| Phase | Method and path | Role and ownership | Request DTO and validation | Success DTO, other outcomes | Replay | Q |
| --- | --- | --- | --- | --- | --- | --- |
| P0 | GET /auth/antiforgery | Public, same browser only | — | 204, issue request token cookie | Refresh after identity change | Q77 |
| P0 | POST /auth/register | Public, new Customer only | Register(firstName, lastName, email, password, confirmation), valid and matching | 202 RegistrationAcknowledgement for valid new and existing addresses, 400 account-independent validation only | Same generic outcome even on a uniqueness race, no account changes on duplicate | Q23, Q24 |
| P0 | POST /auth/login/customer | Public, own Customer credentials | Login(email, password), check account and lockout | 200 SessionView and cookie, generic 401 | New independent session on success | Q25, Q26 |
| P0 | POST /auth/login/staff | Public, own provisioned A or D credentials | Login, active staff and lockout checks | 200 SessionView and cookie, generic 401 | New session, P1 audit attempts | Q24–Q26, Q63 |
| P0 | GET /auth/session | S, self only | — | 200 SessionView, 401 | Safe snapshot without extending idle | Q26 |
| P0 | POST /auth/logout | Current session via ticket or P1 renewal credential, self only | — | 204 and clear cookies, 401 if already ended | Repeat leaves session ended | Q26, Q27 |
| P1 | POST /auth/renew | P1 renewal credential, same live session only | —, require antiforgery, check revocation, idle and absolute limits even after ticket lapse | 200 SessionView and fresh ticket, 401 | Same session, no idle or hard expiry extension | Q26, Q27 |
| P1 | POST /auth/verify-email | Public, matching customer challenge | Proof(action reference, protected proof), purpose and expiry | 204, generic 400 | Consume once | Q28 |
| P1 | POST /auth/activate | Public, pending invited A only | Activate(Proof, password, confirmation), invitation bound | 204, 400 invalid | Consume once | Q24, Q28 |
| P1 | POST /auth/forgot-password | Public, requested address only | Forgot(email), valid format and rate limit | 202 generic acknowledgement | New request can supersede prior proof, throttle | Q28 |
| P1 | POST /auth/reset-password | Public, account matching reset challenge | Reset(Proof, password, confirmation), policy | 204, generic 400 | Consume once | Q28 |
| P1 | POST /auth/change-password | S, self only | Change(currentPassword, password, confirmation), verify current | 204, 400 invalid | Reauthenticate after change | Q28 |
| P1 | GET /me | S, self only | — | 200 Profile(name, email, role, account state) | Safe read | Q35, Q41, Q51 |

Propose GET for antiforgery bootstrap only to establish the request token. It neither signs in nor authorises a business change. SessionView contains user ID, role, display name, ticket expiry, absolute expiry and applicable staff idle deadline, never a bearer credential. RegistrationAcknowledgement contains only a fixed neutral message. No account ID, sign-in cookie, redirect or distinguishing headers. Use the [same public registration response](authentication-authorisation.md#public-registration-p0-and-p1) across all account states. P1 mail processing occurs separately. Initial Admin and controlled test staff use explicit bootstrap outside public routes.

## Conversation and message operations

| Phase | Method and path | Role and ownership | Request DTO and validation | Success DTO, other outcomes | Replay | Q |
| --- | --- | --- | --- | --- | --- | --- |
| P0 | POST /conversations | C, self | Create(createId, category, orderReference?, firstMessage: Send), Q5/Q42 limits | 201 CaseDetail with first receipt, 200 matching replay, 409 open or mismatch | Unique customer/createId and original input comparison | Q5, Q7, Q42 |
| P0 | GET /conversations/current | C, own unfinished only | — | 200 CaseDetail or 204 none | Safe resume | Q7, Q41 |
| P0 | GET /queue | A, authorised queue preview only | QueueQuery(cursor?, P1 category and sort), allowed fields | 200 `Page<QueuePreview>` | Refresh live order | Q30, Q36 |
| P0 | GET /inbox | A, own Active only | — | 200 CaseSummary list, at most three | Safe snapshot | Q8, Q35 |
| P0 | GET /conversations/{id} | C owner, current A or final assignee on Closed from P0 | CaseId, reconcile access first | 200 CaseDetail, 404 | Safe snapshot | Q30, Q39, Q43 |
| P0 | POST /conversations/{id}/accept | A, server eligible for Waiting case | Accept(waitingRevision), check slot and revision | 200 CaseDetail with interval ID, 409 stale or capacity | Refresh inbox after uncertainty, no blind repeat | Q6, Q8, Q36, Q69 |
| P0 | POST /conversations/{id}/cancel | C owner, Waiting only | Cancel(waitingRevision) | 200 CaseSummary, 409 state changed | Reload state, never reinterpret as close | Q10, Q11 |
| P0 | POST /conversations/{id}/close | C owner or current A, Active only | Close(assignmentId), current interval | 200 CaseSummary, 409 already closed or stale | One closure only, reload after uncertainty | Q10, Q11 |
| P0 | POST /conversations/{id}/messages | C owner Waiting or Active, A current Active only | Send(clientMessageId, text, assignmentId? required for A), valid UUID and non-blank text | 201 Receipt, 200 matching replay, 409 terminal or mismatch | Same author, case, logical ID and content | Q9, Q12–Q14, Q20, Q74 |
| P0 | GET /conversations/{id}/messages | C owner, current A or final assignee on Closed from P0 | History, bounded P0 continuation or P1 exclusive before/after, never both | 200 MessagePage, 404 if revoked | Safe read, no implicit Read | Q9, Q17, Q18, Q30 |
| P1 | GET /history | C own terminal or A held at final closure | HistoryFilter(status?, page), positive page | 200 `Page<CaseSummary>`, newest first, C size 10 | Safe read | Q35, Q44 |
| P1 | PUT /conversations/{id}/read | C owner or A current, own cursor only | Read(throughSequence, viewedSequences, pageBound, assignmentId? required for A), contiguous viewed incoming prefix only | 200 ReadView, 409 stale interval or gap | Advance validated prefix only, old positions no-op | Q15, Q16 |
| P1 | GET /unread | C own threads or A current assignments only | — | 200 UnreadView(perCase, total, positions) | Refresh across sessions | Q16, Q17 |
| P1 | GET /availability | A self | — | 200 Availability(preference, connectivity, load, effective, version) | Snapshot | Q37 |
| P1 | PUT /availability | A self | Preference(Available or Away, version) | 200 Availability, 409 stale | Same desired value no-op, refresh stale version | Q37 |

**Projection boundaries.** QueuePreview exposes only case ID, display name, category and wait. Supply Waiting preconditions as opaque per-item transport metadata keyed by case ID. Derive them from QueueEpoch, which changes only on entering Waiting. Include the same precondition on the customer’s current Waiting detail. Do not disclose account IDs or contact data in queue metadata. CaseSummary includes ID, status, category, relevant timestamps and current assignment reference if authorised. CaseDetail adds revision, head sequence and participant-safe details, including customer email and optional order reference for accepting agents only after assignment. No staff email to customers. Receipt carries message ID, client ID, case ID, sequence and committed timestamp.

**Direct access and paging.** Both case GETs authorise the owning customer, the current Active agent or the agent whose interval ended in final closure. Direct Closed reads are available from P0 for either closure actor. No earlier agent or agent on a Cancelled case qualifies. Recheck every continuation. Return 404 on lost access. Only P1 offers `GET /history` and its filters.

- P0 proposes a server cap of 30 per response for the known case. Return the latest window in sequence order with `headSequence`, `hasMoreOlder` and `olderCursor` when earlier rows exist. A simple Earlier action passes `cursor` to the same GET. Bind it to case, actor, access scope, captured head and exclusive oldest sequence. Never silently truncate. Reject invalid cursors with 400. Restart from the latest window if a cursor expires.
- P1 uses the Q18 newest 30 and older batches of 30 on upward scroll with position preservation. Support exclusive `beforeSequence` or `afterSequence` with a captured head for forward recovery. Keep older and forward continuations separate.
- MessagePage items include ID, sequence, author label, kind, text or lifecycle code, UTC time and own logical ID when relevant. P1 adds authorised receipt positions and a short-lived protected pageBound covering reader, case, assignment scope and both ends of the served sequence range. The bound proves delivery range only. [Read advancement](realtime-messaging.md#read-semantics-for-review) cannot cross a missing incoming message. ReadView returns accepted position and current counts. A transcript GET never changes read state.

## Administration and reporting

D only, subject to the resource restrictions in every row. Require Q63 audit for staff and business actions as specified. No admin participant commands or subscriptions.

| Phase | Method and path | Role and ownership | Request DTO and validation | Success DTO, other outcomes | Replay | Q |
| --- | --- | --- | --- | --- | --- | --- |
| P1 | GET /admin/agents | D, agent directory | AgentFilter(name/email, state, page), bounded | 200 `Page<AgentSummary>` | Safe read | Q60 |
| P1 | GET /admin/agents/{id} | D, Agent target only | AgentId | 200 AgentDetail including load and version, 404 | Safe read | Q60 |
| P1 | POST /admin/agents | D, new Agent only | Invite(name, email), unique normalised address | 201 pending AgentDetail, 409 duplicate | Reload directory, use explicit resend | Q24, Q60 |
| P1 | PATCH /admin/agents/{id} | D, Agent target | EditName(firstName, lastName, version), names only | 200 AgentDetail, 409 stale | Refresh on version conflict | Q60 |
| P1 | POST /admin/agents/{id}/disable | D, Agent target | StateChange(version), current state | 200 AgentDetail, 409 stale | Already disabled no-op, no duplicate releases | Q33, Q38 |
| P1 | POST /admin/agents/{id}/reactivate | D, disabled Agent only | StateChange(version), check activation history | 200 AgentDetail, 409 stale | No session restoration, refresh result | Q33, Q60 |
| P1 | POST /admin/agents/{id}/resend | D, pending Agent only | Resend(version), throttle | 202 accepted, 409 invalid state | Explicit replacement invalidates prior proof | Q60 |
| P1 | GET /admin/conversations | D, searchable summaries only | CaseFilter(id, email, agent, category, status, date, orderReference, creation/wait sort, page) | 200 `Page<CaseSummary>`, size 20 | Safe read | Q62 |
| P1 | GET /admin/conversations/{id}/transcript | D, audited read of any case | TranscriptQuery(cursor?), authorised and audit available | 200 TranscriptPage with events and intervals, 503 audit unavailable | Each disclosure audited, no read markers | Q31, Q62, Q63 |
| P1 | GET /admin/overview | D, retailer aggregates | — | 200 Overview(asOf, current, today, breakdowns) | Snapshot | Q52, Q59 |
| P1 | GET /admin/analytics | D, retailer aggregates | Range(preset or local dates), ≤90 days | 200 Analytics(range, samples, charts, agent measures) | Snapshot | Q53–Q59, Q66 |
| P1 | GET /admin/audit | D, approved audit fields only | AuditFilter(time, action, actor, cursor), bounded | 200 `Page<AuditSummary>`, redacted | Safe read | Q63, Q64 |

**Administration DTOs.** AgentSummary returns agent ID, name, email, account state and active load. AgentDetail adds availability and an opaque edit version covering account and activation state. Recheck this version after reserving the account. TranscriptPage contains read-only messages, assignment intervals, lifecycle events and next cursor. AuditSummary exposes event ID, actor/role if known, action, resource, result, UTC occurrence and correlation ID. See the reporting dictionary for overview and analysis measures.

Use redacted route templates and suppress query logging for personal filters. No general deletion, role-promotion, message-edit or audit-write routes. See [report definitions](reporting-architecture.md) and [race outcomes](concurrency-strategy.md).
