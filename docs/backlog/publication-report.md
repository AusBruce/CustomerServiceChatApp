# CS-006 publication report

Baseline [0640492](https://github.com/AusBruce/CustomerServiceChatApp/commit/06404927a95f04fc30f3d73f25d871dfe43bc9b5) on main includes [merged PR 5](https://github.com/AusBruce/CustomerServiceChatApp/pull/5). Initial inventory found no Issue identifier collisions. Only the new linked [Engineering Delivery Project](https://github.com/users/AusBruce/projects/2) and the mapped backlog were configured. No assignments, milestones, delivery dates or iterations were set.

## Independent review revision

Compared the branch and paginated GitHub inventory with [the reviewed commit](https://github.com/AusBruce/CustomerServiceChatApp/commit/b606dedaa1f17473a9931b80e27a1b58b50aada3). All 103 original records matched before editing, including 85 parent relationships, 153 native dependencies and 580 Project field values. No identifier collisions or unrelated edits were found.

| Record | Reviewed | Revised plan | Retrieved |
| --- | ---: | ---: | ---: |
| Epics | 15 | 15 | 15 |
| P0 tickets / points | 45 / 157 | 45 / 157 | 45 / 157 |
| P1 tickets / points | 40 / 161 | 45 / 176 | 45 / 176 |
| Implementation tickets / points | 85 / 318 | 90 / 333 | 90 / 333 |
| Planning placeholder / deferred groups | 1 / 2 | 1 / 2 | 1 / 2 |
| Unique open Issues | 103 | 108 | 108 |
| Project items | 103 | 108 | 108 |
| Native implementation parents | 85 | 90 | 90 |
| Native hard dependencies | 153 | 165 | 165 |
| Populated Project field values | 580 | 610 | 610 |
| Saved views | 7 | 7 | 7 |
| Issues with temporary documentation URLs | 86 | 0 | 0 |

### Review findings and disposition

- [CS-082](https://github.com/AusBruce/CustomerServiceChatApp/issues/98) retains the three-engine layout matrix. [CS-093](https://github.com/AusBruce/CustomerServiceChatApp/issues/110) owns axe and keyboard automation. [CS-094](https://github.com/AusBruce/CustomerServiceChatApp/issues/111) owns manual accessibility and device evidence.
- [CS-086](https://github.com/AusBruce/CustomerServiceChatApp/issues/100) retains k6 HTTP measurements at three points. [CS-095](https://github.com/AusBruce/CustomerServiceChatApp/issues/112) owns the SignalR harness. [CS-096](https://github.com/AusBruce/CustomerServiceChatApp/issues/113) combines them with browser observations. CS-087 retains Q72.
- [CS-091](https://github.com/AusBruce/CustomerServiceChatApp/issues/107) remains blocked on authorisation for staging and smoke verification. [CS-097](https://github.com/AusBruce/CustomerServiceChatApp/issues/114) owns shutdown verification and actual costs against the A$15 monthly target and A$20 warning. CS-092 requires both. Do not wait for billing before shutdown.
- CS-011, CS-066 and CS-081 remain five-point changes with [explicit reuse boundaries](dependencies.md). No additional split was warranted. Five new estimates total 17 points. Reducing CS-086 by two gives a net increase of 15. EPIC-14 now totals 47 and EPIC-15 totals 25. All other Epic totals are unchanged.

### GitHub reconciliation

The [mapping](issues.json) retains every existing number. Created five records only. Updated 88 existing bodies including 85 implementation Issues, CS-007 and two Epic catalogues. Three existing titles changed. Before each edit the current record was checked against its canonical body. All applicable labels remained intact. Added 13 blockers and removed the superseded direct CS-086 prerequisite on CS-091 after linking integrated qualification. The last comparison found zero pending edits, edge changes or field updates.

Read-only GraphQL matched titles, bodies, labels, native parents and exact blocker sets. Project #2 retained its title and repository link. Verified all six status options and the [seven view names, layouts and stored filters](github-project.md), including six tables and one board. Field counts were 108 Status, 108 Work Type, 107 Release, 105 Epic, 92 Delivery Priority and 90 Story Points. Across all items 98 are Backlog, seven Blocked and three Ready. Project rendering was not browser-tested.

Scanned all 108 Issue bodies and checked 453 documentation link occurrences against the proposed tree. The Ready and Done links now use main. **Live availability of those two files requires post-merge verification** using the [read-only path checks](github-project.md).

## Coverage review

- Compared the frozen release assignments with all 123 separate increments in the [generated index](requirements-traceability.md). P0 has 47 and P1 has 59 across 84 distinct MVP decisions. P2 has 10 and P3 has 7. Only Q19, Q29, Q40, Q61, Q65 and Q73 are entirely future.
- Matched 17 + 18 original acceptance criteria, 10 + 9 supplements, 8 concurrency and 16 end-to-end scenarios, 26 UI views, 12 proposed ADRs, 8 approved D decisions, 16 prototype scenarios and 6 UX regressions. All 20 historical debt references have owners for their relevant migration or containment work.
- The 90 implementation records contain two acceptance conditions, practical tasks, verification and evidence. Hard links resolve, sort topologically and do not lead from P0 to P1 or from MVP to discovery. Three are Ready, seven await decisions and 80 remain in Backlog. No estimate exceeds five. See [totals](estimation.md) and [blockers](dependencies.md).
- No change to frozen scope was required. Where the older architecture presents candidate behaviour, apply D1–D8. In particular, D5 governs subsequent text length as well as the first message. Verify SQL storage against user-visible character limits. Retain all ADR statuses.

## Approval and next input

The owner approved Harbour colours, typography, hierarchy, navigation, desktop and mobile layout and responsive direction. The independent review reported all six interaction regression tests passing across the three findings. The merged checklist still leaves account and release flows, interaction acknowledgement, participant workflows, admin presentation and accessibility follow-up with formal approval outstanding. CS-039 must obtain that record before production pages. No prototype simulation establishes production correctness.

CS-007 can review [initial eligibility](definition-of-ready.md), capacity, independent review availability, the decision register and the live graph after CS-006 review. Approval to run Azure staging, change credentials or use existing data is outside this ticket. The legacy workflow 145985466 returned `disabled_manually` in a read-only check.

## Verification procedure

From the repository root run:

```sh
python3 -B docs/backlog/backlog.py --draft
python3 -B docs/backlog/backlog.py --render
python3 -B docs/backlog/backlog.py
python3 -B docs/backlog/reconcile.py
git diff --check
git diff --cached --check
```

Local checks compare rendered documents, headings in Issue drafts, references, estimates and the graph. The reconciliation command uses paginated, read-only GitHub GraphQL queries through the CLI. Results above are the publication snapshot. Markdown, links and diagrams were checked separately with local parsing tools. No application, database, browser prototype or deployment tests were needed for this planning-only change.
