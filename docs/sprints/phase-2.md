# Phase 2 · Framework upgrades

[Project 2](https://github.com/users/AusBruce/projects/2) forecasts as of 1 January 2027, Melbourne. Keep the original Sprint 1 commitment and [Phase 1 allocations](phase-1.md). These seven-day forecasts allow early work on isolated branches. Review and acceptance still follow dependencies. No Phase 2 credit before verified merge into main.

| Sprint | Starts | Work and estimates | Prerequisites |
| --- | --- | --- | --- |
| 6 | 2027-02-04 | [CS-016](https://github.com/AusBruce/CustomerServiceChatApp/issues/34) 5 | CS-011 and CS-015 |
| 7 | 2027-02-11 | [CS-017](https://github.com/AusBruce/CustomerServiceChatApp/issues/36) 3 and [CS-018](https://github.com/AusBruce/CustomerServiceChatApp/issues/32) 3 | CS-016 before CS-017. CS-014 and CS-015 before CS-018 |
| 8 | 2027-02-18 | [CS-019](https://github.com/AusBruce/CustomerServiceChatApp/issues/35) 3 and [CS-020](https://github.com/AusBruce/CustomerServiceChatApp/issues/38) 3 | CS-018, then CS-019 |
| 9 | 2027-02-25 | [CS-021](https://github.com/AusBruce/CustomerServiceChatApp/issues/41) 3 and [CS-022](https://github.com/AusBruce/CustomerServiceChatApp/issues/46) 3 | CS-020, then CS-021 |

## Status transitions

| Ticket | From | To | Time and evidence |
| --- | --- | --- | --- |
| CS-016 | Backlog | In Progress | 2027-01-01T22:06:48+11:00 · Provisional on CS-011. SQL compatibility and framework upgrade. |
| CS-017 | Backlog | In Progress | 2027-01-01T22:06:49+11:00 · Provisional on CS-016. Projection contracts saved at 1cf4d89. |
| CS-018 | Backlog | In Progress | 2027-01-01T22:06:51+11:00 · Provisional on CS-014. Angular migration from 694da50. |
| CS-019 | Backlog | In Progress | 2027-01-01T22:10:53+11:00 · Provisional on CS-018. Angular 18 checkpoint 253740e. |
| CS-020 | Backlog | In Progress | 2027-01-01T22:10:54+11:00 · Provisional on CS-019. Angular 19 checkpoint 79dc5a7. |
| CS-021 | Backlog | In Progress | 2027-01-01T22:14:00+11:00 · Provisional on CS-020. Angular 20 checkpoint 6b46ba5. |
| CS-022 | Backlog | In Progress | 2027-01-01T22:16:28+11:00 · Provisional on CS-021. Angular 22 qualification after dc1d07f. |
| CS-016 | In Progress | Blocked | 2027-01-01T22:28:22+11:00 · Saved `1b938b6`. Publication awaits owner merge of #123 and renewed checks on main. |
| CS-017 | In Progress | Blocked | 2027-01-01T22:28:22+11:00 · Saved `1b938b6`. Publication awaits owner merge of #123 and renewed checks on main. |
| CS-018 | In Progress | Blocked | 2027-01-01T22:28:23+11:00 · Saved `253740e`. Publication awaits owner merge of #123 and renewed checks on main. |
| CS-019 | In Progress | Blocked | 2027-01-01T22:28:24+11:00 · Saved `79dc5a7`. Publication awaits owner merge of #123 and renewed checks on main. |
| CS-020 | In Progress | Blocked | 2027-01-01T22:28:24+11:00 · Saved `6b46ba5`. Publication awaits owner merge of #123 and renewed checks on main. |
| CS-021 | In Progress | Blocked | 2027-01-01T22:28:25+11:00 · Saved `dc1d07f`. Publication awaits owner merge of #123 and renewed checks on main. |
| CS-022 | In Progress | Blocked | 2027-01-01T22:28:26+11:00 · Saved `7a0522d`. Publication awaits owner merge of #123 and renewed checks on main. |

## Recovery

The owner must merge [#123](https://github.com/AusBruce/CustomerServiceChatApp/pull/123) before either final PR. Development uses its reviewed head `694da50`. Confirm the merged tree, bring main into each branch, repeat all checks and obtain independent review of each resulting head. Both upgrades require manual approval. Never merge temporary verification branches. No Phase 3 work.

| Track | Saved branch and evidence |
| --- | --- |
| CS-016 and CS-017 | `refactor/CS-016-CS-017-dotnet10-and-safe-projections` at `1b938b6`. [Prior build](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53129617189) passed 9/9. [Linux rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53130296419) passed 15/15, 1887/2283 lines and 66/69 changed. Populated SQL upgrade, both managed hub transports, repeated starts and denial checks passed. |
| CS-018 through CS-022 | `refactor/CS-018-CS-022-angular-modernisation` at `1d28e6d`. Each major passed a locked install, peer check, both TypeScript checks, isolated build and Chrome tests. Final 14/14, 258/525 lines, 31/39 changed. The compressed JS and CSS measured 327,153 bytes, up 6.19% from Angular 17. |

The first [combined run](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53131924773) stopped before SQL test discovery. The [diagnostic run](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53132711016) isolated the failure to the desktop message socket. Chrome denied loopback WebSockets on an in-memory page. SignalR could still deliver over Server-Sent Events. Granting the disposable origin local network permission enabled actual WebSocket frame checks at 390 and 1366 pixels. At 390 pixels a separate card layout correction kept the Interests tab reachable. Check the [combined rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53133320835) at `f9ab525` before resuming. This verification branch must stay separate from both PRs.

The seven Issues represent 23 points, all withheld. After the owner merge, check prerequisites and restore eligible items through Ready and In Progress before moving them to In Review. Keep the full list of individual ticket IDs in grouped PR titles for the delivery verifier.
