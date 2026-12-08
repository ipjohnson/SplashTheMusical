using SplashTheMusical.Diagrams.Treemap;

namespace SplashTheMusical.Tests.Diagrams;

public class TreemapWriterTests
{
	[Test]
	public void WritesOneRowPerNodeIndentedByLevel()
	{
		var document = new TreemapBuilder("Budget")
			.Section("Products", products => products
				.Section("Electronics", electronics => electronics
					.Leaf("Phones", 50)
					.Leaf("Computers", 30.5, "important"))
				.Section("Empty", className: "x"))
			.Leaf("Other", 0)
			.ClassDef("important", "fill:#f96,stroke:#333")
			.ClassDef("x1", "")
			.Build();
		document.Beta = true;
		document.AccessibilityTitle = "a title";
		document.AccessibilityDescription = "one\ntwo";

		Mermaid.Default.Write(document).Should().Be("""
			treemap-beta
			title Budget
			accTitle: a title
			accDescr {
			one
			two
			}
			"Products"
			  "Electronics"
			    "Phones": 50
			    "Computers": 30.5:::important
			  "Empty":::x
			"Other": 0
			classDef important fill:#f96,stroke:#333
			classDef x1;

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[Test]
	public void WritesAnEmptyTitleAsTheKeyword()
	{
		var document = new TreemapDocument { DiagramTitle = "" };

		Mermaid.Default.Write(document).Should().Be("treemap\ntitle\n");
		((TreemapDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).DiagramTitle.Should().Be("");
	}

	[Test]
	[Arguments("say \"hi\"")]
	[Arguments("it's")]
	[Arguments("two\nlines")]
	[Arguments("<br> #35; &amp; %")]
	[Arguments("")]
	public void QuotesANameSoItReadsBack(string name)
	{
		var text = Mermaid.Default.Write(new TreemapBuilder().Leaf(name, 1).Build());

		((TreemapDocument)Mermaid.Default.Parse(text)).Nodes.Single().Name.Should().Be(name);
	}

	[Test]
	[Arguments(0.1, "0.1")]
	[Arguments(42, "42")]
	[Arguments(1.5e25, "15000000000000000000000000")]
	[Arguments(2.5e-7, "0.00000025")]
	[Arguments(double.NaN, ".")]
	public void WritesAValueInFull(double value, string expected)
	{
		var text = Mermaid.Default.Write(new TreemapBuilder().Leaf("a", value).Build());

		text.Should().Be($"treemap\n\"a\": {expected}\n");
		((TreemapDocument)Mermaid.Default.Parse(text)).Nodes.Single().Value.Should().Be(value);
	}

	[Test]
	public void WritesInfinityAsDigitsParseFloatReadsAsInfinity()
	{
		var text = Mermaid.Default.Write(new TreemapBuilder().Leaf("a", double.PositiveInfinity).Build());

		double.IsPositiveInfinity(((TreemapDocument)Mermaid.Default.Parse(text)).Nodes[0].Value!.Value).Should().BeTrue();
	}

	[Test]
	public void RefusesANameWithBothQuotes() =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Section("\"it's\"").Build()));

	[Test]
	[Arguments("title1")]
	[Arguments("treemapClass")]
	[Arguments("classDef")]
	[Arguments("a-b")]
	[Arguments("1a")]
	[Arguments("")]
	public void RefusesAClassNameThatIsNotOneIdToken(string className) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Leaf("a", 1, className).Build()));

	[Test]
	[Arguments("x", "fill:red")]
	[Arguments("a-b", "fill:red")]
	[Arguments("ab", " fill:red")]
	[Arguments("ab", "fill:red;stroke:blue")]
	[Arguments("ab", "fill:red\nstroke:blue")]
	public void RefusesAClassDefThatDoesNotReadBack(string name, string styles) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().ClassDef(name, styles).Build()));

	[Test]
	public void RefusesANegativeValueAndALeafWithChildren()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Leaf("a", -1).Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Leaf("a", -0.0).Build()));
		var leaf = new TreemapNode("a", 1) { Children = [new TreemapNode("b", 2)] };
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapDocument { Nodes = [leaf] }));
	}

	[Test]
	public void RefusesANameMermaidRewritesBeforeItParses() =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Section("style a:#b;").Build()));

	/// <summary>
	/// The document of seed <c>a8xMVWmaB8e8</c>. The third name's line break puts <c>%%</c> at the start of a line in
	/// either quote, and mermaid.js's <c>cleanupComments</c> takes that line out before the lexer reads it.
	/// </summary>
	[Test]
	public void RefusesANameWithALineThatStartsWithAComment()
	{
		var document = new TreemapBuilder()
			.Leaf("مرحبا]#quot;$", 981.52, "_leaf1")
			.Leaf(")/&lt;@.", 559.8)
			.Leaf("\"مرحبا \n %%", 0)
			.ClassDef("important", "fill:#f96")
			.ClassDef("important", "fill:#f96")
			.Build();

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[Test]
	public void RefusesATitleThatDoesNotReadBack() =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapDocument { DiagramTitle = "a %% b" }));
}
