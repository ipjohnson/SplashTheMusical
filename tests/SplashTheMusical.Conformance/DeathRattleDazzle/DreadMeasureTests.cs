using System.Globalization;

namespace SplashTheMusical.Conformance.DeathRattleDazzle;

/// <summary>
/// The writers of <c>mise run death-rattle-dazzle-scores</c> and <c>mise run death-rattle-dazzle-sheet</c>, which write
/// nothing unless their variable is set, and the tests of the tables, the rows, the sheet-cases fixture and the page.
/// </summary>
/// <remarks>
/// <c>tools/death-rattle-dazzle/measure.sh</c> sets the variables. It runs this project against the core of another
/// build to measure that build with this branch's gate and scores.
/// </remarks>
public class DreadMeasureTests
{
	/// <summary>The label of a run of the scores, which writes <c>runs/&lt;label&gt;/cases.tsv</c> and the table.</summary>
	public const string ScoresVariable = "STM_DREAD_SCORES";

	/// <summary>Two labels, as <c>a,b</c>, whose runs' difference to write.</summary>
	public const string DifferenceVariable = "STM_DREAD_DIFFERENCE";

	/// <summary>The label of a sheet, which draws the cases of <see cref="SheetCasesVariable"/> into <c>sheets/&lt;label&gt;</c>.</summary>
	public const string SheetVariable = "STM_DREAD_SHEET";

	/// <summary>Corpus cases and data set ids, split by commas or spaces. Without it, the cases of the fixture.</summary>
	public const string SheetCasesVariable = "STM_DREAD_SHEET_CASES";

	/// <summary>Two labels, as <c>a,b</c>, whose sheets to put side by side on one page.</summary>
	public const string PairVariable = "STM_DREAD_PAIR";

	/// <summary>1 to score the engine's result alone, before DreadRefinement.</summary>
	public const string EngineVariable = "STM_DREAD_ENGINE";

	/// <summary>The build being measured, as words for the table's heading.</summary>
	public const string BuildVariable = "STM_DREAD_BUILD";

	/// <summary>The folder of the data set, or <c>none</c>. Without it, <see cref="DreadMeasure.DefaultDataFolder"/> when it is there.</summary>
	public const string DataVariable = "STM_DREAD_DATA";

	/// <summary>The most diagrams of the data set to draw.</summary>
	public const string DataLimitVariable = "STM_DREAD_DATA_LIMIT";

	/// <summary>The folder everything is written to. Without it, <c>.artifacts/death-rattle-dazzle</c>.</summary>
	public const string OutVariable = "STM_DREAD_OUT";

	private static string Out => Variable(OutVariable) ?? Path.Combine(CorpusCheck.RepositoryRoot, ".artifacts", "death-rattle-dazzle");

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheScoresWhenAsked()
	{
		if (Variable(ScoresVariable) is not { } label)
		{
			return;
		}

		var engineAlone = Variable(EngineVariable) == "1";
		var measure = new DreadMeasure(engineAlone);
		var rows = new List<DreadRow>();
		var notes = new List<string>();
		foreach (var (name, source) in DreadMeasure.CorpusCases())
		{
			rows.AddRange(measure.Draw(name, source, DreadMeasure.Corpus, "", out _));
		}

		notes.Add($"The corpus: {measure.Unparsed} cases of the five types do not parse, or the dagre port refuses them too, and are left out.");
		var corpusUnparsed = measure.Unparsed;
		if (DataFolder() is { } folder)
		{
			var limit = Variable(DataLimitVariable) is { } text ? int.Parse(text, CultureInfo.InvariantCulture) : int.MaxValue;
			var count = 0;
			foreach (var (id, repo, source) in DreadMeasure.DataSetDiagrams(folder, DreadMeasure.PerRepository, limit))
			{
				rows.AddRange(measure.Draw(id, source, DreadMeasure.DataSet, repo, out _));
				if (++count % 2000 == 0)
				{
					Console.WriteLine($"{count} diagrams of the data set drawn");
				}
			}

			notes.Add($"The data set: {count} diagrams read from {folder}, of which {measure.Unparsed - corpusUnparsed} do not parse and are left out.");
		}
		else
		{
			notes.Add("The data set: not read.");
		}

		var run = Path.Combine(Out, "runs", label);
		DreadRow.Write(Path.Combine(run, "cases.tsv"), rows);
		var table = DreadTable.Scores(rows, label, Variable(BuildVariable) ?? "this branch", engineAlone, notes);
		File.WriteAllText(Path.Combine(run, "scores.md"), table);
		File.WriteAllText(Path.Combine(Out, "scores.md"), table);
		Console.WriteLine($"wrote {rows.Count} layouts to {Path.Combine(run, "cases.tsv")} and the table to {Path.Combine(Out, "scores.md")}");
	}

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheDifferenceWhenAsked()
	{
		if (Labels(DifferenceVariable) is not { } labels)
		{
			return;
		}

		var (a, b) = labels;
		var before = DreadRow.Read(Path.Combine(Out, "runs", a, "cases.tsv"));
		var after = DreadRow.Read(Path.Combine(Out, "runs", b, "cases.tsv"));
		var path = Path.Combine(Out, $"difference-{a}-against-{b}.md");
		File.WriteAllText(path, DreadTable.Difference(before, a, after, b));
		Console.WriteLine($"wrote {path}");
	}

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheSheetWhenAsked()
	{
		if (Variable(SheetVariable) is not { } label)
		{
			return;
		}

		var cases = Variable(SheetCasesVariable) is { } given
			? [.. given.Split([',', ' ', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(c => (c, ""))]
			: DreadSheet.Cases(File.ReadAllText(DreadSheet.CasesPath), out _);
		var folder = Path.Combine(Out, "sheets", label);
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, true);
		}

		var ids = cases.Select(c => c.Item1).Where(DreadMeasure.IsDataSetId).ToHashSet(StringComparer.Ordinal);
		var data = ids.Count > 0 && DataFolder() is { } dataFolder
			? DreadMeasure.DataSetDiagrams(dataFolder, int.MaxValue, int.MaxValue, ids).ToDictionary(d => d.Id, d => (d.Repo, d.Source))
			: [];
		var measure = new DreadMeasure(Variable(EngineVariable) == "1");
		var rows = new List<DreadRow>();
		foreach (var (name, _) in cases)
		{
			var corpusPath = Path.Combine(CorpusCheck.CorpusRoot, name + ".mmd");
			string? svg;
			if (data.TryGetValue(name, out var diagram))
			{
				rows.AddRange(measure.Draw(name, diagram.Source, DreadMeasure.DataSet, diagram.Repo, out svg));
			}
			else if (File.Exists(corpusPath))
			{
				rows.AddRange(measure.Draw(name, CorpusComparison.Source(CorpusCheck.CorpusRoot, name), DreadMeasure.Corpus, "", out svg));
			}
			else
			{
				Console.WriteLine($"{name}: no corpus case or data set diagram of that name");
				continue;
			}

			if (svg is not null)
			{
				var path = DreadSheet.SvgPath(folder, name);
				Directory.CreateDirectory(Path.GetDirectoryName(path)!);
				File.WriteAllText(path, svg);
			}
		}

		DreadRow.Write(Path.Combine(folder, "cases.tsv"), rows);
		File.WriteAllLines(Path.Combine(folder, "cases.txt"), cases.Select(c => $"{c.Item1}\t{(c.Item2.Length > 0 ? c.Item2 : "-")}"));
		var page = Path.Combine(folder, "index.html");
		File.WriteAllText(page, DreadSheet.Page($"layout: dread, {label}", cases, [(label, folder, ".", ByCase(rows))]));
		Console.WriteLine($"wrote {page}");
	}

	[VerifyTest]
	[AllowNoChecks]
	public void WritesThePairWhenAsked()
	{
		if (Labels(PairVariable) is not { } labels)
		{
			return;
		}

		var (a, b) = labels;
		var sheets = Path.Combine(Out, "sheets");
		var cases = DreadSheet.Cases(File.ReadAllText(Path.Combine(sheets, a, "cases.txt")), out _).Select(c => (c.Case, c.Why == "-" ? "" : c.Why)).ToList();
		var folder = Path.Combine(sheets, $"{a}-against-{b}");
		Directory.CreateDirectory(folder);
		var page = Path.Combine(folder, "index.html");
		File.WriteAllText(page, DreadSheet.Page($"layout: dread, {a} against {b}", cases,
		[
			(a, Path.Combine(sheets, a), "../" + a, ByCase(DreadRow.Read(Path.Combine(sheets, a, "cases.tsv")))),
			(b, Path.Combine(sheets, b), "../" + b, ByCase(DreadRow.Read(Path.Combine(sheets, b, "cases.tsv")))),
		]));
		Console.WriteLine($"wrote {page}");
	}

	[VerifyTest]
	public void TheSheetCasesAreCorpusCasesOfTheFiveTypesWithWhatEachShows()
	{
		var cases = DreadSheet.Cases(File.ReadAllText(DreadSheet.CasesPath), out var problems);
		foreach (var (name, _) in cases)
		{
			var type = name.Split('/')[0];
			if (!DreadCorpusTests.Types.Contains(type) || !File.Exists(Path.Combine(CorpusCheck.CorpusRoot, name + ".mmd")))
			{
				problems.Add($"not a corpus case of the five types: {name}");
			}
		}

		cases.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ASheetCasesLineNeedsACaseAndWhatItShows()
	{
		var cases = DreadSheet.Cases("flowchart/a\ta tree\n# a comment\n\nflowchart/b\nflowchart/c\t \nflowchart/a\tagain\nflowchart/d\tone\ttwo", out var problems);

		cases.Should().HaveCount(1);
		problems.Should().HaveCount(4);
	}

	[VerifyTest]
	public void ARowReadsBackAsItWasWritten()
	{
		var row = Row("flowchart/a#2", 12, crossings: 3);
		row.Detail = "stability: an error";
		row.Values[DreadRow.MovedPx] = 0.125;
		var path = Path.Combine(Path.GetTempPath(), $"dread-rows-{Guid.NewGuid():N}.tsv");
		try
		{
			DreadRow.Write(path, [row]);
			var read = DreadRow.Read(path);

			read.Should().HaveCount(1);
			read[0].Line().Should().Be(row.Line());
		}
		finally
		{
			File.Delete(path);
		}
	}

	[VerifyTest]
	public void TheScoresSortLayoutsIntoSizeClassesByTheirNodes()
	{
		var hard = Row("flowchart/b", 10, crossings: 4);
		hard.Values[DreadRow.Hard] = 1;
		hard.Values["NodeOverlaps"] = 2;
		var rows = new List<DreadRow>
		{
			Row("flowchart/a", 3, crossings: 0),
			hard,
			Row("flowchart/c", 11, crossings: 6),
			new() { Case = "flowchart/d", Source = DreadMeasure.Corpus, Nodes = 120, Outcome = DreadRow.TooLarge },
		};

		var table = DreadTable.Scores(rows, "main", "a build", false, []);

		table.Should().Contain("| Layouts | 2 | 1 | 0 | 1 | 4 |");
		table.Should().Contain("| Too large, laid out with dagre | 0 | 0 | 0 | 1 | 1 |");
		table.Should().Contain("| Pass the gate | 50.0% | 100.0% | - | - | 66.7% |");
		table.Should().Contain("| Crossings per pair, per layout | 2.00 | 6.00 | - | - | 3.33 |");
		table.Should().Contain("| node overlaps (hard) | 1 (2) | 0 (0) | 0 (0) | 0 (0) | 1 (2) |");
		table.Should().NotContain("Data set");
	}

	[VerifyTest]
	public void TheDifferenceComparesTheLayoutsBothRunsDrew()
	{
		var before = new List<DreadRow>
		{
			Row("flowchart/a", 3, crossings: 2),
			Row("flowchart/b", 4, crossings: 8),
		};
		var hard = Row("flowchart/a", 3, crossings: 1);
		hard.Values[DreadRow.Hard] = 1;
		var after = new List<DreadRow>
		{
			hard,
			new() { Case = "flowchart/b", Source = DreadMeasure.Corpus, Nodes = 4, Outcome = DreadRow.Failed },
		};

		var table = DreadTable.Difference(before, "old", after, "new");

		table.Should().Contain("| Failed | 0 → 1 (+1) |");
		table.Should().Contain("| Crossings per pair, per layout | 2.00 → 1.00 (-1.00) |");
		table.Should().Contain("| Pass the gate | 100.0% → 0.0% (-100.0) |");
		table.Should().Contain("Pass the gate in old and not in new: flowchart/a.");
	}

	[VerifyTest]
	[Row(0.004, "0.00", "0.00")]
	[Row(-0.004, "0.00", "0.00")]
	[Row(0.26, "0.0", "+0.3")]
	[Row(-2, "0", "-2")]
	public void ADifferenceThatRoundsToZeroHasNoSign(double value, string format, string written) =>
		DreadTable.Signed(value, format).Should().Be(written);

	[VerifyTest]
	public void ThePageShowsEachCasesDrawingsAtOneScale()
	{
		var root = Path.Combine(Path.GetTempPath(), $"dread-sheet-{Guid.NewGuid():N}");
		try
		{
			var a = Path.Combine(root, "a");
			var b = Path.Combine(root, "b");
			Directory.CreateDirectory(Path.Combine(a, "svg", "flowchart"));
			Directory.CreateDirectory(Path.Combine(b, "svg", "flowchart"));
			File.WriteAllText(DreadSheet.SvgPath(a, "flowchart/x"), "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100%\" viewBox=\"0 0 1720 100\"></svg>");
			File.WriteAllText(DreadSheet.SvgPath(b, "flowchart/x"), "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-8 -8 860 200\"></svg>");
			var drawn = Row("flowchart/x", 3, crossings: 1);

			var page = DreadSheet.Page("a against b", [("flowchart/x", "a tree")],
			[
				("a", a, "../a", new Dictionary<string, DreadRow> { ["flowchart/x"] = drawn }),
				("b", b, "../b", new Dictionary<string, DreadRow>()),
			]);

			page.Should().Contain("<img src=\"../a/svg/flowchart/x.svg\" width=\"860\" height=\"50\"");
			page.Should().Contain("<img src=\"../b/svg/flowchart/x.svg\" width=\"430\" height=\"100\"");
			page.Should().Contain("crossings 1, bends 0, line drawn 0 px, <span class=\"pass\">passes the gate</span>");
			page.Should().Contain("<p class=\"why\">a tree</p>");
		}
		finally
		{
			Directory.Delete(root, true);
		}
	}

	[VerifyTest]
	public void ACaptionNamesEachFaultOfTheGate()
	{
		var row = Row("flowchart/x", 3, crossings: 0);
		row.Values["LabelHits"] = 2;
		row.Values[DreadRow.Soft] = 1;

		DreadSheet.Caption(row).Should().Contain("fails the gate: label hits 2");
		DreadSheet.Caption(new DreadRow { Outcome = DreadRow.TooLarge }).Should().Contain("too large, laid out with dagre");
	}

	private static DreadRow Row(string name, int nodes, int crossings)
	{
		var row = new DreadRow { Case = name, Source = DreadMeasure.Corpus, Nodes = nodes, Edges = nodes - 1, Outcome = DreadRow.Drawn };
		foreach (var column in DreadRow.Columns)
		{
			row.Values[column] = 0;
		}

		row.Values.Remove(DreadRow.MovedShare);
		row.Values.Remove(DreadRow.MovedPx);
		row.Values[nameof(DreadScore.Crossings)] = crossings;
		row.Values[nameof(DreadScore.CrossingsDrawn)] = crossings;
		row.Values[nameof(DreadScore.Edges)] = nodes - 1;
		return row;
	}

	private static Dictionary<string, DreadRow> ByCase(List<DreadRow> rows) => rows.GroupBy(r => r.Case).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);

	private static string? Variable(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value ? value : null;

	private static (string, string)? Labels(string variable) =>
		Variable(variable)?.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) is [var a, var b] ? (a, b) : null;

	private static string? DataFolder() => Variable(DataVariable) switch
	{
		"none" => null,
		{ } folder => Directory.Exists(folder) ? folder : null,
		null => Directory.Exists(DreadMeasure.DefaultDataFolder) ? DreadMeasure.DefaultDataFolder : null,
	};
}
