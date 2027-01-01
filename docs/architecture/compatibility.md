# CS-015 · Compatibility decision

[Issue 26](https://github.com/AusBruce/CustomerServiceChatApp/issues/26) · [Migration proposal](migration-strategy.md) · checked 1 January 2027, Melbourne, on 6285418. **Baseline for isolated investigation only.** No production release, framework change or candidate installation authorised by this assessment.

## Server, database and tests

| Component | Observed declaration and resolution | Support and next check |
| --- | --- | --- |
| SDK and ASP.NET Core | DatingApp.sln has one net8.0 Web SDK project, no global.json. Installed SDKs 6.0.407, 7.0.202, 8.0.404 and selected 10.0.405. Shared ASP.NET and Core runtimes 8.0.11 and 10.0.16 available. Identity EF and JwtBearer 8.0.4, JWT 7.5.2 resolved as declared. | [.NET 8 and 9 ended 10 Nov 2026](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core). Review 9 breaks in isolation, then net10.0 with aligned 10.0.16 packages and current servicing. .NET 10 LTS ends 14 Nov 2028. Recheck 401/403, claims, JSON and hosting. |
| EF Core | Design and SQL Server 8.0.4 resolved 8.0.4, pulling EF 8.0.4 and SqlClient 5.1.5. SQLite 8.0.4 unused. Global dotnet-ef 9.0.0 mismatched. | [EF support](https://learn.microsoft.com/en-us/ef/core/what-is-new/) ended for 8/9 on 10 Nov 2026. EF 10 requires net10, lists 10 Nov 2028. Align tool, runtime, Design and [SQL provider](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer/10.0.16). Compare snapshots and SQL translation at compatibility 160, migrate empty and populated disposable copies only. |
| SQL | Unpinned [Azure SQL Edge](https://learn.microsoft.com/en-us/lifecycle/products/azure-sql-edge) retired 30 Sep 2025. [MCR](https://mcr.microsoft.com/v2/mssql/server/tags/list) candidate 2022-CU28-GDR1-ubuntu-22.04, linux/amd64. | [SQL 2022](https://learn.microsoft.com/en-us/lifecycle/products/sql-server-2022) mainstream through 11 Jan 2028 and extended through 11 Jan 2033 US Pacific. Developer edition, EULA and dev/test use only. [Native Linux x64](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-docker-container-deployment?view=sql-server-ver16) required. Local macOS arm64 cannot verify execution. Check image identity, migrations and restart before use. |
| SignalR | Server shared ASP.NET 8, JS ^7.0.14 locked 7.0.14 (7 support ended May 2024). | [Feature minimums](https://learn.microsoft.com/en-us/aspnet/core/signalr/client-features?view=aspnetcore-10.0) do not establish interoperability. Test two clients, auth, disconnect and history. Independently qualify [JS 10.0.11](https://www.npmjs.com/package/@microsoft/signalr/v/10.0.11) with server 10. |
| Test stack | No server suite in baseline. Jasmine ~5.1.0 → 5.1.2, Karma ~6.4.0 → 6.4.4 and Chrome launcher ~3.2.0. | For net8 experiments use [MVC Testing](https://www.nuget.org/packages/Microsoft.AspNetCore.Mvc.Testing/8.0.34) and managed SignalR client 8.0.34, [xUnit](https://www.nuget.org/packages/xunit/2.9.3) 2.9.3 and [Testcontainers.MsSql](https://www.nuget.org/packages/Testcontainers.MsSql/4.8.1) 4.8.1. Prove discovery, SQL and coverage before adoption. Requalify runners at net10 and every CLI change. |

## Client checkpoints

[Manifest](../../client/package.json) and [lock](../../client/package-lock.json) resolve core/compiler ^17.3.0 → 17.3.12, CLI and build ^17.3.11 → 17.3.11, CDK ^17.3.10 → 17.3.10, TypeScript ~5.4.2 → 5.4.5, RxJS ~7.8.0 → 7.8.1, zone.js ~0.14.3 → 0.14.10. Material absent. CDK accepts core/common 17 or 18. All rows allow RxJS ^6.5.3 or ^7.4.0. Apply [Angular ranges](https://angular.dev/reference/versions) and [release windows](https://angular.dev/reference/releases) together. Match CLI and CDK majors one step at a time.

| Angular | Allowed Node major ranges (caret) | TypeScript inclusive lower, exclusive upper | Stop and check |
| --- | --- | --- | --- |
| 17.3 expired | 18.13, 20.9 | 5.2 to 5.5 | Isolate Node 20.20.2/npm 10.8.2, spec compilation and Linux casing |
| 18.2 expired | 18.19.1, 20.11.1, 22.0 | 5.4 to 5.6 | Keep 5.4.5, resolve upload and Bootstrap peers, then switch to Node 22.22.3+ within 22 |
| 19.2 expired | 18.19.1, 20.11.1, 22.0 | 5.5 to 5.9 | 5.7, standalone templates and builder |
| 20.3 expired | 20.19, 22.12, 24.0 | 5.8 to 6.0 | 5.8, output layout and CSS, then Node 24 |
| 21 LTS to June 2027 | 20.19, 22.12, 24.0 | 5.9 to 6.0 | 5.9, forms, interceptors and reactive state |
| 22 active to June 2027, LTS to June 2028 | 22.22.3, 24.15, 26.0 | 6.0 to 6.1 | 6.0, themes, keyboard, budgets and hub browser behaviour |

[Node](https://github.com/nodejs/Release/blob/main/schedule.json) 18 and 20 ended 30 Apr 2025 and 2026. 22 and 24 end 30 Apr 2027 and 2028 respectively. Host Node 24.24.0 and npm 11.21.3 fit the proposed 22.x Angular checkpoint only among the endpoints. CLI 17/22 accepts npm ^6.11, ^7.5.6 or >=8. npm 11.21.3 requires Node ^20.17 or >=22.9. CLI engine acceptance alone cannot qualify Angular 17 on Node 24.

Registry metadata confirms [core](https://www.npmjs.com/package/@angular/core/v/22.3.4) 22.3.4, matching compiler, optional zone ~0.15 or ~0.16, CLI 22.3.2 and [Material](https://www.npmjs.com/package/@angular/material/v/22.3.5) requiring CDK exactly 22.3.5 and common/core/forms/platform-browser ^22 or ^23. Full combination unverified. ng2-file-upload 7.0.1 declares ^18 common/core despite the existing override. ngx-bootstrap 12 requires Angular 17. ng-gallery 11 requires at least 16 and RxJS 7. No forced peer fixes.

## Reproduction and release stops

In an isolated Git archive run `dotnet restore DatingApp.sln --use-lock-file`, then `dotnet list DatingApp.sln package --include-transitive --vulnerable --no-restore`. NuGet resolved 134 entries without a prior server lock. AutoMapper 13.0.1 had three high alerts ([1](https://github.com/advisories/GHSA-rvv3-g6hj-g44x), [2](https://github.com/advisories/GHSA-gpwp-5797-mjff), [3](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh)). Also flagged Azure.Identity, Identity.Client, Caching.Memory, SQLitePCLRaw, Formats.Asn1 and Text.Json. Triage runtime reachability and upgrade or replace before release.

In client run `npm audit --json` and `npm view <package>@<version> version engines peerDependencies license --json`. Audit reported 99 affected packages (5 low, 32 moderate, 55 high, 7 critical). Includes [Angular core](https://github.com/advisories/GHSA-prjf-86w9-mfqv) and critical cross-spawn, piscina, proxy-addr, shell-quote, tar, [Vite](https://github.com/advisories/GHSA-vg6x-rcgg-rjx6) and websocket-driver. Keep build agents isolated. Recheck advisories at every checkpoint. No blanket audit fixes.

[.NET runtime](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT), [ASP.NET Core](https://github.com/dotnet/aspnetcore/blob/main/LICENSE.txt) and [Node core](https://github.com/nodejs/node/blob/main/LICENSE) use MIT with separate bundled third-party notices. Local NuGet metadata for JwtBearer, EF Core and SQL provider 8.0.4 and SqlClient 5.1.5 also lists MIT. Package metadata indicates MIT for Angular, CDK, Material, SignalR, Jasmine, Karma, CloudinaryDotNet 1.27.1 and AutoMapper 13.0.1. TypeScript/RxJS use Apache-2.0 and npm CLI Artistic-2.0. Preserve notices. Review [AutoMapper 15 licensing](https://docs.automapper.io/en/latest/15.0-Upgrade-Guide.html) before any upgrade. Full transitive legal clearance, image redistribution and future patch security remain unverified.

Save a commit, lock, SDK/runtime versions and passing reports before each row. Stop on unsupported release pairing, changed contracts, unresolved peer, licence or advisory risk, unreviewed SQL drift, empty tests or failed clean install/build/browser/SQL checks. Revert the isolated checkpoint and restore the preceding toolchain and lock, recreating only the verified disposable fixture. Never roll back to exposed trust. Historical intermediate builds remain experiments.
