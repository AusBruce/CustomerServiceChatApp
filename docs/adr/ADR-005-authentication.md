# ADR-005 · Authentication and Session Management

**Status** — Proposed

**Relevant requirements** — Q22, Q23, Q24, Q25, Q26, Q27, Q28, Q29, Q30, Q33, Q77

## Context

The SPA is hosted with the API. The current seven-day JWT and localStorage roles do not provide prompt session revocation.

**Decision drivers** — Immediate disablement, independent sessions, same-origin browsers and low complexity.

## Options considered

Identity cookies with server sessions, short JWT plus protected refresh credential, or a separate backend for frontend.

## Recommended decision

Use protected HttpOnly cookies, per-login SQL sessions, antiforgery and live account checks. Return uniform registration acknowledgements. Separate short access tickets from P1 renewal authority and enforce server idle and absolute limits independently, subject to Q26 review.

**Rationale** — The host already mediates all browser access. A purpose-limited P1 renewal cookie can bridge a short ticket lapse during sleep without granting direct data access. The proposed timing and post-lapse policy require product confirmation.

## Consequences

- **Positive** — No script-readable authentication credential and selective revocation.
- **Negative** — Server lookups and durable key management are required.
- **Risks** — Protect renewal credentials against misuse. A renewed cookie cannot extend an existing socket. Keep registration responses and processing comparable to avoid disclosing account existence.

## Verification approach

Compare public registration status, body, headers and timing for fresh, concurrent and existing addresses. Verify wrong-portal denial, CSRF, restart, independent logout and disablement. Test wake after ticket lapse, exactly at staff idle and absolute limits, and socket expiry despite HTTP renewal.

[Design detail](../architecture/authentication-authorisation.md) · [Decision index](README.md)
