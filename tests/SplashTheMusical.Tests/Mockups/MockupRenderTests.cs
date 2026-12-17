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

	[VerifyTest]
	public void TheSameSourceGivesTheSameSvg() =>
		Mockup.Default.RenderSvg(Screen).Should().Be(Mockup.Default.RenderSvg(Screen));

	[VerifyTest]
	public void WritingAMockupAsTextIsNotBuilt() =>
		Throws<NotSupportedException>(() => Mockup.Default.Write(MockupParserTests.Parse(Screen)));

	private static MockupLayout Layout(string source)
	{
		var document = MockupParserTests.Parse(source);
		var styles = Mockup.Default.ResolveStyles(document);
		var context = new SplashTheMusical.Diagrams.DiagramRenderContext(styles.Config, "mermaid", TextMeasurer.Default, SplashTheMusical.Icons.IconRegistry.Default, [], ResourceLimits.Default);
		return (MockupLayout)Mockup.Module.LayoutDocument(document, context);
	}
}
