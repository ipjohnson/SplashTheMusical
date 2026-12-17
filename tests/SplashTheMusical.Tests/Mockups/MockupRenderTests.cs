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

	[VerifyTest]
	public void TheSameSourceGivesTheSameSvg() =>
		Mockup.Default.RenderSvg(Screen).Should().Be(Mockup.Default.RenderSvg(Screen));

	[VerifyTest]
	public void WritingAMockupAsTextIsNotBuilt() =>
		Throws<NotSupportedException>(() => Mockup.Default.Write(MockupParserTests.Parse(Screen)));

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
