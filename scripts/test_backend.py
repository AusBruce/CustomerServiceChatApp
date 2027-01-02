"""Run each verified project in isolation on the native Linux Docker host."""
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
from xml.etree import ElementTree as ET

import local


# Keep the manifest explicit so removing a project or its defining suite fails CI.
SUITES = {
    'API.Tests': ('LegacyContracts',),
    'CustomerServiceChat.ArchitectureTests': ('BoundaryTests',),
    'CustomerServiceChat.UnitTests': ('ModuleContractTests', 'ConversationPolicyTests'),
    'CustomerServiceChat.IntegrationTests': ('HostTests', 'HttpSafetyTests'),
}


# Require each relational contract even when other integration tests pass.
SUITES['CustomerServiceChat.IntegrationTests'] += (
    'SupportModelTests', 'MigrationTests', 'IdentitySchemaTests',
    'ConversationSchemaTests', 'QueryPlanTests', 'MessageSchemaTests',
    'AccountPolicyTests', 'IdentityProvisioningTests', 'RegistrationBoundaryTests', 'RegistrationTests',
    'PortalSecurityTests', 'PortalSessionTests', 'ConversationAccessTests',
)


def projects(root):
    found = {p.relative_to(root) for p in (root / 'tests').rglob('*.csproj')}
    expected = {Path('tests', name, name + '.csproj') for name in SUITES}
    local.require(found == expected, 'Test project manifest differs from tests/.')
    solution = (root / 'DatingApp.sln').read_text().replace('\\', '/')
    included = set(re.findall(r'^Project\(.*? = "[^"]+", "([^"]+\.csproj)"', solution, re.M))
    local.require(all(str(path) in included for path in found), 'Test project missing from solution.')
    return sorted(found)


def report_sql_evidence(rows):
    # Raw TRX, query text, parameter values and plan XML must remain private.
    evidence = set()
    for row in rows:
        name = row.get('testName', '').split('(')[0]
        if '.RegistrationTests.' in name:
            for output in row.findall('.//{*}StdOut'):
                for line in (output.text or '').splitlines():
                    if re.fullmatch(r'RegistrationMedian fresh=[0-9]+ms existing=[0-9]+ms', line.strip()):
                        print(line.strip())
        if '.MessageSchemaTests.' in name:
            for output in row.findall('.//{*}StdOut'):
                for line in (output.text or '').splitlines():
                    if re.fullmatch(r'SupportConstraint (crossCase|logical|sequence) (547|2601|2627)|'
                                    r'SupportStream (concurrent|replay|rollback) (1,2|1|empty) head=[012] revision=[012]',
                                    line.strip()):
                        print(line.strip())
        if '.QueryPlanTests.' not in name:
            continue
        for output in row.findall('.//{*}StdOut'):
            for line in (output.text or '').splitlines():
                match = re.fullmatch(
                    r'SupportPlan (queue|inbox) ((?:Clustered )?Index (?:Seek|Scan)) '
                    r'((?:PK|IX|AK)_Conversation(?:Assignment)?_[A-Za-z0-9_]+|PK_Conversation(?:Assignment)?)',
                    line.strip())
                if match:
                    evidence.add(match.groups())
    local.require({record[0] for record in evidence} == {'queue', 'inbox'}, 'Missing SQL plan evidence.')
    for record in sorted(evidence):
        print('SupportPlan', *record)


def results(directory, project='API.Tests'):
    path = directory / 'tests.trx'
    local.require(path.is_file(), 'Backend produced no test results.')
    rows = ET.parse(path).findall('.//{*}UnitTestResult')
    failed = [row for row in rows if row.get('outcome') != 'Passed']
    for row in failed:
        name = row.get('testName', '').split('(')[0]
        # Rehearsal diagnostics stay allowlisted. Do not expose raw exception messages.
        trace = row.findtext('.//{*}StackTrace') or ''
        frames = re.findall(r'/(\w+Tests?\.cs):line (\d+)', trace)
        print('Test frame:', frames[:2])
        message = row.findtext('.//{*}Message') or ''
        types = re.findall(r'\b(?:Sql|InvalidOperation|DbUpdate|HttpRequest|Argument|Xunit|Equal|True|False|Cryptographic|Timeout|IOException|Json|NullReference|TaskCanceled)Exception\b', message)
        print('Exception categories:', sorted(set(types)))
        print('Failed or skipped:', name if re.fullmatch(r'(API\.Tests|CustomerServiceChat)\.[\w.]+', name) else 'test')
    print(f'{project}: {len(rows)} discovered, {len(rows)-len(failed)} passed', flush=True)
    local.require(rows and not failed, 'Missing, skipped or failing tests.')
    for suite in SUITES[project]:
        count = sum(f'.{suite}.' in r.get('testName', '').split('(')[0] for r in rows)
        local.require(count > 0, f'Missing required suite {suite}.')
        print(f'Suite {suite}: {count} passed')
    if 'QueryPlanTests' in SUITES[project]:
        report_sql_evidence(rows)
    return len(rows)


def run_project(path, root):
    project = path.stem
    directory = root / project
    test = subprocess.run(['dotnet', 'test', str(path), '-c', 'Release', '--no-build',
                           '--logger', 'trx;LogFileName=tests.trx', '--collect', 'XPlat Code Coverage',
                           '--results-directory', str(directory)], env=local.ENV, capture_output=True)
    count = results(directory, project)
    local.require(test.returncode == 0, 'Backend verification process failed.')
    reports = list(directory.glob('*/coverage.cobertura.xml'))
    local.require(len(reports) == 1, 'Missing or ambiguous coverage report.')
    report = ET.parse(reports[0]).getroot()
    total, covered = int(report.attrib['lines-valid']), int(report.attrib['lines-covered'])
    local.require(0 <= covered <= total, 'Invalid coverage counts.')
    if project == 'API.Tests' or project.endswith('IntegrationTests'):
        local.require(covered > 0, 'Missing host coverage.')
    print(f'{project} lines: {covered}/{total}')
    return count, reports[0]


def main():
    paths = projects(Path('.'))
    local.check()
    image = local.COMPOSE.read_text().split('image: ')[1].splitlines()[0]
    local.run('docker', 'pull', image)
    local.require(local.run('docker', 'image', 'inspect', '--format', '{{.Id}}', image) == local.IMAGE_ID,
                  'Unexpected SQL image.')
    # Raw TRX and host output stay private. Only export coverage after all projects pass.
    with tempfile.TemporaryDirectory() as tmp:
        runs = [run_project(path, Path(tmp)) for path in paths]
        count = sum(n for n, _ in runs)
        print(f'Backend: {count} discovered, {count} passed')
        for path, (_, report) in zip(paths, runs):
            target = Path('TestResults', path.stem)
            target.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(report, target / 'coverage.cobertura.xml')


if __name__ == '__main__':
    main()
