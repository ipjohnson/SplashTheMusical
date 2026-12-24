using System.Globalization;

namespace SplashTheMusical.Benchmarks;

/// <summary>STM's time and bytes against a reference on one row, measured in alternating rounds of one process.</summary>
/// <param name="Key">The key of the row, as <see cref="ResultRow.Key"/>.</param>
/// <param name="Rounds">The measured rounds.</param>
/// <param name="StmNanoseconds">The median over the rounds of STM's time per call.</param>
/// <param name="MermaiderNanoseconds">
/// The median over the rounds of the reference's time per call: Mermaider's, or STM's <c>render</c> for a
/// <c>render-attributes</c> row.
/// </param>
/// <param name="Ratio">The median over the rounds of STM's time divided by the reference's in the same round.</param>
/// <param name="StmBytes">The bytes one call of STM allocates, exactly.</param>
/// <param name="MermaiderBytes">The bytes one call of the reference allocates, exactly.</param>
public sealed record PairedRow(string Key, int Rounds, double StmNanoseconds, double MermaiderNanoseconds, double Ratio, long StmBytes, long MermaiderBytes);

/// <summary>Measures STM and the reference on the cases, stages and jobs of the rows it is given, in alternating rounds of one process.</summary>
public delegate IReadOnlyList<PairedRow> Pair(IReadOnlyList<ResultRow> rows);

/// <summary>A row of <see cref="Budget.ListPath"/>, over the budget and held to its limit until it comes under.</summary>
/// <param name="Key">The row's key, as <see cref="ResultRow.Key"/>.</param>
/// <param name="Kind"><c>time</c>, whose limit is the median ratio to Mermaider's time, or <c>bytes</c>, whose limit is STM's bytes.</param>
/// <param name="Issue">The issue that tracks the row, such as <c>#158</c>.</param>
public sealed record ListedRow(string Key, string Kind, double Limit, string Issue, string Why);

/// <summary>
/// A line of <see cref="Budget.OwnPath"/>, held to a budget of STM's own: STM's render of a case Mermaider draws unlike
/// STM, or STM's render with <c>layout: dread</c>, the stage <see cref="Budget.DreadStage"/>, of a flowchart.
/// </summary>
/// <param name="Key">The key of the row, as <see cref="ResultRow.Key"/>.</param>
/// <param name="Kind">
/// <c>time</c>, whose limit is the median ratio to STM's render of the same source in the classic look, or with the
/// default layout for a <see cref="Budget.DreadStage"/> row, <c>bytes</c>, whose limit is the bytes one call of STM
/// allocates, exactly, or <c>open</c>, a row not held yet, which has no limit.
/// </param>
/// <param name="Issue">The issue of an <c>open</c> line, such as <c>#623</c>, and null for the other kinds.</param>
public sealed record OwnRow(string Key, string Kind, double Limit, string Why, string? Issue = null);

/// <summary>The committed budget of STM's own and the cases it must cover.</summary>
/// <param name="Lines">The lines of <see cref="Budget.OwnPath"/>.</param>
/// <param name="Unlike">
/// Every benchmark case that Mermaider draws unlike STM, with the reason <see cref="MermaiderDrawing.Unlike"/> gives, of
/// any type: the budget needs no Mermaider row and no row of STM's result file. Each needs a <c>time</c> and a
/// <c>bytes</c> line per job, or an <c>open</c> line, and no other case may have one.
/// </param>
public sealed record OwnBudget(IReadOnlyList<OwnRow> Lines, IReadOnlyDictionary<string, string> Unlike)
{
	/// <summary>
	/// Every benchmark case whose render with <c>layout: dread</c>, the stage <see cref="Budget.DreadStage"/>, the budget
	/// holds: the cases of the types of <see cref="DreadRender.Types"/>. Each needs a <c>time</c> and a <c>bytes</c> line of
	/// that stage per job, or an <c>open</c> line, and no other case may have one.
	/// </summary>
	public IReadOnlyList<string> Dread { get; init; } = [];

	/// <summary>
	/// Every benchmark case of a type of STM's own, <see cref="StmBenchmarks.Own"/>, whose render the budget holds as the
	/// stage <see cref="Budget.OwnTypeStage"/>. Each needs a <c>time</c> and a <c>bytes</c> line of that stage per job, or
	/// an <c>open</c> line, and no other case may have one.
	/// </summary>
	public IReadOnlyList<string> OwnTypes { get; init; } = [];

	/// <summary>No lines and no case that needs one.</summary>
	public static OwnBudget None { get; } = new([], new Dictionary<string, string>());
}

/// <summary>
/// Holds STM's numbers to the Mermaider baseline. Section 6 of the parity plan sets the budget: no slower and no more
/// allocation than Mermaider on the same case, job and stage. A row of <see cref="ListPath"/> is held to its limit
/// instead. The attribute output's <c>render-attributes</c> is held to STM's own <c>render</c>: no more bytes, and at
/// most <see cref="AttributeTimeFactor"/> of its time. The <c>render</c> of a case Mermaider draws unlike STM, which has
/// no Mermaider row, is held to its lines of <see cref="OwnPath"/>, and so is the render of a flowchart with
/// <c>layout: dread</c>, <see cref="DreadStage"/>, against STM's render with the default layout. Only a row over its line fails. A row under its line
/// prints the line to set and passes, because the exact numbers come from main's runner, and CI's
/// <c>own-budget-record</c> job commits the bytes lines of <see cref="OwnPath"/> to main.
/// </summary>
public static class Budget
{
	/// <summary>The committed budget of STM's own, relative to the repository root.</summary>
	public const string OwnPath = "docs/benchmarks/own-budget.txt";

	/// <summary>
	/// The paired program's stage that times STM's <c>render</c> of a case against STM's render of the same source in the
	/// classic look, its <c>ClassicLook.Stage</c>.
	/// </summary>
	public const string OwnStage = "render-classic";

	/// <summary>
	/// The stage of STM's render with <c>layout: dread</c>, in the benchmarks, the paired program and the lines of
	/// <see cref="OwnPath"/>. The paired program times it against STM's render of the same source with the default layout.
	/// </summary>
	public const string DreadStage = DreadRender.Stage;

	/// <summary>Why a <see cref="DreadStage"/> row is held to lines of <see cref="OwnPath"/>.</summary>
	private const string DreadReason = "layout: dread";

	/// <summary>
	/// The stage of the lines of <see cref="OwnPath"/> and of the paired program that hold STM's render of a case of a type
	/// of STM's own, such as a mockup. Mermaider draws no such type, so the paired program times the render against
	/// Mermaider's render of <see cref="OwnTypeReference"/>, a fixed amount of work that no change to STM moves, which the
	/// row's time line is a ratio to.
	/// </summary>
	public const string OwnTypeStage = "render-own";

	/// <summary>The benchmark case whose render by Mermaider is the reference of an <see cref="OwnTypeStage"/> row.</summary>
	public const string OwnTypeReference = "flowchart-large";

	/// <summary>Why an <see cref="OwnTypeStage"/> row is held to lines of <see cref="OwnPath"/>.</summary>
	private const string OwnTypeReason = "a type of STM's own, which Mermaider does not draw";

	/// <summary>The kinds of line each job's row of <see cref="OwnBudget"/> needs, unless it has an <see cref="OpenKind"/> line.</summary>
	private static readonly string[] OwnKinds = ["bytes", "time"];

	/// <summary>The kind of line of <see cref="OwnPath"/> for a row that is not held yet: measured and printed, and never failed.</summary>
	public const string OpenKind = "open";

	/// <summary>The stages held to Mermaider's rows. Mermaider's <c>render</c> row is the budget of STM's <c>render</c>, which also parses.</summary>
	public static readonly IReadOnlySet<string> Stages = new HashSet<string>(StringComparer.Ordinal) { "parse", "render" };

	/// <summary>The stage of the attribute output, held to STM's <c>render</c> of the same case and job.</summary>
	public const string AttributeStage = "render-attributes";

	/// <summary>The committed list of rows over the budget, relative to the repository root.</summary>
	public const string ListPath = "docs/benchmarks/over-budget.txt";

	/// <summary>
	/// The spread of a paired ratio between runs on one runner. A listed row fails when its ratio is more than this
	/// fraction over its limit, and is under the budget, so that its line can go, when its ratio is more than this
	/// fraction under 1. A row within the spread of either is decided by neither, so it cannot flip on an unrelated change.
	/// An unlisted row fails at a ratio over 1, so a row the runner puts under 1 but closer to 1 than to
	/// 1 / (1 + Noise) is listed as well, at its ratio, and its margin is then the wider one.
	/// </summary>
	public const double Noise = 0.10;

	/// <summary>
	/// The most a <c>render-attributes</c> row may take, as a multiple of STM's <c>render</c> of the same case and job.
	/// The attribute output matches every element against the stylesheet's rules, places markers and moves each text to
	/// its baseline, which the stylesheet output leaves to the viewer. The paired measurement put the 78 rows at 1.2 to
	/// 4.8 times their render, median 2.0, with class-medium's the slowest. Writing the stylesheet's id once and keeping
	/// the look definitions made the stylesheet output of class-medium a third faster and left its attribute output's time
	/// as it was, which put it at 7.4 times its render; the factor is that and a quarter for the spread.
	/// </summary>
	public const double AttributeTimeFactor = 9.25;

	/// <summary>
	/// Writes one line per held row that is over its budget, per Mermaider row of a measured type that STM's results
	/// lack, and per listed row that is not held, and fails on each. A row under its line, a listed row under the budget
	/// or a line of <see cref="OwnPath"/> under its limit, writes the line to set and does not fail.
	/// </summary>
	/// <param name="stmPath">
	/// STM's result file. When null, <paramref name="pair"/> measures every held row, and nothing is read from a file of
	/// STM's.
	/// </param>
	/// <param name="cases">The benchmark cases of the measured types, whose <c>render-attributes</c> rows are held.</param>
	/// <param name="pair">
	/// When given, the time and bytes of every held row are judged by it instead of by the files. A row fails when the
	/// median ratio of STM's time to Mermaider's is over 1, or when STM's call allocates a byte more than Mermaider's.
	/// Without it only the files' bytes are judged. The files' rows come from separate processes minutes apart, and on a
	/// shared runner one process can run 30% slower than another for its whole run, so their ratio of times swings past
	/// 1 on rows that are not slower.
	/// </param>
	/// <returns>0 when every held row is within its budget, and 1 otherwise.</returns>
	/// <param name="jobs">The jobs whose rows are held, or null for every job of the baseline.</param>
	/// <param name="own">
	/// The budget of STM's own. A baseline <c>render</c> row of a case of its <see cref="OwnBudget.Unlike"/> is not held.
	/// The render of such a case is held to its lines by <paramref name="pair"/>, and fails without a <c>time</c> and a
	/// <c>bytes</c> line for each job. One with an <see cref="OpenKind"/> line for the job is measured and printed, and
	/// is not held. A line of another case or job fails too.
	/// </param>
	/// <param name="measures">
	/// Whether a <c>case/stage</c> parameter is measured, as <see cref="BenchmarkSet.Measures(string)"/> decides, or null
	/// for every parameter. A row it leaves out is not held, and its lines are left alone. A missing line of an own row
	/// fails whatever it says.
	/// </param>
	public static int Run(string baselinePath, string? stmPath, IReadOnlySet<string> types, IReadOnlyList<string> cases, IReadOnlyList<ListedRow> list, TextWriter output, Pair? pair = null, IReadOnlyCollection<string>? jobs = null, OwnBudget? own = null, Func<string, bool>? measures = null)
	{
		if (stmPath is null && pair is null)
		{
			throw new ArgumentException("Without STM's result file the rows must be measured.", nameof(pair));
		}

		own ??= OwnBudget.None;
		measures ??= _ => true;
		var stm = stmPath is null ? null : ResultFile.Read(stmPath).ToDictionary(r => r.Key, StringComparer.Ordinal);
		var baseline = ResultFile.Read(baselinePath).Where(b => types.Contains(TypeOf(b.Case))).ToList();
		var all = baseline
			.Where(b => Stages.Contains(b.Stage) && !(b.Stage == "render" && own.Unlike.ContainsKey(b.Case)))
			.ToList();
		var budgets = all.Where(b => (jobs is null || jobs.Contains(b.Job)) && measures(b.Case + "/" + b.Stage)).ToList();
		var listed = list.ToDictionary(l => (l.Key, l.Kind));
		var failures = 0;
		foreach (var entry in list.Where(l => !all.Any(b => b.Key == l.Key)))
		{
			output.WriteLine($"{entry.Key}: listed in {ListPath}, but the budget holds no such row. Remove its line.");
			failures++;
		}

		var heldJobs = baseline.Select(b => b.Job).Where(j => jobs is null || jobs.Contains(j)).Distinct().Order(StringComparer.Ordinal).ToList();
		var ownLines = own.Lines.ToDictionary(l => (l.Key, l.Kind));
		var allJobs = baseline.Select(b => b.Job).ToHashSet(StringComparer.Ordinal);
		var targets = Targets(own).ToList();
		foreach (var line in own.Lines)
		{
			var cells = line.Key.Split(' ');
			if (allJobs.Contains(cells[0]) && targets.Any(t => t.Id == cells[1] && t.Stage == cells[2]))
			{
				continue;
			}

			var article = line.Kind == OpenKind ? "an" : "a";
			output.WriteLine(cells[2] == DreadStage
				? $"{line.Key}: has {article} {line.Kind} line in {OwnPath}, but it is not the render with layout: dread of a benchmark case of {string.Join(", ", DreadRender.Types.Order(StringComparer.Ordinal))}. Remove its line."
				: cells[2] == OwnTypeStage
				? $"{line.Key}: has {article} {line.Kind} line in {OwnPath}, but it is not the render of a benchmark case of a type of STM's own. Remove its line."
				: $"{line.Key}: has {article} {line.Kind} line in {OwnPath}, but it is not the render of a benchmark case Mermaider draws unlike STM, so Mermaider's row holds it. Remove its line.");
			failures++;
		}

		var ownHeld = new List<(ResultRow Row, string Reason, OwnRow Bytes, OwnRow Time)>();
		var ownOpen = new List<(ResultRow Row, OwnRow Open)>();
		foreach (var job in heldJobs)
		{
			foreach (var (id, stage, reason) in targets)
			{
				var key = new ResultRow(job, id, stage, 0, 0, 0);
				if (ownLines.TryGetValue((key.Key, OpenKind), out var open))
				{
					if (measures(id + "/" + stage))
					{
						ownOpen.Add((key, open));
					}

					continue;
				}

				var missing = OwnKinds.Where(kind => !ownLines.ContainsKey((key.Key, kind))).ToList();
				foreach (var kind in missing)
				{
					output.WriteLine(stage == DreadStage
						? $"{key.Key}: the render with layout: dread is held to its own lines, and {OwnPath} has no {kind} line for it. Add one with the measured value."
						: stage == OwnTypeStage
						? $"{key.Key}: the render of {reason}, is held to its own lines, and {OwnPath} has no {kind} line for it. Add one with the measured value."
						: $"{key.Key}: Mermaider draws it unlike STM ({reason}), and {OwnPath} has no {kind} line for it. Add one with the measured value.");
					failures++;
				}

				if (missing.Count == 0 && measures(id + "/" + stage))
				{
					ownHeld.Add((key, reason, ownLines[(key.Key, "bytes")], ownLines[(key.Key, "time")]));
				}
			}
		}

		var held = new List<(ResultRow Budget, ResultRow Actual)>();
		foreach (var budget in budgets)
		{
			if (stm is null)
			{
				held.Add((budget, budget with { Nanoseconds = 0, Bytes = 0 }));
			}
			else if (stm.TryGetValue(budget.Key, out var actual))
			{
				held.Add((budget, actual));
			}
			else
			{
				output.WriteLine($"{budget.Key}: missing from {stmPath}");
				failures++;
			}
		}

		var attributes = new List<(ResultRow Attributes, ResultRow Render)>();
		foreach (var job in heldJobs)
		{
			foreach (var id in cases.Where(id => measures(id + "/" + AttributeStage)))
			{
				var key = new ResultRow(job, id, AttributeStage, 0, 0, 0);
				if (stm is null)
				{
					attributes.Add((key, key with { Stage = "render" }));
				}
				else if (stm.TryGetValue(key.Key, out var row) && stm.TryGetValue((key with { Stage = "render" }).Key, out var render))
				{
					attributes.Add((row, render));
				}
				else
				{
					output.WriteLine($"{key.Key}: missing from {stmPath}, or its render row is");
					failures++;
				}
			}
		}

		if (pair is null)
		{
			// The files' times come from separate processes, whose ratio judges nothing: one run's files put JIT
			// c4-medium's render at 1.86 of Mermaider's and the run before at 0.57, where the paired measurement gives 0.58.
			foreach (var (budget, actual) in held)
			{
				output.WriteLine(string.Create(CultureInfo.InvariantCulture,
					$"{actual.Key}: time judged by the paired measurement alone, {actual.Nanoseconds:F1} ns to Mermaider's {budget.Nanoseconds:F1} ns in the files"));
				failures += Bytes(actual.Key, actual.Bytes, budget.Bytes, listed, output);
			}

			foreach (var (row, render) in attributes)
			{
				failures += Attributes(row.Key, null, row.Bytes, render.Bytes, output,
					string.Create(CultureInfo.InvariantCulture, $"{row.Nanoseconds:F1} ns to render's {render.Nanoseconds:F1} ns in the file"));
			}

			// A line's bytes are one call's, exactly, which the paired program counts and BenchmarkDotNet's mean does not.
			foreach (var (row, reason, bytes, time) in ownHeld)
			{
				output.WriteLine(string.Create(CultureInfo.InvariantCulture,
					$"{row.Key}: {reason}, so judged by the paired measurement alone against its lines of {OwnPath}, {bytes.Limit} B and {time.Limit:F3} of {ReferenceName(row.Stage)}'s time"));
			}

			foreach (var (row, open) in ownOpen)
			{
				output.WriteLine($"{row.Key}: open under {open.Issue} in {OwnPath}, so not held");
			}
		}
		else
		{
			var rows = held.Select(h => h.Actual)
				.Concat(attributes.Select(a => a.Attributes))
				.Concat(ownHeld.Select(o => o.Row with { Stage = PairedStage(o.Row.Stage) }))
				.Concat(ownOpen.Select(o => o.Row with { Stage = PairedStage(o.Row.Stage) }))
				.ToList();
			var ownByKey = ownHeld.ToDictionary(o => (o.Row with { Stage = PairedStage(o.Row.Stage) }).Key, StringComparer.Ordinal);
			var openByKey = ownOpen.ToDictionary(o => (o.Row with { Stage = PairedStage(o.Row.Stage) }).Key, StringComparer.Ordinal);
			output.WriteLine($"Timing {rows.Count} rows in alternating rounds.");
			var measured = pair(rows).ToDictionary(r => r.Key, StringComparer.Ordinal);
			foreach (var row in rows)
			{
				var key = ownByKey.TryGetValue(row.Key, out var ownRow) ? ownRow.Row.Key
					: openByKey.TryGetValue(row.Key, out var openRow) ? openRow.Row.Key
					: row.Key;
				if (!measured.TryGetValue(row.Key, out var result))
				{
					output.WriteLine($"{key}: the paired measurement gave no row");
					failures++;
					continue;
				}

				var detail = string.Create(CultureInfo.InvariantCulture,
					$"the median of {result.Rounds} rounds ({result.StmNanoseconds:F1} ns to {result.MermaiderNanoseconds:F1} ns)");
				if (row.Stage == AttributeStage)
				{
					failures += Attributes(row.Key, result.Ratio, result.StmBytes, result.MermaiderBytes, output, detail);
				}
				else if (openByKey.TryGetValue(row.Key, out var opened))
				{
					var reference = Reference(opened.Row.Stage);
					output.WriteLine(string.Create(CultureInfo.InvariantCulture,
						$"{key}: open under {opened.Open.Issue} in {OwnPath}, so not held: allocation {result.StmBytes} B to {result.MermaiderBytes} B {reference}, {result.Ratio:F3} {RatioOf(opened.Row.Stage)}, {detail}"));
				}
				else if (ownByKey.ContainsKey(row.Key))
				{
					var reference = Reference(ownRow.Row.Stage);
					failures += OwnTime(key, result.Ratio, ownRow.Time, RatioOf(ownRow.Row.Stage), output, detail);
					failures += OwnBytes(key, result.StmBytes, result.MermaiderBytes, ownRow.Bytes, reference, output);
				}
				else
				{
					failures += Time(row.Key, result.Ratio, listed, output, detail);
					failures += Bytes(row.Key, result.StmBytes, result.MermaiderBytes, listed, output);
				}
			}
		}

		output.WriteLine(failures == 0
			? $"{held.Count + attributes.Count + ownHeld.Count} rows within the budget of {baselinePath} and {OwnPath}"
			: $"{failures} rows over the budget of {baselinePath} and {OwnPath}");
		return failures == 0 ? 0 : 1;
	}

	/// <summary>The rows <see cref="OwnPath"/> may hold: the case, the stage of its lines and why the row has lines of its own.</summary>
	private static IEnumerable<(string Id, string Stage, string Reason)> Targets(OwnBudget own) =>
		own.Unlike.Keys.Order(StringComparer.Ordinal).Select(id => (id, "render", own.Unlike[id]))
			.Concat(own.Dread.Order(StringComparer.Ordinal).Select(id => (id, DreadStage, DreadReason)))
			.Concat(own.OwnTypes.Order(StringComparer.Ordinal).Select(id => (id, OwnTypeStage, OwnTypeReason)));

	/// <summary>The paired program's stage that measures a row with lines of <see cref="OwnPath"/> of <paramref name="stage"/>.</summary>
	public static string PairedStage(string stage) => stage is DreadStage or OwnTypeStage ? stage : OwnStage;

	/// <summary>The reference a row of <paramref name="stage"/> is measured against, after the words "STM's render".</summary>
	private static string Reference(string stage) => stage switch
	{
		DreadStage => "with the default layout",
		OwnTypeStage => $"of Mermaider's render of {OwnTypeReference}",
		_ => "in the classic look",
	};

	private static string ReferenceName(string stage) => stage switch
	{
		DreadStage => "the default layout",
		OwnTypeStage => $"Mermaider's render of {OwnTypeReference}",
		_ => "the classic look",
	};

	/// <summary>What a row's ratio is of, after the ratio.</summary>
	private static string RatioOf(string stage) => stage == OwnTypeStage ? Reference(stage) : "of STM's render " + Reference(stage);

	private static int OwnTime(string key, double ratio, OwnRow line, string ratioOf, TextWriter output, string detail)
	{
		var of = string.Create(CultureInfo.InvariantCulture, $"{ratio:F3} {ratioOf}, {detail}");
		if (ratio > line.Limit * (1 + Noise))
		{
			output.WriteLine(string.Create(CultureInfo.InvariantCulture,
				$"{key}: time is over its line's ratio {line.Limit:F3} in {OwnPath} and the noise of {Noise:0%}, {of}"));
			return 1;
		}

		if (ratio * (1 + Noise) < line.Limit)
		{
			output.WriteLine(string.Create(CultureInfo.InvariantCulture,
				$"{key}: time is under its line's ratio {line.Limit:F3} in {OwnPath} by more than the noise, {of}, so the line to set is {ratio:F3}"));
			return 0;
		}

		output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{key}: within its line's ratio {line.Limit:F3} in {OwnPath}, {of}"));
		return 0;
	}

	private static int OwnBytes(string key, long bytes, long referenceBytes, OwnRow line, string reference, TextWriter output)
	{
		var limit = (long)line.Limit;
		if (bytes > limit)
		{
			output.WriteLine($"{key}: allocation {bytes} B is over its line's {limit} B in {OwnPath}");
			return 1;
		}

		if (bytes < limit)
		{
			output.WriteLine($"{key}: allocation {bytes} B is under its line's {limit} B in {OwnPath}, to {referenceBytes} B {reference}, so the line to set is {bytes}. CI commits it to main after the merge.");
			return 0;
		}

		output.WriteLine($"{key}: allocation {bytes} B, its line's {limit} B in {OwnPath}, to {referenceBytes} B {reference}");
		return 0;
	}

	private static int Time(string key, double ratio, Dictionary<(string, string), ListedRow> listed, TextWriter output, string detail)
	{
		var of = string.Create(CultureInfo.InvariantCulture, $"{ratio:F3} of it, {detail}");
		if (!listed.TryGetValue((key, "time"), out var entry))
		{
			var over = ratio > 1;
			output.WriteLine($"{key}: {(over ? "time is over Mermaider's" : "within Mermaider's time")}, {of}");
			return over ? 1 : 0;
		}

		if (ratio > entry.Limit * (1 + Noise))
		{
			output.WriteLine(string.Create(CultureInfo.InvariantCulture,
				$"{key}: time is over its listed ratio {entry.Limit:F3} and the noise of {Noise:0%}, {of}"));
			return 1;
		}

		if (ratio * (1 + Noise) < 1)
		{
			output.WriteLine($"{key}: within Mermaider's time by more than the noise, {of}, so remove its time row from {ListPath} and say so on {entry.Issue}");
			return 0;
		}

		output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{key}: within its listed ratio {entry.Limit:F3} for {entry.Issue}, {of}"));
		return 0;
	}

	private static int Bytes(string key, long bytes, long budget, Dictionary<(string, string), ListedRow> listed, TextWriter output)
	{
		var over = bytes > budget;
		if (!listed.TryGetValue((key, "bytes"), out var entry))
		{
			if (over)
			{
				output.WriteLine($"{key}: allocation {bytes} B is over Mermaider's {budget} B");
			}

			return over ? 1 : 0;
		}

		if (!over)
		{
			output.WriteLine($"{key}: allocation {bytes} B is within Mermaider's {budget} B, so remove its bytes row from {ListPath} and say so on {entry.Issue}");
			return 0;
		}

		if (bytes > entry.Limit)
		{
			output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{key}: allocation {bytes} B is over its listed {entry.Limit} B"));
			return 1;
		}

		output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{key}: allocation {bytes} B, within its listed {entry.Limit} B for {entry.Issue} and over Mermaider's {budget} B"));
		return 0;
	}

	/// <param name="ratio">The paired ratio to render's time, or null when the times come from the file.</param>
	private static int Attributes(string key, double? ratio, long bytes, long renderBytes, TextWriter output, string detail)
	{
		var failures = 0;
		if (ratio is null)
		{
			// Two processes of one run put class-medium's attribute output at 7.2 times its render, where the paired
			// measurement gives 4.8, so the file's times judge nothing here.
			output.WriteLine($"{key}: time judged by the paired measurement alone, {detail}");
		}
		else
		{
			var slow = ratio > AttributeTimeFactor;
			output.WriteLine(string.Create(CultureInfo.InvariantCulture,
				$"{key}: {ratio:F3} of render's time, {(slow ? "over" : "within")} the factor {AttributeTimeFactor:F2}, {detail}"));
			if (slow)
			{
				failures++;
			}
		}

		if (bytes > renderBytes)
		{
			output.WriteLine($"{key}: allocation {bytes} B is over render's {renderBytes} B");
			failures++;
		}

		return failures;
	}

	/// <summary>
	/// The rows of the committed list: lines of tab-separated job, case, stage, <c>time</c> or <c>bytes</c>, the limit,
	/// the issue as <c>#</c> and its number, and why. Lines that start with <c>#</c> are comments.
	/// </summary>
	public static IReadOnlyList<ListedRow> ReadList(IEnumerable<string> lines)
	{
		var list = new List<ListedRow>();
		foreach (var line in lines)
		{
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			var cells = line.Split('\t');
			if (cells.Length != 7
				|| cells[3] is not ("time" or "bytes")
				|| !double.TryParse(cells[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var limit)
				|| cells[5].Length < 2 || cells[5][0] != '#' || cells[5].AsSpan(1).ContainsAnyExceptInRange('0', '9')
				|| cells[6].Trim().Length == 0)
			{
				throw new FormatException($"{ListPath}: expected job, case, stage, time or bytes, the limit, the issue as #<number> and why, tab-separated, in '{line}'");
			}

			list.Add(new ListedRow($"{cells[0]} {cells[1]} {cells[2]}", cells[3], limit, cells[5], cells[6]));
		}

		return list;
	}

	/// <summary>The committed list.</summary>
	public static IReadOnlyList<ListedRow> ReadList() => ReadList(File.ReadLines(Repository.Resolve(ListPath)));

	/// <summary>
	/// The lines of the committed budget of STM's own: tab-separated job, case, the stage <c>render</c> or
	/// <see cref="DreadStage"/>, <c>time</c> or <c>bytes</c>, the limit and why, or job, case, the stage, <c>open</c>, the
	/// issue as <c>#</c> and its number, and why. A bytes
	/// limit is a whole number. A row with an <c>open</c> line has no other line. Lines that start with <c>#</c> are comments.
	/// </summary>
	public static IReadOnlyList<OwnRow> ReadOwn(IEnumerable<string> lines)
	{
		var own = new List<OwnRow>();
		foreach (var line in lines)
		{
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			var cells = line.Split('\t');
			if (cells.Length == 6 && cells[3] == OpenKind)
			{
				if (cells[2] is not ("render" or DreadStage or OwnTypeStage)
					|| cells[4].Length < 2 || cells[4][0] != '#' || cells[4].AsSpan(1).ContainsAnyExceptInRange('0', '9')
					|| cells[5].Trim().Length == 0)
				{
					throw new FormatException($"{OwnPath}: expected job, case, render, {DreadStage} or {OwnTypeStage}, open, the issue as #<number> and why, tab-separated, in '{line}'");
				}

				var openRow = new OwnRow($"{cells[0]} {cells[1]} {cells[2]}", OpenKind, 0, cells[5], cells[4]);
				if (own.Any(o => o.Key == openRow.Key))
				{
					throw new FormatException($"{OwnPath}: {openRow.Key} has an open line and another line");
				}

				own.Add(openRow);
				continue;
			}

			if (cells.Length != 6
				|| cells[2] is not ("render" or DreadStage or OwnTypeStage)
				|| cells[3] is not ("time" or "bytes")
				|| !double.TryParse(cells[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var limit)
				|| !(limit > 0)
				|| (cells[3] == "bytes" && limit != Math.Floor(limit))
				|| cells[5].Trim().Length == 0)
			{
				throw new FormatException($"{OwnPath}: expected job, case, render, {DreadStage} or {OwnTypeStage}, time or bytes, the limit, a whole number of bytes or a ratio over 0, and why, tab-separated, in '{line}'");
			}

			var row = new OwnRow($"{cells[0]} {cells[1]} {cells[2]}", cells[3], limit, cells[5]);
			if (own.Any(o => o.Key == row.Key && o.Kind == row.Kind))
			{
				throw new FormatException($"{OwnPath}: a second {row.Kind} line for {row.Key}");
			}

			if (own.Any(o => o.Key == row.Key && o.Kind == OpenKind))
			{
				throw new FormatException($"{OwnPath}: {row.Key} has an open line and another line");
			}

			own.Add(row);
		}

		return own;
	}

	/// <summary>The committed budget of STM's own.</summary>
	public static IReadOnlyList<OwnRow> ReadOwn() => ReadOwn(File.ReadLines(Repository.Resolve(OwnPath)));

	/// <summary>
	/// The lines of <see cref="OwnPath"/> with the limit of each <c>bytes</c> line of one of <paramref name="jobs"/> set to
	/// the bytes <paramref name="measure"/> counts for its row. Every other line, the comments among them, is kept as it
	/// is. Writes one line per bytes line, with its limit and the bytes counted.
	/// </summary>
	/// <param name="measure">
	/// Counts the bytes of the <see cref="OwnStage"/> and <see cref="DreadStage"/> rows it is given, as
	/// <see cref="PairedRuns.MeasureBytes"/> does.
	/// </param>
	/// <exception cref="FormatException">The lines are not a budget <see cref="ReadOwn(IEnumerable{string})"/> reads.</exception>
	/// <exception cref="InvalidOperationException">The measurement gave no row for a bytes line.</exception>
	public static IReadOnlyList<string> WriteOwnBytes(IReadOnlyList<string> lines, IReadOnlyCollection<string> jobs, Pair measure, TextWriter output)
	{
		var rows = ReadOwn(lines)
			.Where(l => l.Kind == "bytes" && jobs.Contains(l.Key[..l.Key.IndexOf(' ', StringComparison.Ordinal)]))
			.Select(l => l.Key.Split(' '))
			.Select(cells => new ResultRow(cells[0], cells[1], PairedStage(cells[2]), 0, 0, 0))
			.ToList();
		output.WriteLine($"Counting the bytes of {rows.Count} rows of {OwnPath}.");
		var measured = measure(rows).ToDictionary(r => r.Key, StringComparer.Ordinal);
		var written = new List<string>(lines.Count);
		foreach (var line in lines)
		{
			var cells = line.Split('\t');
			if (line.StartsWith('#') || cells.Length != 6 || cells[3] != "bytes" || !jobs.Contains(cells[0]))
			{
				written.Add(line);
				continue;
			}

			var key = $"{cells[0]} {cells[1]} {PairedStage(cells[2])}";
			if (!measured.TryGetValue(key, out var row))
			{
				throw new InvalidOperationException($"{cells[0]} {cells[1]} {cells[2]}: the paired measurement gave no row");
			}

			output.WriteLine($"{cells[0]} {cells[1]} {cells[2]}: bytes line {cells[4]} B, measured {row.StmBytes} B");
			cells[4] = row.StmBytes.ToString(CultureInfo.InvariantCulture);
			written.Add(string.Join('\t', cells));
		}

		return written;
	}

	/// <summary>
	/// The committed budget of STM's own, with the benchmark cases that Mermaider draws unlike STM and the cases whose render
	/// with <c>layout: dread</c> it holds. It reads every case of the set, not only the ones
	/// <see cref="BenchmarkSet.FilterVariable"/> selects, so that a line is judged against the whole set.
	/// </summary>
	public static OwnBudget ReadOwnBudget() => new(
		ReadOwn(),
		BenchmarkSet.Load()
			.Select(c => (c.Id, Reason: MermaiderDrawing.Unlike(c.Source)))
			.Where(c => c.Reason is not null)
			.ToDictionary(c => c.Id, c => c.Reason!, StringComparer.Ordinal))
	{
		Dread = [.. BenchmarkSet.Load().Where(c => DreadRender.Types.Contains(c.Type)).Select(c => c.Id)],
		OwnTypes = [.. StmBenchmarks.Own.Select(c => c.Id)],
	};

	/// <summary>The corpus folder of a case id such as <c>flowchart-small</c>.</summary>
	private static string TypeOf(string id) => id[..id.LastIndexOf('-')];
}
