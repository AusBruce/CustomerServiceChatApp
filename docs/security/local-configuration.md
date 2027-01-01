# Local configuration for the legacy application

Use a fresh, isolated development environment. **Startup still migrates and writes to SQL Server.** Never point it at a shared or existing database to test configuration. Use the [offline checks](repository-safety.md) instead. CS-010 owns full setup and CS-013 owns startup separation.

Follow the [owner's retirement decision](repository-safety.md#owner-acknowledgement). Generate fresh credentials and signing material. Never reuse legacy TLS keys or certificates.

## Database direction

SQL Server is the primary database for local development and integration tests. Azure SQL Database is the future cloud destination. The owner wants future provider selection through configuration and dependency injection. SQLite may later be considered for lightweight local use. Preserve the SQL Server transaction guarantees and integrity constraints, and always verify provider-specific concurrency on SQL Server. CS-008 adds no provider selection, SQLite support or migration changes.

## API

Use process environment variables or [ASP.NET Core User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-8.0) in Development. The API project declares its own UserSecretsId. Use your IDE's **Manage User Secrets** on `API/API.csproj` or supply a private JSON object to `dotnet user-secrets set --project API` via standard input. User Secrets are local plaintext outside Git. Restrict access. Avoid command arguments, shell history, terminal output and diagnostic dumps. Environment variables take precedence. Replace each `:` with `__` for environment variables.

| Key | Required behaviour |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | Supply a complete SQL Server connection string for a disposable database, including server, database and either integrated security or SQL username and password. Use a dedicated identity. The tracked development setting is empty. |
| `TokenKey` | Generate an independent, high-entropy signing secret locally with at least 64 non-padding characters for the legacy HS512 service. Never share it. |
| `DevelopmentSeed:Enabled` | Leave absent or false to skip account creation. Only Development accepts true. |
| `DevelopmentSeed:MemberPassword` | Required with seeding enabled. Generate a unique local fixture password of at least 12 characters with an ASCII digit, lowercase and uppercase letters. |
| `DevelopmentSeed:AdminPassword` | Omit to skip the privileged account. Supply a distinct password meeting the same checks only when explicitly authorising the legacy development administrator. |
| `CloudinarySettings:CloudName`, `CloudinarySettings:ApiKey`, `CloudinarySettings:ApiSecret` | Legacy photo settings. Leave unset. Cloudinary is no longer required. |

Invalid mandatory settings stop startup before service registration, migration or seeding. Errors identify the key and omit the input. Validation checks structure, not credentials or connectivity. A failure during migration, connection cleanup or requested seeding stops startup with exit code 1 before the API serves requests.

## One-time development fixtures

Only enable seeding for a fresh, explicitly authorised disposable database with exclusive access. Development members share the supplied fixture password within that dataset. The administrator requires a separate explicit input. After a confirmed successful setup, disable seeding and remove seed settings before restarting. Changing a setting cannot change existing accounts.

With seeding enabled, **any existing user stops startup**, including after a successful previous run. Matching role names with canonical normalisation and no claims can be reused in an empty user store. Unexpected role configuration stops the attempt. These checks do not establish database provenance.

If provisioning fails, assume partial writes. Stop using the affected fixture. Never disable seeding just to bypass a failed setup, grant missing roles, reset passwords or delete data. Preserve the existing store for owner review. Correct the underlying setup and target a separate, newly authorised disposable database with fresh local inputs. Verify the result before reuse. The normal seed-disabled path skips all fixture checks and account writes. Legacy migrations and connection cleanup still run.

## Compose

Keep the existing `sql` service. Supply a new local SQL administrator password through `MSSQL_SA_PASSWORD` in the process environment or a private root `.env` based on [the empty template](../../.env.example). Observe SQL Server password policy. Compose [requires a non-empty value](https://docs.docker.com/compose/how-tos/environment-variables/variable-interpolation/). Use `docker compose config --quiet` for syntax validation. Never print expanded configuration. The API needs its own connection setting. It does not automatically read Compose's environment file.

## Angular HTTPS

Before `npm start`, use an approved, locally trusted development CA. With [mkcert](https://github.com/FiloSottile/mkcert) already set up, run from the repository root on your development machine.

```sh
cd client
mkdir -p ssl
mkcert -key-file ssl/localhost-key.pem -cert-file ssl/localhost.pem localhost 127.0.0.1 ::1
```

These paths match the Angular serve options. Use fresh files for each machine. Keep private keys local, including the CA key. If a trusted CA is unavailable, obtain separate approval for trust setup before proceeding. Leave TLS verification enabled.

Git ignores local environment variants, the existing local API settings path, local settings overrides and development key and certificate files under `client/ssl/`. Ignore rules do not make a file secure or load it into the application. Keep tracked development settings and example files free of secrets. Never force-add local material.
