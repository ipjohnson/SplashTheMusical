using System.Xml.Linq;
using SplashTheMusical.Icons;
using SplashTheMusical.Mockups;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>The layout and the SVG of a mockup, through <see cref="Mockup.Default"/>.</summary>
public class MockupRenderTests
{
	private const string Screen = """
		mockup
		canvas: { width: 400 }
		style: |
		  .board { padding: 16px; gap: 12px }
		  .clip { overflow: hidden; height: 20px }
		  .faded { opacity: 0.5 }
		body:
		  - .toolbar:
		      - h2: Plans
		      - .spacer:
		      - button.primary: New plan
		  - .board:
		      - .card: Draft the plan
		      - .card.clip.faded:
		          - p: A second card that is cut
		      - hr:
		""";

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void BothOutputsDrawEveryText(bool attributes)
	{
		var svg = Mockup.Default.RenderSvg(Screen, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		svg.Should().StartWith("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"mermaid\" width=\"400\"");
		svg.Should().Contain("aria-roledescription=\"mockup\"");
		foreach (var text in (string[])[">Plans<", ">New plan<", ">Draft the plan<", ">A second card that is cut<"])
		{
			svg.Should().Contain(text);
		}

		svg.Should().Contain("<clipPath id=\"mermaid-clip-0\">");
		svg.Should().Contain("clip-path=\"url(#mermaid-clip-0)\"");
		svg.Should().Contain("opacity=\"0.5\"");
	}

	[VerifyTest]
	public void TheCanvasIsAsTallAsItsContentUnlessItsHeightIsGiven()
	{
		var auto = Layout("mockup\npreset: none\ncanvas: { width: 300 }\nstyle: |\n  p { height: 30px }\nbody:\n  - p: a\n  - p: b\n");
		var given = Layout("mockup\npreset: none\ncanvas: { width: 300, height: 200 }\nstyle: |\n  p { height: 30px }\nbody:\n  - p: a\n  - p: b\n");

		(auto.Width, auto.Height).Should().Be((300, 60));
		(given.Width, given.Height).Should().Be((300, 200));
	}

	[VerifyTest]
	public void ATextWrapsToItsBoxAndEachLineIsATextOfItsOwn()
	{
		var source = "mockup\npreset: none\ncanvas: { width: 120 }\nstyle: |\n  p { font-size: 10px; line-height: 2 }\nbody:\n  - p: one two three four five six seven eight nine ten\n";
		var layout = Layout(source);
		var text = layout.Root.Children[0].Children[0];
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);

		lines.Count.Should().BeGreaterThan(1);
		text.Box.BoxHeight.Should().Be(lines.Count * 20);
		foreach (var line in lines)
		{
			line.Width.Should().BeLessThanOrEqualTo(120);
		}

		var svg = Mockup.Default.RenderSvg(source);
		(svg.Split("<text ").Length - 1).Should().Be(lines.Count);
	}

	[VerifyTest]
	public void AButtonIsAsWideAsItsTextAndItsPadding()
	{
		var layout = Layout("mockup\npreset: none\ncanvas: { width: 300 }\nstyle: |\n  .row { flex-direction: row }\n  button { padding: 0 10px; font-size: 20px }\nbody:\n  - .row:\n      - button: Save\n");
		var button = layout.Root.Children[0].Children[0];
		var width = TextMeasurer.Default.Measure("Save", new FontSpec("sans-serif", 20)).Width;

		button.Box.BoxWidth.Should().Be(width + 20);
		button.Children[0].Box.X.Should().Be(10);
	}

	[VerifyTest]
	public void ADarkThemeGivesTheDarkCustomProperties()
	{
		var light = Mockup.Default.RenderSvg("mockup\nbody:\n  - p: Hello\n");
		var dark = Mockup.Default.RenderSvg("---\nconfig:\n  theme: dark\n---\nmockup\nbody:\n  - p: Hello\n");

		light.Should().Contain("fill=\"rgb(255,255,255)\"");
		dark.Should().Contain("fill=\"rgb(30,30,30)\"");
	}

	[VerifyTest]
	[Row("wireframe", false, "rgb(255,255,255)", "rgb(68,68,68)")]
	[Row("wireframe", true, "rgb(30,30,30)", "rgb(214,214,214)")]
	[Row("clean", false, "rgb(255,255,255)", "rgb(47,111,222)")]
	[Row("clean", true, "rgb(22,24,29)", "rgb(122,165,245)")]
	public void APresetDrawsItsPaletteInALightAndADarkLook(string preset, bool dark, string background, string accent)
	{
		var front = dark ? "---\nconfig:\n  theme: dark\n---\n" : "";
		var svg = Mockup.Default.RenderSvg($"{front}mockup\npreset: {preset}\nbody:\n  - .list:\n      - .item.selected: One\n      - .item: Two\n  - button.primary: Save\n");

		svg.Should().Contain($"fill=\"{background}\"");
		svg.Should().Contain($"fill=\"{accent}\"");
		TextElement(svg, "Save").Should().NotBeEmpty();
	}

	[VerifyTest]
	public void ATextThatDoesNotFitItsClippedBoxEndsWithAnEllipsis()
	{
		var svg = Mockup.Default.RenderSvg("mockup\nstyle: |\n  .name { width: 80px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis }\nbody:\n  - .name: Aiko Kobayashi and three others\n");

		svg.Should().Contain("…</text>");
		svg.Should().NotContain("others");
	}

	private const string Stateful = """
		mockup
		preset: none
		canvas: { width: 200 }
		states: [Short, Tall]
		style: |
		  p { height: 30px }
		  .mark { position: absolute; right: 0; bottom: 0; width: 10px; height: 10px; background: #ff0000 }
		body:
		  - p: always
		  - p: { text: only when tall, in: Tall }
		  - .mark:
		""";

	[VerifyTest]
	public void ARenderOfOneStateDrawsItOnACanvasAsTallAsTheTallestState()
	{
		var document = MockupParserTests.Parse(Stateful);
		var low = Layout(document, "Short");
		var high = Layout(document, "Tall");

		(low.Frames.Count, low.Width, low.Height, high.Height).Should().Be((1, 200, 60, 60));
		low.Root.Children[1].Box.Hidden.Should().BeTrue();
		high.Root.Children[1].Box.Hidden.Should().BeFalse();

		// The absolute box is at the canvas's corner, which is the tallest state's in both.
		var mark = low.Root.Children[2].Box;
		(mark.X, mark.Y).Should().Be((190, 50));
		var svg = Mockup.Default.RenderSvg(document, new RenderOptions { State = "Short" });
		svg.Should().Contain(">always<");
		svg.Should().NotContain("only when tall");
	}

	[VerifyTest]
	public void ARenderWithoutAStateDrawsEveryStateInARowWithItsName()
	{
		var document = MockupParserTests.Parse(Stateful);
		var layout = Layout(document, null);

		(layout.Frames.Count, layout.Frames[1].X, layout.Width, layout.Height).Should().Be((2, 224, 424, 88));
		var svg = Mockup.Default.RenderSvg(document);
		svg.Should().Contain("<g transform=\"translate(224,0)\">");
		svg.Should().Contain(">Short</text>");
		svg.Should().Contain(">Tall</text>");
		(svg.Split(">always<").Length - 1).Should().Be(2);
		(svg.Split("only when tall").Length - 1).Should().Be(1);
	}

	[VerifyTest]
	public void TheResultListsTheStatesInTheirOrderForAHostsTabs()
	{
		const string source = "mockup\nstates: [Empty, List, Dialog]\nbody:\n  - p: { text: Nothing yet, in: Empty }\n  - p: { text: Two plans, in: List }\n  - p: { text: New plan, in: Dialog }\n";

		var all = Mockup.Default.Render(source);
		var dialog = Mockup.Default.Render(source, new RenderOptions { State = all.States[2] });

		all.States.Should().Equal(["Empty", "List", "Dialog"]);
		dialog.States.Should().Equal(["Empty", "List", "Dialog"]);
		dialog.Svg.Should().Contain(">New plan<");
		dialog.Svg.Should().NotContain(">Two plans<");
		Mockup.Default.Render(Screen).States.Should().BeEmpty();
		Mockup.Default.Render("flowchart LR\n  a --> b\n").States.Should().BeEmpty();
	}

	[VerifyTest]
	public void AnAnimatedRenderListsTheStatesToo()
	{
		const string source = "---\nanimation:\n  preset: tour\n---\nmockup\nstates: [List, Dialog]\nbody:\n  - p: { text: Two plans, in: List }\n  - p: { text: New plan, in: Dialog }\n";

		var rendered = Mockup.Default.Render(source);

		rendered.IsAnimated.Should().BeTrue();
		rendered.States.Should().Equal(["List", "Dialog"]);
	}

	[VerifyTest]
	public void AStateThatTheSourceDoesNotHaveIsAProblemThatListsTheStates()
	{
		var problem = Throws<MermaidParseException>(() => Mockup.Default.RenderSvg(Stateful, new RenderOptions { State = "Wide" })).Diagnostics[0];

		(problem.Code, problem.Message).Should().Be(("UnknownState", "'Wide' is not a state. The states are Short and Tall."));
		Throws<MermaidParseException>(() => Mockup.Default.RenderSvg(Screen, new RenderOptions { State = "Wide" })).Diagnostics[0].Message
			.Should().Be("'Wide' is not a state. The source has no states.");
	}

	[VerifyTest]
	public void APositionedBoxIsDrawnOverTheBoxesThatAreNotInTheOrderOfItsZIndex()
	{
		var svg = Mockup.Default.RenderSvg("""
			mockup
			preset: none
			style: |
			  .a { position: absolute; z-index: 2 }
			  .b { position: relative }
			  .c { position: absolute; z-index: 1 }
			body:
			  - .a: first
			  - .b: second
			  - .c: third
			  - p: fourth
			""");

		var order = new[] { "fourth", "second", "third", "first" }.Select(text => svg.IndexOf($">{text}<", StringComparison.Ordinal)).ToArray();
		order.Should().Equal(order.Order().ToArray());
		order[0].Should().BeGreaterThan(0);
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void APositionedBoxIsClippedByTheBoxesThatClipItsContainingBlock(bool attributes)
	{
		var svg = Svg("""
			mockup
			preset: none
			canvas: { width: 300 }
			style: |
			  .clip { overflow: hidden; height: 40px; width: 100px }
			  .frame { position: relative }
			  .tag { position: absolute; top: 30px; left: 80px; width: 60px; height: 30px; z-index: 1 }
			body:
			  - .clip.frame:
			      - p: flow
			      - .tag: held
			  - .frame:
			      - .clip:
			          - .tag: escapes
			""", attributes);

		var held = Ancestors(svg, "held");
		var clip = held.Single(g => g.Attribute("clip-path") is not null);
		var id = clip.Attribute("clip-path")!.Value["url(#".Length..^1];
		var shape = svg.Descendants(Svg("clipPath")).Single(c => c.Attribute("id")!.Value == id).Elements().Single();
		(shape.Attribute("width")!.Value, shape.Attribute("height")!.Value).Should().Be(("100", "40"));
		Ancestors(svg, "escapes").FindAll(g => g.Attribute("clip-path") != null).Should().BeEmpty();
	}

	[VerifyTest]
	public void APositionedBoxTakesTheOpacityOfTheBoxThatHoldsIt()
	{
		var svg = Svg("""
			mockup
			preset: none
			style: |
			  .faded { opacity: 0.4; height: 40px }
			  .tag { position: absolute; top: 10px; left: 10px }
			body:
			  - .faded:
			      - .tag: badge
			  - p: after
			""", attributes: true);

		Ancestors(svg, "badge").Should().Contain(g => g.Attribute("opacity") != null && g.Attribute("opacity")!.Value == "0.4");
		Ancestors(svg, "after").FindAll(g => g.Attribute("opacity") != null).Should().BeEmpty();
	}

	[VerifyTest]
	public void APositionedBoxWithAZIndexHoldsThePositionedBoxesInsideIt()
	{
		var svg = Mockup.Default.RenderSvg("""
			mockup
			preset: none
			style: |
			  .low { position: relative; z-index: 1; height: 40px }
			  .inner { position: absolute; z-index: 9 }
			  .high { position: relative; z-index: 2 }
			  .plain { position: relative; height: 40px }
			  .loose { position: absolute; z-index: 3 }
			body:
			  - .low:
			      - .inner: inner
			  - .plain:
			      - .loose: loose
			  - .high: high
			""");

		var order = new[] { "inner", "high", "loose" }.Select(text => svg.IndexOf($">{text}<", StringComparison.Ordinal)).ToArray();
		order[0].Should().BeGreaterThan(0);
		order.Should().Equal(order.Order().ToArray());
	}

	[VerifyTest]
	public void ABoxWithANegativeZIndexIsDrawnUnderTheBoxesThatAreNotPositioned()
	{
		var svg = Mockup.Default.RenderSvg("""
			mockup
			preset: none
			style: |
			  .card { position: relative; z-index: 0; background: #eeeeee; height: 60px }
			  .under { position: absolute; z-index: -1; top: 4px }
			  .later { position: absolute; z-index: -2; top: 8px }
			  .over { position: absolute; top: 12px }
			body:
			  - .card:
			      - .under: under
			      - .later: later
			      - p: flow
			      - .over: over
			""");

		var card = svg.IndexOf("fill=\"rgb(238,238,238)\"", StringComparison.Ordinal);
		var order = new[] { "later", "under", "flow", "over" }.Select(text => svg.IndexOf($">{text}<", StringComparison.Ordinal)).ToArray();
		card.Should().BeGreaterThan(0);
		order[0].Should().BeGreaterThan(card);
		order.Should().Equal(order.Order().ToArray());
	}

	private const string Controls = """
		mockup
		canvas: { width: 400 }
		body:
		  - input: { placeholder: Name }
		  - input: { value: Ship the editor }
		  - input: { type: checkbox, checked: true }
		  - input: { type: radio, checked: true }
		  - input: { type: radio }
		  - select: { value: Weekly }
		  - textarea: { value: Notes on the plan }
		""";

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void AControlDrawsItsValueOrItsDimmedPlaceholder(bool attributes)
	{
		var svg = Mockup.Default.RenderSvg(Controls, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		TextElement(svg, "Name").Should().Contain("fill-opacity=\"0.5\"");
		foreach (var value in (string[])["Ship the editor", "Weekly", "Notes on the plan"])
		{
			TextElement(svg, value).Should().NotContain("fill-opacity");
		}

		// The check box's mark and the select's chevron are paths, and only the radio that is on has a dot.
		(svg.Split("<path ").Length - 1, svg.Split("<circle ").Length - 1).Should().Be((2, 1));
	}

	[VerifyTest]
	public void AControlHasTheSizeOfTheTagsDefaults()
	{
		var layout = Layout(Controls);
		var boxes = layout.Root.Children.Select(child => (child.Box.BoxWidth, child.Box.BoxHeight)).ToArray();

		boxes.Should().Equal([(200, 32), (200, 32), (16, 16), (16, 16), (16, 16), (200, 32), (300, 80)]);
		layout.Root.Children.TrueForAll(child => child.Children.Count == 0).Should().BeTrue();
	}

	[VerifyTest]
	public void AValueWiderThanItsFieldIsCutWithAnEllipsis()
	{
		var svg = Mockup.Default.RenderSvg("mockup\nbody:\n  - select: { value: A value much too long for the two hundred pixels of a select }\n");

		svg.Should().Contain("…</text>");
		svg.Should().NotContain("of a select");
	}

	[VerifyTest]
	public void AnImgIsABoxWithCrossedLinesAndItsAlt()
	{
		var svg = Mockup.Default.RenderSvg("mockup\nbody:\n  - img: { alt: Logo }\n");

		(svg.Split("<line ").Length - 1).Should().Be(2);
		svg.Should().Contain("x1=\"1\" y1=\"1\" x2=\"159\" y2=\"119\"");
		TextElement(svg, "Logo").Should().Contain("text-anchor=\"middle\"");
		svg.Should().NotContain("<image");
	}

	[VerifyTest]
	public void AnIconIsTheHostsIconInTheTextsColour()
	{
		var mermaid = new Mermaid(modules: [Mockup.Module], icons: new Square());
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = mermaid.RenderSvg("mockup\nstyle: |\n  .red { color: #ff0000 }\nbody:\n  - icon.red: test:square\n  - icon: { name: test:square }\n", new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().BeEmpty();
		svg.Should().Contain("color=\"rgb(255,0,0)\"");
		svg.Should().Contain("color=\"rgb(34,34,34)\"");
		svg.Should().Contain("<svg width=\"20\" height=\"20\" viewBox=\"0 0 16 16\">");
		(svg.Split("fill=\"currentColor\"").Length - 1).Should().Be(2);
	}

	[VerifyTest]
	public void ANameWithoutAPrefixIsMaterialSymbolsIconWhenTheHostHasNoneOfThatName()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(modules: [Mockup.Module], icons: new Bare());

		var svg = mermaid.RenderSvg("mockup\nbody:\n  - icon: add\n  - icon: more-vert\n  - icon: plain\n", new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		(svg.Split("<path d=\"M0 0h16v16H0z\"").Length - 1).Should().Be(2);
		(svg.Split("<path d=\"M0 0h8v8H0z\"").Length - 1).Should().Be(1);
		svg.Should().NotContain("#087ebf");
	}

	[VerifyTest]
	public void AnIconTheHostLacksIsAWarningOnceAndDrawsTheUnknownIcon()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = Mockup.Default.RenderSvg("mockup\nstates: [A, B]\nbody:\n  - icon: mdi:nothing\n", new RenderOptions { Diagnostics = diagnostics });

		var warning = Single(diagnostics);
		warning.Code.Should().Be("UnknownIcon");
		(warning.Severity, warning.Line, warning.Column).Should().Be((DiagnosticSeverity.Warning, 4, 5));
		warning.Message.Should().StartWith("The icon 'mdi:nothing' is not one the host gives");
		svg.Should().Contain("#087ebf");
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void ABlurredShadowAndAGradientDrawAsNearAsTheSubsetCanWithAWarningOnceEach(bool attributes)
	{
		const string source = """
			mockup
			preset: none
			canvas: { width: 200 }
			states: [A, B]
			style: |
			  .card { width: 100px; height: 40px; box-shadow: 4px 6px 12px 2px #ff0000; background: linear-gradient(135deg, #00ff00 0%, #0000ff 100%) }
			  .card:hover { background: #ffffff }
			body:
			  - .card:
			  - .card:
			""";
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = Mockup.Default.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics, State = "A", Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		diagnostics.Select(d => (d.Severity, d.Code, d.Line, d.Column, d.Message)).Should().Equal(
		[
			(DiagnosticSeverity.Warning, "Approximated", 7, 3, "'.card:hover' matches no element, because a picture shows no :hover."),
			(DiagnosticSeverity.Warning, "Approximated", 6, 39, "'box-shadow: 4px 6px 12px 2px #ff0000' is drawn without its blur, as 4px 6px 2px #ff0000."),
			(DiagnosticSeverity.Warning, "Approximated", 6, 77, "'background: linear-gradient(135deg, #00ff00 0%, #0000ff 100%)' is drawn as its first colour, #00ff00."),
		]);
		string Fill(string hex, string rgb) => attributes ? hex : rgb;
		svg.Should().Contain($"<rect x=\"2\" y=\"4\" width=\"104\" height=\"44\" fill=\"{Fill("#ff0000", "rgb(255,0,0)")}\"");
		svg.Should().Contain($"<rect x=\"0\" y=\"0\" width=\"100\" height=\"40\" fill=\"{Fill("#00ff00", "rgb(0,255,0)")}\"");
		svg.Should().NotContain($"width=\"100\" height=\"40\" fill=\"{Fill("#ffffff", "rgb(255,255,255)")}\"");
	}

	[VerifyTest]
	public void ARemPaddingAndABlurredRemShadowDrawWithOneWarningAndNoError()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = Mockup.Default.RenderSvg(
			"mockup\npreset: none\ncanvas: { width: 200 }\nstyle: |\n  .card { width: 100px; height: 40px; padding: 1.5rem; box-shadow: 0 0.25rem 1rem rgba(0,0,0,.1) }\nbody:\n  - .card:\n",
			new RenderOptions { Diagnostics = diagnostics });

		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.Line, warning.Column).Should().Be((DiagnosticSeverity.Warning, "Approximated", 5, 56));
		warning.Message.Should().Be("'box-shadow: 0 0.25rem 1rem rgba(0,0,0,.1)' is drawn without its blur, as 0 0.25rem rgba(0,0,0,.1).");
		svg.Should().Contain("<rect x=\"0\" y=\"4\" width=\"100\" height=\"48\" fill=\"rgb(0,0,0)\" fill-opacity=\"0.1\"");
	}

	[VerifyTest]
	public void ATransformDrawsItsTranslateAndDropsItsRotateWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = Mockup.Default.RenderSvg(
			"mockup\npreset: none\ncanvas: { width: 200 }\nbody:\n  - div: { style: \"width: 40px; height: 20px; background: #ff0000; transform: translate(50%, -10px) rotate(10deg)\" }\n",
			new RenderOptions { Diagnostics = diagnostics });

		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.Line).Should().Be((DiagnosticSeverity.Warning, "Approximated", 5));
		warning.Message.Should().Be("'transform: translate(50%, -10px) rotate(10deg)' is drawn without rotate(10deg), as translate(50%, -10px).");
		svg.Should().Contain("<rect x=\"20\" y=\"-10\" width=\"40\" height=\"20\" fill=\"rgb(255,0,0)\"");
	}

	[VerifyTest]
	public void ATableDrawsAHeaderRowBordersAsWrittenAndTextWrappedInItsCells()
	{
		const string source = """
			mockup
			preset: none
			canvas: { width: 300 }
			style: |
			  table { width: 300px; table-layout: fixed; font-size: 10px; line-height: 2 }
			  th, td { padding: 4px; border-bottom: 1px solid #cccccc }
			  .first { width: 100px }
			  .top { vertical-align: top }
			body:
			  - table:
			      - tr:
			          - th.first: Plan
			          - th: Notes
			      - tr:
			          - td.top: Ship
			          - td: one two three four five six seven eight nine ten eleven twelve thirteen fourteen
			""";
		var layout = Layout(source);
		var table = layout.Root.Children[0];
		var (header, row) = (table.Children[0], table.Children[1]);
		var notes = row.Children[1];
		var lines = layout.Texts.Lines(notes.Children[0].Run, notes.Children[0].Box.BoxWidth);

		(table.Box.BoxWidth, header.Box.Y, header.Box.BoxHeight).Should().Be((300, 0, 29));
		(header.Children[0].Box.BoxWidth, header.Children[1].Box.X, header.Children[1].Box.BoxWidth).Should().Be((100, 100, 200));
		lines.Count.Should().BeGreaterThan(1);
		(row.Box.Y, row.Box.BoxHeight, notes.Box.BoxHeight).Should().Be((29, (lines.Count * 20) + 9, (lines.Count * 20) + 9));
		row.Children[0].Children[0].Box.Y.Should().Be(4);

		var svg = Mockup.Default.RenderSvg(source);
		TextElement(svg, "Plan").Should().Contain("font-weight=\"700\"");
		TextElement(svg, "Ship").Should().NotContain("font-weight");
		(svg.Split("<line ").Length - 1).Should().Be(4);
		svg.Should().Contain("y1=\"28.5\"");
	}

	[VerifyTest]
	[Row("tr { border-bottom: 1px solid red }", 4, 9, "InvalidValue", "A row draws no border and has no padding or margin. Put them on its cells, such as 'td { border-bottom: 1px solid #ccc }'.")]
	[Row("td { margin: 2px }", 5, 13, "InvalidValue", "A cell has no margin, because the cells of a table touch. Space what it holds with its padding.")]
	[Row(".a { width: 50% }", 5, 13, "InvalidValue", "A 'td' has a percentage width beside column 2, which has none. Give every column of the table a width, in pixels or as a percentage, or give this cell a width in pixels.")]
	[Row(".b { width: 40% }", 8, 13, "InvalidValue", "A cell that spans columns takes a width in pixels and not a percentage. Give the percentage to a cell of one column.")]
	[Row(".a { width: 50% } td { width: 30% } .b { width: auto }", 0, 0, null, null)]
	[Row(".a { color: red }", 11, 17, "InvalidElement", "A table inside a cell of a column of automatic width is not supported. Give the column a width in pixels on a cell, such as 'style: \"width: 240px\"', or give the outer table a width and 'table-layout: fixed'.")]
	[Row("td { width: 100px }", 0, 0, null, null)]
	[Row(":root > table { width: 300px; table-layout: fixed }", 0, 0, null, null)]
	public void WhatATablesLayoutDoesNotTakeIsAProblemAtTheRender(string rule, int line, int column, string? code, string? message)
	{
		var source = $$"""
			mockup
			body:
			  - table:
			      - tr:
			          - td.a: a
			          - td: b
			      - tr:
			          - td.b: { text: c, colspan: 2 }
			      - tr:
			          - td:
			              - table:
			                  - tr:
			                      - td: d
			style: "{{rule}}"
			""";
		if (code is null)
		{
			Mockup.Default.RenderSvg(source).Should().Contain(">d</text>");
			return;
		}

		var problem = Throws<MermaidParseException>(() => Mockup.Default.RenderSvg(source)).Diagnostics[0];
		(problem.Code, problem.Line, problem.Column, problem.Message).Should().Be((code, line, column, message!));
	}

	[VerifyTest]
	[Row(".a { position: absolute; margin: 0 auto }", "InvalidValue", "A box with 'position: absolute' takes no auto margin. Place it with its offsets, such as 'top: 0; right: 0'.")]
	[Row("tr { margin-left: auto }", "InvalidValue", "A row draws no border and has no padding or margin. Put them on its cells, such as 'td { border-bottom: 1px solid #ccc }'.")]
	[Row("td { margin-top: auto }", "InvalidValue", "A cell has no margin, because the cells of a table touch. Space what it holds with its padding.")]
	public void AnAutoMarginWhereNoFreeSpaceIsSharedIsAProblemAtTheRender(string rule, string code, string message)
	{
		var source = $"mockup\nstyle: \"{rule}\"\nbody:\n  - p.a: x\n  - table:\n      - tr:\n          - td: y\n";

		var problem = Throws<MermaidParseException>(() => Mockup.Default.RenderSvg(source)).Diagnostics[0];
		(problem.Code, problem.Message).Should().Be((code, message));
	}

	[VerifyTest]
	public void DisplayGridAndAutoMarginsReachTheBoxes()
	{
		var layout = Layout("mockup\nstyle: |\n  .g { display: grid; grid-template-columns: 10px repeat(2, 1fr) }\n  .w { grid-column: span 2; margin-left: auto }\n  .i { display: inline-block }\nbody:\n  - .g:\n      - p.w: a\n  - .d:\n      - span.i: b\n");
		var grid = layout.Root.Children[0];
		var lines = layout.Root.Children[1];

		(grid.Box.Grid, grid.Box.GridColumnUnits.Length, grid.Box.GridColumnUnits[1], grid.Box.Children[0].GridColumnSpan, grid.Box.Children[0].MarginLeftAuto).Should().Be((true, 3, SplashTheMusical.Layout.PickwickTriplets.PwtUnit.Fr, 2, true));
		(lines.Box.InlineLines, lines.Children[0].Box.Inline, lines.Children[0].Box.Row, grid.Box.InlineLines).Should().Be((true, true, true, false));
	}

	[VerifyTest]
	public void TableLayoutAndVerticalAlignReachTheBoxes()
	{
		var layout = Layout("mockup\nstyle: |\n  table { width: 200px; table-layout: fixed }\n  td { vertical-align: bottom }\nbody:\n  - table:\n      - tr:\n          - td: { text: a, colspan: 3 }\n");
		var table = layout.Root.Children[0];
		var cell = table.Children[0].Children[0];

		(table.Box.Table, table.Box.FixedLayout).Should().Be((true, true));
		(cell.Box.ColumnSpan, cell.Box.VerticalAlign).Should().Be((3, SplashTheMusical.Layout.PickwickTriplets.PwtVerticalAlign.Bottom));
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void ABoxWithTwoRoundedCornersAndABorderOnOneSideDrawsItsBorderAsOneRing(bool attributes)
	{
		var svg = Mockup.Default.RenderSvg(
			"mockup\npreset: none\nstyle: |\n  .tab { width: 100px; height: 40px; background: #dddddd; border-radius: 10px 10px 0 0; border-top: 4px solid #3366cc }\nbody:\n  - .tab:\n",
			new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		svg.Should().Contain("d=\"M10 0 H90 A10 10 0 0 1 100 10 V40 H0 V10 A10 10 0 0 1 10 0 Z\"");
		svg.Should().Contain("d=\"M10 0 H90 A10 10 0 0 1 100 10 V40 H0 V10 A10 10 0 0 1 10 0 Z M10 4 H90 A10 6 0 0 1 100 10 V40 H0 V10 A10 6 0 0 1 10 4 Z\"");
		svg.Should().Contain("fill-rule=\"evenodd\"");
		svg.Should().NotContain("<line");
	}

	[VerifyTest]
	public void SidesOfDifferentColoursOnARoundedBoxEachPaintTheirPartOfTheRing()
	{
		var svg = Mockup.Default.RenderSvg("mockup\npreset: none\nstyle: |\n  .a { width: 100px; height: 40px; border: 1px solid #888888; border-left: 6px solid #3366cc; border-radius: 8px }\nbody:\n  - .a:\n");

		(svg.Split("<clipPath").Length - 1).Should().Be(4);
		(svg.Split("fill-rule=\"evenodd\"").Length - 1).Should().Be(4);
		svg.Should().Contain("clip-path=\"url(#mermaid-clip-3)\"");
	}

	[VerifyTest]
	public void RadiiThatOverlapAreScaledDownTogether()
	{
		var corners = MockupCorners.Of(Style("border-radius: 60px 0 0 60px"), 100, 40);

		(corners.TopLeftX, corners.TopLeftY, corners.BottomLeftX, corners.BottomLeftY).Should().Be((20.0, 20.0, 20.0, 20.0));
		MockupCorners.Of(Style("border-radius: 50%"), 100, 40).Radius(2).Should().Be((50.0, 20.0));
		MockupCorners.Of(Style("border-radius: 8px 0 0"), 100, 40).Square.Should().BeFalse();
		MockupCorners.Of(Style("border-radius: 0"), 100, 40).Square.Should().BeTrue();
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void LetterSpacingWidensTheTextAndDrawsEachCharacterApart(bool attributes)
	{
		const string Source = "mockup\npreset: none\nstyle: |\n  p { align-self: flex-start; white-space: nowrap }\n  .s { letter-spacing: 2px }\nbody:\n  - p: Ab c\n  - p.s: Ab c\n";
		var layout = Layout(Source);
		var svg = Mockup.Default.RenderSvg(Source, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		layout.Root.Children[1].Box.BoxWidth.Should().BeApproximately(layout.Root.Children[0].Box.BoxWidth + 8, 0.001);
		svg.Should().Contain("A<tspan dx=\"2\">b </tspan><tspan dx=\"4\">c</tspan></text>");
	}

	[VerifyTest]
	public void ACentredSpacedTextMovesBackByHalfItsLastSpacing()
	{
		var svg = Mockup.Default.RenderSvg("mockup\npreset: none\ncanvas: { width: 200 }\nstyle: |\n  p { text-align: center; letter-spacing: 4px }\nbody:\n  - p: Ab\n");

		TextElement(svg, "A<tspan dx=\"4\">b</tspan>").Should().Contain("x=\"98\"");
	}

	[VerifyTest]
	public void TheFrontMattersTitleIsDrawnOverTheCanvas()
	{
		var svg = Mockup.Default.RenderSvg("---\ntitle: Plans\n---\nmockup\npreset: none\ncanvas: { width: 200, height: 100 }\nbody:\n  - p: Hello\n");
		var layout = Layout("---\ntitle: Plans\n---\nmockup\ncanvas: { width: 200, height: 100 }\nbody:\n  - p: Hello\n");

		(layout.Title, layout.Height, layout.ViewBox).Should().Be(("Plans", (double?)132, (SplashTheMusical.Diagrams.SvgViewBox?)new SplashTheMusical.Diagrams.SvgViewBox(0, -32, 200, 132)));
		var title = TextElement(svg, "Plans");
		title.Should().Contain("x=\"100\" y=\"-10\" text-anchor=\"middle\"");
		title.Should().Contain("font-size=\"18\"");
		Layout("mockup\nbody:\n  - p: Hello\n").ViewBox!.Value.Y.Should().Be(0);
	}

	[VerifyTest]
	public void ACentredTextThatIsCutStartsAtItsContentBoxAndEndsInAnEllipsis()
	{
		const string Source = "mockup\npreset: none\nstyle: |\n  .card { width: 100px; padding: 10px }\n  .t { white-space: nowrap; overflow: hidden; text-overflow: ellipsis; text-align: center }\nbody:\n  - .card:\n      - p.t: A title that is far too long for its card\n";
		var layout = Layout(Source);
		var text = layout.Root.Children[0].Children[0].Children[0];

		(text.Box.X, text.Box.BoxWidth).Should().Be((0.0, 80.0));
		var svg = Mockup.Default.RenderSvg(Source);
		var title = TextElement(svg, "A title th…");
		title.Should().Contain("x=\"10\"");
		title.Should().NotContain("text-anchor");
	}

	[VerifyTest]
	public void ATextWiderThanItsBoxStartsAtItsStartWhateverItsAlignment()
	{
		var svg = Mockup.Default.RenderSvg("mockup\npreset: none\nstyle: |\n  p { width: 50px; white-space: nowrap; text-align: right }\nbody:\n  - p: A text far wider than fifty pixels\n");

		TextElement(svg, "A text far wider than fifty pixels").Should().Contain("<text x=\"0\"");
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void AnItemDrawsItsMarkerOnItsFirstLineInThePaddingOfItsList(bool attributes)
	{
		const string Source = """
			mockup
			preset: none
			canvas: { width: 300 }
			style: |
			  ol { padding-left: 30px }
			  .under { text-decoration: underline }
			body:
			  - ol:
			      - li: One
			      - li: { text: Hidden, style: "display: none" }
			      - li.under: Two
			  - ul:
			      - li: Dot
			      - li: { text: Plain, style: "list-style-type: none" }
			""";
		var svg = Mockup.Default.RenderSvg(Source, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });
		var font = new FontSpec("sans-serif", 16);

		var one = TextElement(svg, "1.");
		(Attribute(one, "x"), Attribute(one, "y")).Should().Be((Number(30 - TextMeasurer.Default.Measure("1. ", font).Width), Attribute(TextElement(svg, "One"), "y")));
		var two = TextElement(svg, "2.");
		Attribute(two, "y").Should().Be(Attribute(TextElement(svg, "Two"), "y"));
		two.Should().NotContain("text-decoration");
		TextElement(svg, "Two").Should().Contain("text-decoration=\"underline\"");
		svg.Should().NotContain(">3.</text>");
		Attribute(TextElement(svg, "\u2022"), "x").Should().Be(Number(24 - TextMeasurer.Default.Measure("\u2022 ", font).Width));
		(svg.Split(">\u2022</text>").Length - 1).Should().Be(1);
	}

	private const string Widgets = """
		mockup
		canvas: { width: 480 }
		style: |
		  :root { padding: 16px; gap: 12px }
		body:
		  - form:
		      - fieldset:
		          - legend: Account
		          - label: Plan
		          - select:
		              - option: Free
		              - option: { text: Team, selected: true }
		  - table:
		      - caption: Plans
		      - tr:
		          - td: Ship the editor
		  - progress: { value: 3, max: 10 }
		  - details:
		      - summary: Shipping
		      - p: Ships in two days
		  - details:
		      open: true
		      children:
		        - summary: Advanced
		        - p: Europe
		  - dialog:
		      open: true
		      children:
		        - p: Saved
		""";

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void TheWidgetTagsDrawWithNoProblem(bool attributes)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = Mockup.Default.RenderSvg(Widgets, new RenderOptions { Diagnostics = diagnostics, Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		foreach (var text in (string[])[">Account<", ">Team<", ">Plans<", ">Shipping<", ">Advanced<", ">Europe<", ">Saved<"])
		{
			svg.Should().Contain(text);
		}

		svg.Should().NotContain(">Ships in two days<");
		svg.Should().NotContain(">Free<");
		TextElement(svg, "Team").Should().NotContain("fill-opacity");
	}

	[VerifyTest]
	public void AFieldsetsBorderStartsHalfwayDownItsLegendAndIsBrokenBehindIt()
	{
		var source = "mockup\npreset: none\ncanvas: { width: 300 }\nstyle: |\n  fieldset { margin: 0; padding: 10px; border: 4px solid #000000 }\n  legend { font-size: 20px; line-height: 30px; padding: 0 }\nbody:\n  - fieldset:\n      - legend: Plans\n      - p: x\n";
		var layout = Layout(source);
		var fieldset = layout.Root.Children[0].Box;
		var legend = layout.Root.Children[0].Children[0].Box;
		var svg = Mockup.Default.RenderSvg(source);

		(legend.X, legend.Y, legend.BoxHeight, fieldset.TopSpace).Should().Be((14, 0, 30, 26));
		svg.Should().Contain($"<rect x=\"2\" y=\"15\" width=\"296\" height=\"{Number(fieldset.BoxHeight - 13 - 4)}\"");
		svg.Should().Contain($"<path d=\"M-8 5 L14 5 L14 30 L{Number(14 + legend.BoxWidth)} 30 L{Number(14 + legend.BoxWidth)} 5 L308 5");
		svg.Should().Contain("clip-path=\"url(#mermaid-clip-0)\"");
	}

	[VerifyTest]
	public void ATablesBorderIsUnderItsCaption()
	{
		var source = "mockup\npreset: none\ncanvas: { width: 300 }\nstyle: |\n  table { width: 100%; border: 2px solid #000000 }\n  caption { height: 20px }\n  td { height: 30px }\nbody:\n  - table:\n      - caption: Plans\n      - tr:\n          - td: x\n";
		var layout = Layout(source);
		var table = layout.Root.Children[0].Box;

		(table.TopSpace, table.BoxHeight).Should().Be((20, 54));
		Mockup.Default.RenderSvg(source).Should().Contain("<rect x=\"1\" y=\"21\" width=\"298\" height=\"32\"");
	}

	[VerifyTest]
	[Row("{ value: 0.25 }", 40)]
	[Row("{ value: 3, max: 2 }", 160)]
	public void AProgressBarIsFilledToItsValueOverItsMax(string attributes, double filled)
	{
		var svg = Mockup.Default.RenderSvg($"mockup\npreset: none\nbody:\n  - progress: {attributes}\n");

		svg.Should().Contain($"<rect x=\"0\" y=\"0\" width=\"{Number(filled)}\" height=\"16\" fill=\"rgb(68,68,68)\" clip-path=\"url(#mermaid-clip-0)\"");
		Mockup.Default.RenderSvg("mockup\npreset: none\nbody:\n  - progress:\n").Should().NotContain("clip-path");
	}

	[VerifyTest]
	public void ASummarysTrianglePointsRightWhenClosedAndDownWhenOpen()
	{
		var closed = Mockup.Default.RenderSvg("mockup\npreset: none\nstyle: |\n  summary { font-size: 20px; line-height: 30px; padding-left: 20px }\nbody:\n  - details:\n      - summary: More\n");
		var open = Mockup.Default.RenderSvg("mockup\npreset: none\nstyle: |\n  summary { font-size: 20px; line-height: 30px; padding-left: 20px }\nbody:\n  - details:\n      open: true\n      children:\n        - summary: More\n");

		closed.Should().Contain("<path d=\"M4 10 L14 15 L4 20 Z\"");
		open.Should().Contain("<path d=\"M4 10 L14 10 L9 20 Z\"");
	}

	[VerifyTest]
	public void TheSameSourceGivesTheSameSvg() =>
		Mockup.Default.RenderSvg(Screen).Should().Be(Mockup.Default.RenderSvg(Screen));

	/// <summary>The value of the attribute <paramref name="name"/> in an element's text.</summary>
	private static string Attribute(string element, string name)
	{
		var start = element.IndexOf($" {name}=\"", StringComparison.Ordinal) + name.Length + 3;
		return element[start..element.IndexOf('"', start)];
	}

	private static string Number(double value) => JsNumber.ToString(value);

	/// <summary>The <c>text</c> element whose content is <paramref name="content"/>, from its start to its end.</summary>
	private static XName Svg(string name) => XName.Get(name, "http://www.w3.org/2000/svg");

	private static XDocument Svg(string source, bool attributes) =>
		XDocument.Parse(Mockup.Default.RenderSvg(source, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet }));

	/// <summary>The groups around the text element of <paramref name="content"/>.</summary>
	private static List<XElement> Ancestors(XDocument svg, string content) =>
		[.. svg.Descendants(Svg("text")).Single(t => t.Value == content).Ancestors(Svg("g"))];

	private static string TextElement(string svg, string content)
	{
		var end = svg.IndexOf($">{content}</text>", StringComparison.Ordinal);
		end.Should().BeGreaterThan(0, content);
		var start = svg.LastIndexOf("<text ", end, StringComparison.Ordinal);
		return svg[start..end];
	}

	private sealed class Bare : IIconProvider
	{
		private static readonly MermaidIcon Symbol = new("<path d=\"M0 0h16v16H0z\" fill=\"currentColor\"/>");
		private static readonly MermaidIcon Own = new("<path d=\"M0 0h8v8H0z\" fill=\"currentColor\"/>");

		public MermaidIcon? GetIcon(string name) => name switch
		{
			"material-symbols:add" or "material-symbols:more-vert" or "material-symbols:plain" => Symbol,
			"plain" => Own,
			_ => null,
		};
	}

	private sealed class Square : IIconProvider
	{
		private static readonly MermaidIcon Icon = new("<path d=\"M0 0h16v16H0z\" fill=\"currentColor\"/>");

		public MermaidIcon? GetIcon(string name) => name == "test:square" ? Icon : null;
	}

	private static MockupStyle Style(string declarations)
	{
		var style = new MockupStyle();
		var colon = declarations.IndexOf(':', StringComparison.Ordinal);
		MockupProperties.Apply(style, declarations[..colon].Trim(), declarations[(colon + 1)..].Trim()).Should().BeNull();
		return style;
	}

	private static MockupLayout Layout(string source) => Layout(MockupParserTests.Parse(source), null);

	private static MockupLayout Layout(MockupDocument document, string? state)
	{
		var styles = Mockup.Default.ResolveStyles(document);
		var context = new SplashTheMusical.Diagrams.DiagramRenderContext(styles.Config, "mermaid", TextMeasurer.Default, SplashTheMusical.Icons.IconRegistry.Default, [], ResourceLimits.Default)
		{
			State = state,
		};
		return (MockupLayout)Mockup.Module.LayoutDocument(document, context);
	}
}
