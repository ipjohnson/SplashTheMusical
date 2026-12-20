using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="KanbanParser"/> and <see cref="KanbanData"/>. The sources of the acceptance and data tests went through
/// the oracle's mermaid.js 12.3.0, which accepted and refused them, and gave the columns and cards, as the tests say.
/// </summary>
public class KanbanParserTests
{
	[VerifyTest]
	public void ReadsEveryPartOfANode()
	{
		var document = Parse("""
			kanban
			  todo[To do]
			    a(Write docs)@{ ticket: MC-2037, assigned: 'knsv', priority: 'High' }
			    ::icon(star)
			    :::urgent wide
			    ((Circle))
			    b
			""");

		document.DiagramType.Should().Be("kanban");
		document.Nodes.Select(n => (n.Indent, n.Id, n.Description, n.Shape)).Should().Equal(
			[(2, "todo", "To do", KanbanNodeShape.Rect),
			(4, "a", "Write docs", KanbanNodeShape.RoundedRect),
			(4, null, "Circle", KanbanNodeShape.Circle),
			(4, "b", null, KanbanNodeShape.Default)]);
		var card = document.Nodes[1];
		(card.Icon, card.CssClasses).Should().Be(("star", "urgent wide"));
		var metadata = card.Metadata!;
		(metadata.Label, metadata.Icon, metadata.Assigned, metadata.Ticket, metadata.Priority)
			.Should().Be(((string?)null, (string?)null, "knsv", "MC-2037", "High"));
		document.Nodes[0].Metadata.Should().BeNull();
	}

	[VerifyTest]
	[Row("kanban\n  a(-x)\n", KanbanNodeShape.Default)]
	[Row("kanban\n  -)x)\n", KanbanNodeShape.Default)]
	[Row("kanban\n  a-)x)\n", KanbanNodeShape.Cloud)]
	[Row("kanban\n  a(x)\n", KanbanNodeShape.RoundedRect)]
	[Row("kanban\n  a(x]\n", KanbanNodeShape.Cloud)]
	[Row("kanban\n  a)x(\n", KanbanNodeShape.Cloud)]
	[Row("kanban\n  a[x)\n", KanbanNodeShape.Rect)]
	[Row("kanban\n  a((x))\n", KanbanNodeShape.Circle)]
	[Row("kanban\n  a))x((\n", KanbanNodeShape.Bang)]
	[Row("kanban\n  a{{x}}\n", KanbanNodeShape.Hexagon)]
	public void TakesTheShapeFromTheDelimiters(string source, KanbanNodeShape shape) =>
		Parse(source).Nodes[0].Shape.Should().Be(shape);

	[VerifyTest]
	[Row("kanban\n  a[\"x)\"]\n", "x)")]
	[Row("kanban\n  a[\"`y`\"]\n", "y")]
	[Row("kanban\n  a[ \"b\" ]\n", " \"b\" ")]
	[Row("kanban\n  a[b\nc]\n", "b\nc")]
	[Row("kanban\n  a[x #quot; y]\n", "x #quot; y")]
	public void ReadsTheTextAsTheLexerGivesIt(string source, string text) =>
		Parse(source).Nodes[0].Description.Should().Be(text);

	[VerifyTest]
	[Row("kanban\n\n  a\n", false)]
	[Row("kanban root\n", true)]
	[Row("kanban\n  a\n b\n", true)]
	[Row("kanban\n  a\n b\n  c\n", false)]
	[Row("kanban\n  ::icon(x)\n  a\n", false)]
	[Row("kanban\n  a\n  ::icon()\n", true)]
	[Row("kanban\n  a@{ shape: rect }\n", true)]
	[Row("kanban\n  a@{ shape: kanbanItem }\n", false)]
	[Row("kanban\n  a@{\n}\n", false)]
	[Row("kanban\n  a@{}\n", true)]
	[Row("kanban\n  [x]\n    kanban board\n", false)]
	[Row("kanban\n  a\n  ::icon(x)\n  :::c1 c2\n", true)]
	[Row("kanban\n  a:::b\n", true)]
	[Row("kanban\n  a[x]:::b\n", false)]
	[Row("kanban\n\ta\n\t\tb\n", true)]
	[Row("kanban\n  a@{ x: ^ }\n", false)]
	[Row("kanban\n  a@{ shape: 1 }\n", false)]
	[Row("kanban\n  a\n\n\n", true)]
	[Row("kanban\n  a\n  \n  b\n", true)]
	[Row("kanban\n  a[x]@{ assigned: knsv }@{ ticket: 1 }\n", false)]
	[Row("kanban\n  a\n::icon(i)\n", true)]
	[Row("kanban %% c\n  a\n", true)]
	[Row("kanban\n  a %% not a comment\n    b(x) %% a comment\n", true)]
	[Row("kanban\n  a\n:::\nb\n", true)]
	[Row("kanban\n  a\n  ::icon(x\ny)\n", true)]
	[Row("kanban\n  a@{ k: {x: 1} }\n", false)]
	[Row("kanban\n  a\n    b@{\n    }\n", false)]
	[Row("kanban\n  <script>alert(1)</script>\n", false)]
	[Row("kanban\n", true)]
	[Row("kanban", false)]
	public void AcceptsAndRefusesAsMermaidJsDoes(string source, bool accepted)
	{
		var parsed = Mermaid.Default.TryParse(source, out _, out var diagnostics);

		parsed.Should().Be(accepted, string.Join('\n', diagnostics));
		if (!accepted)
		{
			diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().ContainSingle();
		}
	}

	[VerifyTest]
	[Row("kanban\n  a\n b\n  c\n", "Items without section detected, found section (\"b\")", 4, 3)]
	[Row("kanban\n  ::icon(x)\n  a\n", "Cannot set properties of undefined (setting 'icon')", 2, 10)]
	[Row("kanban\n  :::x\n  a\n", "Cannot set properties of undefined (setting 'cssClasses')", 2, 6)]
	[Row("kanban\n  a@{ shape: kanbanItem }\n", "No such shape: kanbanItem. Shape names should be lowercase.", 2, 3)]
	[Row("kanban\n  a@{\n}\n", "Cannot read properties of undefined (reading 'shape')", 2, 3)]
	[Row("kanban\n  a@{\n    null\n  }\n", "Cannot read properties of null (reading 'shape')", 2, 3)]
	public void FailsWithTheMessageOfTheDbAtTheStatementsFirstToken(string source, string message, int line, int column)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		var diagnostic = Single(diagnostics);
		diagnostic.Message.Should().Be(message);
		(diagnostic.Line, diagnostic.Column).Should().Be((line, column));
	}

	[VerifyTest]
	public void ReadsTheKeysOfABlockAsJavaScriptsStringGivesThem()
	{
		var document = Parse("kanban\n  a@{ label: 1 }\n    b@{ priority: 2, assigned: [1, 2], ticket: true }\n    c@{ label: 0, icon: '', ticket: 'x #quot; y' }\n");

		document.Nodes[0].Metadata!.Label.Should().Be("1");
		var b = document.Nodes[1].Metadata!;
		(b.Priority, b.Assigned, b.Ticket).Should().Be(("2", "1,2", "true"));
		var c = document.Nodes[2].Metadata!;
		(c.Label, c.Icon, c.Ticket).Should().Be(((string?)null, (string?)null, "x #quot; y"));
	}

	[VerifyTest]
	public void ReadsABlockOverSeveralLinesAndALineBreakInAStringAsABreakTag()
	{
		var document = Parse("kanban\n  a\n  b@{ label: x, assigned: y }\n    c@{\n      label: z\n      priority: Low\n    }\n    d@{ label: \"x\n     y\" }\n");

		(document.Nodes[2].Metadata!.Label, document.Nodes[2].Metadata!.Priority).Should().Be(("z", "Low"));
		document.Nodes[3].Metadata!.Label.Should().Be("x<br/>y");
	}

	[VerifyTest]
	public void GivesTheColumnsAndCardsOfGetData()
	{
		var document = Parse("kanban\n  a\n  a\n    b\n  [x]\n    [y]@{ label: '<b>z</b>', assigned: knsv }\n    ::icon(<i>i</i>)\n");

		var data = KanbanData.From(document).Nodes;

		data.Select(n => (n.IsGroup, n.ParentId, n.Id, n.Label)).Should().Equal(
			[(true, (string?)null, "a", "a"),
			(false, "a", "b", "b"),
			(true, null, "a", "a"),
			(false, "a", "b", "b"),
			(true, null, "x", "x"),
			(false, "x", "y", "<b>z</b>")]);
		(data[^1].Assigned, data[^1].Icon).Should().Be(("knsv", "<i>i</i>"));
	}

	[VerifyTest]
	public void GivesANodeWhoseIdSanitizesToNothingACountedId()
	{
		var document = new KanbanDocument
		{
			Nodes = [new KanbanNode(2, "<script>x</script>"), new KanbanNode(4, null, "<script>y</script>"), new KanbanNode(4, "c")],
		};

		KanbanData.From(document).Nodes.Select(n => (n.Id, n.ParentId)).Should().Equal([("kbn0", null), ("kbn1", "kbn0"), ("c", "kbn0")]);
	}

	[VerifyTest]
	public void ALayoutRefusesANodeAfterOneIndentedLessThanTheFirst()
	{
		var document = new KanbanDocument { Nodes = [new KanbanNode(2, "a"), new KanbanNode(1, "b"), new KanbanNode(2, "c")] };

		var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(document));

		thrown.Diagnostics[0].Message.Should().Be("Items without section detected, found section (\"b\")");
	}

	private static KanbanDocument Parse(string source) =>
		(KanbanDocument)Mermaid.Default.Parse(source.Replace("\r", "", StringComparison.Ordinal));
}
