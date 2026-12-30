# Requirements traceability

[CS-002 decisions](../requirements/decisions.md) govern wording and priority. Read the [original checks](../requirements/verification.md) alongside the [quality gates and supplemental checks](release-quality-gates.md). Short descriptions identify the increment. All conditions in the corresponding decision still apply.

**Reading the matrix.** Each row follows one decision across its releases. P1 also retains P0. The method and evidence columns describe future verification for the applicable increments in order. Later phases require scoped verification before selection. The dependency column identifies inputs to delivery or verification, without prescribing ticket order.

- **Pending** means release implementation has not been established and verification has not run. Existing member chat supplies no release sign-off. Any P2 or P3 part of a mixed row remains deferred.
- **Deferred** identifies future-only work. Its method and evidence are indicative. A dash means no matching original check or scenario. A scenario may support part of a decision only. Use only its released steps in P0.
- AC references identify applicable observations, including partial coverage. The row method covers details beyond the original observation. SV references address the 13 independently identified gaps plus five specific planning or phase gaps. A later AC does not substitute for the earlier increment’s own check. Broad walkthrough ranges do not activate Q40 or Q61.

There are 47 P0 increments and 59 P1 increments across 84 distinct decisions. The [backlog](future-backlog.md) carries 10 P2 and 7 P3 increments, including six future-only decisions.

## Product scope

| ID | Decision | Approved priority | Release increment | Applicable checks | Verification method | Scenario | Dependencies | Evidence expected | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Q1 | Single retailer | P0 | **P0** One support operation | P0-SV-001 | Scope review | — | Portal configuration | Retailer scope record | Pending |
| Q2 | Customer entry | P0 / P2 | **P0** Independent portal<br>**P2** Embedded widget | P0-SV-002 | Open portal directly and submit | E2E-002 | Customer login | Standalone journey capture | Pending |
| Q3 | Customer identity | P0 / P2 | **P0** Registration required<br>**P2** Guest chat | P0-AC-01 | Try registered and guest entry | E2E-001 | Q23 | Access outcomes | Pending |
| Q4 | Support model | P0 / P3 | **P0** Human agents<br>**P3** AI and handover | P0-SV-003 | Trace reply to human assignee | E2E-003 | Q6 | Actor timeline | Pending |

## Conversation lifecycle

| ID | Decision | Approved priority | Release increment | Applicable checks | Verification method | Scenario | Dependencies | Evidence expected | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Q5 | Enquiry details | P0 | **P0** Six categories and optional free-text order | P0-AC-03 | Submit each category and reuse an order on later cases | E2E-002 | Q42 | Input and saved case comparison | Pending |
| Q6 | Work selection | P0 / P3 | **P0** Agent chooses from shared queue<br>**P3** Advanced automatic routing | P0-AC-05 | Select eligible case out of order | E2E-003 | Q36 | Queue and acceptance evidence | Pending |
| Q7 | Customer limit | P0 | **P0** Resume one unfinished case across sessions | P0-AC-04 | Race distinct requests then log in again | CON-002, E2E-008 | Customer identity | One Waiting or Active row | Pending |
| Q8 | Agent limit | P0 / P2 | **P0** Three active across sessions<br>**P2** Configurable capacity | P0-AC-07 | Compete from several tabs | CON-003 | Assignment and agent identity | Active count by agent | Pending |
| Q9 | Offline intake | P0 | **P0** Persist messages without online agents | P0-AC-10 | Submit while unstaffed and reload | E2E-008 | Q74 | Stored transcript comparison | Pending |
| Q10 | Case transitions | P0 | **P0** Cancel Waiting or close Active once | P0-AC-11, P0-AC-12 | Race transitions and check each actor | CON-005, CON-006, E2E-005, E2E-006, E2E-007 | Q30 | State and event counts | Pending |
| Q11 | Finality | P0 | **P0** Closed and Cancelled stay read-only | P0-AC-13 | Attempt send, change and reopen in both states | E2E-006, E2E-007 | Q10 | Rejection and unchanged rows | Pending |

## Messaging

| ID | Decision | Approved priority | Release increment | Applicable checks | Verification method | Scenario | Dependencies | Evidence expected | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Q12 | Message types | P0 / P2 | **P0** Text and server lifecycle events<br>**P2** Images and files | P0-AC-08 | Exchange text and inspect lifecycle authors | E2E-004 | Case events | Two transcripts with actor types | Pending |
| Q13 | Send state | P0 / P1 / P2 | **P0** Sending, Sent after commit, Failed<br>**P1** Read<br>**P2** Device-confirmed Delivered | P0-SV-004, P1-AC-02, P1-SV-001 | Delay and fail saves, then view as recipient in P1 | E2E-004, E2E-016 | Q74, Q15 for Read | State timeline against commit and view | Pending |
| Q14 | Retry identity | P0 | **P0** Keep failed text and retry same ID | P0-AC-09 | Drop acknowledgement and retry manually | CON-004, E2E-009 | Message identity | One stored row and retained input | Pending |
| Q15 | Read trigger | P1 | **P1** Visible selected recipient rendering only | P1-AC-02 | Compare background, presence and visible render | E2E-016 | Recipient identity | Read marker timeline | Pending |
| Q16 | Unread totals | P1 | **P1** Assigned threads only for agents, exclude own and system | P1-AC-02 | Reconcile totals across tabs and refresh | E2E-016 | Q15 | Per-thread and total comparison | Pending |
| Q17 | Recovery | P1 | **P1** Reauthorise, resubscribe and deduplicate | P1-AC-03 | Interrupt transport and exhaust retries | E2E-009 | Q74, Q75 | Recovered IDs and manual retry capture | Pending |
| Q18 | History cursor | P1 | **P1** Newest 30 then older batches of 30 | P1-SV-002 | Scroll a multi-page history and compare anchor | — | Stable history order | Cursor boundaries and scroll capture | Pending |
| Q19 | Typing | P2 | **P2** Typing indicators | — | Later interaction review | — | Live sessions | Future interaction evidence | Deferred |
| Q20 | Immutability | P0 | **P0** No participant edits or retractions | P0-AC-13 | Try changes before and after closure | E2E-006 | Message ownership | Unchanged transcript | Pending |
| Q21 | Live updates | P0 / P1 | **P0** Message and case lifecycle<br>**P1** Read and unread updates | P0-AC-08, P1-AC-02 | Observe both clients through transitions and reads | E2E-002, E2E-003, E2E-004, E2E-005, E2E-006, E2E-016 | Q74 | Timestamped client events | Pending |

## Identity and access

| ID | Decision | Approved priority | Release increment | Applicable checks | Verification method | Scenario | Dependencies | Evidence expected | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Q22 | Roles | P0 | **P0** Customer, Agent and Admin only | P0-AC-02 | Compare allowed roles with provisioned accounts | E2E-013 | Identity store | Role inventory | Pending |
| Q23 | Registration | P0 | **P0** Names, email, password and confirmation | P0-AC-01, P0-AC-02 | Register without dating fields and sign in by email | E2E-001 | Customer portal | Form and login results | Pending |
| Q24 | Provisioning | P0 / P1 | **P0** Customer-only signup and controlled bootstrap<br>**P1** Admin-only Agent creation with one-time activation | P0-AC-02, P1-AC-01 | Inspect bootstrap and attempt privilege elevation, then test invitations | E2E-001 | Q22 | Role and invitation records | Pending |
| Q25 | Login boundaries | P0 | **P0** Separate portals with shared checks | P0-AC-02 | Try both role mismatches | E2E-013 | Q22 | Portal access matrix | Pending |
| Q26 | Session lifecycle | P0 / P1 | **P0** Secure sign-in and logout<br>**P1** Renewal and revocation | P0-AC-01, P1-AC-01 | Exercise sign-out, then renewal and revoked access | E2E-001, E2E-012 | CS-004 session design | Redacted session trace | Pending |
| Q27 | Device isolation | P1 | **P1** Independent logout and global disablement | P1-AC-04, P1-AC-01 | Compare sessions across devices before and after disablement | E2E-012 | Q26 | Session and capacity counts | Pending |
| Q28 | Recovery and activation | P1 | **P1** Verify email, activate, recover, reset and change password | P1-AC-01 | Walk local mail flows | E2E-001 | Controlled mail capture | Redacted lifecycle outcomes | Pending |
| Q29 | Second factor | P2 | **P2** Staff MFA before production, customer optional | — | Future staff access review | — | Production security review | Staff MFA gate evidence | Deferred |
| Q30 | Ownership | P0 | **P0** Preview limits and participant access on HTTP and SignalR | P0-AC-14 | Compare queue, pre-accept and assigned access | E2E-010, E2E-013 | Q22, case identity | Field and subscription denial matrix | Pending |
| Q31 | Admin transcript | P1 | **P1** Audited read without intervention | P1-AC-08, P1-SV-003 | Inspect audit and attempt messaging, takeover and impersonation | — | Q63 | Read event and denial record | Pending |
| Q32 | Role cardinality | P0 | **P0** One business role per account | P0-SV-005 | Check signup and provisioned role counts | — | Q22 | Per-account cardinality | Pending |
| Q33 | Agent state | P1 | **P1** PendingActivation, Active, Disabled and reactivation | P1-AC-06 | Disable during acceptance, then reactivate and check history | CON-008, E2E-012 | Q24, Q27 | Revocations, case owners and lockout distinction | Pending |

## Responsive workspaces

| ID | Decision | Approved priority | Release increment | Applicable checks | Verification method | Scenario | Dependencies | Evidence expected | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Q34 | Desktop layout | P0 / P1 | **P0** List, chat and context<br>**P1** Three panes and compact navigation | P0-AC-15, P1-AC-08 | Walk the desktop workflow at supported widths | E2E-003 | CS-005 prototype | Workspace captures | Pending |
| Q35 | Inbox | P0 / P1 | **P0** Default Inbox with Queue shortcut when Inbox is empty<br>**P1** History and Profile navigation | P0-AC-15, P1-AC-08 | Open empty and occupied Inbox then visit P1 destinations | E2E-003 | Agent session | Navigation recording | Pending |
| Q36 | Queue | P0 / P1 | **P0** Longest current wait first, live changes and automatic open<br>**P1** Category filter and sorting | P0-AC-05, P1-AC-08 | Compare wait order, eligibility, live removals and filters | CON-001, E2E-003, E2E-005 | Q7, Q8 | Queue snapshots and winner view | Pending |
| Q37 | Availability | P1 | **P1** Separate preference, capacity and connectivity | P1-AC-08 | Toggle Away, fill and release slots, disconnect all tabs | CON-003, E2E-011 | Q8, connection tracking | Availability transition log | Pending |
| Q38 | Grace period | P1 | **P1** Five continuous offline minutes then requeue | P1-AC-05, P1-AC-08 | Test before and at expiry including restart | CON-007, E2E-011 | Q37 | Timer, history and revoked access evidence | Pending |
| Q39 | Context | P0 / P1 | **P0** Accepted case and customer details<br>**P1** Status, agent and timestamps | P0-AC-14, P1-AC-08 | Inspect fields before and after assignment | E2E-003, E2E-013 | Q30 | Redacted context comparison | Pending |
| Q40 | Reply aids | P2 | **P2** Quick replies and templates | — | Future composition review | — | Agent workspace | Future workflow capture | Deferred |
| Q41 | Customer home | P0 | **P0** Start or Continue and released links | P0-AC-15, P1-AC-08 | Open with and without existing work, revisit as links ship | E2E-002, E2E-008 | Q7 | Home states | Pending |
| Q42 | Intake | P0 | **P0** Validated form and atomic first message | P0-AC-03 | Test bounds, repeat submit and failed commit | E2E-002 | Transactions | Input retention and paired row counts | Pending |
| Q43 | Waiting view | P0 | **P0** Elapsed wait, Cancel, continued chat and return | P0-AC-11, P1-AC-08 | Leave, return, send and observe acceptance | E2E-003, E2E-005, E2E-008 | Q9, Q10 | State captures without ETA | Pending |
| Q44 | Customer history | P1 | **P1** Own terminal cases, status filter and pages of 10 | P1-AC-08 | Compare newest-first pages and read-only access | E2E-013 | Q11, Q30 | Page and ownership checks | Pending |
| Q45 | Client platform | P0 / P3 | **P0** One responsive Angular app<br>**P3** Native Ionic client | P0-AC-15 | Walk the same web flow at both sizes | E2E-015 | CS-004 platform review | Browser traces | Pending |
| Q46 | Responsive layout | P0 / P1 | **P0** Core flow at all widths<br>**P1** Complete pane layouts | P0-AC-15, P1-AC-08 | Check both sides of each breakpoint with released content | E2E-015 | CS-005 prototype | Width comparison | Pending |
| Q47 | Mobile controls | P0 / P1 | **P0** Released destinations, Back and visible composer<br>**P1** Complete bottom navigation | P0-AC-15, P1-AC-08 | Open keyboard and follow each available destination | E2E-015 | Q46 | Touch navigation capture | Pending |
| Q48 | Parity | P0 / P1 | **P0** Core tasks and no page overflow<br>**P1** Full parity and touch history | P0-AC-15, P1-AC-08 | Compare supported tasks by device | E2E-015 | Q46 | Parity checklist | Pending |
| Q49 | UI foundations | P0 | **P0** Plan Material, SCSS, CDK and custom chat | P0-AC-15, P0-SV-007 | Review migration plan separately from flow smoke | — | CS-004 | Compatibility decision record | Pending |
| Q50 | Usability | P0 / P1 | **P0** Light theme, Australian English and accessible states<br>**P1** WCAG 2.2 AA evaluation | P0-AC-15, P1-AC-08, P1-AC-13 | Review states and keyboard, then audit assistive access | E2E-015 | CS-005 prototype | Manual and automated findings | Pending |

## Administration and reporting

| ID | Decision | Approved priority | Release increment | Applicable checks | Verification method | Scenario | Dependencies | Evidence expected | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Q51 | Admin navigation | P1 | **P1** Six admin destinations | P1-AC-08 | Walk each destination as Admin | — | Q22 | View checklist | Pending |
| Q52 | Overview | P1 | **P1** Today, current load, waits, volume and categories | P1-AC-07 | Reconcile each tile and breakdown with SQL | E2E-014 | Q58, Q66 | Dashboard extracts | Pending |
| Q53 | First response and wait | P1 | **P1** First human reply and assignment from creation | P1-AC-07 | Compare system-only, incomplete and requeued cases | E2E-014 | Assignment intervals | Elapsed values and sample sizes | Pending |
| Q54 | Duration | P1 | **P1** ClosedAt minus CreatedAt for Closed cases | P1-AC-07 | Compare closed-only mean and separate first wait | E2E-014 | UTC timestamps | Duration worksheet | Pending |
| Q55 | Cancellation | P1 | **P1** Creation cohort including post-requeue cancellation | P1-AC-07 | Test late cancellation and empty denominator | E2E-014 | Q10, Q38 | Cohort totals and N/A result | Pending |
| Q56 | Charts and attribution | P1 | **P1** Daily trends and per-agent workload and delay | P1-AC-07 | Reconcile final owner, accepts and replies by interval | E2E-014 | Assignment history | Chart and SQL comparison | Pending |
| Q57 | Date filters | P1 | **P1** Preset and custom ranges up to 90 days | P1-AC-07 | Switch ranges across all report elements | E2E-014 | Q58 | Filter and result captures | Pending |
| Q58 | Business time | P0 / P1 | **P0** Persist UTC<br>**P1** Melbourne local day reporting | P0-SV-008, P1-AC-07 | Inspect stored instants in P0 and test both daylight-saving transitions in P1 | E2E-014 | Clock fixtures | UTC rows and local boundaries | Pending |
| Q59 | Data freshness | P1 | **P1** Live snapshots, 60-second daily KPI refresh and historical reload | P1-AC-07 | Compare event loss, 60-second refresh and filter changes | E2E-014 | Q66 | Timestamped snapshot comparisons | Pending |
| Q60 | Agent administration | P1 | **P1** Search, load, create, edit, disable, reactivate and resend | P1-AC-08, P1-AC-06 | Walk permitted operations and check no hard deletion | E2E-012 | Q33 | Account history | Pending |
| Q61 | Manual reassignment | P2 | **P2** Transfer and administrator unassignment | — | Future transfer review | — | Assignment history | Future access and ownership results | Deferred |
| Q62 | Conversation inspection | P1 | **P1** Search, sort, pages of 20 and read-only history | P1-AC-08 | Exercise all filters, ordering and transcript access | — | Q31 | Server page and detail evidence | Pending |
| Q63 | Audit contents | P1 | **P1** Staff, admin and case events with redaction | P1-AC-08 | Generate Q63 events and inspect mandatory fields and exclusions | — | Staff and case actions | Redacted event matrix | Pending |
| Q64 | Audit integrity | P1 | **P1** Append-only events queryable by Admin | P1-AC-08 | Review mutation surface and query permissions | — | Q63 | API inventory and access results | Pending |
| Q65 | Downloads | P2 | **P2** CSV before other report formats | — | Future export reconciliation | — | Q66 | Future report comparison | Deferred |
| Q66 | Aggregation | P1 / P3 | **P1** SQL Server business aggregates<br>**P3** Dedicated warehouse | P1-AC-07, P1-SV-004 | Review aggregate execution alongside reconciliation | E2E-014 | Relational data | Query and result evidence | Pending |
| Q67 | Chart access | P1 | **P1** Chart.js preference and accessible equivalents | P1-AC-13, P1-SV-005 | Review compatibility and compare data with accessible alternatives | E2E-014 | Q56 | Library review and accessible output | Pending |

## Quality and operations

| ID | Decision | Approved priority | Release increment | Applicable checks | Verification method | Scenario | Dependencies | Evidence expected | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Q68 | Workload | P1 | **P1** Seeded normal load and separate waiting fixtures | P1-AC-11 | Inspect fixture counts and sustained load | — | Isolated environment | Seed manifest and load trace | Pending |
| Q69 | Concurrency | P0 / P1 | **P0** Enforce invariants immediately<br>**P1** Automate eight races | P0-AC-06, P1-AC-09 | Compete for one case and exercise each applicable race | CON-001, CON-002, CON-003, CON-004, CON-005, CON-006, CON-007, CON-008 | Transactional state | Winner, conflict and final counts | Pending |
| Q70 | API latency | P1 | **P1** Warm endpoint P95 limits | P1-AC-11 | Time each operation under normal load | — | Q68 | Endpoint percentile report | Pending |
| Q71 | Live latency | P1 | **P1** Online P95 including persistence | P1-AC-11 | Correlate client actions with rendered updates | E2E-004 | Q68 | Delivery distributions | Pending |
| Q72 | Web performance | P1 | **P1** Vitals, readiness, switching and bundle budget | P1-AC-11 | Measure page and chat timings and compressed JS | E2E-015 | Release client | Separate field and lab reports | Pending |
| Q73 | Availability objective | P3 | **P3** Future production 99.9% SLO only | — | Future production measurement review | — | Production operating model | Future availability evidence | Deferred |
| Q74 | Durability | P0 / P1 / P3 | **P0** Commit before acknowledgement or broadcast<br>**P1** Silent-loss reconciliation<br>**P3** Consider outbox and broker | P0-AC-10, P1-AC-03 | Fail commit then suppress live events without disconnect in P1 | E2E-008, E2E-009 | Persistent message identity | Commit ordering and recovered transcript | Pending |
| Q75 | Reconnect UI | P1 | **P1** Connection states, retry intervals and restoration | P1-AC-03 | Interrupt, exhaust automatic retries and restore manually | E2E-009 | Q17 | Retry timing and restored state | Pending |
| Q76 | Continuity | P1 / P3 | **P1** Isolate migrations, test restore and rollback<br>**P3** Production RPO and RTO drills | P1-AC-17 | Restore backup, compare relationships and test failure handling | — | Isolated database and prior artefact | Recovery report | Pending |
| Q77 | Security | P0 / P1 | **P0** Protect each feature from delivery<br>**P1** Complete audit and dependency checks | P0-AC-14, P1-SV-009 | Review Q77 controls and denial tests, then inspect audit and dependencies | E2E-013 | Identity and secret handling | Redacted security checklist | Pending |
| Q78 | Retention | P1 | **P1** Demo retention and controlled cleanup | P1-SV-006 | Compare aged terminal, active and test fixtures | — | Clock and synthetic data | Cleanup record | Pending |
| Q79 | Telemetry | P1 | **P1** Correlate logs, metrics and traces | P1-SV-007 | Follow requests and failures and inspect label sets | — | Instrumented services | Sanitised telemetry sample | Pending |
| Q80 | Health and alerts | P1 | **P1** Health checks and threshold definitions | P1-SV-008 | Review thresholds against sample signals and budget | — | Q79, cost data | Health and alert review | Pending |
| Q81 | Test tools | P0 / P1 | **P0** Incremental unit, host, SQL, hub and client tests<br>**P1** Browser, accessibility and load tooling | P0-AC-16, P1-AC-10, P1-AC-11 | Review runner inventory and execute applicable suites | E2E-004 | Isolated fixtures | Suite reports | Pending |
| Q82 | Coverage | P0 / P1 | **P0** Baseline legacy and protect changed code<br>**P1** Line targets and critical rules | P0-SV-009, P1-AC-12 | Capture baseline then compare component reports and critical paths | — | Q81 | Coverage and rule mapping | Pending |
| Q83 | Journeys | P0 / P1 | **P0** Core smoke paths<br>**P1** All 16 end-to-end scenarios | P0-SV-010, P1-AC-10 | Run applicable smoke paths then full catalogue | E2E-001, E2E-002, E2E-003, E2E-004, E2E-005, E2E-006, E2E-007, E2E-008, E2E-009, E2E-010, E2E-011, E2E-012, E2E-013, E2E-014, E2E-015, E2E-016 | Synthetic accounts | Per-journey results | Pending |
| Q84 | Compatibility | P0 / P1 | **P0** Desktop and mobile Chromium smoke<br>**P1** Full engine and viewport matrix | P0-AC-15, P1-AC-13 | Run PR smoke then compare browser and accessibility runs | E2E-015 | Q81 | Browser matrix | Pending |
| Q85 | CI | P0 / P1 | **P0** Applicable build checks<br>**P1** Five release jobs | P0-AC-16, P1-AC-14 | Inspect candidate checks, runtime and failures | — | Build and test scripts | Job records | Pending |
| Q86 | Delivery | P1 | **P1** Local Docker, Bicep, separate migrations and manual staging | P1-AC-15, P1-AC-17 | Rebuild and roll back using previous artefact | — | Controlled staging | Deployment and rollback log | Pending |
| Q87 | Demo environment | P1 | **P1** Australia East, single replica and idle recovery | P1-AC-15, P1-AC-16 | Compare deployment with plan and check wake reconciliation | E2E-011 | Q86 | Resource inventory and wake timeline | Pending |
| Q88 | Demo cost | P1 | **P1** Measured monthly usage and shutdown guidance | P1-AC-16 | Reconcile actual charges against forecast | — | Demo billing data | Cost breakdown | Pending |
| Q89 | Architecture boundary | P0 | **P0** Modular monolith | P0-SV-006 | Review module responsibilities | — | CS-004 decisions | Boundary map | Pending |
| Q90 | Documentation | P0 / P1 | **P0** Setup, contribution, agent guidance and current contracts<br>**P1** Complete delivery and evidence records | P0-AC-17, P1-AC-18 | Reproduce clean setup then follow each delivered ID to evidence | — | Versioned instructions | Clone record and release index | Pending |
