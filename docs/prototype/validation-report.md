# CS-005 validation report

**Review baseline** · 31 December 2026, Melbourne. Branch `prototype/CS-005-interactive-ui` from `b28b6b5572823d5f722e8cdfc2648ecf03c1422d`. [Product-owner review](README.md) remains pending.

## Execution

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
| AC-20 | Pending owner acceptance of design, navigation, errors, accessibility and role workflows |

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
