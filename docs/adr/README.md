# Architecture decision records

[Architecture overview](../architecture/README.md) · [Approved scope](../requirements/README.md) · [Release gates](../releases/release-quality-gates.md)

All records are **Proposed** as of 30 December 2026. The approved technology direction and business invariants constrain the options. The specific mechanisms below await independent review. Record acceptance or supersession explicitly after review. Business changes go through [scope governance](../releases/README.md).

| Record | Status | Recommendation |
| --- | --- | --- |
| [ADR-001 · Modular Monolith](ADR-001-modular-monolith.md) | Proposed | Retain the approved modular monolith. Propose in-process module operations and one deployable web image with a scoped worker. |
| [ADR-002 · Solution and Module Organisation](ADR-002-module-organisation.md) | Proposed | Use Web, Modules and Sql projects. Keep six feature namespaces in Modules with public operations and narrow ports. Test dependency direction. |
| [ADR-003 · Database and DbContext Ownership](ADR-003-database-ownership.md) | Proposed | Keep EF Core and SQL Server. Use one scoped target context with user-only Identity stores and one transaction per operation. Retain legacy mappings separately during migration. |
| [ADR-004 · REST and SignalR Communication](ADR-004-rest-signalr.md) | Proposed | Make REST the durable command surface. Use SignalR for authorised invalidations and subscription lifecycle. |
| [ADR-005 · Authentication and Session Management](ADR-005-authentication.md) | Proposed | Use protected HttpOnly cookies, per-login SQL sessions, antiforgery and live account checks. Return uniform registration acknowledgements. Separate short access tickets from P1 renewal authority and enforce server idle and absolute limits independently, subject to Q26 review. |
| [ADR-006 · Concurrency and Assignment Capacity](ADR-006-concurrency.md) | Proposed | Reserve a stable agent row, allocate one of three checked slots and enforce filtered uniqueness on current assignments in Conversation. Guard transitions and interval history in the same transaction. |
| [ADR-007 · Message Idempotency and Recovery](ADR-007-message-recovery.md) | Proposed | Use unique author-scoped logical IDs, server receipts, transactional per-case sequences and periodic P1 catch-up. Bound P0 transcript pages with explicit access to earlier rows. Propose P1 contiguous viewed prefixes that never skip unseen incoming messages. |
| [ADR-008 · Agent Presence and Requeue Processing](ADR-008-presence.md) | Proposed | Keep connection handles in one process. Persist offline deadlines and generation, reconcile in BackgroundService and on wake and conflicting access. |
| [ADR-009 · Angular State Management](ADR-009-angular-state.md) | Proposed | Use standalone lazy features, local Signals and Reactive Forms, scoped query state and one session connection owner. Keep authority on the server. |
| [ADR-010 · Reporting and Timezone Strategy](ADR-010-reporting.md) | Proposed | Use SQL Server snapshot projections over UTC data with separately converted Melbourne boundaries. Review unspecified cohort choices with product. |
| [ADR-011 · Azure Hosting and Deployment](ADR-011-azure-hosting.md) | Proposed | Use the approved Australia East destination and Bicep. Recommend immutable images, isolated migration identity, manual promotion and exclusive serving revision. |
| [ADR-012 · Incremental Legacy Migration](ADR-012-incremental-migration.md) | Proposed | Separate baseline protection, runtime upgrades, schema expansion, feature cutover and retirement. Require owner approval for unknown data. |
