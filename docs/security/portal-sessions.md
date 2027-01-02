# Portal sessions

[CS-030](https://github.com/AusBruce/CustomerServiceChatApp/issues/48) applies [D2 and D3](../prototype/product-owner-decisions.md) to the [target host](../http-safety.md). It does not change the legacy API, create users at startup or implement renewal.

## Local configuration

Use only a verified disposable [support fixture](support-provisioning.md) and HTTPS. Provide the following through private external configuration, outside the checkout. Never pass secret values in arguments or log them.

- `ConnectionStrings:Support` selects only the target database.
- `PortalKeys:Directory` is an existing absolute directory accessible only to the host account, dedicated to this environment. Keep the encrypted ring across restarts.
- `PortalKeys:Certificate` names a separate private absolute PFX file with a fresh RSA wrapping key of at least 2048 bits. Supply `PortalKeys:Password` separately. Keep this certificate independent of TLS. Protect the private file and preserve access to it across restarts.

The environment name isolates protected payloads. ASP.NET Core Data Protection encrypts the ring with the supplied certificate. Missing all key settings blocks the versioned API with 503. Incomplete settings stop startup. Do not replace the ring on a read failure. Restore the correct private configuration or require fresh sign-in after intentional invalidation. Tests generate isolated temporary keys and install no trust.

## Browser contract

Use the same origin under `/api/v1/auth`. GET `antiforgery` issues an HttpOnly framework secret and a readable `XSRF-TOKEN`. For every unsafe request send the browser Origin, both cookies and the current token as `X-XSRF-TOKEN`. A rejected proof returns 403. POST `login/customer` or `login/staff` with email and password. Sign-in refreshes the token. Wrong portal, invalid credentials, locked and inactive accounts share a generic 401. Identity defaults lock the account for five minutes after five failed password checks. The existing route and peer limits also apply.

GET `session` returns a current snapshot without writing activity. Each protected request checks the host-only Secure HttpOnly SameSite=Lax cookie against SQL. The non-sliding ticket expires at 15 minutes. Customer sessions have a seven-day ceiling. Staff sessions have an eight-hour ceiling and a 30-minute idle limit. Equality means expired. POST `logout` revokes only the current session and clears cookies. Repeats return 401. Bootstrap a new request token before another login.

## Verification and recovery

On the [pinned Linux x64 fixture](fixture.md), after locked restore and Release build, run:

```sh
dotnet test tests/CustomerServiceChat.IntegrationTests -c Release --no-build --filter 'FullyQualifiedName~PortalSecurityTests|FullyQualifiedName~PortalSessionTests'
```

The security suite checks key protection and request rejection without SQL. The session suite uses SQL Server, controlled UTC time, independent browsers and a restarted host. It checks longer server deadlines separately using stored session times because P0 tickets lapse first. See the linked Issue and reviewed CI run for executed evidence. To roll back, withdraw portal traffic and revert the authentication group with its dependent policies. Preserve the target schema, session history and protected keys. Never redirect users to legacy login.
