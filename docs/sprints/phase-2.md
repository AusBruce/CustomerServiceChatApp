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
| CS-016 | Blocked | Ready | 2027-01-01T23:28:24+11:00 · #123 accepted. Verified rollback checkpoint. |
| CS-016 | Ready | In Progress | 2027-01-01T23:28:25+11:00 · Recheck `b4b3403` on merged main. |
| CS-017 | Blocked | Ready | 2027-01-01T23:28:25+11:00 · #123 accepted. Provisional on CS-016. Verified rollback checkpoint. |
| CS-017 | Ready | In Progress | 2027-01-01T23:28:26+11:00 · Provisional on CS-016. Recheck `b4b3403` on merged main. |
| CS-018 | Blocked | Ready | 2027-01-01T23:28:27+11:00 · #123 accepted. Verified rollback checkpoint. |
| CS-018 | Ready | In Progress | 2027-01-01T23:28:27+11:00 · Recheck `78c5d0f` on merged main. |
| CS-019 | Blocked | Ready | 2027-01-01T23:28:28+11:00 · #123 accepted. Provisional on CS-018. Verified rollback checkpoint. |
| CS-019 | Ready | In Progress | 2027-01-01T23:28:28+11:00 · Provisional on CS-018. Recheck `78c5d0f` on merged main. |
| CS-020 | Blocked | Ready | 2027-01-01T23:28:29+11:00 · #123 accepted. Provisional on CS-019. Verified rollback checkpoint. |
| CS-020 | Ready | In Progress | 2027-01-01T23:28:30+11:00 · Provisional on CS-019. Recheck `78c5d0f` on merged main. |
| CS-021 | Blocked | Ready | 2027-01-01T23:28:30+11:00 · #123 accepted. Provisional on CS-020. Verified rollback checkpoint. |
| CS-021 | Ready | In Progress | 2027-01-01T23:28:31+11:00 · Provisional on CS-020. Recheck `78c5d0f` on merged main. |
| CS-022 | Blocked | Ready | 2027-01-01T23:28:32+11:00 · #123 accepted. Provisional on CS-021. Verified rollback checkpoint. |
| CS-022 | Ready | In Progress | 2027-01-01T23:28:32+11:00 · Provisional on CS-021. Recheck `78c5d0f` on merged main. |
| CS-016 | In Progress | In Review | 2027-01-01T23:30:43+11:00 · [PR #125](https://github.com/AusBruce/CustomerServiceChatApp/pull/125) against main. Owner review required. |
| CS-017 | In Progress | In Review | 2027-01-01T23:30:44+11:00 · [PR #125](https://github.com/AusBruce/CustomerServiceChatApp/pull/125) against main. Provisional on CS-016. Owner review required. |
| CS-018 | In Progress | In Review | 2027-01-01T23:30:45+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) against main. Owner review required. |
| CS-019 | In Progress | In Review | 2027-01-01T23:30:45+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) against main. Provisional on CS-018. Owner review required. |
| CS-020 | In Progress | In Review | 2027-01-01T23:30:46+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) against main. Provisional on CS-019. Owner review required. |
| CS-021 | In Progress | In Review | 2027-01-01T23:30:47+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) against main. Provisional on CS-020. Owner review required. |
| CS-022 | In Progress | In Review | 2027-01-01T23:30:47+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) against main. Provisional on CS-021. Owner review required. |
| CS-016 | In Review | Done | 2027-01-02T14:18:15+11:00 · [PR #125](https://github.com/AusBruce/CustomerServiceChatApp/pull/125) merged into main 173512595a7c33ff7b94a65d4e0bee0ae229105d. .NET 10 and legacy SQL history, denial paths and populated upgrade. |
| CS-017 | In Review | Done | 2027-01-02T14:18:18+11:00 · [PR #125](https://github.com/AusBruce/CustomerServiceChatApp/pull/125) merged into main 173512595a7c33ff7b94a65d4e0bee0ae229105d. Explicit DTOs, query counts and three AutoMapper-free locks. |
| CS-018 | In Review | Done | 2027-01-02T14:18:21+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) merged into main 0a9e67a90717747d74f656be8b8f84d967d3a268. Angular 18 upload and form checkpoint 253740e. |
| CS-019 | In Review | Done | 2027-01-02T14:18:25+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) merged into main 0a9e67a90717747d74f656be8b8f84d967d3a268. Angular 19 routing and standalone checkpoint 79dc5a7. |
| CS-020 | In Review | Done | 2027-01-02T14:18:28+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) merged into main 0a9e67a90717747d74f656be8b8f84d967d3a268. Angular 20 production manifest and navigation checkpoint 6b46ba5. |
| CS-021 | In Review | Done | 2027-01-02T14:18:31+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) merged into main 0a9e67a90717747d74f656be8b8f84d967d3a268. Angular 21 forms and interceptor checkpoint dc1d07f. |
| CS-022 | In Review | Done | 2027-01-02T14:18:34+11:00 · [PR #126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) merged into main 0a9e67a90717747d74f656be8b8f84d967d3a268. Angular 22 peer, browser and compressed bundle checks through d8e23ff. |

## Recovery

The owner merged [#123](https://github.com/AusBruce/CustomerServiceChatApp/pull/123) at `62ac9afe`. Both branches incorporated the merged prerequisite. Their application trees match the previously verified checkpoints. The owner approved and merged both upgrades. Never merge temporary verification branches.

| Track | Saved branch and evidence |
| --- | --- |
| CS-016 and CS-017 | `refactor/CS-016-CS-017-dotnet10-and-safe-projections` opened at `b4b3403` from `1b938b6`. [Prior build](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53129617189) passed 9/9. [Linux rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53130296419) passed 15/15, 1887/2283 lines and 66/69 changed. Populated SQL upgrade, both managed hub transports, repeated starts and denial checks passed. |
| CS-018 through CS-022 | `refactor/CS-018-CS-022-angular-modernisation` opened at `78c5d0f` from `1d28e6d`. Each major passed a locked install, peer check, both TypeScript checks, isolated build and Chrome tests. Final 14/14, 258/525 lines, 31/39 changed. The compressed JS and CSS measured 327,153 bytes, up 6.19% from Angular 17. |

The first [combined run](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53131924773) stopped before SQL test discovery. The [diagnostic run](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53132711016) isolated the failure to the desktop message socket. Chrome denied loopback WebSockets on an in-memory page. SignalR could still deliver over Server-Sent Events. Granting the disposable origin local network permission enabled actual WebSocket frame checks at 390 and 1366 pixels. At 390 pixels a separate card layout correction kept the Interests tab reachable. The [combined rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53133320835) at `f9ab525` passed all three jobs, including two Chrome clients exchanging WebSocket messages and reloading persisted history. This verification branch must stay separate from both PRs.

## Handover · 2 January 2027

The owner merged [#125](https://github.com/AusBruce/CustomerServiceChatApp/pull/125) at `173512595a7c33ff7b94a65d4e0bee0ae229105d` at 11:59:06 Melbourne time. Its tree matches the reviewed `834a196`. [#126](https://github.com/AusBruce/CustomerServiceChatApp/pull/126) incorporated that main by merge at `d8e23ff`. Independent delta review and [all three jobs](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53229994068) passed, including 15 backend and 14 browser tests. Backend lines 1887/2283 and frontend 258/525.

The owner merged #126 at `0a9e67a90717747d74f656be8b8f84d967d3a268` at 14:04:20 Melbourne time. All 371 tracked files match the tested head. All 204 API and client files match the earlier two-browser rehearsal. The [backend run](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53139359534) also exercised a populated upgrade and retained SqlInitial. See [backend contracts](../regression.md) and [client checkpoints](../client-verification.md) for per-ticket evidence.

All seven Issues closed in dependency order. The times above record Project confirmation in Melbourne. CS-016 contributes five points and CS-017 through CS-022 three each. The 23 accepted points bring the cumulative total to **47** including 24 from Phase 1. The original Sprint 1 commitment remains seven. The [Phase 3 forecast](phase-3.md) contributes no accepted points.
