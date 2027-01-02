from contextlib import nullcontext, redirect_stdout
import io
import unittest
from unittest.mock import patch

from smoke_api import upgrade, wait_for_shutdown


class UpgradeTests(unittest.TestCase):
    def simulate(self, changed):
        history = [{'id': 1, 'content': 'upgrade'}]
        replies = [None, None, {'token': 'prior'}, history[0], history, changed,
                   {'token': 'fresh'}, history, None]
        with patch('smoke_api.wait_for_shutdown'), patch('smoke_api.host', return_value=nullcontext()) as launch, \
                patch('smoke_api.request', side_effect=replies) as request:
            with redirect_stdout(io.StringIO()):
                upgrade(None)
        self.assertEqual([c.args[1] for c in launch.call_args_list],
                         ['scripts/prior_launcher.py', 'scripts/local.py'])
        self.assertEqual([request.call_args_list[i].kwargs['token'] for i in [5, 7]], ['prior', 'fresh'])
        self.assertEqual(request.call_args.kwargs['expected'], 403)

    def test_compares_both_sessions(self):
        self.simulate([{'id': 1, 'content': 'upgrade'}])

    def test_missing_or_changed_history_fails(self):
        for response in ([], [{'id': 1, 'content': 'changed'}]):
            with self.assertRaises(SystemExit):
                self.simulate(response)

    def test_old_listener_cannot_satisfy_second_check(self):
        with patch('smoke_api.request'), patch('smoke_api.time.sleep'), self.assertRaises(SystemExit):
            wait_for_shutdown(None)
