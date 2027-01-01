import json
from pathlib import Path
import tempfile
import unittest

from security.verify import scan


class LockScan(unittest.TestCase):
    def test_prompt_package_is_a_registry_dependency(self):
        lock = 'client/package-lock.json'
        packages = json.loads(Path(lock).read_text())['packages']
        name = '@inquirer/password'
        self.assertEqual(packages['node_modules/@inquirer/prompts']['dependencies'][name], '^5.3.0')
        self.assertEqual(packages['node_modules/' + name]['resolved'],
                         'https://registry.npmjs.org/@inquirer/password/-/password-5.3.2.tgz')
        scan(Path('.'), [lock])

    def test_other_literals_still_fail(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            (root / 'client').mkdir()
            name = '@inquirer/password'
            field = 'password'
            allowed = json.dumps({name: '^5.3.0'})[1:-1] + ','
            for path, data in [
                ('client/package.json', allowed),
                ('client/package-lock.json', allowed + ' ' + json.dumps({field: 'synthetic'})),
                ('client/package-lock.json', allowed + '\n' + json.dumps({field: 'synthetic'})),
                ('client/package-lock.json', json.dumps({name: 'synthetic'})),
            ]:
                with self.subTest(path=path), self.assertRaisesRegex(SystemExit, r'\(literal\)'):
                    (root / path).write_text(data)
                    scan(root, [path])
