# Phase 3 · Architecture, persistence and HTTP safety

[Project 2](https://github.com/users/AusBruce/projects/2) forecasts as of 2 January 2027, Australia/Melbourne. Early work on isolated branches leaves the [Phase 2 forecast](phase-2.md) and historical commitments unchanged. All 19 points remain unaccepted.

| Sprint | Starts | Work and estimates | Prerequisites |
| --- | --- | --- | --- |
| 10 | 2027-03-04 | [CS-023](https://github.com/AusBruce/CustomerServiceChatApp/issues/37) 3 and [CS-027](https://github.com/AusBruce/CustomerServiceChatApp/issues/40) 3 | CS-016 before CS-023, then CS-027 |
| 11 | 2027-03-11 | [CS-024](https://github.com/AusBruce/CustomerServiceChatApp/issues/39) 5 | CS-023 |
| 12 | 2027-03-18 | [CS-025](https://github.com/AusBruce/CustomerServiceChatApp/issues/42) 5 | CS-024 |
| 13 | 2027-03-25 | [CS-026](https://github.com/AusBruce/CustomerServiceChatApp/issues/47) 3 | CS-025 |

## Status transitions

| Ticket | From | To | Time and evidence |
| --- | --- | --- | --- |
| CS-023 | Backlog | In Progress | 2027-01-02T12:31:01+11:00 · Provisional on CS-016. Establish the module and host boundary. |
| CS-024 | Backlog | In Progress | 2027-01-02T12:31:01+11:00 · Provisional on CS-023. Design isolated schema tests. |
| CS-027 | Backlog | In Progress | 2027-01-02T12:31:02+11:00 · Provisional on CS-023. Design HTTP safety probes. |
| CS-023 | In Progress | In Review | 2027-01-02T12:36:36+11:00 · [PR #127](https://github.com/AusBruce/CustomerServiceChatApp/pull/127) against main. Provisional on CS-016. Manual approval required. |
| CS-025 | Backlog | In Progress | 2027-01-02T12:39:22+11:00 · Provisional on CS-024. Verify assignment and slot constraints. |
| CS-026 | Backlog | In Progress | 2027-01-02T12:39:23+11:00 · Provisional on CS-025. Verify immutable sequence allocation. |
| CS-027 | In Progress | Blocked | 2027-01-02T12:46:45+11:00 · HTTP branch saved at c89df52. Await manual merge of CS-023 before publication. |
| CS-024 | In Progress | Blocked | 2027-01-02T12:49:25+11:00 · e61e256 identity and session checkpoint. Await CS-023 merge. |
| CS-025 | In Progress | Blocked | 2027-01-02T12:49:25+11:00 · 4e45e7d assignment checkpoint. Await CS-023 merge and CS-024 acceptance. |
| CS-026 | In Progress | Blocked | 2027-01-02T12:49:26+11:00 · 5cf22f4 message checkpoint. Await CS-023 merge and CS-025 acceptance. |

## Verification and recovery

| Work | Saved revision and evidence |
| --- | --- |
| CS-023 | `refactor/CS-023-modular-monolith-foundation` at `47dd0cc`. [All three jobs](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53230399121) passed, including 15 legacy, 3 architecture, 2 host, 1 unit and 4 browser tests on the earlier Angular 17 base. |
| CS-024 through CS-026 | `feature/CS-024-CS-026-support-persistence` at `ffb8019`. [ERD and checkpoints](https://github.com/AusBruce/CustomerServiceChatApp/blob/ffb8019c3a249ba548f604f3e8e6967729351304/docs/support-persistence.md). The final delta from `8c73e73` corrects optional relationships in the diagram only. |
| CS-027 | `feature/CS-027-http-security-and-problem-details` at `c89df52`. [HTTP limits](https://github.com/AusBruce/CustomerServiceChatApp/blob/c89df5299f17f087d456c9671e8fb9f7530d68de/docs/http-safety.md). Independent local run passed 24 host and HTTP tests. |

[Combined rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53231442012) at `1f6620d` included #126, #127 and both provisional tracks. All three jobs passed. The 64 backend tests included disposable SQL migration, concurrency and rollback checks. All 14 Chrome tests passed. Independent review verified the retained plan and stream evidence. Never merge the rehearsal branch.

## Refresh after Phase 2 acceptance

All three branches now include the owner-merged Phase 2 tree `0a9e67a`. The [architecture checks](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53241133257) cover `ef5b697`. The [provisional Linux checks](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53241222932) at `e798b60` combine persistence `8e654f4` and HTTP `8d268f1` on that foundation. Independent delta review confirmed preservation of the source, migrations, tests, lockfiles and Angular 22 verification. The earlier provisional transitions remain historical. CS-023 is in review. The other four tickets remain blocked on its merge.

After #127 lands, incorporate main separately into the persistence and HTTP branches, retain all suite gates, and rerun verification on two direct PRs. Require independent review and manual owner merge. Reconcile each Issue in dependency order.
