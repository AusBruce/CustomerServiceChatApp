# Legacy characterisation suite

[CS-011](https://github.com/AusBruce/CustomerServiceChatApp/issues/31) depends on [safe setup](security/local-configuration.md) and [client verification](client-verification.md). Use a fresh native Linux x64 development host with local Docker. The test command pulls and checks the same SQL Server Developer image, then Testcontainers owns a separate random loopback container and disposes it. No running development database or application settings are needed. Do not set Docker overrides or reuse credentials.

```sh
dotnet restore DatingApp.sln --locked-mode
dotnet build DatingApp.sln -c Release --no-restore
dotnet test DatingApp.sln -c Release --no-build --list-tests
python3 -B scripts/test_backend.py
```

Expected discovery is three descriptor refusals and four SQL tests. WebApplicationFactory runs the real host with synthetic Identity users, separate bearer clients and two independent SignalR long-poll connections over TestServer. The fixture checks missing schema and a mismatched machine before explicit setup. Cold starts preserve counts and a connection sentinel. SQL assertions distinguish persistence from notification. A third party gets an empty caller-scoped thread and 403 on delete. No admin is provisioned. This does not prove browser WebSockets or target case authorisation.

Known limitations include distinct unknown-user and incorrect-password response bodies, no explicit authorisation attribute on MessageHub and a legacy checked-in client logger. Keep the historical UI offline. Do not treat this as release assurance. No authentication changes or target feature fixes are part of the tests.

On 1 January 2027 macOS arm64 passed locked restore and Release build, discovered seven xUnit cases and passed the three offline guards. This is a subset only. SQL execution and the backend line baseline require x64. The runner rejects missing, empty, skipped or failing results and writes only Cobertura coverage to `TestResults/coverage.cobertura.xml`. Raw test diagnostics can contain sensitive data and stay private.

## Coverage policy

Report server and [client](client-verification.md) separately. Review new executable lines against the respective Cobertura and LCOV reports. Require positive and relevant negative cases for changed contracts, including explicit denial and persistence checks. Document uncovered lines, uninstrumented files and any justified exclusions in review. Missing reports or zero tests fail verification. Retain the [release gates](releases/release-quality-gates.md) for later stages without imposing an arbitrary whole-tree threshold on the legacy baseline.
