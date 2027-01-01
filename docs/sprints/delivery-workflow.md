# Delivery workflow

Apply the [owner-approved contribution policy](../../CONTRIBUTING.md). Track each Issue separately, including within grouped PRs.

| Status | Evidence for entry | Next step |
| --- | --- | --- |
| Backlog | Identified scope awaiting selection checks | Review prerequisites and decisions before Ready, or document an explicit Blocked state. |
| Ready | [Definition of Ready](../backlog/definition-of-ready.md) satisfied | Remain Ready when selected. Enter In Progress only on actual implementation start, or Blocked for a new impediment. |
| In Progress | Selected work started on its scoped branch | Open the scoped PR for In Review or record a blocker. |
| In Review | A published PR awaits validation or independent review | Return to In Progress for changes on the same branch, record Blocked, or enter Done after verified merge. |
| Blocked | Specific impediment with saved state, next action and owner | Recheck readiness before returning to Ready. Return unready work to planning at scope review. |
| Done | [Definition of Done](../backlog/definition-of-done.md), authorised merge and evidence verified | Record credit once. Reassess a reopening with a linked correction record. |

If blocked, preserve work, mark the impediment and record the branch, last verified revision, decision needed, responsible party and next safe action. Pause affected reviews explicitly. Continue unrelated work or use a documented provisional stack. A pending review alone need not block other tickets.

Keep Project and Sprint records aligned. Use Melbourne timestamps with offsets, PR URLs and verified merged revisions. Recheck dependencies before Done. Planning earns no implementation points.
