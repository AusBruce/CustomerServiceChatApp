# Repository safety · CS-008

[Issue #24](https://github.com/AusBruce/CustomerServiceChatApp/issues/24) · [Local configuration](local-configuration.md) · [Sprint evidence](../sprints/sprint-01/tracking.md)

This P0 change addresses [TD-001 and TD-003](../audit/technical-debt-register.md) under [Q77 and Q90](../requirements/decisions.md), [D8](../prototype/product-owner-decisions.md) and [ADR-012](../adr/ADR-012-incremental-migration.md). It keeps the legacy authentication and startup sequence. CS-009 owns broader contribution policy.

## Redacted inventory

| Tracked location at handoff | Material | Current control |
| --- | --- | --- |
| `API/appsettings.Development.json` and `docker-compose.yml` | SQL credentials present | Empty application setting and required Compose input. Supply fresh local values separately. |
| `API/Data/Seed.cs` | Fixed member and privileged credentials present | Development-only opt-in with external member password and separate optional administrator password. |
| `client/ssl/` | Private key and matching public certificate present | Removed both from the index. Regenerate the pair locally. The public certificate alone contained no private key. |
| API signing and photo settings | No populated values found in tracked settings | Validate the required signing key at startup. Defer provider setup to photo use and withhold provider diagnostics. |
| Legacy Actions workflow | Deployment path present | Verify isolation remotely. Leave its definition and settings unchanged. |

**Owner disposition is outstanding.** Keep reuse of potentially exposed trust blocked. Earlier commits, deletion diffs, clones and previous artefacts can still contain the material. Do not copy it into reports or test whether it works. The owner must privately assess reuse and separately authorise any replacement or revocation. Record only non-sensitive acknowledgement before acceptance. This change performs no external remediation or history rewrite. If a change needs correction, fix forward with external inputs and keep seeding off. Never restore exposed defaults or keys.

## Repeatable verification

From the repository root, stage the intended files first or run in a clean checkout. Use Python 3, Docker Compose v2 or later, the .NET 8 runtime, a compatible SDK and a populated local NuGet cache.

```sh
python3 -B scripts/security/verify.py
git diff --exit-code --quiet origin/main -- .github/workflows
gh api repos/AusBruce/CustomerServiceChatApp/actions/workflows --paginate --jq '.workflows[] | {id,path,state}'
gh api repos/AusBruce/CustomerServiceChatApp/actions/workflows/145985466/runs --jq '{total_count,latest:.workflow_runs[0].id}'
```

The local check scans tracked paths in the checkout and index, then tests an isolated index export. It captures command output, clears package sources and uses random in-memory inputs. It never starts the web host or containers. Inspect flagged paths privately. The focused patterns cannot rule out every encoding, other trust or historical exposure. **SEC-008** is a separate read-only GitHub check. Compare the workflow inventory, run count and latest run before and after publication.

## Review evidence

| Checks | Observations on the implementation branch |
| --- | --- |
| SEC-001, SEC-003 | No confirmed outstanding credential match in the scanned current configuration or tracked tree. One simulation field in the Harbour account selector reviewed as a false positive. No fixed seed password or signing fallback found. |
| SEC-002, SEC-006, SEC-009 | Startup validation precedes authentication and database setup. Isolated missing, malformed, short and conflicting inputs produced key-only errors without inner exceptions. Disabled seeding returned no account settings. Administrator provisioning requires separate input. No database writes exercised. |
| SEC-004, SEC-007 | Local overrides and TLS files ignored. Templates trackable. Angular CLI and npm paths checked. No key generation, certificate installation or browser trust test. |
| SEC-005 | Quiet Compose validation rejected absent and empty input and accepted synthetic input. No service started. |
| SEC-008 | Workflow 145985466 was the only workflow at the preflight read and was `disabled_manually`. If enabled, a push to main or manual dispatch could deploy. Recheck live state before merging. |
| SEC-010 | Offline Release builds of the API and check harness passed with existing CS0114. The standard Angular build could not inline a remote font. An isolated build with font inlining disabled passed with the three known casing warnings. The spec compile reproduced TS2339. |

See the [CS-001 baseline](../audit/baseline-verification.md). Offline restore does not reassess NU1903. No application launch, migration, external provider call, live credential test or deployment is part of this evidence.
