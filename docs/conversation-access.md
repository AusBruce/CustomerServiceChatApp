# CS-031 · Participant access

[Issue #50](https://github.com/AusBruce/CustomerServiceChatApp/issues/50) implements the [P0 resource rules](architecture/authentication-authorisation.md#resource-matrix) for Q30 and Q77. The scoped `IConversationAccess` service is the gate for known-case detail, transcript pages and live participation. It exposes no data or product endpoints.

| Valid session and relationship | Waiting | Active | Closed | Cancelled |
| --- | --- | --- | --- | --- |
| Customer owner | Read, subscribe, send, cancel | Read, subscribe, send, close | Read | Read |
| Other customer | Deny | Deny | Deny | Deny |
| Current assigned Agent | — | Read, subscribe, send, close | — | — |
| Agent holding the final closing interval | — | — | Direct read | — |
| Former or unrelated Agent | Deny | Deny | Deny | Deny |
| Admin | Deny | Deny | Deny | Deny |

For every check supply only the original server-protected ticket, case ID, server-selected operation and any expected assignment ID. CS-030 validates account, stamp, session, deadlines and current role. An absent or expired identity grants nothing. A database error must fail closed and use safe failure handling. Never bind ticket or actor objects from request data.

- An Active agent's open interval must match both agent and slot. Agent sends, agent subscriptions and either participant closing require the observed interval ID. Every supplied ID must match, including for a returning agent whose previous assignment ended. Initial direct reads resolve from the case ID alone.
- S11 permits a direct Closed read only for the customer owner and the Agent whose interval ended for closure at the case's closure instant. The closure actor does not change the result. Cancellation and requeue confer no agent access. Inconsistent interval evidence fails closed.
- Check again for every page, subscription, reconnect and delivery. Never cache a decision. Active and Waiting participation does not extend session activity here. The read transaction holds the verified account and session through the fresh case lookup. A positive decision reserves no future mutation or delivery.
- Future writers must call the gate inside their [reserved transaction](architecture/concurrency-strategy.md#write-protocol), observe Waiting preconditions and apply conditional updates. Recheck authority before releasing protected projections. Conceal missing or inaccessible objects alike. Queue previews, eligibility, Admin inspection and history browsing are outside this policy.

The [unit matrix](../tests/CustomerServiceChat.UnitTests/ConversationPolicyTests.cs) covers every operation and state. [SQL scenarios](../tests/CustomerServiceChat.IntegrationTests/Persistence/ConversationAccessTests.cs) exercise reassignment, stale IDs, S11 reload, cancellation, session revocation, equality at expiry and rollback with the real validator. Run the [verification suite](regression.md) on disposable Linux x64 SQL Server. These checks cover the reusable decision boundary. HTTP case handlers and a support hub are future work.
