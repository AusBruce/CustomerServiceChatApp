# P0 · v0.1.0 · Walking Skeleton

**Objective** — prove that one registered customer and one provisioned human agent can complete a durable case for a single retailer, including on mobile. Use synthetic accounts and content only.

**Entry** — use the [approved case rules](../requirements/README.md), controlled local Docker and migration setup, secure configuration and a repeatable fixture. Resolve architecture dependencies through CS-004 and obtain CS-005 approval before page implementation. Keep database setup isolated from shared resources. Provision the first Admin and controlled test staff without public privilege assignment.

## Happy-path demonstration plan

Use independent customer and agent clients. Repeat the core journey on desktop and mobile. Capture redacted observations for the [original acceptance criteria](../requirements/verification.md).

| Step | Demonstration and expected result | Check references |
| --- | --- | --- |
| 1 | Register with first name, last name, email, password and confirmation. No dating fields, phone or photo are required. Sign in by email through the customer portal. Confirm Start or Continue, then exercise sign-out and return. | P0-AC-01 |
| 2 | Sign in through staff login as a provisioned Agent. Open Inbox and follow the empty-state Queue shortcut. | P0-AC-02 |
| 3 | Start a new enquiry. Select one of the six Q5 categories, enter a non-blank 1–2,000 character message and optionally up to 50 characters of free-text order reference. No external lookup. | P0-AC-03 |
| 4 | Submit once. Inspect the Waiting case and first message committed together with UTC timestamps. The customer sees elapsed wait, status and Cancel, without an ETA or queue-position promise. | P0-AC-03, P0-AC-04 |
| 5 | Observe live queue additions ordered by longest current wait first. Show only ID, display name, category and wait. The customer can send further messages with no agent online. | P0-AC-05, P0-AC-10 |
| 6 | Select freely. Server eligibility checks leave one current owner. Remove the case from the queue and open it automatically with name, email, case ID, category and optional order reference. | P0-AC-05, P0-AC-06, P0-AC-07 |
| 7 | Exchange live text in both directions. Observe server lifecycle messages, Sending and Sent. Persist before acknowledging or broadcasting. Only the assigned agent can reply while Active. | P0-AC-08, P0-AC-09 |
| 8 | Leave the customer page and refresh both clients. Re-enter the same unfinished conversation and compare persisted messages, including those sent during absence. Customer disconnection does not close or release the case. | P0-AC-10 |
| 9 | In separate runs close Active as customer and as current assigned agent. Verify both clients observe closure and the agent regains capacity. | P0-AC-12 |
| 10 | Check Closed is read-only. Start a new case, cancel while Waiting and verify queue removal. Both terminal states stay read-only and cannot reopen. A later case may reuse the same order reference. | P0-AC-11, P0-AC-13 |

## Failure demonstrations

| Synthetic exercise | Expected evidence | Check references |
| --- | --- | --- |
| Attempt staff access through public registration or customer login. Attempt unrelated history, subscriptions and sends. | Exactly one business role per account. Public registration grants Customer only. HTTP and SignalR reject unrelated access without disclosing content. | P0-AC-02, P0-AC-14 |
| Submit invalid input, repeat submit, then interrupt the first transaction. | Disable duplicate submission, preserve failed input and show safe errors. Neither case nor first message survives rollback. No early success notification. | P0-AC-03 |
| Create from competing tabs and devices, then try concurrent accepts on one case and across an agent’s remaining slots. | At most one Waiting or Active case per customer and three Active assignments per agent across all sessions. One winner per accepted case. | P0-AC-04, P0-AC-06, P0-AC-07 |
| Fail a message save, then lose an acknowledgement after a successful save. | Failed retains text. Manual retry uses the same identity. Exactly one durable message and no pre-commit Sent or broadcast. | P0-AC-08, P0-AC-09 |
| Race cancellation with acceptance and race both closures. Try editing or retracting sent messages and sending after termination. | One valid transition. Sent messages remain immutable throughout. Neither terminal state permits new messages or reopening. | P0-AC-11, P0-AC-12, P0-AC-13 |

## Exit and limits

- **P0-AC-15** — demonstrate the responsive core journey with keyboard, touch, text labels, screen-reader support, visible mobile composer and loading, offline, empty and error states.
- **P0-AC-16** — retain successful applicable builds, unit, database and smoke results. Include transaction, logging, exception handling, secret handling, authorisation and basic accessibility evidence.
- **P0-AC-17** — reproduce the documented local setup from a clean clone with controlled configuration and migrations. Retain setup, branch and PR guidance.

Require evidence for all 17 checks and the P0 increments in the [matrix](requirements-traceability.md), including [supplemental checks](release-quality-gates.md). These demonstrations are plans. The principal risks are legacy pre-save notifications, unguarded access paths, destructive startup and inadequate regression coverage.

Exclude advanced analytics, full administration, P1 recovery and read features, AI, attachments, external business integrations and production deployment. P1 adds the timed agent requeue policy. No P0 demonstration authorises real data.
