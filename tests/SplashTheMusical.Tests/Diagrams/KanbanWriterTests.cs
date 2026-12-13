using SplashTheMusical.Diagrams.Kanban;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class KanbanWriterTests
{
	[VerifyTest]
	public void WritesOneNodePerLineWithItsIndentation()
	{
		var document = new KanbanBuilder()
			.Column("todo", "To do")
			.Card("docs", "Write docs", assigned: "knsv", ticket: "MC-2037", priority: "High")
			.Column(null, "Done")
			.Card("tests", "Write tests")
			.Build();
		document.Nodes[1].Icon = "star";
		document.Nodes[1].CssClasses = "urgent wide";
		document.Nodes.Add(new KanbanNode(4, "plain"));
		document.Nodes.Add(new KanbanNode(4, null, "Bang") { Shape = KanbanNodeShape.Bang, Metadata = new KanbanMetadata() });
		document.Nodes.Add(new KanbanNode(4, "label", "text") { Metadata = new KanbanMetadata { Label = "Shown", Icon = "i" } });

		Mermaid.Default.Write(document).Should().Be("""
			kanban
			  todo[To do]
			    docs[Write docs]@{ assigned: "knsv", ticket: "MC-2037", priority: "High" }
			    ::icon(star)
			    :::urgent wide
			  [Done]
			    tests[Write tests]
			    plain
			    ))Bang((@{ }
			    label(-text)@{ label: "Shown", icon: "i" }

			""".Replace("\r", "", StringComparison.Ordinal));
	}

	[VerifyTest]
	[Row(KanbanNodeShape.Default, "a(-x)")]
	[Row(KanbanNodeShape.RoundedRect, "a(x)")]
	[Row(KanbanNodeShape.Rect, "a[x]")]
	[Row(KanbanNodeShape.Circle, "a((x))")]
	[Row(KanbanNodeShape.Cloud, "a)x(")]
	[Row(KanbanNodeShape.Bang, "a))x((")]
	[Row(KanbanNodeShape.Hexagon, "a{{x}}")]
	public void WritesTheDelimitersOfEachShape(KanbanNodeShape shape, string written)
	{
		var document = new KanbanDocument { Nodes = [new KanbanNode(2, "a", "x") { Shape = shape }] };

		Mermaid.Default.Write(document).Should().Be($"kanban\n  {written}\n");
		Mermaid.Default.Parse(Mermaid.Default.Write(document)).Should().BeOfType<KanbanDocument>().Which.Nodes[0].Shape.Should().Be(shape);
	}

	[VerifyTest]
	[Row("x)", KanbanNodeShape.Rect, "[\"x)\"]")]
	[Row("\"x", KanbanNodeShape.Rect, "[\"x]")]
	[Row("-x", KanbanNodeShape.RoundedRect, "(\"-x\")")]
	[Row("-x", KanbanNodeShape.Rect, "[-x]")]
	[Row("-", KanbanNodeShape.Default, "(-\"-\")")]
	[Row("-", KanbanNodeShape.Circle, "((\"-\"))")]
	[Row("-", KanbanNodeShape.Rect, "[-]")]
	[Row("a}b", KanbanNodeShape.Rect, "[\"a}b\"]")]
	[Row("a\nb", KanbanNodeShape.Rect, "[a\nb]")]
	[Row(" x ", KanbanNodeShape.Rect, "[ x ]")]
	public void QuotesTextOnlyWhenTheLexerWouldReadItOtherwise(string text, KanbanNodeShape shape, string written)
	{
		var document = new KanbanDocument { Nodes = [new KanbanNode(2, null, text) { Shape = shape }] };

		if (text.StartsWith('"'))
		{
			Throws<ArgumentException>(() => Mermaid.Default.Write(document));
			return;
		}

		Mermaid.Default.Write(document).Should().Be($"kanban\n  {written}\n");
		RoundTrip(document);
	}

	[VerifyTest]
	public void EscapesTheValuesOfABlock()
	{
		var document = new KanbanDocument
		{
			Nodes = [new KanbanNode(2, "a") { Metadata = new KanbanMetadata { Label = "a \"b\" }\n#quot; 100%", Ticket = "x^y" } }],
		};

		Mermaid.Default.Write(document).Should().Be("kanban\n  a@{ label: \"a \\x22b\\x22 }\\n#quot; 100\\x25\", ticket: \"x^y\" }\n");
		RoundTrip(document);
	}

	public static IEnumerable<KanbanDocument> Unwritable() =>
	[
		Document(new KanbanNode(2, " a")),
		Document(new KanbanNode(2, "a(b")),
		Document(new KanbanNode(2, "a@b")),
		Document(new KanbanNode(2, "kanban")),
		Document(new KanbanNode(2, "Kanban board")),
		Document(new KanbanNode(2, ":::a")),
		Document(new KanbanNode(2, "%%a")),
		Document(new KanbanNode(2, "a") { Shape = KanbanNodeShape.Rect }),
		Document(new KanbanNode(2, null, "")),
		Document(new KanbanNode(2, null, "a\")")),
		Document(new KanbanNode(2, null, "`a)")),
		Document(new KanbanNode(2, "a") { Icon = "x)" }),
		Document(new KanbanNode(2, "a") { Icon = "" }),
		Document(new KanbanNode(2, "a") { CssClasses = "x\ny" }),
		Document(new KanbanNode(2, "a") { Metadata = new KanbanMetadata { Ticket = "" } }),
		Document(new KanbanNode(2, "a\r")),
		Document(new KanbanNode(2, "a"), new KanbanNode(1, "b"), new KanbanNode(2, "c")),
	];

	[VerifyTest]
	[RowSource(nameof(Unwritable), DeterministicReplay = true)]
	public void RefusesAValueThatDoesNotReadBackAsItself(KanbanDocument document) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(document));

	[VerifyTest]
	public void ANodeBelowTheFirstIsWrittenWhenItIsTheLast()
	{
		var document = Document(new KanbanNode(2, "a"), new KanbanNode(0, "b"));

		Mermaid.Default.Write(document).Should().Be("kanban\n  a\nb\n");
		RoundTrip(document);
	}

	private static KanbanDocument Document(params KanbanNode[] nodes) => new() { Nodes = [.. nodes] };

	private static void RoundTrip(KanbanDocument document)
	{
		var parsed = Mermaid.Default.Parse(Mermaid.Default.Write(document));

		DocumentDump.Lines(parsed).Should().Equal(DocumentDump.Lines(document));
	}
}
