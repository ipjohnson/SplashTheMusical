using SplashTheMusical.Diagrams.Sankey;

namespace SplashTheMusical.Tests.Diagrams;

public class SankeyParserTests
{
	[VerifyTest]
	public void ReadsTheHeaderAndOneLinkPerRecord()
	{
		var document = Parse(""""
			sankey-beta

			Agricultural 'waste',Bio-conversion,124.729
			%% a comment
			  Bio-conversion ,"Losses, ""heat""", 26.862
			"""");

		(document.DiagramType, document.Beta).Should().Be(("sankey", true));
		document.Links.Should().Equal(
			[new SankeyLink("Agricultural 'waste'", "Bio-conversion", 124.729),
			new SankeyLink("Bio-conversion", "Losses, \"heat\"", 26.862)]);
	}

	[VerifyTest]
	public void ReadsTheHeaderInAnyCase()
	{
		Parse("sankey-BETA\na,b,1").Beta.Should().BeTrue();
		Parse("sankey\na,b,1").Beta.Should().BeFalse();
	}

	[VerifyTest]
	public void GivesEachNodeTextOneString()
	{
		var document = Parse("sankey\na,b,1\nb,c,2\n");

		ReferenceEquals(document.Links[0].Target, document.Links[1].Source).Should().BeTrue();
	}

	[VerifyTest]
	public void KeepsALineBreakInsideAQuotedFieldButNotARunOfThem()
	{
		var document = Parse("sankey\n\"a\n\n\nb\",\" c\n\",1\n");

		document.Links.Should().Equal([new SankeyLink("a\nb", "c", 1)]);
	}

	[VerifyTest]
	public void ReadsAFieldOfOnlySpaceAsAnEmptyText()
	{
		Parse("sankey\na,b,1\n  ,b,2").Links[1].Source.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("1", 1)]
	[Row("-2.5e3xyz", -2500)]
	[Row(".5", 0.5)]
	[Row("5.", 5)]
	[Row("1e", 1)]
	[Row("1e+", 1)]
	[Row("+Infinity!", double.PositiveInfinity)]
	[Row("-Infinity", double.NegativeInfinity)]
	[Row("1e400", double.PositiveInfinity)]
	[Row("0x10", 0)]
	[Row("1_000", 1)]
	[Row("abc", double.NaN)]
	[Row(".", double.NaN)]
	[Row("-.e1", double.NaN)]
	[Row("\"\"\"7\"", double.NaN)]
	public void ReadsTheValueAsParseFloatDoes(string field, double expected)
	{
		Parse($"sankey\na,b,{field}").Links[0].Value.Should().Be(expected);
	}

	[VerifyTest]
	public void ReadsNegativeZero()
	{
		double.IsNegative(Parse("sankey\na,b,-0").Links[0].Value).Should().BeTrue();
	}

	[VerifyTest]
	[Row("sankey")]
	[Row("sankey\n")]
	[Row("sankey \na,b,1")]
	[Row("sankeyx\na,b,1")]
	[Row("sankey a,b,1")]
	[Row("sankey\na,b")]
	[Row("sankey\na,b,1,2")]
	[Row("sankey\na,,1")]
	[Row("sankey\na,b,")]
	[Row("sankey\n\"\",b,1")]
	[Row("sankey\na, \"b\",1")]
	[Row("sankey\na,\"b\" ,1")]
	[Row("sankey\n\"a,b,1")]
	[Row("sankey\na\"x,b,1")]
	[Row("sankey\na\tb,c,1")]
	[Row("sankey\nCafé,b,1")]
	[Row("sankey\n\"Café\",b,1")]
	[Row("sankey\na,b,1\n   \nc,d,1")]
	[Row("sankey\na#amp;b,c,1")]
	public void RefusesWhatMermaidRefuses(string source)
	{
		var mermaid = new Mermaid();

		mermaid.TryParse(source, out var document, out var diagnostics).Should().BeFalse();
		document.Should().BeNull();
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().ContainSingle();
	}

	[VerifyTest]
	public void RefusesToDrawLinksThatHoldACycle()
	{
		var mermaid = new Mermaid();

		Action render = () => mermaid.RenderSvg(mermaid.Parse("sankey\na,b,1\nb,c,1\nc,a,1"));

		render.Should().Throw<MermaidParseException>().Which.Message.Should().Contain("circular link");
		Action selfLink = () => mermaid.RenderSvg(mermaid.Parse("sankey\na,a,1"));
		selfLink.Should().Throw<MermaidParseException>();
		mermaid.RenderSvg(mermaid.Parse("sankey\na,b,1\nb,c,1\na,c,1")).Should().NotBeNull();
	}

	[VerifyTest]
	public void ReportsTheLineOfAnError()
	{
		new Mermaid().TryParse("sankey\na,b,1\nc,d\n", out _, out var diagnostics);

		diagnostics.Single().Line.Should().Be(3);
	}

	private static SankeyDocument Parse(string source) => (SankeyDocument)new Mermaid().Parse(source);
}
