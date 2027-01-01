"""CI only. Exercise the documented HTTPS launcher using a process-local trust anchor."""
import http.client
import os
from pathlib import Path
import signal
import ssl
import subprocess
import sys
import time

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
    with subprocess.Popen([sys.executable, 'scripts/local.py', 'api'], start_new_session=True) as api:
        try:
            for _ in range(30):
                if api.poll() is not None:
                    sys.exit('API launcher exited early')
                client = http.client.HTTPSConnection('localhost', 5001, timeout=3, context=context)
                try:
                    client.request('GET', '/api/messages')
                    if client.getresponse().status != 401:
                        sys.exit('Expected unauthenticated denial')
                    print('Kestrel HTTPS protected endpoint returned 401')
                    break
                except ConnectionRefusedError:
                    time.sleep(1)
                finally:
                    client.close()
            else:
                sys.exit('API startup timed out')
        finally:
            if api.poll() is None:
                os.killpg(api.pid, signal.SIGTERM)
finally:
    key.unlink(missing_ok=True)
    cert.unlink(missing_ok=True)
    folder.rmdir()
