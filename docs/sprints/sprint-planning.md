# Sprint selection and adjustment

Use a seven-calendar-day window in Australia/Melbourne. Begin with available developer time, independent review availability, holidays and any external decision lead time. The initial seven-point assumption covers implementation, tests, documentation and review. There is no historical velocity and no conversion between points and hours.

## Select a goal and scope

1. Review the [roadmap](release-roadmap.md), actual outcomes and unfinished work. Write one demonstrable goal.
2. Compare [Sprint Planning](https://github.com/users/AusBruce/projects/2/views/10) with live Issues and [hard dependencies](../backlog/dependencies.md). Recheck the [Ready checklist](../backlog/definition-of-ready.md), including role or data contracts, approval, risks, review size, estimate and measurable tests. An item in a filtered view still needs this check.
3. Require landed predecessors for completion. Identify [provisional stacks](../../CONTRIBUTING.md) explicitly. For proposed within-period sequencing, record the prerequisite, fallback and risk explicitly. Never silently substitute work or remove blockers. Prefer fewer complete changes over optimistic loading.
4. Freeze the original ticket IDs and estimates in the [plan template](templates/sprint-plan.md). Set only the approved implementation items’ Sprint field. Keep them Ready until work actually starts. Check count, total and exclusions with a fresh read.
5. Use a short progress note when state changes. Review evidence and capture one practical improvement at the end. A standing daily meeting is unnecessary.

## Adjust scope transparently

When the goal is reached early, first confirm merged work and outstanding verification. Reassess developer and reviewer capacity. Check the next goal-relevant candidate, its estimate, predecessors and readiness. Obtain owner approval for any addition or removal. Record the timestamp, rationale, approver, affected ticket, points and revised total in [tracking](sprint-01/tracking.md) before updating Project membership. Retain the opening commitment. Reconcile the changed scope and update the verification expectation through review.

A finished goal allows useful follow-on work when authorised. Do not pull an unready ticket to fill space. No addition is authorised by this plan. A blocked ticket stays in scope until explicitly removed. Record the impediment, preserved work, owner decision and next action before switching under the [WIP policy](delivery-workflow.md).

At the boundary, record unfinished scope and its cause. Award zero partial credit. Preserve original estimates and evidence, reassess remaining work and return each item to Backlog, Ready or Blocked as appropriate. Archive the period’s membership before clearing or changing a live assignment. Reselect only through a subsequent planning decision.

## Sprint 2 candidates · no commitment

These five items were initially Backlog with no iteration assignment. The sequence follows the [canonical graph](../backlog/product-backlog.md). No future capacity or dates are assumed.

| Candidate | Points | Required predecessor | Earliest eligibility and alternative |
| --- | ---: | --- | --- |
| [CS-010 · Local development](https://github.com/AusBruce/CustomerServiceChatApp/issues/27) | 3 | CS-008 | First candidate after verified safety work and a fresh readiness check. Confirm a supported SQL runner. If safety is blocked, this chain waits. |
| [CS-013 · Safe bootstrap](https://github.com/AusBruce/CustomerServiceChatApp/issues/29) | 3 | CS-010 | Verify isolated setup first. Prefer safe startup before host testing. |
| [CS-014 · Angular baseline](https://github.com/AusBruce/CustomerServiceChatApp/issues/30) | 3 | CS-010 | After setup either client repair or bootstrap can go first. Choose the unblocked one if the other stalls. |
| [CS-011 · Baseline regression](https://github.com/AusBruce/CustomerServiceChatApp/issues/31) | 5 | CS-013 and CS-014 | Wait for both the safe host and the repaired harness. Do not treat a successful build as regression coverage. |
| [CS-012 · Verification-only CI](https://github.com/AusBruce/CustomerServiceChatApp/issues/33) | 3 | CS-009 and CS-011 | Require reviewed guidance and executable tests. If guidance is delayed, the environment and regression chain can still progress. |

If CS-008 is blocked, consider remaining independent Ready work. A separate approval discussion for CS-039 may become possible after CS-009, but formal product sign-off still gates page implementation. Completing CS-015 alone unlocks no upgrade without the recorded technical prerequisites.
