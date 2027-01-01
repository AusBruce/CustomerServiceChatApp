import unittest


class IsolatedControl(unittest.TestCase):
    def test_expected_failure(self):
        self.fail("CS-012 isolated assertion control")
