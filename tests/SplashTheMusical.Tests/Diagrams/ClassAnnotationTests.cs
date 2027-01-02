using CsCheck;
using SplashTheMusical.Diagrams.Class;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The annotations of <c>docs/enhanced-diagrams.md</c> in a class diagram: where each goes, its warnings and the write.</summary>
public class ClassAnnotationTests
{
	private const string Words = "Its words are @title, @subtitle, @source, @leftout, @look and @note.";

	/// <summary>A source in the writer's own form, with a note above each kind of statement and above members.</summary>
	private const string Bakery = """
		%% @subtitle What the shop keeps
		%% @note Two tills: one of them is old
		classDiagram
		  %% @note The shop's own part
		  namespace Shop {
		    %% @note Made once: never changed after it is baked
		    %% @note Ask @ada for #35; 100%% of it
		    class Loaf {
		      %% @note In grams
		      +int weight
		      +Date baked
		      %% @note Counts: the days
		      %% @note No more than four
		      +isFresh() bool
		    }
		    %% @note Above Mermaid's own note
		    note "Closed on Monday"
		    %% @note An inner part
		    namespace Oven {
		      %% @note Hot
		      class Fire
		    }
		  }
		  %% @note One in nine has two
		  Customer --> Loaf : buys
		  %% @note Above a member of its own statement
		  Customer : +String name
		  %% @note Above an annotation
		  <<interface>> Customer
		  %% @note Above a link
		  link Customer "https://example.com"
		  %% @note Above a style
		  style Customer fill:#f9f
		  %% @note Above a class of the stylesheet
		  cssClass "Customer,Loaf" old

		""";

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void EachNoteIsKeptAboveItsStatementThroughAWrite(string newLine)
	{
		var (document, warnings) = Parse(Bakery.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be("subtitle=What the shop keeps 1:4|note=Two tills: one of them is old 2:4");
		All(document.Statements).Select(s => $"{s.GetType().Name} {Text(s.Annotations)}").Should().Equal(
			["ClassNamespace note=The shop's own part 4:6",
			"ClassDefinition note=Made once: never changed after it is baked 6:8|note=Ask @ada for #35; 100%% of it 7:8",
			"ClassNote note=Above Mermaid's own note 16:8",
			"ClassNamespace note=An inner part 18:8",
			"ClassDefinition note=Hot 20:10",
			"ClassRelation note=One in nine has two 24:6",
			"ClassMemberStatement note=Above a member of its own statement 26:6",
			"ClassAnnotation note=Above an annotation 28:6",
			"ClassInteraction note=Above a link 30:6",
			"ClassStyle note=Above a style 32:6",
			"ClassCssClass note=Above a class of the stylesheet 34:6"]);
		Members(document).Should().Equal(["0: note=In grams 9:10", "2: note=Counts: the days 12:10|note=No more than four 13:10"]);
		Mermaid.Default.Write(document).Should().Be(Bakery.ReplaceLineEndings("\n"));
	}

	[VerifyTest]
	public void TheWholeDiagramsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @note in the front matter"
			---
			%% @source The handbook
			classDiagram
			%% @note Above the direction
			direction LR
			%% @note Above the accessibility title
			accTitle: The shop
			%% @note Above the description
			accDescr {
			  two
			  lines
			}
			%% @note Above a style's definition
			classDef old fill:#f9f
			%%{init: {"theme": "dark"}}%%
			class Loaf {
			  %% @leftout The price
			  %% @title The shop
			  +int weight
			}
			%% @subtitle Below the classes
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"source=The handbook 4:4|note=Above the direction 6:4|note=Above the accessibility title 8:4|note=Above the description 10:4|note=Above a style's definition 15:4|leftout=The price 19:6|title=The shop 20:6|subtitle=Below the classes 23:4");
		All(document.Statements).SelectMany(s => s.Annotations).Should().BeEmpty();
		Members(document).Should().BeEmpty();
	}

	[VerifyTest]
	[Row("%% @note x\n\n%% plain\nclass A", "note=x 2:4")]
	[Row("%%@note x  \n%%\nclass A", "note=x 2:3")]
	[Row("class A; %% @note no\n%% @note x\nclass B", "/note=x 3:4")]
	[Row("class A {\n}\n%% @note x\nclass B", "/note=x 4:4")]
	[Row("%%{init: {}}%% %% @note x\nclass A", "note=x 2:19")]
	[Row("A --> B\n%% @note x\nB --> A", "/note=x 3:4")]
	public void ANoteStandsAboveTheNextStatement(string statements, string expected)
	{
		if (!Mermaid.Default.TryParse("classDiagram\n" + statements + "\n", out _, out _))
		{
			// The lexer reads no comment after a statement on its line.
			statements.Should().Contain("; %%");
			return;
		}

		var (document, warnings) = Parse("classDiagram\n" + statements + "\n");

		warnings.Should().BeEmpty();
		string.Join('/', All(document.Statements).Select(s => Text(s.Annotations))).Should().Be(expected);
	}

	[VerifyTest]
	[Row("%% @noet Less", "3:4: warning: A class diagram has no word '@noet'. Did you mean '@note'? " + Words)]
	[Row("%% @owner Ada", "3:4: warning: A class diagram has no word '@owner'. " + Words)]
	[Row("%% @note", "3:4: warning: '@note' takes a text, and none is given.")]
	public void AProblemIsAWarningAndTheDiagramDrawsTheSame(string comment, string warning)
	{
		const string Before = "classDiagram\nclass A\n";
		const string After = "class B {\n+int id\n}\n";

		var (document, warnings) = Parse(Before + comment + "\n" + After);

		warnings.Should().Equal([warning]);
		document.Statements[1].Annotations.Should().HaveCount(1);
		document.Statements[1].Annotations[0].Ignored.Should().BeTrue();
		Mermaid.Default.RenderSvg(Before + comment + "\n" + After).Should().Be(Mermaid.Default.RenderSvg(Before + After));
		var written = Mermaid.Default.Write(document);
		written.Should().Contain(comment + "\n");
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("classDiagram\nclass A\n%% @note Late\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("classDiagram\nclass A {\n+int id\n%% @note Late\n}\nclass B\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("classDiagram\nclass A {\n%% @note Late\n}\nclass B\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("classDiagram\nnamespace N {\nclass A\n%% @note Late\n}\nclass B\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("classDiagram\n%% @note a %%{ }\nclass A\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AMisplacedNoteIsAWarning(string source, string warning)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		_ = Parse(Mermaid.Default.Write(document));
	}

	/// <summary>Comments between any lines of a class diagram change none of its statements.</summary>
	[VerifyTest]
	public void TheStatementsAreTheSameWithTheCommentsAsWithout()
	{
		string[] lines =
		[
			"classDiagram", "direction LR", "accTitle: T", "accDescr {", "one", "}", "namespace N {", "class A", "class B {", "+int id", "  +go() bool", "}", "note \"x\"", "}",
			"A \"1\" --> \"*\" B : has", "A : +String name", "<<enum>> A", "note for A \"y\"", "style A fill:#fff", "class C:::old",
		];
		string[] comments = ["%% @note Yes: 5", "  %% @note Less #1; or #quot;", "%%@note class D", "%% @title section T", "%% @note } %", "%% @note"];
		var plain = Statements(Parse(string.Join('\n', lines)).Document);
		plain.Should().HaveCount(10);

		Gen.Select(Gen.Int[0, lines.Length], Gen.Int[0, comments.Length - 1]).Array[1, 8].Sample(places =>
		{
			var commented = new List<string>();
			for (var i = 0; i <= lines.Length; i++)
			{
				commented.AddRange(places.Where(p => p.Item1 == i).Select(p => comments[p.Item2]));
				if (i < lines.Length)
				{
					commented.Add(lines[i]);
				}
			}

			var source = string.Join('\n', commented);
			Statements(Parse(source).Document).Should().Equal(plain, source);
		});
	}

	[VerifyTest]
	[Row("Note", "less", "a word with a capital")]
	[Row("note", "", "an empty value")]
	[Row("note", " less", "space before the value")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("title", "The shop", "a word of the whole diagram above a statement")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		MermaidAnnotation[] annotations = [new(word, value)];
		ClassStatement[] statements =
		[
			new ClassDefinition("A") { Annotations = annotations },
			new ClassDefinition("A") { Members = ["+int id"], MemberAnnotations = [new ClassMemberAnnotations(0, annotations)] },
		];
		foreach (var statement in statements)
		{
			Action write = () => Mermaid.Default.Write(new ClassDocument { Statements = [statement] });

			write.Should().Throw<ArgumentException>(reason);
		}
	}

	[VerifyTest]
	public void RefusesANoteAboveASettingOfTheWholeDiagram()
	{
		MermaidAnnotation[] note = [new("note", "Less")];
		ClassStatement[] settings = [new ClassDirection("LR") { Annotations = note }, new ClassStyleDefinition(["old"], ["fill:#f9f"]) { Annotations = note }];
		foreach (var setting in settings)
		{
			Throws<ArgumentException>(() => Mermaid.Default.Write(new ClassDocument { Statements = [setting] })).Message.Should().Contain("DiagramAnnotations");
		}
	}

	[VerifyTest]
	public void ADiagramThatDoesNotParseStillReportsItsError()
	{
		Mermaid.Default.TryParse("classDiagram\n%% @noet Less\nclass A\nclass {\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	/// <summary>The annotations of the statements, and of those of a namespace after it.</summary>
	private static IEnumerable<ClassStatement> All(List<ClassStatement> statements) =>
		statements.SelectMany(s => s is ClassNamespace n ? [s, .. All(n.Statements)] : new[] { s });

	private static List<string> Members(ClassDocument document) =>
		[.. All(document.Statements).OfType<ClassDefinition>().SelectMany(d => d.MemberAnnotations ?? []).Select(a => $"{a.Index}: {Text(a.Annotations)}")];

	/// <summary>Each statement as a write gives it without its annotations.</summary>
	private static List<string> Statements(ClassDocument document)
	{
		foreach (var statement in All(document.Statements))
		{
			statement.Annotations = [];
			if (statement is ClassDefinition definition)
			{
				definition.MemberAnnotations = null;
			}
		}

		return [document.AccessibilityTitle ?? "", document.AccessibilityDescription ?? "", .. document.Statements.Select(s => Mermaid.Default.Write(new ClassDocument { Statements = [s] }))];
	}

	private static (ClassDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((ClassDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}
