using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>A <c>pre</c> and <c>white-space: pre</c>, which keep a text's spaces and line breaks and do not wrap.</summary>
public class MockupPreTests
{
	private const string Script = """
		mockup
		preset: none
		canvas: { width: 120 }
		body:
		  - pre: |
		      def deploy(plan):
		          if plan.ready:
		              ship(plan)   # now

		          return plan
		""";

	/// <summary>The advance of each character of Liberation Mono, 1229 of its 2048 units, at 16 px.</summary>
	private const double Advance = 1229.0 / 2048 * 16;

	[VerifyTest]
	public void APreDrawsEachLineWhereItIsWrittenWithItsSpacesAndDoesNotWrap()
	{
		var layout = Layout(Script);
		var text = layout.Root.Children[0].Children[0];
		var content = layout.Texts.Text(text.Run);
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);

		lines.Select(l => content.Substring(l.Start, l.Length)).Should().Equal(
			["def deploy(plan):", "    if plan.ready:", "        ship(plan)   # now", "", "    return plan"]);
		lines.Select(l => Math.Round(l.Width - (l.Length * Advance), 9)).Should().Equal([0.0, 0, 0, 0, 0]);
		layout.Texts.MinWidth(text.Run).Should().BeApproximately("        ship(plan)   # now".Length * Advance, 1e-9);
		layout.Texts.Font(text.Run).Family.Should().Be("monospace");
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void EachPartAfterARunOfSpacesIsDrawnAtItsOwnX(bool attributes)
	{
		var layout = Layout(Script);
		var text = layout.Root.Children[0].Children[0];
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);
		var svg = Mockup.Default.RenderSvg(Script, new RenderOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });

		// The attribute output gives each tspan the y of its text.
		string Part(int columns, int line, string part) =>
			$"<tspan x=\"{Js(columns * Advance)}\"{(attributes ? $" y=\"{Js(lines[line].Top + lines[line].Baseline)}\"" : "")}>{part}</tspan>";

		svg.Should().Contain(Part(0, 0, "def deploy(plan):"));
		svg.Should().Contain(Part(4, 1, "if plan.ready:"));
		svg.Should().Contain(Part(8, 2, "ship(plan)") + Part(21, 2, "# now"));
		svg.Should().Contain(Part(4, 4, "return plan"));
		svg.Should().NotContain("\"> ");
	}

	[VerifyTest]
	public void ATabIsSpacesToTheNextColumnOfEightAndACarriageReturnIsDropped()
	{
		var layout = Layout("mockup\npreset: none\nbody:\n  - pre: \"a\\tb\\r\\n\\tc\\n12345678\\td\"\n");
		var text = layout.Root.Children[0].Children[0];

		layout.Texts.Text(text.Run).Should().Be("a       b\n        c\n12345678        d");
	}

	[VerifyTest]
	public void ABrInAPreKeepsTheSpacesAroundIt()
	{
		var layout = Layout("mockup\npreset: none\nbody:\n  - pre: [\"one \", br:, \"  two\"]\n");
		var text = layout.Root.Children[0].Children[0];
		var content = layout.Texts.Text(text.Run);

		layout.Texts.Lines(text.Run, text.Box.BoxWidth).Select(l => content.Substring(l.Start, l.Length)).Should().Equal(["one ", "  two"]);
	}

	[VerifyTest]
	public void ACodeInsideAPreInheritsItsSpaces()
	{
		var layout = Layout("mockup\npreset: none\nbody:\n  - pre:\n      - code: |\n          name    status\n          editor  ok\n");
		var text = layout.Root.Children[0].Children[0].Children[0];

		layout.Texts.Text(text.Run).Should().Be("name    status\neditor  ok");
	}

	[VerifyTest]
	public void WhiteSpacePreOnADivKeepsItsSpacesInItsOwnFont()
	{
		var layout = Layout("mockup\npreset: none\nstyle: |\n  div { white-space: pre }\nbody:\n  - div: \"  two  spaces\"\n");
		var text = layout.Root.Children[0].Children[0];

		layout.Texts.Text(text.Run).Should().Be("  two  spaces");
		layout.Texts.MinWidth(text.Run).Should().BeApproximately(TextMeasurer.Default.Measure("  two  spaces", new FontSpec("sans-serif", 16, 400, FontStyle.Normal)).Width, 1e-9);
	}

	[VerifyTest]
	public void AWideLineOverflowsItsBoxAndTheTextAfterABlankLineStaysOnItsLine()
	{
		var layout = Layout("mockup\npreset: none\nstyle: |\n  pre { width: 40px }\nbody:\n  - pre: |\n      a long line\n\n      b\n");
		var pre = layout.Root.Children[0];
		var text = pre.Children[0];
		var lines = layout.Texts.Lines(text.Run, text.Box.BoxWidth);

		pre.Box.BoxWidth.Should().Be(40);
		lines.Select(l => l.Length).Should().Equal([11, 0, 1]);
		lines[2].Top.Should().Be(2 * lines[0].Height);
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
