# Baseline verification

**30 December 2026** · `ee0eb7c2b0dc443bf4d06554291f5e4d742f3085` · macOS 26 arm64

## Method and results

Inspected `API/API.csproj`, `API/Program.cs`, `client/package.json`, `client/angular.json` and the workflow first. Exported tracked HEAD via `git archive HEAD | tar -x -C "$temporaryDirectory"` into an empty temporary directory. Commands below ran there, with npm under client. No developer dependency tree or tracked build output was replaced in the checkout.

| Command | Observed result |
|---|---|
| `dotnet --info` | Selected SDK 10.0.405, MSBuild 18.9.25, host 10.0.16. Also installed SDKs 6.0.407, 7.0.202 and 8.0.404. Local ASP.NET Core 8 runtime 8.0.11. |
| `node -v`, `npm -v` | 24.24.0 and 11.21.3. Outside Angular 17's documented Node matrix. |
| `dotnet restore DatingApp.sln` | Success, three NU1903 high advisories for AutoMapper 13.0.1. |
| `dotnet build DatingApp.sln -c Release --no-restore` | Success, 0 errors and 5 warnings. Same three advisories, CS0114 for inherited Users hidden in DataContext and a local VS Code ProjectData cache write denial. |
| `dotnet test DatingApp.sln -c Release --no-build -v normal` | Exit 0, 0 warnings, no test project or test execution reported. |
| `npm ci --ignore-scripts --no-fund --fetch-retries=0` | Sandbox DNS failure (ENOTFOUND). Retried with registry access and default retries. |
| `npm ci --ignore-scripts --no-fund` | 932 installed, 933 audited. Four deprecations. Install lifecycle scripts deliberately disabled. |
| `NG_CLI_ANALYTICS=false npm run build` | Production bundle succeeded, 1.23 MB initial raw, 247.68 kB estimated transfer. Three different-path-case warnings in likes, members and message services importing `PaginationHelper` where disk has `paginationHelper.ts`. |
| `NG_CLI_ANALYTICS=false npm test -- --watch=false --browsers=ChromeHeadless` | Initial sandbox port denial. Permitted retry exited 1 with TS2339 at `src/app/app.component.spec.ts:20`. AppComponent lacks title. One Karma load error, no executed specs. |

The stale spec and casing discrepancies are in baseline source. DNS, port and editor cache restrictions are local. No coverage measurement, application launch, migration, database test, cloud call to application services or live security probing. Startup writes make a normal smoke test unsafe here. Build success does not establish deployment readiness.

## Version ledger

Declarations come from the project and npm manifests. NuGet resolutions were checked in temporary `API/obj/project.assets.json` and client versions in `client/package-lock.json` v3. Local tools above differ from workflow selections.

| Component | Declared | Resolved or selected |
|---|---|---|
| ASP.NET Core and server SignalR | Web SDK net8.0, workflow SDK 8.x, no global.json | Shared framework 8 line, deployed patch unknown |
| EF Core SQL Server, SQLite, Design, Identity EF stores, JwtBearer | 8.0.4 each | 8.0.4 including EF Core. SQLite package present, SQL Server configured |
| System.IdentityModel.Tokens.Jwt, AutoMapper, CloudinaryDotNet | 7.5.2, 13.0.1, 1.27.1 | Same |
| Angular core, router, forms, compiler, animations and browser packages | ^17.3.0 | 17.3.12 |
| CDK, CLI and build-angular | ^17.3.10, ^17.3.11, ^17.3.11 | 17.3.10, 17.3.11, 17.3.11 |
| TypeScript, RxJS, zone.js | ~5.4.2, ~7.8.0, ~0.14.3 | 5.4.5, 7.8.1, 0.14.10 |
| @microsoft/signalr | ^7.0.14 | 7.0.14, cross-major reconnect behaviour untested |
| Bootstrap, Bootswatch, Font Awesome | ^5.3.3, ^5.3.3, ^4.7.0 | 5.3.3, 5.3.3, 4.7.0 |
| ng-gallery, ng2-file-upload, ngx-bootstrap | ^11.0.0, ^7.0.1, ^12.0.0 | 11.0.0, 7.0.1, 12.0.0 |
| ngx-spinner, ngx-timeago, ngx-toastr | ^17.0.0, ^3.0.0, ^19.0.0 | 17.0.0, 3.0.0, 19.0.0 |
| Jasmine core, Karma, karma-coverage | ~5.1.0, ~6.4.0, ~2.2.0 | 5.1.2, 6.4.4, 2.2.1 |

The workflow selects Node 20 and global CLI 17. No project Node engines pin. CLI lock permits ^18.13.0 or >=20.9.0. [Angular compatibility](https://angular.dev/reference/versions) lists only ^18.13.0 or ^20.9.0 for 17.3, TypeScript >=5.2 and <5.5 and compatible RxJS 7. Both Node lines are [EOL](https://nodejs.org/en/about/previous-releases). Angular 17 is unsupported. [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) places .NET 8 end of support on 10 November 2026 and .NET 10 LTS through 14 November 2028. Compose uses retired [Azure SQL Edge](https://learn.microsoft.com/en-us/lifecycle/products/azure-sql-edge).

The upload package declares Angular common/core ^18 peers in the lock. Root overrides force the application's versions. Exercise uploads before removing that override. npm flagged deprecated inflight, rimraf, glob and read-package-json. See [dependency findings](security-assessment.md) and [upgrade order](modernisation-recommendations.md).
