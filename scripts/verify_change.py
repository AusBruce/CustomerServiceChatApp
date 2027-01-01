"""Use the full merge diff, including deleted paths and both sides of renames."""
import os
from pathlib import Path
import re
import subprocess
from urllib.parse import unquote, urlsplit


def diff(*args):
    return subprocess.check_output(['git', 'diff', '--no-renames', *args, os.environ['BASE_SHA'], 'HEAD', '--'])


def needs_build(paths):
    return not paths or any(not re.fullmatch(r'(?:docs/[^\n]+|README|AGENTS|CONTRIBUTING)\.md', p) for p in paths)


def markdown(path):
    text = path.read_text(encoding='utf-8-sig')
    if not text.strip() or len(re.findall(r'^ *(?:```|~~~)', text, re.M)) % 2:
        raise SystemExit('Empty Markdown or unclosed fence')
    text = re.sub(r'```.*?```|`[^`\n]*`', '', text, flags=re.S)
    if re.search(r'^#{1,6}[^# \t\n]', text, re.M):
        raise SystemExit('Malformed Markdown heading')
    for link in re.findall(r'\]\(([^)]+)\)', text):
        url = urlsplit(link.split()[0].strip('<>'))
        if url.scheme or url.netloc:
            continue
        target = (path.parent / unquote(url.path)).resolve() if url.path else path.resolve()
        if not target.is_relative_to(Path.cwd()) or not target.exists():
            raise SystemExit('Broken local Markdown link in ' + str(path))
        if url.fragment and target.suffix == '.md':
            anchors = {re.sub(r'[^\w -]', '', h.lower()).replace(' ', '-')
                       for h in re.findall(r'^#+ +(.+)$', target.read_text(), re.M)}
            if unquote(url.fragment) not in anchors and f'id="{url.fragment}"' not in target.read_text():
                raise SystemExit('Broken local heading link in ' + str(path))


if __name__ == '__main__':
    paths = diff('--name-only', '-z').decode().split('\0')[:-1]
    if subprocess.run(['git', 'diff', '--check', os.environ['BASE_SHA'], 'HEAD', '--'],
                      capture_output=True).returncode:
        raise SystemExit('Whitespace or conflict marker check failed')
    for path in paths:
        if path.endswith('.md') and Path(path).is_file():
            markdown(Path(path))
    full = needs_build(paths)
    print(len(paths), 'paths checked. Full application verification:', full)
    with open(os.environ['GITHUB_OUTPUT'], 'a') as output:
        print('full=' + str(full).lower(), file=output)
