import unittest
from delivery import check_forecast, transitions, totals


class Delivery(unittest.TestCase):
    def check(self, rows, deps=None, **changes):
        info = dict(merged=True, baseRefName='main', title='CS-009 CS-015',
                    headRefName='docs/guide', mergeCommit={'oid': 'abc'})
        log = '## Status transitions\n' + ''.join(
            f'| {k} | {a} | {b} | 2027-01-01T12:00:00+11:00 · {proof} |\n'
            for k, a, b, proof in rows)
        return transitions(log, dict.fromkeys(['CS-009', 'CS-015'], 'Ready'),
                           'repo', lambda _: info | changes, True, deps)

    start = [(k, 'Ready', 'In Progress', 'started') for k in ('CS-009', 'CS-015')]
    review = [(k, 'In Progress', 'In Review', 'repo/pull/1') for k in ('CS-009', 'CS-015')]
    done = [('CS-009', 'In Review', 'Done', 'repo/pull/1 abc')]

    def test_forecasts_preserve_earlier_work_totals_and_capacity(self):
        planned = {'CS-016': 6, 'CS-017': 7}
        points = {'CS-016': 5, 'CS-017': 3}
        earlier = {'CS-015': 'Done'}
        check_forecast(planned, points, earlier, 8)
        self.assertRaises(AssertionError, check_forecast, planned, points, earlier, 7)
        self.assertRaises(AssertionError, check_forecast, planned, points, {'CS-016': 'Done'}, 8)
        self.assertRaises(AssertionError, check_forecast, dict.fromkeys(planned, 6), points, earlier, 8)

    def test_later_acceptance_does_not_rewrite_provisional_work(self):
        accepted = {}
        info = dict(merged=True, baseRefName='main', title='CS-011',
                    headRefName='tests', mergeCommit={'oid': 'abc'})
        first = ('## Status transitions\n'
                 '| CS-011 | In Review | Done | 2027-01-01T23:00:00+11:00 · repo/pull/1 abc |')
        earlier = transitions(first, {'CS-011': 'In Review'}, 'repo', lambda _: info,
                              True, accepted_at=accepted)
        second = ('## Status transitions\n'
                  '| CS-016 | Backlog | In Progress | 2027-01-01T22:00:00+11:00 · Provisional CS-011 |')
        args = ({'CS-016': 'Backlog'}, 'repo', None, True, {'CS-016': ['CS-011']}, earlier, accepted)
        self.assertEqual(transitions(second, *args), {'CS-016': 'In Progress'})
        self.assertRaises(AssertionError, transitions, second.replace('Provisional', 'Started'), *args)
        self.assertRaises(AssertionError, transitions, second.replace('22:00', '23:01'), *args)
        premature = second.replace('Backlog | In Progress', 'In Review | Done').replace(
            'Provisional CS-011', 'repo/pull/2 def')
        self.assertRaises(AssertionError, transitions, premature, {'CS-016': 'In Review'}, 'repo',
                          lambda _: dict(info, title='CS-016', mergeCommit={'oid': 'def'}), *args[3:])

    def test_grouped(self):
        self.assertEqual(self.check(self.start+self.review+self.done),
                         {'CS-009': 'Done', 'CS-015': 'In Review'})

    def test_invalid(self):
        for rows in [self.review, self.start*2, self.start+self.done,
                     self.start+[('CS-009', 'In Progress', 'In Review', 'missing PR')]]:
            self.assertRaises(AssertionError, self.check, rows)
        for change in [dict(merged=False), dict(baseRefName='stack'), dict(title='CS-0090'),
                       dict(mergeCommit={'oid': 'def'})]:
            self.assertRaises(AssertionError, self.check, self.start+self.review+self.done, **change)

    def test_stack(self):
        deps = {'CS-009': ['CS-015']}
        self.assertRaises(AssertionError, self.check, self.start, deps)
        rows = [(k, a, b, 'Provisional CS-015 '+p) for k, a, b, p in self.start+self.review]
        self.check(rows, deps)
        for wrong in ['Provisional CS-0150', 'nonprovisional CS-015']:
            invalid = [(k, a, b, p.replace('Provisional CS-015', wrong)) for k, a, b, p in rows]
            self.assertRaises(AssertionError, self.check, invalid, deps)
        self.assertRaises(AssertionError, self.check, rows+self.done, deps)

    def test_arithmetic_and_identity(self):
        sample = '| [CS-009](repo/issues/25) | 7 | Ready |\n| 7 | 0 | 0 | 7 | 0 | 7 |'
        args = ({'CS-009': (25, 7)}, {'CS-009': 'Ready'}, 'repo')
        totals(sample, *args)
        for bad in [sample.replace('/25', '/26'), sample.replace('0 | 7 |', '1 | 6 |'), sample+'\n'+sample]:
            self.assertRaises(AssertionError, totals, bad, *args)
