"""Read-only Sprint and delivery verification. Run from the checkout with an authenticated gh CLI."""
import argparse
from collections import Counter
from datetime import date, datetime, timedelta
import json
from pathlib import Path
import re
import subprocess
import sys
from zoneinfo import ZoneInfo

here = Path(__file__).resolve().parent
sys.path.insert(0, str(here.parent / 'backlog'))
import backlog as b

if not __debug__:
    sys.exit('Run without Python optimisation to enable assertions.')

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--delivery', action='store_true',
                    help='Check recorded delivery transitions, forecasts and merged CS-007.')
delivery = parser.parse_args().delivery
selected = {'CS-008': (24, 3), 'CS-009': (25, 2), 'CS-015': (26, 2)}
title = 'Sprint 1 — Repository Safety & Engineering Readiness'
start = date(2026, 12, 31)
today = datetime.now(ZoneInfo('Australia/Melbourne')).date()
project = 'user(login:"AusBruce"){projectV2(number:2){CONTENT}}'
repository = 'repository(owner:"AusBruce",name:"CustomerServiceChatApp"){CONTENT}'
states = ['Backlog', 'Ready', 'In Progress', 'In Review', 'Blocked', 'Done']
views = {
    'Product Backlog': '', 'P0 Walking Skeleton': 'release:P0', 'P1 MVP': 'release:P1',
    'Engineering Foundation': 'epic:EPIC-01', 'Delivery Board': '',
    'Blocked and Needs Decision': 'status:Blocked', 'Future Backlog': 'release:P2,P3',
    'Current Sprint': 'sprint:@current', 'Sprint Board': 'sprint:@current',
    'Sprint Planning': 'status:Ready no:sprint has:story-points',
}


def read(source, fields):
    query = 'query {' + source.replace('CONTENT', fields) + '}'
    response = subprocess.run(['gh', 'api', 'graphql', '--input', '-'], check=True,
                              text=True, input=json.dumps({'query': query}), stdout=subprocess.PIPE)
    payload = json.loads(response.stdout)
    assert not payload.get('errors'), payload.get('errors')
    data = payload['data']
    return data['repository'] if source == repository else data['user']['projectV2']


def pages(source, name, fields):
    after = ''
    while True:
        connection = name + '(first:35' + after + '){pageInfo{endCursor hasNextPage} nodes{' + fields + '}}'
        result = read(source, connection)[name]
        yield from result['nodes']
        if not result['pageInfo']['hasNextPage']:
            return
        after = ',after:' + json.dumps(result['pageInfo']['endCursor'])


from delivery import check_forecast, transitions, totals


def lookup(number):
    return read(repository, 'pullRequest(number:' + number +
                '){merged baseRefName headRefName title mergeCommit{oid}}')['pullRequest']


def workflow(accepted_at):
    text = (here/'sprint-01/tracking.md').read_text(encoding='utf8')
    status = transitions(text, {key: 'Ready' for key in selected}, b.base, lookup, delivery,
                         accepted_at=accepted_at)
    totals(text, selected, status, b.base)
    return status


# Forecasts are separate from Sprint 1. Keep the canonical graph and all live field checks.
forecasts = {
    'phase-1.md': {'CS-010': 2, 'CS-013': 2, 'CS-014': 3, 'CS-011': 4, 'CS-012': 5},
    'phase-2.md': {'CS-016': 6, 'CS-017': 7, 'CS-018': 7, 'CS-019': 8,
                   'CS-020': 8, 'CS-021': 9, 'CS-022': 9},
    'phase-3.md': {'CS-023': 10, 'CS-024': 11, 'CS-025': 12, 'CS-026': 13, 'CS-027': 10},
    'phase-4.md': {'CS-028': 14, 'CS-029': 14, 'CS-030': 15, 'CS-031': 16},
} if delivery else {}
future = {}
assert set(b.mapping) == set(b.records)
assert len(b.phases) == 90 and len(b.increments) == 123
assert {p: sum(t.points for t in b.tickets.values() if t.release == p)
        for p in ('P0', 'P1')} == {'P0': 157, 'P1': 176}
accepted_at = {}
status = workflow(accepted_at)
for filename, planned in forecasts.items():
    check_forecast(planned, {k: b.tickets[k[3:]].points for k in planned}, status,
                   {'phase-1.md': 17, 'phase-2.md': 23, 'phase-3.md': 19, 'phase-4.md': 14}[filename])
    status.update(transitions((here/filename).read_text(encoding='utf8'),
                              dict.fromkeys(planned, 'Backlog'), b.base, lookup, delivery,
                              {k: ['CS-'+d for d in b.tickets[k[3:]].deps] for k in planned},
                              status, accepted_at))
    future.update(planned)
for key, (number, points) in selected.items():
    t = b.tickets[key[3:]]
    assert b.mapping[key] == f'{b.base}/issues/{number}'
    assert t.points == points and t.status == 'Ready' and not t.deps and t.release == 'P0'
seen = set()
edges = parents = 0
planning_closed = False
for issue in pages(repository, 'issues', """title url body state parent{url}
        labels(first:50){totalCount nodes{name}} blockedBy(first:100){totalCount nodes{url}}"""):
    assert '/blob/docs/CS-006-product-backlog/' not in issue['body']
    match = re.match(r'^\[([^]]+)\]', issue['title'])
    if not match or match[1] not in b.records:
        assert issue['url'] not in b.mapping.values(), issue['url']
        continue
    key = match[1]
    assert key not in seen and b.mapping[key] == issue['url'], key
    seen.add(key)
    name, body, _, _, points, _, labels = b.records[key]
    assert issue['title'] == f'[{key}] {name}' and issue['body'].strip() == body.strip(), key
    b.documentation_links(issue['body'])
    assert issue['labels']['totalCount'] == len(labels)
    assert sorted(x['name'] for x in issue['labels']['nodes']) == sorted(labels), key
    if delivery and key == 'CS-007' and issue['state'] == 'CLOSED':
        planning_closed = True
    else:
        assert issue['state'] == ('CLOSED' if status.get(key) == 'Done' else 'OPEN'), key
    if points:
        t = b.tickets[key[3:]]
        assert issue['parent']['url'] == b.mapping[t.parent], key
        parents += 1
        assert issue['blockedBy']['totalCount'] == len(t.deps), key
        assert {d['url'] for d in issue['blockedBy']['nodes']} == {b.mapping['CS-'+i] for i in t.deps}, key
        edges += len(t.deps)
assert seen == b.records.keys()
if planning_closed:
    prs = read(repository, 'pullRequests(first:10,states:[MERGED],baseRefName:"main",'
               'headRefName:"docs/CS-007-sprint-planning"){nodes{number}}')['pullRequests']
    assert prs['nodes'], 'No merged planning PR'
print(len(seen), 'Issues matched,', parents, 'implementation parents,', edges, 'blockers')

meta = read(project, """title url repositories(first:20){nodes{nameWithOwner}}
    fields(first:60){nodes{...on ProjectV2FieldCommon{name dataType}
    ...on ProjectV2SingleSelectField{options{name}}
    ...on ProjectV2IterationField{configuration{duration iterations{id title startDate duration}
    completedIterations{id title startDate duration}}}}}
    views(first:40){totalCount nodes{number name layout filter
    fields(first:40){nodes{...on ProjectV2FieldCommon{name}}}
    verticalGroupByFields(first:10){nodes{...on ProjectV2FieldCommon{name}}}}}""")
assert meta['title'] == b.project_name and meta['url'] == 'https://github.com/users/AusBruce/projects/2'
assert b.repo in {r['nameWithOwner'] for r in meta['repositories']['nodes']}
fields = {f['name']: f for f in meta['fields']['nodes']}
assert [o['name'] for o in fields['Status']['options']] == states
assert fields['Sprint']['dataType'] == 'ITERATION'
config = fields['Sprint']['configuration']
matches = [i for i in config['iterations'] + config['completedIterations'] if i['title'] == title]
assert len(matches) == 1
sprint = matches[0]
assert sprint['startDate'] == start.isoformat() and config['duration'] == sprint['duration'] == 7
assert meta['views']['totalCount'] == len(views)
for view in meta['views']['nodes']:
    name = view['name']
    assert view['number'] == list(views).index(name)+1, name
    assert (view['filter'] or '') == views[name], name
    assert view['layout'] == ('BOARD_LAYOUT' if name.endswith('Board') else 'TABLE_LAYOUT'), name
    if name == 'Sprint Board':
        assert [f['name'] for f in view['verticalGroupByFields']['nodes']] == ['Status']
    if name in ('Current Sprint', 'Sprint Planning'):
        assert {'Title', 'Status', 'Sprint', 'Story Points', 'Epic', 'Release', 'Delivery Priority'} <= {
            f['name'] for f in view['fields']['nodes']}, name

iterations = {}
for n in set(future.values()):
    planned = [i for i in config['iterations'] + config['completedIterations']
               if i['title'].startswith(f'Sprint {n} — ')]
    assert len(planned) == 1 and planned[0]['duration'] == 7
    assert planned[0]['startDate'] == (start + timedelta(days=7*(n-1))).isoformat()
    iterations[n] = planned[0]['id']

by_url = {url: key for key, url in b.mapping.items()}
items = set()
assignments = {}
counts = Counter()
implementation = Counter()
for item in pages(project, 'items', """content{...on Issue{url}}
    fieldValues(first:50){nodes{
    ...on ProjectV2ItemFieldSingleSelectValue{name field{...on ProjectV2FieldCommon{name}}}
    ...on ProjectV2ItemFieldNumberValue{number field{...on ProjectV2FieldCommon{name}}}
    ...on ProjectV2ItemFieldIterationValue{iterationId field{...on ProjectV2FieldCommon{name}}}}}"""):
    key = by_url[item['content']['url']]
    assert key not in items, key
    items.add(key)
    values = {v['field']['name']: v.get('iterationId', v.get('name', v.get('number')))
              for v in item['fieldValues']['nodes'] if v.get('field')}
    _, _, releases, kind, points, initial, _ = b.records[key]
    expected = {'Status': status.get(key, initial), 'Work Type': kind}
    if key == 'CS-007' and planning_closed:
        assert values['Status'] in (initial, 'Done')
        expected['Status'] = values['Status']
    if releases:
        expected['Release'] = ' + '.join(releases)
    if points:
        expected.update({'Story Points': points, 'Epic': b.tickets[key[3:]].parent,
                         'Delivery Priority': 'Safety' if key == 'CS-008' else 'Normal'})
        implementation[values['Status']] += 1
    elif kind == 'Epic':
        expected['Epic'] = key
    elif kind == 'Discovery':
        expected['Delivery Priority'] = 'Deferred'
    if key in selected:
        expected['Sprint'] = sprint['id']
    if key in future:
        expected['Sprint'] = iterations[future[key]]
    assert values == expected, (key, values, expected)
    if values.get('Sprint') == sprint['id']:
        assignments[key] = values['Story Points']
    counts.update(values.keys())
assert items == seen and assignments.keys() == selected.keys() and sum(assignments.values()) == 7
print(len(views), 'views,', len(items), 'items,', sum(counts.values()), 'tracked values', counts)
print('Implementation', implementation, 'Sprint', sprint, assignments)
for name in ('Current Sprint', 'Sprint Planning'):
    if name == 'Current Sprint' and not start <= today < start + timedelta(days=7):
        print('Outside Sprint 1. Current filter rotates. Stored Sprint 1 assignments checked above.')
        continue
    result = read(project, 'items(first:20,query:' + json.dumps(views[name]) +
                  '){totalCount nodes{content{...on Issue{number}}}}')['items']
    numbers = {node['content']['number'] for node in result['nodes']}
    wanted = {n for n, _ in selected.values()} if name == 'Current Sprint' else set()
    assert numbers == wanted and result['totalCount'] == len(wanted), (name, numbers)
    print(name, sorted(numbers))
