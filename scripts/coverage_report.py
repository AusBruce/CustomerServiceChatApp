"""Print only aggregate coverage. Never upload raw test reports or configuration."""
from collections import defaultdict
import os
from pathlib import Path
import re
import subprocess
import sys
from xml.etree import ElementTree as ET


def measurements(side):
    files = defaultdict(dict)
    if side == 'backend':
        root = ET.parse('TestResults/coverage.cobertura.xml')
        for cls in root.findall('.//class'):
            name = cls.attrib['filename'].replace('\\', '/')
            name = 'API/' + name.split('API/')[-1]
            for line in cls.findall('./lines/line'):
                number = int(line.attrib['number'])
                files[name][number] = files[name].get(number, False) or int(line.attrib['hits']) > 0
    else:
        for row in Path('client/coverage/client/lcov.info').read_text().splitlines():
            if row.startswith('SF:'):
                name = 'client/' + row[3:].split('client/')[-1]
            if row.startswith('DA:'):
                number, hits, *_ = row[3:].split(',')
                files[name][int(number)] = int(hits) > 0
    return files


def changes(name, base):
    data = subprocess.check_output(['git', 'diff', '--no-renames', '-U0', base,
                                    'HEAD', '--', name])
    for start, count in re.findall(rb'^@@ -[\d,]+ \+(\d+)(?:,(\d+))? @@', data, re.M):
        yield from range(int(start), int(start) + int(count or 1))


def summary(side, files, base):
    data = [v for lines in files.values() for v in lines.values()]
    if not any(data):
        raise SystemExit('No measured execution')
    prefix, suffix = ('API/', '.cs') if side == 'backend' else ('client/src/', '.ts')
    changed, missing = [], 0
    names = subprocess.check_output(['git', 'diff', '--name-only', '-z', '--no-renames',
                                     base, 'HEAD', '--', prefix]).decode().split('\0')
    for name in names:
        if not name.endswith(suffix) or name.endswith('.spec.ts') or not Path(name).is_file():
            continue
        if name not in files:
            missing += 1
            continue
        changed.extend(files[name][n] for n in changes(name, base) if n in files[name])
    ratio = f'{sum(changed)}/{len(changed)}' if changed else 'no instrumented added lines'
    return (f'{side} lines {sum(data)}/{len(data)} ({sum(data)/len(data):.2%}). '
            f'Changed lines {ratio}. Changed source files outside instrumentation {missing}.')


if __name__ == '__main__':
    side = sys.argv[1]
    files = measurements(side)
    base = os.environ['BASE_SHA']
    reports = ['PR ' + summary(side, files, base)]
    main = subprocess.check_output(['git', 'merge-base', 'origin/main', 'HEAD'], text=True).strip()
    if main != base:
        reports.append('Stack ' + summary(side, files, main))
    for result in reports:
        print(result)
        if 'GITHUB_STEP_SUMMARY' in os.environ:
            with open(os.environ['GITHUB_STEP_SUMMARY'], 'a') as output:
                print(result, file=output)
