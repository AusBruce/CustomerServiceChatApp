# Engineering and quality assessment

## Repository controls

- `git status`, `git remote -v`, `git branch -avv`, `git tag`, `git log --oneline --decorate -20`, `git fetch origin` and `git rev-parse` established a clean start. Origin is [AusBruce/CustomerServiceChatApp](https://github.com/AusBruce/CustomerServiceChatApp). Local and remote branches were main and refactor/CS-001-architecture-review. origin/HEAD and `gh repo view` confirmed main. Reused the dedicated branch. `gh auth status` succeeded with normal keychain access after a sandbox failure. Initial `gh pr list` returned no open PR. The GitHub branch API reported main protected=false. External controls remain unknown.
- History mixes section summaries and free-form fixes. No enforced naming convention apparent. No AGENTS.md, CONTRIBUTING, issue/PR templates, Dependabot configuration or ADR directory found. `client/.editorconfig` provides client formatting. No repository-wide formatter, dedicated lint target, explicit static analysis job or coverage report found. `.gitignore` and `client/.gitignore` cover common build/dependency output with the exceptions in [current state](current-state-assessment.md).
- **Merge consequence** — `.github/workflows/main_dating-app-course-bruce.yml` triggers on main pushes including documentation, or manual dispatch. It installs global CLI 17 on Node 20, uses npm install, builds Angular, builds and publishes with .NET 8.x, uploads an artifact and uses Azure login with OIDC permissions before Production deployment. No PR trigger, tests or lint steps. Environment approval and cloud readiness unknown. Confirm deployment controls before merging CS-001.
- `docker-compose.yml` provisions only the database container. Local launch profiles and client CLI HTTPS exist. No reproducible secret bootstrap, pinned SDK, NuGet lock, release rollback instructions or supported local database recipe identified. `Program.cs` and `ExceptionMiddleware` log errors. No explicit health checks, distributed tracing, service metrics or alert configuration located.

## Minimum test gate before significant refactoring

No backend unit or integration project. `client/src/app/app.component.spec.ts` contains three scaffold specs including obsolete title assertions. Karma/Jasmine tooling exists. No meaningful mocks, browser E2E target, isolated test fixtures or measured coverage found. `API/API.http` and error demonstration routes are manual aids. Production startup seeding is unsafe as a test fixture.

| Priority | Proposed boundary | Acceptance examples |
|---|---|---|
| P0 | Disposable host and SQL Server | Explicit isolated configuration, no external calls or shared startup writes. Verify migration from empty, Identity uniqueness, FK restrictions, likes composite key and deletion flags. |
| P0 | Identity and API integration | Register, duplicate, login failure/success, claims, expiry and 401 vs 403. Compare seeded and registered roles. Assert admin/moderator policy matrix and owner-only edits. |
| P0 | HTTP and hub messaging | Assert sender identity, missing recipient, self-send, unrelated user exclusion, exact persisted row, history, read timestamps after reload, two-party delete and failure before commit. |
| P0 | Multi-client SignalR | Two participants and an observer, active group versus presence toast, offline reload, two tabs, last disconnect, reconnect snapshot and duplicate/reordered events. |
| P0 | Client and wire contracts | Repair test harness, mock HTTP and hub events. Verify Pagination header, DTO casing/null photos, role shapes, error responses, logout and stale thread isolation. |
| P1 | Workflow and resilience | Browser login-to-reload chat, keyboard operation, media failure with fake IPhotoService, simultaneous edits and restart recovery. |

Record existing behaviour separately from desired controls. Track failing safety expectations explicitly. Use synthetic users, controlled timestamps and a real isolated relational provider for constraints. Avoid mocks of EF query translation.

## Proportionate future practice

Use GitHub Flow with short ticket branches, Conventional Commits, a concise PR checklist and recorded self-review. Seek independent review for access, schema and deployment changes. Require green PR builds and tests once established. Separate deploy approval from verification. Pin compatible SDK/Node tools, use lock-based installs and local CLI, verify case-sensitive builds, then add scoped formatting, lint, advisory review and dependency updates. Add onboarding, secret handling and AI instructions limiting writable paths, live access and generated changes. Capture significant trade-offs in short ADRs. Instrument save failures, hub disconnects and latency with redacted correlation IDs before setting service objectives.
