using SplashTheMusical.Diagrams.Venn;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="VennParser"/>. The sources of the acceptance tests went through the oracle's mermaid.js 12.3.0, which
/// accepted and refused them as the tests say.
/// </summary>
public class VennParserTests
{
	[Test]
	public void ReadsEveryStatement()
	{
		var document = Parse("""
			venn-beta
			  title Team overlap
			  set A["Frontend"]:20
			    text A1["React"]
			    text "Design Systems"
			  set "Back end"
			  union "Back end", A["Shared"]:3.5
			    text 42
			text A, B note[" spaced "]
			  style A fill:#ff6b6b, stroke-width:1px solid
			  style A1 color:"red"
			""");

		(document.DiagramType, document.DiagramTitle).Should().Be(("venn", "Team overlap"));
		document.Subsets.Select(s => (string.Join(",", s.Sets), s.Label, s.Size))
			.Should().Equal([("A", "Frontend", 20), ("Back end", null, null), ("Back end,A", "Shared", 3.5)]);
		document.Texts.Select(t => (string.Join(",", t.Sets), t.Id, t.Label))
			.Should().Equal([("A", "A1", "React"), ("A", "Design Systems", null), ("Back end,A", "42", null), ("A,B", "note", "spaced")]);
		document.Styles.Select(s => (string.Join(",", s.Targets), string.Join(";", s.Properties.Select(p => $"{p.Name}={p.Value}"))))
			.Should().Equal([("A", "fill=#ff6b6b;stroke-width=1 px solid"), ("A1", "color=red")]);
	}

	[Test]
	[Arguments("venn-beta\nset A\ntext x\n", false)]
	[Arguments("venn-beta\n  set A set B\n  union A, B\n", true)]
	[Arguments("venn-beta\n  set set-a\n", false)]
	[Arguments("venn-beta\n  set A%%c\n", false)]
	[Arguments("venn-beta\n  set A %%c\n  set B\n", true)]
	[Arguments("venn-beta\n  set \"title\"\n  set B\n  union \"title\", B\n", true)]
	[Arguments("venn-beta\n  set title\n  set B\n", false)]
	[Arguments("venn-beta\n  SET A\n  Set B\n  UNION A, A\n  union b, A\n", false)]
	[Arguments("venn-beta\n  set A:-5\n  set B[\"\"]\n  set C[ ]\n  set D[\"  d  \"]:+.5\n", true)]
	[Arguments("venn-beta\n  set A\n    text 5[\"x\"]\n", false)]
	[Arguments("venn-beta\n  set A\n  set B\n    text A, B x\n", false)]
	[Arguments("venn-beta\n  set A\n  style A fill:red, color:\"x\" y\n", false)]
	[Arguments("venn-beta\n  set A\n  text A x\n  text Z y[\"why\"]\n  style A stroke:red blue, color:\"#333\"\n", false)]
	[Arguments("venn-beta\n  set A[\"a]b\"]\n  set B[\"a\"b\"]\n", false)]
	[Arguments("venn-beta set A\n  set B\n  union A,B\n", true)]
	[Arguments("venn-beta\n  set A:1.5.3\n", false)]
	[Arguments("venn-beta\n  set A\n\ttext x\n  TEXT y\n  union A, A\n     text z\n", true)]
	[Arguments("venn-beta\n  set A\n  set A\n  set B:0\n  union A, B:20\n", true)]
	[Arguments("venn-beta\n  set A\n  set B\n  set C\n  set D\n  union A, B, C, D[\"all\"]\n", true)]
	[Arguments("venn-beta\n  title a %% b\n  set A[\"#amp; x\"]\n  set \"a b\"\n  style A fill:#abc;\n", true)]
	public void AcceptsAndRefusesAsMermaidJsDoes(string source, bool accepted) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().Be(accepted);

	[Test]
	[Arguments("venn-beta\n  union A\n", "union requires multiple identifiers")]
	[Arguments("venn-beta\n  set Foo\n  union Foo,Buz\n", "unknown set identifier: Buz")]
	[Arguments("venn-beta\n  set A\n  union b, A, c\n", "unknown set identifier: b, c")]
	public void RefusesAUnionWithTheDbsMessage(string source, string message)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		diagnostics[0].Message.Should().Be(message);
	}

	[Test]
	public void ReadsLabelsAndSizesAsTheDbKeepsThem()
	{
		var document = Parse("venn-beta\n  set A:-5\n  set B[\"\"]\n  set C[ ]\n  set D[\"  d  \"]:+.5\n  set E[ e e ]\n");

		document.Subsets.Select(s => (s.Label, s.Size)).Should().Equal([(null, -5), (null, null), (null, null), ("d", 0.5), ("e e", null)]);
	}

	[Test]
	public void ReadsAnIndentedTextAfterASetOrUnionAsATextOfItsSets()
	{
		var document = Parse("venn-beta\n  set A\n\ttext x\n  TEXT y\n  union A, A\n     text z\n");

		document.Texts.Select(t => (string.Join(",", t.Sets), t.Id)).Should().Equal([("A", "x"), ("A", "y"), ("A,A", "z")]);
	}

	[Test]
	public void ReadsATitleThatEndsTheLineWithTheNextLine()
	{
		var document = Parse("venn-beta\n  title\n  set A\n");

		document.DiagramTitle.Should().Be("  set A");
		document.Subsets.Should().BeEmpty();
	}

	[Test]
	public void KeepsEntityCodesAsWritten()
	{
		var document = Parse("venn-beta\n  title a %% b\n  set A[\"#amp; x\"]\n  set \"a #35; b\"\n  style A fill:#abc;\n");

		document.DiagramTitle.Should().Be("a %% b");
		document.Subsets.Select(s => (s.Sets[0], s.Label)).Should().Equal([("A", "#amp; x"), ("a #35; b", null)]);
		document.Styles[0].Properties[0].Value.Should().Be("#abc");
	}

	[Test]
	public void KeepsEachIdOnce()
	{
		var document = Parse("venn-beta\n  set A\n  set \"B\"\n  union A, B\ntext B, A x\n  style A fill:red\n");

		ReferenceEquals(document.Subsets[2].Sets[0], document.Subsets[0].Sets[0]).Should().BeTrue();
		ReferenceEquals(document.Subsets[2].Sets[1], document.Subsets[1].Sets[0]).Should().BeTrue();
		ReferenceEquals(document.Texts[0].Sets[1], document.Subsets[0].Sets[0]).Should().BeTrue();
	}

	[Test]
	public void RefusesToDrawADiagramWithoutSetsAsMermaidJsDoes()
	{
		foreach (var source in new[] { "venn-beta\n", "venn-beta\n  title\n  set A\n" })
		{
			var document = Mermaid.Default.Parse(source);

			var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(document));
			thrown.Diagnostics[0].Message.Should().Be(VennModule.NoSetMessage);
		}
	}

	private static VennDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue(string.Join("; ", diagnostics));
		return (VennDocument)document!;
	}
}
