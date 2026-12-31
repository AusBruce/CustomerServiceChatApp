# Harbour · Customer service prototype

**CS-005 · Visual design approved. Final acceptance pending.** The product owner approved the Harbour identity, colour palette, typography, information hierarchy, layouts, navigation and responsive direction for all three workspaces. Interaction corrections R1–R3 await independent review. [PR #5](https://github.com/AusBruce/CustomerServiceChatApp/pull/5) remains open and unmerged.

Harbour is a fictional design for one retailer. Every account, action, message, timer and metric is simulated.

## Launch locally

From the repository root with Python 3 installed, run

```sh
python3 -m http.server 8275 --bind 127.0.0.1 --directory prototype/customer-service
```

Open [the local prototype](http://127.0.0.1:8275/) in a modern browser. Stop the server with Ctrl+C. No build, package installation or application services are needed. Use a dedicated local browser profile with storage enabled. Opening the HTML as a file will not reliably load the modules.

## First five minutes

1. Start in Alex Morgan’s **Inbox**. On a phone select Mia Chen. Compare the selected case, workload and context. Use the information button at narrower widths.
2. Open **P1 Simulation** in the header (**P1 Demo** on mobile). The sliders button is a review utility. Choose Customer, Agent or Admin, or select a specific identity. Cases stay shared across switches. Use a single tab for the scripted review.
3. Select **S01**, then **Load scenario**, and follow [creation through closure](user-flows.md). Loading a scenario replaces the demonstration. **Reset demo** restores the original P1 fixtures and clock.
4. Change **Release preview** to P0 for the walking skeleton. Use explicit Earlier messages and direct closed-case access. Return to P1 for recovery, read receipts, history, full workspaces and administration. The panel identifies scenarios that explicitly load P1.
5. For account flows choose **Sign in page**. Use the prefilled simulated password selection. Customer `mia.chen@example.test`, Agent `alex.morgan@example.test` and Admin `sam.taylor@example.test` use separate customer and staff entry points. Try Incorrect entry. Use only made-up names, `@example.test` addresses and fictional text.

## Review material

- [Approved supplementary decisions D1–D8](product-owner-decisions.md)
- [Design system](design-system.md) and [responsive accessibility review](responsive-accessibility.md)
- [All 26 views and traceability](screen-inventory.md)
- [Role walkthroughs and S01–S16](user-flows.md)
- [Validation, reproduction commands and screenshot gallery](validation-report.md)

[Prototype source](../../prototype/customer-service/index.html) uses local ES modules and SVG. The [approved requirements](../requirements/README.md), [release scope](../releases/README.md) and [proposed architecture](../architecture/README.md) remain separate.

## Limits and sign-off

The shared fixture lives in localStorage. Tab-specific navigation, simulated identity and drafts use the hash and sessionStorage. Reset before handing over the device. Browser tools can inspect or alter everything. Never enter personal data, actual order references or secrets. There is no server-side enforcement, inbox delivery, external integration, production authentication or transactional durability. The clock advances through reviewer actions. Concurrent browser writes may overwrite one another.

Use [the three review exercises](user-flows.md) to check offline terminal actions, reading position during arrivals and long-message recovery. Review error recovery and accessibility on target devices. Record approval separately before implementing pages. Neither this review nor the supplementary decisions authorise production deployment.
