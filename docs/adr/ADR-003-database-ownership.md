# ADR-003 · Database and DbContext Ownership

**Status** — Proposed

**Relevant requirements** — Q7, Q32, Q42, Q63, Q66, Q76

## Context

Intake spans a conversation and message. Disablement spans Identity, sessions, assignments and audit.

**Decision drivers** — Atomicity, SQL Server parity and manageable migrations.

## Options considered

Separate contexts with enlistment, shared context with owner-specific mappings or distinct stores.

## Recommended decision

Keep EF Core and SQL Server. Use one scoped target context with user-only Identity stores and one transaction per operation. Retain legacy mappings separately during migration.

**Rationale** — The critical transactions fit one database. A context per module would add enlistment and failure paths.

## Consequences

- **Positive** — Single commit and direct reporting projections.
- **Negative** — One model and migration history couple schema reviews.
- **Risks** — Foreign writes may bypass module contracts or create unplanned cascades.

## Verification approach

Inspect mappings, test partial-save rollback including Identity operations, then compare restored keys and interval counts.

[Design detail](../architecture/database-design.md) · [Decision index](README.md)
