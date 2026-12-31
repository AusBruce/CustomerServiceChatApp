# Approved supplementary product decisions

**Approved by the product owner for CS-005.** These statements supplement [Q1–Q90](../requirements/decisions.md) and [release boundaries](../releases/release-roadmap.md). They settle the indicated behaviours while the [architecture records](../adr/README.md) retain their existing statuses. Prototype approval remains pending.

## D1 · Read receipts and unread messages

Q13, Q15–Q18 · [ADR-007](../adr/ADR-007-message-recovery.md), [ADR-009](../adr/ADR-009-angular-state.md)

Keep a contiguous read cursor. Only incoming human messages actually viewed in the visible selected conversation qualify. Own and system posts do not block progress. Never skip unseen incoming messages, including those on unloaded pages. Offer Jump to first unread. Receipts may be delayed until gaps close. Do not store per-message receipts. Review S13.

## D2 · Authentication and sessions

Q25–Q27, Q33, Q77 · [ADR-005](../adr/ADR-005-authentication.md)

Target ASP.NET Core Identity with protected HttpOnly cookies. Use 15-minute access tickets. Customer sessions last at most seven days and staff sessions at most eight hours with a 30-minute inactivity limit. Passive viewing, polling and SignalR heartbeats do not extend staff activity. P1 may renew an eligible session after browser sleep. Revoked, disabled or expired sessions require sign-in. S15 advances simulated time only.

## D3 · Email verification

Q23–Q25, Q28 · [ADR-005](../adr/ADR-005-authentication.md)

P0 permits explicit login after registration. P1 requires verified customer email first. Give the same neutral registration acknowledgement regardless of existing membership. Verification and recovery use local interactions only. No email leaves the browser.

## D4 · Agent disconnection

Q33, Q37–Q38, Q75, Q87 · [ADR-008](../adr/ADR-008-presence.md)

After five continuous minutes without any agent connection, requeue eligible active work. Earlier reconnection retains ownership. For unobserved process failure approximate the start from the last durable observation, targeting 15-second intervals. Reconcile elapsed deadlines on restart or wake. S09 and S10 simulate the boundary.

## D5 · Validation and retry

Q12–Q14, Q20, Q42, Q74, Q78 · [ADR-007](../adr/ADR-007-message-recovery.md)

All human messages, including the first, accept 1–2,000 user-visible characters and reject whitespace alone. Optional order references allow up to 50. Count graphemes where practical. Manual retries preserve the original text and logical identity. Retain idempotency information with the retained message. A lost acknowledgement cannot create another copy. Review S06 and S07.

## D6 · Reporting

Q52–Q59, Q62, Q66–Q67, Q78 · [ADR-010](../adr/ADR-010-reporting.md)

Use Australia/Melbourne dates. Count new conversations by creation and closures by closure. Measure wait from creation to first assignment, first response from creation to first human agent reply, Closed duration from creation to closure, and agent reply delay from acceptance to that agent’s first reply in the same interval. Use cancellations in the creation cohort divided by that cohort. Omit missing endpoints, display sample sizes and show N/A without a valid sample. Identify unavailable periods under the 90-day terminal-case retention target. S16 exercises missing data.

## D7 · Existing data

Q76, Q78, Q90 · [ADR-012](../adr/ADR-012-incremental-migration.md)

Preserve the legacy database. Use synthetic fixtures exclusively. Do not migrate, delete or connect to existing data.

## D8 · Deployment

Q86–Q88 · [ADR-011](../adr/ADR-011-azure-hosting.md)

Local development comes first. Docker remains the future development direction. Target Azure Container Apps and Azure SQL, initially with one application replica. Keep the legacy deployment workflow disabled. Provision no cloud resources and incur no cloud costs for this demonstration.
