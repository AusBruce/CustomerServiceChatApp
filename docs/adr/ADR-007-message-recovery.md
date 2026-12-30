# ADR-007 · Message Idempotency and Recovery

**Status** — Proposed

**Relevant requirements** — Q9, Q13, Q14, Q15, Q16, Q17, Q18, Q20, Q74

## Context

A lost response cannot distinguish rollback from success. Global identity allocation can precede a later transaction that commits first.

**Decision drivers** — Deduplication, stable pagination and recovery without a disconnect.

## Options considered

Append by identity, per-case serialised sequence plus reconciliation or transactional outbox and broker.

## Recommended decision

Use unique author-scoped logical IDs, server receipts, transactional per-case sequences and periodic P1 catch-up. Bound P0 transcript pages with explicit access to earlier rows. Propose P1 contiguous viewed prefixes that never skip unseen incoming messages.

**Rationale** — One case lock orders both durable rows and the published head. Durable state can repair a missed hint.

## Consequences

- **Positive** — Bounded reads and safe retry after ambiguous completion.
- **Negative** — Hot conversations serialise and periodic refresh costs requests.
- **Risks** — A single cursor delays later receipts while older incoming messages remain unseen. Independent out-of-order reads require a different model and product approval. Delivery after process failure can lag until reconciliation.

## Verification approach

Submit one logical ID 100 times, pause a writer, drop acknowledgements and traverse a long P0 transcript while new messages arrive. In P1 load the latest page first, leave an earlier incoming gap and verify no false Read or counter reduction. Fill the gap across tabs and repeat with revoked access.

[Design detail](../architecture/realtime-messaging.md) · [Decision index](README.md)
