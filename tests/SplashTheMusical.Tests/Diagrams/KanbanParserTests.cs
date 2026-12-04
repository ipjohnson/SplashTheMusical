using AwesomeAssertions;
using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="KanbanParser"/> and <see cref="KanbanData"/>. The sources of the acceptance and data tests went through
/// the oracle's mermaid.js 12.3.0, which accepted and refused them, and gave the columns and cards, as the tests say.
/// </summary>
public class KanbanParserTests
{
	[Test]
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
			(2, "todo", "To do", KanbanNodeShape.Rect),
			(4, "a", "Write docs", KanbanNodeShape.RoundedRect),
			(4, null, "Circle", KanbanNodeShape.Circle),
			(4, "b", null, KanbanNodeShape.Default));
		var card = document.Nodes[1];
		(card.Icon, card.CssClasses).Should().Be(("star", "urgent wide"));
		var metadata = card.Metadata!;
		(metadata.Label, metadata.Icon, metadata.Assigned, metadata.Ticket, metadata.Priority)
			.Should().Be(((string?)null, (string?)null, "knsv", "MC-2037", "High"));
		document.Nodes[0].Metadata.Should().BeNull();
	}

	[Test]
	[Arguments("kanban\n  a(-x)\n", KanbanNodeShape.Default)]
	[Arguments("kanban\n  -)x)\n", KanbanNodeShape.Default)]
	[Arguments("kanban\n  a-)x)\n", KanbanNodeShape.Cloud)]
	[Arguments("kanban\n  a(x)\n", KanbanNodeShape.RoundedRect)]
	[Arguments("kanban\n  a(x]\n", KanbanNodeShape.Cloud)]
	[Arguments("kanban\n  a)x(\n", KanbanNodeShape.Cloud)]
	[Arguments("kanban\n  a[x)\n", KanbanNodeShape.Rect)]
	[Arguments("kanban\n  a((x))\n", KanbanNodeShape.Circle)]
	[Arguments("kanban\n  a))x((\n", KanbanNodeShape.Bang)]
	[Arguments("kanban\n  a{{x}}\n", KanbanNodeShape.Hexagon)]
	public void TakesTheShapeFromTheDelimiters(string source, KanbanNodeShape shape) =>
		Parse(source).Nodes[0].Shape.Should().Be(shape);

	[Test]
	[Arguments("kanban\n  a[\"x)\"]\n", "x)")]
	[Arguments("kanban\n  a[\"`y`\"]\n", "y")]
	[Arguments("kanban\n  a[ \"b\" ]\n", " \"b\" ")]
	[Arguments("kanban\n  a[b\nc]\n", "b\nc")]
	[Arguments("kanban\n  a[x #quot; y]\n", "x #quot; y")]
	public void ReadsTheTextAsTheLexerGivesIt(string source, string text) =>
		Parse(source).Nodes[0].Description.Should().Be(text);

	[Test]
	[Arguments("kanban\n\n  a\n", false)]
	[Arguments("kanban root\n", true)]
	[Arguments("kanban\n  a\n b\n", true)]
	[Arguments("kanban\n  a\n b\n  c\n", false)]
	[Arguments("kanban\n  ::icon(x)\n  a\n", false)]
	[Arguments("kanban\n  a\n  ::icon()\n", true)]
	[Arguments("kanban\n  a@{ shape: rect }\n", true)]
	[Arguments("kanban\n  a@{ shape: kanbanItem }\n", false)]
	[Arguments("kanban\n  a@{\n}\n", false)]
	[Arguments("kanban\n  a@{}\n", true)]
	[Arguments("kanban\n  [x]\n    kanban board\n", false)]
	[Arguments("kanban\n  a\n  ::icon(x)\n  :::c1 c2\n", true)]
	[Arguments("kanban\n  a:::b\n", true)]
	[Arguments("kanban\n  a[x]:::b\n", false)]
	[Arguments("kanban\n\ta\n\t\tb\n", true)]
	[Arguments("kanban\n  a@{ x: ^ }\n", false)]
	[Arguments("kanban\n  a@{ shape: 1 }\n", false)]
	[Arguments("kanban\n  a\n\n\n", true)]
	[Arguments("kanban\n  a\n  \n  b\n", true)]
	[Arguments("kanban\n  a[x]@{ assigned: knsv }@{ ticket: 1 }\n", false)]
	[Arguments("kanban\n  a\n::icon(i)\n", true)]
	[Arguments("kanban %% c\n  a\n", true)]
	[Arguments("kanban\n  a %% not a comment\n    b(x) %% a comment\n", true)]
	[Arguments("kanban\n  a\n:::\nb\n", true)]
	[Arguments("kanban\n  a\n  ::icon(x\ny)\n", true)]
	[Arguments("kanban\n  a@{ k: {x: 1} }\n", false)]
	[Arguments("kanban\n  a\n    b@{\n    }\n", false)]
	[Arguments("kanban\n  <script>alert(1)</script>\n", false)]
	[Arguments("kanban\n", true)]
	[Arguments("kanban", false)]
	public void AcceptsAndRefusesAsMermaidJsDoes(string source, bool accepted)
	{
		var parsed = Mermaid.Default.TryParse(source, out _, out var diagnostics);

		parsed.Should().Be(accepted, string.Join('\n', diagnostics));
		if (!accepted)
		{
			diagnostics.Should().ContainSingle(d => d.Severity == DiagnosticSeverity.Error);
		}
	}

	[Test]
	[Arguments("kanban\n  a\n b\n  c\n", "Items without section detected, found section (\"b\")")]
	[Arguments("kanban\n  ::icon(x)\n  a\n", "Cannot set properties of undefined (setting 'icon')")]
	[Arguments("kanban\n  :::x\n  a\n", "Cannot set properties of undefined (setting 'cssClasses')")]
	[Arguments("kanban\n  a@{ shape: kanbanItem }\n", "No such shape: kanbanItem. Shape names should be lowercase.")]
	[Arguments("kanban\n  a@{\n}\n", "Cannot read properties of undefined (reading 'shape')")]
	[Arguments("kanban\n  a@{\n    null\n  }\n", "Cannot read properties of null (reading 'shape')")]
	public void FailsWithTheMessageOfTheDb(string source, string message)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		diagnostics.Single().Message.Should().Be(message);
	}

	[Test]
	public void ReadsTheKeysOfABlockAsJavaScriptsStringGivesThem()
	{
		var document = Parse("kanban\n  a@{ label: 1 }\n    b@{ priority: 2, assigned: [1, 2], ticket: true }\n    c@{ label: 0, icon: '', ticket: 'x #quot; y' }\n");

		document.Nodes[0].Metadata!.Label.Should().Be("1");
		var b = document.Nodes[1].Metadata!;
		(b.Priority, b.Assigned, b.Ticket).Should().Be(("2", "1,2", "true"));
		var c = document.Nodes[2].Metadata!;
		(c.Label, c.Icon, c.Ticket).Should().Be(((string?)null, (string?)null, "x #quot; y"));
	}

	[Test]
	public void ReadsABlockOverSeveralLinesAndALineBreakInAStringAsABreakTag()
	{
		var document = Parse("kanban\n  a\n  b@{ label: x, assigned: y }\n    c@{\n      label: z\n      priority: Low\n    }\n    d@{ label: \"x\n     y\" }\n");

		(document.Nodes[2].Metadata!.Label, document.Nodes[2].Metadata!.Priority).Should().Be(("z", "Low"));
		document.Nodes[3].Metadata!.Label.Should().Be("x<br/>y");
	}

	[Test]
	public void GivesTheColumnsAndCardsOfGetData()
	{
		var document = Parse("kanban\n  a\n  a\n    b\n  [x]\n    [y]@{ label: '<b>z</b>', assigned: knsv }\n    ::icon(<i>i</i>)\n");

		var data = KanbanData.From(document).Nodes;

		data.Select(n => (n.IsGroup, n.ParentId, n.Id, n.Label)).Should().Equal(
			(true, (string?)null, "a", "a"),
			(false, "a", "b", "b"),
			(true, null, "a", "a"),
			(false, "a", "b", "b"),
			(true, null, "x", "x"),
			(false, "x", "y", "<b>z</b>"));
		(data[^1].Assigned, data[^1].Icon).Should().Be(("knsv", "<i>i</i>"));
	}

	[Test]
	public void GivesANodeWhoseIdSanitizesToNothingACountedId()
	{
		var document = new KanbanDocument
		{
			Nodes = [new KanbanNode(2, "<script>x</script>"), new KanbanNode(4, null, "<script>y</script>"), new KanbanNode(4, "c")],
		};

		KanbanData.From(document).Nodes.Select(n => (n.Id, n.ParentId)).Should().Equal(("kbn0", null), ("kbn1", "kbn0"), ("c", "kbn0"));
	}

	[Test]
	public void ALayoutRefusesANodeAfterOneIndentedLessThanTheFirst()
	{
		var document = new KanbanDocument { Nodes = [new KanbanNode(2, "a"), new KanbanNode(1, "b"), new KanbanNode(2, "c")] };

		var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(document));

		Verify(() => thrown.Diagnostics[0].Message == "Items without section detected, found section (\"b\")");
	}

	private static KanbanDocument Parse(string source) =>
		(KanbanDocument)Mermaid.Default.Parse(source.Replace("\r", "", StringComparison.Ordinal));
}
