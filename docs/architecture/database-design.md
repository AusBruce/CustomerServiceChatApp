# SQL Server data design

**Proposed target, no executed DDL.** Use one scoped EF Core 10 `SupportDbContext` based on IdentityUserContext with integer user keys. Use SQL Server for relational tests and Azure SQL Database for the demo. [ADR-003](../adr/ADR-003-database-ownership.md) compares contexts. Module-specific mappings in Sql share one connection and explicit transaction across business writes, Identity store saves, messages and P1 audit. Separate contexts would need connection and transaction enlistment or introduce partial completion. Keep the legacy context isolated during transition.

## Relationships

```mermaid
erDiagram
    ApplicationUser ||--o{ UserClaim : has
    ApplicationUser ||--o{ UserLogin : has
    ApplicationUser ||--o{ UserToken : has
    ApplicationUser ||--o{ UserSession : opens
    ApplicationUser ||--o{ AccountChallenge : requests
    ApplicationUser ||--o| AgentState : extends
    ApplicationUser ||--o{ Conversation : owns
    AgentState |o--o{ Conversation : currentlyHolds
    Conversation ||--o{ ConversationAssignment : records
    AgentState ||--o{ ConversationAssignment : accepts
    Conversation ||--|{ Message : contains
    ApplicationUser |o--o{ Message : authors
    ConversationAssignment |o--o{ Message : during
    Conversation ||--o{ MessageReadState : tracks
    ApplicationUser ||--o{ MessageReadState : reads
    ConversationAssignment |o--o{ MessageReadState : scopes
    ApplicationUser |o--o{ AuditEvent : acts
```

## Dictionary

Use a separate target schema. Each ? applies to all listed fields of that type in the preceding comma group. Logical names below are independent of legacy table names. `id` = int user key, `n` = bigint, `g` = uniqueidentifier, `t` = datetime2(7) UTC, `sN` = nvarchar(N) including `sMax` = nvarchar(max), `b` = bit, `v` = SQL rowversion. `?` alone means nullable. Enums are checked tinyint codes. PKs and named unique keys imply unique indexes. Numeric surrogate PKs are server-generated except shared keys. FK targets are PKs unless stated. All FKs use NO ACTION. No routine physical user deletion. Append-only rows have no update path. Tables without a timestamp listed have no business time semantics. Rowversion detects changes and never represents clock time or commit order.

### Identity and agent data

| Table and purpose | Key and relationships | Important columns | Constraints, access and concurrency |
| --- | --- | --- | --- |
| ApplicationUser · Identity user, customer or staff | UserId id PK | FirstName, LastName s256, Email, NormalizedEmail, UserName, NormalizedUserName s256, EmailConfirmed b, BusinessRole, AccountState, PasswordHash sMax?, SecurityStamp and ConcurrencyStamp sMax?, LockoutEnd datetimeoffset?, LockoutEnabled b, AccessFailedCount int, CreatedAt t | Unique NormalizedEmail and NormalizedUserName, username mirrors email for Identity. Role required and checked against three values. Index role/state/name/UserId. Identity concurrency stamp and user lock. |
| UserClaim · Identity store metadata | ClaimId int PK, UserId id FK ApplicationUser | ClaimType and ClaimValue sMax? | Index UserId. Serialise with user updates. No business roles from these rows. |
| UserLogin · Identity store compatibility | PK (LoginProvider s128, ProviderKey s128), UserId id FK ApplicationUser | ProviderDisplayName sMax? | Index UserId, guarded by PK and user lock. No MVP external login. |
| UserToken · Identity store compatibility | PK (UserId id FK ApplicationUser, LoginProvider s128, Name s128) | Value sMax? | PK lookup and user lock. No bearer or refresh token store required. |
| UserSession · independent sign-in | SessionId g PK, UserId id FK ApplicationUser | IssuedAt, LastActivityAt, ExpiresAt t, RevokedAt t?, Version v | Index (UserId, RevokedAt, ExpiresAt). ExpiresAt is the fixed absolute session deadline, distinct from short ticket expiry. Check staff idle time from LastActivityAt. Renewal changes neither clock. Revoke before controlled expiry cleanup. |
| AccountChallenge · P1 one-time action | ChallengeId g PK, UserId id FK ApplicationUser | Purpose, IssuedAt, ExpiresAt t, ConsumedAt, InvalidatedAt t?, Version v | Index (UserId, Purpose, IssuedAt). Conditional single consume, supersede under user lock. Keep no plaintext link. Purge expired records under controlled policy. |
| AgentState · P0 coordination and P1 preference and presence | AgentId id PK and FK ApplicationUser | Preference, PresenceGeneration n, LastObservedAt t?, OfflineSince t?, DueAt t?, Version v | Index (DueAt, AgentId) for pending deadlines. One row per Agent, created with account, updated under agent lock. No slot counter. |

The customer is a role projection. Propose required names up to 256 storage characters each and checked column sizes pending validation of international input. The optional reference’s 50-character business bound must be tested against Unicode storage units. Size the column to fit accepted input if the approved count differs. Enforce AgentState creation only for an Agent in the provisioning transaction. For additional relational enforcement use a checked constant Agent role column and composite FK to a unique (UserId, BusinessRole) on ApplicationUser. Customer ownership is checked by authorisation and case creation. Omit role join tables from the target user-only store. Project one role claim from the required column. Identity’s remaining standard user fields retain framework mapping and optionality. Do not migrate legacy role grants automatically.

### Case, messaging and evidence data

| Table and purpose | Key and relationships | Important columns | Constraints, access and concurrency |
| --- | --- | --- | --- |
| Conversation · lifecycle and stream head | CaseId n PK, CustomerId id FK ApplicationUser, AgentId id? FK AgentState | CreateId g, Category, OrderReference s50?, Status, Slot tinyint?, CreatedAt and CurrentQueuedAt t, FirstAssignedAt, FirstResponseAt, ClosedAt, CancelledAt, EndedAt t?, LastSequence n, Revision n, QueueEpoch n, Version v | Unique (CustomerId, CreateId), one unfinished case and three slots as below. Case lock serialises appends. Revision advances on state and message changes. |
| ConversationAssignment · ownership interval | AssignmentId n PK, CaseId n FK Conversation, AgentId id FK AgentState | Slot tinyint, AcceptedAt t, FirstReplyAt and EndedAt t?, EndReason enum?, Version v | Unique (CaseId, AssignmentId) for composite references. Unique CaseId where EndedAt IS NULL. Slot 1–3. End reason and end time set together exactly once under case lock. |
| Message · immutable transcript | MessageId n PK, CaseId n FK Conversation, SenderId id? FK ApplicationUser, AssignmentId n? with composite FK (CaseId, AssignmentId) to interval | Sequence n, ClientMessageId g?, Kind, Body sMax?, SentAt t | Unique (CaseId, Sequence). Unique (CaseId, SenderId, ClientMessageId) where ClientMessageId IS NOT NULL. Human rows require sender, logical ID and nonblank body. System rows have none and encode lifecycle kind. Append under case lock. |
| MessageReadState · P1 cursor | ReadId n PK, CaseId n FK Conversation, ReaderId id FK ApplicationUser, AssignmentId n? with same composite interval FK | ThroughSequence n, AdvancedAt t, Version v | Unique (CaseId, ReaderId) for null interval and unique (CaseId, ReaderId, AssignmentId) for non-null interval. FK (CaseId, ThroughSequence) to Message alternate key. Missing row starts at the reader scope’s lower bound (zero for a customer). Apply a conditional maximum only after validating the contiguous incoming prefix. |
| AuditEvent · P1 operational facts | EventId n PK, ActorId id? FK ApplicationUser | ActorRole enum?, Action s64, ResourceKind s48, ResourceId s128?, OccurredAt t, Result s32, CorrelationId s64 | Append within initiating transaction. Index (OccurredAt, EventId), (ActorId, OccurredAt, EventId) and (ResourceKind, ResourceId, OccurredAt). Resource reference is historical, no cascading subject FK. |

**Lifecycle constraints** (Q7, Q8, Q10, Q11, Q38) — create a unique filtered index on CustomerId where EndedAt IS NULL. A second unique filtered index on (AgentId, Slot) where AgentId IS NOT NULL protects capacity. Require both non-null and Slot between 1 and 3 exactly for Active. All other states have both null. Use explicit null predicates to avoid SQL UNKNOWN passing checks. Waiting and Active have no end timestamps. Closed requires EndedAt = ClosedAt with CancelledAt null. Cancelled requires EndedAt = CancelledAt with ClosedAt null. Require both operands present for equality. CurrentQueuedAt records last queue entry even when inactive. QueueEpoch starts at 1 and increments on requeue. Waiting preconditions remain valid across message arrivals within one queue entry.

Active must match the one open interval by case, agent and slot. Last closure is derived from the interval ended for closure, never from the cleared current owner. Validate this cross-table invariant in the sole writer transaction and reconciliation tests. A check constraint alone cannot span those rows. Customer messages while Waiting have no assignment. Active human posts reference their interval. Requeue and closure posts reference the ending interval. P0 writes all history needed by P1.

## Access paths and lifecycle

| Workload | Proposed additional keys and ordering |
| --- | --- |
| Queue and inbox | Waiting filter on (CurrentQueuedAt, CaseId) ascending. Agent inbox (AgentId, Status, FirstAssignedAt, CaseId) joined to current interval for actual acceptance time. |
| History | (CustomerId, EndedAt DESC, CaseId DESC) for terminal pages. Assignment (AgentId, EndReason, EndedAt DESC, CaseId DESC) for final closures. |
| Transcript and unread | Seek the case sequence key in either direction. For unread counts range scan after cursor, include Kind, SenderId and AssignmentId. Index interval and sender for receipt joins. |
| Admin | PK for case ID, normalised email via user index, (OrderReference, CreatedAt, CaseId) non-unique, (AgentId, CaseId) on intervals and status/category/date projections. Verify selectivity on seeded plans. |
| Dashboard | (CreatedAt, CaseId) include status, category and first/end times. (ClosedAt, CaseId), (AcceptedAt, AssignmentId) include agent and first reply. See [metric plan](reporting-architecture.md). |

Use deterministic ID tie-breakers on all time sorts. Keep large bodies out of covering keys. Validate actual SQL Server and Azure SQL plans before retaining overlapping indexes.

**Q78** — privileged, dry-run-first maintenance selects terminal cases by EndedAt against the 90-day demo target. Recheck terminal state under lock. Delete read states, messages, assignments then case in an atomic case batch only under approved disposal policy. Retain all active and waiting transcripts. Audit retention is independently 90 days from occurrence via restricted maintenance, application logs 30 days via sink policy. No ordinary audit modification endpoint. Review backup retention, incomplete reporting windows and idempotency after purge before activation. Unknown legacy data is excluded. See [migration controls](migration-strategy.md).
