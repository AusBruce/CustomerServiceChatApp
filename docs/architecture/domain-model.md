# Domain model and case lifecycle

[Case rules](../requirements/README.md) and [decisions](../requirements/decisions.md) Q1–Q18, Q20–Q44, Q53–Q56 and Q61 govern this model. Names below describe proposed types.

## Identities and aggregates

- **ApplicationUser** has a stable numeric ID, unique normalised email, name, exactly one business role (Customer, Agent or Admin) and account state. Customer is a role and customer-facing projection. Agent adds an AgentState keyed by user ID. No demographic profile requirement. PendingActivation, Active and Disabled are separate from temporary authentication lockout. UserSession identifies one independent login.
- **Conversation** is the consistency boundary for state, queue times, sequence allocation and assignment intervals. A customer may have many historical cases but at most one Waiting or Active across all devices. OrderReference is optional, reusable and carries no integration identity.
- **ConversationAssignment** identifies one acceptance interval. Keep a new ID even when the same agent accepts again. At most one open interval per case and three Active cases per agent. AgentAvailability combines a durable Available/Away preference with capacity and AgentPresence. Connectivity derives from authorised connections plus durable liveness observations. Busy and Offline are derived.
- **Message** has a server ID, case sequence, immutable author or system kind, and a client logical ID for human messages. MessageReadState is a per-reader cursor scoped as [specified here](realtime-messaging.md). No per-message mutable read flag. **AuditEvent** is an append-only record, separate from user-visible lifecycle posts.
- Use typed CaseId, UserId, AssignmentId, MessageId, ClientMessageId, UTC instant, category, optional order reference and message text. State, role, account status, preference and lifecycle kind use closed sets. No status for resolution or reopening.

## State machine

```mermaid
stateDiagram-v2
    [*] --> Waiting: Create with first message
    Waiting --> Active: Accept or accept again
    Waiting --> Cancelled: Customer cancels
    Active --> Closed: Customer ends
    Active --> Closed: Current agent ends
    Active --> Waiting: P1 agent disabled
    Active --> Waiting: P1 offline deadline reached
    Cancelled --> [*]
    Closed --> [*]
```

The end symbols mean no further lifecycle transition. Retain the case. Reassignment requires a fresh acceptance from Waiting. Manual transfer is P2.

| Current | Operation and actor | Preconditions under lock | Result | Atomic writes | After commit | Failure |
| --- | --- | --- | --- | --- | --- | --- |
| None | Create · customer | Valid input and no unfinished case | Waiting | Case, CreatedAt and CurrentQueuedAt, first customer message together | Customer refresh and queue addition | 400 invalid, 409 unfinished, rollback both |
| Waiting | Accept or accept again · eligible agent | Waiting version matches, enabled, eligible and slot free | Active | New open interval, owner, slot, first assignment if unset, assignment post | Queue removal and participant refresh | 409 stale, busy or already taken |
| Waiting | Cancel · owning customer | Still Waiting including after requeue | Cancelled | Record cancellation end and system post, retain earlier intervals | Remove queue item and refresh customer | 409 if accepted first |
| Active | Close · owning customer | Same active interval | Closed | End interval, retain final assignee, set closure time, free slot, closure post | Both participants refresh | 409 if state changed |
| Active | Close · current agent | Authorised and same active interval | Closed | Same single closure as customer close | Both participants refresh | 403/404 if unrelated, 409 if stale |
| Active | Disable · Admin via system | P1 target Agent, still assigned | Waiting | Disable, revoke sessions, end all open intervals, release slots, reset queue time, post per case | Evict agent, notify customers and queue | Roll back entire disablement on failure |
| Active | Expire grace · system | P1 continuous absence at least five minutes and same absence generation | Waiting | End affected intervals, release slots, reset queue time and append requeue posts | Revoke subscriptions, notify customers and queue | Stale timer does nothing, transient failure leaves due work |
| Closed or Cancelled | Mutate or reopen · any participant | Terminal | Unchanged | None | None | 409 on conflicting command. No edit, retract or reopen operation. |

All changes advance case revision and include applicable P1 audit facts (Q63). Unauthenticated requests fail with 401. Unauthorised resources are concealed. Repeated matching commands follow [replay rules](api-contracts.md). A failed commit cannot emit success.

## Invariants and validation

**Transport** checks shape, required fields, well-formed IDs, allowed filters and cursor bounds. **Application** resolves actor, role, session, assignment, grace deadline and concurrency preconditions. Ignore no privileged input silently. Reject attempts to supply ownership, role or server timestamps. **Domain** validates the state transition and value objects. **SQL** protects uniqueness, references, shape and slot bounds across requests.

Q5 categories are Order Enquiry, Shipping & Delivery, Returns & Refunds, Product Enquiry, Store Enquiry and General Enquiry. Q42 requires a non-blank first message of 1–2,000 characters and optional reference up to 50. Preserve accepted text exactly for retries. Confirm character counting and later-message limits before fixing client and server validators. Do not silently extend Q42 to all replies.

Only the customer sends while Waiting. During Active the customer and current agent can send. The server alone posts lifecycle messages. No participant edits or retracts. Customer disconnect never changes assignment. Away permits replies. Agent disablement is immediate and last-connection loss starts grace. Requeue preserves the transcript, every interval, CreatedAt, FirstAssignedAt and FirstResponseAt. Reset CurrentQueuedAt on every requeue. Cancellation after requeue belongs to the original creation cohort.

Set FirstResponseAt only on the first human agent reply, and interval FirstReplyAt independently for each accepting agent. Record ClosedAt only on closure. Neither system events nor reads count as human responses. History access follows the [authorisation matrix](authentication-authorisation.md). Cross-module writes follow the [lock order](concurrency-strategy.md).
