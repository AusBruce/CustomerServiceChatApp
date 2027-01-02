# Solution structure and ownership

## Alternatives

| Organisation | Benefits here | Costs here |
| --- | --- | --- |
| A — horizontal Domain, Application, Infrastructure and Web projects with feature folders | Compile-time inward references and isolated domain tests | Most changes touch all projects. Difficult to see ownership of shared EF mappings and use cases in a small team. |
| B — feature modules in one application library with a shared host and SQL adapter | A change follows a business operation, the current host can delegate incrementally and SQL transactions stay local | Namespace rules need tests because internal types in one assembly can still see each other. |
| Project per module | Stronger isolation for independent teams | Six projects plus contracts and adapters complicate current single-host migration. Revisit if owners diverge or boundary tests repeatedly fail. |

**Propose B** under Q89. [ADR-002](../adr/ADR-002-module-organisation.md) records the trade-off. Keep the existing `DatingApp.sln` and `API/API.csproj` buildable during migration. The following names describe a destination, without requiring a bulk rename.

```text
CustomerServiceChat.sln
src/
  CustomerServiceChat.Web/         Program, HTTP, SignalR, cookie middleware, workers
  CustomerServiceChat.Modules/     Identity, Conversations, Messaging, Agents, Reporting, Audit
    Conversations/                 Contracts, Domain, Operations, Ports
    Shared/                        actor, stable IDs, clock, result and transaction contracts
  CustomerServiceChat.Sql/         SupportDbContext, Identity stores, mappings, queries, migrations
client/src/app/                    existing Angular workspace
tests/
  CustomerServiceChat.UnitTests/
  CustomerServiceChat.IntegrationTests/
  CustomerServiceChat.ArchitectureTests/
  e2e/                             P1 Playwright and accessibility
  load/                            P1 HTTP k6 and .NET SignalR harness
```

**References** — Web → Modules and Sql for composition. Sql → Modules. Modules references neither host nor EF. Domain code uses value types and rules. Expose immutable contract records, operations, narrow adapter interfaces and registration entry points. Keep domain mutation internal. SQL maps storage models to domain snapshots through explicit module factories. Do not expose IQueryable or tracked entities across modules. Shared code contains no business rules. Web supplies actor context, notification and mail adapters. No generic repository, mediator, independent read store or distributed transaction.

## Module dependency diagram

```mermaid
flowchart TD
    Host[Web operation entry points] --> Conversations
    Host --> Agents
    Host --> Identity
    Host --> Reporting
    Host --> Audit
    Conversations -->|Eligibility and agent state| Agents
    Conversations -->|Append and read within access grant| Messaging
    Conversations -->|Actor and account state| Identity
    Conversations --> Audit
    Agents --> Identity
    Agents --> Audit
    Identity --> Audit
    Reporting -->|Read-only projection port| Projections[SQL projections]
    Messaging --> Shared[Shared contracts]
    Audit --> Shared
```

Arrows denote permitted calls, not project references. SQL implements the reporting port over owner-reviewed columns. **Conversations coordinates disablement, grace expiry, access to transcripts and send.** Agents does not call back into Conversations. Its operations for changing account state are invoked by the coordinator when work must be released. Messaging accepts a validated case/participant snapshot and returns append facts to Conversations. It never loads a case through another module. Audit takes supplied scalar facts without querying Identity. External handlers cannot invoke unguarded append or role mutation primitives.

## Contract catalogue

| Module and decisions | Owns | Public application surface and dependencies | Transaction boundary |
| --- | --- | --- | --- |
| Identity · Q22–Q32, Q77 | ApplicationUser, credentials, account state, sessions, account challenges and Identity support tables | RegisterCustomer, Authenticate, ValidateSession, Logout, Renew, Verify, Reset, ProvisionAgent via trusted workflow. Calls Audit. | Account changes, session mutation and required audit share the initiating transaction. Mail after commit. |
| Conversations · Q5–Q11, Q30, Q36, Q38, Q42–Q44 | Conversation, ConversationAssignment, customer limit, current owner, slots and history | Create, Current, Queue, Inbox, Accept, Close, Cancel, Send, History, MarkRead, DisableAndRelease, ReconcileAgent. Calls Identity, Agents, Messaging and Audit. | One SQL transaction per mutation, including linked appends and audit. Authorise reads on current facts. |
| Messaging · Q12–Q21, Q74 | Message, MessageReadState | Append, Page, AdvanceRead, Unread within authorised operations. Depends on shared contracts only. | Participates in caller transaction. Never publishes before commit. |
| Agent Management · Q33–Q39, Q60 | AgentState and ephemeral connection registry. Identity owns credentials and account state. | List, Invite, Edit, Reactivate, SetPreference, ObserveConnection, CheckEligibility. Uses Identity and Audit. | Serialise state per agent. Reconciliation and disablement include all affected cases in coordinator transaction. |
| Reporting · Q51–Q59, Q66–Q67 | No duplicate operational tables. Owns aggregate projections. | Overview, Analytics through read-only SQL port. | Short consistent snapshot, no mutations. |
| Audit · Q31, Q63–Q64 | AuditEvent | Append internally, Search for Admin. No reverse lookups. | Join business mutation or audited read transaction. Record failed staff authentication separately from rolled-back work. |

### Composition and tests

Register module services and validators at the composition root, then SQL adapters, Identity, authorisation, SignalR, telemetry and workers. Scope application services, transaction runner and context per request or worker iteration. Hubs are transient. A singleton registry holds connection handles only. Hosted services create scopes per item and never capture a scoped context. Pass cancellation through I/O up to the commit boundary. Publish committed results with a separate bounded lifetime.

UnitTests → Modules for transition tables and clock cases. IntegrationTests → Web and Sql for WebApplicationFactory, SQL Server Testcontainers and real SignalR clients. ArchitectureTests inspect references and namespaces in all three assemblies. Fail on reverse dependencies, module cycles, foreign table writes outside approved adapters, or transport references in domain code. Review SQL projections against ownership. Angular component and service tests remain in client. See [migration checkpoints](migration-strategy.md).

## CS-023 implementation boundary

[CS-023](https://github.com/AusBruce/CustomerServiceChatApp/issues/37) keeps all eight projects in `DatingApp.sln`. The approved business scope is one retailer. The existing API remains the legacy regression host. The target Web entry point is its eventual replacement. Running the legacy app does not require a second process. No deployment definition is added.

| Assembly | Responsibility | Allowed project references |
| --- | --- | --- |
| CustomerServiceChat.Web | One composition root, shared clock, scoped SQL registration. Initially no endpoints. | Modules, Sql |
| CustomerServiceChat.Modules | Six feature namespaces and their value contracts as mapped above. No storage, framework or HTTP package dependencies. | None |
| CustomerServiceChat.Sql | Target options from the Support connection name only. No legacy fallback, startup connection, migration or seed. | Modules |

Storage enums reserve zero and use explicit one-based byte codes because the product specifies labels. A unit test freezes their ordering. Reporting and Audit have vocabulary only. The architecture tests check project edges, module calls including a deliberate reverse-call control, and a single target executable. The integration tests resolve two scopes under synthetic configuration and exercise the empty host over HTTPS. See [verification](../regression.md). The ADR statuses are unchanged.
