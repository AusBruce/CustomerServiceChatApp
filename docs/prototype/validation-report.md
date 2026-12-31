# CS-005 validation report

**Review baseline** · 31 December 2026, Melbourne. Branch `prototype/CS-005-interactive-ui` from `b28b6b5572823d5f722e8cdfc2648ecf03c1422d`. [Final interaction acceptance](README.md) remains pending.

## Interaction reliability revision

The review baseline was `8ecee7996eef7ffdda825d18644c2113c0e81c23`. The product owner approved Harbour’s visual identity, palette, typography, layout, navigation, information hierarchy and responsive direction. Interaction corrections and final CS-005 acceptance remain pending. [PR #5](https://github.com/AusBruce/CustomerServiceChatApp/pull/5) remains unmerged.

### Reproduction and correction

- **R1** — The terminal handlers skipped the connectivity check applied to sends. S09 closed offline and S02 cancelled offline. The [model](../../prototype/customer-service/scripts/model.js) now checks connectivity, actor, session, current state, participant access and assignment again at confirmation. Requeue and disablement remain authoritative. Recovery never replays the action.
- **R2** — Full renders always scrolled to the end. In S13 the measured top offset changed from 436 to 8,624 CSS pixels. The [client](../../prototype/customer-service/scripts/app.js) appends live posts, retains the loaded window and anchors background refreshes by case, session, message sequence and relative offset. The 64 px follow threshold and temporary arrival count are independent of D1 read progress.
- **R3** — A 90 px scrolling failure area put Retry after the complete text. At 375 × 667 its lower edge measured 1,788 px against a 545 px clip boundary. [The recovery row](../../prototype/customer-service/scripts/workspace.js) now separates View and Retry from a clipped preview. D5 preserves the complete original and identity. The 44 px high Retry button measured 495–539 px in the revised mobile capture.

Before the fixes, UX-001, UX-002, UX-003 and UX-005 exposed the reported transitions, scroll jump and clipped action. UX-004 already passed. UX-006 exposed loss of composer focus after retry. Visual inspection also caught horizontal growth from unbroken text and a panned document at reduced height during revision testing. Both were corrected and checked again.

### Regression results

The [six browser tests](../../prototype/customer-service/tests/interactions.cjs) run through the existing harness. The retry matrix comprises 1440 × 900, 1280 × 720, 768 × 1024, 390 × 844, 375 × 667, 320 × 568 and 375 × 350. The last size emulates reduced keyboard space.

| Test | Finding | Scenario | Expected | Observed | Viewports | Result |
| --- | --- | --- | --- | --- | --- | --- |
| UX-001 | R1 | S09 plus stale confirmations | Block offline closure and require a fresh confirmation | Active assignment, draft, transcript, load and audit preserved. One explicit closure after recovery. Stale attempts denied before and after requeue. | 1440 × 900 | Pass |
| UX-002 | R1 | S02 and S03 | Block customer cancellation and closure offline | No false event or lost draft. Each explicit action succeeded once after reconnect. | 375 × 667 | Pass |
| UX-003 | R2 | S13 | Retain first visible sequence within 3 CSS px of its previous relative top | Anchor and read gap held through arrivals, recovery and reordered hints. Counts advanced from one to two to five. Keyboard activation reached the latest message. | 1440 × 900, 375 × 667 | Pass |
| UX-004 | R2 | S03 near bottom | Follow arrivals inside 64 px without duplicates | Latest post visible, no indicator, editable composer and four unique additions after two arrivals, reversed hints and sync. | 1440 × 900, 375 × 667 | Pass |
| UX-005 | R3 | S03 with failed 2,000-grapheme sends | Keep Retry, input and Send reachable before any corrective scrolling | Unbroken and multilingual emoji fixtures passed viewport, ancestor clipping and centre hit tests. Original text and keyboard recovery verified. | All seven retry sizes | Pass |
| UX-006 | R3 | S03 failed save and lost acknowledgement, S06 stale retry | Preserve ID, author, case, interval, text and newer draft | Rapid retries produced one copy, with no count increase for acknowledgement loss. Focus returned. Terminal and requeued retries denied. | 375 × 667 and 1440 × 900 | Pass |

### Revision execution

Port 8275 was occupied. The existing isolated Node v24.24.0, Playwright Core 1.66.1, Chrome 159.0.8154.113 and axe-core 4.14.1 environment was reused. Actual commands from the repository root follow. Start the server in a separate terminal and substitute your own temporary NODE_PATH when reproducing.

```sh
python3 -m http.server 8276 --bind 127.0.0.1 --directory prototype/customer-service
PROTOTYPE_URL=http://127.0.0.1:8276/ NODE_PATH=/private/tmp/cs005.TBLLwIfi/node_modules node prototype/customer-service/tests/review.cjs regressions
PROTOTYPE_URL=http://127.0.0.1:8276/ NODE_PATH=/private/tmp/cs005.TBLLwIfi/node_modules node prototype/customer-service/tests/review.cjs matrix views flows regressions
```

The combined run passed the 11 original viewport journeys below, 26 views at both widths, S01–S16, reduced-height checks and UX-001–UX-006. No unexpected horizontal overflow, browser errors, failed requests or reported axe violations across 52 route scans. A separate temporary Chrome check also scanned offline feedback, arrivals, failure and the original-message dialog at 1440 × 900 and 375 × 667. All eight additional scans returned zero violations for the same selected rule tags.

### Focused visual evidence

Compared the reviewed desktop and mobile layouts with the revised states. The original gallery remains intact. Changes are confined to feedback and recovery interactions. Inspect [offline closure](screenshots/offline-closure.png), [reading history](screenshots/reading-history.png), [desktop retry](screenshots/retry-desktop.png), [mobile retry](screenshots/retry-mobile.png) and [reduced-height retry](screenshots/retry-short.png).

## Original prototype execution

The static prototype was served on loopback. Tooling was installed in a temporary directory only. Node v24.24.0, Playwright Core 1.66.1, headless Google Chrome 159.0.8154.113 and axe-core 4.14.1 were used. Commands from the repository root follow. Run the server separately and use a fresh temporary prefix on another machine.

```sh
python3 -m http.server 8275 --bind 127.0.0.1 --directory prototype/customer-service
```

```sh
npm install --prefix /private/tmp/cs005.TBLLwIfi --ignore-scripts --no-audit --no-fund playwright-core axe-core prettier
/private/tmp/cs005.TBLLwIfi/node_modules/.bin/prettier --write --single-quote --print-width 110 prototype/customer-service
CAPTURE=docs/prototype/screenshots NODE_PATH=/private/tmp/cs005.TBLLwIfi/node_modules node prototype/customer-service/tests/review.cjs matrix views flows
NODE_PATH=/private/tmp/cs005.TBLLwIfi/node_modules node prototype/customer-service/tests/review.cjs matrix views flows
git diff --check
git diff --cached --check
```

For a repeatable review omit the formatting and capture steps. Install `playwright-core@1.66.1` and `axe-core@4.14.1` in a temporary directory, set NODE_PATH to its node_modules directory and use a machine with Chrome installed. [The harness](../../prototype/customer-service/tests/review.cjs) accepts PROTOTYPE_URL for a different local port.

## Observed results

| Exercise | Observed result |
| --- | --- |
| Desktop | Passed at 1920 × 1080, 1440 × 900, 1439 × 900, 1280 × 720 and 1200 × 800 |
| Tablet | Passed at 1199 × 800 and 768 × 1024 |
| Narrow | Passed at 767 × 920, 390 × 844, 375 × 667 and 320 × 568 |
| Journey at every size | Reset, select chat, inspect queue, create enquiry, accept, reply, switch identities, close, open overview and management, filter analytics. No detected page-wide overflow, console errors or failed asset responses. |
| All routes | 26 views at 1440 × 900 and 320 × 568. 52 scans with no reported axe violations in the selected WCAG A/AA rule tags after label corrections. |
| Scenario checks | S01–S16 exercised across the suite. Checked failed input retention, duplicate prevention, retry identity, conflicting acceptance, capacity, cancellation, closure, recovery, unread gap, clock expiry, reassignment, former-agent denial, disablement and audited admin access. |
| Other interactions | Simulated registration, verification, recovery, activation, wrong portal, refresh and Back, modal focus and Escape, reset, multilingual input and a 2,000-character unbroken message |
| Short viewport | 375 × 350 reduced-height emulation. The initial Send label wrapped vertically. Fixed and visually rechecked the button and composer. Added a button height assertion. |
| Visual review | Inspected desktop, tablet and mobile screenshots, grouped rows, queue density, details drawer, labels and data visualisations. See [accessibility notes](responsive-accessibility.md). |

## Acceptance mapping

| CS-005 criteria | Review evidence |
| --- | --- |
| AC-01–AC-06 | [Screen inventory](screen-inventory.md), shared state, role journeys and staff permissions |
| AC-07–AC-09 | Width matrix, breakpoint assertions, responsive layouts and overflow checks |
| AC-10–AC-12 | [Scenario catalogue](user-flows.md), P0 direct reads and exclusions, P1 recovery and administration |
| AC-13–AC-15 | [D1–D8](product-owner-decisions.md), keyboard sample, accessibility scans and gallery |
| AC-16–AC-19 | Local no-build launch, deterministic reset, isolated files and review against [deferred scope](../releases/future-backlog.md) |
| AC-20 | Visual direction approved. Interaction review and final acceptance pending. |

## Gallery

Desktop captures use 1440 × 900. Mobile captures use 390 × 844. The desktop inbox includes the selected chat in the same view.

| Surface | Desktop | Mobile |
| --- | --- | --- |
| Customer home | [Desktop](screenshots/home-desktop.png) | [Mobile](screenshots/home-mobile.png) |
| New enquiry | [Desktop](screenshots/enquiry-desktop.png) | [Mobile](screenshots/enquiry-mobile.png) |
| Waiting | [Desktop](screenshots/waiting-desktop.png) | [Mobile](screenshots/waiting-mobile.png) |
| Active customer | [Desktop](screenshots/customer-chat-desktop.png) | [Mobile](screenshots/customer-chat-mobile.png) |
| Agent inbox and chat | [Desktop](screenshots/inbox-desktop.png) | [Mobile](screenshots/inbox-mobile.png) · [Selected chat](screenshots/agent-chat-mobile.png) |
| Shared queue | [Desktop](screenshots/queue-desktop.png) | [Mobile](screenshots/queue-mobile.png) |
| Overview | [Desktop](screenshots/overview-desktop.png) | [Mobile](screenshots/overview-mobile.png) |
| Agent management | [Desktop](screenshots/agents-desktop.png) | [Mobile](screenshots/agents-mobile.png) |
| Analytics | [Desktop](screenshots/analytics-desktop.png) | [Mobile](screenshots/analytics-mobile.png) |

## Limits

Chrome viewport emulation only. No physical keyboard overlays, real touch devices, assistive-technology sessions or cross-browser certification. Tests sample interactions and do not exhaust all role, state and width combinations. Reconnection steps are accelerated. The reviewer can force missing and reordered hints. Simulated time, identity, in-memory rules and browser storage cannot establish production security, server concurrency, database integrity, notification reliability or release performance. Reporting uses synthetic event times and a demonstration retention boundary. No production application, CI, database or deployment testing was performed.
