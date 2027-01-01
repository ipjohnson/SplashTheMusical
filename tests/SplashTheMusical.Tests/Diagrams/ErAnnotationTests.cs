using CsCheck;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Er;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The annotations of <c>docs/enhanced-diagrams.md</c> on an ER diagram: where each goes, its warnings and the write.</summary>
public class ErAnnotationTests
{
	private const string Words = "Its words are @about, @rows, @mark, @values, @group, @title, @subtitle, @source, @leftout, @look and @note.";

	/// <summary>A source in the writer's own form, with each word at each of its places.</summary>
	private const string Shop = """
		%% @subtitle An order copies its prices.
		%% @group People: CUSTOMER
		%% @group "Sales, and returns": PARCEL, "RETURN LINE"
		%% @mark personal: Erased when the customer asks for it
		%% @note All tables are of the shop.
		erDiagram
		  %% @note A guest has no row here.
		  CUSTOMER ||--o{ ORDER : "places"
		  %% @about A person who has bought something.
		  %% @rows 1.2M
		  CUSTOMER {
		    int id PK
		    %% @mark personal, "a, b"
		    %% @note Ask @ada first
		    string email UK
		  }
		  %% @note What is sold
		  subgraph Goods
		    %% @note Wide
		    direction LR
		    %% @about One purchase.
		    %% @rows 8.4M
		    %% @mark personal
		    ORDER {
		      %% @values placed, paid, sent
		      string status
		      %% @note In cents
		      List~int~
		        prices
		    }
		    "ORDER LINE"
		  end
		  %% @note Red is late.
		  classDef late fill:#f00
		  %% @note One
		  class ORDER late
		  %% @note Two
		  style ORDER fill:#fff
		  PARCEL
		  "RETURN LINE"

		""";

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void EachAnnotationIsKeptAboveItsStatementThroughAWrite(string newLine)
	{
		var (document, warnings) = Parse(Shop.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		document.DiagramAnnotations.Should().HaveCount(5);
		Above(document).Should().Equal(
			["ErRelationship: note=A guest has no row here. 7:6",
			"CUSTOMER: about=A person who has bought something. 9:6|rows=1.2M 10:6",
			"CUSTOMER.email: mark=personal, \"a, b\" 13:8|note=Ask @ada first 14:8",
			"ErSubgraph: note=What is sold 17:6",
			"ErDirection: note=Wide 19:8",
			"ORDER: about=One purchase. 21:8|rows=8.4M 22:8|mark=personal 23:8",
			"ORDER.status: values=placed, paid, sent 25:10",
			"ORDER.prices: note=In cents 27:10",
			"ErClassDefinition: note=Red is late. 33:6",
			"ErClassAssignment: note=One 35:6",
			"ErStyle: note=Two 37:6"]);
		Mermaid.Default.Write(document).Should().Be(Shop.ReplaceLineEndings("\n"));
	}

	[VerifyTest]
	public void TheWholeDiagramsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @rows in the front matter"
			---
			%% @subtitle First
			%%{init: {"theme": "dark"}}%%
			erDiagram
			  %% @note Above the title
			  accTitle: Shop
			  %% @note Above the description
			  accDescr {
			    two

			    lines
			  }
			  %% @note Above the direction
			  direction LR
			  ORDER {
			    %% @group Sales: ORDER
			    int id
			    %% @leftout The stock
			  }
			  %% @source The code
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"subtitle=First 4:4|note=Above the title 7:6|note=Above the description 9:6|note=Above the direction 15:6|group=Sales: ORDER 18:8|leftout=The stock 20:8|source=The code 22:6");
		Above(document).Should().BeEmpty();
	}

	[VerifyTest]
	public void TheFirstOfTwoStatementsOnALineTakesTheAnnotation()
	{
		var (document, warnings) = Parse("erDiagram\n%% @about First\nA { int id } B { int id }\n%% @rows 3\nC {\n%% @values 1\nint x int y }\n");

		warnings.Should().BeEmpty();
		Above(document).Should().Equal(["A: about=First 2:4", "C: rows=3 4:4", "C.x: values=1 6:4"]);
	}

	[VerifyTest]
	[Row("%% @row 5", "3:4: warning: An ER diagram has no word '@row'. Did you mean '@rows'? " + Words)]
	[Row("%% @owner Ada", "3:4: warning: An ER diagram has no word '@owner'. " + Words)]
	[Row("%% @about", "3:4: warning: '@about' takes a text, and none is given.")]
	[Row("%% @rows many", "3:10: warning: '@rows' takes a number such as 8.4M, and 'many' is none.")]
	[Row("%% @rows 8.4MB", "3:10: warning: '@rows' takes a number such as 8.4M, and '8.4MB' is none.")]
	[Row("%% @rows .4", "3:10: warning: '@rows' takes a number such as 8.4M, and '.4' is none.")]
	[Row("%% @rows 1 @rows 2", "3:4: warning: '@rows' is given again on line 3, and the last one counts.")]
	[Row("%% @mark a,, b", "3:10: warning: '@mark' takes a name or several with commas, and 'a,, b' is none.")]
	[Row("%% @mark personal: Erased on request", "3:10: warning: '@mark' takes a name or several with commas, and 'personal: Erased on request' is none.")]
	[Row("%% @mark \"a, b", "3:10: warning: '@mark' takes a name or several with commas, and '\"a, b' is none.")]
	[Row("%% @values a, b", "3:4: warning: '@values' stands above a column, not above a table.")]
	[Row("%% @group Sales: ORDR, ALSO", "3:11: warning: '@group' names the table 'ORDR', which the source does not have.")]
	[Row("%% @group Sales: Goods", "3:11: warning: '@group' names the table 'Goods', which the source does not have.")]
	[Row("%% @group Sales: order", "3:11: warning: '@group' names the table 'order', which the source does not have.")]
	[Row("%% @group ORDER", "3:11: warning: '@group' takes a name, a colon and the names of its tables, and 'ORDER' is none.")]
	[Row("%% @group Sales:", "3:11: warning: '@group' takes a name, a colon and the names of its tables, and 'Sales:' is none.")]
	[Row("%% @group A, B: ORDER", "3:11: warning: '@group' takes a name, a colon and the names of its tables, and 'A, B: ORDER' is none.")]
	public void AProblemIsAWarningAndTheDiagramDraws(string comment, string warning)
	{
		const string Before = "erDiagram\nsubgraph Goods\n";
		const string After = "\nORDER {\nint id\n}\nend\nORDER ||--|| Goods : in\n";

		var (document, warnings) = Parse(Before + comment + After);

		warnings.Should().Equal([warning]);
		document.DiagramAnnotations.Concat(Annotations(document.Statements)).Count(a => a.Ignored).Should().Be(1);
		// Of a word given twice the last one counts, and is drawn.
		var kept = comment == "%% @rows 1 @rows 2" ? "%% @rows 2" : "";
		Mermaid.Default.RenderSvg(Before + comment + After).Should().Be(Mermaid.Default.RenderSvg(Before + kept + After));
		var written = Mermaid.Default.Write(document);
		written.Should().Contain("%% @");
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("%% @rows 5\nerDiagram\nA\n", "1:4: warning: '@rows' stands above a table, not above the keyword line.")]
	[Row("%% @mark personal\nerDiagram\nA\n", "1:10: warning: '@mark' above the keyword line takes a name, a colon and a text, and 'personal' is none.")]
	[Row("%% @mark personal:\nerDiagram\nA\n", "1:10: warning: '@mark' above the keyword line takes a name, a colon and a text, and 'personal:' is none.")]
	[Row("erDiagram\n%% @mark old\nA ||--|| B : x\n", "2:4: warning: '@mark' stands above the keyword line, a table or a column, not above a relationship.")]
	[Row("erDiagram\n%% @about x\naccTitle: T\n", "2:4: warning: '@about' stands above a table, not above a setting of the diagram.")]
	[Row("erDiagram\n%% @about x\ndirection LR\n", "2:4: warning: '@about' stands above a table, not above a setting of the diagram.")]
	[Row("erDiagram\n%% @about x\nsubgraph G\nA\nend\n", "2:4: warning: '@about' stands above a table, not above a subgraph.")]
	[Row("erDiagram\nsubgraph G\n%% @about x\ndirection LR\nend\n", "3:4: warning: '@about' stands above a table, not above a direction.")]
	[Row("erDiagram\n%% @about x\nstyle A fill:#fff\n", "2:4: warning: '@about' stands above a table, not above a class or a style.")]
	[Row("erDiagram\nA {\n%% @about x\nint id\n}\n", "3:4: warning: '@about' stands above a table, not above a column.")]
	[Row("erDiagram\nA {\nint id\n%% @note Late\n}\nB\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("erDiagram\nsubgraph G\nA\n%% @about B\nend\nB\n", "4:4: warning: '@about' has no statement under it.")]
	[Row("erDiagram\nA\n%% @note Late\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("erDiagram\n%% @note a %%{ }\nA\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AMisplacedAnnotationIsAWarning(string source, string warning) => Parse(source).Warnings.Should().Equal([warning]);

	[VerifyTest]
	[Row("0")]
	[Row("8.4M")]
	[Row("12 k")]
	[Row("1,200,000")]
	[Row("1 200 000")]
	[Row("3T")]
	public void RowsAreANumberAsPeopleWriteOne(string rows) => Parse($"erDiagram\n%% @rows {rows}\nA\n").Warnings.Should().BeEmpty();

	[VerifyTest]
	public void AGroupNamesTablesOfARelationshipAndQuotedOnes()
	{
		var (_, warnings) = Parse("%% @group Sales: A, \"B, C\", Two words\nerDiagram\nA ||--|| \"B, C\" : x\n\"Two words\"[Short]\n");

		warnings.Should().BeEmpty();
		var group = ErAnnotations.Group("\"Sales, north\": A, \"B, C\", Two words")!.Value;
		group.Name.Should().Be("Sales, north");
		group.Tables.Should().Equal(["A", "B, C", "Two words"]);
		ErAnnotations.Mark("personal: Erased: always")!.Value.Should().Be(("personal", "Erased: always"));
		ErAnnotations.List("10: low, 20: high").Should().Equal(["10: low", "20: high"]);
	}

	/// <summary>The styling that <see cref="StrictStyling"/> drops takes its own annotations with it and no others.</summary>
	[VerifyTest]
	public void StrictStylingKeepsTheAnnotationsOfWhatItKeeps()
	{
		var (document, _) = Parse("erDiagram\n%% @note a\nA:::x ||--|| B:::x : r\n%% @about b\nA:::x\n%% @note c\nsubgraph G\n%% @note d\nC\nend\n%% @note e\nclass A x,y\n%% @note f\nstyle A fill:#fff\n");
		var styler = new StrictStyler(new StrictStyling { AllowedClasses = ["y"] }, null, report: false);

		Above(ErStrict.Strip(document, styler)).Select(WithoutPlaces).Should().Equal(
			["ErRelationship: note=a", "A: about=b", "ErSubgraph: note=c", "C: note=d", "ErClassAssignment: note=e"]);
	}

	[VerifyTest]
	[Row("About", "x", "a word with a capital")]
	[Row("about", "", "an empty value")]
	[Row("rows", "5 @mark a", "a short value with another word in it")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("group", "Sales: A", "a word of the whole diagram above a table")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		MermaidAnnotation[] annotations = [new(word, value)];
		Action table = () => Mermaid.Default.Write(new ErDocument { Statements = [new ErEntity("A") { Annotations = annotations }] });
		Action column = () => Mermaid.Default.Write(new ErDocument { Statements = [new ErEntity("A") { Attributes = [new ErAttribute("int", "x") { Annotations = annotations }] }] });

		table.Should().Throw<ArgumentException>(reason);
		column.Should().Throw<ArgumentException>(reason);
	}

	[VerifyTest]
	public void RefusesAnAnnotationWhereTheTextReadsAsADirection()
	{
		MermaidAnnotation[] note = [new("note", "x")];
		Action direction = () => Mermaid.Default.Write(new ErDocument { Statements = [new ErDirection("LR") { Annotations = note }] });
		Action acrossTheNote = () => Mermaid.Default.Write(new ErDocument { Statements = [new ErEntity("direction"), new ErEntity("TBL") { Annotations = note }] });

		direction.Should().Throw<ArgumentException>();
		acrossTheNote.Should().Throw<ArgumentException>();
	}

	/// <summary>The rule for a direction does not cross U+2028 or U+2029, so a name that holds one before the word is a table.</summary>
	[VerifyTest]
	[Row("\u2028direction")]
	[Row("\u2029direction")]
	[Row("a\u2028b-direction")]
	public void WritesATableWhoseNameHasALineEndBeforeDirection(string name)
	{
		var written = Mermaid.Default.Write(new ErDocument { Statements = [new ErEntity(name), new ErEntity("LR")] });

		((ErDocument)Mermaid.Default.Parse(written)).Statements.Select(s => (s as ErEntity)?.Name).Should().Equal([name, "LR"]);
	}

	[VerifyTest]
	[Row("direction\u2028")]
	[Row("a-direction")]
	public void RefusesATableThatTheRuleForADirectionStillReads(string name)
	{
		Action write = () => Mermaid.Default.Write(new ErDocument { Statements = [new ErEntity(name), new ErEntity("LR")] });

		write.Should().Throw<ArgumentException>();
	}

	[VerifyTest]
	public void ADiagramThatDoesNotParseStillReportsItsError()
	{
		Mermaid.Default.TryParse("erDiagram\n%% @abot x\nA\nB ||\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	[VerifyTest]
	public void CommentsDirectivesAndLineBreaksInAnyOrderKeepEachAnnotationOnItsLineAndReadBack()
	{
		string[] pieces = ["%%", "%%{", "%%{init: {}}%%", "}%%", " @rows 5", "@note x", "@about y", " ", "\n", "\n", "\r\n", "\r", "\nA", "\nA {\nint x", "\n}", " }", "\nsubgraph G\n", "\nend\n", "\naccDescr {\none\n\ntwo }", "\ndirection LR\n", "\u2028"];
		var parsed = 0;
		Gen.Int[0, pieces.Length - 1].Select(i => pieces[i]).Array[0, 20].Sample(
			parts =>
			{
				var source = "erDiagram\n%% @about First\nA\n" + string.Concat(parts);
				if (!Mermaid.Default.TryParse(source, out var read, out _))
				{
					return;
				}

				_ = Interlocked.Increment(ref parsed);
				var document = (ErDocument)read!;
				var lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
				foreach (var annotation in document.DiagramAnnotations.Concat(Annotations(document.Statements)))
				{
					lines[annotation.Line - 1][(annotation.Column - 1)..].Should().StartWith("@" + annotation.Word, source);
				}

				Values((ErDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).Should().Equal(Values(document), source);
			},
			iter: 20_000);

		parsed.Should().BeGreaterThan(1_000);
	}

	/// <summary>The annotations of the diagram and then of each statement and attribute, without their places.</summary>
	private static List<string> Values(ErDocument document) =>
		[string.Join('|', document.DiagramAnnotations.Select(a => $"{a.Word}={a.Value}")), .. Above(document).Select(WithoutPlaces)];

	private static string WithoutPlaces(string line) => string.Join('|', line.Split('|').Select(part => part[..part.LastIndexOf(' ')]));

	private static (ErDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((ErDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	/// <summary>Each statement and attribute that has annotations, with them, in source order.</summary>
	private static List<string> Above(ErDocument document)
	{
		var lines = new List<string>();
		Add(document.Statements);
		return lines;

		void Add(List<ErStatement> statements)
		{
			foreach (var statement in statements)
			{
				var name = statement is ErEntity table ? table.Name : statement.GetType().Name;
				AddLine(name, statement.Annotations);
				foreach (var attribute in (statement as ErEntity)?.Attributes ?? [])
				{
					AddLine($"{name}.{attribute.Name}", attribute.Annotations);
				}

				Add((statement as ErSubgraph)?.Statements ?? []);
			}
		}

		void AddLine(string name, IReadOnlyList<MermaidAnnotation> annotations)
		{
			if (annotations.Count > 0)
			{
				lines.Add($"{name}: {Text(annotations)}");
			}
		}
	}

	private static IEnumerable<MermaidAnnotation> Annotations(List<ErStatement> statements) =>
		statements.SelectMany(s => s.Annotations
			.Concat(((s as ErEntity)?.Attributes ?? []).SelectMany(a => a.Annotations))
			.Concat(Annotations((s as ErSubgraph)?.Statements ?? [])));

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}
