# Customer Service Chat App engineering backlog

[Open the Project](https://github.com/users/AusBruce/projects/2) · [Find a ticket](product-backlog.md) · [Trace a requirement](requirements-traceability.md)

CS-006 records the work needed to turn the legacy member application into one retail support operation. The [Epic catalogue](epics.md) groups independently reviewable changes. Start with [prerequisites and decision gates](dependencies.md), then review [relative estimates](estimation.md) and the [Ready](definition-of-ready.md) and [Done](definition-of-done.md) criteria. See [GitHub conventions](github-project.md) and the [publication evidence](publication-report.md).

## Authority and release boundaries

| Input | How to use it |
| --- | --- |
| [CS-001 audit](../audit/README.md) | Check [debt](../audit/technical-debt-register.md), [legacy reuse](../audit/feature-reuse-matrix.md), [baseline failures](../audit/baseline-verification.md), [engineering](../audit/engineering-assessment.md) and [modernisation](../audit/modernisation-recommendations.md). Audit phases describe historical risk, not the release scope. |
| [CS-002](../requirements/README.md) | Keep [Q1–Q90](../requirements/decisions.md), case rules and [original checks](../requirements/verification.md) intact. |
| [CS-003](../releases/README.md) | Follow the [roadmap](../releases/release-roadmap.md), [P0](../releases/p0-walking-skeleton.md), [P1](../releases/p1-mvp.md), [matrix](../releases/requirements-traceability.md) and [quality gates](../releases/release-quality-gates.md). |
| [CS-004](../architecture/README.md) | Preserve the modular monolith and module ownership. All [12 ADRs](../adr/README.md) remain Proposed. Confirm mechanisms and package compatibility before adoption. |
| [CS-005](../prototype/README.md) | Use [Harbour](../prototype/design-system.md), [screen inventory](../prototype/screen-inventory.md), [journeys](../prototype/user-flows.md), [responsive checks](../prototype/responsive-accessibility.md) and [test evidence](../prototype/validation-report.md) with approved [D1–D8](../prototype/product-owner-decisions.md). |

P0 delivers one durable, live case with registered customers and provisioned agents. P1 adds the complete portfolio experience and retains P0 checks. Both use synthetic fixtures. Neither authorises production. The [future catalogue](../releases/future-backlog.md) remains complete, including capabilities specified only at release level. P2 discovery covers product enhancements and **staff MFA required before real production access**. P3 discovery covers advanced integrations, scale and production objectives. Production also requires separate security, privacy and operational review.

## Working agreement

Keep CS identifiers independent of GitHub numbers. Preserve CS-001 through CS-006. CS-007 is a planning placeholder. No iteration, dates, assignees or release commitments are set here. Start a scoped branch from current main for one selected ticket, link one PR to its Issue, attach evidence and request independent review. Merge manually only after review. Put new ideas in discovery with source, value, dependencies and rationale. Record approved changes against IDs, release, consequences and tests before changing scope.

## Maintain the catalogue

[Ticket records](tickets.psv) and [Epic records](epics.psv) are UTF-8 pipe-separated tables with headers. In the ticket table, IDs are zero-padded, requires contains hard ticket suffixes and references contains space-separated source IDs. Success and boundary define the acceptance checks. Proof defines the test and evidence. [Issue URLs](issues.json) are publication identities. [The local validator](backlog.py) joins them with the source matrix and decision gates. Project status is live. Generated planning states describe the initial handoff.

From the repository root with Python 3.10 or newer, run:

```sh
python3 -B docs/backlog/backlog.py --render
python3 -B docs/backlog/backlog.py
```

The first command regenerates only the Epic catalogue, product backlog, estimates and traceability. The second validates without writing. Neither contacts GitHub. To inspect an Issue draft locally, run `cd docs/backlog` and `python3 -B -c 'import backlog as b; print(b.records["CS-034"][1])'`. Review changes before reconciling with GitHub. Never replace live discussions, state or unrelated edits from a snapshot.

To compare the revised publication with GitHub using an authenticated CLI with repository and Project read access, run `python3 -B docs/backlog/reconcile.py` from the repository root. This [read-only check](reconcile.py) detects changes to the handoff snapshot. After delivery begins, inspect drift before deciding whether a difference is expected. No remote state is restored automatically.

## Revision and link checks

The [review boundaries](dependencies.md) separate browser automation, accessibility, performance qualification and staging costs. The [publication report](publication-report.md) compares the reviewed snapshot with this revision. Existing Issue identities remain stable.

Use `python3 -B docs/backlog/backlog.py --draft` before assigning new GitHub URLs. This validates the candidate graph, draft structure and repository documentation paths in memory. It permits missing mappings and skips the generated-file comparison. After recording returned URLs, run the render and validation commands above and the read-only reconciliation.

Issue links now target `main`. Until PR #109 merges, use the [Ready](definition-of-ready.md) and [Done](definition-of-done.md) files in this tree. Verify both live default-branch destinations after merge as described in [GitHub conventions](github-project.md).
