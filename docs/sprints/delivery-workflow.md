# Single-developer delivery workflow

## One active change

Limit work to **one active implementation ticket and one active implementation PR**, including time awaiting independent review. The developer owns decisions and verifies AI-assisted output. The independent reviewer checks acceptance evidence and material risks. Only the owner or authorised maintainer manually merges after review.

| Status | Evidence for entry | Next step |
| --- | --- | --- |
| Backlog | Identified scope awaiting selection checks | Review prerequisites and decisions before Ready, or document an explicit Blocked state. |
| Ready | [Definition of Ready](../backlog/definition-of-ready.md) satisfied | Remain Ready when selected. Enter In Progress only on actual implementation start, or Blocked for a new impediment. |
| In Progress | Selected work started on its dedicated branch | Open the scoped PR for In Review or record a blocker. |
| In Review | A published PR awaits validation or independent review | Return to In Progress for changes on the same branch, record Blocked, or enter Done after verified merge. |
| Blocked | Specific impediment with saved state, next action and owner | Recheck readiness before returning to Ready. Return unready work to planning at scope review. |
| Done | [Definition of Done](../backlog/definition-of-done.md), manual merge and evidence verified | Record credit once. Reassess a reopening with a linked correction record. |

If blocked, save unfinished work safely on its branch, document the last verified revision and suspend review explicitly. Mark an open PR as paused or draft where appropriate. Only then may another eligible selected ticket progress. A review queue alone is not an impediment. Do not resume the paused item until the active slot is free. Keep prerequisites intact.

## Branch through verification

1. Verify the remote Issue, approved scope, latest main and any existing branch or PR. Preserve local work. One ticket owns one branch and one reviewable PR. Use the [suggested branches](sprint-01/plan.md). CS-009 owns any later repository-wide contribution standard.
2. Check AI-generated changes against source contracts. Keep data synthetic, protect secrets and reject unrelated edits. Add proportionate automated checks as capabilities land. Supply local results while a relevant CI job is unavailable.
3. Review the diff, publish the branch normally and confirm the actual remote head. Open the implementation PR against main with the correct Issue reference, measured results, remaining limitations and rollback considerations. Record the URL and move to In Review.
4. Obtain independent review of the current revision. Address findings in the same PR and repeat affected tests. Review the disabled deployment control before manual merge. No automatic production deployment.
5. Confirm merged state, target branch, merge commit on main and applicable acceptance results. Record evidence and any post-merge checks before Done. An AI response, closed Issue or merged PR alone cannot establish completion.

Keep Project status and [tracking](sprint-01/tracking.md) consistent. Use real timestamps for transitions. Only the planning PR references Issue #21 for closure. Its completion earns no implementation points.
