# Dependency and decision gates

The [ticket table](product-backlog.md) lists hard predecessors. The diagrams show selected paths from prerequisite to dependent. Ticket numbers identify work and carry no ordering guarantee. In particular CS-013 and CS-014 precede CS-011. Epic-level external dependencies apply only to the child that names them. No Epic must wait for another Epic in its entirety.

## Establish a safe baseline

```mermaid
flowchart LR
  A["008 Safety"] --> B["010 Disposable setup"]
  B --> C["013 Safe startup"]
  B --> D["014 Client harness"]
  C --> E["011 Baseline tests"]
  D --> E
  E --> F["012 PR verification"]
  G["009 Standards"] --> F
  G --> H["039 Page approval"]
  I["015 Compatibility"] --> J["016 .NET and EF"]
  E --> J
  I --> K["018–022 Angular checkpoints"]
  D --> K
```

The [migration plan](../architecture/migration-strategy.md) starts from one DatingApp solution, a net8.0 API and Angular 17. The [audited baseline](../audit/baseline-verification.md) includes advisory warnings, missing backend tests and broken client expectations. [Program.cs](../../API/Program.cs) writes data on startup. Isolate it before running the host. Use an approved x64 SQL Server engine for real relational checks, including on a development team with arm64 laptops.

Check support, peer dependencies, advisories and rollback at each checkpoint. Review 8→9→10 breaking changes without shipping an intermediate .NET runtime. Progress the Angular CLI and compiler one major at a time with compatible Node and TypeScript. Treat Angular 22 and servicing patches as candidates. No unsupported checkpoint goes into a release. Protect legacy behaviour until replacement and rollback proof. CS-051 removes obsolete paths from the support build only. Physical deletion or conversion of unknown data needs separate approval under D7.

## Deliver a durable P0 case

```mermaid
flowchart TD
  A["024 Identity store"] --> B["025–026 Case and stream constraints"]
  A --> C["028–030 Login and sessions"]
  C --> D["031 Resource decisions"]
  B --> E["032 Atomic creation"]
  D --> E
  E --> F["033–035 Queue and transitions"]
  F --> G["036 Durable send"]
  G --> H["037 Bounded history"]
  G --> I["038 Post-commit hints"]
  I --> J["044 Client stream"]
  H --> K["045 Composer"]
  J --> K
  L["039 Product sign-off"] --> K
  L --> M["042 Portal entry"]
  M --> N["043 Customer intake"]
  K --> O["046 Customer chat"]
  N --> O
```

Use [solution ownership](../architecture/solution-structure.md), the [ERD](../architecture/database-design.md), [state machine](../architecture/domain-model.md), [HTTP contracts](../architecture/api-contracts.md) and [race strategy](../architecture/concurrency-strategy.md) as design inputs. CS-024–026 build additive target migrations. AgentState protects eligibility, Conversation owns current slots and epoch, intervals own historical assignments and Messaging owns immutable posts. The coordinator commits all affected records with one scoped context. Preserve UTC first milestones for P1 at the first P0 write.

Contract review is required at the point of adoption. Resolve concrete DTOs, lock order, indexes, cookie configuration and [subscription checks](../architecture/authentication-authorisation.md) in the owning PR before consumers depend on them. Prove the proposed data types can hold D5 grapheme limits, especially multi-code-unit order references. A 50-unit SQL column alone cannot establish that rule. Treat API waitingRevision as an opaque queue incarnation, stable across message arrivals. Check against [real-time recovery](../architecture/realtime-messaging.md) and [frontend state](../architecture/frontend-architecture.md).

## Recover and report in P1

```mermaid
flowchart LR
  A["054 Renewal"] --> B["058 Last connection"]
  B --> C["059 Expiry and wake"]
  C --> D["062 Disable and release"]
  C --> E["067 Read persistence"]
  E --> F["069 Receipts"]
  F --> G["070 Recovery"]
  E --> H["073 Retention"]
  H --> I["074 Cohorts"]
  I --> J["075 Attribution"]
  J --> K["076 Overview"]
  J --> L["077 Analytics"]
```

Prefer exercising the first P0 release candidate before combining changes in the P1 candidate. This is recommended order for review. Independent work such as the audit schema can start when its own contracts exist. CS-052 and the P1 evidence chain converge at packaging. P1 retains all P0 checks. No P0 work depends on P1 and no MVP work depends on discovery.

## Decision gates

| Blocked ticket | Required evidence before release from Blocked |
| --- | --- |
| CS-039 | Explicit product-owner record covering the five remaining [PR 5 checklist](https://github.com/AusBruce/CustomerServiceChatApp/pull/5) entries. Gate page implementation through CS-042 and CS-045. Shared tokens, compatibility and non-page wiring can proceed independently. |
| CS-055 | Controlled mail destination, resend and existing-account verification transition under D3. No legacy import. |
| CS-065 | Confirm date anchor and any-interval versus current or final agent matching in case search. |
| CS-067 | Confirm prior waiting backlog and terminal customer metadata under D1. Keep the contiguous cursor. |
| CS-074 | Confirm remaining [reporting](../architecture/reporting-architecture.md) sample cohort and rolling-range choices consistent with D6. |
| CS-079 | Confirm alert sample minima and destinations. Paid activation is separate. |
| CS-091 | Written environment, cost and shutdown authority for the future staging exercise. D8 limits current work to local planning. |

The [presence design](../architecture/agent-presence.md) must reconcile overdue transitions before conflicting work after wake. A stopped replica cannot physically run a timer. D4 fixes the known deadline and the last-observation approximation. [Deployment planning](../architecture/observability-deployment.md) keeps timed acceptance on one running replica and separates forecasts from billing evidence.

## Separate P1 evidence gates

Arrows show selected hard prerequisites. See [all predecessors](product-backlog.md) for the omitted feature and infrastructure inputs.

```mermaid
flowchart TD
  B["082 Browser matrix"] --> A["093 Automated accessibility"]
  B --> M["094 Manual accessibility"]
  B --> W["087 Web performance"]
  A --> J["084 CI jobs"]
  F["085 Synthetic workloads"] --> H["086 HTTP"]
  F --> S["095 SignalR"]
  H --> I["096 Integrated qualification"]
  S --> I
  B --> I
  J --> D["091 Authorised staging"]
  M --> D
  W --> D
  I --> D
  D --> C["097 Cost and shutdown"]
  D --> R["092 Release evidence"]
  C --> R
```

- **Browser and access.** CS-082 supplies reusable route fixtures and layout evidence for P1-AC-08. CS-093 and CS-094 can proceed independently from those fixtures. The CI job needs automated checks. Staging also requires manual results. P1-AC-13 needs both, with no unresolved critical barriers. Distinguish unavailable devices from tested devices. Q49 remains the P0 component foundation, inherited by P1 without adding another increment.
- **Performance.** CS-086 and CS-095 share CS-085 data. CS-096 coordinates both with browser observations inside the approved workload. Count sends and connections once. It inherits the HTTP prerequisite formerly linked directly to CS-091. CS-087 retains the separate Q72 gate. Review all measurements against [P1 performance conditions](../releases/release-quality-gates.md).
- **Deployment.** CS-091 stays Blocked pending authorisation. Begin shutdown as soon as smoke checks finish, including failure paths. CS-097 verifies cleanup immediately and reconciles delayed billing separately. CS-092 requires direct evidence from both. Neither a forecast nor the warning threshold establishes actual cost.

## Review boundaries within individual or grouped PRs

| Ticket | Review boundary | Reuse and evidence |
| --- | --- | --- |
| CS-011 | One legacy backend characterisation suite with combined baseline reporting | CS-010 supplies the environment, CS-013 safe startup and CS-014 the repaired Angular harness. Run the existing client checks and publish separate coverage results. |
| CS-066 | One vertical slice for complete, read-only Admin audit search | CS-053 owns persistence. Reuse lifecycle, directory, requeue and transcript writers. Connect only outstanding login, assignment and terminal events and reconcile Q63 exactly once per action, including failure paths. |
| CS-081 | One Playwright integration change for multi-session coordination | Reuse E2E-001 from CS-055, E2E-002–008 and E2E-015 smoke steps from CS-050 and E2E-013 access checks. Extend only missing browser coordination for E2E-009–012 and E2E-016. CS-063 supplies the disablement UI. CS-084 combines these results with reporting’s E2E-014. |

These are planned reuse boundaries. Each ticket must inspect its predecessors’ delivered evidence before adding tests. None implies that the production journeys have passed.
