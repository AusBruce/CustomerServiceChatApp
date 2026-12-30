# ADR-006 · Concurrency and Assignment Capacity

**Status** — Proposed

**Relevant requirements** — Q7, Q8, Q10, Q33, Q38, Q69

## Context

Separate case rowversions allow two competing accepts to observe the same last free slot.

**Decision drivers** — Protect cross-row limits across sessions, release slots atomically and classify conflicts.

## Options considered

Optimistic versions alone, serialised counts, global serialisable isolation or agent locks plus bounded slots.

## Recommended decision

Reserve a stable agent row, allocate one of three checked slots and enforce filtered uniqueness on current assignments in Conversation. Guard transitions and interval history in the same transaction.

**Rationale** — The database bound survives stale counts while a common lock coordinates preference, expiry and disablement.

## Consequences

- **Positive** — No drifting capacity counter. Contention is local to competing work.
- **Negative** — Lock ordering and filtered indexes are provider-specific.
- **Risks** — Lock inversion and overlapping releases could cause deadlocks or orphan history.

## Verification approach

Automate CON-001 through CON-008 on SQL Server and assert final rows, rollback and slot reuse under contention.

[Design detail](../architecture/concurrency-strategy.md) · [Decision index](README.md)
