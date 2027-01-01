# Sprint 1 — Repository Safety & Engineering Readiness

**Sprint Goal** — Establish a safe, maintainable and technically validated foundation for incremental modernisation.

| Planning boundary | Value |
| --- | --- |
| Start | Thursday 31 December 2026 at 00:00 Australia/Melbourne |
| Inclusive final calendar date | Wednesday 6 January 2027 |
| Exclusive end | Thursday 7 January 2027 at 00:00 Australia/Melbourne |
| Review point | 6 January, after the last available verification. Reconcile any later activity at the exclusive boundary. |
| Initial capacity | Seven points across three P0 tickets. No historical velocity. |

These are calendar boundaries in AEDT (UTC+11). Record the actual start of work separately. The period spans New Year, so confirm developer and reviewer availability before starting. No previous work receives credit.

## Readiness and suggested order

| Order | Open Issue | Parent Epic | Release | Points | Status | Hard blockers |
| ---: | --- | --- | --- | ---: | --- | ---: |
| 1 | [CS-008 · Repository safety](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) | [EPIC-01](https://github.com/AusBruce/CustomerServiceChatApp/issues/6) | P0 | 3 | Ready | 0 |
| 2 | [CS-009 · Engineering standards](https://github.com/AusBruce/CustomerServiceChatApp/issues/25) | [EPIC-01](https://github.com/AusBruce/CustomerServiceChatApp/issues/6) | P0 | 2 | Ready | 0 |
| 3 | [CS-015 · Compatibility investigation](https://github.com/AusBruce/CustomerServiceChatApp/issues/26) | [EPIC-02](https://github.com/AusBruce/CustomerServiceChatApp/issues/7) | P0 | 2 | Ready | 0 |

All three meet the [Definition of Ready](../../backlog/definition-of-ready.md). The [live check](../github-project-verification.md) confirmed identity, state, labels, estimate, parents and empty predecessor lists against the canonical acceptance and evidence fields. Each has a separate reviewable outcome and no unresolved selection gate. Order is advisory. Safety reduces exposure first, contribution guidance makes later reviews repeatable and compatibility evidence informs migration. No scheduling edges were added.

### CS-008 · Contain configuration risk

**Basis** — Q77, Q90, D8, TD-001 and TD-003. See the [debt register](../../audit/technical-debt-register.md) and [security assessment](../../audit/security-assessment.md). Suggested branch `refactor/CS-008-remediate-repository-secrets-and-verify-deployment`.

- **Scope.** Remove unsafe tracked development, Compose, seed and TLS defaults from the current checkout. Prepare safe local substitutions, ignore local material and document missing-value behaviour. Check deployment isolation without executing the disabled legacy workflow.
- **Boundary and risk.** Removing tracked material cannot invalidate earlier trust. Privately identify affected trust and request owner disposition before reuse. Only a separately authorised owner action can rotate or revoke it. No values, raw findings, history edits, cloud operations or workflow activation. Do not launch a host that may migrate or seed an existing database.
- **Acceptance evidence.** Demonstrate a clean checkout with no usable defaults, ignored replacements, a safe missing-configuration failure and workflow 145985466 still disabled. Attach a redacted tracked-file scan, safe negative test, read-only workflow state and non-sensitive owner acknowledgement. Keep unresolved trust decisions visible and block affected reuse.
- **Independent review.** Check for accidental fallback credentials, secret-bearing logs and unsafe paths in setup instructions. Verify the remediation and owner disposition separately. A rollback must never reinstate exposed defaults.

### CS-009 · Make contributions reviewable

The [owner amendment](../../../CONTRIBUTING.md) supersedes the original PR grouping and merge policy below. Scope and estimates remain unchanged.

**Basis** — Q90 and the guidance portion of P0-AC-17. The [engineering assessment](../../audit/engineering-assessment.md) supplies context. No dedicated TD identifier is assigned. Suggested branch `docs/CS-009-define-engineering-standards-and-contribution-guidelines`.

- **Scope.** Specify branch naming, commits, one ticket per implementation PR, description, scope exclusions, verification evidence, documentation, AI instructions, independent review and manual merge expectations.
- **Boundary and risk.** No branch protection or workflow changes. Avoid requiring irrelevant application tests for documentation or treating future CI as available.
- **Acceptance evidence.** Walk a documentation-only PR and an access-control PR through the proposed contributor and agent instructions. Attach both checklists showing proportionate link and rendering checks for the first and explicit denial evidence for the second.
- **Independent review.** Confirm a new contributor can identify the branch, acceptance checks, reviewer and safe recovery path. Check AI guidance preserves developer accountability. Revise the guidance if either walkthrough yields conflicting instructions.

### CS-015 · Qualify migration checkpoints

**Basis** — Q49, Q89, D7, P0-SV-007 and TD-007. Compare the [baseline](../../audit/baseline-verification.md) with the [migration proposal](../../architecture/migration-strategy.md) and [proposed ADRs](../../adr/README.md). Suggested branch `feature/CS-015-qualify-framework-and-dependency-checkpoints`.

- **Scope.** Compare declared, resolved, installed and target .NET SDKs, ASP.NET Core, EF Core tooling and SQL Server provider compatibility. Check each Angular major from 17 to the supported target, CLI, Material, CDK, TypeScript, Node.js, npm, RxJS and SignalR client/server pairings. Include advisories, transitive peers, licence terms, migration stop conditions and rollback checkpoints.
- **Boundary and risk.** Investigation only. No lockfile or manifest edits, framework upgrades, legacy database access, deployment or claim that proposed patches work. Unsupported intermediate combinations stay isolated. Identify uncertain licence or support decisions for escalation.
- **Acceptance evidence.** Provide dated official references, manifest and lock comparisons, peer constraints, advisory dispositions, reproducible checks and per-checkpoint rollback and stop criteria. Identify unresolved combinations explicitly. A documented incompatibility is a useful result.
- **Independent review.** Reproduce the matrix from the repository and primary sources. Check the proposed toolchain against actual constraints and distinguish supported targets from investigation-only steps. Reject unsupported recommendations before pinning anything.

## Exit and exclusions

Apply the [Definition of Done](../../backlog/definition-of-done.md) per ticket. At review, compare the three outcomes with merged revisions, independent findings and verification records in [tracking](tracking.md). The goal requires safe configuration and deployment isolation, usable reviewed guidance and an evidence-backed compatibility decision. Record gaps honestly even if all points are counted. If work remains, close the timebox with a carry-over decision.

CS-007, historical tickets, Epic containers, additional backlog items, production pages, feature work, dependency changes and Azure operations are outside the commitment. This plan neither starts the selected tickets nor authorises work on existing customer data.
