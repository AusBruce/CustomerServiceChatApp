# ADR-001 · Modular Monolith

**Status** — Proposed

**Relevant requirements** — Q1, Q4, Q74, Q87, Q89

## Context

One retailer and one serving replica need atomic intake and assignment. DatingApp.sln already deploys a single host.

**Decision drivers** — Small reviews, low operating cost and consistent failure handling.

## Options considered

Continue a single unstructured API, enforce modules in one host or deploy services separately.

## Recommended decision

Retain the approved modular monolith. Propose in-process module operations and one deployable web image with a scoped worker.

**Rationale** — Cross-module saves need local atomicity. No independent scale or team boundary has been established.

## Consequences

- **Positive** — One deployment and local rollback coordination.
- **Negative** — One deployment affects every module.
- **Risks** — Internal boundaries may erode and worker load can compete with requests.

## Verification approach

Check allowed references, release image behaviour and simultaneous chat and worker load.

[Design detail](../architecture/system-architecture.md) · [Decision index](README.md)
