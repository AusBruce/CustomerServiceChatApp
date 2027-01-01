# CS-007 · GitHub verification

**Observed 31 December 2026, Australia/Melbourne.** [PR #109](https://github.com/AusBruce/CustomerServiceChatApp/pull/109) merged into main at [c311859](https://github.com/AusBruce/CustomerServiceChatApp/commit/c311859d9ce97f56912679a242e4a1f4b51fa47d), including revision [c49e8cb](https://github.com/AusBruce/CustomerServiceChatApp/commit/c49e8cb490143d5c0cb8e44740471f2a47d402e7). The [planning Issue](https://github.com/AusBruce/CustomerServiceChatApp/issues/21) remains open pending manual merge.

## Handoff before configuration

Inspected and ran the unchanged [local validator](../backlog/backlog.py) and [historical comparator](../backlog/reconcile.py) before changing [Project #2](https://github.com/users/AusBruce/projects/2).

```sh
python3 -B docs/backlog/backlog.py
python3 -B docs/backlog/reconcile.py
gh api 'repos/AusBruce/CustomerServiceChatApp/contents/docs/backlog/definition-of-ready.md?ref=main' --jq .sha
gh api 'repos/AusBruce/CustomerServiceChatApp/contents/docs/backlog/definition-of-done.md?ref=main' --jq .sha
gh api repos/AusBruce/CustomerServiceChatApp/actions/workflows/145985466 --jq .state
```

- The local comparison passed for 90 decisions and 123 increments (47 P0, 59 P1, 10 P2, 7 P3). All 146 supporting design and verification identifiers were covered. There were 15 Epics and 90 distinct implementation tickets, 45 per MVP release. P0 157 + P1 176 = 333 points. No duplicate IDs, missing hard prerequisites or cycles.
- All 108 open Issues matched their canonical identities, text, labels and [mapping](../backlog/issues.json). All 90 parents, 165 native blockers, 108 Project items, 610 tracked values and seven original views matched.
- The live [Ready](https://github.com/AusBruce/CustomerServiceChatApp/blob/main/docs/backlog/definition-of-ready.md) and [Done](https://github.com/AusBruce/CustomerServiceChatApp/blob/main/docs/backlog/definition-of-done.md) blob IDs matched origin/main. Confirmed Ready on #21 and Done on [#24](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) and [#114](https://github.com/AusBruce/CustomerServiceChatApp/issues/114). All 453 link occurrences were checked against the merged tree. No temporary branch references or unresolved targets.
- The legacy workflow returned `disabled_manually`. No workflow or deployment operation was performed.

## Changes and fresh reads

No iteration field or prior schedule existed. Added **Sprint** as a native ITERATION field, seven days, with **Sprint 1 — Repository Safety & Engineering Readiness** (iteration ID `a2626b94`). The start date is 31 December 2026 and the exclusive end is 7 January 2027. No future assignments. Confirmed all 18 pre-existing fields by identity and type, the original views and the six Status options. The repository association and Project title were preserved.

| Selected P0 item | Parent | Points | State | Direct blockers |
| --- | --- | ---: | --- | ---: |
| [CS-008 · #24](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) | EPIC-01 | 3 | Ready | 0 |
| [CS-009 · #25](https://github.com/AusBruce/CustomerServiceChatApp/issues/25) | EPIC-01 | 2 | Ready | 0 |
| [CS-015 · #26](https://github.com/AusBruce/CustomerServiceChatApp/issues/26) | EPIC-02 | 2 | Ready | 0 |

Fresh paginated reads matched all 108 items and 613 tracked values. The 108 Status, 108 Work Type, 107 Release, 105 Epic, 92 Delivery Priority and 90 Story Points entries were retained. Only three Sprint values were added. All implementation Issues remain open. Implementation status counts are 80 Backlog, 3 Ready, 7 Blocked and zero In Progress, In Review or Done. The other 18 records are Backlog and unassigned.

## Saved views

The [seven CS-006 views](../backlog/github-project.md) retain their numbers, names, layouts and filters. These three additions were queried by saved configuration and [GitHub filter syntax](https://docs.github.com/en/issues/planning-and-tracking-with-projects/customizing-views-in-your-project/filtering-projects).

| Added view | Layout and saved filter | Observed result |
| --- | --- | --- |
| [Current Sprint](https://github.com/users/AusBruce/projects/2/views/8) | Table · `sprint:@current` | Only #24, #25, #26 |
| [Sprint Board](https://github.com/users/AusBruce/projects/2/views/9) | Board · `sprint:@current` | Same three items, Status columns |
| [Sprint Planning](https://github.com/users/AusBruce/projects/2/views/10) | Table · `status:Ready no:sprint has:story-points` | Empty because every estimated Ready item is selected |

Both tables expose title, status, Sprint, points, Epic, release and delivery priority. Planning also shows work type, labels and parent. The first search immediately after assignment was stale. Repeated server-filtered queries matched the stored iteration values and excluded containers, planning, discovery and all other work. Verification used the API. Browser appearance was not assessed.

## Recheck delivery without altering the baseline

From the checkout with Python 3.10+, Melbourne timezone data and authenticated GitHub CLI repository and Project read access:

```sh
python3 -B docs/backlog/backlog.py
python3 -B docs/sprints/verify.py
python3 -B docs/sprints/verify.py --delivery
```

Both Sprint modes passed at planning. The [Sprint verifier](verify.py) uses read-only GraphQL. The original comparator requires exactly seven views, matching open Issues, exact body text and initial field values and statuses. It does not inspect native iteration values. Its view check will now detect the intended additions. Preserve the [historical evidence](../backlog/publication-report.md) and use the separate command for this handoff.

- Default mode checks the opening state including the three Ready assignments. It compares each tracked field and membership rather than enforcing a historical total. During Sprint 1 it checks the live Current Sprint result. After the boundary that rolling filter changes and the stored iteration remains the authority.
- Delivery mode accepts recorded transitions in [tracking](sprint-01/tracking.md) for the same scope. Append plain CS identifiers in the transition table, keep current rows in sync and include full PR URLs for review and completion. It checks WIP and merged PR evidence for Done, and permits #21 to close following the planning merge. Independent review of actual evidence remains necessary.
- Both modes flag changes beyond this snapshot, including unrelated status or body edits, future assignments or additional views. Investigate differences and preserve legitimate work. A formally approved scope adjustment or new iteration needs a separately reviewed expectation update. Neither command changes GitHub.

## Delivery amendment · 1 January 2027

Run `python3 -B -m unittest discover -s docs/sprints` and `python3 -B docs/sprints/verify.py --delivery`. The [owner amendment](../../CONTRIBUTING.md) replaces the historical one-active limit with per-Issue transitions, exact merge evidence, Sprint 1 totals and separately verified [future assignments](phase-1.md). When starting provisional work directly from Backlog, name each outstanding predecessor and mark the work provisional. Retain that evidence in review until each dependency lands. The CS-006 publication comparison remains a historical snapshot and detects expected drift starting at closed CS-007.
