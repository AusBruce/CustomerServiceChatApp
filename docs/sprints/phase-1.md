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
| CS-010 | In Progress | In Review | 2027-01-01T20:42:06+11:00 · [PR #118](https://github.com/AusBruce/CustomerServiceChatApp/pull/118) Fixture tests passed locally. Native SQL acceptance pending. |
| CS-013 | In Progress | In Review | 2027-01-01T20:42:07+11:00 · [PR #118](https://github.com/AusBruce/CustomerServiceChatApp/pull/118) Provisional on CS-010. Cold-start evidence required. |
| CS-012 | Backlog | In Progress | 2027-01-01T20:42:08+11:00 · Provisional on CS-011. CS-009 merged in #117, awaiting final reconciliation. |
| CS-014 | In Progress | In Review | 2027-01-01T20:45:05+11:00 · [PR #119](https://github.com/AusBruce/CustomerServiceChatApp/pull/119) Provisional on CS-010. Linux build and macOS browser verified. |
| CS-011 | In Progress | In Review | 2027-01-01T20:45:07+11:00 · [PR #119](https://github.com/AusBruce/CustomerServiceChatApp/pull/119) Provisional on CS-013 and CS-014. Seven server tests discovered. |
| CS-012 | In Progress | In Review | 2027-01-01T20:46:29+11:00 · [PR #120](https://github.com/AusBruce/CustomerServiceChatApp/pull/120) Provisional on CS-011. CS-009 accepted. Isolated verification controls pending. |
| CS-012 | In Review | In Progress | 2027-01-01T20:48:20+11:00 · Provisional on CS-011. Independent review identified implicit skipping when scope output is absent. Hosted SDK selection also differed from the intended SDK. |
| CS-012 | In Progress | In Review | 2027-01-01T20:50:36+11:00 · [PR #120](https://github.com/AusBruce/CustomerServiceChatApp/pull/120) provisional on CS-011. Only explicit docs scope can skip jobs. |
| CS-012 | In Review | In Progress | 2027-01-01T21:13:43+11:00 · Provisional on CS-011. Independent review of 04585f6 found a missing source file could disappear from the second coverage summary. |
| CS-012 | In Progress | In Review | 2027-01-01T21:14:21+11:00 · [PR #120](https://github.com/AusBruce/CustomerServiceChatApp/pull/120) provisional on CS-011. Regression reproduced and fixed in 2127d83. All eight script tests passed. |
| CS-010 | In Review | Done | 2027-01-01T22:08:03+11:00 · [PR #118](https://github.com/AusBruce/CustomerServiceChatApp/pull/118) merged into main f7e3b73eb1c323c30177c46d4deaec4eea3987fa. Pinned SQL fixture rehearsed on native x64. |
| CS-013 | In Review | Done | 2027-01-01T22:08:08+11:00 · [PR #118](https://github.com/AusBruce/CustomerServiceChatApp/pull/118) merged into main f7e3b73eb1c323c30177c46d4deaec4eea3987fa. CS-010 accepted, repeated startup preserves rows. |
| CS-014 | In Review | Done | 2027-01-01T23:27:52+11:00 · [PR #123](https://github.com/AusBruce/CustomerServiceChatApp/pull/123) merged into main 62ac9afe7c6f1393ee1d14b956c5e66db8fcb09d. Case-sensitive production build and four Chrome specs passed. |
| CS-011 | In Review | Done | 2027-01-01T23:27:55+11:00 · [PR #123](https://github.com/AusBruce/CustomerServiceChatApp/pull/123) merged into main 62ac9afe7c6f1393ee1d14b956c5e66db8fcb09d. Seven xUnit cases passed with SQL Server and two managed hub clients. |
| CS-012 | In Review | Done | 2027-01-01T23:27:59+11:00 · [PR #123](https://github.com/AusBruce/CustomerServiceChatApp/pull/123) merged into main 62ac9afe7c6f1393ee1d14b956c5e66db8fcb09d. Three read-only jobs passed. Both negative and docs-only controls behaved as expected. |

## Original handoff

Sprint 1 earned 7/7 with [#116](https://github.com/AusBruce/CustomerServiceChatApp/pull/116) at `6285418` and [#117](https://github.com/AusBruce/CustomerServiceChatApp/pull/117) at `f6c4773`. No points awarded on the five open Issues. Leave the 17 follow-on points in their planned iterations. Use each PR's latest head and checks when resuming.

| Review order | Branch | Reviewed change and dependency |
| --- | --- | --- |
| [#118](https://github.com/AusBruce/CustomerServiceChatApp/pull/118) | `refactor/CS-010-CS-013-local-environment-and-safe-startup` | `91cf926` against main, CS-010 before CS-013 |
| [#119](https://github.com/AusBruce/CustomerServiceChatApp/pull/119) | `test/CS-014-CS-011-baseline-regression-protection` | `74e6f05` against #118, CS-014 before CS-011 |
| [#120](https://github.com/AusBruce/CustomerServiceChatApp/pull/120) | `ci/CS-012-verification-pipeline` | `2127d83` against #119, CS-009 already landed |

[Hosted rehearsal](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121232808) ran the three layers together on Ubuntu x64. Compose start, readiness, setup, repeat refusal, restart and named removal passed. All 7 xUnit cases passed including SQL and SignalR, 1250/2257 lines. Linux Chrome passed 4/4, 56/471 lines. The [assertion](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121318269) failed its expected job. After removal, [docs alone](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121425227) passed with both runtime jobs skipped. The controls must never merge.

[CI checkpoint 04585f6](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121708356) passed all three jobs. The solution used SDK 10.0.405 and Kestrel returned 401 over verified localhost HTTPS. Counts matched the rehearsal. Backend changed lines measured 101/166 across the stack. Client changes had no instrumented added lines. Offline security checks run separately from coverage. The [revised negative control](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121759832) failed only at the intended assertion. Its removal left a [passing docs-only diff](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53121876271). [Control PR #121](https://github.com/AusBruce/CustomerServiceChatApp/pull/121) closed without merge.

## Recovery check · 1 January 2027

The [reviewed correction](https://github.com/AusBruce/CustomerServiceChatApp/commit/2127d83d79eab359d3943211b57a27cc5b9d47aa) changes only the coverage reporter and its regression test. [All three jobs](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53124187667) passed on checkout `1639f2e`, whose tree matched `2127d83`. The workflow and scope selection are unchanged from the revised controls. The repository job passed four delivery and eight script tests.

The [backend](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53124187667/job/164506102714) and [frontend](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53124187667/job/164506102664) repeated the x64 results above. Both summaries reported zero changed source files outside instrumentation. These are combined runs. Relative to [reviewed #118](https://github.com/AusBruce/CustomerServiceChatApp/pull/118#issuecomment-8278231634), #119 adds the API lock, solution and test infrastructure, client changes and documentation. The API source and Compose fixture are unchanged. Relative to [reviewed #119](https://github.com/AusBruce/CustomerServiceChatApp/pull/119#issuecomment-8278243769), #120 adds only verification scripts, workflow and documentation. Neither parent ran these jobs independently.

At that handoff the next gate was owner approval of #118. Verify workflow 145985466 is disabled manually immediately before each merge. Preserve branch ancestry, retarget the next layer to main, integrate the actual merged prerequisite and repeat applicable checks and independent review. Require manual owner merge on every layer. Keep Issues open until acceptance and verified merge into main. Reconcile credit per Issue and update this record. Phase 2 was paused at this checkpoint.

## Reconciled delivery · 1 January 2027

The owner merged #118 into main, #119 into the #118 branch and #120 into the #119 branch. Only the first merge reached main. [Integration PR #123](https://github.com/AusBruce/CustomerServiceChatApp/pull/123) restores exactly 24 files from `0d8eb66` on top of `f7e3b73`, preserving the four Sprint files from #122. Never merge #121.

[All three jobs](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53129417935) passed on a checkout identical to independently reviewed head `694da50`. The API source, SQL fixture and startup code are unchanged from merged #118. Native Linux x64 verified named setup and removal, repeat refusal, missing schema, HTTPS denial and preservation across restarts. Seven SQL and guard cases passed with 1250/2257 measured lines, including managed SignalR Long Polling. Four Chrome specs passed with 56/471 lines. Four Sprint and eight script tests passed.

The owner merged #123 at `62ac9afe7c6f1393ee1d14b956c5e66db8fcb09d` at 23:25:13 Melbourne time. Its tree matches the reviewed head and CI checkout `fa5b366`. Independent recheck confirmed all 24 paths, including the verification workflow, with no change to the four Sprint documents. CS-014, CS-011 and CS-012 were accepted in dependency order.

| Allocation | Accepted |
| --- | ---: |
| Original Sprint 1 · CS-008, CS-009, CS-015 | 7 |
| Previously accepted · CS-010, CS-013 | 6 |
| #123 · CS-014, CS-011, CS-012 | 11 |
| **Engineering foundation** | **24** |

All 17 follow-on points remain in their planned iterations. [Phase 2](phase-2.md) is tracked separately.
