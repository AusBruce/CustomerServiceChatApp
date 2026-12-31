# Dependency-aware delivery roadmap

The [release roadmap](../releases/release-roadmap.md) and [increment matrix](../backlog/requirements-traceability.md) govern scope. The stages below describe outcomes and evidence, with representative ticket IDs. They are not a sequence of weekly commitments. Check individual [hard prerequisites](../backlog/dependencies.md) before selection.

| Delivery stage | Work and exit evidence |
| --- | --- |
| Repository safety and engineering standards | CS-008, CS-009 and CS-015. Review [audit risks](../audit/technical-debt-register.md), safe defaults, review guidance and the compatibility matrix. |
| Local development and legacy stabilisation | CS-010 before CS-013 and CS-014. Establish disposable SQL, safe startup, case-sensitive client builds and functioning tests. Preserve the legacy database under D7. |
| Regression protection and CI | CS-011 and CS-012. Establish observed test discovery, baseline coverage and verification-only PR checks. |
| Framework modernisation | CS-016–022. Apply [migration checkpoints](../architecture/migration-strategy.md) individually, preserve working contracts and rollback options. Proposed versions require compatibility evidence. |
| Modular architecture and persistence | CS-023–027. Prove [module boundaries](../architecture/solution-structure.md), isolated [target schema](../architecture/database-design.md), relational invariants, UTC ordering and safe HTTP failures. |
| Identity and ownership | CS-028–031. Require protected portal sessions, controlled staff provisioning and resource decisions on both transports. |
| Lifecycle and messaging | CS-032–038. Prove atomic intake, restricted queue, assignment races, terminal states, durable idempotent REST commands and authorised SignalR hints. |
| Customer Portal and Agent Dashboard | CS-039–049. Require explicit page approval, then verify responsive Harbour journeys, drafts and the [interaction corrections](../prototype/validation-report.md). Shared non-page primitives can progress on their own prerequisites. |
| P0 walking skeleton | CS-050–052. Verify two participants, legacy isolation and [P0 evidence](../releases/p0-walking-skeleton.md) for 17 original and 10 supplemental checks. |
| P1 identity, reliability and workspaces | CS-053–072. Verify renewal, activation, audit, administration, multi-device recovery, presence deadlines, contiguous reads and complete responsive workspaces. |
| Reporting, security and operations | CS-073–079. Reconcile Melbourne analytics, retention, operational telemetry and alerts. Maintain authorisation and redaction throughout delivery. |
| Quality and performance | CS-080–087 and CS-093–096. Verify all races and journeys, accessibility, responsive parity, coverage, security and integrated performance against [quality gates](../releases/release-quality-gates.md). |
| P1 release readiness | CS-088–092 and CS-097. Rehearse recovery, require explicit staging and budget consent, shut down promptly and verify actual cost separately. Retain P0 plus [18 original and nine supplemental P1 checks](../releases/p1-mvp.md). |

Use [D1–D8](../prototype/product-owner-decisions.md) and the [proposed ADRs](../adr/README.md) without altering their approval status. P0 and P1 are synthetic portfolio releases only. Preserve the [P2 and P3 backlog](../releases/future-backlog.md) for later discovery. Staff MFA, privacy, security and operational approval remain prerequisites for real production use.

## Forecasting

The [estimate baseline](../backlog/estimation.md) is 157 P0 points and 176 additional P1 points. The first seven points already belong to P0. No release date or throughput follows from 333 points. After several completed Sprints, publish the remaining scope, observed range and rolling mean, review waits, known blockers, scope churn and expected developer availability. Compare faster and slower credible throughput scenarios against the remaining estimate and dependency path. Explain assumptions and uncertainty, and withhold a range if observations are too sparse or throughput is zero. Revisit at review.
