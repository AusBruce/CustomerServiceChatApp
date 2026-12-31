# Screen inventory and traceability

[Route baseline](../architecture/frontend-architecture.md) · [Q1–Q90 matrix](../releases/requirements-traceability.md) · [Release checks](../requirements/verification.md)

Release means first availability. P1 builds on P0. Replace `:caseId` or `:agentId` with a permitted synthetic ID. The review panel opens the associated identities. Account actions require a valid simulated local challenge to complete. **Scanned** means Chrome navigation, overflow inspection and an axe scan at 1440 × 900 and 320 × 568. It does not imply functional sign-off for every state.

| View | Screen | Area | Release | Hash | Decisions | Interactions | Desktop | Mobile | Validation |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| UI-001 | customer login | Account | P0 | `#/login` | Q23–Q28 | Sign in, invalid entry, switch portal | Centred panel | Single column | Scanned |
| UI-002 | registration | Account | P0 | `#/register` | Q23–Q24 | Validate fields and neutral acknowledgement | Centred panel | Single column | Scanned |
| UI-003 | staff login | Account | P0 | `#/staff/login` | Q22–Q26 | Check role mismatch and staff access | Centred panel | Single column | Scanned |
| UI-004 | forgot password | Account | P1 | `#/account/forgot` | Q28 | Request local recovery | Centred panel | Single column | Scanned |
| UI-005 | reset password | Account | P1 | `#/account/reset` | Q26–Q28 | Confirm replacement and invalidate sessions | Centred panel | Single column | Scanned |
| UI-006 | email verification | Account | P1 | `#/account/verify` | Q23–Q24, Q28 | Consume local verification | Centred panel | Single column | Scanned |
| UI-007 | activation | Account | P1 | `#/account/activate` | Q24, Q28, Q33 | Activate pending agent | Centred panel | Single column | Scanned |
| UI-008 | home | Customer | P0 | `#/customer` | Q2–Q3, Q7, Q41 | Start, continue and inspect recent history | Summary and recents | Stacked summary | Scanned |
| UI-009 | new enquiry | Customer | P0 | `#/customer/new` | Q5, Q7, Q42 | Category, optional reference, validate, retry | Centred panel | Single column | Scanned |
| UI-010 | chat | Customer | P0 | `#/customer/chat/:caseId` | Q9–Q18, Q20–Q21, Q43 | Send, resume, retry, read, cancel or close | Transcript and context | Back and transcript | Scanned |
| UI-011 | history | Customer | P1 | `#/customer/history` | Q11, Q44 | Filter terminal cases and page by ten | Table | Labelled rows | Scanned |
| UI-012 | profile | Customer | P1 | `#/customer/profile` | Q26–Q28, Q41 | Account, change password and sign out | Centred panel | Single column | Scanned |
| UI-013 | default inbox | Agent | P0 | `#/agent/inbox` | Q8, Q16, Q34–Q38 | Select work, view workload, change preference | List and selected case | Inbox list | Scanned |
| UI-014 | queue | Agent | P0 | `#/agent/queue` | Q6–Q8, Q30, Q36–Q37 | Filter, sort, accept and handle conflict | Table | Labelled rows | Scanned |
| UI-015 | chat | Agent | P0 | `#/agent/chat/:caseId` | Q10–Q18, Q20–Q21, Q30, Q34, Q39 | Reply, retain drafts, inspect context, close | Transcript and context | Back and transcript | Scanned |
| UI-016 | history | Agent | P1 | `#/agent/history` | Q11, Q30, Q35 | Browse final closures and read only | Table | Labelled rows | Scanned |
| UI-017 | profile | Agent | P1 | `#/agent/profile` | Q26–Q28, Q35, Q37 | Account and simulated password change | Centred panel | Single column | Scanned |
| UI-018 | overview | Admin | P1 | `#/admin` | Q51–Q54, Q59 | Inspect six indicators, waits, volume and load | Metric grid | Stacked charts | Scanned |
| UI-019 | agent list | Admin | P1 | `#/admin/agents` | Q33, Q51, Q60 | Search, filter and inspect workload | Table | Labelled rows | Scanned |
| UI-020 | create agent | Admin | P1 | `#/admin/agents/new` | Q24, Q32–Q33, Q60 | Create pending agent | Centred panel | Single column | Scanned |
| UI-021 | agent details | Admin | P1 | `#/admin/agents/:agentId` | Q33, Q60, Q63 | Edit name, resend, disable and reactivate | Centred panel | Single column | Scanned |
| UI-022 | conversation list | Admin | P1 | `#/admin/conversations` | Q31, Q51, Q62 | Seven filters, two sorts and 20-row pages | Table | Labelled rows | Scanned |
| UI-023 | transcript | Admin | P1 | `#/admin/conversations/:caseId` | Q31, Q62–Q64 | Audited transcript and interval history | Transcript and context | Back and transcript | Scanned |
| UI-024 | analytics | Admin | P1 | `#/admin/analytics` | Q52–Q59, Q66–Q67 | Period, metrics, breakdowns and refresh | Metric grid | Stacked charts | Scanned |
| UI-025 | audit logs | Admin | P1 | `#/admin/audit` | Q63–Q64 | Search immutable simulated events | Table | Labelled rows | Scanned |
| UI-026 | profile | Admin | P1 | `#/admin/profile` | Q26–Q28, Q51 | Account, change password and sign out | Centred panel | Single column | Scanned |

## Interaction coverage

UI-010 and UI-015 retain their existing routes and release boundaries. R1 covers Waiting cancellation and Active closure. R2 keeps the visible transcript stable while receiving messages. The arrival count is transient in either preview. P1 alone adds persistent unread tracking and Jump to first unread. R3 keeps View and Retry available for failed sends and lost acknowledgements in both previews. UI-013 retains its selected assignment during background updates. UI-023 remains read-only.

The [six interaction checks](validation-report.md) supplement the original scans. Visual direction is approved. The interaction changes and final acceptance are pending review.

## Cross-cutting decisions

| Source | Prototype coverage or boundary |
| --- | --- |
| Q1–Q4 | Single retailer, independent registered portal, human agents |
| Q5–Q21 | Case and messaging views above. Q19 and later enhancements remain deferred. |
| Q22–Q33 | Account and access simulation. Q29 production MFA gate remains separate. |
| Q34–Q50 | Role workspaces, four width ranges, navigation and accessibility. Q40 remains deferred. Q49 is a design handoff. |
| Q51–Q67 | Administration and reporting. Q61 and Q65 remain deferred. Q66–Q67 use local calculations and accessible value labels only. |
| Q68–Q73 | Performance, load and production targets require independent release evidence. Q69 conflicts are scripted. |
| Q74–Q80 | Reconciliation, connection states, access and retention presentation are illustrative. No infrastructure, production security, recovery drills or monitoring. |
| Q81–Q90 | Optional browser checks and review documentation support Q83–Q84 and Q90. Framework tests, coverage, CI, hosting, cost and module implementation remain outside this ticket. |

## Acceptance evidence boundary

The [walkthrough](user-flows.md) illustrates P0-AC-01 through P0-AC-15 and the local launch aspect of P0-AC-17. P1-AC-01 through P1-AC-08 inform accounts, read state, reconnection, simulated sessions, requeue, reporting and view coverage. Scenarios inform selected journeys in P1-AC-10. The [accessibility review](responsive-accessibility.md) contributes to future P1-AC-13. This inventory contributes to P1-AC-18.

The prototype cannot certify P0-AC-16 or the full release setup, database, concurrency, E2E, operational and cloud gates. Retain the original [quality gates](../releases/release-quality-gates.md). CS-005 AC-01–AC-20 are assessed separately in the [validation report](validation-report.md).
