"""Pure checks shared by live verification and offline regression tests."""
import re
from datetime import datetime
from zoneinfo import ZoneInfo


def check_forecast(planned, points, earlier, expected):
    assert earlier.keys().isdisjoint(planned)
    assert sum(points[k] for k in planned) == expected
    for sprint_number in set(planned.values()):
        assert sum(points[k] for k, n in planned.items() if n == sprint_number) <= 7


def transitions(text, initial, base, lookup, delivery, deps=None, earlier=None, accepted_at=None):
    allowed = {'Backlog': {'Ready', 'Blocked'}, 'Ready': {'In Progress', 'Blocked'},
               'In Progress': {'In Review', 'Blocked'}, 'In Review': {'In Progress', 'Blocked', 'Done'},
               'Blocked': {'Ready'}}
    status = initial.copy()
    log = text.split('## Status transitions\n', 1)[1].split('\n## ', 1)[0]
    previous = None
    for row in log.splitlines():
        if not row.startswith('| CS-'):
            continue
        key, old, new, evidence = map(str.strip, row.strip('|').split('|'))
        assert delivery and key in initial and status[key] == old, row
        stamp, _, proof = evidence.partition(' · ')
        when = datetime.fromisoformat(stamp)
        assert when.tzinfo and when.utcoffset() == when.astimezone(ZoneInfo('Australia/Melbourne')).utcoffset()
        assert (previous is None or previous <= when) and proof.strip() not in ('', '—'), row
        previous = when
        # A later acceptance in another phase cannot clear a historical dependency.
        waiting = [d for d in (deps or {}).get(key, [])
                   if status.get(d, (earlier or {}).get(d)) != 'Done'
                   or (accepted_at is not None and d in accepted_at and accepted_at[d] > when)]
        if waiting and new in ('In Progress', 'In Review'):
            assert re.search(r"\bprovisional\b", proof, re.I), row
            assert all(re.search(r"\b" + re.escape(d) + r"\b", proof) for d in waiting), row
        if old == 'Backlog' and new == 'In Progress':
            assert waiting, row
        else:
            assert new in allowed.get(old, set()), row
        if new in ('In Review', 'Done'):
            pr = re.search(re.escape(base) + r'/pull/(\d+)', proof)
            assert pr, row
            if new == 'Done':
                assert not waiting, row
                info = lookup(pr[1])
                assert info['merged'] and info['baseRefName'] == 'main', row
                assert info['mergeCommit']['oid'] in proof, row
                assert re.search(r'\b' + key + r'\b', info['headRefName'] + ' ' + info['title']), row
                if accepted_at is not None:
                    accepted_at[key] = when
        status[key] = new
    return status


def totals(text, selected, status, base):
    rows = re.findall(r'^\| \[(CS-\d+)\]\(([^)]+)\) \| (\d+) \| ([^|]+) \|', text, re.M)
    assert len(rows) == len(selected)
    assert {k: (url, int(n), s) for k, url, n, s in rows} == {
        k: (f'{base}/issues/{i}', n, status[k]) for k, (i, n) in selected.items()}
    earned = sum(selected[k][1] for k, s in status.items() if s == 'Done')
    assert re.findall(r'^\| (\d+) \| (\d+) \| (\d+) \| (\d+) \| (\d+) \| (\d+) \|$', text, re.M) == [
        ('7', '0', '0', '7', str(earned), str(7-earned))]
