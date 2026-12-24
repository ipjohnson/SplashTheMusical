using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Mockups;

/// <summary><see cref="MockupWriter"/>'s canonical form, and the round trip of every source of <c>corpus/mockup</c> and its html twins.</summary>
public class MockupWriterTests
{
	[VerifyTest]
	public void EveryCorpusSourceRoundTripsWithTheSamePicture()
	{
		var problems = new List<string>();
		string[] sources = [.. Directory.GetFiles(Repository.Resolve("corpus/mockup"), "*.mockup"), .. Directory.GetFiles(Repository.Resolve("corpus/mockup/html"), "*.mockup")];
		Array.Sort(sources, StringComparer.Ordinal);
		foreach (var file in sources)
		{
			var name = Path.GetRelativePath(Repository.Resolve("corpus/mockup"), file);
			var document = (MockupDocument)Mockup.Default.Parse(File.ReadAllText(file));
			var written = Mockup.Default.Write(document);
			if (!Mockup.Default.TryParse(written, out var parsed, out var diagnostics))
			{
				problems.Add($"{name}: the written text does not parse: {string.Join("; ", diagnostics)}\n{written}");
				continue;
			}

			var again = (MockupDocument)parsed!;
			if (DocumentDump.FirstDifference(DocumentDump.Lines(document), DocumentDump.Lines(again)) is { } difference)
			{
				problems.Add($"{name}: the written text gives another document\n{difference}\n{written}");
			}

			if (Mockup.Default.Write(again) != written)
			{
				problems.Add($"{name}: writing the written text's document gives other text\n{written}");
			}

			var states = new List<string?> { null };
			states.AddRange(document.States.ConvertAll(s => (string?)s.Name));
			foreach (var state in states)
			{
				var options = new RenderOptions { State = state };
				if (Mockup.Default.RenderSvg(document, options) != Mockup.Default.RenderSvg(again, options))
				{
					problems.Add($"{name}: the written text draws another SVG in the state {state ?? "(every state)"}\n{written}");
				}
			}
		}

		sources.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join("\n\n", problems)}");
	}

	[VerifyTest]
	public void WritesTheBodysKeysInTheDesignsOrderAndEachElementOnOneLine()
	{
		const string Source = """
			---
			title: Plans
			---
			mockup
			states: [Empty, In Review]
			canvas: {height: 300, width: 720}
			preset: none
			style: |
			  .a { gap: 4px }

			  p { color: red }
			body:
			  - div#main.board.wide:
			      - p: { text: Shown, in: [Empty, In Review] }
			      - icon: mdi:magnify
			      - icon.big: { name: search, style: "width: 40px" }
			  - .overlay:
			      in: In Review
			      class: dim
			      children:
			        - h3: 'Due: tomorrow'
			        - input: { type: checkbox, checked: true }
			        - input: { placeholder: Name, value: Ada, type: text }
			        - img: { alt: "" }
			  - hr
			  - p: ""
			  - div:
			""";

		var written = Mockup.Default.Write(Mockup.Default.Parse(Source));

		Mockup.Default.Write(Mockup.Default.Parse(written)).Should().Be(written);
		LineAssert.Equal(
			written.Split('\n'),
			"---",
			"title: Plans",
			"---",
			"mockup",
			"body:",
			"  - div#main.board.wide:",
			"      - p: { text: Shown, in: [Empty, In Review] }",
			"      - icon: mdi:magnify",
			"      - icon.big: { style: \"width: 40px\", name: search }",
			"  - .overlay.dim:",
			"      in: In Review",
			"      children:",
			"        - h3: \"Due: tomorrow\"",
			"        - input: { type: checkbox, checked: true }",
			"        - input: { value: Ada, placeholder: Name, type: text }",
			"        - img: { alt: \"\" }",
			"  - hr:",
			"  - p: \"\"",
			"  - div:",
			"style: |",
			"  .a { gap: 4px }",
			"",
			"  p { color: red }",
			"preset: none",
			"canvas: { width: 720, height: 300 }",
			"states: [Empty, In Review]",
			"");
	}

	[VerifyTest]
	public void LeavesOutTheKeysThatHoldTheirDefaults() =>
		Mockup.Default.Write(Mockup.Default.Parse("mockup\npreset: wireframe\ncanvas: { width: 800 }\nstyle: \"\"\nbody: []\n"))
			.Should().Be("mockup\nbody: []\n");

	[VerifyTest]
	[Row("", false)]
	[Row("Due: tomorrow", false)]
	[Row("Ends with:", false)]
	[Row("a #b", false)]
	[Row("[x]", false)]
	[Row("{x}", false)]
	[Row("*x", false)]
	[Row("&x", false)]
	[Row("!x", false)]
	[Row("|x", false)]
	[Row(">x", false)]
	[Row("%x", false)]
	[Row("@x", false)]
	[Row("`x`", false)]
	[Row("- x", false)]
	[Row("? x", false)]
	[Row("'x'", false)]
	[Row("\"x\"", false)]
	[Row(" lead", false)]
	[Row("trail ", false)]
	[Row("a\tb", false)]
	[Row("-", false)]
	[Row("1.50", true)]
	[Row("true", true)]
	[Row("null", true)]
	[Row("~", true)]
	[Row("a#b", true)]
	[Row("mdi:magnify", true)]
	[Row("-x", true)]
	[Row("x, y", true)]
	[Row("Numbers 1,204 and 42% and $40.", true)]
	public void WritesATextPlainOnlyWhenYamlReadsItBack(string text, bool plain)
	{
		MockupWriter.IsPlain(text, flow: false).Should().Be(plain);
		var written = Mockup.Default.Write(new MockupDocument { Body = [new MockupElement { Tag = "p", Text = text }] });

		written.Should().Be(plain ? $"mockup\nbody:\n  - p: {text}\n" : $"mockup\nbody:\n  - p: \"{Escaped(text)}\"\n");
		var again = (MockupDocument)Mockup.Default.Parse(written);
		again.Body[0].Text.Should().Be(text);
	}

	[VerifyTest]
	[Row("a\nb", "  - pre: |-\n      a\n      b\n")]
	[Row("def f():\n    return 1\n\nf()\n", "  - pre: |\n      def f():\n          return 1\n\n      f()\n")]
	[Row("a\n\n", "  - pre: |+\n      a\n\n")]
	[Row("  indented\nb", "  - pre: \"  indented\\nb\"\n")]
	[Row("a\n  \nb", "  - pre: \"a\\n  \\nb\"\n")]
	public void WritesATextOfLinesAsABlockScalarWhereItReadsBack(string text, string element)
	{
		var written = Mockup.Default.Write(new MockupDocument { Body = [new MockupElement { Tag = "pre", Text = text }] });

		written.Should().Be($"mockup\nbody:\n{element}");
		((MockupDocument)Mockup.Default.Parse(written)).Body[0].Text.Should().Be(text);
	}

	[VerifyTest]
	public void WritesTheTextOfANestedElementAsABlockScalarAtItsDepth()
	{
		const string Source = "mockup\nbody:\n  - pre:\n      - code: |\n          name    status\n            editor  ok\n";

		var written = Mockup.Default.Write(Mockup.Default.Parse(Source));

		written.Should().Be(Source);
	}

	[VerifyTest]
	[Row("x, y")]
	[Row("[x]")]
	[Row("a}")]
	[Row("a{b")]
	public void QuotesAFlowIndicatorInTheFlowStyle(string text)
	{
		MockupWriter.IsPlain(text, flow: true).Should().BeFalse();
		var document = new MockupDocument { Body = [new MockupElement { Tag = "input", Value = text, Placeholder = text }] };

		var again = (MockupDocument)Mockup.Default.Parse(Mockup.Default.Write(document));

		again.Body[0].Value.Should().Be(text);
		again.Body[0].Placeholder.Should().Be(text);
	}

	[VerifyTest]
	[Row("%%{x1", "\"%%\\u007Bx1\"")]
	[Row("a %%{init: {}}%%", "\"a %%\\u007Binit: {}}%%\"")]
	[Row("%%%{x", "\"%%%\\u007Bx\"")]
	[Row("a\n%%{x", "\"a\\n%%\\u007Bx\"")]
	public void EscapesTheBraceOfATextThatWouldReadAsADirective(string text, string quoted)
	{
		MockupWriter.IsPlain(text, flow: false).Should().BeFalse();
		var css = $"/* {text} */\n.a {{ gap: 4px }}";
		var document = new MockupDocument
		{
			StyleText = css,
			States = [new MockupState(text, "s")],
			Body = [new MockupElement { Tag = "pre", Text = text }, new MockupElement { Tag = "input", Value = text, Placeholder = text, In = ["s"] }],
		};

		var written = Mockup.Default.Write(document);

		written.Should().NotContain("%%{");
		written.Should().Contain(quoted);
		var again = (MockupDocument)Mockup.Default.Parse(written);
		again.Directives.Should().BeEmpty();
		again.StyleText.Should().Be(css);
		again.States[0].Name.Should().Be(text);
		again.Body[0].Text.Should().Be(text);
		again.Body[1].Value.Should().Be(text);
		again.Body[1].Placeholder.Should().Be(text);
	}

	[VerifyTest]
	[Row(".a { gap: 4px }", "style: |-")]
	[Row(".a { gap: 4px }\n", "style: |")]
	[Row(".a { gap: 4px }\n\n\n", "style: |+")]
	[Row("\t.a { gap: 4px }\n", "style: |")]
	[Row("  .a { gap: 4px }\n", "style: \"  .a { gap: 4px }\\n\"")]
	[Row("\n.a { gap: 4px }\n", "style: \"\\n.a { gap: 4px }\\n\"")]
	[Row(".a { gap: 4px }\n  \n.b { gap: 2px }\n", "style: \".a { gap: 4px }\\n  \\n.b { gap: 2px }\\n\"")]
	[Row("\n", "style: \"\\n\"")]
	public void WritesTheStyleAsABlockScalarWhereItReadsBack(string css, string header)
	{
		var document = new MockupDocument { StyleText = css };

		var written = Mockup.Default.Write(document);

		written.Split('\n').Should().Contain(header);
		((MockupDocument)Mockup.Default.Parse(written)).StyleText.Should().Be(css);
	}

	[VerifyTest]
	[Row(720, "720")]
	[Row(0.5, "0.5")]
	[Row(0.000015, "0.000015")]
	[Row(100_000, "100000")]
	public void WritesTheCanvasInTheDigitsTheParserReads(double width, string written)
	{
		var text = Mockup.Default.Write(new MockupDocument { CanvasWidth = width });

		text.Should().Contain($"canvas: {{ width: {written} }}");
		((MockupDocument)Mockup.Default.Parse(text)).CanvasWidth.Should().Be(width);
	}

	[VerifyTest]
	public void RefusesAnElementInAStateTheDocumentLacks()
	{
		var document = new MockupDocument { Body = [new MockupElement { Tag = "p", In = ["gone"] }] };

		Throws<ArgumentException>(() => Mockup.Default.Write(document)).Message.Should().Contain("'gone'");
	}

	[VerifyTest]
	public void WritesTheStatesBesideAnInThatQuotesThem()
	{
		var states = new List<MockupState> { new("Dialog: open", "dialog-open"), new("a, b", "a-b") };
		var document = new MockupDocument
		{
			States = states,
			Body = [new MockupElement { Tag = "p", Text = "x", In = ["dialog-open"] }, new MockupElement { Tag = "p", In = ["dialog-open", "a-b"] }],
		};

		var written = Mockup.Default.Write(document);

		written.Should().Contain("  - p: { text: x, in: \"Dialog: open\" }\n  - p: { in: [\"Dialog: open\", \"a, b\"] }\n");
		written.Should().EndWith("states: [\"Dialog: open\", \"a, b\"]\n");
		var again = (MockupDocument)Mockup.Default.Parse(written);
		again.Body[1].In.Should().Equal(["dialog-open", "a-b"]);
	}

	private static string Escaped(string text) =>
		text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal).Replace("\t", "\\t", StringComparison.Ordinal);
}
