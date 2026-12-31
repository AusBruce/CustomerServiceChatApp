# CS-006 publication report

Baseline [0640492](https://github.com/AusBruce/CustomerServiceChatApp/commit/06404927a95f04fc30f3d73f25d871dfe43bc9b5) on main includes [merged PR 5](https://github.com/AusBruce/CustomerServiceChatApp/pull/5). Initial inventory found no Issue identifier collisions. Only the new linked [Engineering Delivery Project](https://github.com/users/AusBruce/projects/2) and the mapped backlog were configured. No assignments, milestones, delivery dates or iterations were set.

## Reconciliation at handoff

| Record or relationship | Expected | Retrieved | Result |
| --- | ---: | ---: | --- |
| Epic Issues | 15 | 15 | Open, no estimates |
| P0 implementation | 45 | 45 | 157 points |
| P1 implementation | 40 | 40 | 161 points |
| [CS-007 planning](https://github.com/AusBruce/CustomerServiceChatApp/issues/21) | 1 | 1 | Placeholder only |
| [P2](https://github.com/AusBruce/CustomerServiceChatApp/issues/22) and [P3](https://github.com/AusBruce/CustomerServiceChatApp/issues/23) discovery | 2 | 2 | Deferred, unestimated |
| Unique Issues and URLs | 103 | 103 | Open, titles, full bodies and labels matched |
| Project items | 103 | 103 | One per mapped Issue |
| Native parent relationships | 85 | 85 | One primary Epic per implementation |
| Native hard dependency links | 153 | 153 | All directed edges matched |
| Project field values | 580 | 580 | 103 statuses, 103 work types, 102 releases, 100 Epic values, 87 priorities and 85 estimates |
| Saved views | 7 | 7 | Six tables and one board, filters checked through the API |

No missing or duplicate record was detected. [Issue URLs](issues.json) come from GitHub responses. The CLI publisher used focused batches, read existing IDs before creation and wrote returned mappings after each batch. Epic body links were completed after their children existed. A first view request used an unsupported response field and was corrected before verification. No outstanding configuration mismatch was found. Browser presentation of Project filters was not independently tested.

## Coverage review

- Compared the frozen release assignments with all 123 separate increments in the [generated index](requirements-traceability.md). P0 has 47 and P1 has 59 across 84 distinct MVP decisions. P2 has 10 and P3 has 7. Only Q19, Q29, Q40, Q61, Q65 and Q73 are entirely future.
- Matched 17 + 18 original acceptance criteria, 10 + 9 supplements, 8 concurrency and 16 end-to-end scenarios, 26 UI views, 12 proposed ADRs, 8 approved D decisions, 16 prototype scenarios and 6 UX regressions. All 20 historical debt references have owners for their relevant migration or containment work.
- The 85 implementation records contain two acceptance conditions, practical tasks, verification and evidence. Hard links resolve, sort topologically and do not lead from P0 to P1 or from MVP to discovery. Three are Ready, seven await decisions and 75 remain in Backlog. No estimate exceeds five. See [totals](estimation.md) and [blockers](dependencies.md).
- No change to frozen scope was required. Where the older architecture presents candidate behaviour, apply D1–D8. In particular, D5 governs subsequent text length as well as the first message. Verify SQL storage against user-visible character limits. Retain all ADR statuses.

## Approval and next input

The owner approved Harbour colours, typography, hierarchy, navigation, desktop and mobile layout and responsive direction. The independent review reported all six interaction regression tests passing across the three findings. The merged checklist still leaves account and release flows, interaction acknowledgement, participant workflows, admin presentation and accessibility follow-up with formal approval outstanding. CS-039 must obtain that record before production pages. No prototype simulation establishes production correctness.

CS-007 can review [initial eligibility](definition-of-ready.md), capacity, independent review availability, the decision register and the live graph after CS-006 review. Approval to run Azure staging, change credentials or use existing data is outside this ticket. The legacy workflow 145985466 returned `disabled_manually` in a read-only check.

## Verification procedure

From the repository root run:

```sh
python3 -B docs/backlog/backlog.py
python3 -B docs/backlog/reconcile.py
git diff --check
git diff --cached --check
```

Local checks compare rendered documents, headings in Issue drafts, references, estimates and the graph. The second command uses paginated, read-only GitHub GraphQL queries through the CLI. Results above are the publication snapshot. Markdown, links and diagrams were checked separately with local parsing tools. No application, database, browser prototype or deployment tests were needed for this planning-only change.
