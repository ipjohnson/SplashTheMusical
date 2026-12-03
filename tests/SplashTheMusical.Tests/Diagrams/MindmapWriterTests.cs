using AwesomeAssertions;
using SplashTheMusical.Diagrams.Mindmap;

namespace SplashTheMusical.Tests.Diagrams;

public class MindmapWriterTests
{
	[Test]
	public void WritesOneNodePerLineWithItsDecorations()
	{
		var document = new MindmapBuilder("Plans", MindmapShape.Circle)
			.Child("Work").Child("Ship it", MindmapShape.Rect, icon: "fa fa-ship").Up()
			.Child("Review").Up().Up()
			.Child("Home", MindmapShape.Cloud)
			.Build();
		document.Root!.Children[1].Class = "warm";

		Mermaid.Default.Write(document).Should().Be("""
			mindmap
			  ((Plans))
			    Work
			      [Ship it]
			      ::icon(fa fa-ship)
			      Review
			    )Home(
			    :::warm

			""".Replace("\r", "", StringComparison.Ordinal));
	}

	[Test]
	public void WritesTheIdBeforeTheBrackets()
	{
		var document = new MindmapDocument
		{
			Root = new MindmapNode("Plans", MindmapShape.Hexagon, "root")
			{
				Children = { new MindmapNode("Other", MindmapShape.Default, "id"), new MindmapNode("Bang", MindmapShape.Bang, "b") },
			},
		};

		Mermaid.Default.Write(document).Should().Be("mindmap\n  root{{Plans}}\n    id(-Other(-\n    b))Bang((\n");
	}

	[Test]
	public void KeepsTheLevels()
	{
		var root = new MindmapNode("root") { Level = 0 };
		root.Children.Add(new MindmapNode("deep") { Level = 8 });
		root.Children.Add(new MindmapNode("shallow") { Level = 4, Children = { new MindmapNode("child") } });
		var document = new MindmapDocument { Root = root };

		var written = Mermaid.Default.Write(document);

		written.Should().Be("mindmap\n  root\n          deep\n      shallow\n        child\n");
		var parsed = (MindmapDocument)Mermaid.Default.Parse(written);
		parsed.Root!.Children.Select(c => c.Level).Should().Equal(8, 4);
		parsed.Root.Children[1].Children.Single().Level.Should().Be(6);
	}

	[Test]
	[Arguments("a]b \"c\"", MindmapShape.Default, "a]b \"c\"")]
	[Arguments("a [b]", MindmapShape.Default, "(-\"a [b]\"(-")]
	[Arguments("a(b)", MindmapShape.Default, "(-\"a(b)\"(-")]
	[Arguments(" lead", MindmapShape.Default, "(- lead(-")]
	[Arguments("%%x", MindmapShape.Default, "(-%%x(-")]
	[Arguments("mindmap x", MindmapShape.Default, "(-mindmap x(-")]
	[Arguments("mindmapping", MindmapShape.Default, "mindmapping")]
	[Arguments(":::a", MindmapShape.Default, "(-:::a(-")]
	[Arguments("::ICON(a", MindmapShape.Default, "(-\"::ICON(a\"(-")]
	[Arguments("-a", MindmapShape.RoundedRect, "(\"-a\")")]
	[Arguments("-a", MindmapShape.Rect, "[-a]")]
	[Arguments("-", MindmapShape.Circle, "((\"-\"))")]
	[Arguments("-", MindmapShape.Rect, "[-]")]
	[Arguments("a ) b", MindmapShape.RoundedRect, "(\"a ) b\")")]
	[Arguments("x \"q\"", MindmapShape.Rect, "[x \"q\"]")]
	[Arguments("a\nb", MindmapShape.Rect, "[a\nb]")]
	[Arguments("`md`", MindmapShape.Rect, "[`md`]")]
	[Arguments("a #quot; b", MindmapShape.Rect, "[a #quot; b]")]
	public void QuotesALabelTheLexerWouldReadOtherwise(string label, MindmapShape shape, string written)
	{
		var document = new MindmapDocument { Root = new MindmapNode(label, shape) };

		Mermaid.Default.Write(document).Should().Be($"mindmap\n  {written}\n");
		var root = ((MindmapDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).Root!;
		(root.Label, root.Shape, root.Id).Should().Be((label, shape, label));
	}

	[Test]
	[Arguments("a \"b\" (c)")]
	[Arguments("\"q\" x")]
	[Arguments("`a)")]
	[Arguments("x\n  %% gone")]
	[Arguments("<a href=\"x\">y</a>")]
	[Arguments("ﬂ°quot¶ß")]
	public void RefusesALabelThatCannotBeWritten(string label)
	{
		var document = new MindmapDocument { Root = new MindmapNode(label, MindmapShape.Rect) };

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[Test]
	public void RefusesWhatCannotReadBack()
	{
		MindmapDocument With(Action<MindmapNode> change)
		{
			var root = new MindmapNode("root") { Children = { new MindmapNode("a"), new MindmapNode("b") } };
			change(root);
			return new MindmapDocument { Root = root };
		}

		Action[] writes =
		[
			() => Mermaid.Default.Write(With(r => r.Children[0].Icon = "a)b")),
			() => Mermaid.Default.Write(With(r => r.Children[0].Icon = "")),
			() => Mermaid.Default.Write(With(r => r.Children[0].Class = "a\nb")),
			() => Mermaid.Default.Write(With(r => r.Level = 1)),
			() => Mermaid.Default.Write(With(r => r.Children[0].Level = 0)),
			() => Mermaid.Default.Write(With(r => (r.Children[0].Level, r.Children[1].Level) = (2, 4))),
			() => Mermaid.Default.Write(With(r => r.Children.Add(r.Children[0]))),
			() => Mermaid.Default.Write(new MindmapDocument { Root = new MindmapNode("a", MindmapShape.Rect, "id(x") }),
			() => Mermaid.Default.Write(new MindmapDocument { AccessibilityTitle = "t" }),
		];

		foreach (var write in writes)
		{
			write.Should().Throw<ArgumentException>();
		}
	}

	[Test]
	public void WritesAnEmptyMindmap()
	{
		Mermaid.Default.Write(new MindmapDocument()).Should().Be("mindmap\n");
	}
}
