using SplashTheMusical.Tests.Rendering;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests;

/// <summary>
/// The stylesheet text, the compiled rules and the markers <see cref="MermaidStyles"/> keeps are written for any SVG id,
/// so renders of one instance under different ids each carry their own id.
/// </summary>
public class StyleContentsTests
{
	private const string Styled = """
		flowchart LR
		  classDef hot fill:#f96,stroke:#333,color:#fff
		  A[Start]:::hot --> B{Choice}
		  B -->|yes| C[Done]
		  B -.-> D((Other))
		  style D fill:#9cf,stroke:#036,stroke-width:2px
		  linkStyle 1 stroke:#f00,stroke-width:3px
		  linkStyle 2 stroke:#0a0
		""";

	private const string State = "stateDiagram-v2\n  [*] --> Still\n  Still --> Moving\n  Moving --> [*]\n";

	private const string Class = "classDiagram\n  Animal <|-- Duck\n  Animal *-- Leg\n  Animal o-- Tail\n  Duck ..> Pond\n";

	private const string Sequence = "sequenceDiagram\n  Alice->>Bob: Hi\n  Bob-->>Alice: Hello\n  Alice-xBob: Bye\n";

	private const string C4 = "C4Context\n  Person(a, \"A\")\n  System(b, \"B\")\n  Rel(a, b, \"Uses\")\n";

	public static IEnumerable<string> Sources() => [Styled, State, Class, Sequence, C4];

	[Test]
	[MethodDataSource(nameof(Sources))]
	public void TwoIdsFromOneInstanceEachCarryTheirOwnId(string source)
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var mermaid = new Mermaid();
			var alpha = Render(mermaid, source, "svgAlpha", output);
			var bravo = Render(mermaid, source, "svgBravo", output);
			var alphaAgain = Render(mermaid, source, "svgAlpha", output);

			alpha.Should().NotContain("svgBravo", $"{output}");
			bravo.Should().NotContain("svgAlpha", $"{output}");
			bravo.Replace("svgBravo", "svgAlpha", StringComparison.Ordinal).Should().Be(alpha, $"{output}");
			alphaAgain.Should().Be(alpha, $"{output}");
			bravo.Should().Be(Render(new Mermaid(styleCache: MermaidStyleCache.None), source, "svgBravo", output), $"{output}");
		}
	}

	[Test]
	public void EveryRuleAndMarkerOfAStyledFlowchartCarriesTheRendersId()
	{
		var mermaid = new Mermaid();
		Render(mermaid, Styled, "svgAlpha", SvgOutput.Stylesheet);
		var bravo = Render(mermaid, Styled, "svgBravo", SvgOutput.Stylesheet);

		var style = bravo[(bravo.IndexOf("<style>", StringComparison.Ordinal) + 7)..bravo.IndexOf("</style>", StringComparison.Ordinal)];
		var rules = style.Split('}', StringSplitOptions.RemoveEmptyEntries).Where(r => r.StartsWith('#')).ToList();
		rules.Count.Should().BeGreaterThan(100);
		rules.All(r => r.StartsWith("#svgBravo", StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', rules.Where(r => !r.StartsWith("#svgBravo", StringComparison.Ordinal)))}");
		style.Should().Contain("#svgBravo .hot span{fill:rgb(255, 153, 102)!important;");
		style.Should().Contain(".stm-style-");
		bravo.Should().Contain("id=\"svgBravo_flowchart-v2-pointEnd\"");
		bravo.Should().Contain("marker-end=\"url(#svgBravo_flowchart-v2-pointEnd");
	}

	[Test]
	public void TheStateMarkerRuleNamesTheRendersId()
	{
		var mermaid = new Mermaid();
		Render(mermaid, State, "svgAlpha", SvgOutput.Stylesheet);
		var bravo = Render(mermaid, State, "svgBravo", SvgOutput.Stylesheet);

		bravo.Should().Contain("#svgBravo defs #svgBravo_stateDiagram-barbEnd{");
		bravo.Should().Contain("id=\"svgBravo_stateDiagram-barbEnd\"");
	}

	[Test]
	public void StylesPassedInAreWrittenUnderTheCallsId()
	{
		var mermaid = new Mermaid();
		var styles = mermaid.ResolveStyles(mermaid.Parse(Styled));

		var given = mermaid.RenderSvg(Styled, new RenderOptions { Styles = styles, SvgId = "svgCharlie" });

		given.Should().Be(Render(new Mermaid(styleCache: MermaidStyleCache.None), Styled, "svgCharlie", SvgOutput.Stylesheet));
	}

	private static string Render(Mermaid mermaid, string source, string id, SvgOutput output) =>
		SvgDocuments.Checked(mermaid.RenderSvg(source, new RenderOptions { SvgId = id, Output = output, Now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) }));
}
