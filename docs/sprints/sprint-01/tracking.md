# Sprint 1 tracking

[Plan](plan.md) · [Live sprint](https://github.com/users/AusBruce/projects/2/views/8) · [Metric rules](../metrics.md)

**Original commitment** — CS-008 (3), CS-009 (2), CS-015 (2). Keep this list unchanged. CS-007 is excluded.

## Current scope

| Implementation | Points | Status | Implementation PR | Verification evidence |
| --- | ---: | --- | --- | --- |
| [CS-008](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) | 3 | In Review | [PR #116](https://github.com/AusBruce/CustomerServiceChatApp/pull/116) | [Repository safety checks](../../security/repository-safety.md) |
| [CS-009](https://github.com/AusBruce/CustomerServiceChatApp/issues/25) | 2 | Ready | — | — |
| [CS-015](https://github.com/AusBruce/CustomerServiceChatApp/issues/26) | 2 | Ready | — | — |

| Original | Added | Removed | Current | Completed | Remaining |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 7 | 0 | 0 | 7 | 0 | 7 |

The goal is pending. CS-008 is in independent review after the [owner acknowledgement](../../security/repository-safety.md#owner-acknowledgement). Legacy trust must never be reused. External revocation and password reuse checks remain with the owner. No points have been earned.

## Status transitions

Append a row per change, in order. Include timestamp with offset and link the decision or proof. Include the implementation PR URL for In Review and Done. Update the current row and live Project together.

| Ticket | From | To | Time and evidence |
| --- | --- | --- | --- |
| CS-008 | Ready | In Progress | 2026-12-31T22:02:50+11:00 · [Issue #24](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) selected and Project status verified. |
| CS-008 | In Progress | In Review | 2026-12-31T22:15:11+11:00 · [PR #116](https://github.com/AusBruce/CustomerServiceChatApp/pull/116) open and Project status verified. |
| CS-008 | In Review | In Progress | 2026-12-31T22:35:17+11:00 · [PR #116](https://github.com/AusBruce/CustomerServiceChatApp/pull/116) revision requested for startup failure and seed integrity. |
| CS-008 | In Progress | In Review | 2026-12-31T22:42:22+11:00 · [PR #116](https://github.com/AusBruce/CustomerServiceChatApp/pull/116) includes [e4862c2](https://github.com/AusBruce/CustomerServiceChatApp/commit/e4862c237aa325dbdf54fe8790aecf5159fa3887). SEC-011 to SEC-016 passed. Project status verified. |
| CS-008 | In Review | In Progress | 2027-01-01T11:04:27+11:00 · [PR #116](https://github.com/AusBruce/CustomerServiceChatApp/pull/116) owner decision and verification update. |
| CS-008 | In Progress | In Review | 2027-01-01T11:06:25+11:00 · [PR #116](https://github.com/AusBruce/CustomerServiceChatApp/pull/116) includes the [owner decision](https://github.com/AusBruce/CustomerServiceChatApp/commit/3e81ff650c77c2463feb4ba68f3962685942f646). Security harness passed. Angular spec compilation still reports TS2339. |

## Scope changes

| When | Ticket | Add or remove | Points | Reason and approval | Revised total |
| --- | --- | --- | ---: | --- | ---: |

## Blockers

| Raised | Ticket | Impediment and preserved work | Next action and owner decision | Resolution |
| --- | --- | --- | --- | --- |

At review reconcile scope, statuses and merged evidence before using the [review](review.md) and [retrospective](retrospective.md).
