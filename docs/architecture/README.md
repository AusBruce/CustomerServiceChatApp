# CS-004 · Solution architecture for review

**Proposed · 30 December 2026 · baseline [8629fb3](https://github.com/AusBruce/CustomerServiceChatApp/commit/8629fb3b32f16d536cb4dc68f376c072e8dbe0ca)**

One retailer, one Angular client and one ASP.NET Core host. An authorised REST operation commits a case change and its evidence to SQL Server. SignalR then tells affected clients what to refresh. A disconnected client can reconstruct its view from the database. This is a design specification. No target capability, performance or deployment has been verified.

## Decision boundaries

The [CS-002 decisions](../requirements/decisions.md), [case rules](../requirements/README.md) and [verification catalogue](../requirements/verification.md) govern behaviour. [CS-003](../releases/README.md) governs delivery. The [audit](../audit/README.md) establishes legacy constraints. All [12 ADRs](../adr/README.md) are Proposed. Earlier audit phase suggestions do not change current priorities.

- **Approved direction** — modular monolith, ASP.NET Core 10, Identity, EF Core and SQL Server, Angular with TypeScript, Material, CDK, SCSS, Signals and RxJS, SignalR, OpenTelemetry, Docker, GitHub Actions, Container Apps, Azure SQL and Bicep.
- **Engineering recommendations** — three production projects, one target context, Identity cookies with live session checks, bounded assignment slots, case-local sequences, REST commands, SignalR hints, in-process reconciliation and SQL reporting. Review the trade-offs and failure modes before implementation.
- **Delivery** — [P0](../releases/p0-walking-skeleton.md) proves an end-to-end synthetic case. [P1](../releases/p1-mvp.md) adds the complete portfolio demonstration. Neither authorises real data. Keep [P2 and P3](../releases/future-backlog.md) optional. Staff MFA is mandatory before real production use.

## Reading and verification map

Use each [release traceability row](../releases/requirements-traceability.md) with the following design entry points. The [quality gates](../releases/release-quality-gates.md) supplement the 35 original criteria with 19 additional observations and evidence guidance. This map preserves every increment within its assigned release.

| Review area | Design evidence | Decisions and verification focus |
| --- | --- | --- |
| Boundaries | [System](system-architecture.md) and [solution structure](solution-structure.md) | Q1–Q4, Q89, Q90. Review single-retailer scope and module references against P0-SV-001 through P0-SV-003 and P0-SV-006. |
| Case ownership | [Domain](domain-model.md), [SQL](database-design.md) and [concurrency](concurrency-strategy.md) | Q5–Q11, Q30, Q32, Q38, Q42–Q44, Q58, Q69, Q78. Prove P0 atomicity and CON-001 through CON-008 by P1. |
| Transport | [API catalogue](api-contracts.md) and [messaging](realtime-messaging.md) | Q9, Q12–Q21, Q71, Q74, Q75. Verify failed sends, retries, read visibility and silent loss including E2E-009 and E2E-016. |
| Staff and customer access | [Authentication](authentication-authorisation.md) and [agent presence](agent-presence.md) | Q22–Q33, Q37, Q38, Q60–Q64, Q77. Exercise role cardinality, deadline races, immediate revocation and audited reads. |
| Browser | [Frontend](frontend-architecture.md) | Q34–Q51, Q60–Q64, Q67, Q72, Q84. Walk all 26 views and desktop/mobile smoke paths. Prototype approval belongs to CS-005. |
| Measures | [Reporting](reporting-architecture.md) | Q51–Q59, Q66–Q72. Reconcile E2E-014 and P1-SV-004/005 with SQL fixtures and accessible outputs. |
| Operations | [Observability and deployment](observability-deployment.md) and [migration](migration-strategy.md) | Q68–Q90. Check framework compatibility, security, coverage, 16 journeys, observability, timed demo, cost and rollback. |

Official technical sources and their review dates are linked where choices are discussed. Use the [migration sequence](migration-strategy.md) for versions and isolation of unsupported checkpoints. Preserve one scoped change, one branch, one independently reviewed PR and manual merge. Require the [existing review gates](../releases/README.md) before implementation or promotion.

## Candidate evidence routing

Use the original [release checks](../requirements/verification.md) and [supplemental definitions](../releases/release-quality-gates.md) unchanged. These are review locations and proposed checks, never recorded results.

| Design area | P0 evidence IDs | Additional P1 evidence IDs | What a reviewer should inspect |
| --- | --- | --- | --- |
| System and boundaries | P0-SV-001, P0-SV-002, P0-SV-003, P0-SV-006 | P1-AC-18 | Retailer scope, entry points, human authorship, module graph and delivered evidence index |
| Identity and access | P0-AC-01, P0-AC-02, P0-AC-14, P0-SV-005 | P1-AC-01, P1-AC-04, P1-SV-003, P1-SV-009 | Session separation, single role, scoped grants, denial matrix, admin access audit and dependency review |
| Case transactions | P0-AC-03, P0-AC-04, P0-AC-05, P0-AC-06, P0-AC-07, P0-AC-11, P0-AC-12, P0-AC-13, P0-SV-008 | P1-AC-05, P1-AC-06, P1-AC-09 | Persisted UTC rows and intervals, races, faults, revocation and deadline orderings |
| Transcript | P0-AC-08, P0-AC-09, P0-AC-10, P0-SV-004 | P1-AC-02, P1-AC-03, P1-SV-001, P1-SV-002 | Two clients, delayed commit, duplicate request, cursor continuity, silent loss and rendered reads |
| UI and reporting | P0-AC-15, P0-SV-007 | P1-AC-07, P1-AC-08, P1-AC-13, P1-SV-004, P1-SV-005 | Material migration record, all logical routes, accessibility and independent SQL totals |
| Test and delivery | P0-AC-16, P0-AC-17, P0-SV-009, P0-SV-010 | P1-AC-10, P1-AC-11, P1-AC-12, P1-AC-14, P1-AC-15, P1-AC-16, P1-AC-17, P1-SV-006, P1-SV-007, P1-SV-008 | Reproducible setup, five jobs, browser and load evidence, recovery, costs, retention, traces and alert definitions |

**Access and retrieval boundary.** P0 permits direct read-only Closed access for the owning customer and final assigned agent, with bounded retrieval of all earlier messages. The proposed 30-row cap is an implementation choice. P1 adds history browsing, automatic upward-scroll pagination and read tracking. See [API contracts](api-contracts.md) and [session clocks](authentication-authorisation.md#ticket-and-session-clocks).

## Product confirmations before affected implementation

No irreconcilable baseline conflict was found. The following choices have observable consequences. Confirm them without silently changing scope.

| Boundary | Proposed interpretation | Consequence or alternative |
| --- | --- | --- |
| Q15–Q18, Q38, terminal history | Advance only through contiguous viewed incoming messages, delaying later receipts across gaps. Scope agent reads by assignment with preceding waiting backlog. Freeze terminal transcript content and allow customer read metadata. | Confirm the delay, earlier agent backlog and terminal unread counts. Individual non-contiguous reads would need additional receipt data. |
| Q26–Q28 | Propose 15-minute access tickets and separate P1 renewal authority inside the seven-day customer or eight-hour staff ceiling with a 30-minute staff idle bound. Require verified customer email for P1 sign-in. | Confirm renewal after ticket lapse or sleep, qualifying activity, existing-user transition and verification resend. |
| Q38, Q87 | A known loss starts an exact five-minute interval. Use last durable observation only for unobserved process death. Attribute delayed expiry to its deadline. | Confirm approximation, reporting timestamps and wake behaviour. Physical execution at zero replicas requires external scheduling or an always-running host. |
| Q42, Q14 | Count user-visible characters consistently for first messages and reference bounds. Use one stable ID per intent. | Confirm counting convention, later message limits and replay expectations after retention expiry. No approved later-message maximum is inferred. |
| Q52–Q59, Q62, Q78 | Use the marked cohorts in [reporting](reporting-architecture.md), including creation-based first-response samples and closure-based duration. | A different time anchor changes totals. Confirm rolling presets, historical filters and presentation of incomplete retention windows. |
| Existing data and operations | Rehearse with synthetic data only. Keep unknown data untouched pending classification. | Approve any mapping or disposal, demonstration mail destination, alert sample minima and spend separately. No production authorisation is implied. |
