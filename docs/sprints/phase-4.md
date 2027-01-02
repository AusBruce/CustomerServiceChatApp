# Phase 4 · Authentication and authorisation

[Project 2](https://github.com/users/AusBruce/projects/2) forecasts recorded 2 January 2027, Australia/Melbourne. Accelerated development uses isolated provisional branches. Historical Sprint assignments remain unchanged. All 14 points await acceptance.

| Sprint | Starts | Work and estimates | Prerequisites |
| --- | --- | --- | --- |
| 14 | 2027-04-01 | [CS-028](https://github.com/AusBruce/CustomerServiceChatApp/issues/43) 3 and [CS-029](https://github.com/AusBruce/CustomerServiceChatApp/issues/44) 3 | CS-024 and CS-027 |
| 15 | 2027-04-08 | [CS-030](https://github.com/AusBruce/CustomerServiceChatApp/issues/48) 5 | CS-028 and CS-029 |
| 16 | 2027-04-15 | [CS-031](https://github.com/AusBruce/CustomerServiceChatApp/issues/50) 3 | CS-025 and CS-030 |

## Status transitions

| Ticket | From | To | Time and evidence |
| --- | --- | --- | --- |
| CS-028 | Backlog | In Progress | 2027-01-02T17:33:17+11:00 · Provisional on CS-024 and CS-027. Explicit local provisioning. |
| CS-029 | Backlog | In Progress | 2027-01-02T17:33:18+11:00 · Provisional on CS-024 and CS-027. Neutral registration. |
| CS-030 | Backlog | In Progress | 2027-01-02T17:33:18+11:00 · Provisional on CS-028 and CS-029. Cookie and session controls. |
| CS-031 | Backlog | In Progress | 2027-01-02T17:33:19+11:00 · Provisional on CS-025 and CS-030. Current resource decisions. |
| CS-028 | In Progress | Blocked | 2027-01-02T17:48:28+11:00 · 204553b saved. Await acceptance of CS-024 and CS-027. |
| CS-029 | In Progress | Blocked | 2027-01-02T17:48:29+11:00 · 204553b saved. Await acceptance of CS-024 and CS-027. |
| CS-030 | In Progress | Blocked | 2027-01-02T17:50:02+11:00 · 1a9254c saved. Await acceptance of CS-028 and CS-029. |
| CS-031 | In Progress | Blocked | 2027-01-02T17:50:02+11:00 · 1a9254c saved. Await acceptance of CS-025 and CS-030. |

## Verification and recovery

- The [provisioning rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53261461344) passed 76 backend tests and 14 Chrome tests. The reviewed `feature/CS-028-CS-029-identity-provisioning` checkpoint `204553b` also includes a macOS certificate import fix and private configuration instructions.
- The [combined rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53262044457) passed 100 backend tests and 14 Chrome tests, including the correction for nested database provider failures. The [expanded rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53262395462) adds registration through logout and conversation denial. Independent agent review covered `feature/CS-030-CS-031-authentication-authorisation` at `1a9254c`. Neither rehearsal branch nor its trigger belongs in main.

## Handover after persistence acceptance

The owner merged [persistence](https://github.com/AusBruce/CustomerServiceChatApp/pull/129). CS-024 and CS-025 are accepted. The [isolated rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53265906614) combines refreshed HTTP safety and both saved checkpoints. Never merge the rehearsal branch.

1. Await owner merge and acceptance of [HTTP safety](https://github.com/AusBruce/CustomerServiceChatApp/pull/130) before refreshing CS-028 and CS-029 with main.
2. Once both provisioning tickets are accepted, refresh CS-030 and CS-031 with main. CS-031 still depends on CS-030.
3. For each group open a separate direct PR to main, repeat all checks and obtain independent review and manual owner approval.
