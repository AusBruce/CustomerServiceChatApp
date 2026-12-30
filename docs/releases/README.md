# CS-003 · MVP scope freeze and release definition

**Decision for review** — accept this packaging of the frozen [CS-002 scope](../requirements/README.md) at `f34a27e7b119a41203de8186018e4901b1b412e3`. The portfolio MVP ends at P1. Neither demonstration authorises use of real customer data.

| If you need to… | Read |
| --- | --- |
| Decide what can ship and in what order | [Release roadmap](release-roadmap.md) |
| Demonstrate one durable customer case | [P0 · Walking Skeleton](p0-walking-skeleton.md) |
| Assess the complete portfolio demonstration | [P1 · Complete Portfolio MVP](p1-mvp.md) |
| Classify a request beyond the MVP | [P2 and P3 future backlog](future-backlog.md) |
| Locate a decision, increment, dependency or proposed proof | [Requirements traceability](requirements-traceability.md) |
| Review a candidate against targets and evidence | [Release quality gates](release-quality-gates.md) |

The [90 approved decisions](../requirements/decisions.md) and [verification catalogue](../requirements/verification.md) remain authoritative. The [CS-001 audit](../audit/README.md) informs delivery risk. All release checks are prospective.

## Governance

| Decision | Meaning | Evidence |
| --- | --- | --- |
| Requirements approved | Product owner fixed scope and priority in CS-002 | Decision IDs, case rules and original checks |
| Implementation complete | A scoped change has been delivered | Reviewed change, commit and relevant tests |
| Verified | Observed behaviour meets the applicable increment | Candidate, environment, expected and actual outcomes, evidence links |
| Release approved | A separate decision accepts the evidenced candidate for its stated environment | Reviewed gates, remaining risks and recorded approval |

Use one clearly scoped ticket, one dedicated branch and one independently reviewable PR. Specify acceptance criteria, include relevant automated tests or verification evidence and exclude unrelated changes. Obtain independent review before manual merge. Record a new idea in the future backlog with value, source, dependencies and reason for deferral. For a scope change, record product approval, affected Q IDs, release, consequences and revised tests before changing the baseline.

**Before any manual merge**, review the legacy main-push Azure deployment and credential handling separately. A documentation merge can initiate deployment. This ticket changes neither control.

## Ownership after this review

- CS-004 owns architecture, exact versions, authentication transport, migration and implementation choices.
- CS-005 owns the interactive desktop, tablet and mobile prototype. Obtain approval before implementing pages.
- CS-006 owns detailed backlog refinement. CS-007 owns sprint planning.

No release artefacts, implementation tickets or delivery dates are created here.
