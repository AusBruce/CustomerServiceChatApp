# Real-time messaging and recovery

Q9–Q21, Q30, Q38, Q69, Q71, Q74 and Q75 require durable results and eventual client recovery. [ADR-004](../adr/ADR-004-rest-signalr.md) and [ADR-007](../adr/ADR-007-message-recovery.md) propose one write path.

| Choice | Identity, policy and transaction | Failure, retry and client cost | Verification, telemetry and evolution |
| --- | --- | --- | --- |
| A · REST writes, hub notifications | Check live cookie and resource per request. One transaction owns idempotency. | Problem Details and stable receipt. Retry same logical ID independently of socket. Client merges hints and responses. | HTTP integration tests and traces cover the sole command. Future authorised adapters can reuse operations. |
| B · hub sends and receives | Same SQL protection possible, but cached connection identity needs explicit live checks on each invocation. | Disconnect makes success uncertain. Define invocation errors, receipt and reconnect protocol. | Real transport tests and per-invocation instrumentation. Non-hub callers need another adapter. |
| C · both command paths | Must share authorisation and command handler with identical keys and commit behaviour. | Two error formats, fallback races and duplicate handling. | Doubles contract parity tests and metrics. The legacy divergent sends illustrate this risk. |

Choose A. A stored message remains successful if notification fails. No outbox, external broker, guaranteed event delivery or device-confirmed Delivered in MVP.

## Commit and ordering protocol

1. Create a random logical message UUID once per send intent. Keep the exact text, case, actor and relevant interval with the pending draft. Create uses a separate createId and first message UUID. Compare category, order reference, original body and first logical ID on a matching createId.
2. In the [write transaction](concurrency-strategy.md), validate session and continuing read entitlement before checking a duplicate. Match (case, sender, logical ID) and immutable inputs. A match returns the original receipt even if the case has since closed, provided the actor still has access. Changed content or interval returns 409. A former agent without access gets no receipt. For a new send check current send authority and state.
3. Under the same case lock increment LastSequence and Revision, insert the immutable row, update applicable first response fields, then commit. Initial intake uses sequence 1. Lifecycle posts use the same allocator. Rollback also rolls back the counter. A writer cannot assign N+1 until the transaction for N ends. A global identity or creation timestamp can be allocated before a different transaction commits and is unsafe as a replay watermark.
4. Return a committed receipt and attempt bounded best-effort notification after commit, in either order. Never issue success before commit. Log publication failure independently. Mark Sent on committed acknowledgement or matching durable history. Failed/unknown retains pending text for explicit retry with the same ID. Merge by case and sequence plus sender logical ID. A crash between commit and dispatch is recoverable by HTTP.
5. Cursor reads use one consistent snapshot with the case high-water mark. P1 initial newest 30, older pages strictly below oldest sequence, fetch backwards then display ascending. Catch up strictly above last contiguous loaded sequence through a captured head, looping pages before advancing. For an initial latest window, anchor forward retrieval at its verified highest item and keep a separate older cursor. Neither transport position advances the reader’s position. Never advance from a hint. If retention removed a case or access changed, drop local state and reload authorised lists.

## Event catalogue

One authenticated `/hubs/support` connection per tab. Allow subscribe/unsubscribe only for server-authorised scopes. Each payload includes eventId, schemaVersion and occurredAtUtc. Additional fields below contain identifiers and high-water hints only. Recheck session and access per recipient at publication. No names, email, reference, transcript, connection lists or credentials. Use a separate generic list invalidation for those who have just lost access.

| Event and phase | Producer | Authorised recipients | Extra fields | Ordering, duplicate handling and recovery |
| --- | --- | --- | --- | --- |
| ConversationCreated · P0 | Intake commit | Owning customer sessions | caseId, revision | Merge newest revision, reload current |
| QueueChanged · P0 | Create, accept, cancel or P1 requeue | Active Agent sessions with queue permission | scope=queue | Unordered, coalesce by eventId, refetch preview list |
| ConversationAssigned · P0 | Accept commit | Owner customer and current winner only | caseId, revision, assignmentId | Discard older revisions, refresh detail and inbox |
| MessageReceived · P0 | Committed human or lifecycle post | Customer and authorised current assignee | caseId, sequence, revision | Deduplicate sequence, fetch contiguous history gaps |
| ConversationClosed · P0 | Closure commit | Customer and agent holding final assignment | caseId, revision | Ignore stale events, reload terminal summary and lists |
| ConversationCancelled · P0 | Cancel commit | Customer only | caseId, revision | Reload current and P1 history on newer revision |
| ConversationRequeued · P1 | Expiry or disablement | Customer only | caseId, revision | Replace owner from current detail, refresh queue separately |
| InboxChanged · P0 | Assignment, closure or P1 release | Relevant still-authenticated Agent’s own sessions | scope=inbox | Unordered, coalesce and refetch, evict removed case grants |
| ReadAdvanced · P1 | Read commit | Reader and still-authorised counterpart sessions | caseId, assignmentId if relevant, throughSequence | Max within same reader scope, reload receipt projection |
| UnreadChanged · P1 | Message, read or ownership commit | Affected user’s own sessions | scope=unread | Unordered, coalesce and refresh authoritative totals |
| AvailabilityChanged · P1 | Presence, preference or capacity change | Affected Agent only | scope=availability | Refresh effective state, ignore duplicate IDs |
| OverviewChanged · P1 | Operational data change | Admin aggregate subscribers only | scope=overview | Coalesce, reload aggregate snapshot without case data |

Treat delivery as zero or more, possibly reordered. Reauthorise on reconnect and subscription change. A terminal post may outlive current agent membership. For ConversationClosed use the verified final interval, never the stale group list, and send only a terminal invalidation. From P0 the customer and verified final assignee can fetch the known Closed case and its transcript directly, even after refresh. End the live case subscription. Do not rely on a history list, which arrives in P1. Requeue, an earlier interval or a cached hint cannot confer terminal access.

### Silent loss and reconnection

P0 reloads a bounded latest window over HTTP. For a transcript longer than one window, expose the [earlier continuation](api-contracts.md#conversation-and-message-operations) until exhausted. Never report a partial window as the whole conversation. For example, with sequences 1–65 the proposed pages contain 36–65, 6–35 and 1–5. A new 66 must not shift those boundaries. On a live hint merge the latest window by ID. If it leaves a gap, expose the intervening continuation rather than joining disconnected ranges as adjacent. P0 does not require automatic scroll loading, read receipts or history browsing.

In P1 combine invalidations, focus/visibility restoration and periodic authenticated foreground checks even when Connected. Propose jittered 15-second active-case head and list checks, with coalescing and load measurement before fixing cadence. Compare revisions and message head, also refresh unread and receipt projections independently of message head. Re-fetch the selected page on ownership change. Refresh live dashboard snapshots independently of daily KPI refresh. Do not use polling as staff activity. Treat live latency and recovery latency separately.

Show Connected, Reconnecting, Disconnected, Restoring and Failed. Retry immediately then after 2, 5, 10 and 30 seconds with slight jitter including initial start failure. Apply transport retries only to transient failures. For ticket expiry or wake, follow the [session clocks](authentication-authorisation.md#ticket-and-session-clocks) first. Renewal does not extend a socket. Stop on rejected authentication, remove stale grants and require login. On recovery authorise, subscribe first, buffer hints during snapshot and delta fetch, then drain and recheck head. Restore availability, counters and pending text for the same live session. Manual retry after exhaustion. Clear state on logout or principal change.

### Read semantics for review

Prefer one monotone high-water position per customer/case and per agent/assignment over one row per receipt. It bounds writes and synchronises tabs via conditional maximum. Row-per-message receipts support arbitrary holes at higher storage and query cost. Never mark on connect, group membership, background loading or Admin viewing.

**Proposed contiguous policy (Q15–Q18).** Start at the persisted read position. For a new cursor start at zero for customers or the assignment’s lower bound for agents. Only an incoming human message actually rendered for the recipient in the visible selected conversation qualifies. Loading the page, scroll overscan, own posts and system events cannot mark an incoming message viewed. Own and system positions do not block continuity. Keep fetch cursors separate from read progress.

1. The tab records viewed incoming sequences within each served page. Submit only a contiguous prefix, oldest page first, with the pageBound and explicit viewedSequences up to throughSequence. If the next eligible message was never fetched or remains unseen, keep later observations pending locally. Allow the user to navigate to the earlier gap.
2. Under the reader scope lock, recheck access, interval, page bounds and current persisted position. For a higher candidate compare the submitted set above the stored position with **all** eligible incoming sequences up to the candidate in SQL, including earlier pages. Require an incoming endpoint and a matching served range. Reject a missing eligible sequence or stale scope with 409 and reload. A matching or older position is a no-op within an authorised scope. A page bound proves only what was served. The server cannot prove actual visibility.
3. After an accepted advance refresh counters and sender receipts from the committed cursor. Re-evaluate pending observations after another tab fills a gap. Discard pending observations on scope change or reload and require fresh viewing where evidence was lost. Never infer a view from a notification.

**Example.** With the cursor at 40, incoming 41 unseen, own 42 and system 43, viewing incoming 44 alone leaves the cursor at 40. Both incoming messages still count and neither sender receipt advances. Once 41 is viewed and committed, a tab still holding the valid observation for 44 may advance through 44. Otherwise 44 needs viewing again. Confirm this conservative delay with the product owner. Immediate independent receipts across gaps would require sparse read records or ranges.

Proposed assignment rule pending confirmation: new assignee sees the whole transcript. Eligibility for agent unread starts after the previous interval ended, including customer posts while Waiting. Use the prior requeue system sequence as the exclusive lower bound rather than a timestamp comparison. Match waiting messages to the next interval via the ordered lifecycle posts. First interval includes initial enquiry. Read through the current interval only, retain prior evidence without granting access. Customer cursor spans intervals. Sender-visible Read for agent replies follows customer cursor. For a closed transcript propose allowing only customer read metadata to advance without touching content, status or assignments. The final agent can inspect receipts on authorised history reload. For customer posts use the responsible interval’s agent position. Exclude unassigned cases from agent counts, retain authorised historical receipt display and prevent terminal transcript mutation. Confirm how unseen backlog, unanswered cancellations and terminal read metadata should affect counts. Position updates are metadata only. See [open decisions](README.md).

## Six interaction traces

### Successful send

```mermaid
sequenceDiagram
    participant S as Sender
    participant API
    participant DB as SQL
    participant H as Hub
    participant R as Recipient
    S->>API: POST logical ID and text
    API->>DB: Authorise, lock case and append
    DB-->>API: Commit ID and sequence
    API-->>S: Receipt, show Sent
    API->>H: Best effort hint
    H-->>R: MessageReceived
    R->>API: Fetch after cursor
    API-->>R: Authorised messages to render
```

### Failed database commit

```mermaid
sequenceDiagram
    participant S as Sender
    participant API
    participant DB as SQL
    S->>API: POST logical ID
    API->>DB: Write transaction
    DB-->>API: Confirmed rollback
    API-->>S: Safe failure, no hint
    Note over S: Keep draft and ID for manual retry
```

### Lost acknowledgement

```mermaid
sequenceDiagram
    participant S as Sender
    participant API
    participant DB as SQL
    S->>API: Send with ID X
    API->>DB: Commit X once
    API--xS: Receipt lost
    S->>API: Retry identical X
    API->>DB: Check authority and compare existing X
    DB-->>API: Original message
    API-->>S: Same receipt, no second insert
```

### Missed notification

```mermaid
sequenceDiagram
    participant H as Hub
    participant C as Connected tab
    participant API
    H--xC: Hint lost
    C->>API: Periodic authorised head check
    API-->>C: Head ahead of cursor
    loop Until caught up
        C->>API: Seek after contiguous cursor
        API-->>C: Committed page
    end
    Note over C: Merge once and refresh counters
```

### Disconnect and recovery

```mermaid
sequenceDiagram
    participant C as Tab
    participant H as Hub
    participant API
    H--xC: Disconnect
    C->>API: Validate session or request eligible P1 renewal
    break Session rejected
        API-->>C: Require sign-in and clear grants
    end
    C->>API: Reload authorised grants
    C->>H: Reconnect and resubscribe with fresh handshake
    H-->>C: Permitted scopes only
    C->>API: Restore lists, availability, unread and history
    API-->>C: Authoritative state
    Note over C: Drain buffered hints and restore eligible pending text
```

### Read-state synchronisation

```mermaid
sequenceDiagram
    participant T as Visible tab
    participant API
    participant DB as SQL
    participant O as Other authorised tabs
    T->>API: PUT contiguous viewed prefix with served page bound
    API->>DB: Check scope and gaps before advancing
    DB-->>API: Committed position
    API-->>T: Authoritative read view
    API-->>O: Scoped read and unread hints via hub
    O->>API: Refresh counts or receipt projection
    API-->>O: Current authorised state
```
