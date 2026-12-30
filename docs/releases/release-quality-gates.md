# Release quality gates

These are **future checks**. A release candidate needs evidence against the [original catalogue](../requirements/verification.md), the applicable [decision increments](requirements-traceability.md) and the checks below. The [P0 plan](p0-walking-skeleton.md) maps the first 17 criteria. [P1](p1-mvp.md) retains them and adds 18. The [approved decisions](../requirements/decisions.md) govern all thresholds.

Record release, commit, environment, fixtures, check ID, expected and actual outcomes and redacted evidence links. Identify failures and outstanding evidence explicitly. Missing observations leave the affected increment unverified. Separate sign-off from the evidence record.

## Supplemental verification

The original ACs omit direct references to 13 in-scope decisions. They receive 14 checks because Q13 needs separate P0 and P1 observations. Five further checks cover gaps within existing references (Q49, Q58, Q82, Q83 and Q77). All 19 checks test only existing decisions. They leave the 35 ACs intact.

| Check | Source | Existing observation and gap | Additional observation and evidence |
| --- | --- | --- | --- |
| P0-SV-001 | Q1 | No retailer scope assertion | Review the demo configuration and walkthrough for one retailer and one support operation. Record the scope without requiring tenancy. |
| P0-SV-002 | Q2 | P0-AC-01 exercises login only | Open the customer portal independently of a storefront or widget and record the entry flow. |
| P0-SV-003 | Q4 | P0-AC-08 proves exchange | Trace the service reply to a human agent and distinguish server lifecycle posts. Retain the actor timeline. |
| P0-SV-004 | Q13 | P0-AC-09 checks retry identity | Delay commit, succeed and fail in separate runs. Compare Sending, Sent only after commit and Failed with database outcomes. |
| P0-SV-005 | Q32 | P0-AC-02 tests portal access | Inspect registered and provisioned accounts for exactly one business role each. Repeat after P1 staff creation. |
| P0-SV-006 | Q89 | No architecture assertion | Review the CS-004 boundary map against the delivered modular monolith for identity, conversations, messaging, agents, reporting and audit. Check boundaries without requiring P1 features early. |
| P0-SV-007 | Q49 | P0-AC-15 covers the user journey | Inspect the CS-004 compatibility and migration record for Angular Material, SCSS, CDK and custom chat components. |
| P0-SV-008 | Q58 | P1-AC-07 checks reporting later | Compare persisted case and message instants against known UTC fixtures in P0. |
| P0-SV-009 | Q82 | P1-AC-12 covers final thresholds | Record the legacy coverage baseline and show how changed code is protected without applying P1 percentages early. |
| P0-SV-010 | Q83 | P1-AC-10 covers the full catalogue | Inspect P0 smoke results for the core customer and agent journey without requiring P1-only steps. |
| P1-SV-001 | Q13 | P1-AC-02 measures unread counts | Compare sender-visible Read with actual recipient viewing and stored state. Device-confirmed Delivered stays P2. |
| P1-SV-002 | Q18 | P1-AC-11 measures history latency only | With more than 60 messages, verify the newest 30, older cursor batches of 30, final remainder and preserved scroll anchor. Compare IDs for gaps and duplicates. |
| P1-SV-003 | Q31 | P1-AC-08 includes the transcript view | Read as Admin, match the audit event and confirm no messaging, impersonation or takeover. Record denials. |
| P1-SV-004 | Q66 | P1-AC-07 reconciles figures | Inspect the executed query evidence to confirm SQL Server performs business aggregation. |
| P1-SV-005 | Q67 | P1-AC-13 assesses accessibility | Record the Chart.js compatibility review and compare each chart’s values with a table or text equivalent. The library is a preference. |
| P1-SV-006 | Q78 | No retention assertion | Compare dated synthetic fixtures with demo targets of 90 days for terminal cases, associated messages and audit logs, 30 days for application logs. Verify active cases and transcripts survive, test fixtures are cleaned and controlled cleanup is documented. Review production policy separately. |
| P1-SV-007 | Q79 | No telemetry assertion | Correlate OpenTelemetry logs, metrics and traces for the operations below. Inspect metric labels for prohibited data and retain sanitised samples. |
| P1-SV-008 | Q80 | P1-AC-16 covers measured cost only | Review health checks and alert definitions against every threshold below using sample observations. Document budget-dependent activation separately. |
| P1-SV-009 | Q77 | P0-AC-14 covers unrelated access | Inspect P1 audit and dependency checks and retain redacted results alongside the inherited security controls. |

## Correctness, security and data

| Gate | Release evidence required |
| --- | --- |
| Functional journey | P0 independent desktop and mobile actors, both closure actors and cancellation. P1 covers all [26 logical views](p1-mvp.md) or equivalent capabilities, including the approved history and access rules. |
| Authorisation | From first feature delivery verify HTTPS, hashing, identity, role and ownership checks, HTTP and hub restrictions, input validation, rate limits, lockout, session storage, restricted CORS, redaction and secret handling. Compare preview, accepted, unrelated and former-agent access. Complete audit and dependency review by P1. |
| Transactions and consistency | Inspect database state after failed intake, duplicate requests, commit loss and refresh. Confirm atomic case and first message, no premature acknowledgement or broadcast, stable message identity and UTC history. Compare timestamps, assignment intervals and transcript after P1 requeue and restore. |
| Reliability | P0 keeps failed input for manual retry. P1 reconcile silent loss and missed events, showing Connected, Reconnecting, Disconnected, Restoring and Failed. Retry immediately then after 2, 5, 10 and 30 seconds with slight jitter. Offer manual retry and verify recovery of subscriptions, counters, availability and pending text. |
| Documentation | Reproduce setup from a clean clone. Review contribution and agent instructions, requirements, architecture decisions, API and schema contracts, test strategy, benchmarks, deployment, runbooks, backlog and sprint reviews as delivered. Trace each increment to evidence. |

### Concurrency and journeys

Enforce applicable invariants from P0. P1-AC-09 requires automation of all eight [concurrency exercises](../requirements/verification.md). Capture the initial fixture, competing actions, outcomes and resulting durable state.

| ID | Exercise and expected observation |
| --- | --- |
| CON-001 | 50 eligible agents compete for one case in an isolated race. One success and 49 conflicts. |
| CON-002 | One customer submits 20 distinct create requests. One unfinished case. |
| CON-003 | One free agent attempts 10 simultaneous accepts. At most three active assignments. |
| CON-004 | Submit the same logical message 100 times. One durable message. |
| CON-005 | Cancel against accept. One valid transition. |
| CON-006 | Both close simultaneously. One closure event. |
| CON-007 | Reconnect against grace expiry. Honour the deadline with at most one owner. |
| CON-008 | Disable during acceptance. No active assignment remains with the disabled agent. |

Start with core smoke paths. P1-AC-10 requires all 16 journeys with the outcomes in the original catalogue.

| Group | Required journey evidence |
| --- | --- |
| Entry and exchange | E2E-001 registration and verification, E2E-002 intake, E2E-003 acceptance and reply, E2E-004 live convergence |
| Termination and persistence | E2E-005 cancellation, E2E-006 agent close, E2E-007 customer close, E2E-008 refresh |
| Resilience | E2E-009 reconnect, E2E-010 contested access, E2E-011 offline requeue, E2E-012 disablement |
| Scope and experience | E2E-013 unrelated access denial, E2E-014 SQL reconciliation, E2E-015 mobile support, E2E-016 two-tab read convergence |

## Automated quality and accessibility

- P0 establishes legacy coverage, protects changed code and builds xUnit, WebApplicationFactory, SQL Server Testcontainers, SignalR client and Angular tests incrementally. Include local migrations, unit, database and smoke evidence, basic logging and safe exception handling. P1 adds Playwright, axe-core, k6 for HTTP and a .NET SignalR load harness.
- P1 line coverage targets are 90% domain, 80% application, 75% backend overall, 80% Angular services and 70% Angular overall. Exercise every critical rule explicitly.
- PR smoke uses desktop and mobile Chromium. Expand to Chromium, Firefox and WebKit at 1920×1080, 1440×900, 1280×720, 768×1024, 390×844, 375×667 and 320×568. Supplement with real devices where available.
- Verify single pane below 768 px, two panes with details drawer at 768–1199, compact three panes at 1200–1439 and full three panes at 1440+. Check released feature parity, mobile navigation, keyboard and touch, readable states and no page-wide horizontal scrolling. P1 requires manual and automated WCAG 2.2 AA assessment with no unresolved critical barriers.
- P0 requires applicable established checks. P1 requires five successful candidate jobs covering backend, frontend, integration, E2E/accessibility and quality/security. Plan lightweight documentation checks, caching, parallel jobs, stale-run cancellation and failure evidence. Target under 10 minutes per PR. Run full load separately.

## Performance evidence for P1

| Fixture | Conditions |
| --- | --- |
| Seed | 10,000 customers, 50 agents, 100,000 messages and 10,000 historical cases |
| Normal workload | 100 concurrent customers, **20 concurrent agents**, 200 SignalR connections, 60 active cases and 20 messages/s |
| Waiting population | 200 waiting cases using additional distinct customers, including offline users. Preserve one unfinished case per customer. |
| Assignment race | Separate run and isolated fixture with **50 eligible agents** for CON-001. Exclude expected business conflicts from unexpected errors. |

Use a Release build and fixed seed. Document hardware, database and network. Warm the service, ramp to target and sustain for 15 minutes. Measure cold starts separately. Report mean, P50, P95, P99, maximum and error rate. Keep unexpected errors below 1% under normal load and report expected business conflicts separately.

| Measure | Approved target |
| --- | --- |
| Warm API P95 | Login and overview 800 ms each. Lists, queue, history of 30 and read updates 300 ms each. Create, accept and durable send 500 ms each. 90-day report 2,000 ms. |
| Online end-to-end P95 including persistence | Send-to-render and read updates within 1 second. Queue and assignment within 2 seconds. Live dashboard updates within 3 seconds. |
| Web p75 | LCP ≤2.5 s, INP ≤200 ms, CLS ≤0.1. Separate laboratory and field evidence. |
| Chat and assets | Chat ready ≤2 s, switching P95 ≤500 ms. Initial JS budget 500 KB gzip. |

## Operational evidence for P1

**Observability.** Track HTTP, database, message and delivery latency, connections, queue length, conflicts, reconnects and worker failures. Exclude personal details, bodies and case IDs from metric labels. Define health checks and alerts for 5xx above 2%, save failures above 1% or API P95 above 1 s over 5 minutes with minimum samples, three consecutive database check or worker failures, queue above 50 and spend at 50/80/100%. Paid activation depends on budget.

**Deployment and recovery.** Demonstrate local Docker, manual staging deployment and Bicep rebuild. The plan uses Australia East Container Apps Consumption serving Angular and ASP.NET Core with self-hosted SignalR and Azure SQL. Start with 0.5 vCPU and 1 GiB, maximum one replica. Keep one running for timed acceptance. Idle demo may scale to zero with expiry reconciliation on wake. Isolate migrations, avoid destructive startup, return explicit database errors and avoid blind non-idempotent retries. Test backup, restore and rollback against the retained artefact. Verify counts and relationships.

**Cost.** Target A$15/month for the demo with A$20 as a warning reference. Compare actual usage, shared grants, registry, logs and network spend with projections. Record shutdown and cleanup. Alerts do not cap expenditure.

**Production boundary.** No automatic production deployment on merge in the target process. Production requires human approval, security, staff MFA, privacy and operational review. Local has no SLA. Staging and demo run on demand and may cold start. Future production objectives of 99.9% availability, RPO 5 minutes and RTO 60 minutes belong to P3. Recovery objectives require drills.
