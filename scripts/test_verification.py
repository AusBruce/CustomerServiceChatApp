from contextlib import redirect_stdout
import io
from pathlib import Path
import tempfile
import unittest

from test_backend import results
from verify_change import markdown, needs_build


class Verification(unittest.TestCase):
    def test_scope(self):
        self.assertFalse(needs_build(['docs/guide.md', 'README.md']))
        for mixed in ('docs/sprints/verify.py', '.github/workflows/verify.yml', 'client/package-lock.json',
                      'API/Program.cs', 'Directory.Build.props', 'scripts/test_backend.py'):
            self.assertTrue(needs_build(['README.md', mixed]))
        self.assertTrue(needs_build([]))

    def test_only_explicit_docs_output_skips_jobs(self):
        workflow = Path('.github/workflows/verify.yml').read_text()
        conditions = [line.strip() for line in workflow.splitlines() if 'needs.repository.outputs.full' in line]
        self.assertEqual(conditions, ["if: needs.repository.outputs.full != 'false'"] * 2)

    def test_markdown(self):
        with tempfile.TemporaryDirectory(dir='.') as tmp:
            path = Path(tmp, 'readme.md')
            path.write_text('# Guide\n\n[Intro](#guide)')
            markdown(path)
            for invalid in ('#Bad', '# Bad\n```sh', '[Link](missing.md)', '[Link](#wrong)'):
                path.write_text(invalid)
                self.assertRaises(SystemExit, markdown, path)

    def test_discovery_guard(self):
        with tempfile.TemporaryDirectory() as tmp, redirect_stdout(io.StringIO()):
            for name, outcome in (('', ''), ('SetupGuards', 'Passed'),
                                  ('LegacyContracts', 'Skipped'), ('LegacyContracts', 'Failed')):
                row = f'<UnitTestResult outcome="{outcome}" testName="API.Tests.{name}.Case"/>' if name else ''
                Path(tmp, 'tests.trx').write_text('<TestRun>' + row + '</TestRun>')
                self.assertRaises(SystemExit, results, Path(tmp))
