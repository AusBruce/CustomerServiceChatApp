# CS-002 · Customer Service Chat Platform

Product owner approved the requirements baseline on 30 December 2026. This document describes intended behaviour for a single retail business. The [CS-001 audit](../audit/README.md) describes the legacy implementation. **Approval of requirements does not certify implementation, deployment or readiness for real customer data.**

Start with the [90 decisions](decisions.md), then use the [release checks](verification.md) to identify evidence required at delivery. Each decision has one stable Q identifier. Multiple priorities describe successive increments. Keep new ideas in the backlog and record any approved change against its affected IDs, release, consequences and tests.

## Delivery boundaries

| Release | Scope and exit rule |
| --- | --- |
| **P0 · v0.1.0** | A registered customer and provisioned agent can complete a safe, durable, live case on desktop and mobile using synthetic data. Include access checks, local Docker, migrations, transactions, logging, exception handling, basic accessibility, branch and PR conventions, builds, unit, database and smoke tests. Pass all 17 P0 checks. Exclude full administration, advanced reporting, production infrastructure and later enhancements. |
| **P1 · v1.0.0** | Complete the portfolio MVP with accounts, recovery, agent lifecycle, responsive views, analytics, audit, observability, automated tests and measured Azure demonstration. Retain P0 and pass all 18 additional P1 checks. |
| **P2 · v1.1+** | Optional enhancements include guest and embedded chat, media, offline queue, quick replies, internal notes, transfer, personal performance, satisfaction surveys, transcripts, email notifications, user and department administration, SLA settings, exports, MFA, social login, themes, localisation, PWA and deployment automation. Require one scoped story per feature, evidence, compatibility or versioning and independent rollback. |
| **P3 · v2+** | Reassess AI, knowledge retrieval, human handover, order, ERP, warehouse, CRM and courier integration, managed SignalR, distributed presence, horizontal scale, advanced routing, event delivery, warehousing, native clients and multi-tenancy against evidence of value, scale and cost. Require fresh design and acceptance criteria before committing to an item. |

### Neither demo release authorises real production use.

Require production security, staff MFA, privacy and operational review before handling real data. Future production objectives are distinct from portfolio acceptance.

Use one feature, branch and independently reviewed PR per ticket with manual merge. CS-003 owns formal release packaging, CS-004 architecture, CS-005 a separate interactive desktop, tablet and mobile prototype requiring approval before page implementation. CS-006 and CS-007 own backlog refinement and sprint planning.

## Case rules

| From | Trigger | Result |
| --- | --- | --- |
| **New** | Customer submits valid enquiry | Waiting with first message |
| **Waiting** | Eligible agent accepts | Active with one assignee |
| **Waiting** | Customer cancels | Cancelled, including after requeue |
| **Active** | Customer or current agent ends chat | Closed |
| **Active** | Agent disabled or continuously offline for five minutes | Waiting without the former assignee |

**Customers can send while Waiting or Active.**

- Assigned agents can reply while Active.
- Closed and Cancelled never reopen.
- Closing a customer's browser has no effect on assignment.
- A customer may return to messages sent during absence.
- A temporary agent disconnect is subject to the grace period.
- Away alone never releases a case.

**Preserve CreatedAt, FirstAssignedAt, FirstResponseAt, the transcript and all assignment intervals.**

- Reset CurrentQueuedAt on requeue.
- ClosedAt records final closure.
- Count cancellation after requeue in the creation cohort and retain the earlier assignment history.
- System events affect neither unread counts nor first response.
- Multiple cases may reference one order across time.

**Customers see all their own history.**

- An agent may read current assignments and cases they held at final closure.
- Requeue revokes former access, including subscriptions.
- A new assignee sees the complete current transcript.
- Admin reads with audit only.
- Keep staff credentials and customer content out of documentation.

## Logical screens

| IDs | Area | Views in ID order |
| --- | --- | --- |
| **UI-001 to UI-007** | Account | Customer login, registration, staff login, forgot password, reset password, email verification, activation |
| **UI-008 to UI-012** | Customer | Home, new enquiry, chat, history, profile |
| **UI-013 to UI-017** | Agent | Inbox, queue, chat, history, profile |
| **UI-018 to UI-026** | Admin | Overview, agent list, create agent, agent details, conversation list, transcript, analytics, audit logs, profile |

Views may share components. Planned foundations include Angular, TypeScript, Signals, RxJS, ASP.NET Core 10, Identity, SignalR, EF Core and SQL Server. Confirm exact versions, authentication transport and migration plans in CS-004.
