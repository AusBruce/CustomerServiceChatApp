# Local support accounts

[CS-028](https://github.com/AusBruce/CustomerServiceChatApp/issues/43) is an explicit development command. Normal startup never creates users. The isolated [support schema](../support-persistence.md) and all three target migrations must already be present. Never use a retained database, the legacy fixture database or historical credentials.

1. Use a fresh [pinned Linux SQL container](fixture.md) with a random machine name of `cs` followed by 12 lowercase hex digits, bound only to a dynamic loopback port. Inside that disposable instance prepare a separate database named `CS_Test_` followed by 32 fresh lowercase hex digits. Apply the reviewed target migrations explicitly. Use a dedicated fixture login with the necessary schema read/write access. Do not use a shared server. The hosted SQL tests create isolated instances and rehearse the command without operator credentials.
2. Feed one private JSON object through standard input. Use a private local secret manager or a redirected file outside the checkout readable only by its owner. Supply `Machine`, numeric `Port`, `Database`, `DatabaseUser`, `DatabasePassword`, one `Admin` object and a nonempty `Agents` array. Each staff object has `Email` and `Password`. Use unique synthetic addresses ending in `@example.invalid` and distinct randomly generated passphrases. Never put values on the command line or in logs.
3. From the repository root after the locked Release build, with `ASPNETCORE_ENVIRONMENT` unset and `PRIVATE_STAFF_INPUT` holding only the protected file path, run the following command.

```sh
DOTNET_ENVIRONMENT=Development dotnet src/CustomerServiceChat.Web/bin/Release/net10.0/CustomerServiceChat.Web.dll --bootstrap-staff < "$PRIVATE_STAFF_INPUT"
```

Exit 0 means the transaction committed. Exit 1 indicates a redacted refusal. Check local configuration, fixture identity and migration history privately. Never reset or elevate a pre-existing account to recover a failed run. The isolated loopback connection trusts only this disposable setup's self-signed certificate and checks SQL machine identity before any writes.

The bootstrap reserves a SQL application lock for the transaction. The first Admin and all synthetic Agents, initially Away, are inserted with their AgentState rows or rolled back together. A matching rerun preserves roles, credential hashes and account state. An existing customer, mismatched staff role or different initial Admin stops the entire command. Destroy only the verified fixture when finished.

The common provisioning policy accepts required names up to 256 trimmed storage units, normalized email addresses up to 256 and nonblank passphrases of 15–128 Unicode scalars without truncation or composition requirements. These are implementation defaults for the approved single policy. Identity supplies invariant normalization and salted password hashing. A login remains a separate action.

## Customer registration

[CS-029](https://github.com/AusBruce/CustomerServiceChatApp/issues/44) follows [D3](../prototype/product-owner-decisions.md) and the [v1 contract](../architecture/api-contracts.md). Use private configuration outside the checkout. Set `ConnectionStrings:Support` for the disposable database, `PortalKeys:Directory` to an existing private absolute directory specific to the environment, `PortalKeys:Certificate` to the absolute path of a password-protected RSA PFX and `PortalKeys:Password` through a secret provider. Keep the key ring and certificate separate from repository files and retain both across local restarts. The browser gets its antiforgery cookies from `GET /api/v1/auth/antiforgery`, then sends a same-origin JSON `POST /api/v1/auth/register` with the Angular request token header. The five accepted fields are firstName, lastName, email, password and confirmation. Unknown fields, including roles, are rejected. A valid request always requires a separate interactive login.

Account-independent validation runs before persistence. Every valid request computes one Identity hash, then executes one parameterized SQL statement. SQL Server update and serializable range locks on EmailIndex protect even a missing key until the statement finishes. A concurrent loser observes the committed row and skips insertion. Other SQL errors propagate to safe failure handling. Existing identities and sessions are never updated. No automatic login, verification mail or privileged registration.

Run the [full native Linux suite](../regression.md) and inspect IdentityProvisioningTests and RegistrationTests. The timing check warms both outcomes and alternates five fresh and five duplicate requests with matching input lengths. It checks median response durations for a gross divergence alongside exact hash counts and equal public response shape. This fixture cannot establish constant-time behavior across all infrastructure or load. Rehearse again before rollout.
