"""No Docker access. Exercise the same checks used before a stop or removal."""
import json
import unittest
from unittest.mock import patch

import local


class LocalChecks(unittest.TestCase):
    def setUp(self):
        marker = "cs123456789abc"
        self.state = dict(marker=marker, cid="c" * 64)
        self.info = {
            "Id": self.state["cid"], "Name": "/" + marker, "Mounts": [],
            "Config": {"Hostname": marker, "Image": local.COMPOSE.read_text().split("image: ")[1].splitlines()[0],
                       "Labels": {"com.docker.compose.project": marker, "com.docker.compose.service": "sql"}},
            "HostConfig": {"NetworkMode": "bridge", "PortBindings": {"1433/tcp": [{"HostIp": "127.0.0.1"}]}}
        }

    def inspect(self):
        with patch.object(local, "run", return_value=json.dumps([self.info])):
            return local.inspect(self.state)

    def test_only_named_fixture(self):
        self.assertEqual(self.inspect(), self.info)
        for key, unsafe in (("Id", "d" * 64), ("Name", "/legacy"), ("Mounts", ["other-volume"])):
            with self.subTest(key=key), patch.dict(self.info, {key: unsafe}), self.assertRaises(SystemExit):
                self.inspect()

    def test_broad_bind(self):
        self.info["HostConfig"]["PortBindings"]["1433/tcp"][0]["HostIp"] = "0.0.0.0"
        with self.assertRaises(SystemExit):
            self.inspect()

    def test_arbitrary_destination(self):
        self.state["marker"] = "production"
        with self.assertRaises(SystemExit):
            self.inspect()


if __name__ == "__main__":
    unittest.main()
