using SplashTheMusical.Diagrams.Mindmap;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="MindmapParser"/>. The sources of the acceptance tests went through the oracle's mermaid.js 12.3.0, which
/// accepted and refused them as the tests say.
/// </summary>
public class MindmapParserTests
{
	[VerifyTest]
	public void BuildsTheTreeFromTheIndentation()
	{
		var document = Parse("""
			mindmap
			  root((Plans))
			    Work
			      ship[Ship it]
			      ::icon(fa fa-ship)
			    Home
			    :::warm cozy
			""");

		document.DiagramType.Should().Be("mindmap");
		var root = document.Root!;
		(root.Id, root.Label, root.Shape, root.Level).Should().Be(("root", "Plans", MindmapShape.Circle, (int?)0));
		root.Children.Select(c => (c.Label, c.Level)).Should().Equal([("Work", (int?)2), ("Home", 2)]);
		var ship = root.Children[0].Children.Single();
		(ship.Id, ship.Label, ship.Shape, ship.Level, ship.Icon).Should().Be(("ship", "Ship it", MindmapShape.Rect, (int?)4, "fa fa-ship"));
		root.Children[1].Class.Should().Be("warm cozy");
	}

	[VerifyTest]
	public void ReadsEachShapeFromItsOpeningBracketAndRoundedOnlyWithALoneClose()
	{
		var root = Parse("""
			mindmap
			  r
			    a[x]
			    b(x)
			    c((x))
			    d)x(
			    e))x((
			    f{{x}}
			    g(-x(-
			    h(x]
			    i((x)
			""").Root!;

		root.Children.Select(c => c.Shape).Should().Equal(
			[MindmapShape.Rect, MindmapShape.RoundedRect, MindmapShape.Circle, MindmapShape.Cloud, MindmapShape.Bang,
			MindmapShape.Hexagon, MindmapShape.Default, MindmapShape.Cloud, MindmapShape.Circle]);
	}

	[VerifyTest]
	public void KeepsTheLevelsOfUnevenIndentation()
	{
		var root = Parse("mindmap\n  root\n          deep first\n      shallower sibling\n        its child\n    shallowest sibling\n").Root!;

		root.Children.Select(c => (c.Label, c.Level)).Should().Equal([("deep first", (int?)8), ("shallower sibling", 4), ("shallowest sibling", 2)]);
		root.Children[1].Children.Single().Level.Should().Be(6);
	}

	[VerifyTest]
	public void ReadsQuotedAndMarkdownLabelsWithoutTheirQuotes()
	{
		var root = Parse("mindmap\n  r(\"a ) b\")\n    g[\"`Markdown **string**`\"]\n    [Two\n  lines]\n    entity #quot; code\n").Root!;

		root.Label.Should().Be("a ) b");
		root.Children.Select(c => c.Label).Should().Equal(["Markdown **string**", "Two\n  lines", "entity #quot; code"]);
	}

	[VerifyTest]
	public void TheLastIconAndClassOfANodeWin()
	{
		var node = Parse("mindmap\n  root\n  ::icon(a)\n  :::b\n  ::ICON(c)\n  :::  d e  \n  ::icon()\n").Root!;

		(node.Icon, node.Class).Should().Be(("c", "  d e  "));
	}

	[VerifyTest]
	public void AnEmptyMindmapHasNoRoot()
	{
		Parse("mindmap\n").Root.Should().BeNull();
	}

	[VerifyTest]
	[Row("mindmap\n  root\n", true)]
	[Row("mindmap", false)]
	[Row("mindmap\n", true)]
	[Row("mindmap root\n   child\n", true)]
	[Row("mindmap\n::icon(x)\nroot\n", false)]
	[Row("mindmap\n  :::c\n  root\n", false)]
	[Row("mindmap\nroot\n  a\n    b\n  c\nd\n", false)]
	[Row("mindmap\n    root\n  x\n", false)]
	[Row("mindmap\n    root\n    fakeRoot\n", false)]
	[Row("mindmap\n  root[\"a\" b]\n", false)]
	[Row("mindmap\n  root[]\n", false)]
	[Row("mindmap\n  root[\"\"]\n", false)]
	[Row("mindmap\n  a{b}\n", false)]
	[Row("mindmap\n  root\n    a}b\n", false)]
	[Row("mindmap\n  root[a}b]\n", false)]
	[Row("mindmap\n  Mindmap\n", false)]
	[Row("mindmap\n  mindmapping\n", true)]
	[Row("mindmap\n  root[\"`a\"]\n", false)]
	[Row("mindmap\n  root\n    a -) b\n", false)]
	[Row("mindmap\n  root\n  ::icon(abc\n", false)]
	[Row("mindmap\n  root(a) %% c\n    child\n", true)]
	[Row("mindmap\n  root %% not a comment\n", true)]
	[Row("mindmap\n  r\n    \n    a\n", true)]
	[Row("mindmap\n\troot\n\t\tchild\n", true)]
	[Row("mindmap\n  r\n    ::x\n", true)]
	public void AcceptsAndRefusesAsMermaidDoes(string source, bool accepted)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().Be(accepted, string.Join("; ", diagnostics));
	}

	[VerifyTest]
	public void NamesTheNodeWithoutAParent()
	{
		Mermaid.Default.TryParse("mindmap\n  root\n  second\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Single().Message.Should().Be("There can be only one root. No parent could be found for (\"second\")");
		diagnostics.Single().Line.Should().Be(3);
	}

	[VerifyTest]
	public void RefusesATreeDeeperThanTheLimit()
	{
		var source = "mindmap\n" + string.Concat(Enumerable.Range(0, 5).Select(i => new string(' ', i + 1) + "n\n"));
		var options = new ParseOptions { Limits = ResourceLimits.Default with { MaxRecursionDepth = 4 } };

		Action parse = () => Mermaid.Default.Parse(source, options);

		parse.Should().Throw<MermaidResourceLimitException>().Which.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
	}

	private static MindmapDocument Parse(string source) =>
		(MindmapDocument)Mermaid.Default.Parse(source.Replace("\r", "", StringComparison.Ordinal));
}
