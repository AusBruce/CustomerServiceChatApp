# P1 · v1.0.0 · Complete Portfolio MVP

**Objective** — let customers resume support, agents manage work and administrators inspect service quality in a measured synthetic demonstration.

**Entry** — retain the [P0 journey and all applicable checks](p0-walking-skeleton.md). Depend on stable case and message identities, preserved UTC history, scoped subscriptions, controlled staff identities and isolated recovery fixtures. Use the approved responsive prototype and CS-004 decisions for delivery.

## Additional acceptance evidence

The references below organise evidence for the [18 additional criteria](../requirements/verification.md). Their original wording governs acceptance.

| Reference | Evidence to collect |
| --- | --- |
| P1-AC-01 | Verify customer email, one-time staff activation, password recovery, reset and change. Exercise secure renewal and revocation. Local mail capture suffices for tests. Q26 session timings remain candidates for CS-004. |
| P1-AC-02 | Demonstrate Read only for incoming messages rendered in the visible selected conversation. Compare persisted positions, assigned-thread and total counts after refresh and across windows. Exclude own and system messages. |
| P1-AC-03 | Lose notifications with and without disconnect. Reauthorise, resubscribe and reconcile once. Restore pending text, unread counts and availability. Capture Q75 states, retry timing and manual retry. |
| P1-AC-04 | Compare tabs and independent sessions. Logging out one independent session leaves others active. Capacity remains three per agent across devices. |
| P1-AC-05 | Exercise grace expiry, reconnection and restart using the timeline below. |
| P1-AC-06 | Disable an agent during active work and acceptance. Revoke all sessions and release assignments immediately. Verify reactivation and preserved closed history. |
| P1-AC-07 | Compare the dashboard, all report filters and agent measures with SQL, including empty samples and Melbourne daylight-saving transitions. |
| P1-AC-08 | Walk the 26 views below. Include default Inbox, queue filters, customer history, agent management, restricted transcripts and audit queries. |
| P1-AC-09 | Supply automation results for all eight races with initial and final ownership and conflict counts. |
| P1-AC-10 | Supply results for all 16 end-to-end journeys, including reconnect, mobile and multi-tab reads. |
| P1-AC-11 | Publish workload, environment, timing distributions and errors against all MVP thresholds. |
| P1-AC-12 | Provide line coverage by area and explicit evidence for each critical rule. |
| P1-AC-13 | Combine automated and manual WCAG 2.2 AA evaluation, including accessible chart alternatives. Resolve critical barriers. |
| P1-AC-14 | Supply candidate results for all five planned CI jobs. |
| P1-AC-15 | Rebuild the isolated Azure demonstration from Bicep and show separate migration handling. |
| P1-AC-16 | Exercise the actual demo and distinguish measured cost from forecasts. Document shutdown and cleanup. |
| P1-AC-17 | Demonstrate isolated backup, restore, relationship and count checks and application rollback using the retained artefact. |
| P1-AC-18 | Link each delivered increment to evidence, including security, retention, observability and operational guidance. |

## Availability and access timeline

1. Default to Available. Away blocks new work while permitting current replies. Busy reflects capacity, then restores the previous preference. Track connectivity separately. One remaining connection prevents Offline.
2. On last disconnect the agent is Offline. Reconnection before five continuous minutes preserves assignments. Away alone never releases a case. Customer disconnect has no assignment effect.
3. At five continuous minutes offline, requeue still-active cases once, notify participants and reconcile expired timers after restart or wake. Disablement bypasses the grace period. These are the only automatic requeue triggers in the MVP.
4. Reset `CurrentQueuedAt`. Preserve `CreatedAt`, `FirstAssignedAt`, `FirstResponseAt`, every assignment interval and the full transcript. Revoke former agent access including subscriptions at requeue. A new assignee sees the full current transcript.
5. A customer may cancel Waiting even after requeue. Preserve earlier assignments. Only the customer or current assigned agent may close Active. Record final closure in `ClosedAt`. Closed and Cancelled remain terminal.
6. Customers see their own history. An agent may read current assignments and cases held at final closure. Earlier assignment alone grants no history access. Admin transcript reads require audit and allow no messaging, takeover or impersonation.

## Logical view walkthrough

Use the [approved screen inventory](../requirements/README.md). Shared components may provide equivalent capabilities.

| Area | IDs and views | Review focus |
| --- | --- | --- |
| Account | UI-001 Customer login, UI-002 Registration, UI-003 Staff login, UI-004 Forgot password, UI-005 Reset password, UI-006 Email verification, UI-007 Activation | Portal separation and one-time staff activation |
| Customer | UI-008 Home, UI-009 New enquiry, UI-010 Chat, UI-011 History, UI-012 Profile | Continue existing work, latest 30 messages and older cursor batches of 30 without scroll jumps. Own terminal history newest first, 10 per page with status filter. |
| Agent | UI-013 Inbox, UI-014 Queue, UI-015 Chat, UI-016 History, UI-017 Profile | Queue category filtering and sorting, current status, agent, creation and assignment times, authorised history |
| Admin | UI-018 Overview, UI-019 Agent list, UI-020 Create agent, UI-021 Agent details, UI-022 Conversation list, UI-023 Transcript, UI-024 Analytics, UI-025 Audit logs, UI-026 Profile | Search and manage staff, inspect workload and filter cases by ID, email, agent, category, status, date and order reference. Sort by creation or wait and page 20 server-side. |

On mobile, compare Home, Chat, History and Profile for customers with Inbox, Queue, History and Profile for agents. Check Back and a composer above the keyboard. On desktop, verify compact global navigation and the full list, chat and context workspace at the appropriate widths.

Only Admin creates Agents. No self-promotion or UI creation of Admin. Distinguish PendingActivation, Active and Disabled from temporary lockout. Test name edits, state filters, activation resend and no hard delete. Apply Q63’s full event and field list, exclude secrets and message bodies and permit only Admin audit queries with no ordinary update or delete endpoint.

## Reporting and decision

Persist UTC. Report DD/MM/YYYY in Australia/Melbourne with half-open local days. Reconcile Today, Yesterday, Last 7 Days (default), Last 30 Days and custom periods up to 90 days. Refresh related KPIs, tables and charts together. Compare live waiting, active, available and workload against authoritative snapshots. Refresh daily KPIs every 60 seconds and historical data on entry, filter change or manual refresh.

- Verify today’s creations, closures and average first response, current counts, longest waits, daily volumes, category and status breakdowns and daily mean first response.
- Measure first wait to first assignment and first response to first human agent reply from creation across requeues. Ignore system posts, omit missing endpoints from averages and show sample sizes. Mean duration uses Closed cases only. Closure does not establish resolution.
- Count cancellations, including after requeue, against all cases created in the same period. Display N/A for an empty denominator. Counts can change until termination.
- Reconcile each agent’s successful accepts, final-assignee closures, current active load and mean delay from assignment to that agent’s first reply.

**Exit** — retain P0, meet all 18 additional checks and review [quality evidence](release-quality-gates.md) against the [matrix](requirements-traceability.md). Address stale access, timer recovery, data drift and demo spend before approval. P2 and P3 remain outside this portfolio release. Production requires separate authorisation and controls including staff MFA. Future availability and recovery objectives do not apply to this demo.
