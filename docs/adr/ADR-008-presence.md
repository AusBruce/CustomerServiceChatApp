# ADR-008 · Agent Presence and Requeue Processing

**Status** — Proposed

**Relevant requirements** — Q27, Q33, Q37, Q38, Q61, Q87

## Context

Static online lists cannot establish five continuous offline minutes across restarts. Azure demo may sleep.

**Decision drivers** — Multiple devices, correct expiry ordering, restart safety and idle cost.

## Options considered

Per-connection timers, durable deadlines with in-process sweep, persistent scheduler or external worker.

## Recommended decision

Keep connection handles in one process. Persist offline deadlines and generation, reconcile in BackgroundService and on wake and conflicting access.

**Rationale** — The deadline survives process loss without an external scheduler. The business clock continues during sleep.

## Consequences

- **Positive** — No orphan timer dependency and deterministic tie handling.
- **Negative** — No physical execution during scale-to-zero.
- **Risks** — Crash-time approximation and stale registry entries require review.

## Verification approach

Simulate overlapping tabs, boundary reconnect, disablement, restart and wake, with one continuously running replica for timed evidence.

[Design detail](../architecture/agent-presence.md) · [Decision index](README.md)
