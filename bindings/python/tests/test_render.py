"""The tests of an installed wheel, which bindings/python/test.sh runs. They need nothing but Python."""

import importlib.metadata
import importlib.resources
import json
import os
import subprocess
import sys
import threading
import unittest
from datetime import datetime, timezone
from pathlib import Path

import splash_the_musical as stm
from splash_the_musical import _native

FLOWCHART = "flowchart TD\n  A[Start] --> B[End]\n"
BROKEN = "flowchart TD\n  A[Start --> B{\n"
REPOSITORY = Path(__file__).resolve().parents[3]


def probe(name):
    text = (REPOSITORY / os.environ["STM_APP_PROBE_DIR"] / name).read_text(encoding="utf-8")
    return text.removesuffix("\n").split("\n")


class DrawingTests(unittest.TestCase):
    def test_every_diagram_of_the_probe_is_dotnets(self):
        sources = [line.replace("\\\\", "\0").replace("\\n", "\n").replace("\0", "\\") for line in probe("sources.txt")]
        self.assertGreater(len(sources), 5)
        for output, file in (("stylesheet", "dotnet.txt"), ("attributes", "dotnet-attributes.txt")):
            expected = probe(file)
            self.assertEqual(len(sources), len(expected))
            for source, svg in zip(sources, expected):
                with self.subTest(output=output, source=source):
                    self.assertEqual(svg, stm.render_svg(source, output=output).replace("\n", "\\n"))

    def test_text_outside_ascii_is_kept(self):
        self.assertIn("Größe 😀 日本", stm.render_svg("flowchart TD\n  A[Größe 😀 日本]\n"))

    def test_render_gives_the_warnings(self):
        self.assertEqual((), stm.render(FLOWCHART).diagnostics)
        drawn = stm.render("%% @look nosuch\n" + FLOWCHART)
        self.assertTrue(drawn.svg.startswith("<svg "))
        self.assertEqual(["warning"], [item.severity for item in drawn.diagnostics])


class OptionTests(unittest.TestCase):
    def test_each_option_reaches_the_drawing(self):
        groups = "flowchart TD\n  subgraph one [One]\n    A --> B\n  end\n  B --> C\n"
        document = 'json\n{"a":{"b":1},"c":{"d":2}}'
        gantt = "gantt\n  dateFormat YYYY-MM-DD\n  Task :a, 2024-01-01, 30d\n"
        for source, options in (
            (FLOWCHART, {"svg_id": "first"}),
            (FLOWCHART, {"output": "attributes"}),
            (FLOWCHART, {"look": "calm"}),
            (gantt, {"look": "mermaid"}),
            (FLOWCHART, {"look": "mermaid", "site_config": {"theme": "forest"}}),
            (groups, {"collapsed_groups": ["one"]}),
            (groups, {"collapsed_groups": iter(("one",))}),
            (document, {"open_rows": []}),
            (gantt, {"now": datetime(2024, 1, 10, tzinfo=timezone.utc)}),
        ):
            with self.subTest(options=options):
                self.assertNotEqual(stm.render_svg(source), stm.render_svg(source, **options))

    def test_a_wrong_option_is_a_value_error(self):
        for options, message in (
            ({"look": "nosuch"}, "No look is named 'nosuch'."),
            ({"svg_id": "1 a"}, "The SVG id '1 a' is not a CSS identifier."),
            ({"output": "png"}, "The option 'output' is not 'stylesheet' or 'attributes'."),
            ({"now": datetime(2024, 1, 10)}, "now has no time zone. Give it one, such as datetime.now(timezone.utc)."),
        ):
            with self.subTest(options=options):
                with self.assertRaises(ValueError) as caught:
                    stm.render_svg(FLOWCHART, **options)
                self.assertNotIsInstance(caught.exception, stm.DiagramError)
                self.assertEqual(message, str(caught.exception))

    def test_one_string_is_not_a_list(self):
        with self.assertRaises(TypeError):
            stm.render_svg(FLOWCHART, collapsed_groups="one")

    def test_a_data_set_may_be_a_value(self):
        calls = []
        original = stm.draw
        stm.draw = lambda source, options: calls.append(json.loads(options)) or original(source, "")
        try:
            stm.render(FLOWCHART, data={"text": "- a", "rows": [{"a": 1}]})
        finally:
            stm.draw = original
        self.assertEqual({"data": {"text": "- a", "rows": '[{"a": 1}]'}}, calls[0])


class ErrorTests(unittest.TestCase):
    def test_a_broken_diagram_gives_its_place(self):
        with self.assertRaises(stm.DiagramError) as caught:
            stm.render_svg(BROKEN)
        error = caught.exception
        self.assertEqual(2, error.line)
        self.assertGreater(error.column, 1)
        self.assertTrue(str(error).startswith(f"2:{error.column}: {error.message[:20]}"))
        self.assertEqual("error", error.diagnostics[0].severity)

    def test_a_column_counts_characters(self):
        columns = []
        for letter in "é", "😀":
            with self.assertRaises(stm.DiagramError) as caught:
                stm.render_svg(f"flowchart TD\n  A[{letter * 3}] --> B[Start --> C{{\n")
            columns.append(caught.exception.column)
        self.assertEqual(columns[0], columns[1])

    def test_text_that_is_no_diagram_is_an_error(self):
        for source in "", "no diagram":
            with self.subTest(source=source), self.assertRaises(stm.DiagramError):
                stm.render_svg(source)

    def test_a_missing_library_names_the_platforms(self):
        script = (
            "import splash_the_musical._native as native\n"
            "native.__file__ = 'nowhere/_native.py'\n"
            "native.draw('flowchart TD', '')"
        )
        done = subprocess.run([sys.executable, "-I", "-c", script], capture_output=True, text=True)
        self.assertNotEqual(0, done.returncode)
        self.assertIn("has wheels for Windows, macOS and Linux with glibc", done.stderr)


class ProcessTests(unittest.TestCase):
    def test_an_import_does_not_load_the_library(self):
        script = "import splash_the_musical._native as native; print(native._library.cache_info().currsize)"
        done = subprocess.run([sys.executable, "-I", "-c", script], capture_output=True, text=True, check=True)
        self.assertEqual("0", done.stdout.strip())

    def test_many_threads_draw_at_once(self):
        expected = stm.render_svg(FLOWCHART)
        wrong = []

        def work():
            for _ in range(100):
                if stm.render_svg(FLOWCHART) != expected:
                    wrong.append(1)
                try:
                    stm.render_svg(BROKEN)
                    wrong.append(1)
                except stm.DiagramError:
                    pass

        threads = [threading.Thread(target=work) for _ in range(8)]
        for thread in threads:
            thread.start()
        for thread in threads:
            thread.join()
        self.assertEqual([], wrong)

    @unittest.skipUnless(hasattr(os, "fork"), "Windows has no fork.")
    def test_a_process_forked_after_a_render_draws(self):
        """As a web server's workers do when the server drew before it forked. A hang ends at the timeout."""
        script = (
            "import os, sys, splash_the_musical as stm\n"
            f"source = {FLOWCHART!r}\n"
            "first = stm.render_svg(source)\n"
            "child = os.fork()\n"
            "if child == 0:\n"
            "    os._exit(0 if all(stm.render_svg(source) == first for _ in range(2000)) else 3)\n"
            "sys.exit(os.waitstatus_to_exitcode(os.waitpid(child, 0)[1]))\n"
        )
        done = subprocess.run([sys.executable, "-I", "-W", "ignore", "-c", script], timeout=120)
        self.assertEqual(0, done.returncode)

    @unittest.skipUnless(sys.platform != "win32", "Windows has no resource module.")
    def test_memory_does_not_grow_with_each_render(self):
        """10,000 renders that kept their SVG and report would hold over 200 MB."""
        script = (
            "import resource, sys, splash_the_musical as stm\n"
            f"source, broken = {FLOWCHART!r}, {BROKEN!r}\n"
            "def draw(times):\n"
            "    for _ in range(times):\n"
            "        size = len(stm.render_svg(source))\n"
            "        try: stm.render_svg(broken)\n"
            "        except stm.DiagramError: pass\n"
            "    return size, resource.getrusage(resource.RUSAGE_SELF).ru_maxrss // (1 << 20 if sys.platform == 'darwin' else 1 << 10)\n"
            "before = draw(2000)[1]\n"
            "size, after = draw(10000)\n"
            "print(size, after - before)\n"
        )
        done = subprocess.run([sys.executable, "-I", "-c", script], capture_output=True, text=True, check=True)
        size, grown = map(int, done.stdout.split())
        self.assertGreater(size * 10_000, 200 << 20)
        self.assertLess(grown, 100)


class PackageTests(unittest.TestCase):
    def test_the_library_and_the_package_have_one_version(self):
        version = _native._library().stm_version
        version.restype = _native.ctypes.c_char_p
        self.assertEqual(importlib.metadata.version("splash-the-musical"), version().decode())

    def test_the_wheel_holds_its_types_and_licences(self):
        package = importlib.resources.files("splash_the_musical")
        self.assertTrue((package / "py.typed").is_file())
        for name in "LICENSE", "THIRD-PARTY-NOTICES.md", "DOTNET-THIRD-PARTY-NOTICES.txt":
            self.assertGreater(len((package / "licenses" / name).read_text(encoding="utf-8")), 500)


if __name__ == "__main__":
    unittest.main()
