# Harbour design system

[Prototype guide](README.md) · [CSS](../../prototype/customer-service/styles/app.css) · [Shared controls](../../prototype/customer-service/scripts/ui.js)

## Visual language

The wave inside the speech bubble identifies a single support desk. A consistent white header separates identity and availability from workspace navigation. The dashed simulation button opens reviewer tools outside the product flows. The selected conversation uses a blue leading edge and tinted background. White inbound bubbles and blue outbound bubbles keep chronology visible without repeating speaker headings visually. The transcript also supplies author text.

| Token or pattern | Value | Use |
| --- | --- | --- |
| `--ink`, `--muted` | #14233E, #50627B | Primary copy, timestamps and supporting labels |
| `--nav`, `--blue`, `--blue-dark` | #122745, #175CD3, #1048AC | Rail, primary action, hover |
| `--tint`, `--canvas`, `--line` | #EDF4FF, #F5F8FC, #DEE5EE | Selection, page canvas, dividers |
| `--good`, `--warn`, `--danger` | #08644C, #854700, #AB263D | Available or active, waiting or busy, failed or destructive |
| Typography | System sans serif, 15 px body, 12–14 px metadata, 18 px section titles, 26 px page titles | Local fonts, smaller page headings on phones |
| Spacing | 4, 8, 12, 16, 24, 32 px | Compact controls, form gaps, panels and workspace gutters |
| Radius and elevation | 8–12 px controls and panels, 16 px asymmetric bubbles, `--shadow` | Borders define surfaces. Dialogs use a stronger shadow and backdrop |
| Focus and status | `--focus`, contrasting rail outline, text pills, tick icons | Keep state distinguishable with text, shape and position |

The [local mark](../../prototype/customer-service/assets/mark.svg) and inline stroke icons are original vectors. Decorative SVGs are hidden from assistive technology. Initials distinguish synthetic users. Colour conveys no additional permission or priority.

## Component handoff

| Prototype pattern | Interaction contract | Potential Angular Material and CDK mapping |
| --- | --- | --- |
| Shell, navigation and details | Current route, collapsible tablet rail, phone Back and safe-area navigation | Router links, sidenav, CDK breakpoint observer |
| Inbox and queue | Selected row, workload, visible unread count, limited preview | List, badge, typed feature service |
| Chat and composer | Ordered transcript, independent read cursor, retained draft, explicit retry | Standalone chat components, reactive form, scroll dispatcher |
| Account and enquiry | Persistent labels, inline errors, grapheme count, disabled submit while sending | Form field, select and validation functions |
| Confirmation and review tools | Native modal, labelled heading, keyboard dismissal | Dialog and focus management. Exclude prototype controls from product builds |
| Reports and management | Shared filters, labelled counts and responsive detail rows | Table, paginator and accessible chart equivalents |

Keep tokens in an SCSS theme in a future implementation. Component-local Signals could express selection and derived counts, with RxJS for transport and cancellation. See [ADR-009](../adr/ADR-009-angular-state.md). No Angular migration is part of this design.

See [responsive behaviour and accessibility](responsive-accessibility.md) for the layout ranges and limitations.
