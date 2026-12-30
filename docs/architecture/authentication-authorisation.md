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
- Apply the proposed [ticket and session rules](#ticket-and-session-clocks) below. The server evaluates all deadlines in UTC. Client timers are advisory.
- Bootstrap antiforgery on same-origin GET. Pair the framework secret cookie with a separate script-readable request token cookie for Angular’s XSRF header. Validate on unsafe API calls including login, renew and logout. Refresh the request token after identity change. Disallow cross-origin credential sharing, check browser Origin on hub negotiation, transports and WebSocket upgrade, and limit the hub to authorised subscription operations. CORS alone does not protect WebSockets. Enforce content security policy, output encoding and no unsafe message HTML.
- Register only Customer via Q23, normalise and uniquely validate email, confirm password and use Identity hashing and lockout-aware checks. Apply throttling, generic failures and distinct customer/staff portal checks. Temporary failed-login lockout is separate from disablement. Bootstrap first Admin and controlled test staff explicitly. No public staff claims or UI Admin creation.
- In P1 issue purpose-bound, time-limited Identity proofs paired with one-use challenge records. Bind proof to account, purpose, challenge ID and security stamp. Verify under lock and consume with the state change. Admin invites pending agents and can resend, invalidating earlier invitations. Reactivation must never bypass unfinished activation. Verify customer email. Use local capture in tests. Recommend requiring verification at P1 login, pending product confirmation for existing users and resend policy.
- For forgotten credentials return indistinguishable acknowledgement. Verify reset proof or current password for authenticated change. Revoke prior sessions on successful reset/change and require fresh sign-in. Never log proofs. Use short-lived link material cleared from browser navigation immediately, no third-party assets on action pages. Mail failure after commit leaves account state durable. Offer the approved resend or repeat recovery path. Do not add a broker.
- Logout revokes that session, expires its cookies and aborts its sockets, including other tabs sharing it. Other independent sessions remain valid. Disablement commits account change, global session revocation, requeue and audit together. Never restore previous sessions on reactivation.

### Public registration (P0 and P1)

For a valid submission return the same **202 Accepted** and fixed acknowledgement whether the normalised email is new, already registered in any role or state, or loses a uniqueness race. Apply the same account-independent field and password checks before lookup. Use the same response shape, size, header policy and navigation. No identity, account-specific cookie, automatic login, redirect or duplicate-specific error. Apply uniform throttling and comparable password-processing work. Keep mail delivery outside the response path. Restrict duplicate diagnostics to redacted internal records.

Create only a new Customer. Never modify an existing account, its credentials, privileges or sessions through registration. In P1 send verification for a newly created customer privately. Existing-account mail and verification resend policy remain open. Compare fresh, repeated, concurrent and differently cased submissions across customer and staff fixtures for observable response and timing differences. Verify a single account and a separate explicit login. See [OWASP authentication guidance](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html).

### Ticket and session clocks

**Q26 proposal pending product review.** Distinguish the short access ticket from authority to renew the same session. P0 supports secure sign-in and logout with interactive sign-in after ticket expiry. P1 adds renewal, including after browser suspension. The durations below are candidates.

| Clock | Proposed enforcement |
| --- | --- |
| Access ticket | Limit to 15 minutes from issue, capped by absolute session expiry. No sliding renewal on ordinary requests. An expired ticket authorises neither API data nor hub traffic. |
| Server session | Fix ExpiresAt at original login plus seven days for customers or eight hours for staff. Never move this deadline on renewal. Check account state, stamp and revocation even with an unexpired ticket. |
| Staff idle | For Agent and Admin deny at LastActivityAt plus 30 minutes. Initialise on login. Only accepted, foreground user actions such as explicit navigation or sending a reply may advance it, after checking expiry. Renewal, passive viewing, polling, retries, heartbeat and reconnect never count. Confirm the qualifying action list. |

At equality the relevant deadline has expired. Any earlier revocation, disablement, idle or absolute limit wins. Expiring a ticket alone does not extend or end a renewable P1 server session.

**P1 renewal proposal.** Issue a separate purpose-protected Secure, HttpOnly, host-only SameSite=Lax cookie scoped to `/api/v1/auth` with expiry no later than the server session deadline, bound to this session and stamp. Accept it only for renewal and logout, never as application or hub authorisation. Require antiforgery and same-origin checks even after access expiry. Refresh the antiforgery pair for the current authentication context when necessary. Validate and serialise against the session row. A live session may receive a fresh access ticket before or after ticket expiry without changing LastActivityAt or the absolute deadline. Reject missing or invalid renewal authority or expired sessions with 401. Clear both cookies on logout and revoke the session. This longer-lived credential increases exposure if stolen. Confirm this trade-off versus interactive sign-in on every lapse.

**Sleep and sockets.** On wake, suspend protected rendering and sends. Revalidate the session, attempt P1 renewal once if eligible, then reload grants before reconnecting. An expired staff ticket after 20 idle minutes could renew. At 30 idle minutes or the absolute limit require sign-in. Never revive an old session from browser state. See [OWASP session guidance](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html).

## Resource matrix

| Capability | Customer | Agent | Admin |
| --- | --- | --- | --- |
| Login and own profile | Customer portal, own account | Staff portal, own account | Staff portal, own account |
| Queue and acceptance | None | Preview only, accept when eligible | No participant access |
| Read case and messages | P0 own known cases, including read-only Closed and Cancelled. P1 adds history browsing. | P0 current assignment or direct read-only access to a known Closed case held at final closure. P1 adds browsing of those closed cases. | P1 audited read-only endpoint only |
| Send or change state | Send Waiting/Active, cancel Waiting, close Active | Reply or close own Active only | No participant operations, impersonation or takeover |
| Read positions and subscriptions | Own permitted thread and personal counters | Current assignments only for live streams and counts | No participant subscriptions or read markers |
| Staff management | None | Own preference only | Create and manage Agents only, no hard delete |
| Reporting and audit | None | None | P1 aggregate and append-only audit queries |

For a Closed case, require the agent’s interval ending in closure, regardless of which participant closed. The cleared current owner and an earlier assignment are insufficient. Requeue ends access immediately. A later acceptance grants access under the new interval only. Cancelled cases have no final closing agent. Apply the same decision on direct detail, refresh and every message page. A terminal read grants no transcript mutation or live subscription. The separate P1 proposal for customer read metadata remains subject to [product confirmation](README.md). Only P1 exposes history lists.

Use resource policies for HTTP and subscription handshake, resubscribe, invocation and publication. Server derives all routing scopes from current user ID and case/interval. A client-provided group name never grants access. Scope SQL reads to current authority at query time. Recheck before releasing protected projections and fail closed if account state is unavailable. Audit each Admin transcript disclosure before returning it, including page reads. Write Q63 staff login outcomes, creation, edit, activation resend, disablement, reactivation, assignment, requeue, closure and cancellation with Q63 fields. Exclude message bodies, proofs and personal query values.

### Connected-client revocation

SignalR caches connection identity. Maintain a local session-to-connection registry with abort handles and a generation per subscription. On logout, expiry or disablement deny future operations immediately using committed session state, evict subscriptions and abort affected connections. On requeue remove the former agent’s case grants across devices, invalidate local state and issue only a non-sensitive inbox refresh. No transcript in hints. Validate candidates against current membership and session before fan-out, including after missed eviction. Reject stale interval operations. Bind each connection to its original ticket deadline. HTTP renewal cannot update the socket principal. Close at that deadline or earlier session invalidation, checking idle and absolute limits on timers as well as before invocation and delivery. Reconnect with a valid ticket and reauthorise every subscription. Follow the [last-connection rule](agent-presence.md) even when the browser sleeps. Clients clear local content on access loss. Already received bytes cannot be recalled.

Review against [Identity options](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0), [antiforgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0), [Angular security](https://angular.dev/best-practices/security), [SignalR authentication](https://learn.microsoft.com/en-us/aspnet/core/signalr/authn-and-authz?view=aspnetcore-10.0) and [Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0), reviewed 30 December 2026. Staff MFA, security, privacy and operational approval remain prerequisites for real data.
