using SplashTheMusical.Diagrams.Sankey;

namespace SplashTheMusical.Tests.Diagrams;

public class SankeyParserTests
{
	[Test]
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

	[Test]
	public void ReadsTheHeaderInAnyCase()
	{
		Parse("sankey-BETA\na,b,1").Beta.Should().BeTrue();
		Parse("sankey\na,b,1").Beta.Should().BeFalse();
	}

	[Test]
	public void GivesEachNodeTextOneString()
	{
		var document = Parse("sankey\na,b,1\nb,c,2\n");

		ReferenceEquals(document.Links[0].Target, document.Links[1].Source).Should().BeTrue();
	}

	[Test]
	public void KeepsALineBreakInsideAQuotedFieldButNotARunOfThem()
	{
		var document = Parse("sankey\n\"a\n\n\nb\",\" c\n\",1\n");

		document.Links.Should().Equal([new SankeyLink("a\nb", "c", 1)]);
	}

	[Test]
	public void ReadsAFieldOfOnlySpaceAsAnEmptyText()
	{
		Parse("sankey\na,b,1\n  ,b,2").Links[1].Source.Should().BeEmpty();
	}

	[Test]
	[Arguments("1", 1)]
	[Arguments("-2.5e3xyz", -2500)]
	[Arguments(".5", 0.5)]
	[Arguments("5.", 5)]
	[Arguments("1e", 1)]
	[Arguments("1e+", 1)]
	[Arguments("+Infinity!", double.PositiveInfinity)]
	[Arguments("-Infinity", double.NegativeInfinity)]
	[Arguments("1e400", double.PositiveInfinity)]
	[Arguments("0x10", 0)]
	[Arguments("1_000", 1)]
	[Arguments("abc", double.NaN)]
	[Arguments(".", double.NaN)]
	[Arguments("-.e1", double.NaN)]
	[Arguments("\"\"\"7\"", double.NaN)]
	public void ReadsTheValueAsParseFloatDoes(string field, double expected)
	{
		Parse($"sankey\na,b,{field}").Links[0].Value.Should().Be(expected);
	}

	[Test]
	public void ReadsNegativeZero()
	{
		double.IsNegative(Parse("sankey\na,b,-0").Links[0].Value).Should().BeTrue();
	}

	[Test]
	[Arguments("sankey")]
	[Arguments("sankey\n")]
	[Arguments("sankey \na,b,1")]
	[Arguments("sankeyx\na,b,1")]
	[Arguments("sankey a,b,1")]
	[Arguments("sankey\na,b")]
	[Arguments("sankey\na,b,1,2")]
	[Arguments("sankey\na,,1")]
	[Arguments("sankey\na,b,")]
	[Arguments("sankey\n\"\",b,1")]
	[Arguments("sankey\na, \"b\",1")]
	[Arguments("sankey\na,\"b\" ,1")]
	[Arguments("sankey\n\"a,b,1")]
	[Arguments("sankey\na\"x,b,1")]
	[Arguments("sankey\na\tb,c,1")]
	[Arguments("sankey\nCafé,b,1")]
	[Arguments("sankey\n\"Café\",b,1")]
	[Arguments("sankey\na,b,1\n   \nc,d,1")]
	[Arguments("sankey\na#amp;b,c,1")]
	public void RefusesWhatMermaidRefuses(string source)
	{
		var mermaid = new Mermaid();

		mermaid.TryParse(source, out var document, out var diagnostics).Should().BeFalse();
		document.Should().BeNull();
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().ContainSingle();
	}

	[Test]
	public void RefusesToDrawLinksThatHoldACycle()
	{
		var mermaid = new Mermaid();

		Action render = () => mermaid.RenderSvg(mermaid.Parse("sankey\na,b,1\nb,c,1\nc,a,1"));

		render.Should().Throw<MermaidParseException>().Which.Message.Should().Contain("circular link");
		Action selfLink = () => mermaid.RenderSvg(mermaid.Parse("sankey\na,a,1"));
		selfLink.Should().Throw<MermaidParseException>();
		mermaid.RenderSvg(mermaid.Parse("sankey\na,b,1\nb,c,1\na,c,1")).Should().NotBeNull();
	}

	[Test]
	public void ReportsTheLineOfAnError()
	{
		new Mermaid().TryParse("sankey\na,b,1\nc,d\n", out _, out var diagnostics);

		diagnostics.Single().Line.Should().Be(3);
	}

	private static SankeyDocument Parse(string source) => (SankeyDocument)new Mermaid().Parse(source);
}
