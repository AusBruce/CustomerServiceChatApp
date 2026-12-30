# Defensive security assessment

Static source and package report review only. No credential checks, active testing or deployed-system inspection. Prioritise the following file review before sharing development environments.

| Location | Issue type | Defensive action |
|---|---|---|
| `API/appsettings.Development.json`, `docker-compose.yml` | Embedded database credentials | Assess exposure privately, replace any trusted credentials and inject local configuration outside version control. |
| `API/Data/Seed.cs` | Fixed account credentials including privileged seed | Restrict seeding to disposable development environments, remove shared defaults and review affected accounts. |
| `client/ssl/localhost-key.pem`, `client/ssl/localhost.pem` | Tracked development private key and certificate | Regenerate per developer, remove trust where applicable and exclude local key material. |
| `API/Data/UserSeedData.json` | Profile-like data of unverified provenance | Confirm synthetic origin and rights or replace with synthetic fixtures. |

No values reproduced or changed. `.gitignore` excludes base appsettings. `TokenService` and `PhotoService` require separate signing and Cloudinary configuration. Verify supply through developer secrets and a managed production secret store. Do not infer live use from repository files.

## Login and access

```mermaid
sequenceDiagram
    participant B as Angular AccountService
    participant A as AccountController
    participant I as Identity and EF
    participant T as TokenService
    participant M as Bearer middleware
    B->>A: POST account/login
    A->>I: Normalised username query and password check
    alt Unknown user or failed check
        A-->>B: HTTP 401
    else Valid
        A->>T: CreateToken
        T->>I: Load roles
        T-->>A: Signed JWT
        A-->>B: UserDto
        B->>B: Persist user and set signal
        B->>M: Likes request and presence connection
        M->>M: Validate bearer and apply endpoint policy
    end
```

- `API/Extensions/IdentityServiceExtensions.cs` configures IdentityCore, EF stores and roles. `AccountController` delegates creation and password checks to UserManager. Registration lacks the seed's explicit Member assignment. Login uses CheckPasswordAsync with no visible failed-attempt accounting. No reset, MFA or refresh path found. Align errors and test lockout and rate controls.
- `DTOs/RegisterDto.cs` and `register/register.component.ts` impose 4–8 characters. Client strength rules require a special character while Identity disables that requirement. Permit longer passwords and align server and UI rules. Validate dates and bound message content server-side. C# required members in CreateMessageDto alone do not enforce nonblank text or size.
- `Services/TokenService.cs` issues seven-day HMAC-SHA512 tokens with ID, name and roles. Signing key validation enabled, issuer and audience checks disabled. No explicit revocation on logout or role change. Define issuer, audience, session expiry and invalidation policy before introducing staff privileges.
- `app.component.ts` restores localStorage without expiry checks. `AccountService.roles` decodes the payload directly. adminGuard expects includes and HasRoleDirective expects some. Test missing, single and multiple roles. authGuard trusts current user presence. JWT interceptor attaches to all HttpClient requests while signed in. Limit to trusted API origins, review script-readable storage and clear state on expiry.
- `UsersController` and `MessagesController` require authentication. Message deletion checks participant names. `AdminController` restricts role listing/editing to Admin and the placeholder moderation action to Admin or Moderator. `PresenceHub` requires authentication. `LikesController` and `MessageHub` lack explicit authorisation and no fallback requirement was found. Claim helper failures can interrupt calls. This does not establish anonymous data access. Require endpoint policies and participant checks independent of UI guards.

## Operational controls

`Program.cs` allows credentialed CORS for local HTTP and HTTPS port 4200 with any method/header. Local TLS exists but no explicit HTTPS redirect or HSTS middleware is visible. Verify ingress enforcement. Bearer query extraction is scoped to hubs. Redact request URLs and identifiers at host and proxy per [SignalR security guidance](https://learn.microsoft.com/en-us/aspnet/core/signalr/security). `ExceptionMiddleware` logs exceptions and returns exception messages even outside development. Drop internal messages and limit diagnostics including `BuggyController`.

`PhotoEditorComponent` restricts images to 10 MiB client-side. `PhotoService.AddPhotoAsync` checks positive length and applies Cloudinary transforms. No equivalent application-level size and content checks found there. Add server limits, content verification and storage access rules before accepting support attachments. Minimise `MemberDto` demographics, global presence visibility, message content in logs and retained transcript data.

## Package evidence

The [isolated install](baseline-verification.md) reported **99 npm findings** (5 low, 32 moderate, 55 high, 7 critical) across the full tree. NuGet reported three high advisories against AutoMapper 13.0.1 ([6vhm](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh), [gpwp](https://github.com/advisories/GHSA-gpwp-5797-mjff), [rvv3](https://github.com/advisories/GHSA-rvv3-g6hj-g44x)). Separate build-only and shipped dependencies, determine applicability and retest compatible fixes. Counts are time-dependent package reports, independent of [engineering severity](technical-debt-register.md).
