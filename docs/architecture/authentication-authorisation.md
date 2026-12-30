# Authentication and authorisation

**Recommendation for Q22–Q33 and Q77** — same-origin Identity cookies with a revocable server session and a fresh resource decision on every operation. [ADR-005](../adr/ADR-005-authentication.md) records the choice. Retire browser bearer storage during cutover.

## Alternatives

| Choice | Browser and SignalR behaviour | Renewal, revocation and cost |
| --- | --- | --- |
| Identity cookie plus SQL session | HttpOnly limits script access to the credential. Automatic browser submission requires CSRF controls. Same-origin hub handshake carries cookie. | Explicit server session per login. Check on every request and live operation. One authentication boundary. |
| Short-lived JWT and protected refresh credential | In-memory access token, refresh-cookie CSRF controls and transport-specific hub token handling. Avoid persistent browser tokens and URL logging. | Rotation, reuse detection, session checks for immediate disablement and token refresh coordination. Reconsider for separately trusted clients. |
| Separate backend for frontend | Keeps upstream OAuth credentials server-side but still needs a protected browser session and hub forwarding. | Extra proxy and deployment boundary without an external delegated API in P0/P1. Same host already serves SPA and API. |

## Session protocol

- Use a host-only Secure, HttpOnly, SameSite=Lax authentication cookie scoped to the origin root over TLS. Use ASP.NET Core Data Protection with a durable protected per-environment key ring across restarts and revisions. Keep cookie claims minimal. Bind subject and random session ID to the server row and validate stamp, current account state, role, revocation, idle and absolute expiry. Never rely on periodic security-stamp checks alone.
- Q26 candidates translated for review: 15-minute protected ticket, absolute customer session seven days, staff eight hours with 30-minute inactivity. In P1 renew a live ticket before expiry through the protected renewal endpoint, same session and unchanged hard limit. A lapsed ticket requires sign-in again under this proposal. Automatic refresh, socket pings, polling and passive viewing must not extend staff activity. Count foreground authenticated user actions. Confirm the 15-minute lapse versus longer permitted idle period and activity semantics before finalising. P0 may require fresh interactive login at expiry without renewal.
- Bootstrap antiforgery on same-origin GET. Pair the framework secret cookie with a separate script-readable request token cookie for Angular’s XSRF header. Validate on unsafe API calls including login, renew and logout. Refresh the request token after identity change. Disallow cross-origin credential sharing, check browser Origin on hub negotiation, transports and WebSocket upgrade, and limit the hub to authorised subscription operations. CORS alone does not protect WebSockets. Enforce content security policy, output encoding and no unsafe message HTML.
- Register only Customer via Q23, normalise and uniquely validate email, confirm password and use Identity hashing and lockout-aware checks. Apply throttling, generic failures and distinct customer/staff portal checks. Temporary failed-login lockout is separate from disablement. Bootstrap first Admin and controlled test staff explicitly. No public staff claims or UI Admin creation.
- In P1 issue purpose-bound, time-limited Identity proofs paired with one-use challenge records. Bind proof to account, purpose, challenge ID and security stamp. Verify under lock and consume with the state change. Admin invites pending agents and can resend, invalidating earlier invitations. Reactivation must never bypass unfinished activation. Verify customer email. Use local capture in tests. Recommend requiring verification at P1 login, pending product confirmation for existing users and resend policy.
- For forgotten credentials return indistinguishable acknowledgement. Verify reset proof or current password for authenticated change. Revoke prior sessions on successful reset/change and require fresh sign-in. Never log proofs. Use short-lived link material cleared from browser navigation immediately, no third-party assets on action pages. Mail failure after commit leaves account state durable. Offer the approved resend or repeat recovery path. Do not add a broker.
- Logout revokes that session, expires the cookie and aborts its sockets, including other tabs sharing it. Other independent sessions remain valid. Disablement commits account change, global session revocation, requeue and audit together. Never restore previous sessions on reactivation.

## Resource matrix

| Capability | Customer | Agent | Admin |
| --- | --- | --- | --- |
| Login and own profile | Customer portal, own account | Staff portal, own account | Staff portal, own account |
| Queue and acceptance | None | Preview only, accept when eligible | No participant access |
| Read case and messages | Own current and historical only | Current assignment and cases held at final closure only | P1 audited read-only endpoint only |
| Send or change state | Send Waiting/Active, cancel Waiting, close Active | Reply or close own Active only | No participant operations, impersonation or takeover |
| Read positions and subscriptions | Own permitted thread and personal counters | Current assignments only for live streams and counts | No participant subscriptions or read markers |
| Staff management | None | Own preference only | Create and manage Agents only, no hard delete |
| Reporting and audit | None | None | P1 aggregate and append-only audit queries |

Use resource policies for HTTP and subscription handshake, resubscribe, invocation and publication. Server derives all routing scopes from current user ID and case/interval. A client-provided group name never grants access. Scope SQL reads to current authority at query time. Recheck before releasing protected projections and fail closed if account state is unavailable. Audit each Admin transcript disclosure before returning it, including page reads. Write Q63 staff login outcomes, creation, edit, activation resend, disablement, reactivation, assignment, requeue, closure and cancellation with Q63 fields. Exclude message bodies, proofs and personal query values.

### Connected-client revocation

SignalR caches connection identity. Maintain a local session-to-connection registry with abort handles and a generation per subscription. On logout, expiry or disablement deny future operations immediately using committed session state, evict subscriptions and abort affected connections. On requeue remove the former agent’s case grants across devices, invalidate local state and issue only a non-sensitive inbox refresh. No transcript in hints. Validate candidates against current membership and session before fan-out, including after missed eviction. Reject stale interval operations. Bound socket lifetime to the ticket deadline and re-establish with the renewed cookie. Expiry checks also run on timers for idle sockets. Clients clear local content on access loss. Already received bytes cannot be recalled.

Review against [Identity options](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0), [antiforgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0), [Angular security](https://angular.dev/best-practices/security), [SignalR authentication](https://learn.microsoft.com/en-us/aspnet/core/signalr/authn-and-authz?view=aspnetcore-10.0) and [Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0), reviewed 30 December 2026. Staff MFA, security, privacy and operational approval remain prerequisites for real data.
