# ADR-009 · Angular State Management

**Status** — Proposed

**Relevant requirements** — Q11, Q13, Q15, Q16, Q17, Q18, Q30, Q34, Q45, Q46, Q47, Q48, Q49, Q50, Q75

## Context

The client already uses Signals and RxJS but retains mutable thread and profile state across transitions.

**Decision drivers** — Clear lifetimes, responsive parity and consistent recovery.

## Options considered

Component-only state, scoped signal facades and RxJS, or an application-wide store library.

## Recommended decision

Use standalone lazy features, local Signals and Reactive Forms, scoped query state and one session connection owner. Keep authority on the server.

**Rationale** — Feature scopes align with permissions and avoid duplicating session state in multiple stores.

## Consequences

- **Positive** — Low adoption cost and explicit cleanup.
- **Negative** — Each facade must implement consistent invalidation.
- **Risks** — Late responses can cross session boundaries or overwrite newer pages.

## Verification approach

Exercise navigation during loads, delayed events after logout, keyboard use and P1 scroll anchoring. In P0 reload a long Closed transcript by direct route as the final assignee without a history list. Deny a former assignee. Test two-tab read gaps and waking after ticket expiry.

[Design detail](../architecture/frontend-architecture.md) · [Decision index](README.md)
