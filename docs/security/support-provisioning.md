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
