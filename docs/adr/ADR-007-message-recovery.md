# ADR-007 · Message Idempotency and Recovery

**Status** — Proposed

**Relevant requirements** — Q13, Q14, Q15, Q16, Q17, Q18, Q20, Q74

## Context

A lost response cannot distinguish rollback from success. Global identity allocation can precede a later transaction that commits first.

**Decision drivers** — Deduplication, stable pagination and recovery without a disconnect.

## Options considered

Append by identity, per-case serialised sequence plus reconciliation or transactional outbox and broker.

## Recommended decision

Use unique author-scoped logical IDs, server receipts, transactional per-case sequences and periodic P1 catch-up. Prefer monotone participant cursors subject to read semantics review.

**Rationale** — One case lock orders both durable rows and the published head. Durable state can repair a missed hint.

## Consequences

- **Positive** — Bounded reads and safe retry after ambiguous completion.
- **Negative** — Hot conversations serialise and periodic refresh costs requests.
- **Risks** — Cursor gaps can overstate reads. Delivery after process failure can lag until reconciliation.

## Verification approach

Submit one logical ID 100 times, pause a writer, drop acknowledgements and test visible reads across assignment changes.

[Design detail](../architecture/realtime-messaging.md) · [Decision index](README.md)
