"""Read-only comparison with the CS-006 handoff. Later delivery changes can cause drift."""
from collections import Counter
import json
import re
import subprocess

import backlog as b

if not __debug__:
    raise SystemExit('Run Python without optimisation')


def query(selection):
    # No mutation operation or access to CLI credentials.
    result = subprocess.run(['gh', 'api', 'graphql', '--input', '-'], check=True,
                            input=json.dumps({'query': 'query {' + selection + '}'}),
                            text=True, capture_output=True)
    payload = json.loads(result.stdout)
    assert not payload.get('errors'), payload.get('errors')
    return payload['data']


def pages(source, name, fields, path):
    after = ''
    while True:
        connection = name + '(first:40' + after + '){pageInfo{endCursor hasNextPage} nodes{' + fields + '}}'
        value = query(source.replace('CONNECTION', connection))
        for part in path:
            value = value[part]
        yield from value['nodes']
        if not value['pageInfo']['hasNextPage']:
            break
        after = ',after:' + json.dumps(value['pageInfo']['endCursor'])


def expected_fields(key):
    _, _, releases, kind, points, status, _ = b.records[key]
    fields = {'Status': status, 'Work Type': kind}
    if releases:
        fields['Release'] = ' + '.join(releases)
    if points:
        fields.update({'Story Points': points, 'Epic': b.tickets[key[3:]].parent,
                       'Delivery Priority': 'Safety' if key == 'CS-008' else 'Normal'})
    elif kind == 'Epic':
        fields['Epic'] = key
    elif kind == 'Discovery':
        fields['Delivery Priority'] = 'Deferred'
    return fields


assert b.mapping.keys() == b.records.keys()
owner, name = b.repo.split('/')
repository = f'repository(owner:"{owner}",name:"{name}")' + '{CONNECTION}'
project = f'user(login:"{owner}")' + '{projectV2(number:2){CONNECTION}}'
issue_fields = """title url state body parent{url}
    labels(first:50){nodes{name}} blockedBy(first:100){nodes{url}}"""
seen = set()
parents = edges = 0
for issue in pages(repository, 'issues', issue_fields, ['repository', 'issues']):
    match = re.match(r'^\[([^]]+)\]', issue['title'])
    if not match or match[1] not in b.records:
        assert issue['url'] not in b.mapping.values(), issue['url']
        continue
    key = match[1]
    assert key not in seen and b.mapping[key] == issue['url'], key
    seen.add(key)
    title, body, _, _, points, _, labels = b.records[key]
    assert issue['title'] == f'[{key}] {title}' and issue['state'] == 'OPEN', key
    assert issue['body'].strip() == body.strip(), (key, 'body')
    assert sorted(l['name'] for l in issue['labels']['nodes']) == sorted(labels), (key, 'labels')
    if points:
        ticket = b.tickets[key[3:]]
        assert issue['parent']['url'] == b.mapping[ticket.parent], (key, 'parent')
        parents += 1
        blockers = {d['url'] for d in issue['blockedBy']['nodes']}
        assert blockers == {b.mapping['CS-'+d] for d in ticket.deps}, (key, 'dependencies')
        edges += len(blockers)
assert seen == b.records.keys(), b.records.keys()-seen
print(len(seen), 'open Issues matched,', parents, 'parents,', edges, 'hard edges')

meta = query(project.replace('CONNECTION', """
    title url repositories(first:20){nodes{nameWithOwner}}
    views(first:20){nodes{name layout filter}}"""))['user']['projectV2']
assert meta['title'] == b.project_name
assert b.repo in {x['nameWithOwner'] for x in meta['repositories']['nodes']}
views = {v['name']: (v['layout'], v['filter'] or '') for v in meta['views']['nodes']}
filters = {'Product Backlog': '', 'P0 Walking Skeleton': 'release:P0', 'P1 MVP': 'release:P1',
           'Engineering Foundation': 'epic:EPIC-01', 'Delivery Board': '',
           'Blocked and Needs Decision': 'status:Blocked', 'Future Backlog': 'release:P2,P3'}
assert views == {k: ('BOARD_LAYOUT' if k == 'Delivery Board' else 'TABLE_LAYOUT', value)
                 for k, value in filters.items()}, views
item_fields = """content{...on Issue{url}} fieldValues(first:50){nodes{
    ...on ProjectV2ItemFieldSingleSelectValue{name field{...on ProjectV2FieldCommon{name}}}
    ...on ProjectV2ItemFieldNumberValue{number field{...on ProjectV2FieldCommon{name}}}
}}"""
urls = {url: k for k, url in b.mapping.items()}
items = set()
counts = Counter()
for item in pages(project, 'items', item_fields, ['user', 'projectV2', 'items']):
    key = urls[item['content']['url']]
    assert key not in items, key
    items.add(key)
    values = {v['field']['name']: v.get('name', v.get('number'))
              for v in item['fieldValues']['nodes'] if v.get('field')}
    assert values == expected_fields(key), (key, values, expected_fields(key))
    counts.update(values.keys())
assert items == seen, seen-items
print(meta['url'], len(views), 'views,', len(items), 'items,', sum(counts.values()), 'field values', counts)
