# Contributing

The 1 January 2027 owner amendment to [CS-009](https://github.com/AusBruce/CustomerServiceChatApp/issues/25) supersedes one-active-ticket, exclusive-PR and universal manual-merge wording in earlier plans. It preserves individual acceptance, review, dependencies, business scope and Sprint history. Follow [AGENTS.md](AGENTS.md) for AI-assisted work. Developers remain responsible for generated code and evidence.

## Delivery

1. Check the current Issue, [backlog](docs/backlog/README.md), [Ready criteria](docs/backlog/definition-of-ready.md), main, worktrees and existing PRs. Use one reviewable change, usually 2–5 related tickets, splitting at difficult review or rollback boundaries. Use prefixes `docs/`, `feature/`, `fix/`, `refactor/`, `infra/`, `test/` or `ci/`, e.g. `docs/CS-009-CS-015-engineering-readiness`. Write logical commits such as `docs(CS-009): document the merge gate`.
2. Start from current main. Independent work can proceed concurrently. For a stack name the base, unresolved dependencies and merge order. Keep downstream work provisional. Integrate merged prerequisites from main and repeat verification and review before completion.
3. Use synthetic data on positively identified disposable fixtures. Never print secrets or include raw logs, personal data, tokens, TLS material or expanded configuration. Preserve local work and history. No legacy connections, protection changes or deployment. Use [security checks](docs/security/repository-safety.md).
4. Inspect the full diff, run `git diff --check` and check for sensitive files. Apply the [Done checklist](docs/backlog/definition-of-done.md) proportionately. Complete the [PR template](.github/pull_request_template.md) per Issue. Use non-closing references until acceptance. Check the remote SHA, base, review threads and checks. Correct findings on the same branch, rerun affected tests and obtain fresh independent review.
5. Maintain existing Project items, Sprint assignments and [transition evidence](docs/sprints/delivery-workflow.md) automatically within approved scope. Preserve original commitments. Count points once per Issue only after verification, acceptance and merge into main.

## Merge authority

A separate reviewer who did not implement the change must record the exact head SHA, findings and disposition. Self-review cannot satisfy this. AI review cannot replace required GitHub human approval.

**Manual owner approval and merge** apply to schema, migrations, destructive operations, database bootstrap or significant persistence, authentication or authorisation, sensitive configuration or credentials, concurrency or transactions, deployment or infrastructure, Actions permissions or workflows, major architecture and any material risk. Highest risk governs the whole PR. Follow up on unresolved risks before merging.

For low-risk docs or routine implementation only, automatic merge is permitted after all criteria, required checks, independent review and repository rules pass with no material findings or owner gate. Immediately before either merge, verify head and base, approvals, checks and workflow 145985466 remains `disabled_manually`. If uncertain, leave open. Confirm actual merge SHA on main and post-merge evidence. Deployment always needs separate authorisation.

## Walkthroughs

These decision checks apply both guides to hypothetical diffs. They make no runtime claims.

- [x] Docs only, `docs/CS-009-guide`, `docs(CS-009): clarify setup`. Compare wording with source and exclusions, inspect rendered Markdown and local links, check whitespace and sensitive content. Attach results and revert path. API, SQL and browser runs add no evidence to prose. Request independent head review and apply the low-risk gate only if all conditions hold. Executable validator edits also require positive and negative tests.
- [x] Access change, `fix/CS-NNN-thread-access`, `fix(CS-NNN): enforce thread membership`. Require a successful participant request and independent anonymous and unrelated clients. Record expected and actual denial status or filtered result, no forbidden payload or hub event and unchanged SQL rows. Exercise expiry and reconnect where applicable. Attach sanitised HTTP, hub, database and regression results and a safe rollback. Missing denial proof blocks acceptance even with green builds. Obtain separate head review and manual owner merge.
