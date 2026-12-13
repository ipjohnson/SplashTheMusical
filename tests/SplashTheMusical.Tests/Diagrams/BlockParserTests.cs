using SplashTheMusical.Diagrams.Block;

namespace SplashTheMusical.Tests.Diagrams;

public class BlockParserTests
{
	[VerifyTest]
	public void ReadsBlocksColumnsAndWidths()
	{
		var document = Parse("block-beta\n  columns 3\n  a[\"A label\"] b:2 c(\"round\")\n  d:0\n  columns auto\n");

		document.DiagramType.Should().Be("block");
		((BlockColumns)document.Statements[0]).Columns.Should().Be(3);
		var nodes = document.Statements.Skip(1).Take(4).Cast<BlockNode>().Select(n => (n.Id, n.Label, n.Shape, n.Width));
		nodes.Should().Equal([("a", "A label", BlockShape.Square, 1), ("b", null, BlockShape.Na, 2), ("c", "round", BlockShape.Round, 1), ("d", null, BlockShape.Na, 0)]);
		((BlockColumns)document.Statements[5]).Columns.Should().NotHaveValue();
	}

	[VerifyTest]
	public void ReadsEveryShapeFromItsBrackets()
	{
		var document = Parse("""
			block
			  a["x"] b("x") c(("x")) d>"x"] e{"x"} f{{"x"}} g(["x"]) h[["x"]] i[("x")] j((("x")))
			  k[/"x"/] l[\"x"\] m[/"x"\] n[\"x"/] o[/"x"] p(-"x"-)
			""");

		document.Statements.Cast<BlockNode>().Select(n => n.Shape).Should().Equal(
			[BlockShape.Square, BlockShape.Round, BlockShape.Circle, BlockShape.RectLeftInvArrow, BlockShape.Diamond,
			BlockShape.Hexagon, BlockShape.Stadium, BlockShape.Subroutine, BlockShape.Cylinder, BlockShape.DoubleCircle,
			BlockShape.LeanRight, BlockShape.LeanLeft, BlockShape.Trapezoid, BlockShape.InvTrapezoid, BlockShape.Na, BlockShape.Na]);
	}

	[VerifyTest]
	public void KeepsTheSpaceAroundABlockArrowsDirectionsAsTheDbDoes()
	{
		var arrow = (BlockNode)Parse("block\n  a<[\"go\"]>( right, x y):2\n").Statements[0];

		(arrow.Shape, arrow.Label, arrow.Width).Should().Be((BlockShape.BlockArrow, "go", 2));
		arrow.Directions.Should().Equal([" right", "x ", "y"]);
	}

	[VerifyTest]
	public void ReadsTheArrowheadsAndTheLineOfTheLastLinkToken()
	{
		var document = Parse("block\n  A -- \"x\" x--o B\n  C <-- \"y\" --> D\n  E ==> F\n  G -.- H\n  I --- J\n  K <--> L\n");

		var links = document.Statements.Cast<BlockEdge>().Select(e => e.Links.Single()).Select(l => (l.Label, l.Start, l.End, l.Stroke));
		links.Should().Equal(
			[("x", BlockArrowHead.Cross, BlockArrowHead.Circle, BlockStroke.Normal),
			("y", BlockArrowHead.None, BlockArrowHead.Point, BlockStroke.Normal),
			(null, BlockArrowHead.None, BlockArrowHead.Point, BlockStroke.Thick),
			(null, BlockArrowHead.None, BlockArrowHead.None, BlockStroke.Dotted),
			(null, BlockArrowHead.None, BlockArrowHead.None, BlockStroke.Normal),
			(null, BlockArrowHead.Point, BlockArrowHead.Point, BlockStroke.Normal)]);
	}

	[VerifyTest]
	public void KeepsAChainAndItsShapes()
	{
		var edge = (BlockEdge)Parse("block\n  A:2 --> B(\"b\") --> C\n").Statements.Single();

		edge.Nodes.Select(n => (n.Id, n.Width, n.Shape)).Should().Equal([("A", 2, BlockShape.Na), ("B", 1, BlockShape.Round), ("C", 1, BlockShape.Na)]);
		edge.Links.Should().HaveCount(2);
	}

	[VerifyTest]
	public void ReadsCompositesAndSpaces()
	{
		var document = Parse("block\n  block:G[\"g\"]:2\n    columns 2\n    space:3\n    x\n  end\n  block-beta\n    y space\n  end\n");

		var named = (BlockComposite)document.Statements[0];
		var header = (BlockNode)named.Header!;
		(header.Id, header.Label, header.Width).Should().Be(("G", "g", 2));
		((BlockSpace)named.Statements[1]).Width.Should().Be(3);
		((BlockNode)named.Statements[2]).Id.Should().Be("x");
		var anonymous = (BlockComposite)document.Statements[1];
		anonymous.Header.Should().BeNull();
		((BlockSpace)anonymous.Statements[1]).Width.Should().Be(1);
	}

	[VerifyTest]
	public void ReadsClassesAndStylesAsTheDbSplitsThem()
	{
		var document = Parse("block\n  A\n  a\n  classDef blue fill:#6e6ce6,stroke:#333;\n  class A, B blue\n  style A fill:#969;\n  style a-b fill:red\n");

		var definition = (BlockClassDefinition)document.Statements[2];
		(definition.Name, string.Join("|", definition.Styles)).Should().Be(("blue", "fill:#6e6ce6|stroke:#333"));
		var assignment = (BlockClassAssignment)document.Statements[3];
		assignment.Ids.Should().Equal(["A", " B"]);
		assignment.ClassName.Should().Be("blue");
		((BlockStyle)document.Statements[4]).Styles.Should().Equal(["fill:#969"]);
		var dashed = (BlockStyle)document.Statements[5];
		(dashed.Id, dashed.Styles.Single()).Should().Be(("a", "-b fill:red"));
	}

	[VerifyTest]
	public void KeepsEntityCodesAsWritten()
	{
		var node = (BlockNode)Parse("block\n  n#35;1[\"#quot;q#quot; &amp;\"]\n").Statements[0];

		(node.Id, node.Label).Should().Be(("n#35;1", "#quot;q#quot; &amp;"));
	}

	[VerifyTest]
	[Row("block\n  accDescr {}\n  A\n")]
	[Row("block\n  %%\n  A\n")]
	[Row("block\n  A ~~~ B\n")]
	[Row("block\n  columns\n  auto\n")]
	[Row("block\n  a,b\n  style a,b fill:red\n")]
	[Row("block\n  style Z\n")]
	[Row("block\n  class Z foo\n  style Z fill:red\n")]
	[Row("block\n  block:G --> H\n    X\n  end\n")]
	public void AcceptsWhatMermaidJsAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));

	[VerifyTest]
	[Row("block")]
	[Row("block\n  block\n  end\n")]
	[Row("block\n  A\n  end\n")]
	[Row("block\n  A\n  style B fill:red\n")]
	[Row("block\n  A --> B --> C\n  style A fill:red\n")]
	[Row("block\n  default\n")]
	[Row("block\n  A[\"`md`\"]\n")]
	[Row("block\n  A\n  classDef foo\n")]
	[Row("block\n  classDef DEFAULT fill:red\n  A\n")]
	[Row("block\n  A --> B:2\n")]
	[Row("block\n  A[ \"b\"]\n")]
	[Row("block\n  space :2\n")]
	[Row("block\n  accTitle: x\n  A\n")]
	[Row("block\n  A -- \"x\" -->\n")]
	[Row("block-beta\ntitle Release train\n  Plan(Plan)\n")]
	public void RefusesWhatMermaidJsRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	public void ReadsANumberPastTheLargestIntAsIt()
	{
		var node = (BlockNode)Parse("block\n  A:99999999999\n").Statements[0];

		node.Width.Should().Be(int.MaxValue);
	}

	[VerifyTest]
	public void FailsToLayOutColumnsZeroAsMermaidJsDoes()
	{
		var document = Parse("block\n  columns 0\n  A B\n");

		Action render = () => Mermaid.Default.RenderSvg(document);

		render.Should().Throw<MermaidParseException>().Which.Message.Should().Contain("Columns must be an integer !== 0.");
	}

	private static BlockDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));
		return (BlockDocument)document!;
	}
}
