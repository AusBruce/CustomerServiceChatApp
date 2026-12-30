# ADR-005 · Authentication and Session Management

**Status** — Proposed

**Relevant requirements** — Q22, Q24, Q25, Q26, Q27, Q28, Q29, Q30, Q33, Q77

## Context

The SPA is hosted with the API. The current seven-day JWT and localStorage roles do not provide prompt session revocation.

**Decision drivers** — Immediate disablement, independent sessions, same-origin browsers and low complexity.

## Options considered

Identity cookies with server sessions, short JWT plus protected refresh credential, or a separate backend for frontend.

## Recommended decision

Use protected HttpOnly cookies, per-login SQL sessions, antiforgery and live account checks. Apply the candidate Q26 timings subject to review.

**Rationale** — The host already mediates all browser access. A separate token exchange adds overhead without an approved external client.

## Consequences

- **Positive** — No script-readable authentication credential and selective revocation.
- **Negative** — Server lookups and durable key management are required.
- **Risks** — Cookie CSRF, cached socket identity and premature expiry need explicit controls.

## Verification approach

Verify wrong portal denial, CSRF, ticket renewal across restarts, independent logout and disabled socket eviction.

[Design detail](../architecture/authentication-authorisation.md) · [Decision index](README.md)
