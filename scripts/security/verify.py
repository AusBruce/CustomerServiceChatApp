"""Local CS-008 checks. Run from the repository root after staging or committing."""
import json
import os
from pathlib import Path
import re
import secrets
import socket
import subprocess
import tempfile


def require(ok, category):
    if not ok:
        raise SystemExit("Check failed: " + category)


def run(*args, **kwargs):
    result = subprocess.run(args, capture_output=True, **kwargs)
    if result.returncode:
        # Never forward raw diagnostics or expanded configuration.
        codes = set(re.findall(rb"\b(?:(?:NU|CS|NETSDK|MSB)\d{4}|SEC-01[1-6])\b", result.stdout + result.stderr))
        raise SystemExit(f"{args[0]} {args[1]} failed ({result.returncode}): {sorted(codes)}")
    return result.stdout


def scan(root, files):
    patterns = {
        "private key": rb"-----BEGIN [A-Z ]*PRIVATE KEY-----",
        "SQL password": rb";\s*(?:password|pwd)\s*=\s*[^;\s]+",
        "URL credentials": rb"""https?://[^/\s:@"']+:[^/\s@"']+@""",
        "token": rb"(?:gh[pousr]_|github_pat_|AKIA|Bearer +eyJ)[A-Za-z0-9._-]{16,}",
        "literal": rb"""(?:password|pwd|api_?key|api_?secret|tokenkey|client_secret)["']?\s*[:=]\s*["'][^"'\n]+["']""",
    }
    variable = "MSSQL_SA_PASSWORD"
    compose_line = f'{variable}: "${{{variable}:?Set {variable} locally}}"'
    selector = ("const pw = select('pass', login ? 'Password' "
                ": 'New password', ['Demo password', 'Incorrect entry']);")
    exceptions = {
        "docker-compose.yml": compose_line.encode(),
        # @inquirer/prompts 8.8.0 declares this npm dependency. Match the whole line only.
        "client/package-lock.json": b'"@inquirer/password"' + b': "^5.3.0",',
        "prototype/customer-service/scripts/account.js": selector.encode(),
    }
    for name in files:
        path = root / name
        require(not path.is_symlink(), "unexpected symlink")
        data = path.read_bytes()
        require(not re.search(r"(^|/)\.env($|\.(?!example$))|\.(key|pfx|p12)$", name, re.I), name)
        if path.match("appsettings*.json"):
            settings = json.loads(data.decode("utf-8-sig"))
            for section in ("TokenKey", "DevelopmentSeed", "CloudinarySettings", "ConnectionStrings"):
                value = settings.get(section)
                require(not any(value.values()) if isinstance(value, dict) else not value, name + " " + section)
        for category, pattern in patterns.items():
            for hit in re.finditer(pattern, data, re.I):
                if category == "literal" and name in exceptions:
                    start = data.rfind(b"\n", 0, hit.start()) + 1
                    line = data[start:].partition(b"\n")[0]
                    if line.strip() == exceptions[name] and hit.end() <= start + len(line):
                        print("Reviewed non-credential expression in", name)
                        continue
                raise SystemExit(f"Review {name} ({category})")

    def read(name):
        return (root / name).read_text()

    require(read(".env.example").strip() == variable + "=", "empty Compose template")
    require(compose_line in read("docker-compose.yml"), "Compose guard")
    program = read("API/Program.cs")
    check = program.index("StartupSettings.Validate(")
    for operation in ("AddApplicationServices(", "AddIdentityServices(", "SchemaReadiness.CheckAsync("):
        require(check < program.index(operation), "startup order")
    require("return await StartupGate.ReadyAsync(" in program and program.count("app.Run()") == 1
            and program.index("SchemaReadiness.CheckAsync(") < program.index("app.Run()"), "startup gate")
    readiness = read("API/Data/SchemaReadiness.cs")
    for write in ("MigrateAsync(", "Seed.SeedUsers(", "SaveChanges", "ExecuteNonQuery", "DELETE FROM"):
        require(write not in program + readiness, "read-only readiness")
    setup = read("API/Data/DisposableDatabase.cs")
    require(setup.index("SERVERPROPERTY(") < setup.index("CREATE DATABASE") < setup.index("MigrateAsync("),
            "setup destination check")
    require(re.search(r"if \(seed is not null\)\s+await provision\(seed\)", read("API/StartupGate.cs")), "seed opt-in")
    seed = read("API/Data/Seed.cs")
    require(re.findall(r"userManager\.CreateAsync\(([^)]+)\)", seed) ==
            ["user, seed.MemberPassword", "admin, seed.AdminPassword"], "external seed credentials")
    require(seed.index("if (seed.AdminPassword is null) return;") < seed.index("var admin = new AppUser"), "admin gate")
    angular = read("client/angular.json")
    for key, filename in (("sslCert", "localhost.pem"), ("sslKey", "localhost-key.pem")):
        require(f'"{key}": "./ssl/{filename}"' in angular and "client/ssl/" + filename not in files, key)
    require('"ssl": true' in angular and json.loads(read("client/package.json"))["scripts"]["start"] == "ng serve",
            "development HTTPS")
    print(f"SEC-001/003/006/007: {len(files)} tracked paths checked")


def ignores():
    for name in (".env", ".env.local", ".env.cs-fixture", "API/appsettings.json", "API/appsettings.Local.json",
                 "client/ssl/localhost-key.pem", "client/ssl/localhost.pem", "client/ssl/test.p12",
                 "client/ssl/test.key", "client/ssl/test.pfx", ".env.example", "API/appsettings.Development.json"):
        expected = 1 if name in (".env.example", "API/appsettings.Development.json") else 0
        result = subprocess.run(["git", "check-ignore", "-q", "--no-index", name], capture_output=True)
        require(result.returncode == expected, "ignore " + name)
    print("SEC-004: local files ignored, templates trackable")


def compose(root, env):
    env = {**env, "CS_FIXTURE": "cs" + secrets.token_hex(6)}
    empty = root / "empty.env"
    empty.touch()
    args = ["docker", "compose", "--env-file", str(empty), "-f", "docker-compose.yml", "config", "--quiet"]
    name = "MSSQL_SA_PASSWORD"
    for missing in ({}, {name: ""}):
        result = subprocess.run(args, cwd=root, env={**env, **missing}, capture_output=True)
        require(result.returncode and name.encode() in result.stderr, "Compose missing or empty")
    run(*args, cwd=root, env={**env, name: secrets.token_hex(32)})
    print("SEC-005: missing and empty rejected, synthetic input accepted")


def build(root, env):
    # No remote sources, configuration providers from the host or database access.
    (root / "offline.config").write_text("<configuration><packageSources><clear/></packageSources></configuration>")
    project = "scripts/security/Checks.csproj"
    run("dotnet", "restore", project, "--locked-mode", "--configfile", "offline.config", cwd=root, env=env)
    log = run("dotnet", "build", project, "-c", "Release", "--no-restore", cwd=root, env=env)
    print("SEC-010: Release build passed, warning codes", sorted(set(re.findall(rb"warning (\w+\d{4})", log))))
    fixture = root / "fixture"
    fixture.mkdir()
    output = run("dotnet", "../scripts/security/bin/Release/net10.0/Checks.dll", cwd=fixture, env=env)
    require(output.strip() == b"Configuration checks passed.", "unexpected check output")
    # Exercise actual entry points with isolated configuration and no real destination.
    api = ["dotnet", "../API/bin/Release/net10.0/API.dll"]
    secret = secrets.token_hex(48)
    for supplied in ({}, {"ConnectionStrings__DefaultConnection": secret}):
        result = subprocess.run([*api, "check-schema"], cwd=fixture, env={**env, **supplied}, capture_output=True, timeout=30)
        require(result.returncode == 1 and result.stderr.strip() ==
                b"Missing or invalid required API configuration." and not result.stdout, "host config refusal")
    # Reserve a closed loopback endpoint so the API cannot reach an existing service.
    with socket.socket() as reserved:
        reserved.bind(("127.0.0.1", 0))
        unavailable = (f"Server=127.0.0.1,{reserved.getsockname()[1]};Initial Catalog=CS_Test;"
                       "Integrated Security=True;Connect Timeout=1;ConnectRetryCount=0")
        result = subprocess.run([*api, "check-schema"], cwd=fixture,
                                env=dict(env, TokenKey=secret, ConnectionStrings__DefaultConnection=unavailable),
                                capture_output=True, timeout=30)
        output = result.stderr + result.stdout
        require(result.returncode == 1 and b"Database initialisation failed." in output
                and all(x not in output for x in (b"127.0.0.1", secret.encode(), b"Exception")),
                "unavailable database refusal")
    descriptor = dict(marker="non-test", port=1433, sa=secret, app=secrets.token_hex(48))
    result = subprocess.run([*api, "setup-disposable"], cwd=fixture, env={**env, "DOTNET_ENVIRONMENT": "Development"},
                            input=json.dumps(descriptor).encode(), capture_output=True, timeout=30)
    require(result.returncode == 1 and result.stderr.strip() ==
            b"Database initialisation failed. Check configuration and database availability."
            and not result.stdout, "unsafe setup refusal")
    print("SEC-011 through SEC-016: startup and seed regression checks passed")
    print("SEC-002/006/009: isolated startup, opt-in and sanitised errors passed")


if __name__ == "__main__":
    files = run("git", "ls-files", "-z").decode().split("\0")[:-1]
    ignores()
    print("Working tree")
    scan(Path("."), files)
    with tempfile.TemporaryDirectory() as directory:
        root = Path(directory)
        run("git", "checkout-index", "--all", "--prefix=" + str(root) + "/")
        print("Index")
        scan(root, files)
        env = {k: os.environ[k] for k in ("PATH", "HOME", "DOTNET_ROOT", "NUGET_PACKAGES", "TMPDIR") if k in os.environ}
        env.update(DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE="true")
        compose(root, env)
        build(root, env)
