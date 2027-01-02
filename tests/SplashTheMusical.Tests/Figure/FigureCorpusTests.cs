using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Cli;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Figure;

/// <summary>
/// Every figure of <c>corpus/figure</c>, which a new file there joins. mermaid.js has no such type, so a figure is held
/// to parsing without a problem and to its round trip, through the writer and through <c>stm format</c>.
/// </summary>
public class FigureCorpusTests
{
	private const string Quoted = """
		---
		title: The front matter's title
		---
		%% @look midnight
		figure
		%% A comment, which no write keeps.
		left: join -> any: a heading
		    "any": A block of that name.
		      note: One note.
		      note : Another: with a colon.
		      Takes : a day
		    refund "fail: a, b -> c", "any" -> `npm test`: At 8:30: a, b -> c
		    ("rules (two)") -> "any": not allowed
		path:
		    "fail: a, b -> c" ["over, or not"]: Waits.
		    > ready > ("rules (two)")
		    `npm test` + "at night": Runs.
		row:
		    Visit: Looks around.
		    note : A note of the row.
		role "over, or not" = muted
		kind refund = other

		""";

	public static IEnumerable<string> Cases() =>
		Directory.GetFiles(Repository.Resolve("corpus/figure"), "*.figure").Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal)!;

	public static IEnumerable<string> PathCases() => Cases().Where(name => !HasQuestions(name));

	public static IEnumerable<string> QuestionsCases() => Cases().Where(HasQuestions);

	private static bool HasQuestions(string name) => NotNull(FigureReaderTests.Parse(Source(name)).Document).Questions is not null;

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void ACaseParsesWithoutAProblemAndRoundTrips(string name)
	{
		var (document, problems) = FigureReaderTests.Parse(Source(name));

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		RoundTripPropertyTests.AssertRoundTrips(NotNull(document));
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void FormatPrintsTheSameFigureOfACase(string name) => AssertFormats(Source(name));

	[VerifyTest]
	public void FormatPrintsTheSameFigureOfNamesInQuotes()
	{
		AssertFormats(Quoted).Should().Be("""
			---
			title: "The front matter's title"
			---
			%% @look midnight
			figure

			role "over, or not" = muted
			kind refund = other

			row:
			  Visit: Looks around.
			  note: A note of the row.

			path:
			  "fail: a, b -> c" ["over, or not"]: Waits.
			  > ready > ("rules (two)")
			  `npm test` + "at night": Runs.

			left: join -> any: a heading
			  "any": A block of that name.
			    Takes: a day
			    note: One note.
			    note: Another: with a colon.
			  refund "fail: a, b -> c", "any" -> npm test: At 8:30: a, b -> c
			  ("rules (two)") -> "any": not allowed

			""");
	}

	internal static string Source(string name) =>
		File.ReadAllText(Path.Combine(Repository.Resolve("corpus/figure"), name + ".figure")).ReplaceLineEndings("\n");

	private static string AssertFormats(string source)
	{
		var formatted = Format(source);

		var (before, after) = (NotNull(FigureReaderTests.Parse(source).Document), NotNull(FigureReaderTests.Parse(formatted).Document));
		DocumentDump.FirstDifference(DocumentDump.Lines(before), DocumentDump.Lines(after)).Should().BeNull("stm format prints the same figure");
		Format(formatted).Should().Be(formatted);
		return formatted;
	}

	private static string Format(string source)
	{
		var host = new SharedStmCommandTests.MemoryHost { Files = { ["a.figure"] = source } };

		Commands.StmCommand.Run(["format", "a.figure"], host).Should().Be(0);

		host.Stderr.ToString().Should().BeEmpty();
		return host.Stdout.ToString();
	}
}
