# Legacy characterisation suite

[CS-011](https://github.com/AusBruce/CustomerServiceChatApp/issues/31) depends on [safe setup](security/local-configuration.md) and [client verification](client-verification.md). Use a fresh native Linux x64 development host with local Docker. The test command pulls and checks the same SQL Server Developer image, then Testcontainers owns a separate random loopback container and disposes it. No running development database or application settings are needed. Do not set Docker overrides or reuse credentials.

```sh
dotnet tool restore
dotnet restore DatingApp.sln --locked-mode
dotnet restore scripts/security/Checks.csproj --locked-mode
dotnet build DatingApp.sln -c Release --no-restore
dotnet ef migrations has-pending-model-changes --project API --configuration Release --no-build
python3 -B scripts/security/verify.py
dotnet test DatingApp.sln -c Release --no-build --list-tests
python3 -B scripts/test_backend.py
```

On arm64, run the six offline legacy tests with `dotnet test tests/API.Tests -c Release --no-build --filter 'FullyQualifiedName!~LegacyContracts'`. The full runner on native Linux x64 must discover the 15 legacy tests, including nine SQL cases, plus the target suites. WebApplicationFactory runs the real host with synthetic Identity users, separate bearer clients and independent SignalR clients using both Long Polling and managed WebSockets over TestServer. The fixture checks missing schema and a mismatched machine before explicit setup. Cold starts preserve counts and a connection sentinel. SQL assertions distinguish persistence from notification. A third party gets an empty caller-scoped thread and 403 on delete. No admin is provisioned. This does not prove browser WebSockets or target case authorisation.

Known limitations include distinct unknown-user and incorrect-password response bodies, no explicit authorisation attribute on MessageHub and a legacy checked-in client logger. Keep the historical UI offline. Do not treat this as release assurance. No authentication changes or target feature fixes are part of the tests.

Before the upgrade, on 1 January 2027 macOS arm64 passed locked restore and Release build, discovered seven xUnit cases and passed the three offline guards. This is a subset only. SQL execution and the backend line baseline require x64. The runner rejects missing, empty, skipped or failing results and writes only Cobertura coverage to `TestResults/<project>/coverage.cobertura.xml`. Raw test diagnostics can contain sensitive data and stay private.

## .NET 10 and explicit projections

[CS-016](https://github.com/AusBruce/CustomerServiceChatApp/issues/34) uses SDK 10.0.405, runtime, Identity, JwtBearer, EF, SQL provider, local EF tool, MVC Testing and managed SignalR 10.0.16. SqlClient resolves to 6.1.8 and JWT to 8.26.0. Testcontainers.MsSql is 4.17.0. xUnit 2.9.3, collector 6.0.4 and the pinned SQL 2022 fixture are retained. The three locks cover API, tests and security checks. Use the [compatibility assessment](architecture/compatibility.md) for the original versions and upstream links.

The [8 to 9](https://learn.microsoft.com/en-us/aspnet/core/migration/80-to-90) and [9 to 10](https://learn.microsoft.com/en-us/aspnet/core/migration/90-to-100) reviews retain bearer authentication, JSON names, host routing and exception handling. API cookie redirect changes do not govern the existing bearer challenge. [EF 9](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-9.0/breaking-changes) rejects pending model changes during migration. The design-time factory supplies only the SQL provider and the tests check the retained snapshot against the model. [EF 10](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/breaking-changes) is pinned to SQL compatibility 160 to match the fixture. Check collection translation on mutual likes, DateOnly predicates and the single SqlInitial entry. No new migration is needed.

For a net8.0 PR base only, [CI](../.github/workflows/verify.yml) also builds that locked API and uses its launcher for a second fresh database, synthetic registration, login and message. After Kestrel closes, the new server must return the same history under both bearer sessions, preserve login fields, deny admin access and pass the repeated schema check. Existing databases are never inputs.

[CS-017](https://github.com/AusBruce/CustomerServiceChatApp/issues/36) removes AutoMapper 13.0.1 including its three high advisory references. Run `dotnet list DatingApp.sln package --include-transitive --vulnerable --no-restore` and repeat with `scripts/security/Checks.csproj`. Check the source is available. The [baseline run](https://github.com/AusBruce/CustomerServiceChatApp/actions/runs/53129617189) exercised the same projection contract before removal. The member page, single profile, mutual likes, inbox and thread use 2, 1, 3, 2 and 2 commands respectively. Only age and UTC formatting are computed at final projection. Check exact field lists and absence of credential columns, photo metadata, nested nulls, pagination and order.

For rollback, retain each checkpoint with its matching locks. Rebuild the prior reviewed revision only in isolation using a fresh fixture. Never run the former automatic bootstrap, deploy an advisory-affected build or undo migrations against existing data.

## Coverage policy

Report server and [client](client-verification.md) separately. Review new executable lines against the respective Cobertura and LCOV reports. Require positive and relevant negative cases for changed contracts, including explicit denial and persistence checks. Document uncovered lines, uninstrumented files and any justified exclusions in review. Missing reports or zero tests fail verification. Retain the [release gates](releases/release-quality-gates.md) for later stages without imposing an arbitrary whole-tree threshold on the legacy baseline.

## Target and legacy verification

[CS-023](https://github.com/AusBruce/CustomerServiceChatApp/issues/37) adds three test projects to the same solution. After the locked build, run `dotnet test tests/CustomerServiceChat.ArchitectureTests -c Release --no-build` and repeat with `CustomerServiceChat.UnitTests` and `CustomerServiceChat.IntegrationTests`. Use a native Linux x64 Docker host for SQL integration. The [boundary map](architecture/solution-structure.md) identifies the target entry point and allowed calls.

The [runner](../scripts/test_backend.py) checks the project manifest against the test directory and solution, runs each project in a private results directory and rejects absent, empty, skipped or failing suites. Give each new project and required suite a manifest entry. Never publish raw TRX or service logs. The host suites must record line execution. The contract-only enums have no executable lines, and metadata inspection alone can have zero hits. The [coverage check](../scripts/coverage_report.py) unions hits for each project source path and line across all reports, checks API and target execution separately and lists changed files without instrumentation. Use `BASE_SHA=origin/main python3 -B scripts/coverage_report.py backend` after the full runner. Compare only reports from the same checkout.
