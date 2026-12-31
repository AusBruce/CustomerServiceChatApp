# Definition of Ready

Use this checklist before considering an implementation ticket for planning.

- [ ] A single outcome, Epic, release and stable ID are clear. Scope and exclusions fit one branch and one PR.
- [ ] Applicable Q increments, D decisions, ADR proposals and verification references are linked. The intended state change and failure or denial behaviour are measurable.
- [ ] Hard prerequisites have landed or can demonstrably finish first. Record any sequencing risk. External approvals are present before dependent work starts.
- [ ] The relevant API, schema, module, security and UI contracts are understood. Record compatibility evidence or make the bounded investigation itself the ticket.
- [ ] Required fixtures, tests, evidence and rollback path are identified. No production data or unapproved service use is required.
- [ ] Review estimates with tests and documentation included. Split 13, justify 8 and revisit uncertain combinations.
- [ ] An independent reviewer can assess the change in isolation. Resolve decision gates before moving it to Ready.

## Initial assessment

Only **CS-008**, **CS-009** and **CS-015** meet the initial selection conditions. They cover private remediation and exposure review, contributor rules and compatibility investigation respectively. Each has a bounded output, evidence and no ticket prerequisite. CS-008 permits safe local remediation and escalation to the owner for trust decisions. It grants no authority to rotate credentials. CS-015 can start with manifest and lifecycle review without running the application.

CS-010 needs safe settings, CS-011 needs test-safe startup and the repaired client harness, and CS-012 needs executable tests and agreed contribution checks. Other independent lines can progress once their own prerequisites land. Ready carries no commitment.
