"""One disposable SQL Server per checkout. No connection strings or Docker targets accepted."""
import argparse
import json
import os
from pathlib import Path
import platform
import re
import secrets
import subprocess
import sys
import time

ROOT = Path(__file__).resolve().parents[1]
STATE = ROOT / ".env.cs-fixture"
COMPOSE = ROOT / "docker-compose.yml"
# Pin image contents before the first start, even if MCR retags this CU.
IMAGE_ID = "sha256:99b1966006c4502b5646298f4950ad7f4793e91fa3f0d5d8b66f5a168cc27982"
# Don't inherit Compose overrides, database connections or cloud settings.
ENV = {k: os.environ[k] for k in ("HOME", "PATH", "DOTNET_ROOT", "TMPDIR", "NUGET_PACKAGES")
       if k in os.environ}


def require(ok, message):
    if not ok:
        raise SystemExit(message)


def run(*args, env=ENV):
    result = subprocess.run(args, cwd=ROOT, env=env, text=True, capture_output=True)
    require(result.returncode == 0, f"{args[0]} {args[1]} failed. See docs/security/local-configuration.md")
    return result.stdout.strip()


def check():
    require(platform.system() == "Linux" and platform.machine() == "x86_64",
            "Use an isolated native Linux x86-64 host. Emulation is unsupported.")
    require(run("docker", "context", "show") == "default" and
            run("docker", "context", "inspect", "default", "--format", "{{.Endpoints.docker.Host}}")
            == "unix:///var/run/docker.sock", "Use the local Linux Docker Engine.")
    require(run("docker", "info", "--format", "{{.OSType}}/{{.Architecture}}") == "linux/x86_64",
            "Expected a native Linux x86-64 Docker engine.")
    run("docker", "compose", "version")
    require("Microsoft.AspNetCore.App 10." in run("dotnet", "--list-runtimes"), "Install ASP.NET Core 10.")
    print("Local x64 engine, Compose and ASP.NET Core 10 detected. SDK", run("dotnet", "--version"))


def create():
    marker = "cs" + secrets.token_hex(6)
    state = dict(marker=marker, sa=secrets.token_hex(32) + "Aa1!",
                 app=secrets.token_hex(32) + "Zz2!", key=secrets.token_hex(48))
    with STATE.open("x") as f:
        compose = ["docker", "compose", "--env-file", os.devnull, "-f", str(COMPOSE), "-p", marker]
        env = dict(ENV, CS_FIXTURE=marker, MSSQL_SA_PASSWORD=state["sa"])
        require(not run("docker", "ps", "-aq", "--filter", "label=com.docker.compose.project=" + marker),
                "Unexpected existing Compose project.")
        run(*compose, "create", "--no-recreate", "sql", env=env)
        state["cid"] = run(*compose, "ps", "-aq", "sql", env=env)
        json.dump(state, f)
    return state


def inspect(state):
    marker, cid = state["marker"], state["cid"]
    require(re.fullmatch("cs[a-f0-9]{12}", marker) and re.fullmatch("[a-f0-9]{64}", cid),
            "Invalid fixture identity.")
    info = json.loads(run("docker", "inspect", "--type", "container", cid))[0]
    config = info["Config"]
    labels = config["Labels"]
    require(info["Id"] == cid and info["Name"] == "/" + marker and config["Hostname"] == marker
            and labels["com.docker.compose.project"] == marker and labels["com.docker.compose.service"] == "sql"
            and config["Image"] == COMPOSE.read_text().split("image: ")[1].splitlines()[0]
            and not info["Mounts"] and info["HostConfig"]["NetworkMode"] == "bridge"
            and [(port, b["HostIp"]) for port, bindings in info["HostConfig"]["PortBindings"].items()
                 for b in bindings] == [("1433/tcp", "127.0.0.1")], "Fixture identity or isolation mismatch.")
    return info


def database(action, state, info):
    port = int(info["NetworkSettings"]["Ports"]["1433/tcp"][0]["HostPort"])
    require(1024 <= port <= 65535 and port != 1433, "Invalid loopback port.")
    require(re.fullmatch("[a-f0-9]{64}Zz2!", state["app"]) and re.fullmatch("[a-f0-9]{96}", state["key"]),
            "Invalid private fixture settings.")
    api = ["dotnet", "bin/Release/net10.0/API.dll"]
    require((ROOT / "API" / api[1]).is_file(), "Run dotnet build API/API.csproj -c Release first.")
    connection = (f"Server=127.0.0.1,{port};Database=CS_Test_{state['marker']};User ID=cs_app;"
                  f"Password={state['app']};Encrypt=True;TrustServerCertificate=True;Connect Timeout=10")
    env = dict(ENV, DOTNET_ENVIRONMENT="Production", TokenKey=state["key"],
               ConnectionStrings__DefaultConnection=connection, Logging__LogLevel__Default="Warning")
    if action == "verify":
        for _ in range(2):
            result = subprocess.run([*api, "check-schema"], cwd=ROOT / "API", env=env, capture_output=True)
            require(result.returncode == 0, "Read-only schema verification failed.")

    if action in ("setup", "seed", "verify"):
        descriptor = dict(marker=state["marker"], port=port, sa=state["sa"], app=state["app"])
        if action == "seed":
            import getpass
            require(sys.stdin.isatty(), "Use an interactive private terminal for seeding.")
            descriptor["DevelopmentSeed"] = dict(Enabled=True, MemberPassword=getpass.getpass("New member password: "))
        result = subprocess.run([*api, "setup-disposable"], cwd=ROOT / "API",
                                env=dict(ENV, DOTNET_ENVIRONMENT="Development"), text=True,
                                input=json.dumps(descriptor), capture_output=True)
        if action != "verify":
            require(result.returncode == 0, "Setup refused or failed. Preserve the fixture and check the runbook.")
            return
        require(result.returncode == 1 and result.stderr.strip() ==
                "Database initialisation failed. Check configuration and database availability.",
                "Expected a sanitised refusal of repeat setup.")
        return

    ssl = ROOT / "client" / "ssl"
    env.update(ASPNETCORE_URLS="https://localhost:5001",
               Kestrel__Certificates__Default__Path=str(ssl / "localhost.pem"),
               Kestrel__Certificates__Default__KeyPath=str(ssl / "localhost-key.pem"))
    print("Starting API on https://localhost:5001. Ctrl-C to stop.")
    with subprocess.Popen([*api, "fixture-api"], env=env, cwd=ROOT / "API", stdout=subprocess.DEVNULL,
                          stderr=subprocess.DEVNULL) as server:
        try:
            require(server.wait() == 0, "API exited. Check SQL readiness, schema, port and local HTTPS certificate.")
        except KeyboardInterrupt:
            server.terminate()


def main(action):
    check()
    if action == "check":
        return
    if action == "start" and not STATE.exists():
        state = create()
    else:
        require(not STATE.is_symlink() and STATE.is_file() and STATE.stat().st_mode & 0o077 == 0,
                "Missing or unsafe private state. Use start for a new fixture.")
        state = json.loads(STATE.read_text())
    info = inspect(state)
    cid = state["cid"]
    if action == "remove":
        if info["State"]["Running"]:
            run("docker", "stop", cid)
        run("docker", "rm", cid)
        STATE.unlink()
    elif action == "stop":
        run("docker", "stop", cid)
    elif action == "start":
        require(info["Image"] == IMAGE_ID, "Unrecognised image digest. Remove this fixture and verify MCR.")
        run("docker", "start", cid)
    else:
        deadline = time.monotonic() + (120 if action == "ready" else 0)
        while info["State"].get("Health", {}).get("Status") != "healthy":
            require(info["State"]["Running"] and time.monotonic() < deadline, "SQL not ready. Check the runbook.")
            time.sleep(3)
            info = inspect(state)
        require(info["Image"] == IMAGE_ID, "Unrecognised image digest.")
        if action != "ready":
            database(action, state, info)
    print(state["marker"], action, "OK")


if __name__ == "__main__":
    os.umask(0o077)
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["check", "start", "ready", "setup", "seed", "verify", "api", "stop", "remove"])
    try:
        main(parser.parse_args().action)
    except (OSError, KeyError, ValueError, TypeError, IndexError):
        sys.exit("Invalid fixture state or unavailable tools. See docs/security/local-configuration.md")
