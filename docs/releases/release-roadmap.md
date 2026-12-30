# Release roadmap

Release numbers label delivery boundaries. The expanded P2 and P3 version labels correspond to v1.1+ and v2+ in [CS-002](../requirements/README.md). Each level retains applicable earlier checks. Future categories carry no commitment to deliver every item.

| Level | Outcome and users | Entry and dependencies | Exit and evidence | Restrictions and outstanding risk |
| --- | --- | --- | --- | --- |
| [P0 · v0.1.0 · Walking Skeleton](p0-walking-skeleton.md) | A registered customer and provisioned agent complete one live case | Frozen scope, controlled local setup, role and case rules, approved prototype before page work | 17 P0 criteria plus evidence for all applicable increments, including transaction and denial records | Synthetic data only. No full administration or deployment. Legacy saves and username routing threaten isolation. |
| [P1 · v1.0.0 · Complete Portfolio MVP](p1-mvp.md) | Customers, agents and admins use full workspaces in a measured demo | Retained P0 behaviour, reliable history, controlled staff lifecycle and isolated demo resources | Re-verify P0, meet 18 additional criteria and applicable gates with measurements and recovery evidence | No production authorisation. Requeue timing, data reconciliation and cloud cost remain risks. |
| [P2 · v1.1.0+ · Product Enhancements](future-backlog.md) | Selected convenience, workflow and control improvements for customers, staff and operators | Identify value, affected MVP contracts and one scoped story per selected feature | Independent evidence, compatibility or versioning, and independent rollback | Optional. Exclude advanced platform expansion. Watch privacy, session and workflow regressions. |
| [P3 · v2.0.0+ · Advanced Platform](future-backlog.md) | Reassess automation, integration and scale for the business and operators | Evidence of value, demand and cost, affected contracts and safety constraints | Fresh design and acceptance criteria before commitment, then evidence against them for delivery | No blanket adoption or fixed vendor. External data, reliability and cost risks require review. |

## Delivery dependencies

```mermaid
flowchart TD
    scope[CS-002 scope and case rules] --> design[CS-004 architecture decisions]
    scope --> prototype[CS-005 prototype approval]
    design --> safe[Isolated data and identity boundaries]
    safe --> caseflow[Atomic intake and exclusive assignment]
    caseflow --> chat[Durable authorised exchange and closure]
    prototype --> pages[Responsive page implementation]
    pages --> core[P0 evidence]
    chat --> core
    core --> history[P1 sessions, requeue and history]
    history --> reports[Audit and reporting reconciliation]
    reports --> demo[P1 measured demo and recovery evidence]
    demo -.-> enhancements[P2 optional enhancements]
    demo -.-> advanced[P3 reassessment]
```

Dependencies describe what evidence relies on. They do not assign sprints. P2 and P3 are outside MVP completion. Staff MFA remains mandatory before real production access even though planned in P2.

## Legacy constraints and interpretation

| Source | Consequence for delivery |
| --- | --- |
| [Current state](../audit/current-state-assessment.md) and [reuse matrix](../audit/feature-reuse-matrix.md) | The Angular SPA and ASP.NET Core host offer reusable foundations. Existing profile fields, likes, pair-based chat, delete flags and roles cannot establish case identity, immutable transcripts or the three approved roles. Preserve history and verify mappings before any transition. |
| [Debt register](../audit/technical-debt-register.md), TD-001 to TD-008 | Review credential handling and deployment, isolate startup writes, establish regression coverage and check endpoint access. A notification before commit would violate Q74. Guard both HTTP and hub paths from their first release. |
| TD-009 to TD-014 and TD-018 | Process-local presence, inferred reads, unbounded history, stale client state and implicit saves demand multi-session, reload and restart evidence. Releasing an assignment cannot depend on a single tab closing. |
| [Engineering assessment](../audit/engineering-assessment.md) and [modernisation advice](../audit/modernisation-recommendations.md) | The legacy missing backend suite and failing client scaffold leave a verification gap. Audit phase labels and candidate technologies were recommendations. CS-002 governs release timing, including P0 case ownership and commit-before-notification. |

**Scope reconciliation.** P1-AC-08 cites ranges that include Q40 and Q61. Its stated outcome is a walkthrough of 26 views or equivalents. Quick replies and manual transfer remain P2. Q86 packages the deployment process in P1 while the P0 boundary already requires local Docker. Q73 and Q76 describe later production objectives. The existing main-push deployment differs from the approved target and cannot serve as evidence of controlled promotion. No irreconcilable product requirement was identified.
