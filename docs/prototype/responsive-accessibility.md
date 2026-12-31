# Responsive and accessibility review

[Design system](design-system.md) · [Validation evidence](validation-report.md)

## Layout contract

| CSS width | Agent workspace | Other roles |
| --- | --- | --- |
| Below 768 px | One pane, bottom navigation in lists, Back and case drawer in chat | Customer bottom navigation outside chat. Admin has two rows of destinations. Grouped table rows expose column labels. |
| 768–1199 px | Inbox beside chat, collapsible rail and modal details drawer | Single readable form column. Grouped table rows through 960 px. Dashboard charts stack. |
| 1200–1439 px | Compact rail, 290 px inbox and 249 px details with flexible chat | Wider dashboard grid, compact cell padding |
| 1440 px and above | Full rail, flexible list and details widths, bounded bubble width | Centred reading width for customer forms, full reporting surface |

Phone navigation removes unavailable release entries. Chat reserves space for the composer outside the scrollable transcript. CSS dynamic height, the visual viewport and bottom safe-area padding address short screens. At reduced heights the header yields space to chat and the send action sits beside the input. Touch controls generally target 44 px on mobile. Retest small header icons, orientation, zoom and keyboard overlays on hardware.

## Interaction review

- The skip link moves focus to main. Hash navigation focuses the workspace, while Back rechecks the active role. Forms use labels, native required fields and explicit validation errors. Tab through login, enquiry and chat. Enter sends and Shift+Enter inserts a line. Composition events are excluded.
- Native dialogs label confirmations and review controls. Tab stays in the modal and Escape dismisses it. The automation checked focus containment with Shift+Tab and return to the launcher after Escape. View changes can replace the launcher.
- Bubble alignment, author text, lifecycle text, timestamps and receipt labels provide redundant cues. A named transcript region supports keyboard scrolling. Read progress is based on visible content and conservatively stops at gaps. Status messages announce meaningful outcomes without reading every list change.
- Charts pair bars with visible labels and numeric values. Daily response and agent performance use tables. Counters, pills and errors also carry text. The stylesheet respects reduced motion. There are no decorative animations.
- axe-core initially flagged control labels. The preview and account controls were corrected. The final scans of the 26 routes at two widths reported zero violations for the selected rule tags. The 375 × 350 visual check exposed a wrapping Send label, corrected by reserving an automatic-width grid column.

## Interaction corrections

- **R1** uses the existing status region for reconnect instructions. Confirmation is required again after recovery. The view cannot silently convert a stale request into a different terminal action.
- **R2** follows the latest message within **64 CSS pixels** of the bottom. Elsewhere the case sequence and its relative top offset anchor the reading position. New human messages from the other participant add to a keyboard-operable control below the transcript. It occupies its own space and does not continually announce counts. Activating it returns focus to the transcript. Persisted reads still require eligible visible content under D1.
- **R3** gives the status, single-line preview and actions separate space. The preview uses at most 72 graphemes before visual clipping. View opens the full, wrapping text in a labelled dialog. Escape returns focus to View. Retry has a minimum 44 px height, sits outside the clipped text and returns focus to the composer. The status region announces failure or recovery without repeating the message body.

See the [viewport checks and captures](validation-report.md). The approved theme, layout and navigation remain unchanged.

## Remaining review

WCAG 2.2 AA is a target. Automated scans cover selected states only. Check VoiceOver, NVDA, full keyboard journeys, screen magnification, text resizing, contrast in forced-colour modes, mobile touch and real virtual keyboards. Recheck focus after rerender, long-message reading and dynamic announcements with assistive technology. Narrow Chrome viewports are useful reflow evidence but do not establish native device or browser zoom behaviour.
