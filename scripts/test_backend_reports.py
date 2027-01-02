from collections import defaultdict
from contextlib import redirect_stdout
import io
from pathlib import Path
from subprocess import CompletedProcess
import tempfile
import unittest
from unittest.mock import patch

from coverage_report import application_totals, merge_backend, summary
from test_backend import projects, results, run_project, SUITES


class BackendReports(unittest.TestCase):
    plans = ('<Output><StdOut>SupportPlan queue Index Scan IX_Conversation_CurrentQueuedAt_CaseId\n'
             'SupportPlan inbox Clustered Index Seek PK_ConversationAssignment</StdOut></Output>')

    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)

    def test_migration_execution_cannot_substitute_for_target_code(self):
        reports = {'API/Program.cs': {1: True}, 'API/Data/Migrations/Initial.cs': {1: True},
                   'src/CustomerServiceChat.Sql/Migrations/SupportDbContextModelSnapshot.cs': {1: True},
                   'src/CustomerServiceChat.Web/Program.cs': {1: False}}
        self.assertRaises(SystemExit, application_totals, reports)
        reports['src/CustomerServiceChat.Web/Program.cs'][2] = True
        self.assertEqual(application_totals(reports), 'Backend excluding EF migrations: API/ 1/1, src/ 1/2')

    def test_no_required_suite_can_be_lost_among_passing_cases(self):
        for project, names in SUITES.items():
            for omitted in names:
                with self.subTest(project=project, suite=omitted), redirect_stdout(io.StringIO()):
                    rows = ''.join(f'<UnitTestResult testName="{project}.{name}.Check" outcome="Passed">'
                                   f'{self.plans}</UnitTestResult>' for name in names if name != omitted)
                    rows += f'<UnitTestResult testName="Other.Check(value: .{omitted}.)" outcome="Passed"/>'
                    (self.root / 'tests.trx').write_text(f'<TestRun>{rows}</TestRun>')
                    self.assertRaises(SystemExit, results, self.root, project)

    def test_manifest_detects_unbuilt_and_unlisted_projects(self):
        for name in SUITES:
            folder = self.root / 'tests' / name
            folder.mkdir(parents=True)
            (folder / (name + '.csproj')).touch()
        solution = self.root / 'DatingApp.sln'
        solution.write_text(Path('DatingApp.sln').read_text())
        self.assertEqual(len(projects(self.root)), len(SUITES))
        extra = self.root / 'tests/Unlisted.csproj'
        extra.touch()
        self.assertRaises(SystemExit, projects, self.root)
        extra.unlink()
        solution.write_text(solution.read_text().replace('ArchitectureTests.csproj', 'Missing.csproj'))
        self.assertRaises(SystemExit, projects, self.root)

    def test_every_project_requires_its_own_successful_suite(self):
        for project, suites in SUITES.items():
            with self.subTest(project=project), redirect_stdout(io.StringIO()):
                for names, outcome in [((), 'Passed'), (('Other',), 'Passed'),
                                       (suites, 'NotExecuted'), (suites, 'Failed'), (suites, 'Passed')]:
                    rows = ''.join(f'<UnitTestResult testName="{project}.{name}.Check" outcome="{outcome}">{self.plans}</UnitTestResult>'
                                   for name in names)
                    (self.root / 'tests.trx').write_text(f'<TestRun>{rows}</TestRun>')
                    if names == suites and outcome == 'Passed':
                        self.assertEqual(results(self.root, project), len(suites))
                    else:
                        self.assertRaises(SystemExit, results, self.root, project)

    def test_only_safe_plans_from_the_correct_suite_are_published(self):
        project = 'CustomerServiceChat.IntegrationTests'
        for payload in ('', self.plans.replace('inbox', 'queue'), self.plans):
            rows = ''.join(
                f'<UnitTestResult testName="{project}.{name}.Check" outcome="Passed">'
                f'{payload if name == "QueryPlanTests" else self.plans}'
                '<Output><StdOut>SupportPlan inbox Index Seek IX_Conversation_X unsafe</StdOut></Output>'
                '</UnitTestResult>' for name in SUITES[project])
            (self.root / 'tests.trx').write_text(f'<TestRun>{rows}</TestRun>')
            with redirect_stdout(io.StringIO()) as captured:
                if payload == self.plans:
                    results(self.root, project)
                    self.assertEqual(captured.getvalue().count('SupportPlan '), 2)
                else:
                    self.assertRaises(SystemExit, results, self.root, project)
                self.assertNotIn('unsafe', captured.getvalue())

    @patch('test_backend.subprocess.run', return_value=CompletedProcess([], 0))
    def test_reports_do_not_collide_or_accept_missing_coverage(self, _run):
        paths = set()
        for path in projects(Path('.')):
            project = path.stem
            folder = self.root / project
            folder.mkdir()
            rows = ''.join(f'<UnitTestResult testName="{project}.{name}.Check" outcome="Passed">{self.plans}</UnitTestResult>'
                           for name in SUITES[project])
            (folder / 'tests.trx').write_text(f'<TestRun>{rows}</TestRun>')
            with redirect_stdout(io.StringIO()):
                self.assertRaises(SystemExit, run_project, path, self.root)
                coverage = folder / 'run/coverage.cobertura.xml'
                coverage.parent.mkdir()
                coverage.write_text('<coverage lines-covered="1" lines-valid="2"/>')
                paths.add(run_project(path, self.root)[1])
        self.assertEqual(len(paths), len(SUITES))

    @patch('coverage_report.subprocess.check_output',
           return_value=b'src/CustomerServiceChat.Web/Program.cs\0src/CustomerServiceChat.Web/Missing.cs\0')
    @patch('coverage_report.changes', return_value=[1])
    @patch('coverage_report.Path.is_file', return_value=True)
    def test_merge_unions_hits_by_project_file_and_line(self, _exists, _changes, diff):
        files = defaultdict(dict)
        report = self.root / 'coverage.xml'
        for project, filename, hits in [('API', 'Program.cs', 1),
                                         ('CustomerServiceChat.Web', 'CustomerServiceChat.Web/Program.cs', 0),
                                         ('CustomerServiceChat.Web', 'src/CustomerServiceChat.Web/Program.cs', 1)]:
            report.write_text(f'<coverage><package name="{project}"><classes><class filename="{filename}">'
                              f'<lines><line number="1" hits="{hits}"/></lines></class></classes></package></coverage>')
            merge_backend(files, report)
        with redirect_stdout(io.StringIO()):
            report = summary('backend', files, 'base')
        self.assertIn('src/', diff.call_args.args[0])
        self.assertIn('lines 2/2', report)
        self.assertIn('Changed lines 1/1.', report)
        self.assertIn('outside instrumentation 1.', report)
