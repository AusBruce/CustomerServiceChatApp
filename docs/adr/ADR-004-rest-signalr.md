# ADR-004 · REST and SignalR Communication

**Status** — Proposed

**Relevant requirements** — Q12, Q14, Q21, Q30, Q71, Q74

## Context

The existing hub and HTTP controller independently construct messages. Only the hub sends live events.

**Decision drivers** — One authority, observable failure outcomes, retry clarity and live responsiveness.

## Options considered

REST command plus notifications, hub-only command or duplicate transport entry points.

## Recommended decision

Make REST the durable command surface. Use SignalR for authorised invalidations and subscription lifecycle.

**Rationale** — HTTP results naturally distinguish stored receipts, conflicts and uncertain outcomes. Event loss can be repaired through the same read surface.

## Consequences

- **Positive** — One route policy and integration test path per command.
- **Negative** — Small hints introduce an extra fetch before rendering.
- **Risks** — A failed hint can delay rendering and large fan-out can increase SQL reads.

## Verification approach

Test commit failure, drop hints while still connected and measure persistence-to-render and full send-to-render latency.

[Design detail](../architecture/api-contracts.md) · [Decision index](README.md)
