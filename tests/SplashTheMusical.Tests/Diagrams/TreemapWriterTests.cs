using SplashTheMusical.Diagrams.Treemap;

namespace SplashTheMusical.Tests.Diagrams;

public class TreemapWriterTests
{
	[VerifyTest]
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

	[VerifyTest]
	public void WritesAnEmptyTitleAsTheKeyword()
	{
		var document = new TreemapDocument { DiagramTitle = "" };

		Mermaid.Default.Write(document).Should().Be("treemap\ntitle\n");
		((TreemapDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).DiagramTitle.Should().Be("");
	}

	[VerifyTest]
	[Row("say \"hi\"")]
	[Row("it's")]
	[Row("two\nlines")]
	[Row("<br> #35; &amp; %")]
	[Row("")]
	public void QuotesANameSoItReadsBack(string name)
	{
		var text = Mermaid.Default.Write(new TreemapBuilder().Leaf(name, 1).Build());

		((TreemapDocument)Mermaid.Default.Parse(text)).Nodes.Single().Name.Should().Be(name);
	}

	[VerifyTest]
	[Row(0.1, "0.1")]
	[Row(42, "42")]
	[Row(1.5e25, "15000000000000000000000000")]
	[Row(2.5e-7, "0.00000025")]
	[Row(double.NaN, ".")]
	public void WritesAValueInFull(double value, string expected)
	{
		var text = Mermaid.Default.Write(new TreemapBuilder().Leaf("a", value).Build());

		text.Should().Be($"treemap\n\"a\": {expected}\n");
		((TreemapDocument)Mermaid.Default.Parse(text)).Nodes.Single().Value.Should().Be(value);
	}

	[VerifyTest]
	public void WritesInfinityAsDigitsParseFloatReadsAsInfinity()
	{
		var text = Mermaid.Default.Write(new TreemapBuilder().Leaf("a", double.PositiveInfinity).Build());

		double.IsPositiveInfinity(((TreemapDocument)Mermaid.Default.Parse(text)).Nodes[0].Value!.Value).Should().BeTrue();
	}

	[VerifyTest]
	public void RefusesANameWithBothQuotes() =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Section("\"it's\"").Build()));

	[VerifyTest]
	[Row("title1")]
	[Row("treemapClass")]
	[Row("classDef")]
	[Row("a-b")]
	[Row("1a")]
	[Row("")]
	public void RefusesAClassNameThatIsNotOneIdToken(string className) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Leaf("a", 1, className).Build()));

	[VerifyTest]
	[Row("x", "fill:red")]
	[Row("a-b", "fill:red")]
	[Row("ab", " fill:red")]
	[Row("ab", "fill:red;stroke:blue")]
	[Row("ab", "fill:red\nstroke:blue")]
	public void RefusesAClassDefThatDoesNotReadBack(string name, string styles) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().ClassDef(name, styles).Build()));

	[VerifyTest]
	public void RefusesANegativeValueAndALeafWithChildren()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Leaf("a", -1).Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Leaf("a", -0.0).Build()));
		var leaf = new TreemapNode("a", 1) { Children = [new TreemapNode("b", 2)] };
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapDocument { Nodes = [leaf] }));
	}

	[VerifyTest]
	public void RefusesANameMermaidRewritesBeforeItParses() =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapBuilder().Section("style a:#b;").Build()));

	/// <summary>
	/// The document of seed <c>a8xMVWmaB8e8</c>. The third name's line break puts <c>%%</c> at the start of a line in
	/// either quote, and mermaid.js's <c>cleanupComments</c> takes that line out before the lexer reads it.
	/// </summary>
	[VerifyTest]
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

	[VerifyTest]
	public void RefusesATitleThatDoesNotReadBack() =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new TreemapDocument { DiagramTitle = "a %% b" }));
}
