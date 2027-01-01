using System.Globalization;
using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The annotations of an ER diagram in the enhanced layout. Every diagram is drawn in both outputs, and
/// <see cref="ErPicture.Problems"/>, <see cref="ErPicture.EndProblems"/> and <see cref="ErPicture.GroupProblems"/> find no
/// fault in either.
/// </summary>
public class ErEnhancedAnnotationTests
{
	private const string Shop = """
		%% @mark personal: Erased when the customer asks for it
		%% @mark unused: Stands on no table
		erDiagram
		    CUSTOMER ||--o{ ORDER : places
		    %% @about A person who has bought something.
		    %% @rows 1.2M
		    CUSTOMER {
		        int id PK
		        %% @mark personal
		        string email UK
		        string country
		    }
		    %% @about One purchase, with everything that was in the basket when the customer paid for it.
		    %% @rows 8.4M
		    %% @mark large
		    %% @note Orders of over two years are in the archive.
		    ORDER {
		        int id PK
		        %% @values placed, paid, sent, returned
		        string status "set by the shop"
		        %% @note Who pays: The one who gets the goods may be another.
		        int customer_id FK
		    }
		    COUNTRY
		""";

	private const string Long = "The shop keeps this number for the tax office, which asks for it once in a year, and for nobody else, so it is not on the page of the order, not in the mail to the customer and not on the label of the parcel.";

	// The look is locked, because a generated diagram may name another one.
	private static readonly Mermaid Host = new(
		new MermaidOptions { Look = EnhancedErLook.Instance.Name, LockLook = true },
		looks: [EnhancedErLook.Instance]);

	private static ErPicture Draw(string source, Mermaid? host = null)
	{
		host ??= Host;
		ErPicture? picture = null;
		foreach (var output in new[] { SvgOutput.Attributes, SvgOutput.Stylesheet })
		{
			picture = new ErPicture(host.RenderSvg(source, new RenderOptions { Output = output }));
			var problems = picture.Problems();
			problems.AddRange(picture.EndProblems((ErDocument)host.Parse(source)));
			problems.AddRange(picture.GroupProblems((ErDocument)host.Parse(source)));
			problems.Should().BeEmpty($"{source}\n{string.Join('\n', problems)}");
		}

		return picture!;
	}

	private static string Turned(string direction, string source) => source.Replace("erDiagram", "erDiagram\n    direction " + direction, StringComparison.Ordinal);

	private static string Without(string source) =>
		string.Join('\n', source.Split('\n').Where(l => !l.TrimStart().StartsWith("%%", StringComparison.Ordinal)));

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	[Row("RL")]
	public void AReaderSeesWhatATableHoldsHowManyRowsItHasAndWhichColumnsArePersonal(string direction)
	{
		var picture = Draw(Turned(direction, Shop));
		var (customer, order) = (picture["CUSTOMER"], picture["ORDER"]);

		customer["stm-er-about"].Should().Be("A person who has bought something.");
		customer["stm-er-count"].Should().Be("1.2M rows");
		order["stm-er-about"].Should().Be("One purchase, with everything that was in the basket when the customer paid for it.");
		order["stm-er-count"].Should().Be("8.4M rows");
		customer.Rows.Select(r => string.Join(',', r.Tags.Select(t => t.Id))).Should().Equal(["", "personal", ""]);
		order.HeadTags.Select(t => t.Id).Should().Equal(["large"]);
		order.Rows[1]["stm-er-values"].Should().Be("placed · paid · sent · returned");
		order.Rows[1]["stm-er-comment"].Should().Be("set by the shop");
		order.Rows[2]["stm-er-note-heading"].Should().Be("Who pays");
		order.Rows[2]["stm-er-note"].Should().Be("The one who gets the goods may be another.");
		order.FootTexts.Select(t => string.Join(' ', t.Lines)).Should().Equal(["Orders of over two years are in the archive."]);

		// The line goes to the foreign key, under a head and a row that are higher than in a plain diagram.
		order.RowAt(picture.Lines[0].End).Should().Be(2);
		picture.Words("stm-frame-legend").Should().Equal(["Primary key", "Foreign key", "Unique key", "Erased when the customer asks for it", "Exactly one", "Zero or more"]);
		picture.Words("stm-frame-mark-name").Should().Equal(["personal"]);
	}

	[VerifyTest]
	public void TheNamesStandAtTheLeftOnlyInADiagramThatSaysSomethingOfATable()
	{
		var (annotated, plain) = (Draw(Shop), Draw(Without(Shop)));

		foreach (var table in annotated.Tables)
		{
			Math.Round(NotNull(table.Title).Left - table.Box.Left, 1).Should().Be(10);
		}

		foreach (var table in plain.Tables)
		{
			NotNull(table.Title).Middle.Should().BeInRange(table.Box.Middle - 0.1, table.Box.Middle + 0.1);
		}

		var column = Draw("erDiagram\n A {\n %% @values 1, 2\n int size\n }");
		NotNull(column["A"].Title).Middle.Should().BeInRange(column["A"].Box.Middle - 0.1, column["A"].Box.Middle + 0.1);
	}

	/// <summary>The note is above the first table or the last, so the cards before and after it both follow.</summary>
	[VerifyTest]
	[Row("A")]
	[Row("C")]
	public void ANoteThatIsANumberInOneHeadMovesTheNamesOfAllTablesToTheLeft(string table)
	{
		const string Three = "erDiagram\n A ||--o{ B : has\n B ||--o{ C : has\n";
		var numbered = Draw($"{Three} %% @note {Long}\n {table}");
		numbered[table].HeadTags.Select(t => t.Id).Should().Equal(["1"]);
		foreach (var drawn in numbered.Tables)
		{
			Math.Round(NotNull(drawn.Title).Left - drawn.Box.Left, 1).Should().Be(10, drawn.Name);
		}

		// A note that fits at the card's foot leaves every name in the middle.
		var fitting = Draw($"{Three} %% @note Short\n {table}");
		foreach (var drawn in fitting.Tables)
		{
			NotNull(drawn.Title).Middle.Should().BeInRange(drawn.Box.Middle - 0.1, drawn.Box.Middle + 0.1, drawn.Name);
		}
	}

	[VerifyTest]
	[Row("1", "1 row")]
	[Row("0", "0 rows")]
	[Row("1,200,000", "1,200,000 rows")]
	[Row("12 k", "12 k rows")]
	public void TheNumberOfRowsIsDrawnAsWritten(string value, string drawn) =>
		Draw($"erDiagram\n %% @rows {value}\n A").Words("stm-er-count").Should().Equal([drawn]);

	[VerifyTest]
	public void TheLastOfTwoStatementsOfATableCountsAndTheirMarksAndNotesAdd()
	{
		var picture = Draw("erDiagram\n %% @about First\n %% @rows 1\n %% @mark a\n %% @note One\n A\n %% @about Last\n %% @mark a, b\n %% @note Two\n A {\n int id\n }");

		picture["A"]["stm-er-about"].Should().Be("Last");
		picture["A"]["stm-er-count"].Should().Be("1 row");
		picture["A"].HeadTags.Select(t => t.Id).Should().Equal(["a", "b"]);
		picture["A"].FootTexts.Select(t => t.Lines[0]).Should().Equal(["One", "Two"]);
	}

	[VerifyTest]
	public void AMarkWithoutWordsIsInNoLegend()
	{
		var picture = Draw("%% @mark \"a, b\": Both\nerDiagram\n %% @mark \"a, b\", c\n A");

		picture.Pills.Select(p => p.Id).Should().Equal(["a, b", "c"]);
		picture.Words("stm-frame-mark-name").Should().Equal(["a, b"]);
		picture.Words("stm-frame-legend").Should().Equal(["Both"]);
	}

	[VerifyTest]
	public void ValuesWrapAfterADotAndNotInAValue()
	{
		var picture = Draw("erDiagram\n A {\n %% @values waits for the bank, was paid, \"sent, in parts\", came back, was lost on the way\n string state\n }");

		var lines = picture.Texts.Single(t => t.Name == "stm-er-values").Lines;
		lines.Count.Should().BeGreaterThan(1);
		string.Join(' ', lines).Should().Be("waits for the bank · was paid · sent, in parts · came back · was lost on the way");
		lines.Take(lines.Count - 1).All(l => l.EndsWith(" ·", StringComparison.Ordinal)).Should().BeTrue(string.Join('\n', lines));
	}

	[VerifyTest]
	[Row("TB")]
	[Row("LR")]
	public void ALongNoteIsANumberOnTheCardWithItsTextUnderThePicture(string direction)
	{
		var picture = Draw(Turned(direction, $$"""
			erDiagram
			    A ||--o{ B : has
			    %% @note {{Long}} A
			    %% @note Short
			    A {
			        int id PK
			        %% @mark old
			        %% @note Tax: {{Long}} C
			        int number
			    }
			    %% @note {{Long}} B
			    B
			"""));

		picture["A"].HeadTags.Select(t => t.Id).Should().Equal(["1"]);
		picture["A"].Rows[1].Tags.Select(t => t.Id).Should().Equal(["old", "2"]);
		picture["A"].FootTexts.Select(t => t.Lines[0]).Should().Equal(["Short"]);
		picture["B"].HeadTags.Select(t => t.Id).Should().Equal(["3"]);
		string.Join(' ', picture.Words("stm-frame-note")).Replace('|', ' ').Should().Be($"{Long} A {Long} C {Long} B");
		picture.Numbers.Should().HaveCount(6);
	}

	[VerifyTest]
	[Row("TB", "dread")]
	[Row("LR", "dread")]
	[Row("TB", "dagre")]
	[Row("LR", "dagre")]
	public void ANoteAboutALineOrAGroupIsANumberThere(string direction, string layout)
	{
		var source = Turned(direction, """
			erDiagram
			    %% @note The line
			    A ||--o{ B : has
			    %% @note No label
			    B ||--o{ C : ""
			    %% @note The loop
			    C |o--o{ C : ""
			    %% @note The group
			    subgraph G
			        %% @note Its direction
			        direction LR
			        D
			    end
			    %% @note Its style
			    style G fill:#eeeeee
			    %% @note A class of A
			    class A late
			    %% @note Nothing drawn
			    classDef late stroke:#aa0000
			    %% @note Nobody
			    style X fill:#eeeeee
			""");
		var picture = new ErPicture(Host.RenderSvg($"---\nconfig:\n  layout: {layout}\n---\n{source}"));
		var problems = picture.EndProblems((ErDocument)Host.Parse(source));
		if (layout == "dread")
		{
			problems.AddRange(picture.Problems());
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var numbers = picture.Numbers.Take(6).ToList();
		picture.Numbers.Should().HaveCount(12);
		numbers.Count(n => picture.LabelBoxes.Exists(l => l.Holds(n))).Should().Be(3);
		numbers.Count(n => picture.Groups.Single().Holds(n)).Should().Be(3);
		picture["A"].FootTexts.Select(t => t.Lines[0]).Should().Equal(["A class of A"]);
		picture.Words("stm-frame-note").Select(w => w.Replace('|', ' ')).ToHashSet().Should().HaveCount(8);
		picture.Words("stm-frame-note").TakeLast(2).Should().Equal(["Nothing drawn", "Nobody"]);
	}

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	[Row("RL")]
	public void LongWordsWrapOrBreakInsideTheirCard(string direction)
	{
		var endless = string.Concat(Enumerable.Repeat("WordWithoutSpaces", 9));
		var picture = Draw(Turned(direction, $$"""
			%% @mark {{endless}}: {{Long}}
			erDiagram
			    A ||--o{ B : has
			    %% @about {{endless}} {{Long}}
			    %% @rows 123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890
			    %% @mark {{endless}}, one, two, three, four, five, six, seven, eight, nine, ten
			    %% @note {{endless}}
			    B {
			        int id PK
			        %% @values {{endless}}, {{endless}}
			        %% @mark {{endless}}, one, two, three, four, five, six, seven, eight, nine, ten
			        %% @note {{endless}}
			        %% @note Again: {{endless}}
			        int a_id FK
			    }
			"""));

		NotNull(picture["B"]["stm-er-about"]).Replace(" ", "", StringComparison.Ordinal).Should().Be((endless + Long).Replace(" ", "", StringComparison.Ordinal));
		picture["B"].RowAt(picture.Lines[0].End).Should().Be(1);
		picture["B"].Rows[1].Tags.Count.Should().BeGreaterThanOrEqualTo(11);
	}

	/// <summary>Three lines come through the top of a narrow group, which gets wider so that its title and its note stand beside them.</summary>
	[VerifyTest]
	public void TheTitleOfANarrowGroupStandsBesideItsLines()
	{
		var picture = Draw("""
			erDiagram
			    A ||--o{ B : ""
			    C ||--o{ B : ""
			    D ||--o{ B : ""
			    %% @note The group
			    subgraph G [Everything of B]
			        B
			    end
			""");

		picture.TitleBoxes.Should().BeEmpty();
		picture.Groups.Single().Holds(picture.Texts.Single(t => t.Name == "stm-er-group-title")).Should().BeTrue();
		picture.Groups.Single().Holds(picture.Numbers[0]).Should().BeTrue();
	}

	[VerifyTest]
	public void ARefusedAnnotationDrawsNothing()
	{
		var plain = Draw(Without(Shop));
		var refused = Draw(Without(Shop)
			.Replace("    CUSTOMER {", "    %% @rows many\n    %% @mark a,,b\n    %% @values a\n    %% @abuot A\n    CUSTOMER {", StringComparison.Ordinal)
			.Replace("        string country", "        %% @values a,,b\n        %% @about A\n        %% @rows 12\n        string country", StringComparison.Ordinal));

		refused.Root.ToString().Should().Be(plain.Root.ToString());
	}

	[VerifyTest]
	public void TheMermaidLookDrawsNoAnnotation()
	{
		var options = new RenderOptions { Look = "mermaid" };
		Mermaid.Default.RenderSvg(Shop, options).Should().Be(Mermaid.Default.RenderSvg(Without(Shop), options));
	}

	[VerifyTest]
	public void EveryLookAndThemeDrawsReadableColours()
	{
		var draws = new List<(string Name, Mermaid Host, string Source)>();
		foreach (var colors in Mermaid.CoreLooks.Concat(ColorSchemeLook.BuiltIn))
		{
			var look = new EnhancedErLook("er-in-" + colors.Name, colors);
			draws.Add((colors.Name, new Mermaid(new MermaidOptions { Look = look.Name }, looks: [look]), Shop));
		}

		foreach (var theme in new[] { "default", "dark", "forest", "neutral", "base" })
		{
			draws.Add((theme, Host, $"---\nconfig:\n  theme: {theme}\n---\n{Shop}\n    style ORDER fill:#1e3a8a,color:#1e3a8b"));
		}

		foreach (var (name, host, source) in draws)
		{
			var picture = Draw(source, host);
			foreach (var table in picture.Tables)
			{
				Readable(table.HeadTexts.Where(t => t.Name != "stm-er-mark-name"), table.Fill);
				Readable(table.Rows.SelectMany(r => r.Texts).Where(t => t.Name != "stm-er-mark-name").Concat(table.FootTexts), table.Body);
			}

			var pill = picture.Root.Descendants().First(e => (string?)e.Attribute("class") == "stm-er-mark");
			Readable(picture.Texts.Where(t => t.Name == "stm-er-mark-name"), (string)pill.Attribute("fill")!);

			void Readable(IEnumerable<SequencePicture.TextBox> texts, string fill)
			{
				foreach (var text in texts)
				{
					SchemeColor.Contrast(SchemeColor.FromKhroma(text.Fill), SchemeColor.FromKhroma(fill)).Should().BeGreaterThanOrEqualTo(4.5, $"{text} in {name}");
				}
			}
		}
	}

	[VerifyTest]
	public void AnyDiagramWithAnnotationsDrawsWithItsTextsFree() =>
		ErGenerator.Document.Sample(
			document =>
			{
				foreach (var output in new[] { SvgOutput.Attributes, SvgOutput.Stylesheet })
				{
					var picture = new ErPicture(Host.RenderSvg(document, new RenderOptions { Output = output }));
					var problems = picture.Problems();
					problems.AddRange(picture.EndProblems(document));
					problems.AddRange(picture.GroupProblems(document));
					problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{Mermaid.Default.Write(document)}");
				}
			},
			iter: 300);

	/// <summary>The checks of the other tests find a part that is moved.</summary>
	[VerifyTest]
	[Row("stm-er-about", "y", -14, "is over")]
	[Row("stm-er-count", "x", 40, "is past the head")]
	[Row("stm-er-values", "y", 20, "is past the row")]
	[Row("stm-er-mark", "x", 30, "is past its pill")]
	[Row("stm-er-mark", "y", 30, "is past the row")]
	public void ThePictureReportsAPartThatIsMoved(string type, string name, double by, string problem)
	{
		var document = XDocument.Parse(Host.RenderSvg(Shop));
		var part = document.Descendants().First(e => (string?)e.Attribute("class") == type);
		part.SetAttributeValue(name, ((double)part.Attribute(name)! + by).ToString(CultureInfo.InvariantCulture));

		string.Join('\n', new ErPicture(document.ToString(SaveOptions.DisableFormatting)).Problems()).Should().Contain(problem);
	}
}
