using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>Runs of text inside a line, as docs/mockup.md's Text inside a line gives them: read, laid out, drawn and written back.</summary>
public class MockupRunsTests
{
	private const string Notes = """
		mockup
		preset: none
		canvas: { width: 400 }
		body:
		  - p:
		      - Ship the editor by
		      - strong: Friday
		      - ", then read"
		      - a: { href: /notes, text: the notes }
		      - .
		""";

	[VerifyTest]
	public void ReadsTheRunsOfAParagraph()
	{
		var p = MockupParserTests.Parse(Notes).Body[0];

		(p.Text, p.Children.Count).Should().Be((null, 0));
		var runs = NotNull(p.Runs);
		runs.Select(r => (r.Text, r.Element?.Tag, r.Element?.Text, r.Element?.Href)).Should().Equal(
		[
			("Ship the editor by", null, null, null), (null, "strong", "Friday", null), (", then read", null, null, null),
			(null, "a", "the notes", "/notes"), (".", null, null, null),
		]);
	}

	[VerifyTest]
	public void ReadsRunsInsideARunAndTheFlowForm()
	{
		var document = MockupParserTests.Parse("""
			mockup
			body:
			  - label: [Run, code: mise run check, before you push.]
			  - span:
			      - a: [Read, { strong.warn: more }]
			  - div:
			      - span: one
			      - span: two
			  - div: { text: [{ strong: Bold }], class: x }
			  - h2:
			      - em: Title
			""");

		var label = NotNull(document.Body[0].Runs);
		label.Select(r => r.Element?.Tag ?? r.Text).Should().Equal(["Run", "code", "before you push."]);
		var link = Single(document.Body[1].Children);
		var inner = NotNull(link.Runs);
		(inner[0].Text, inner[1].Element?.Tag, inner[1].Element?.Classes[0], inner[1].Element?.Text).Should().Be(("Read", "strong", "warn", "more"));
		(document.Body[1].Runs, document.Body[2].Runs, document.Body[2].Children.Count).Should().Be((null, null, 2));
		NotNull(document.Body[3].Runs)[0].Element?.Text.Should().Be("Bold");
		NotNull(document.Body[4].Runs)[0].Element?.Tag.Should().Be("em");
	}

	private const string Outside = "'br' is a line break inside a paragraph of runs, such as '- p: [First line, br:, Second line]'. Outside one, give each line an element of its own, such as '- p: First line'.";

	[VerifyTest]
	[Row("mockup\nbody:\n  - p:\n      - Text\n      - div: Box\n", 5, 9, "InvalidElement", "'div' is a box, and a box is not drawn inside a line of text. A run is span, strong, b, em, i, u, s, mark, a, small, code or kbd, and br breaks the line. Give the 'div' a line of its own, or make the parent a '.row' to put boxes side by side.")]
	[Row("mockup\nbody:\n  - p:\n      - Text\n      - strong#late: Late\n", 5, 9, "InvalidElement", "A run has no id, because an animation's target is a box. Give it a class, such as 'strong.late'.")]
	[Row("mockup\nbody:\n  - p:\n      - Text\n      - strong: { text: Late }\n", 5, 19, "InvalidElement", "A run takes no attribute, and 'text' is one. Write its text after its key, such as '- strong: Friday', and style it with a rule, such as 'p strong { color: red }'.")]
	[Row("mockup\nbody:\n  - p:\n      - Text\n      - a: { text: x, style: \"color: red\" }\n", 5, 23, "InvalidElement", "A run takes no attribute but an a's text and href, and 'style' is not one. Style a run with a rule, such as 'p a { color: red }'.")]
	[Row("mockup\nbody:\n  - p:\n      - Text\n      - [x]\n", 5, 9, "InvalidElement", "A run is a text, such as '- Ship the editor by', or one key and its value, such as '- strong: Friday'.")]
	[Row("mockup\nbody:\n  - p:\n      - Ship by\n      - strong: Friday\n      - , then\n", 6, 9, "Yaml", "The text ', then' starts with ',', which YAML keeps for itself, so it needs quotes. Write \", then\".")]
	[Row("mockup\nbody:\n  - p: { text: x, href: /a }\n", 3, 19, "InvalidElement", "'href' is an attribute of a, and not of 'p'.")]
	[Row("mockup\nbody:\n  - br:\n", 3, 5, "InvalidElement", Outside)]
	[Row("mockup\nbody:\n  - div:\n      - strong: One\n      - br:\n", 5, 9, "InvalidElement", Outside)]
	[Row("mockup\nbody:\n  - p: [One, br: Two]\n", 3, 18, "InvalidElement", "A 'br' holds nothing, because it only breaks the line. Write it as '- br:', and put the text after it in a run of its own.")]
	public void WhatALineDoesNotTakeIsAProblemThatSaysWhatToWrite(string source, int line, int column, string code, string message)
	{
		Mockup.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		var problem = diagnostics[0];
		(problem.Severity, problem.Code, problem.Line, problem.Column).Should().Be((DiagnosticSeverity.Error, code, line, column));
		problem.Message.Should().Be(message);
	}

	[VerifyTest]
	public void RunsAreJoinedWithOneSpaceButBeforePunctuationAndAfterAnOpeningBracket()
	{
		var layout = Layout("mockup\nbody:\n  - p:\n      - (see\n      - em: this\n      - \")\"\n      - and\n      - strong: that\n      - \"!\"\n      - a: [Read, { strong: more }]\n      - (\n      - code: x\n");
		var text = layout.Root.Children[0].Children[0];

		layout.Texts.Text(text.Run).Should().Be("(see this) and that! Read more (x");
		layout.Texts.Segments(text.Run).Select(s => (layout.Texts.Text(text.Run).Substring(s.Start, s.Length), s.Owner?.Tag)).Should().Equal(
		[
			("(see ", null), ("this", "em"), (") and ", null), ("that", "strong"), ("! ", null), ("Read ", "a"), ("more", "strong"), (" (", null),
			("x", "code"),
		]);
	}

	[VerifyTest]
	public void EachRunIsMeasuredInItsOwnFont()
	{
		var layout = Layout("mockup\npreset: none\nstyle: |\n  p { align-self: flex-start; white-space: nowrap }\nbody:\n  - p: [Plain, strong: Bold, em: Italic]\n");
		var text = layout.Root.Children[0].Children[0];
		var measurer = TextMeasurer.Default;
		var expected = measurer.Measure("Plain ", new FontSpec("sans-serif", 16, 400, FontStyle.Normal)).Width
			+ measurer.Measure("Bold", new FontSpec("sans-serif", 16, 700, FontStyle.Normal)).Width
			+ measurer.Measure(" ", new FontSpec("sans-serif", 16, 400, FontStyle.Normal)).Width
			+ measurer.Measure("Italic", new FontSpec("sans-serif", 16, 400, FontStyle.Italic)).Width;

		text.Box.BoxWidth.Should().BeApproximately(expected, 0.001);
	}

	[VerifyTest]
	public void ACodeRunIsInTheMonospacedFontAndTheTextAfterItStartsWhereItEnds()
	{
		var sans = new FontSpec("sans-serif", 14, 400, FontStyle.Normal);
		var code = TextMeasurer.Default.Measure("mise run check", sans with { Family = "monospace" }).Width;
		var start = TextMeasurer.Default.Measure("Run ", sans).Width;

		var svg = Mockup.Default.RenderSvg("mockup\nbody:\n  - p: [Run, code: mise run check, before you push.]\n");

		code.Should().BeApproximately("mise run check".Length * 1229.0 / 2048 * 14, 1e-9);
		svg.Should().Contain($"<tspan x=\"{Js(start)}\" font-family=\"monospace\">mise run check</tspan>");
		svg.Should().Contain($"<tspan x=\"{Js(start + code)}\"> before you push.</tspan>");
	}

	[VerifyTest]
	public void ALineBreaksAtTheSpacesOfAnyRunAndNotInsideAWordAcrossRuns()
	{
		var layout = Layout("mockup\npreset: none\ncanvas: { width: 90 }\nbody:\n  - p:\n      - Ship the editor by\n      - strong: Friday\n      - \", then read the\"\n      - a: release notes\n");
		var text = layout.Root.Children[0].Children[0];
		var content = layout.Texts.Text(text.Run);
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);

		lines.Select(l => content.Substring(l.Start, l.Length)).Should().Equal(["Ship the", "editor by", "Friday, then", "read the", "release", "notes"]);
		lines.Select(l => l.Top).Should().Equal([0.0, 18, 36, 54, 72, 90]);
	}

	[VerifyTest]
	public void ARunWithALargerFontMakesItsLineTaller()
	{
		var layout = Layout("mockup\npreset: none\ncanvas: { width: 160 }\nstyle: |\n  :root { line-height: 1.5 }\n  .big { font-size: 32px }\n  small { font-size: 8px }\nbody:\n  - p:\n      - One two three four\n      - span.big: Big\n      - and five six seven\n      - small: small\n");
		var text = layout.Root.Children[0].Children[0];
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);

		lines.Count.Should().Be(3);
		lines.Select(l => l.Height).Should().Equal([24.0, 48, 24]);
		lines[1].Baseline.Should().BeGreaterThan(lines[0].Baseline);
		text.Box.BoxHeight.Should().Be(96);
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void EachLineIsATextWithATspanAtItsOwnXForEachRun(bool attributes)
	{
		var svg = Mockup.Default.RenderSvg(Notes, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });
		var measurer = TextMeasurer.Default;
		var regular = new FontSpec("sans-serif", 16, 400, FontStyle.Normal);
		var friday = measurer.Measure("Ship the editor by ", regular).Width;
		var then = friday + measurer.Measure("Friday", regular with { Weight = 700 }).Width;

		// The attribute output gives each tspan the y of its text, and writes a colour in hex.
		var y = attributes ? " y=\"14\"" : "";
		var accent = attributes ? "#444444" : "rgb(68,68,68)";
		(svg.Split("<text ").Length - 1).Should().Be(1);
		svg.Should().Contain($"<tspan x=\"0\"{y}>Ship the editor by </tspan>");
		svg.Should().Contain($"<tspan x=\"{Js(friday)}\" font-weight=\"700\"{y}>Friday</tspan>");
		svg.Should().Contain($"<tspan x=\"{Js(then)}\"{y}>, then read </tspan>");
		svg.Should().Contain($"text-decoration=\"underline\" fill=\"{accent}\"{y}>the notes</tspan>");
	}

	[VerifyTest]
	public void ACentredLineOfRunsStartsAtItsShareOfTheSpareWidth()
	{
		var source = "mockup\npreset: none\ncanvas: { width: 300 }\nstyle: |\n  p { text-align: center }\nbody:\n  - p: [A, strong: B]\n";
		var layout = Layout(source);
		var text = layout.Root.Children[0].Children[0];
		var width = layout.Texts.Lines(text.Run, 300)[0].Width;

		Mockup.Default.RenderSvg(source).Should().Contain($"<text x=\"{Js((300 - width) / 2)}\"");
	}

	[VerifyTest]
	public void ALineOfRunsThatIsCutEndsInAnEllipsisInTheElementsStyle()
	{
		var svg = Mockup.Default.RenderSvg("mockup\npreset: none\nstyle: |\n  p { width: 80px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis }\nbody:\n  - p: [A title, strong: that is far too long]\n");

		svg.Should().Contain("…</tspan></text>");
		svg.Should().NotContain("long</tspan>");
	}

	[VerifyTest]
	public void APropertyARunCannotTakeIsAWarningOnceAndTheRunIsDrawnWithoutIt()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var source = "mockup\nstates: [A, B]\nstyle: |\n  span { width: 40px; margin: 0 }\n  .tag { padding: 2px 6px; border: 1px solid; color: red }\nbody:\n  - p: [One, span.tag: two, span.tag: three]\n";
		var svg = Mockup.Default.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Select(d => (d.Severity, d.Code, d.Line, d.Column)).Should().Equal(
		[
			(DiagnosticSeverity.Warning, "Approximated", 5, 10), (DiagnosticSeverity.Warning, "Approximated", 5, 28),
		]);
		diagnostics[0].Message.Should().Be("'padding: 2px 6px' is drawn without it on the run 'span'. A run is not a box, and takes only color, font-family, font-size, font-weight, font-style, text-decoration and background.");
		svg.Should().Contain("fill=\"rgb(255,0,0)\">two</tspan>");
		var layout = Layout(source);
		layout.Root.Children[0].Children.Count.Should().Be(1);
	}

	[VerifyTest]
	public void TheRunsOfALineAreWrittenAsABlockListAndReadBackAsWritten()
	{
		const string Source = """
			mockup
			body:
			  - p: [Ship by, strong.warn: Friday, ", then read", { a: { text: the notes, href: /notes } }, .]
			  - label:
			      - Read
			      - a:
			          - the
			          - strong: notes
			  - p.note:
			      text: [Due, em: soon]
			      style: "color: red"
			  - div: { text: [{ code: x }] }
			  - a: { text: Docs, href: /docs }
			""";

		var written = Mockup.Default.Write(Mockup.Default.Parse(Source));

		Mockup.Default.Write(Mockup.Default.Parse(written)).Should().Be(written);
		LineAssert.Equal(
			written.Split('\n'),
			"mockup",
			"body:",
			"  - p:",
			"      - Ship by",
			"      - strong.warn: Friday",
			"      - \", then read\"",
			"      - a: { text: the notes, href: /notes }",
			"      - .",
			"  - label:",
			"      - Read",
			"      - a:",
			"          - the",
			"          - strong: notes",
			"  - p.note:",
			"      text:",
			"        - Due",
			"        - em: soon",
			"      style: \"color: red\"",
			"  - div:",
			"      text:",
			"        - code: x",
			"  - a: { text: Docs, href: /docs }",
			"");
	}

	[VerifyTest]
	public void TheChildrenOfAParagraphAreWrittenUnderTheKeyChildren()
	{
		var document = MockupParserTests.Parse("mockup\nbody:\n  - h2:\n      children:\n        - span: One\n        - icon: search\n");
		var written = Mockup.Default.Write(document);

		LineAssert.Equal(written.Split('\n'), "mockup", "body:", "  - h2:", "      children:", "        - span: One", "        - icon: search", "");
		var again = MockupParserTests.Parse(written).Body[0];
		(again.Runs, again.Children.Count).Should().Be((null, 2));
	}

	private const string Habits = """
		mockup
		preset: none
		canvas: { width: 220 }
		body:
		  - p:
		      - Press
		      - kbd: Ctrl+S
		      - to save. The
		      - b: bold
		      - ","
		      - i: italic,
		      - u: underlined
		      - and
		      - s: struck
		      - words wrap with a
		      - mark: marked phrase
		      - br:
		      - A break starts this line.
		""";

	[VerifyTest]
	public void TheTagsOfHtmlTextAreRunsAndABrIsARunWithNoValue()
	{
		var document = MockupParserTests.Parse("mockup\nbody:\n  - p: [First line, br:, Second line]\n  - label: [Press, kbd.key: Enter, br:, { mark: [or, b: Tab] }]\n");

		var p = NotNull(document.Body[0].Runs);
		p.Select(r => (r.Text, r.Element?.Tag, r.IsBreak)).Should().Equal([("First line", null, false), (null, "br", true), ("Second line", null, false)]);
		var li = NotNull(document.Body[1].Runs);
		li.Select(r => r.Element?.Tag ?? r.Text).Should().Equal(["Press", "kbd", "br", "mark"]);
		(li[1].Element?.Classes[0], li[1].Element?.Text, NotNull(li[3].Element?.Runs)[1].Element?.Tag).Should().Be(("key", "Enter", "b"));
	}

	[VerifyTest]
	public void ASentenceOfHtmlTagsWrapsAsOneParagraphEachRunInItsStyleAndBreaksAtTheBr()
	{
		var layout = Layout(Habits);
		var p = layout.Root.Children[0];
		var text = Single(p.Children);
		var content = layout.Texts.Text(text.Run);
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);

		content.Should().Be("Press Ctrl+S to save. The bold, italic, underlined and struck words wrap with a marked phrase\nA break starts this line.");
		lines.Count.Should().BeGreaterThan(3);
		content.Substring(lines[^1].Start, lines[^1].Length).Should().Be("A break starts this line.");
		content.Substring(lines[^2].Start, lines[^2].Length).Should().EndWith("phrase");
		var styles = layout.Texts.Segments(text.Run).Where(s => s.Owner is not null).Select(s => (
			content.Substring(s.Start, s.Length), s.Owner!.Tag, s.Font.Family, s.Font.Weight, s.Font.Style, s.Style.Decoration, s.Style.Color.Fields(), s.Style.Background.Fields()));
		var transparent = MockupColor.Transparent.Fields();
		var text16 = layout.Texts.Segments(text.Run)[0].Style.Color.Fields();
		styles.Should().Equal(
		[
			("Ctrl+S", "kbd", "monospace", 400, FontStyle.Normal, MockupDecoration.None, text16, transparent),
			("bold", "b", "sans-serif", 700, FontStyle.Normal, MockupDecoration.None, text16, transparent),
			("italic,", "i", "sans-serif", 400, FontStyle.Italic, MockupDecoration.None, text16, transparent),
			("underlined", "u", "sans-serif", 400, FontStyle.Normal, MockupDecoration.Underline, text16, transparent),
			("struck", "s", "sans-serif", 400, FontStyle.Normal, MockupDecoration.LineThrough, text16, transparent),
			("marked phrase", "mark", "sans-serif", 400, FontStyle.Normal, MockupDecoration.None, MockupValues.Rgb(0), MockupValues.Rgb(0xffff00)),
		]);
	}

	[VerifyTest]
	public void ABrEndsItsLineTwoMakeAnEmptyLineAndOneAtTheEndAddsNone()
	{
		var layout = Layout("mockup\npreset: none\nstyle: |\n  p { white-space: nowrap; align-self: flex-start }\nbody:\n  - p: [A wide first line, br:, br:, B, br:]\n  - p: [br:, C]\n");
		var first = layout.Root.Children[0].Children[0];
		var second = layout.Root.Children[1].Children[0];
		var lines = layout.Texts.Lines(first.Run, first.Box.BoxWidth);
		var content = layout.Texts.Text(first.Run);

		lines.Select(l => content.Substring(l.Start, l.Length)).Should().Equal(["A wide first line", "", "B"]);
		lines.Select(l => l.Height).Should().Equal([18.0, 18, 18]);
		first.Box.BoxWidth.Should().BeApproximately(TextMeasurer.Default.Measure("A wide first line", new FontSpec("sans-serif", 16, 400, FontStyle.Normal)).Width, 0.001);
		layout.Texts.Lines(second.Run, second.Box.BoxWidth).Select(l => l.Length).Should().Equal([0, 1]);
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void AMarkRunDrawsItsBackgroundBehindItsGlyphsOnEachLine(bool attributes)
	{
		var source = "mockup\npreset: none\ncanvas: { width: 120 }\nbody:\n  - p: [Some, mark: marked words that wrap, and more]\n";
		var layout = Layout(source);
		var text = layout.Root.Children[0].Children[0];
		var regular = new FontSpec("sans-serif", 16, 400, FontStyle.Normal);
		var (ascent, height) = layout.Texts.Glyphs(regular);
		var measurer = TextMeasurer.Default;
		var content = layout.Texts.Text(text.Run);
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);
		var svg = Mockup.Default.RenderSvg(source, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		lines.Select(l => content.Substring(l.Start, l.Length)).Should().Equal(["Some marked", "words that wrap", "and more"]);
		var fill = attributes ? "#ffff00" : "rgb(255,255,0)";
		var first = $"<rect x=\"{Js(measurer.Measure("Some ", regular).Width)}\" y=\"{Js(lines[0].Baseline - ascent)}\" width=\"{Js(measurer.Measure("marked", regular).Width)}\" height=\"{Js(height)}\" fill=\"{fill}\"";
		var second = $"<rect x=\"0\" y=\"{Js(lines[1].Top + lines[1].Baseline - ascent)}\" width=\"{Js(measurer.Measure("words that wrap", regular).Width)}\" height=\"{Js(height)}\" fill=\"{fill}\"";
		svg.Should().Contain(first);
		svg.Should().Contain(second);
		svg.IndexOf(second, StringComparison.Ordinal).Should().BeLessThan(svg.IndexOf("words that wrap", StringComparison.Ordinal));
		(svg.Split($"fill=\"{fill}\"").Length - 1).Should().Be(2);
	}

	[VerifyTest]
	public void ABrIsWrittenAsARunWithNoValueAndReadBack()
	{
		var written = Mockup.Default.Write(Mockup.Default.Parse("mockup\nbody:\n  - p: [First line, br:, i: Second line]\n"));

		LineAssert.Equal(written.Split('\n'), "mockup", "body:", "  - p:", "      - First line", "      - br:", "      - i: Second line", "");
		Mockup.Default.Write(Mockup.Default.Parse(written)).Should().Be(written);
	}

	private static string Js(double value) => JsNumber.ToString(value);

	private static MockupLayout Layout(string source)
	{
		var document = MockupParserTests.Parse(source);
		var styles = Mockup.Default.ResolveStyles(document);
		var context = new SplashTheMusical.Diagrams.DiagramRenderContext(styles.Config, "mermaid", TextMeasurer.Default, SplashTheMusical.Icons.IconRegistry.Default, [], ResourceLimits.Default);
		return (MockupLayout)Mockup.Module.LayoutDocument(document, context);
	}
}
