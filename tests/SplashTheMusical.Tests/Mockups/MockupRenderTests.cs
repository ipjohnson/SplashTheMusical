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
	public void TheSameSourceGivesTheSameSvg() =>
		Mockup.Default.RenderSvg(Screen).Should().Be(Mockup.Default.RenderSvg(Screen));

	/// <summary>The <c>text</c> element whose content is <paramref name="content"/>, from its start to its end.</summary>
	private static string TextElement(string svg, string content)
	{
		var end = svg.IndexOf($">{content}</text>", StringComparison.Ordinal);
		end.Should().BeGreaterThan(0, content);
		var start = svg.LastIndexOf("<text ", end, StringComparison.Ordinal);
		return svg[start..end];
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
