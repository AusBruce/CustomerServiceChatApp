# Support persistence checkpoints

[Database design](architecture/database-design.md) and [transaction order](architecture/concurrency-strategy.md) govern this SQL Server adapter. One scoped SupportDbContext owns the `support` schema, including its own `__EFMigrationsHistory`. The host never migrates or opens the database on startup. Design-time metadata uses no connection. Legacy DataContext, its history and all legacy accounts stay separate.

```mermaid
erDiagram
    ApplicationUser ||--o{ UserClaim : has
    ApplicationUser ||--o{ UserLogin : has
    ApplicationUser ||--o{ UserToken : has
    ApplicationUser ||--o{ UserSession : has
    ApplicationUser ||--o| AgentState : "UserId and Agent role"
    ApplicationUser ||--o{ Conversation : CustomerId
    AgentState o|--o{ Conversation : current
    AgentState ||--o{ ConversationAssignment : serves
    Conversation ||--o{ ConversationAssignment : records
    Conversation ||--o{ Message : orders
    ApplicationUser o|--o{ Message : SenderId
    ConversationAssignment o|--o{ Message : "CaseId and AssignmentId"
```

All foreign keys use NO ACTION. Timestamps use UTC datetime2(7) with the standard Identity lockout offset retained. The adapter rejects non-UTC DateTime writes. Sessions, agent state, cases and intervals have rowversion tokens.

| Checkpoint | Keys and rules |
| --- | --- |
| [CS-024](https://github.com/AusBruce/CustomerServiceChatApp/issues/39) IdentitySessions | UserId is an integer. Required normalized email and username each have a unique index. Both username forms mirror the corresponding email. A single checked role and account state live on the user. AgentId references a user with the Agent role through a composite key. ClaimId, provider/key, user/provider/name and SessionId identify claims, logins, tokens and sessions. Session lookup uses user, revocation and expiry. |
| [CS-025](https://github.com/AusBruce/CustomerServiceChatApp/issues/42) ConversationSlots | CaseId and AssignmentId identify cases and intervals. Customer/CreateId is unique across history. Filtered unique indexes guard unfinished cases by customer, open intervals by case, and current agent/slot pairs. Active requires both owner and slot 1–3. Other states require both absent. Explicit NULL predicates pair terminal timestamps and interval endings with their reasons. The current interval must match the active case in the writer transaction. Queue and inbox use CaseId to break time ties. |
| [CS-026](https://github.com/AusBruce/CustomerServiceChatApp/issues/47) SequencedMessages | MessageId identifies a row. Unique case/sequence orders it. A filtered unique case/sender/client ID deduplicates human posts, which require all three identifiers and nonblank text. System rows have no sender, client ID or text. A composite interval FK prevents cross-case references. A trigger rejects updates and deletes. Future privileged retention requires separate review. |

D5 counts text elements. The EF adapter limits references to 50 and posts to 2,000. Unicode storage uses nvarchar(max) so multi-unit graphemes fit. These length limits apply at the adapter boundary. For reference lookup, narrow by the computed 100-unit prefix and compare the full value. Customer role and participant authorization belong to future business operations.

The [test harness](../tests/CustomerServiceChat.IntegrationTests/Persistence/AppendHarness.cs) locks participating users in key order, then agent state and the case, validates the current interval and checks for replay. One transaction advances the sequence and revision, sets any initial reply times and inserts the post using a shared SQL UTC instant. This is test-only code.

## Verification and recovery

On the approved native Linux x64 Docker host, run the repository workflow's locked Release build, then `python3 -B scripts/test_backend.py`. The fixture creates fresh databases only inside a pinned, loopback-bound container. Inspect the SupportPlan, SupportConstraint and SupportStream summaries. The unhinted plans describe small synthetic sets and do not establish production selectivity.

MigrationTests applies all three checkpoints, steps down to zero and reapplies each one alongside synthetic legacy sentinels. Down drops target tables and their data. Use it only on disposable fixtures. For a failed rehearsal discard the fixture and recreate it. Never run a downgrade on retained data. Revert dependent changes in reverse order. No live cutover is authorized.
