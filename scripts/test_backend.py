"""Run on the isolated x64 Docker host after a locked Release build."""
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
from xml.etree import ElementTree as ET

import local


def results(directory):
    trx = ET.parse(directory / 'tests.trx')
    rows = trx.findall('.//{*}UnitTestResult')
    failed = [row for row in rows if row.get('outcome') != 'Passed']
    for row in failed:
        name = row.get('testName', '').split('(')[0]
        print('Failed or skipped:', name if re.fullmatch(r'API\.Tests\.[\w.]+', name) else 'test')
    print(f'Backend: {len(rows)} discovered, {len(rows)-len(failed)} passed')
    if not rows or failed or not any('LegacyContracts.' in row.get('testName', '') for row in rows):
        sys.exit('Missing, skipped or failing SQL integration tests.')


def main():
    local.check()
    image = local.COMPOSE.read_text().split('image: ')[1].splitlines()[0]
    local.run('docker', 'pull', image)
    local.require(local.run('docker', 'image', 'inspect', '--format', '{{.Id}}', image) == local.IMAGE_ID,
                  'Unexpected SQL image.')
    with tempfile.TemporaryDirectory() as tmp:
        directory = Path(tmp)
        # Keep test-host output and detailed failures private. Export only coverage.
        test = subprocess.run(['dotnet', 'test', 'DatingApp.sln', '-c', 'Release', '--no-build',
                               '--logger', 'trx;LogFileName=tests.trx', '--collect', 'XPlat Code Coverage',
                               '--results-directory', tmp], env=local.ENV, capture_output=True)
        if not (directory / 'tests.trx').is_file():
            sys.exit('Backend produced no test results.')
        results(directory)
        if test.returncode:
            sys.exit('Backend verification process failed.')
        report, = directory.glob('*/coverage.cobertura.xml')
        counts = ET.parse(report).getroot().attrib
        covered, total = int(counts['lines-covered']), int(counts['lines-valid'])
        local.require(0 < covered <= total, 'Missing backend line data.')
        print(f'Backend lines: {covered}/{total} ({covered/total:.2%})')
        target = Path('TestResults')
        target.mkdir(exist_ok=True)
        shutil.copyfile(report, target / 'coverage.cobertura.xml')


if __name__ == '__main__':
    main()
