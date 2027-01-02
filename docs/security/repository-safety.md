# Repository safety · CS-008

[Issue #24](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) · [Local configuration](local-configuration.md) · [Sprint evidence](../sprints/sprint-01/tracking.md)

This historical CS-008 record describes the merge at `6285418`. [CS-010 and CS-013](local-configuration.md) supersede the setup and startup instructions. The harness now checks a read-only readiness gate, explicit setup refusal, unavailable loopback SQL and synthetic seed data.

This P0 change addressed [TD-001 and TD-003](../audit/technical-debt-register.md) under [Q77 and Q90](../requirements/decisions.md), [D8](../prototype/product-owner-decisions.md) and [ADR-012](../adr/ADR-012-incremental-migration.md). It retains legacy authentication and in-process database setup. CS-009 owns broader contribution policy.

## Redacted inventory

| Tracked location at handoff | Material | Current control |
| --- | --- | --- |
| `API/appsettings.Development.json` and `docker-compose.yml` | SQL credentials present | Empty application setting and required Compose input. Supply fresh local values separately. |
| `API/Data/Seed.cs` | Fixed member and privileged credentials present | Development-only opt-in with external member password and separate optional administrator password. |
| `client/ssl/` | Private key and matching public certificate present | Removed both from the index. Regenerate the pair locally. The public certificate alone contained no private key. |
| API signing and photo settings | No populated values found in tracked settings | Validate the required signing key at startup. Defer provider setup to photo use and withhold provider diagnostics. |
| Legacy Actions workflow | Deployment path present | Verify isolation remotely. Leave its definition and settings unchanged. |

## Owner acknowledgement

On 1 January 2027 the product owner confirmed that the legacy SQL Server environment is obsolete and requires no data recovery or migration. Retire all legacy database and seed credentials. Never reuse legacy JWT signing material, TLS certificates or private keys. Start local development with a clean database and freshly generated credentials.

The owner reports that the legacy Azure application resources have been deleted and confirms that Cloudinary is no longer required. Keep deployment disabled and leave the photo integration unconfigured. Resource deletion and external credential revocation have not been independently verified.

**Private owner follow-up.** Check for password reuse and remaining external access, including provider credentials and signing or certificate trust. Arrange any necessary revocation or replacement and retain evidence privately. Earlier commits, deletion diffs, clones and artefacts can still contain sensitive material. Never reproduce or test it. Fix forward with fresh inputs and seeding off. This change performs no external remediation or history rewrite.

## Startup and seed failures

[TD-002](../audit/technical-debt-register.md) identified a catch that let the API serve after failed database setup. The startup gate now runs migration and connection cleanup, then any requested seed, before serving. It reports a fixed diagnostic and returns exit code 1 on failure. Neither raw exceptions nor Identity error collections are forwarded. CS-013 still owns separating setup from serving.

Role creation, both account creations and both role assignments must each return a successful Identity result. Only newly created accounts receive roles. Existing expected roles must match the canonical name and normalisation and carry no claims. Any existing user blocks an explicit seed request. This conservative check also rejects a completed fixture on a second opt-in. It does not infer ownership or roll back earlier writes. See [safe fixture recovery](local-configuration.md#one-time-development-fixtures).

## Repeatable verification

From the repository root, stage the intended files first or run in a clean checkout. Use Python 3, Docker Compose v2 or later, the .NET 10 runtime, the [selected SDK](../../global.json) and a populated local NuGet cache.

```sh
python3 -B scripts/security/verify.py
git diff --exit-code --quiet origin/main -- .github/workflows ':(exclude).github/workflows/verify.yml'
gh api repos/AusBruce/CustomerServiceChatApp/actions/workflows --paginate --jq '.workflows[] | {id,path,state}'
gh api repos/AusBruce/CustomerServiceChatApp/actions/workflows/145985466/runs --jq '{total_count,latest:.workflow_runs[0].id}'
```

The local check scans tracked paths in the checkout and index, then tests an isolated index export. It captures command output, clears package sources and uses random in-memory inputs. It never starts the web host or containers. Inspect flagged paths privately. The focused patterns cannot rule out every encoding, other trust or historical exposure. **SEC-008** is a separate read-only GitHub check. Compare the workflow inventory, run count and latest run before and after publication.

The harness runs the production startup gate and seed method with a disposable JSON member, in-memory queries and Identity manager doubles. It observes exit status, serving calls, attempted writes and diagnostic text. Source checks supplement those runtime tests. They do not verify SQL persistence, transaction rollback, concurrent writers, actual server binding or provider logging. Use a single writer on an isolated fixture.

## Review evidence

| Checks | Observations on the implementation branch |
| --- | --- |
| SEC-001, SEC-003 | No confirmed outstanding credential match in the scanned current configuration or tracked tree. Only the exact Harbour selector and required Compose expression are exempted from literal detection. Extra synthetic matches in disposable copies of both files were rejected. No fixed seed password or signing fallback found. |
| SEC-002, SEC-006, SEC-009 | Startup validation precedes authentication and database setup. Isolated missing, malformed, short and conflicting inputs produced key-only errors without inner exceptions. Disabled seeding returned no account settings. Administrator provisioning requires separate input. No database writes exercised. |
| SEC-004, SEC-007 | Local overrides and TLS files ignored. Templates trackable. Angular CLI and npm paths checked. No key generation, certificate installation or browser trust test. |
| SEC-005 | Quiet Compose validation rejected absent and empty input and accepted synthetic input. No service started. |
| SEC-008 | Workflow 145985466 was the only workflow at the preflight read and was `disabled_manually`. If enabled, a push to main or manual dispatch could deploy. Recheck live state before merging. |
| SEC-010 | Offline Release builds of the API and check harness passed with existing CS0114. The revision reproduced TS2339 in the Angular spec compile. Earlier CS-008 checks recorded remote font inlining failure and three casing warnings on an isolated offline build. The bundle was not rebuilt for this revision. |
| SEC-011 | Passed. A synthetic database exception with sensitive inner detail returned 1, emitted only the fixed error and prevented seeding and serving. |
| SEC-012 | Passed. Successful setup reached serving once, with exactly one seed call when enabled and none when disabled. |
| SEC-013 | Passed. Failed role creation stopped the fixture before account creation. |
| SEC-014 | Passed. Failed member assignment stopped the fixture before administrator creation. |
| SEC-015 | Passed. Failed privileged assignment prevented successful startup. |
| SEC-016 | Passed. Repeated requests against partial and unrelated user stores failed without writes. A clean existing role could be reused without provisioning an administrator. |

Revision checks ran in temporary index exports. The scanner checked 331 paths in each snapshot. The security script exited 0. The separate solution and spec checks used an offline NuGet configuration with cleared package sources and the local npm cache.

| Command | Exit | Observation |
| --- | ---: | --- |
| `dotnet restore DatingApp.sln --configfile offline.config` | 0 | Cached restore |
| `dotnet build DatingApp.sln -c Release --no-restore` | 0 | Existing CS0114 |
| `npm ci --offline --ignore-scripts --no-audit --no-fund` | 0 | Disposable client copy |
| `node node_modules/typescript/bin/tsc -p tsconfig.spec.json --noEmit` | 2 | Existing TS2339 in app.component.spec.ts |

See the [CS-001 baseline](../audit/baseline-verification.md). Offline restore does not reassess NU1903. No application launch, migration, external provider call, live credential test or deployment is part of this evidence.
