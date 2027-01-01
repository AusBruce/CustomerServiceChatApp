# Definition of Done

Apply these checks to the change under review. Record exclusions and reasons. A documentation change ordinarily needs source, link and rendering checks only.

- [ ] One scoped branch and PR identify the Issue, release increment, changed contracts and evidence for each acceptance criterion. No unrelated changes or secrets appear in the diff.
- [ ] Relevant builds, new positive and negative tests, existing regressions and applicable CI checks pass. Include exact revision, environment, commands, expected and actual results and any limitations. Supply local evidence while automation is being established.
- [ ] Check validation on the authoritative boundary, portal and role isolation, current resource and assignment access, session expiry and protected operations over HTTP and SignalR.
- [ ] Verify failure recovery, transaction rollback, concurrent winners and losers, ordered durable writes and safe retry where affected. Logs and errors are correlated and redacted.
- [ ] Rehearse migrations against disposable SQL with before and after relationships, backup and rollback evidence. Keep legacy data untouched. No deployment follows from a code review.
- [ ] For UI changes exercise keyboard, visible focus, labels, accessible status, relevant assistive checks, breakpoint parity, loading, offline and recovery paths. Include representative captures and applicable Harbour regressions.
- [ ] Update affected setup, contracts, runbooks and traceability. Identify residual risks and explicit follow-ups. A prototype result alone cannot establish release behaviour.
- [ ] Complete self-review, independent review, correction and recheck. Confirm applicable checks and review the disabled legacy deployment control before [risk-based merge](../../CONTRIBUTING.md#merge-authority). Link the merged revision and verification evidence before marking Done.

Completion of one change supplies evidence for the [release gates](../releases/release-quality-gates.md). Release approval is a separate decision.
