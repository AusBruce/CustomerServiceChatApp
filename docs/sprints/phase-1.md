# Phase 1 follow-on planning

Planned 1 January 2027 in [Project 2](https://github.com/users/AusBruce/projects/2). Seven-day windows retain the original seven-point planning ceiling. One developer with parallel agent assistance can prepare work early. Review availability, supported SQL and protected merges constrain acceptance. These are forecasts. Reassess at each boundary and retain actual completion dates. No Sprint 1 additions or early credit.

| Sprint | Start | Goal | Issues and points | Prerequisites |
| --- | --- | --- | --- | --- |
| 2 | 2027-01-07 | Rehearse isolated SQL and safe cold starts | [CS-010](https://github.com/AusBruce/CustomerServiceChatApp/issues/27) 3 + [CS-013](https://github.com/AusBruce/CustomerServiceChatApp/issues/29) 3 | CS-008 landed. CS-010 before CS-013 |
| 3 | 2027-01-14 | Prove Linux client baseline | [CS-014](https://github.com/AusBruce/CustomerServiceChatApp/issues/30) 3 | CS-010 |
| 4 | 2027-01-21 | Characterise authentication, persistence and hubs | [CS-011](https://github.com/AusBruce/CustomerServiceChatApp/issues/31) 5 | CS-013 and CS-014 |
| 5 | 2027-01-28 | Demonstrate CI controls | [CS-012](https://github.com/AusBruce/CustomerServiceChatApp/issues/33) 3 | CS-009 and CS-011 |

If a predecessor waits, preserve its PR, advance independent checks and retest any provisional stack on merged main. Keep the affected Issue open and withhold points. Status timestamps below use Melbourne time. See [Sprint 1](sprint-01/tracking.md) separately.

## Status transitions

| Ticket | From | To | Time and evidence |
| --- | --- | --- | --- |
| CS-010 | Backlog | Ready | 2027-01-01T20:30:41+11:00 · CS-008 accepted, x64 CI path available. |
| CS-010 | Ready | In Progress | 2027-01-01T20:30:43+11:00 · Isolated worktree after PR #116. |
| CS-013 | Backlog | In Progress | 2027-01-01T20:32:43+11:00 · Provisional on CS-010 fixture 6d1ecba. |
| CS-014 | Backlog | In Progress | 2027-01-01T20:32:44+11:00 · Provisional client work pending CS-010. |
| CS-011 | Backlog | In Progress | 2027-01-01T20:37:44+11:00 · Provisional test harness pending CS-013 and CS-014. |
