using AwesomeAssertions;
using SplashTheMusical.Diagrams.Kanban;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class KanbanWriterTests
{
	[Test]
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

	[Test]
	[Arguments(KanbanNodeShape.Default, "a(-x)")]
	[Arguments(KanbanNodeShape.RoundedRect, "a(x)")]
	[Arguments(KanbanNodeShape.Rect, "a[x]")]
	[Arguments(KanbanNodeShape.Circle, "a((x))")]
	[Arguments(KanbanNodeShape.Cloud, "a)x(")]
	[Arguments(KanbanNodeShape.Bang, "a))x((")]
	[Arguments(KanbanNodeShape.Hexagon, "a{{x}}")]
	public void WritesTheDelimitersOfEachShape(KanbanNodeShape shape, string written)
	{
		var document = new KanbanDocument { Nodes = [new KanbanNode(2, "a", "x") { Shape = shape }] };

		Mermaid.Default.Write(document).Should().Be($"kanban\n  {written}\n");
		Mermaid.Default.Parse(Mermaid.Default.Write(document)).Should().BeOfType<KanbanDocument>().Which.Nodes[0].Shape.Should().Be(shape);
	}

	[Test]
	[Arguments("x)", KanbanNodeShape.Rect, "[\"x)\"]")]
	[Arguments("\"x", KanbanNodeShape.Rect, "[\"x]")]
	[Arguments("-x", KanbanNodeShape.RoundedRect, "(\"-x\")")]
	[Arguments("-x", KanbanNodeShape.Rect, "[-x]")]
	[Arguments("-", KanbanNodeShape.Default, "(-\"-\")")]
	[Arguments("-", KanbanNodeShape.Circle, "((\"-\"))")]
	[Arguments("-", KanbanNodeShape.Rect, "[-]")]
	[Arguments("a}b", KanbanNodeShape.Rect, "[\"a}b\"]")]
	[Arguments("a\nb", KanbanNodeShape.Rect, "[a\nb]")]
	[Arguments(" x ", KanbanNodeShape.Rect, "[ x ]")]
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

	[Test]
	public void EscapesTheValuesOfABlock()
	{
		var document = new KanbanDocument
		{
			Nodes = [new KanbanNode(2, "a") { Metadata = new KanbanMetadata { Label = "a \"b\" }\n#quot; 100%", Ticket = "x^y" } }],
		};

		Mermaid.Default.Write(document).Should().Be("kanban\n  a@{ label: \"a \\x22b\\x22 }\\n#quot; 100\\x25\", ticket: \"x^y\" }\n");
		RoundTrip(document);
	}

	public static IEnumerable<Func<KanbanDocument>> Unwritable() =>
	[
		() => Document(new KanbanNode(2, " a")),
		() => Document(new KanbanNode(2, "a(b")),
		() => Document(new KanbanNode(2, "a@b")),
		() => Document(new KanbanNode(2, "kanban")),
		() => Document(new KanbanNode(2, "Kanban board")),
		() => Document(new KanbanNode(2, ":::a")),
		() => Document(new KanbanNode(2, "%%a")),
		() => Document(new KanbanNode(2, "a") { Shape = KanbanNodeShape.Rect }),
		() => Document(new KanbanNode(2, null, "")),
		() => Document(new KanbanNode(2, null, "a\")")),
		() => Document(new KanbanNode(2, null, "`a)")),
		() => Document(new KanbanNode(2, "a") { Icon = "x)" }),
		() => Document(new KanbanNode(2, "a") { Icon = "" }),
		() => Document(new KanbanNode(2, "a") { CssClasses = "x\ny" }),
		() => Document(new KanbanNode(2, "a") { Metadata = new KanbanMetadata { Ticket = "" } }),
		() => Document(new KanbanNode(2, "a\r")),
		() => Document(new KanbanNode(2, "a"), new KanbanNode(1, "b"), new KanbanNode(2, "c")),
	];

	[Test]
	[MethodDataSource(nameof(Unwritable))]
	public void RefusesAValueThatDoesNotReadBackAsItself(KanbanDocument document) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(document));

	[Test]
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
