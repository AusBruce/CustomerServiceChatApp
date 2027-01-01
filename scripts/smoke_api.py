"""CI only. Run Kestrel with a process-local trust anchor and fresh fixture data."""
from contextlib import contextmanager
import http.client
import json
import os
from pathlib import Path
import secrets
import signal
import ssl
import subprocess
import sys
import time


def request(context, path, payload=None, token=None, expected=200):
    headers = {'Content-Type': 'application/json'}
    if token:
        headers['Authorization'] = 'Bearer ' + token
    client = http.client.HTTPSConnection('localhost', 5001, timeout=10, context=context)
    try:
        body = json.dumps(payload) if payload is not None else None
        client.request('POST' if body else 'GET', '/api/' + path, body, headers)
        response = client.getresponse()
        if response.status != expected:
            sys.exit(f'{path} returned {response.status}, expected {expected}')
        if expected == 200:
            return json.loads(response.read())
    finally:
        client.close()


@contextmanager
def host(context, launcher):
    with subprocess.Popen([sys.executable, launcher, 'api'], start_new_session=True) as api:
        try:
            for _ in range(30):
                if api.poll() is not None:
                    sys.exit('API launcher exited early')
                try:
                    request(context, 'messages', expected=401)
                    print('Kestrel HTTPS protected endpoint returned 401')
                    break
                except ConnectionRefusedError:
                    time.sleep(1)
            else:
                sys.exit('API startup timed out')
            yield
            if api.poll() is not None:
                sys.exit("API launcher exited during verification")
        finally:
            if api.poll() is None:
                os.killpg(api.pid, signal.SIGTERM)


def wait_for_shutdown(context):
    # The launcher and Kestrel are separate processes. Refuse a stale listener.
    for _ in range(50):
        try:
            request(context, 'messages', expected=401)
        except ConnectionRefusedError:
            return
        time.sleep(0.2)
    sys.exit('Prior Kestrel listener still active')


def upgrade(context):
    # The legacy registration DTO accepts at most eight characters.
    members = [dict(username=name, password=secrets.token_hex(2) + 'Az1!')
               for name in ('sender', 'recipient')]
    with host(context, 'scripts/prior_launcher.py'):
        for member in members:
            request(context, 'account/register', dict(member, knownAs=member['username'],
                    gender='fixture', city='Fixture', country='Fixture', dateOfBirth='1990-01-01'))
        original = request(context, 'account/login', members[0])
        token = original['token']
        message = request(context, 'messages', dict(recipientUsername='recipient', content='upgrade'), token)
        history = request(context, 'messages/thread/recipient', token=token)
        if len(history) != 1 or history[0]['id'] != message['id'] or history[0]['content'] != 'upgrade':
            sys.exit('Expected a persisted baseline message')
    wait_for_shutdown(context)
    with host(context, 'scripts/local.py'):
        if request(context, 'messages/thread/recipient', token=token) != history:
            sys.exit('Existing session or persisted message changed')
        current = request(context, 'account/login', members[0])
        fresh = current.pop('token')
        original.pop('token')
        if not fresh or current != original or request(context, 'messages/thread/recipient', token=fresh) != history:
            sys.exit('Login or message contract changed')
        request(context, 'admin/users-with-roles', token=fresh, expected=403)
    print('Populated SQL upgrade passed with prior and fresh bearer sessions, message history and 403')


def main():
    if os.environ.get('GITHUB_ACTIONS') != 'true':
        sys.exit('Use the manual HTTPS setup outside CI.')
    os.umask(0o077)
    folder = Path('client/ssl')
    folder.mkdir()  # Refuse existing key material.
    cert, key = folder / 'localhost.pem', folder / 'localhost-key.pem'
    try:
        subprocess.run(['openssl', 'req', '-x509', '-newkey', 'rsa:2048', '-nodes', '-days', '1',
                        '-subj', '/CN=localhost', '-addext', 'subjectAltName=DNS:localhost',
                        '-keyout', str(key), '-out', str(cert)], check=True, capture_output=True)
        context = ssl.create_default_context(cafile=str(cert))
        if sys.argv[1:] == ['--browser']:
            with host(context, 'scripts/local.py'):
                result = subprocess.run(['node', 'scripts/browser/verify.cjs'],
                                        timeout=150, capture_output=True, text=True)
                if result.returncode:
                    for line in result.stderr.splitlines():
                        if line.startswith('Browser check failed during '):
                            print(line)
                    sys.exit('Browser rehearsal failed')
                if not result.stdout.startswith('Browser WebSocket verification passed'):
                    sys.exit('Missing browser confirmation')
                print('Browser WebSocket verification passed with two clients and persisted history')
        elif sys.argv[1:] == ['--upgrade']:
            upgrade(context)
        elif len(sys.argv) == 1:
            with host(context, 'scripts/local.py'):
                pass
        else:
            sys.exit('Unexpected smoke test arguments')
    finally:
        key.unlink(missing_ok=True)
        cert.unlink(missing_ok=True)
        folder.rmdir()


if __name__ == '__main__':
    main()
