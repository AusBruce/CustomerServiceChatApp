# CS-010 · Disposable SQL Server

[Issue #27](https://github.com/AusBruce/CustomerServiceChatApp/issues/27) · [Local HTTPS](local-configuration.md#angular-https) · [Owner decision](repository-safety.md#owner-acknowledgement)

Use an isolated, trusted **native Linux x86-64 host** with Docker Engine on the default Unix socket and Compose v2 or later. Allocate at least 2 GB for SQL and additional memory for builds. On arm64 use a clean checkout on an authorised x64 Linux machine and run the entire sequence there. A local arm64 engine, Rosetta and QEMU are [unsupported by Microsoft](https://learn.microsoft.com/en-us/sql/linux/containers/deploy?view=sql-server-ver16). Do not expose the Docker socket or SQL port over the network.

Install Git, Python 3.10+, .NET SDK 10.0.405 and the ASP.NET Core 8 runtime for the existing net8.0 application. Use Node 20.20.2 and npm 10.8.2 for the separate Angular 17 baseline. Limit obsolete runtimes to isolated development and test fixtures. No release deployment. By starting the Developer edition image you accept [Microsoft's SQL Server terms](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) for non-production use.

## Lifecycle

From a clean checkout at the repository root, run the following commands individually.

```sh
python3 -B scripts/test_local.py
python3 scripts/local.py check
python3 scripts/local.py start
python3 scripts/local.py ready
```

First start generates fresh development credentials and a random fixture name in the exclusive, ignored, mode 0600 file `.env.cs-fixture`. The helper ignores existing connection strings and Compose overrides. Never copy the file, print expanded Compose or Docker inspection data, or expose shell traces. Anyone with Docker access can read container configuration. Keep the host private.

SQL Server 2022 CU28 GDR1 Ubuntu 22.04 is [pinned in Compose](../../docker-compose.yml). The launcher verifies the image configuration digest before start, including the image's layer identities. The only port mapping is a dynamic loopback port. There are no host mounts or persistent volumes. Wait for the health probe to authenticate and execute a query. Repeat `ready` after a few seconds if necessary. Allow about two minutes. Before setup or API launch follow the [configuration safeguards](local-configuration.md).

```sh
python3 scripts/local.py stop
python3 scripts/local.py start
python3 scripts/local.py ready
python3 scripts/local.py remove
```

Stop retains the database. Restart can change the port. Restart dependent processes too. **Remove destroys only the recorded disposable container and its private state file.** The helper checks full ID, name, hostname, Compose labels, image reference, network, binding and absence of mounts before stopping or removing it. To reset, remove and start afresh. Do not use broad cleanup commands. Stop the application first.

If the ID or isolation checks fail, leave existing resources alone. Check host architecture, Docker socket permissions, available disk, memory, MCR access and image pin. A changed image needs review before updating the pin. If creation failed before a container ID was saved, retain the private file and retry in a new clean checkout. Never redirect to an existing SQL instance. For security checks restore `scripts/security/Checks.csproj` first, then run `python3 -B scripts/security/verify.py` with the tracked revision staged or committed.

## Rehearsal

On 1 January 2027 a clean worktree from `6285418` with this change passed the local fixture tests and quiet Compose validation with missing, empty and synthetic inputs. The MCR tag manifest hashed to `sha256:f30bcdd9ede0bc9edcea5423ce88a9aa1d67dd9ff91d0fd69b137a902b27acbb`. Its configuration identified Linux amd64 with no declared volumes. Direct registry lookup by manifest digest returned 404 here, so the launcher enforces the corresponding configuration digest. The check command rejected macOS arm64 as intended. No SQL engine, setup or removal ran on that host. Rehearse the full sequence on x64 before acceptance.
