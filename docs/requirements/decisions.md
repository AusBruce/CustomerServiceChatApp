# Approved decisions

See the [scope and case rules](README.md) and [verification catalogue](verification.md). **Performance, cost and coverage figures are targets.**

## Product scope

| ID | Release | Decision |
| --- | --- | --- |
| **Q1** | P0 | Single retailer with one support operation. Multi-tenancy is outside MVP. |
| **Q2** | P0 / P2 | Launch an independent customer portal. Defer the embedded commerce widget to P2. |
| **Q3** | P0 / P2 | Require registered customers for MVP. Guest conversations start in P2. |
| **Q4** | P0 / P3 | Start with human agents. Defer AI replies, assistance and handover to P3. |

## Conversation lifecycle

| ID | Release | Decision |
| --- | --- | --- |
| **Q5** | P0 | Choose Order Enquiry, Shipping & Delivery, Returns & Refunds, Product Enquiry, Store Enquiry or General Enquiry. Optional order reference is free text without external lookup. |
| **Q6** | P0 / P3 | Agents choose from a shared queue. Automatic rotation, least-busy and skill routing belong to P3. |
| **Q7** | P0 | At most one Waiting or Active conversation per customer across tabs and devices. Resume it after login. |
| **Q8** | P0 / P2 | At most three Active assignments per agent across all sessions. Defer configurable capacity to P2. |
| **Q9** | P0 | Accept messages while no agent is online. Persist them for later service. |
| **Q10** | P0 | Customers cancel Waiting. Customer or assigned agent closes Active. Resolve races once. |
| **Q11** | P0 | Closed and Cancelled are terminal and read-only. New enquiries require a new conversation. |

## Messaging

| ID | Release | Decision |
| --- | --- | --- |
| **Q12** | P0 / P2 | Support text and server-generated lifecycle messages. Defer images and files to P2. |
| **Q13** | P0 / P1 / P2 | P0 shows Sending, Sent after commit and Failed. Add Read in P1 and device-confirmed Delivered in P2. |
| **Q14** | P0 | Keep failed text on screen. Retry manually with the same message identity. A lost acknowledgement must never create a second record. |
| **Q15** | P1 | Mark incoming messages read only when rendered for the recipient in the visible, selected conversation. Presence alone never marks them read. |
| **Q16** | P1 | Show per-thread and total unread counts. Exclude own and system messages. Agents count assigned threads only. Survive refresh and synchronise read positions across windows. |
| **Q17** | P1 | Reconnect, reauthorise, resubscribe, fetch missing messages and merge without duplicates. Offer manual retry after exhaustion. |
| **Q18** | P1 | Load the newest 30 messages, then older batches of 30 by cursor on upward scroll. Preserve scroll position. |
| **Q19** | P2 | Defer typing indicators. |
| **Q20** | P0 | No participant may edit or retract sent messages. |
| **Q21** | P0 / P1 | P0 propagates message receipt, conversation creation, assignment, closure and cancellation. P1 adds read and unread-count updates. These describe outcomes, without mandating separate hub methods. |

## Identity and access

| ID | Release | Decision |
| --- | --- | --- |
| **Q22** | P0 | Customer, Agent and Admin are the only MVP roles. |
| **Q23** | P0 | Register using first name, last name, email, password and confirmation. Authenticate by email and password. No dating fields, phone or photo required. |
| **Q24** | P0 / P1 | Public signup creates Customer only. Bootstrap the first Admin and controlled test staff in P0. In P1 only Admin creates Agents with one-time activation. No self-promotion or UI creation of Admin. |
| **Q25** | P0 | Separate customer and staff login pages with shared identity checks. Reject role and portal mismatches. |
| **Q26** | P0 / P1 | Secure login and logout from P0. P1 supports renewal and revocation. Candidate access token lifetime 15 minutes, customer maximum session 7 days, staff 8 hours with 30-minute inactivity timeout. CS-004 selects the mechanism. |
| **Q27** | P1 | Allow multiple devices and tabs. Logging out one independent session leaves others active. Disabling an account revokes all. |
| **Q28** | P1 | Verify email, activate staff, recover, reset and change passwords. Local mail capture is sufficient for tests. |
| **Q29** | P2 | Require staff MFA before real production access even if scheduled later. Customer MFA remains optional. |
| **Q30** | P0 | Enforce resource ownership in HTTP and SignalR. Queue previews expose only ID, display name, category and wait. Accepting unlocks that case, email and order reference. Deny access to unrelated cases. |
| **Q31** | P1 | Admin may read any conversation with an audit record. No messaging, impersonation or takeover. |
| **Q32** | P0 | Exactly one business role per account. |
| **Q33** | P1 | Support PendingActivation, Active and Disabled. Track temporary lockout separately. Disable immediately revokes access and requeues unfinished assignments. Preserve closed history and allow reactivation. |

## Responsive workspaces

| ID | Release | Decision |
| --- | --- | --- |
| **Q34** | P0 / P1 | Start with usable desktop list, chat and customer context. Complete the three-pane workspace with compact global navigation in P1. |
| **Q35** | P0 / P1 | Open Inbox by default with a Queue shortcut when empty. Complete navigation with History and Profile in P1. |
| **Q36** | P0 / P1 | Show longest current wait first. Allow free selection, live additions and removals, server eligibility checks and automatic opening after acceptance. P1 adds category filtering and sorting. |
| **Q37** | P1 | Default to Available. Away blocks new work but permits existing replies. Busy at capacity, then restore prior preference. Offline when all connections end. Keep connectivity, preference and capacity distinct. |
| **Q38** | P1 | After five continuous minutes with no agent connection requeue still-active cases, preserve transcripts, notify, revoke prior access and reconcile expired timers after restart. Reconnect in time retains assignment. |
| **Q39** | P0 / P1 | Show name, email, case ID, category and optional order reference after acceptance. Complete status, current agent, creation and assignment times in P1. |
| **Q40** | P2 | Defer quick replies and templates. |
| **Q41** | P0 | Home shows Start or Continue, current state and links to available features. Suppress duplicate creation. Add unread, history and profile links as those features ship. |
| **Q42** | P0 | Use a dedicated form. Require category and a non-blank message of 1–2,000 characters. Limit optional order reference to 50 characters. Disable repeat submit, retain failed input and commit the case and first message atomically. |
| **Q43** | P0 | Waiting shows elapsed time, status and Cancel. Allow further messages, page exit and return. Switch to Active on acceptance. No queue-position or ETA promise. |
| **Q44** | P1 | Show own terminal history newest first, 10 per page, filter by status and open a read-only transcript. |
| **Q45** | P0 / P3 | One responsive Angular web app. Defer native Ionic delivery to P3. |
| **Q46** | P0 / P1 | Support widths below 768 px as single pane, 768–1199 as two panes with details drawer, 1200–1439 as compact three panes and 1440+ as full three panes. |
| **Q47** | P0 / P1 | Mobile bottom navigation exposes Home, Chat, History and Profile for customers or Inbox, Queue, History and Profile for agents as released. In chat provide Back and keep the composer visible above the keyboard. |
| **Q48** | P0 / P1 | Match desktop and mobile capabilities at each release. Avoid page-wide horizontal scrolling. Support touch history navigation. |
| **Q49** | P0 | Plan Angular Material, SCSS and CDK with custom chat components. Confirm versions and migration in CS-004. |
| **Q50** | P0 / P1 | Use a light enterprise theme and Australian English. Include loading, empty, offline and error states, keyboard access, text status labels and screen-reader support. Target WCAG 2.2 AA by P1. |

## Administration and reporting

| ID | Release | Decision |
| --- | --- | --- |
| **Q51** | P1 | Admin navigation covers Overview, Agents, Conversations, Analytics, Audit Logs and My Profile. |
| **Q52** | P1 | Show today's new cases, current waiting customers, active cases, available agents, today's average first response and today's closures. Include workload, longest waits, volume and category breakdowns. |
| **Q53** | P1 | First response runs from creation to first human agent reply. First wait runs to first assignment. Ignore system posts and exclude missing endpoints from averages. Show sample sizes. Use elapsed time across requeues. |
| **Q54** | P1 | Average conversation duration uses ClosedAt minus CreatedAt for Closed cases. Show mean time to first assignment separately. Closing does not establish resolution. |
| **Q55** | P1 | Cancellation rate is cancelled cases divided by all cases created in the same period. Include cancellations after requeue. Empty denominator displays N/A. Results can change until cases terminate. |
| **Q56** | P1 | Chart daily creation volume, categories, status distribution and daily mean first response. Per agent show successful accepts, closures attributed to final assignee, current active load and mean delay from assignment to that agent's first reply. |
| **Q57** | P1 | Support Today, Yesterday, Last 7 Days (default), Last 30 Days and custom ranges up to 90 days. Refresh applicable KPIs, charts and tables together. |
| **Q58** | P0 / P1 | Persist UTC from P0. Report in Australia/Melbourne using DD/MM/YYYY and half-open local day boundaries with daylight saving in P1. |
| **Q59** | P1 | Live waiting, active, available and workload updates. Reconcile against an authoritative snapshot and refresh daily KPIs every 60 seconds. Historical analytics load on entry or filter change. Allow manual refresh. |
| **Q60** | P1 | List, search by name/email, filter by account state, inspect load, create, edit name, disable, reactivate and resend activation. No hard delete. |
| **Q61** | P2 | Defer manual transfer and administrator unassignment. Only disablement and sustained disconnection trigger automatic requeue in MVP. |
| **Q62** | P1 | Filter by ID, email, agent, category, status, date and order reference. Sort by creation or wait. Page 20 server-side. Show transcript, system events and assignment history read-only. |
| **Q63** | P1 | Audit staff login success/failure, agent creation, disablement, reactivation, profile edit, activation resend, admin transcript access, assignment, requeue, closure and cancellation. Record ID, actor and role when known, action, resource, UTC time, result and correlation ID. Exclude secrets and message bodies. |
| **Q64** | P1 | Audit events are append-only and queryable by Admin. Provide no ordinary update or delete endpoint. |
| **Q65** | P2 | Defer report downloads. Prioritise CSV before further formats. |
| **Q66** | P1 / P3 | Aggregate business data in SQL Server. Defer a dedicated warehouse to P3. |
| **Q67** | P1 | Prefer Chart.js subject to compatibility review. Supply accessible data tables or text equivalents. |

## Quality and operations

| ID | Release | Decision |
| --- | --- | --- |
| **Q68** | P1 | Seed 10,000 customers, 50 agents, 100,000 messages and 10,000 historical cases. Exercise 100 concurrent customers, 20 agents, 200 SignalR connections, 60 active cases and 20 messages/s. Test 200 waiting cases with additional distinct customers, including offline users. |
| **Q69** | P0 / P1 | Enforce invariants from the first feature. Automate all eight races in the verification catalogue by P1. |
| **Q70** | P1 | Warm API P95 limits in ms are login 800, lists, queue, history of 30 and read updates 300 each, create, accept and durable send 500 each, overview 800 and 90-day report 2,000. |
| **Q71** | P1 | P95 online send-to-render and read updates within 1 second, queue and assignment within 2 seconds, dashboard live updates within 3 seconds. Include persistence in end-to-end time. |
| **Q72** | P1 | Target p75 LCP ≤2.5 s, INP ≤200 ms and CLS ≤0.1. Chat ready ≤2 s, switching P95 ≤500 ms. Initial JS budget 500 KB gzip. Separate laboratory and field results. |
| **Q73** | P3 | Production SLO 99.9% availability. Local has no SLA. Staging and demo run on demand and can cold start. |
| **Q74** | P0 / P1 / P3 | P0 persists before acknowledgement or broadcast. P1 reconciles missed events even without a disconnect. P3 considers transactional outbox and broker delivery. |
| **Q75** | P1 | Show Connected, Reconnecting, Disconnected, Restoring and Failed. Retry immediately then after 2, 5, 10 and 30 seconds with slight jitter. Recover subscriptions, unread counts, availability and pending text. Offer manual retry. |
| **Q76** | P1 / P3 | Isolate migrations, avoid destructive startup, test backup, restore and rollback in P1. Verify counts and relationships. Return explicit database errors and avoid blind non-idempotent retries. Future production RPO 5 minutes and RTO 60 minutes require drills. |
| **Q77** | P0 / P1 | Protect HTTPS, password hashing, identity, role and resource checks, hub access, validation, rate limits, lockout, session storage, restricted CORS, redaction and secrets from relevant feature delivery. Complete auditing and dependency checks by P1. Staff MFA gates production. |
| **Q78** | P1 | Demo retention targets are 90 days for terminal cases, associated messages and audit logs, 30 days for application logs. Preserve active cases and transcripts. Clean test fixtures after use. Document controlled cleanup and review production policy separately. |
| **Q79** | P1 | Correlate structured logs, metrics and traces with OpenTelemetry. Track HTTP, database, message and delivery latency, connections, queue length, conflicts, reconnects and worker failures. Never use personal details, bodies or case IDs as metric labels. |
| **Q80** | P1 | Define health checks and alerts for 5xx above 2%, save failures above 1% or API P95 above 1 s over 5 minutes with minimum samples, three consecutive DB check or worker failures, queue above 50 and spend at 50/80/100%. Paid activation depends on budget. |
| **Q81** | P0 / P1 | Build xUnit, WebApplicationFactory, SQL Server Testcontainers, SignalR client and Angular tests incrementally. Add Playwright, axe-core, k6 for HTTP and a .NET SignalR load harness by P1. |
| **Q82** | P0 / P1 | Baseline legacy coverage, protect changed code and reach line coverage of 90% domain, 80% application, 75% backend overall, 80% Angular services and 70% Angular overall by P1. Explicitly exercise every critical rule. |
| **Q83** | P0 / P1 | Start with core smoke journeys. Complete all 16 end-to-end scenarios in the verification catalogue by P1. |
| **Q84** | P0 / P1 | PR smoke tests use desktop and mobile Chromium. Expand to Chromium, Firefox and WebKit at 1920×1080, 1440×900, 1280×720, 768×1024, 390×844, 375×667 and 320×568. Supplement with real devices where available. |
| **Q85** | P0 / P1 | Grow build checks into five jobs covering backend, frontend, integration, E2E/accessibility and quality/security. Use lightweight docs checks, caching, parallel jobs, stale-run cancellation and failure evidence. Target under 10 minutes per PR. Run full load separately. |
| **Q86** | P1 | Local Docker, manual staging deployment and future human-approved production. Use Bicep, separate migrations, retain the previous artefact and rehearse rollback. No automatic production deployment on merge in the target process. |
| **Q87** | P1 | Plan Australia East Container Apps Consumption serving Angular and ASP.NET Core with self-hosted SignalR and Azure SQL. Start at 0.5 vCPU and 1 GiB, maximum one replica. Keep one running for timed acceptance. Allow zero for idle demo with expiry reconciliation on wake. |
| **Q88** | P1 | Target A$15/month for the demo with A$20 as a warning reference. Verify actual usage, shared grants, registry, logs and network spend. Document shutdown and cleanup. Alerts do not cap spend. |
| **Q89** | P0 | Use a modular monolith with boundaries for identity, conversations, messaging, agents, reporting and audit. CS-004 owns implementation choices. |
| **Q90** | P0 / P1 | Maintain setup, contribution and agent instructions, requirements, architecture decisions, API and schema contracts, test strategy, benchmarks, deployment, runbooks, backlog and sprint reviews as work ships. |
