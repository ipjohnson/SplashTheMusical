using AwesomeAssertions;
using SplashTheMusical.Diagrams.Venn;

namespace SplashTheMusical.Tests.Diagrams;

public class VennWriterTests
{
	[Test]
	public void WritesTextsUnderTheirSubsetAndTheOthersAfterTheSubsets()
	{
		var document = new VennBuilder("Team overlap")
			.Set("A", "Frontend", 20)
			.Set("B", "Backend", 12)
			.Union(["A", "B"], "APIs", 3)
			.Text(["A"], "A1", "React")
			.Text(["A"], "A2")
			.Text(["B", "A"], "x")
			.Text(["A"], "A3")
			.Style(["A"], ("fill", "#ff6b6b"), ("stroke-width", "1 px"))
			.Style(["A", "B"], ("color", "rgb(1, 2, 3)"))
			.Build();

		Mermaid.Default.Write(document).Should().Be("""
			venn-beta
			    title Team overlap
			    set A["Frontend"]:20
			        text A1["React"]
			        text A2
			    set B["Backend"]:12
			    union A, B["APIs"]:3
			text B, A x
			text A A3
			    style A fill:#ff6b6b, stroke-width:1 px
			    style A, B color:rgb(1, 2, 3)

			""".Replace("\r", "", StringComparison.Ordinal));
		((VennDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).Should().BeEquivalentTo(document, o => o.WithStrictOrdering());
	}

	[Test]
	[Arguments("A1", "A1")]
	[Arguments("my-set_2", "my-set_2")]
	[Arguments("a b", "\"a b\"")]
	[Arguments("set", "\"set\"")]
	[Arguments("Union-x", "\"Union-x\"")]
	[Arguments("title", "\"title\"")]
	[Arguments("settings", "settings")]
	[Arguments("5", "\"5\"")]
	[Arguments("Café", "\"Café\"")]
	[Arguments("a #35; b", "\"a #35; b\"")]
	[Arguments("", "\"\"")]
	public void QuotesIdsTheLexerWouldReadOtherwise(string id, string written)
	{
		var document = new VennBuilder().Set(id).Text([id], id).Build();

		Mermaid.Default.Write(document).Should().Be($"venn-beta\n    set {written}\n        text {written}\n");
		var parsed = (VennDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document));
		(parsed.Subsets[0].Sets[0], parsed.Texts[0].Id).Should().Be((id, id));
	}

	[Test]
	[Arguments("red", "red")]
	[Arguments("#ff6b6b", "#ff6b6b")]
	[Arguments("1 px solid", "1 px solid")]
	[Arguments("rgba(1, 2, 3, 0.5)", "rgba(1, 2, 3, 0.5)")]
	[Arguments("1px", "\"1px\"")]
	[Arguments("#ff6b6bzz", "\"#ff6b6bzz\"")]
	[Arguments("a  b", "\"a  b\"")]
	[Arguments("text", "\"text\"")]
	[Arguments("title", "\"title\"")]
	[Arguments("a;b", "\"a;b\"")]
	[Arguments("", "\"\"")]
	public void QuotesStyleValuesTheLexerWouldReadOtherwise(string value, string written)
	{
		var document = new VennBuilder().Set("A").Style(["A"], ("fill", value)).Build();

		Mermaid.Default.Write(document).Should().Be($"venn-beta\n    set A\n    style A fill:{written}\n");
		var parsed = (VennDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document));
		parsed.Styles[0].Properties[0].Value.Should().Be(value);
	}

	[Test]
	public void WritesSizesInFullAndEmptyLabelsAsASpace()
	{
		var document = new VennBuilder()
			.Set("A", "", -0.0)
			.Set("B", null, 1.5e25)
			.Set("C", null, -2.5e-7)
			.Set("D", null, double.PositiveInfinity)
			.Build();

		var written = Mermaid.Default.Write(document);

		written.Should().StartWith("venn-beta\n    set A[\" \"]:-0\n    set B:15000000000000000000000000\n    set C:-0.00000025\n    set D:1000");
		var parsed = (VennDocument)Mermaid.Default.Parse(written);
		parsed.Subsets.Select(s => (s.Label, s.Size)).Should().Equal(("", -0.0), (null, 1.5e25), (null, -2.5e-7), (null, double.PositiveInfinity));
		double.IsNegative(parsed.Subsets[0].Size!.Value).Should().BeTrue();
	}

	[Test]
	public void RefusesWhatCannotBeReadBack()
	{
		VennDocument[] documents =
		[
			new VennBuilder().Set("A", "say \"hi\"").Build(),
			new VennBuilder().Set("A", " padded").Build(),
			new VennBuilder().Set("a\"b").Build(),
			new VennBuilder().Set("A", null, double.NaN).Build(),
			new VennBuilder().Union([]).Build(),
			new VennBuilder().Text([], "x").Build(),
			new VennBuilder("a # b").Build(),
			new VennBuilder("a; b").Build(),
			new VennBuilder("two\nlines").Build(),
			new VennBuilder("").Build(),
			new VennBuilder("%%{init: {}}%%").Build(),
			new VennBuilder().Set("A").Style(["A"], ("fill", "%%x")).Build(),
			new VennBuilder().Set("A").Style(["A"], ("a b", "red")).Build(),
			new VennBuilder().Set("A").Style(["A"]).Build(),
			new VennDocument { AccessibilityTitle = "a" },
			new VennDocument { AccessibilityDescription = "a" },
		];

		foreach (var document in documents)
		{
			var write = () => Mermaid.Default.Write(document);
			write.Should().Throw<ArgumentException>();
		}
	}
}
