# Current state

The clean branch `refactor/CS-001-architecture-review`, fetched `origin/main` and existing `legacy-v1.0` resolve to **ee0eb7c2b0dc443bf4d06554291f5e4d742f3085**. Retain the tag. No additional baseline tag is needed.

## Verified structure

| Location | Responsibility and evidence |
|---|---|
| `DatingApp.sln`, `API/API.csproj` | One Web SDK project. HTTP, SignalR, data and domain types compile together. No shared library or test project. |
| `API/Program.cs`, `Controllers`, `SignalR` | API routes, hub endpoints, static files and SPA fallback via `FallbackController.Index`. |
| `API/Entities`, `DTOs`, `Interfaces`, `Services` | Identity and application types, wire contracts, repository/service abstractions, token issuance and cloud images. |
| `API/Data`, `Data/Migrations` | EF context, three repositories, unit of work, seed data, one SQL migration with designer and snapshot. |
| `API/Extensions`, `Helpers`, `Middleware`, `Errors` | DI, claims, dates, pagination, mapping, activity and exception handling. |
| `client/src/app`, `src/environments`, `src/assets` | Standalone Angular SPA, typed client models, feature folders and shared services. API contracts maintained separately in TypeScript. |
| `client/angular.json`, `tsconfig*.json`, `package*.json` | CLI targets, TypeScript settings, npm scripts and lock. Production writes into `API/wwwroot`. |
| `API/Properties/launchSettings.json`, `API/appsettings.Development.json`, `client/ssl`, `docker-compose.yml` | Local launch profiles, development settings, TLS and database container. See [sensitive files](security-assessment.md). |
| `.github/workflows/main_dating-app-course-bruce.yml` | Windows build and Azure App Service deployment. No separate infrastructure provisioning, application Dockerfile or standalone build script found. |
| `.vscode`, `client/.vscode`, `API/API.http` | Editor settings, debugging, tasks and manual requests. |
| `README.md`, `client/README.md` | Dating demo description and CLI scaffold. Angular 18 is mentioned, but the lock resolves 17. The stated dist output also differs from configuration. |

## Current system

```mermaid
flowchart LR
    Browser[Angular browser client] -->|HTTP JSON| API[ASP.NET Core controllers]
    Browser <-->|SignalR| Hubs[PresenceHub and MessageHub]
    Host[ASP.NET Core host] -->|wwwroot and fallback| Browser
    Host --> API
    Host --> Hubs
    API --> EF[Identity and EF DataContext]
    Hubs --> EF
    EF --> SQL[(SQL Server provider)]
    Hubs --> RAM[Process presence map]
    API -->|PhotoService| Cloud[Cloudinary]
```

This is a single deployable web application with a separate client build. SQL Server is selected in `ApplicationServiceExtensions`. Hosting, database edition, traffic, cloud resources and demo availability were not checked. The [feature matrix](feature-reuse-matrix.md) separates working paths from placeholders and missing service workflows.

## Provenance and generated content

The 203 tracked files include 12 under `API/wwwroot`, including hashed JS, CSS, fonts, assets and third-party notices. The isolated build generated different main and style filenames. Treat checked-in output as potentially stale. Preserve notices if packaging changes. EF migration output is schema history and should stay versioned. The root ignore file leaves wwwroot exclusion commented out, excludes `API/appsettings.json` and permits selected editor files.

History runs from section-based commits (973d46b) through hubs (3dde925, 8ac4ca4), unit of work (21d6a59), SQL Server (480d1f0) and Azure workflow (7eb94c1). Preserve this context, the demo description and the Angular CLI generation acknowledgement in the client README. No repository licence or explicit upstream grant found. `API/wwwroot/3rdpartylicenses.txt` covers bundled dependencies. Verify original course, code and asset terms before redistribution.
