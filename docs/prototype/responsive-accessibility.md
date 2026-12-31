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

## Remaining review

WCAG 2.2 AA is a target. Automated scans cover selected states only. Check VoiceOver, NVDA, full keyboard journeys, screen magnification, text resizing, contrast in forced-colour modes, mobile touch and real virtual keyboards. Recheck focus after rerender, long-message reading and dynamic announcements with assistive technology. Narrow Chrome viewports are useful reflow evidence but do not establish native device or browser zoom behaviour.
