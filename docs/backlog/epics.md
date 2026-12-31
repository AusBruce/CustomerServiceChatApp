# Epic catalogue

Containers have no separate estimate. The child list defines scope. External prerequisites apply to the relevant child only. Complete an Epic when each child has independent review and evidence and its applicable release checks have been reconciled.

## [EPIC-01](https://github.com/AusBruce/CustomerServiceChatApp/issues/6) · Engineering Foundation

Make each contribution safe to reproduce and review.

### Scope and child tickets

- [CS-008](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) · P0 · Remediate repository secrets and verify deployment isolation
- [CS-009](https://github.com/AusBruce/CustomerServiceChatApp/issues/25) · P0 · Define engineering standards and contribution guidelines
- [CS-010](https://github.com/AusBruce/CustomerServiceChatApp/issues/27) · P0 · Provide an isolated local development environment
- [CS-011](https://github.com/AusBruce/CustomerServiceChatApp/issues/31) · P0 · Establish baseline regression tests
- [CS-012](https://github.com/AusBruce/CustomerServiceChatApp/issues/33) · P0 · Create a verification-only continuous integration pipeline

### Exclusions

No deployment or history rewriting.

### Release coverage

P0

### Requirements and architecture

ADR-012 · Q77 · Q81 · Q82 · Q85 · Q90

### External prerequisites by child

[CS-013](https://github.com/AusBruce/CustomerServiceChatApp/issues/29), [CS-014](https://github.com/AusBruce/CustomerServiceChatApp/issues/30). Apply only the blockers named on each child.

## [EPIC-02](https://github.com/AusBruce/CustomerServiceChatApp/issues/7) · Legacy Modernisation

Keep legacy contracts observable during reversible framework and feature cutovers.

### Scope and child tickets

- [CS-013](https://github.com/AusBruce/CustomerServiceChatApp/issues/29) · P0 · Separate legacy bootstrap from request serving
- [CS-014](https://github.com/AusBruce/CustomerServiceChatApp/issues/30) · P0 · Repair the Angular baseline test and Linux build
- [CS-015](https://github.com/AusBruce/CustomerServiceChatApp/issues/26) · P0 · Qualify framework and dependency checkpoints
- [CS-016](https://github.com/AusBruce/CustomerServiceChatApp/issues/34) · P0 · Move the API and SQL provider to a verified .NET 10 line
- [CS-017](https://github.com/AusBruce/CustomerServiceChatApp/issues/36) · P0 · Remove advisory exposure from legacy projections
- [CS-018](https://github.com/AusBruce/CustomerServiceChatApp/issues/32) · P0 · Advance Angular 17 to the isolated 18 checkpoint
- [CS-019](https://github.com/AusBruce/CustomerServiceChatApp/issues/35) · P0 · Advance Angular 18 to the isolated 19 checkpoint
- [CS-020](https://github.com/AusBruce/CustomerServiceChatApp/issues/38) · P0 · Advance Angular 19 to the 20 checkpoint
- [CS-021](https://github.com/AusBruce/CustomerServiceChatApp/issues/41) · P0 · Advance Angular 20 to the 21 checkpoint
- [CS-022](https://github.com/AusBruce/CustomerServiceChatApp/issues/46) · P0 · Qualify the supported Angular target after 21
- [CS-023](https://github.com/AusBruce/CustomerServiceChatApp/issues/37) · P0 · Establish the modular monolith boundary
- [CS-051](https://github.com/AusBruce/CustomerServiceChatApp/issues/85) · P0 · Isolate the support build from dating routes and assets

### Exclusions

No bulk rewrite or conversion of existing data.

### Release coverage

P0

### Requirements and architecture

ADR-001 · ADR-002 · ADR-012 · Q1 · Q45 · Q49 · Q77 · Q81 · Q82 · Q89 · Q90

### External prerequisites by child

[CS-010](https://github.com/AusBruce/CustomerServiceChatApp/issues/27), [CS-011](https://github.com/AusBruce/CustomerServiceChatApp/issues/31), [CS-050](https://github.com/AusBruce/CustomerServiceChatApp/issues/80). Apply only the blockers named on each child.

## [EPIC-03](https://github.com/AusBruce/CustomerServiceChatApp/issues/8) · Database and Persistence

Protect target relationships, identities and ordered streams in isolated SQL Server.

### Scope and child tickets

- [CS-024](https://github.com/AusBruce/CustomerServiceChatApp/issues/39) · P0 · Create the isolated Identity and session schema
- [CS-025](https://github.com/AusBruce/CustomerServiceChatApp/issues/42) · P0 · Constrain conversation lifecycle and assignment slots
- [CS-026](https://github.com/AusBruce/CustomerServiceChatApp/issues/47) · P0 · Persist immutable sequenced messages
- [CS-073](https://github.com/AusBruce/CustomerServiceChatApp/issues/89) · P1 · Bound synthetic retention and expose missing periods

### Exclusions

No destructive startup or implicit legacy import.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-003 · ADR-005 · ADR-006 · ADR-007 · Q10 · Q12 · Q14 · Q20 · Q22 · Q26 · Q32 · Q58 · Q69 · Q7 · Q74 · Q78 · Q8

### External prerequisites by child

[CS-023](https://github.com/AusBruce/CustomerServiceChatApp/issues/37), [CS-066](https://github.com/AusBruce/CustomerServiceChatApp/issues/86), [CS-067](https://github.com/AusBruce/CustomerServiceChatApp/issues/79). Apply only the blockers named on each child.

## [EPIC-04](https://github.com/AusBruce/CustomerServiceChatApp/issues/9) · Authentication and Authorisation

Give each account a single role and enforce revocable portal access.

### Scope and child tickets

- [CS-028](https://github.com/AusBruce/CustomerServiceChatApp/issues/43) · P0 · Provision controlled staff identities
- [CS-029](https://github.com/AusBruce/CustomerServiceChatApp/issues/44) · P0 · Register customers with a neutral acknowledgement
- [CS-030](https://github.com/AusBruce/CustomerServiceChatApp/issues/48) · P0 · Protect portal sessions and explicit logout
- [CS-054](https://github.com/AusBruce/CustomerServiceChatApp/issues/65) · P1 · Renew eligible sessions and revoke live grants
- [CS-055](https://github.com/AusBruce/CustomerServiceChatApp/issues/56) · P1 · Require verified customer email before login
- [CS-056](https://github.com/AusBruce/CustomerServiceChatApp/issues/69) · P1 · Recover and change passwords safely

### Exclusions

No social login or production access.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-005 · Q22 · Q23 · Q24 · Q25 · Q26 · Q27 · Q28 · Q3 · Q32 · Q77

### External prerequisites by child

[CS-024](https://github.com/AusBruce/CustomerServiceChatApp/issues/39), [CS-027](https://github.com/AusBruce/CustomerServiceChatApp/issues/40), [CS-038](https://github.com/AusBruce/CustomerServiceChatApp/issues/62), [CS-041](https://github.com/AusBruce/CustomerServiceChatApp/issues/51), [CS-042](https://github.com/AusBruce/CustomerServiceChatApp/issues/53), [CS-053](https://github.com/AusBruce/CustomerServiceChatApp/issues/45). Apply only the blockers named on each child.

## [EPIC-05](https://github.com/AusBruce/CustomerServiceChatApp/issues/10) · Frontend Foundation and Design System

Carry Harbour into one responsive, accessible Angular application.

### Scope and child tickets

- [CS-039](https://github.com/AusBruce/CustomerServiceChatApp/issues/28) · P0 · Record final Harbour page approval and outstanding checks
- [CS-040](https://github.com/AusBruce/CustomerServiceChatApp/issues/49) · P0 · Map Harbour tokens to accessible Angular primitives
- [CS-041](https://github.com/AusBruce/CustomerServiceChatApp/issues/51) · P0 · Isolate navigation and API state by session
- [CS-042](https://github.com/AusBruce/CustomerServiceChatApp/issues/53) · P0 · Connect registration and separate sign-in pages
- [CS-049](https://github.com/AusBruce/CustomerServiceChatApp/issues/75) · P0 · Complete responsive core navigation and chat layouts
- [CS-057](https://github.com/AusBruce/CustomerServiceChatApp/issues/73) · P1 · Expose role-scoped profile and security controls

### Exclusions

No visual redesign or second client.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-009 · Q23 · Q24 · Q25 · Q26 · Q27 · Q28 · Q3 · Q34 · Q35 · Q45 · Q46 · Q47 · Q48 · Q49 · Q50 · Q51 · Q90

### External prerequisites by child

[CS-009](https://github.com/AusBruce/CustomerServiceChatApp/issues/25), [CS-022](https://github.com/AusBruce/CustomerServiceChatApp/issues/46), [CS-030](https://github.com/AusBruce/CustomerServiceChatApp/issues/48), [CS-046](https://github.com/AusBruce/CustomerServiceChatApp/issues/71), [CS-048](https://github.com/AusBruce/CustomerServiceChatApp/issues/72), [CS-056](https://github.com/AusBruce/CustomerServiceChatApp/issues/69). Apply only the blockers named on each child.

## [EPIC-06](https://github.com/AusBruce/CustomerServiceChatApp/issues/11) · Customer Portal

Let a registered customer start, resume and review their own enquiry.

### Scope and child tickets

- [CS-043](https://github.com/AusBruce/CustomerServiceChatApp/issues/55) · P0 · Start or resume an enquiry from customer home
- [CS-046](https://github.com/AusBruce/CustomerServiceChatApp/issues/71) · P0 · Serve Waiting and Active customer chat
- [CS-071](https://github.com/AusBruce/CustomerServiceChatApp/issues/81) · P1 · Browse customer terminal history

### Exclusions

No guest or embedded entry.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-009 · Q10 · Q11 · Q2 · Q41 · Q42 · Q43 · Q44 · Q47 · Q48 · Q5 · Q7 · Q9

### External prerequisites by child

[CS-032](https://github.com/AusBruce/CustomerServiceChatApp/issues/52), [CS-042](https://github.com/AusBruce/CustomerServiceChatApp/issues/53), [CS-045](https://github.com/AusBruce/CustomerServiceChatApp/issues/67), [CS-068](https://github.com/AusBruce/CustomerServiceChatApp/issues/76). Apply only the blockers named on each child.

## [EPIC-07](https://github.com/AusBruce/CustomerServiceChatApp/issues/12) · Conversation Lifecycle and Shared Queue

Keep one unfinished case and one eligible owner through competing transitions.

### Scope and child tickets

- [CS-031](https://github.com/AusBruce/CustomerServiceChatApp/issues/50) · P0 · Centralise participant and final-owner access
- [CS-032](https://github.com/AusBruce/CustomerServiceChatApp/issues/52) · P0 · Create and resume one durable enquiry
- [CS-033](https://github.com/AusBruce/CustomerServiceChatApp/issues/54) · P0 · Restrict queue previews and project assigned work
- [CS-034](https://github.com/AusBruce/CustomerServiceChatApp/issues/57) · P0 · Accept one queue epoch within agent capacity
- [CS-035](https://github.com/AusBruce/CustomerServiceChatApp/issues/59) · P0 · Cancel Waiting or close Active exactly once

### Exclusions

No automatic routing or manual transfer.

### Release coverage

P0

### Requirements and architecture

ADR-005 · ADR-006 · Q10 · Q11 · Q20 · Q30 · Q36 · Q39 · Q42 · Q5 · Q58 · Q6 · Q69 · Q7 · Q77 · Q8 · Q9

### External prerequisites by child

[CS-025](https://github.com/AusBruce/CustomerServiceChatApp/issues/42), [CS-026](https://github.com/AusBruce/CustomerServiceChatApp/issues/47), [CS-030](https://github.com/AusBruce/CustomerServiceChatApp/issues/48). Apply only the blockers named on each child.

## [EPIC-08](https://github.com/AusBruce/CustomerServiceChatApp/issues/13) · Agent Dashboard

Let agents choose and service authorised work across form factors.

### Scope and child tickets

- [CS-047](https://github.com/AusBruce/CustomerServiceChatApp/issues/68) · P0 · Connect the default Inbox and live shared queue
- [CS-048](https://github.com/AusBruce/CustomerServiceChatApp/issues/72) · P0 · Connect assigned chat and direct final-case access
- [CS-060](https://github.com/AusBruce/CustomerServiceChatApp/issues/77) · P1 · Separate agent preference, presence and workload
- [CS-072](https://github.com/AusBruce/CustomerServiceChatApp/issues/82) · P1 · Complete agent workspace and final-holder history

### Exclusions

No access based solely on past participation.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-009 · Q10 · Q11 · Q34 · Q35 · Q36 · Q37 · Q39 · Q4 · Q46 · Q47 · Q48 · Q6 · Q8

### External prerequisites by child

[CS-034](https://github.com/AusBruce/CustomerServiceChatApp/issues/57), [CS-042](https://github.com/AusBruce/CustomerServiceChatApp/issues/53), [CS-044](https://github.com/AusBruce/CustomerServiceChatApp/issues/64), [CS-045](https://github.com/AusBruce/CustomerServiceChatApp/issues/67), [CS-057](https://github.com/AusBruce/CustomerServiceChatApp/issues/73), [CS-059](https://github.com/AusBruce/CustomerServiceChatApp/issues/74), [CS-068](https://github.com/AusBruce/CustomerServiceChatApp/issues/76). Apply only the blockers named on each child.

## [EPIC-09](https://github.com/AusBruce/CustomerServiceChatApp/issues/14) · Messaging and Real-Time Communication

Deliver durable text with recoverable notifications and defensible receipts.

### Scope and child tickets

- [CS-036](https://github.com/AusBruce/CustomerServiceChatApp/issues/60) · P0 · Commit each logical text send once over REST
- [CS-037](https://github.com/AusBruce/CustomerServiceChatApp/issues/61) · P0 · Expose bounded authorised transcript continuation
- [CS-038](https://github.com/AusBruce/CustomerServiceChatApp/issues/62) · P0 · Publish authorised SignalR hints after commit
- [CS-044](https://github.com/AusBruce/CustomerServiceChatApp/issues/64) · P0 · Connect one authorised live stream per client session
- [CS-045](https://github.com/AusBruce/CustomerServiceChatApp/issues/67) · P0 · Deliver the shared text composer and manual recovery
- [CS-067](https://github.com/AusBruce/CustomerServiceChatApp/issues/79) · P1 · Persist monotonic participant read positions
- [CS-068](https://github.com/AusBruce/CustomerServiceChatApp/issues/76) · P1 · Preserve reading position across paginated arrivals
- [CS-069](https://github.com/AusBruce/CustomerServiceChatApp/issues/84) · P1 · Synchronise contiguous reads and unread counters
- [CS-070](https://github.com/AusBruce/CustomerServiceChatApp/issues/87) · P1 · Recover missed notifications with and without disconnect

### Exclusions

No attachments, typing or device delivery claims.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-004 · ADR-007 · Q11 · Q12 · Q13 · Q14 · Q15 · Q16 · Q17 · Q18 · Q20 · Q21 · Q30 · Q47 · Q74 · Q75 · Q77 · Q9

### External prerequisites by child

[CS-035](https://github.com/AusBruce/CustomerServiceChatApp/issues/59), [CS-039](https://github.com/AusBruce/CustomerServiceChatApp/issues/28), [CS-041](https://github.com/AusBruce/CustomerServiceChatApp/issues/51), [CS-046](https://github.com/AusBruce/CustomerServiceChatApp/issues/71), [CS-048](https://github.com/AusBruce/CustomerServiceChatApp/issues/72), [CS-059](https://github.com/AusBruce/CustomerServiceChatApp/issues/74), [CS-060](https://github.com/AusBruce/CustomerServiceChatApp/issues/77). Apply only the blockers named on each child.

## [EPIC-10](https://github.com/AusBruce/CustomerServiceChatApp/issues/15) · Agent Presence and Recovery

Release work only on disablement or continuous absence and recover after wake.

### Scope and child tickets

- [CS-058](https://github.com/AusBruce/CustomerServiceChatApp/issues/70) · P1 · Track last connection and durable agent deadlines
- [CS-059](https://github.com/AusBruce/CustomerServiceChatApp/issues/74) · P1 · Reconcile expired assignments on sweep and wake

### Exclusions

No distributed presence or external scheduler.

### Release coverage

P1

### Requirements and architecture

ADR-008 · Q37 · Q38 · Q69

### External prerequisites by child

[CS-034](https://github.com/AusBruce/CustomerServiceChatApp/issues/57), [CS-035](https://github.com/AusBruce/CustomerServiceChatApp/issues/59), [CS-053](https://github.com/AusBruce/CustomerServiceChatApp/issues/45), [CS-054](https://github.com/AusBruce/CustomerServiceChatApp/issues/65). Apply only the blockers named on each child.

## [EPIC-11](https://github.com/AusBruce/CustomerServiceChatApp/issues/16) · Admin and Staff Management

Control staff access and inspect customer cases with accountability.

### Scope and child tickets

- [CS-061](https://github.com/AusBruce/CustomerServiceChatApp/issues/58) · P1 · Invite and activate one agent account
- [CS-062](https://github.com/AusBruce/CustomerServiceChatApp/issues/78) · P1 · Disable an agent and release active work atomically
- [CS-063](https://github.com/AusBruce/CustomerServiceChatApp/issues/83) · P1 · Connect the staff directory and lifecycle actions
- [CS-064](https://github.com/AusBruce/CustomerServiceChatApp/issues/63) · P1 · Audit every administrative transcript read
- [CS-065](https://github.com/AusBruce/CustomerServiceChatApp/issues/66) · P1 · Filter the administrative case catalogue

### Exclusions

No impersonation, takeover or hard deletion.

### Release coverage

P1

### Requirements and architecture

ADR-005 · Q24 · Q27 · Q28 · Q31 · Q33 · Q51 · Q60 · Q62 · Q63 · Q69

### External prerequisites by child

[CS-028](https://github.com/AusBruce/CustomerServiceChatApp/issues/43), [CS-037](https://github.com/AusBruce/CustomerServiceChatApp/issues/61), [CS-042](https://github.com/AusBruce/CustomerServiceChatApp/issues/53), [CS-053](https://github.com/AusBruce/CustomerServiceChatApp/issues/45), [CS-055](https://github.com/AusBruce/CustomerServiceChatApp/issues/56), [CS-057](https://github.com/AusBruce/CustomerServiceChatApp/issues/73), [CS-059](https://github.com/AusBruce/CustomerServiceChatApp/issues/74). Apply only the blockers named on each child.

## [EPIC-12](https://github.com/AusBruce/CustomerServiceChatApp/issues/17) · Reporting and Analytics

Reconcile accessible service measures against SQL and Melbourne business dates.

### Scope and child tickets

- [CS-074](https://github.com/AusBruce/CustomerServiceChatApp/issues/92) · P1 · Aggregate Melbourne case cohorts in SQL
- [CS-075](https://github.com/AusBruce/CustomerServiceChatApp/issues/93) · P1 · Project daily trends and assignment attribution
- [CS-076](https://github.com/AusBruce/CustomerServiceChatApp/issues/95) · P1 · Render a reconciled live admin overview
- [CS-077](https://github.com/AusBruce/CustomerServiceChatApp/issues/96) · P1 · Build accessible analytics filters and equivalents

### Exclusions

No exports or warehouse.

### Release coverage

P1

### Requirements and architecture

ADR-010 · Q51 · Q52 · Q53 · Q54 · Q55 · Q56 · Q57 · Q58 · Q59 · Q66 · Q67

### External prerequisites by child

[CS-060](https://github.com/AusBruce/CustomerServiceChatApp/issues/77), [CS-063](https://github.com/AusBruce/CustomerServiceChatApp/issues/83), [CS-065](https://github.com/AusBruce/CustomerServiceChatApp/issues/66), [CS-073](https://github.com/AusBruce/CustomerServiceChatApp/issues/89). Apply only the blockers named on each child.

## [EPIC-13](https://github.com/AusBruce/CustomerServiceChatApp/issues/18) · Security, Audit and Observability

Make incidents attributable without disclosing customer content.

### Scope and child tickets

- [CS-027](https://github.com/AusBruce/CustomerServiceChatApp/issues/40) · P0 · Establish safe HTTP failures and request limits
- [CS-053](https://github.com/AusBruce/CustomerServiceChatApp/issues/45) · P1 · Introduce append-only operational audit storage
- [CS-066](https://github.com/AusBruce/CustomerServiceChatApp/issues/86) · P1 · Complete staff and case audit coverage and browsing
- [CS-078](https://github.com/AusBruce/CustomerServiceChatApp/issues/97) · P1 · Correlate requests, delivery and background work
- [CS-079](https://github.com/AusBruce/CustomerServiceChatApp/issues/99) · P1 · Define health probes and operational alerts

### Exclusions

No production certification or paid monitoring activation.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-001 · ADR-003 · Q63 · Q64 · Q77 · Q79 · Q80 · Q88

### External prerequisites by child

[CS-023](https://github.com/AusBruce/CustomerServiceChatApp/issues/37), [CS-024](https://github.com/AusBruce/CustomerServiceChatApp/issues/39), [CS-056](https://github.com/AusBruce/CustomerServiceChatApp/issues/69), [CS-059](https://github.com/AusBruce/CustomerServiceChatApp/issues/74), [CS-063](https://github.com/AusBruce/CustomerServiceChatApp/issues/83), [CS-064](https://github.com/AusBruce/CustomerServiceChatApp/issues/63), [CS-070](https://github.com/AusBruce/CustomerServiceChatApp/issues/87), [CS-076](https://github.com/AusBruce/CustomerServiceChatApp/issues/95). Apply only the blockers named on each child.

## [EPIC-14](https://github.com/AusBruce/CustomerServiceChatApp/issues/19) · Quality Engineering and Performance

Prove candidate behaviour with reproducible synthetic tests.

### Scope and child tickets

- [CS-050](https://github.com/AusBruce/CustomerServiceChatApp/issues/80) · P0 · Automate the two-participant walking skeleton
- [CS-080](https://github.com/AusBruce/CustomerServiceChatApp/issues/90) · P1 · Run all eight races against independent SQL sessions
- [CS-081](https://github.com/AusBruce/CustomerServiceChatApp/issues/91) · P1 · Extend smoke journeys to multi-session recovery
- [CS-082](https://github.com/AusBruce/CustomerServiceChatApp/issues/98) · P1 · Automate cross-browser layout parity for all 26 views
- [CS-083](https://github.com/AusBruce/CustomerServiceChatApp/issues/101) · P1 · Enforce critical-rule, dependency and coverage checks
- [CS-084](https://github.com/AusBruce/CustomerServiceChatApp/issues/104) · P1 · Complete five verification jobs and catalogue reporting
- [CS-085](https://github.com/AusBruce/CustomerServiceChatApp/issues/94) · P1 · Build repeatable workload fixtures
- [CS-086](https://github.com/AusBruce/CustomerServiceChatApp/issues/100) · P1 · Measure warm HTTP API performance with k6
- [CS-087](https://github.com/AusBruce/CustomerServiceChatApp/issues/102) · P1 · Measure client readiness and bundle budgets
- [CS-093](https://github.com/AusBruce/CustomerServiceChatApp/issues/110) · P1 · Automate accessibility and keyboard regressions
- [CS-094](https://github.com/AusBruce/CustomerServiceChatApp/issues/111) · P1 · Review WCAG 2.2 AA and physical device behaviour
- [CS-095](https://github.com/AusBruce/CustomerServiceChatApp/issues/112) · P1 · Load-test concurrent SignalR delivery and recovery
- [CS-096](https://github.com/AusBruce/CustomerServiceChatApp/issues/113) · P1 · Qualify integrated API and browser delivery performance

### Exclusions

No assertion that simulation verifies the application.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-001 · Q17 · Q46 · Q47 · Q48 · Q50 · Q68 · Q69 · Q70 · Q71 · Q72 · Q74 · Q75 · Q77 · Q81 · Q82 · Q83 · Q84 · Q85

### External prerequisites by child

[CS-012](https://github.com/AusBruce/CustomerServiceChatApp/issues/33), [CS-049](https://github.com/AusBruce/CustomerServiceChatApp/issues/75), [CS-060](https://github.com/AusBruce/CustomerServiceChatApp/issues/77), [CS-062](https://github.com/AusBruce/CustomerServiceChatApp/issues/78), [CS-063](https://github.com/AusBruce/CustomerServiceChatApp/issues/83), [CS-066](https://github.com/AusBruce/CustomerServiceChatApp/issues/86), [CS-070](https://github.com/AusBruce/CustomerServiceChatApp/issues/87), [CS-071](https://github.com/AusBruce/CustomerServiceChatApp/issues/81), [CS-072](https://github.com/AusBruce/CustomerServiceChatApp/issues/82), [CS-074](https://github.com/AusBruce/CustomerServiceChatApp/issues/92), [CS-076](https://github.com/AusBruce/CustomerServiceChatApp/issues/95), [CS-077](https://github.com/AusBruce/CustomerServiceChatApp/issues/96), [CS-078](https://github.com/AusBruce/CustomerServiceChatApp/issues/97). Apply only the blockers named on each child.

## [EPIC-15](https://github.com/AusBruce/CustomerServiceChatApp/issues/20) · Deployment and Release Readiness

Demonstrate reversible delivery and measure actual operating cost under separate authorisation.

### Scope and child tickets

- [CS-052](https://github.com/AusBruce/CustomerServiceChatApp/issues/88) · P0 · Assemble walking skeleton release evidence
- [CS-088](https://github.com/AusBruce/CustomerServiceChatApp/issues/103) · P1 · Package one immutable local web image
- [CS-089](https://github.com/AusBruce/CustomerServiceChatApp/issues/105) · P1 · Describe the Australia East demo in Bicep
- [CS-090](https://github.com/AusBruce/CustomerServiceChatApp/issues/106) · P1 · Rehearse isolated migration, restore and rollback
- [CS-091](https://github.com/AusBruce/CustomerServiceChatApp/issues/107) · P1 · Deploy and smoke-test authorised Azure staging
- [CS-092](https://github.com/AusBruce/CustomerServiceChatApp/issues/108) · P1 · Index MVP evidence and remaining release decisions
- [CS-097](https://github.com/AusBruce/CustomerServiceChatApp/issues/114) · P1 · Validate Azure costs and verify shutdown

### Exclusions

No automatic promotion or real customer data.

### Release coverage

P0 / P1

### Requirements and architecture

ADR-011 · Q76 · Q85 · Q86 · Q87 · Q88 · Q90

### External prerequisites by child

[CS-051](https://github.com/AusBruce/CustomerServiceChatApp/issues/85), [CS-073](https://github.com/AusBruce/CustomerServiceChatApp/issues/89), [CS-079](https://github.com/AusBruce/CustomerServiceChatApp/issues/99), [CS-084](https://github.com/AusBruce/CustomerServiceChatApp/issues/104), [CS-087](https://github.com/AusBruce/CustomerServiceChatApp/issues/102), [CS-094](https://github.com/AusBruce/CustomerServiceChatApp/issues/111), [CS-096](https://github.com/AusBruce/CustomerServiceChatApp/issues/113). Apply only the blockers named on each child.
