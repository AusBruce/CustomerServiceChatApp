# Local configuration for the legacy application

Use a fresh checkout and the [isolated Linux x64 fixture](fixture.md). SQL Server is the primary development and integration database. Future Azure SQL and optional provider work are outside this baseline. Follow the [owner's retirement decision](repository-safety.md#owner-acknowledgement). Never reuse historical passwords, signing material, TLS keys or certificates. Leave Cloudinary unconfigured.

## Quick start

Run from the repository root after checking the [prerequisites, licence and safety rules](fixture.md). Prepare local HTTPS first using the instructions below. Use a clean checkout without local settings overrides.

```sh
dotnet restore API/API.csproj --locked-mode
dotnet build API/API.csproj -c Release --no-restore
python3 scripts/local.py check
python3 scripts/local.py start
python3 scripts/local.py ready
python3 scripts/local.py setup
python3 scripts/local.py verify
python3 scripts/local.py api
```

In another terminal run `cd client && npm ci && npm start`. Open `https://localhost:4200`. The API listens on `https://localhost:5001` with the legacy static bundle and SPA fallback disabled in fixture mode. Use Ctrl-C in each terminal, then `python3 scripts/local.py stop`. For a later restart use `start`, `ready` and `api`, skipping setup. Remove only this fixture with `python3 scripts/local.py remove`. The [fixture lifecycle](fixture.md) explains isolation and reset.

## One-time development fixtures

[CS-013](https://github.com/AusBruce/CustomerServiceChatApp/issues/29) separates setup from serving. Setup accepts only a generated descriptor through private standard input in a separate Development process. It authenticates to the new loopback fixture, checks SQL machine identity against the random Docker hostname, creates a new `CS_Test_<hostname>` database and runs the existing migrations. An existing name stops setup. The helper generates a separate SQL application login with database read/write access and no server administration. It accepts the container's self-signed SQL certificate only on this isolated local connection. The request-serving process receives the application login and an independent signing key. Never supply a connection string to the fixture launcher.

By default setup creates **no application accounts**. For one synthetic member, substitute `python3 scripts/local.py seed` for `setup` on a fresh fixture. At the hidden terminal prompt provide a unique new password with at least 12 characters including ASCII upper and lowercase letters and a digit. The username is `fixture`. The helper never requests administrator creation. The legacy opt-in administrator path still requires a distinct password and explicit authorisation. Seeding never reads historical user data.

Use one setup process with exclusive access. Failed setup may leave partial writes. Preserve affected state privately for inspection, correct the cause and start a new fixture in a separate fresh checkout. Never bypass a failed seed, grant missing roles or reset an arbitrary database. After confirming a fixture is disposable, use only its own verified removal command. A code rollback must never start the former auto-migrating host against existing data.

## Startup checks

The API rejects missing or malformed mandatory connection settings, a missing or short signing key (minimum 64 non-padding characters), and any seed opt-in before serving. It makes read-only checks of migration history and required table columns, including SQL type, string size and nullability. This is a readiness check, not an exhaustive constraint or data-integrity audit. The API never migrates, deletes connection rows or seeds during normal startup. A failed gate returns exit code 1. The helper runs the legacy API with Development diagnostics off and suppresses raw host logs to protect credentials and request data.

`verify` runs the real pre-serving gate twice without binding a port, then requires a sanitised refusal of duplicate setup. It does not replace full SQL restart and row-count tests. For offline configuration, unavailable database, failure and seed paths run `dotnet restore scripts/security/Checks.csproj --locked-mode`, `python3 -B scripts/security/verify.py` and `python3 -B scripts/test_local.py`. Check the image pin, healthy container, Release build, free HTTPS port, certificate paths and local trust before diagnosing a launch failure. Avoid expanded settings, Docker inspection dumps, shell traces and raw exceptions.

## Angular HTTPS

Before API launch and `npm start`, use an approved, locally trusted development CA. With [mkcert](https://github.com/FiloSottile/mkcert) already set up, run from the repository root on your development machine.

```sh
cd client
mkdir -p ssl
test ! -e ssl/localhost-key.pem && test ! -e ssl/localhost.pem && \
mkcert -key-file ssl/localhost-key.pem -cert-file ssl/localhost.pem localhost 127.0.0.1 ::1
```

These paths match the Angular serve options. Use fresh files for each machine. Keep private keys local, including the CA key. If a trusted CA is unavailable, obtain separate approval for trust setup before proceeding. Leave TLS verification enabled.

Git ignores local environment variants, the existing local API settings path, local settings overrides and development key and certificate files under `client/ssl/`. Ignore rules do not make a file secure or load it into the application. Keep tracked development settings and example files free of secrets. Never force-add local material.
