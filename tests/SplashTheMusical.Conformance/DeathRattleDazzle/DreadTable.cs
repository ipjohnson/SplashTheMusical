using System.Globalization;
using System.Text;
using SplashTheMusical.Tests.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Conformance.DeathRattleDazzle;

/// <summary>
/// The tables of <c>mise run death-rattle-dazzle-scores</c>: the gate and the scores of one labelled run by size class,
/// and the difference of two runs. Each measure is a row of its own, and none is summed with another.
/// </summary>
internal static class DreadTable
{
	/// <summary>The size classes, by the nodes of the graph the engine is given.</summary>
	public static readonly (string Name, int Least, int Most)[] Classes =
	[
		("up to 10", 0, 10),
		("11 to 50", 11, 50),
		("51 to 100", 51, 100),
		("over 100", 101, int.MaxValue),
	];

	/// <summary>A measure of the rows of a class: its name, its value on the drawn rows, and how its value is written.</summary>
	private sealed record Measure(string Name, Func<IReadOnlyList<DreadRow>, double?> Of, string Unit);

	private const string Count = "count";
	private const string Share = "share";
	private const string Mean = "mean";
	private const string Px = "px";
	private const string Ms = "ms";

	/// <summary>The counts of a class, on all its rows.</summary>
	private static readonly Measure[] Counts =
	[
		new("Layouts", r => r.Count, Count),
		new("Drawn with dread", r => r.Count(x => x.Outcome == DreadRow.Drawn), Count),
		new("Too large, laid out with dagre", r => r.Count(x => x.Outcome == DreadRow.TooLarge), Count),
		new("Failed", r => r.Count(x => x.Outcome == DreadRow.Failed), Count),
	];

	/// <summary>The measures of a class, on its drawn rows.</summary>
	private static readonly Measure[] Measures =
	[
		new("Pass the gate", r => Part(r.Count(x => x.Passes), r.Count), Share),
		new("With a hard fault", r => Part(r.Count(x => x[DreadRow.Hard] > 0), r.Count), Share),
		new("With a soft fault", r => Part(r.Count(x => x[DreadRow.Soft] > 0), r.Count), Share),
		new("Crossings per pair, per layout", r => Average(r, nameof(DreadScore.Crossings)), Mean),
		new("Crossings as drawn, per layout", r => Average(r, nameof(DreadScore.CrossingsDrawn)), Mean),
		new("Bends per pair, per edge", r => Ratio(r, nameof(DreadScore.Bends), nameof(DreadScore.Edges)), Mean),
		new("Bends as drawn, per edge", r => Ratio(r, nameof(DreadScore.BendsDrawn), nameof(DreadScore.Edges)), Mean),
		new("Edges against the flow", r => Ratio(r, nameof(DreadScore.AgainstFlow), nameof(DreadScore.Edges)), Share),
		new("Trace length per edge, median", r => Median(r, x => Per(x, nameof(DreadScore.Length), nameof(DreadScore.Edges))), Px),
		new("Line drawn per edge, median", r => Median(r, x => Per(x, nameof(DreadScore.Ink), nameof(DreadScore.Edges))), Px),
		new("Area over the nodes' area, median", r => Median(r, x => Per(x, "Area", nameof(DreadScore.NodeArea))), Mean),
		new("Width, median", r => Median(r, x => x[nameof(DreadScore.Width)]), Px),
		new("Height, median", r => Median(r, x => x[nameof(DreadScore.Height)]), Px),
		new("Straight edges", r => Ratio(r, nameof(DreadScore.StraightEdges), nameof(DreadScore.Edges)), Share),
		new("Labelled edges whose label touches something", r => Ratio(r, nameof(DreadScore.LabelsTouching), nameof(DreadScore.LabelledEdges)), Share),
		new("Nodes that move when a leaf goes, mean", r => Average(r, DreadRow.MovedShare), Share),
		new("Move when a leaf goes, mean", r => Average(r, DreadRow.MovedPx), Px),
		new("Sibling pairs in declared order", r => Ratio(r, nameof(DreadScore.SiblingPairsInDeclaredOrder), nameof(DreadScore.SiblingPairs)), Share),
		new("Time per layout, median", r => Median(r, x => x[DreadRow.LayoutMs]), Ms),
		new("Time per layout, 90th percentile", r => Percentile(r, x => x[DreadRow.LayoutMs], 0.9), Ms),
	];

	/// <summary>The scores of one run, a section for the corpus and one for the data set when it has rows.</summary>
	public static string Scores(IReadOnlyList<DreadRow> rows, string label, string build, bool engineAlone, IReadOnlyList<string> notes)
	{
		var text = new StringBuilder();
		text.Append($"# layout: dread, {label}\n\n");
		text.Append($"Build: {build}. Scored: {(engineAlone ? "the engine's result alone, before DreadRefinement" : "the drawing STM draws, after DreadRefinement where the build has it")}.\n");
		foreach (var note in notes)
		{
			text.Append('\n').Append(note).Append('\n');
		}

		foreach (var source in Sources(rows))
		{
			var of = rows.Where(r => r.Source == source).ToList();
			text.Append($"\n## {Title(source)}\n\n");
			Table(text, of, (inClass, measure) => Write(measure.Of(inClass), measure.Unit));
			text.Append("\nDrawn layouts with each fault of the gate, and the faults in all of them.\n\n");
			Faults(text, of, with => $"{with.Count} ({Sum(with):0})");
		}

		text.Append('\n').Append(Legend);
		return text.ToString();
	}

	/// <summary>
	/// The difference of two runs: each measure of <paramref name="before"/> and of <paramref name="after"/> and their
	/// difference, on the layouts both drew with dread. The counts are of all layouts of each.
	/// </summary>
	public static string Difference(IReadOnlyList<DreadRow> before, string beforeLabel, IReadOnlyList<DreadRow> after, string afterLabel)
	{
		var text = new StringBuilder();
		text.Append($"# layout: dread, {beforeLabel} against {afterLabel}\n\n");
		text.Append($"Each cell is {beforeLabel} → {afterLabel} (difference). The measures are of the layouts both drew with dread, ");
		text.Append("by the size class of the graph in the second.\n");
		var drawnBefore = before.Where(r => r.Outcome == DreadRow.Drawn).ToDictionary(r => (r.Source, r.Case));
		foreach (var source in Sources(after).Union(Sources(before)))
		{
			var a = before.Where(r => r.Source == source).ToList();
			var b = after.Where(r => r.Source == source).ToList();
			var both = b.Where(r => r.Outcome == DreadRow.Drawn && drawnBefore.ContainsKey((r.Source, r.Case))).Select(r => r.Case).ToHashSet(StringComparer.Ordinal);
			text.Append($"\n## {Title(source)}\n\n");
			text.Append($"| Measure |{string.Concat(Classes.Select(c => $" {c.Name} |"))}\n|---|{string.Concat(Classes.Select(_ => "---|"))}\n");
			foreach (var measure in Counts)
			{
				Row(text, measure, c => (measure.Of(In(a, c, b)), measure.Of(InClass(b, c))));
			}

			foreach (var measure in Measures)
			{
				Row(text, measure, c => (measure.Of(Paired(a, b, both, c, false)), measure.Of(Paired(a, b, both, c, true))));
			}

			text.Append("\nLayouts with each fault, of those both drew, and the faults in all of them.\n\n");
			text.Append($"| Fault |{string.Concat(Classes.Select(c => $" {c.Name} |"))}\n|---|{string.Concat(Classes.Select(_ => "---|"))}\n");
			foreach (var fault in DreadRow.HardFaults.Concat(DreadRow.SoftFaults))
			{
				var kind = DreadRow.HardFaults.Contains(fault) ? "hard" : "soft";
				text.Append($"| {Words(fault)} ({kind}) |");
				foreach (var c in Classes)
				{
					var x = Paired(a, b, both, c, false).Where(r => r[fault] > 0).ToList();
					var y = Paired(a, b, both, c, true).Where(r => r[fault] > 0).ToList();
					text.Append($" {x.Count} → {y.Count} ({Signed(y.Count - x.Count, "0")}), faults {x.Sum(r => r[fault]):0} → {y.Sum(r => r[fault]):0} |");
				}

				text.Append('\n');
			}

			var lost = b.Where(r => both.Contains(r.Case) && !r.Passes && drawnBefore[(r.Source, r.Case)].Passes).Select(r => r.Case).ToList();
			var won = b.Where(r => both.Contains(r.Case) && r.Passes && !drawnBefore[(r.Source, r.Case)].Passes).Select(r => r.Case).ToList();
			text.Append($"\nPass the gate in {beforeLabel} and not in {afterLabel}: {List(lost)}\n");
			text.Append($"\nPass the gate in {afterLabel} and not in {beforeLabel}: {List(won)}\n");
		}

		text.Append('\n').Append(Legend);
		return text.ToString();
	}

	private const string Legend =
		"A share is of the drawn layouts, edges, labelled edges or sibling pairs of the class. A crossing per pair is a pair of segments of two "
		+ "edges that cross, and a crossing as drawn a point where segments cross, however many. A bend per pair is a turn of one trace, and a "
		+ "bend as drawn a point where traces turn, however many. The line drawn counts a stretch several traces share once. A label touches "
		+ "something when it overlaps a node, another edge's trace or another label. The leaf that goes is the last-declared node with one edge, "
		+ "and a node moves when it moves more than half a pixel against the first-declared node. A hard fault is one no list of "
		+ "DreadCorpusTests may hold, and a trace through a frame counts only where some order of the ranks keeps every frame clear. The time "
		+ "is of one layout, on the machine that ran it.\n";

	private static IEnumerable<string> Sources(IEnumerable<DreadRow> rows) =>
		new[] { DreadMeasure.Corpus, DreadMeasure.DataSet }.Where(s => rows.Any(r => r.Source == s));

	private static string Title(string source) => source == DreadMeasure.Corpus
		? "Corpus: the flowchart, state, class, ER and requirement cases"
		: $"Data set: real flowcharts, at most {DreadMeasure.PerRepository} of one repository";

	private static void Table(StringBuilder text, List<DreadRow> rows, Func<IReadOnlyList<DreadRow>, Measure, string> cell)
	{
		text.Append($"| Measure |{string.Concat(Classes.Select(c => $" {c.Name} |"))} all |\n|---|{string.Concat(Classes.Select(_ => "---|"))}---|\n");
		foreach (var measure in Counts)
		{
			text.Append($"| {measure.Name} |{string.Concat(Classes.Select(c => $" {cell(InClass(rows, c), measure)} |"))} {cell(rows, measure)} |\n");
		}

		var drawn = rows.Where(r => r.Outcome == DreadRow.Drawn).ToList();
		foreach (var measure in Measures)
		{
			text.Append($"| {measure.Name} |{string.Concat(Classes.Select(c => $" {cell(InClass(drawn, c), measure)} |"))} {cell(drawn, measure)} |\n");
		}
	}

	private static void Faults(StringBuilder text, List<DreadRow> rows, Func<List<(DreadRow Row, double Count)>, string> cell)
	{
		var drawn = rows.Where(r => r.Outcome == DreadRow.Drawn).ToList();
		text.Append($"| Fault |{string.Concat(Classes.Select(c => $" {c.Name} |"))} all |\n|---|{string.Concat(Classes.Select(_ => "---|"))}---|\n");
		foreach (var fault in DreadRow.HardFaults.Concat(DreadRow.SoftFaults))
		{
			var kind = DreadRow.HardFaults.Contains(fault) ? "hard" : "soft";
			List<(DreadRow, double)> With(IEnumerable<DreadRow> of) => [.. of.Where(r => r[fault] > 0).Select(r => (r, r[fault]))];
			text.Append($"| {Words(fault)} ({kind}) |{string.Concat(Classes.Select(c => $" {cell(With(InClass(drawn, c)))} |"))} {cell(With(drawn))} |\n");
		}
	}

	private static double Sum(List<(DreadRow Row, double Count)> rows) => rows.Sum(r => r.Count);

	private static void Row(StringBuilder text, Measure measure, Func<(string Name, int Least, int Most), (double? Before, double? After)> values)
	{
		text.Append($"| {measure.Name} |");
		foreach (var c in Classes)
		{
			var (x, y) = values(c);
			var difference = x is { } p && y is { } q ? $" ({Signed(Scale(q - p, measure.Unit), Format(measure.Unit))})" : "";
			text.Append($" {Write(x, measure.Unit)} → {Write(y, measure.Unit)}{difference} |");
		}

		text.Append('\n');
	}

	/// <summary>The rows of <paramref name="rows"/> whose case <paramref name="after"/> puts in class <paramref name="c"/>, or that it lacks and that fall in it themselves.</summary>
	private static List<DreadRow> In(List<DreadRow> rows, (string Name, int Least, int Most) c, List<DreadRow> after)
	{
		var classOf = after.GroupBy(r => r.Case).ToDictionary(g => g.Key, g => g.First().Nodes, StringComparer.Ordinal);
		return [.. rows.Where(r => Within(classOf.TryGetValue(r.Case, out var nodes) ? nodes : r.Nodes, c))];
	}

	/// <summary>The drawn rows of <paramref name="both"/> in class <paramref name="c"/> by the second run, from the second run or the first.</summary>
	private static List<DreadRow> Paired(List<DreadRow> before, List<DreadRow> after, HashSet<string> both, (string Name, int Least, int Most) c, bool second)
	{
		var inClass = after.Where(r => both.Contains(r.Case) && r.Outcome == DreadRow.Drawn && Within(r.Nodes, c)).Select(r => r.Case).ToHashSet(StringComparer.Ordinal);
		return [.. (second ? after : before).Where(r => r.Outcome == DreadRow.Drawn && inClass.Contains(r.Case))];
	}

	private static List<DreadRow> InClass(IEnumerable<DreadRow> rows, (string Name, int Least, int Most) c) => [.. rows.Where(r => Within(r.Nodes, c))];

	private static bool Within(int nodes, (string Name, int Least, int Most) c) => nodes >= c.Least && nodes <= c.Most;

	private static double? Part(int part, int whole) => whole == 0 ? null : (double)part / whole;

	private static double? Ratio(IReadOnlyList<DreadRow> rows, string part, string whole)
	{
		var w = rows.Sum(r => r[whole]);
		return w == 0 ? null : rows.Sum(r => r[part]) / w;
	}

	private static double? Average(IReadOnlyList<DreadRow> rows, string column)
	{
		var with = rows.Where(r => r.Values.ContainsKey(column)).ToList();
		return with.Count == 0 ? null : with.Average(r => r[column]);
	}

	private static double? Per(DreadRow row, string part, string whole)
	{
		var w = row[whole];
		var p = part == "Area" ? row[nameof(DreadScore.Width)] * row[nameof(DreadScore.Height)] : row[part];
		return w == 0 ? null : p / w;
	}

	private static double? Median(IReadOnlyList<DreadRow> rows, Func<DreadRow, double?> of) => Percentile(rows, of, 0.5);

	/// <summary>The value at <paramref name="at"/> of the sorted values, the nearest rank's, or null when there are none.</summary>
	private static double? Percentile(IReadOnlyList<DreadRow> rows, Func<DreadRow, double?> of, double at)
	{
		var values = rows.Select(of).Where(v => v is not null).Select(v => v!.Value).Order().ToList();
		var rank = Math.Clamp((int)Math.Ceiling(at * values.Count), 1, Math.Max(1, values.Count));
		return values.Count == 0 ? null : values[rank - 1];
	}

	private static double Scale(double value, string unit) => unit == Share ? 100 * value : value;

	private static string Format(string unit) => unit switch
	{
		Count => "0",
		Share => "0.0",
		Px => "0",
		Ms => "0.00",
		_ => "0.00",
	};

	internal static string Write(double? value, string unit) => value switch
	{
		null => "-",
		{ } v when unit == Share => (100 * v).ToString("0.0", CultureInfo.InvariantCulture) + "%",
		{ } v => v.ToString(Format(unit), CultureInfo.InvariantCulture) + (unit == Ms ? " ms" : ""),
	};

	/// <summary>The value with its sign, and a value that rounds to zero as zero, without a sign.</summary>
	internal static string Signed(double value, string format)
	{
		var text = Math.Abs(value).ToString(format, CultureInfo.InvariantCulture);
		return text.Any(c => c is >= '1' and <= '9') ? (value > 0 ? "+" : "-") + text : text;
	}

	private static string List(List<string> cases) => cases.Count switch
	{
		0 => "none.",
		<= 40 => string.Join(", ", cases) + ".",
		_ => string.Join(", ", cases.Take(40)) + $", and {cases.Count - 40} more.",
	};

	/// <summary>A gate's fault name as words, such as "traces through nodes".</summary>
	internal static string Words(string name)
	{
		var text = new StringBuilder();
		foreach (var c in name)
		{
			if (char.IsUpper(c) && text.Length > 0)
			{
				text.Append(' ');
			}

			text.Append(char.ToLowerInvariant(c));
		}

		return text.ToString();
	}
}
