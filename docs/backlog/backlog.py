"""Validate local inputs and render GitHub Issue drafts. No network or publication."""
from collections import Counter
from pathlib import Path
from types import SimpleNamespace
import csv
from graphlib import TopologicalSorter
import json
import re
import sys

root = Path(__file__).resolve().parent
repo = 'AusBruce/CustomerServiceChatApp'
base = 'https://github.com/' + repo
docs = base + '/blob/main/docs/'
backlog_docs = docs + 'backlog/'
project_name = 'Customer Service Chat App — Engineering Delivery'
types = dict(debt='Technical Debt', story='User Story', enabler='Technical Enabler',
             test='Testing', docs='Documentation', infra='Infrastructure')
prefix = dict(debt='refactor', story='feature', enabler='feature', test='test',
              docs='docs', infra='infra')
decisions = {
    '039': 'Obtain explicit final page approval against the outstanding PR 5 checklist.',
    '055': 'Confirm the controlled mail destination, resend policy and transition for pre-verification accounts.',
    '065': 'Confirm whether the agent filter matches any historical interval and which date anchors filters.',
    '067': 'Confirm the reassigned agent’s unread lower bound and terminal customer read metadata under D1.',
    '074': 'Confirm residual cohort and rolling preset choices marked in the reporting design under D6.',
    '079': 'Agree minimum sample sizes and alert recipients before accepting threshold definitions.',
    '091': 'Obtain explicit staging, spend and shutdown authorisation before any resource operation.'
}
ready = {'008', '009', '015'}


def read(path):
    return (root.parent / path).read_text(encoding='utf8')


def rows(file):
    result = {}
    with (root / file).open(encoding='utf8') as stream:
        for row in csv.DictReader(stream, delimiter='|'):
            assert None not in row and all(v for k, v in row.items() if k != 'requires'), row
            assert row['id'] not in result, row
            result[row['id']] = SimpleNamespace(**row)
    return result


epics = rows('epics.psv')
tickets = rows('tickets.psv')
assert all(re.fullmatch(r'[0-9]{2}', e) and int(e) > 0 for e in epics)
assert all(re.fullmatch(r'[0-9]{3}', i) and int(i) >= 8 for i in tickets)
assert {t.epic for t in tickets.values()} == set(epics)
assert len({t.title for t in tickets.values()}) == len(tickets)
phases = {}
for q, priority in re.findall(r'^\| \*\*(Q\d+)\*\* \| ([P0-3 /]+) \|', read('requirements/decisions.md'), re.M):
    assert q not in phases
    phases[q] = priority.split(' / ')
assert list(phases) == [f'Q{i}' for i in range(1, 91)]
increments = {(q, p) for q, pp in phases.items() for p in pp}
assert Counter(p for q, p in increments) == dict(P0=47, P1=59, P2=10, P3=7)
assert sum(bool(set(pp) & {'P0', 'P1'}) for pp in phases.values()) == 84
matrix = {}
for line in read('releases/requirements-traceability.md').splitlines():
    if line.startswith('| Q'):
        q, _, priority, parts, checks, method, scenarios, _, evidence, _ = map(str.strip, line.strip('|').split('|'))
        assert priority.split(' / ') == phases[q]
        for p, description in re.findall(r'\*\*(P\d)\*\* ([^<]+)', parts):
            assert (q, p) not in matrix
            applicable = re.findall(p + r'-(?:AC|SV)-\d+', checks)
            matrix[q, p] = description, applicable, method, evidence
assert set(matrix) == increments
references = set(phases)


def catalogue(path, pattern, stem, n, width):
    found = re.findall(pattern, read(path), re.M)
    assert sorted(found) == [stem + str(i).zfill(width) for i in range(1, n + 1)], (path, stem, found)
    references.update(found)


for p, ac, sv in [('P0', 17, 10), ('P1', 18, 9)]:
    catalogue('requirements/verification.md', r'^- \*\*(' + p + r'-AC-\d+)\*\*', p+'-AC-', ac, 2)
    catalogue('releases/release-quality-gates.md', r'^\| (' + p + r'-SV-\d+) ', p+'-SV-', sv, 3)
for stem, n in [('E2E-', 16), ('CON-', 8)]:
    catalogue('requirements/verification.md', r'^\| \*\*(' + stem + r'\d+)\*\*', stem, n, 3)
catalogue('prototype/product-owner-decisions.md', r'^## (D\d+) ', 'D', 8, 1)
catalogue('prototype/screen-inventory.md', r'^\| (UI-\d+) ', 'UI-', 26, 3)
catalogue('prototype/user-flows.md', r'^\| (S\d+) ', 'S', 16, 2)
catalogue('prototype/validation-report.md', r'^\| (UX-\d+) ', 'UX-', 6, 3)
catalogue('../prototype/customer-service/tests/interactions.cjs', r"^\s*'(UX-\d+)': async", 'UX-', 6, 3)
catalogue('adr/README.md', r'^\| \[(ADR-\d+) ', 'ADR-', 12, 3)
debt = set(re.findall(r'^\| (TD-\d+) ', read('audit/technical-debt-register.md'), re.M))
index = {}
for i, t in tickets.items():
    assert t.epic in epics and t.release in ('P0', 'P1') and t.points in ('1', '2', '3', '5')
    t.refs = list(dict.fromkeys(t.references.split() + ['ADR-'+a for a in epics[t.epic].adr.split()]))
    assert set(t.refs) <= references | debt, (i, set(t.refs) - references - debt)
    t.deps = t.requires.split()
    assert len(set(t.deps)) == len(t.deps)
    for d in t.deps:
        assert d in tickets and tickets[d].release <= t.release, (i, d)
    for r in t.refs:
        if r in phases:
            assert t.release in phases[r], (i, r, t.release)
        if r.startswith(('P0-', 'P1-')):
            assert r.startswith(t.release), (i, r)
        index.setdefault((r, t.release), []).append(i)
    t.status = 'Ready' if i in ready else 'Blocked' if i in decisions else 'Backlog'
    t.key = 'CS-' + i
    t.parent = 'EPIC-' + t.epic
    t.points = int(t.points)
order = list(TopologicalSorter({i: t.deps for i, t in tickets.items()}).static_order())
missing = {k for k in increments if k[1] <= 'P1'} - index.keys()
assert not missing, missing
other = references - phases.keys()
assert other <= {r for r, p in index}, other - {r for r, p in index}
# Keep the separate release gates reachable even when ticket numbers run out of order.
ancestors = {}
for i in order:
    ancestors[i] = set(tickets[i].deps)
    for d in tickets[i].deps:
        ancestors[i].update(ancestors[d])
for gate, required in {
    '084': {'093'}, '096': {'086', '095'}, '092': {'091', '097'}
}.items():
    assert required <= set(tickets[gate].deps), (gate, required)
assert {'082', '093', '094', '085', '086', '087', '095', '096'} <= ancestors['092']


def unique_urls(pairs):
    assert len(dict(pairs)) == len(pairs), 'Duplicate business identifier in issues.json'
    return dict(pairs)


mapping = json.loads((root/'issues.json').read_text(), object_pairs_hook=unique_urls) if (root/'issues.json').exists() else {}


def link(key):
    return f'[{key}]({mapping[key]})' if key in mapping else key


def related(folder, name):
    return f'[{name}]({docs}{folder}.md)'


def issue(t):
    parent = epics[t.epic]
    story = 'Engineering objective'
    objective = parent.objective + '.'
    if t.type == 'story':
        story = 'User Story'
        role = {'04': 'account holder', '05': 'portal user', '06': 'customer',
                '07': 'participant', '08': 'agent', '09': 'participant',
                '11': 'administrator', '12': 'administrator', '13': 'administrator'}[t.epic]
        role = {'032': 'customer', '033': 'support agent', '034': 'support agent', '061': 'staff administrator', '062': 'staff administrator'}.get(t.id, role)
        objective = f'As a {role}, I want to {t.title[0].lower()+t.title[1:]}, so that I can {parent.objective[0].lower()+parent.objective[1:]}.'
    prereq = ', '.join(link('CS-'+d) for d in t.deps) or 'No ticket prerequisite'
    if t.id in decisions:
        prereq += '\n\n**Decision gate** — ' + decisions[t.id]
    short = '-'.join(re.findall('[a-z0-9]+', t.title.lower())[:6])
    source = {1:'audit/technical-debt-register', 2:'architecture/migration-strategy',
              3:'architecture/database-design', 4:'architecture/authentication-authorisation',
              5:'prototype/design-system', 6:'prototype/user-flows', 7:'architecture/concurrency-strategy',
              8:'architecture/frontend-architecture', 9:'architecture/realtime-messaging',
              10:'architecture/agent-presence', 11:'architecture/api-contracts',
              12:'architecture/reporting-architecture', 13:'architecture/observability-deployment',
              14:'releases/release-quality-gates', 15:'architecture/observability-deployment'}[int(t.epic)]
    return f"""# Summary

{t.outcome}.

## Type

{types[t.type]}

## Epic

{link(t.parent)} · {parent.title}

## Release

{t.release}

## Story Points

{t.points}

## {story}

{objective}

## Requirement References

{' · '.join(t.refs)}

## Scope

{t.release} · {parent.title} · {t.area} — {t.title[0].lower()+t.title[1:]}.

## Out of Scope

{t.excludes}.

## Dependencies

{prereq}

## Acceptance Criteria

- {t.success}.
- {t.boundary}.

## Implementation Tasks

- [ ] {t.success}.
- [ ] Verify the boundary case against the acceptance criteria and capture the result.
- [ ] Update the affected {t.area} documentation and link evidence to {t.key}.

## Testing Requirements

{t.proof}.

## Evidence Required

Attach the results above, including the revision, environment, expected and actual outcomes and any residual risk. Redact sensitive data.

## Definition of Done

Meet the [shared checklist]({backlog_docs}definition-of-done.md) and demonstrate both acceptance conditions for {t.key} in one independently reviewed PR.

## Suggested Branch

{prefix[t.type]}/{t.key}-{short}

## Related Documentation

{related(source, 'Design or verification basis')} · {related('requirements/decisions', 'Decisions')} · {related('releases/requirements-traceability', 'Release checks')} · {related('prototype/product-owner-decisions', 'D1–D8')}"""


def children(e):
    return [t for t in tickets.values() if t.epic == e.id]


def plan():
    result = {}
    for e in epics.values():
        kids = children(e)
        deps = sorted({d for t in kids for d in t.deps if tickets[d].epic != e.id})
        refs = sorted({r for t in kids for r in t.refs if r.startswith(('Q', 'ADR-'))})
        lines = '\n'.join(f'- {link(t.key)} · {t.release} · {t.title}' for t in kids)
        key = 'EPIC-' + e.id
        releases = sorted({t.release for t in kids})
        body = f"""# Objective

{e.objective}.

## Scope and child tickets

{lines}

## Exclusions

{e.boundary}.

## Release coverage

{' / '.join(releases)}

## Requirements and architecture

{' · '.join(refs)}

## External prerequisites by child

{', '.join(link('CS-'+d) for d in deps) or 'None'}. Apply only the blockers named on each child.

## Completion criteria

Each child has independent review and linked verification for its increment. Reconcile the release evidence before closing this container. No separate estimate."""
        result[key] = (e.title, body, releases, 'Epic', None, 'Backlog', ['type:epic'])
    for t in tickets.values():
        body = issue(t)
        labels = ['area:'+t.area, 'release:'+t.release]
        if t.type == 'docs':
            labels.append('documentation')
        if t.id in decisions:
            labels.append('needs-decision')
        result[t.key] = (t.title, body, [t.release], types[t.type], t.points, t.status, labels)
    result['CS-007'] = ('Plan delivery from the reconciled backlog',
        'Review the [Ready checklist]('+backlog_docs+'definition-of-ready.md) after CS-006 review. Check available capacity, external approvals and hard dependencies before proposing a first selection. Record rationale, acceptance evidence and review ownership. Leave unresolved work outside commitments. No implementation or automatic assignment.', [], 'Planning', None, 'Backlog', ['documentation'])
    for p in ('P2', 'P3'):
        items = [q+' · '+matrix[q, p][0] for q in phases if p in phases[q]]
        intro = ('Staff MFA gates any real production access. Require one scoped story, compatibility evidence and independent rollback per selected capability.' if p == 'P2' else
                 'Require evidence of value, scale and cost plus fresh design and acceptance criteria before selection.')
        result['DISC-'+p] = ('Assess '+('product enhancements' if p == 'P2' else 'advanced platform options'),
            'Deferred discovery only. '+intro+' Keep every boundary-only candidate in the [full future catalogue]('+docs+'releases/future-backlog.md). No MVP dependency, estimate or date.\n\n- '+'\n- '.join(items), [p], 'Discovery', None, 'Backlog', ['release:'+p])
    return result


records = plan()
assert set(mapping) <= records.keys() and len(set(mapping.values())) == len(mapping)
for key, url in mapping.items():
    assert re.fullmatch(re.escape(base)+r'/issues/\d+', url), key


def table(header, data):
    def row(values):
        return '| ' + ' | '.join(str(s).replace('|', '&#124;') for s in values) + ' |'
    return '\n'.join([row(header), row(['---']*len(header)), *(row(r) for r in data)])


def generate():
    yield 'product-backlog.md', """# Engineering backlog

The Issue link opens the acceptance criteria, tasks, test and evidence for one PR. These are initial planning states. Use the [Project](github-project.md) for current status. Read [dependencies](dependencies.md) before selection. A dash means no ticket prerequisite.

""" + table(['Ticket', 'Outcome', 'Epic', 'Release', 'Points', 'Hard prerequisites', 'Initial state'],
            ([link(t.key), t.title, link(t.parent), t.release, t.points,
              ', '.join('CS-'+d for d in t.deps) or '—', t.status] for t in tickets.values())) + """

## Unestimated records

""" + '\n'.join(f'- {link(k)} · {records[k][0]}' for k in ('CS-007', 'DISC-P2', 'DISC-P3'))
    yield 'epics.md', """# Epic catalogue

Containers have no separate estimate. The child list defines scope. External prerequisites apply to the relevant child only. Complete an Epic when each child has independent review and evidence and its applicable release checks have been reconciled.

""" + '\n\n'.join(f'## {link(k)} · {r[0]}\n\n' + r[1].split('## Completion criteria')[0].replace('# Objective\n\n', '').replace('## ', '### ').strip()
                   for k, r in records.items() if k.startswith('EPIC'))
    data = []
    for q, pp in phases.items():
        for p in pp:
            desc, checks, method, evidence = matrix[q, p]
            owners = index.get((q, p), [])
            refs = '<br>'.join(tickets[i].parent+' · '+link('CS-'+i) for i in owners)
            state = 'Blocked' if owners and all(i in decisions for i in owners) else 'Planned'
            data.append([q, p, desc, refs or link('DISC-'+p), ', '.join(checks) or 'Future review',
                         method+' · '+evidence if owners else 'Reassess before selection',
                         state if owners else 'Deferred'])
    yield 'requirements-traceability.md', """# Requirements to delivery evidence

[CS-002](../requirements/decisions.md) sets priority. The [release matrix](../releases/requirements-traceability.md) supplies the increment, method and expected evidence. Apply only the indicated phase of a shared method. Each linked ticket adds its own measurable conditions. Multiple owners contribute different parts. See the second table for the ticket responsible for each named verification, including cross-cutting checks.

**Planned** includes Ready and work with upstream prerequisites. **Blocked** here means every directly mapped ticket awaits a decision. Check the [ticket list](product-backlog.md) for partial blocks. **Implemented** requires a reviewed change. **Verified** requires observed evidence against that revision. Neither is inferred from prototype results. **Deferred** points to discovery under the [future boundaries](../releases/future-backlog.md).

""" + table(['Q', 'Release', 'Increment', 'Epic and Issue', 'Check', 'Method and expected evidence', 'State'], data) + """

## Verification and design index

Use only the applicable steps of a scenario in each release. P0 can use an offline fixture without implementing the P1 deadline worker. D references concern approved behaviour. ADR links in the Issues identify proposals. S and UX references describe simulation cases to port or repeat on the actual application.

""" + table(['Reference', 'P0 work', 'P1 work'],
            ([r, *[', '.join(link('CS-'+i) for i in index.get((r, p), [])) or '—' for p in ('P0','P1')]]
             for r in sorted(other | (debt & {r for r,p in index}))))
    sums = []
    for e in epics.values():
        kids = children(e)
        pts = [sum(t.points for t in kids if t.release == p) for p in ('P0','P1')]
        sums.append([link('EPIC-'+e.id), e.title, len(kids), *pts, sum(pts)])
    total = [sum(r[j] for r in sums) for j in range(2, 6)]
    assert total[-1] == sum(t.points for t in tickets.values()) == sum(total[1:3])
    yield 'estimation.md', """# Relative estimates

Size one independently reviewable change including tests, review evidence and documentation. One point covers a small known change, two a bounded task with few dependencies, three a standard tested slice and five integration or non-trivial edge cases. Re-examine eight for separation and document any exception. Split thirteen before selection. No eight or thirteen remains. Re-estimate if compatibility, contract or owner decisions change the work. Points imply neither hours nor capacity.

Each implementation contributes once. Exclude Epic containers, CS-007, discovery, completed work and CS-006 itself. P1 totals cover additions only. CS-011 separates startup safety and client repairs into prerequisites. CS-012 leaves full five-job enforcement to CS-084. Angular majors have individual rollback points. The [review split](dependencies.md) separates browser parity, automated and manual accessibility, HTTP and SignalR load, integrated qualification and client budgets. Azure staging and observed cost have separate evidence windows.

""" + table(['Epic', 'Area', 'Tickets', 'P0', 'P1', 'Points'], sums + [['Total','All',*total]]) + '\n\n' + table(
        ['Release','1 pt','2 pts','3 pts','5 pts','8 pts','13 pts'],
        ([p, *[sum(t.release == p and t.points == n for t in tickets.values()) for n in (1,2,3,5,8,13)]] for p in ('P0','P1')))


def documentation_links(body):
    links = re.findall(r'\]\((' + re.escape(base) + r'/blob/[^)]+)\)', body)
    for url in links:
        assert url.startswith(docs), url
        path = (root.parent / url.removeprefix(docs)).resolve()
        assert path.is_relative_to(root.parent) and path.is_file(), url
    return links


if __name__ == '__main__':
    if not __debug__:
        sys.exit('Use normal Python without optimisation so assertions run')
    draft = sys.argv[1:] == ['--draft']
    if not draft:
        assert set(mapping) == set(records), 'Incomplete Issue mapping'
    links = [url for record in records.values() for url in documentation_links(record[1])]
    print(len(links), 'documentation links checked against proposed tree')
    assert set(decisions) <= tickets.keys() and not ready.intersection(decisions)
    assert ready <= {t.id for t in tickets.values() if not t.deps}
    assert debt <= {r for r, p in index}
    for t in tickets.values():
        headings = re.findall(r'^## (.+)$', records[t.key][1], re.M)
        assert headings == [
            'Type', 'Epic', 'Release', 'Story Points',
            'User Story' if t.type == 'story' else 'Engineering objective',
            'Requirement References', 'Scope', 'Out of Scope', 'Dependencies',
            'Acceptance Criteria', 'Implementation Tasks', 'Testing Requirements',
            'Evidence Required', 'Definition of Done', 'Suggested Branch', 'Related Documentation'
        ], t.key
        assert all(len(v) > 25 for v in (t.success, t.boundary, t.proof)), t.key
    assert sys.argv[1:] in ([], ['--render'], ['--draft'])
    for name, content in generate():
        target = root / name
        if draft:
            continue
        if '--render' in sys.argv:
            target.write_text(content.rstrip()+'\n', encoding='utf8')
        else:
            assert target.read_text(encoding='utf8') == content.rstrip()+'\n', name
    print(len(phases), 'decisions', Counter(p for q, p in increments), len(other), 'design and verification IDs')
    print(len(epics), 'epics', len(order), 'tickets', sum(len(t.deps) for t in tickets.values()), 'acyclic edges')
    print(len(records), 'Issue drafts', len(mapping), 'unique mapped URLs', Counter(t.status for t in tickets.values()))
    print('Points', {p: sum(t.points for t in tickets.values() if t.release == p) for p in ('P0','P1')})
