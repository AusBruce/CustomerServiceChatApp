# System architecture

**Target for review · Q1–Q4, Q21–Q32, Q74, Q77, Q79, Q86–Q89.** One retailer, one responsive Angular application, one ASP.NET Core 10 process and one relational database. These are logical boundaries. See [ADR-001](../adr/ADR-001-modular-monolith.md) and the [release roadmap](../releases/release-roadmap.md).

## System context

```mermaid
flowchart LR
    Customer[Registered customer] -->|Enquire, resume, cancel or close| Platform[Customer service platform]
    Agent[Provisioned agent] -->|Accept, reply or close| Platform
    Admin[Admin] -->|P1 manage staff and inspect| Platform
    Platform -->|P1 account actions| Mail[Mail delivery or local capture]
    Operator[Operator] -->|Controlled deployment and recovery| Platform
    Platform -->|Redacted signals| Operator
```

No order lookup or AI sits on the critical path. Order references are optional unverified text and can recur. Future integrations require separate permission, contract and failure analysis.

## Containers and trust boundaries

```mermaid
flowchart LR
    subgraph Browser
      SPA[Angular 22 customer, agent and admin routes]
    end
    subgraph Host[Same origin ASP.NET Core 10]
      Static[Static assets and SPA fallback]
      Http[REST API and Identity]
      Hub[SignalR notifications]
      Worker[P1 background reconciliation]
    end
    Static -->|HTML and assets| SPA
    SPA -->|HTTPS JSON commands and reads| Http
    SPA <-->|Authenticated WebSocket| Hub
    Http -->|After commit| Hub
    Http --> DB[(SQL Server or Azure SQL)]
    Hub -->|Authorisation and connection state| DB
    Worker --> DB
    Worker -->|After commit| Hub
    Http -->|P1| Email[Mail adapter]
    Host -->|P1 OpenTelemetry| Sink[Telemetry destination]
```

Treat browsers and all supplied identifiers as untrusted. The host derives the actor from a live session, authorises the resource and validates the request. HTTPS only. Restrict SPA fallback to navigational routes so unknown API and hub paths cannot return the app shell. No browser database access. Local development proxies relative API and hub paths to the host behind the same browser origin.

## Backend components

```mermaid
flowchart TD
    R[REST controllers] --> Auth[Session and resource policies]
    H[Support hub] --> Auth
    Auth --> Use[Scoped application operations]
    W[Deadline worker] -->|System operation| Use
    Use --> Rules[Case, assignment and message rules]
    Use --> Ports[Module data and transaction ports]
    Ports --> EF[EF Core adapters and Identity stores]
    EF --> SQL[(One SQL database)]
    Use -->|Committed results only| Publish[Authorised invalidations]
    Publish --> H
    Use -->|After account change| Email[Email port]
```

Controllers own HTTP results. Application operations own orchestration, commit and cancellation. Domain types own invariants. Persistence owns constraints and SQL access. The hub handles subscriptions and transport lifecycle only. The worker invokes the same transition rules as foreground requests. A trusted system operation has no general user impersonation capability.

## Frontend components

```mermaid
flowchart TD
    Shell[Session bootstrap and router] --> C[Customer portal]
    Shell --> A[Agent workspace]
    Shell --> D[P1 admin dashboard]
    C --> Chat[Shared case and chat components]
    A --> Chat
    D --> Audit[Read-only transcript and reporting]
    Chat --> State[Feature signal state]
    Audit --> State
    State --> HTTP[Typed HTTP clients]
    Events[Session-owned SignalR stream] -->|Invalidate and reconcile| State
    HTTP -->|Authoritative snapshots| State
```

The administrator reads through an audited endpoint, without a participant subscription. Feature boundaries and routing are detailed in [frontend architecture](frontend-architecture.md).

## Deployment

```mermaid
flowchart LR
    PR[GitHub PR] --> Checks[GitHub Actions verification]
    Checks --> Image[Versioned image and migration artefact]
    Image --> Approval[Manual environment approval]
    Approval --> IaC[Bicep and migration step]
    subgraph East[Australia East demo]
      Edge[HTTPS ingress] --> App[Container Apps Consumption]
      App --> SQL[(Azure SQL Database)]
      App --> Telemetry[Redacted telemetry]
    end
    IaC --> SQL
    IaC --> App
    User[Browser] --> Edge
```

This is a proposed P1 path. No push to main should act as production approval. [Operational design](observability-deployment.md) covers single-replica recovery.

## Delivery boundary

| Responsibility | P0 walking skeleton | P1 portfolio MVP |
| --- | --- | --- |
| Identity | Register Customer only, bootstrap test staff and first Admin, separate portals, secure login/logout and ownership | Mail verification, recovery, activation, session renewal and revocation, account administration |
| Cases and agents | Current case, longest-current-wait queue, three slots, exclusive accept, cancel and close | Availability, inbox and history completion, requeue on disablement or grace expiry |
| Messaging | Atomic intake, immutable human and lifecycle posts, deduplicated send, live hints, bounded reload and direct read-only closure access | History browsing and scroll paging, visible read state, totals, reconnect and silent-loss repair |
| Operations | Secure local Docker, explicit migrations, logs, errors, core automated evidence | Admin audit, SQL reporting, telemetry, full gates, controlled Azure demonstration and restore |

The [module graph](solution-structure.md) separates data owners. P2 media, guest entry, manual transfers and Delivered receipts, plus P3 managed fan-out, AI, outbox, broker, warehouse and scale-out remain outside the MVP. Staff MFA still gates real production use.
