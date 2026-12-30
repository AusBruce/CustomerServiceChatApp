# Modernisation decision for review

**Recommend incremental refactoring with selective replacement of dating workflows.** The builds succeed, the service already stores direct messages and Identity provides a working code boundary. Pair-based threads and demographic registration cannot carry the new domain unchanged. The current verification gaps make a broad cutover difficult to assess.

| Criterion | A · Incremental | B · Partial rewrite of chat and UI | C · Complete rewrite |
|---|---|---|---|
| Reuse | High across Identity, EF, client helpers and transport | Medium, keep host and stores | Low, mostly contracts and data |
| Delivery risk | Small independently reviewable steps | Parallel workflows and integration risk | Delayed first usable slice |
| Regression risk | Local with contract gates | High at old/new seams | High across all features |
| Complexity | Transitional adapters | Two chat paths and reconciliation | Full authentication, data and delivery rebuild |
| Maintainability | Improves as duplicate paths retire | Cleaner new domain if old path retired | Depends on rediscovering requirements |
| Learning value | Real migrations, operations and trade-offs | Concentrated domain redesign | Greenfield construction with less legacy practice |
| Testing | Characterisation plus focused acceptance | Parity and cross-version tests | Entire baseline plus cutover suite |
| Migration effort | Staged backfill and rollback | Dual-model conversion | Broad data import and cutover |

Reconsider B for chat alone if a representative legacy thread cannot be mapped safely or compatibility costs exceed a bounded replacement. No evidence supports C today. Keep history and legacy-v1.0 intact.

## Top ten priorities in order

1. **P0 — contain configuration risk.** Review tracked material privately and verify production promotion controls before merging (TD-001, TD-003).
2. **P0 — isolate startup.** Provide a disposable SQL Server-compatible fixture with explicit setup and no live integrations (TD-002).
3. **P0 — establish executable gates.** Repair the scaffold suite, characterise auth and messaging, and run case-sensitive locked PR builds (TD-004, TD-019).
4. **P1 — harden access.** Define role defaults and resource policies, session expiry, password rules and safe errors (TD-005, TD-006, TD-016, TD-017).
5. **P1 — recover supported dependencies.** Triage advisory exposure immediately, then upgrade in independently tested slices (TD-007).
6. **P1 — separate user state and media.** Verify logout and upload safety before reusing profile features (TD-014, TD-015).
7. **P2 — unify messaging.** Put persistence and post-commit delivery behind one operation, including explicit read writes and retry semantics (TD-008, TD-018).
8. **P2 — define case ownership.** Model conversation identity, participants, scoped receipts, stable history and assignment concurrency (TD-011 to TD-013).
9. **P2 — deliver a vertical slice.** Test customer intake, queue, agent reply, transfer and closure. Reconcile migrated data before retiring discovery and matching per the [matrix](feature-reuse-matrix.md).
10. **P3 — validate operations.** Exercise tab races, restart, monitoring, retention, restore and load. Add distributed routing only when justified (TD-009, TD-010).

## Upgrade and architecture choices

- **Server first after contract tests.** Evaluate .NET 10 LTS with coordinated ASP.NET Core, Identity and EF Core 10 provider/design updates. Review 9 and 10 breaking changes, verify AutoMapper and Cloudinary compatibility and licensing, compare generated SQL and rehearse schema changes on disposable copies. Keep SQL Server initially to match SqlInitial. Replace retired development SQL Edge independently. Verify the deployed runtime before rollout.
- **Client separately.** Follow the [Angular update guide](https://angular.dev/update-guide) and [compatibility table](https://angular.dev/reference/versions) one major per step, 17 → 18 → 19 → 20 → 21 → 22 as a candidate, then reassess support at execution. Treat unsupported intermediate versions as isolated migration steps. For example, Node 20.19.x bridges 17–20, then move to a supported Node 24 patch (at least 24.15.0 for Angular 22) before later steps. Align CLI, core, CDK, TypeScript and UI peers each time. Angular 21 needs TypeScript 5.9.x and 22 needs 6.0.x. Resolve the upload override, test forms and routing, build and run specs at each checkpoint. Verify SignalR client/server compatibility with reconnect and event contract tests before switching clients.
- **Keep one deployable unit initially.** Evaluate a modular monolith with identity, conversations, routing and integrations separated by narrow interfaces. Signals suit view state and RxJS suits event streams. No measured independent scaling requirement for microservices, or query divergence requiring CQRS. Add adapters for orders and inventory only after read permissions and failure behaviour are specified.
- **Release criteria.** Keep the prior deployable artifact, use additive schema changes with verified backfill counts and stable ID mapping, compare transcripts and test rollback before retiring old reads. Evaluate Azure hosting, managed SQL and Azure SignalR against cost and load. Defer AI until transcript consent, data minimisation, evaluation, human override and auditable handover are defined.

**Suggested CS-002** — engineering safety and regression baseline. Require an isolated startup path, protected delivery process, documented configuration handoff and reproducible build/test evidence from the [minimum test plan](engineering-assessment.md). Obtain independent review first. No implementation is authorised by this report.
