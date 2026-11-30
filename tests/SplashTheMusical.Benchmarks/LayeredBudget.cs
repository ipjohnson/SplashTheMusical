using System.Globalization;

namespace SplashTheMusical.Benchmarks;

/// <summary>The layered engine against the dagre port on one case, job and scratch, measured in one process.</summary>
/// <param name="Key">The row's key, <c>job case scratch</c>, such as <c>AOT nodes-3 reused</c>.</param>
/// <param name="Rounds">The measured rounds, 0 when only bytes were counted.</param>
/// <param name="Ratio">The median over the rounds of the engine's time divided by the dagre port's in the same round.</param>
/// <param name="EngineBytes">The bytes one layout of the engine allocates.</param>
/// <param name="DagreBytes">The bytes one layout of the dagre port allocates.</param>
public sealed record LayoutPairRow(string Key, int Rounds, double EngineNanoseconds, double DagreNanoseconds, double Ratio, long EngineBytes, long DagreBytes);

/// <summary>Measures the rows, <c>case/scratch</c> parameters of one job.</summary>
public delegate IReadOnlyList<LayoutPairRow> MeasureLayouts(string job, IReadOnlyList<string> parameters, bool bytesOnly);

/// <summary>A row of the committed list of rows over the budget, held to its limit until it comes under.</summary>
/// <param name="Kind"><c>bytes</c>, whose limit is the engine's bytes, or <c>time</c>, whose limit is the median ratio.</param>
public sealed record OverBudget(string Key, string Kind, double Limit, string Why);

/// <summary>
/// Holds the layered engine to the dagre port: on a case both lay out, the engine allocates no more bytes, exactly, and
/// the median ratio of its time to the port's over alternating rounds of one process, as <see cref="Budget"/> judges the
/// parse rows, is at most 1. A row of the committed list is held to its limit instead, and fails once it is within
/// the budget, so that the list says only what is true.
/// </summary>
public static class LayeredBudget
{
	/// <summary>The committed list, relative to the repository root.</summary>
	public const string ListPath = "docs/benchmarks/layered-over-budget.txt";

	/// <summary>The scratch of each row: new buffers and a reused <c>DagreScratch</c>.</summary>
	public static readonly IReadOnlyList<string> Scratches = ["none", "reused"];

	/// <returns>0 when every row is within its budget, and 1 otherwise.</returns>
	/// <param name="cases">The cases both engines lay out.</param>
	/// <param name="bytesOnly">Whether to count bytes only, without timing, and leave the <c>time</c> rows of the list alone.</param>
	public static int Run(IReadOnlyList<OverBudget> list, IReadOnlyList<string> cases, IReadOnlyList<string> jobs, bool bytesOnly, MeasureLayouts measure, TextWriter output)
	{
		var parameters = cases.SelectMany(c => Scratches.Select(s => c + "/" + s)).ToList();
		var listed = list.ToDictionary(o => (o.Key, o.Kind));
		var failures = 0;
		var measured = new HashSet<string>(StringComparer.Ordinal);
		foreach (var job in jobs)
		{
			if (parameters.Count == 0)
			{
				break;
			}

			output.WriteLine($"Measuring {parameters.Count} rows under {job}{(bytesOnly ? ", bytes only" : "")}.");
			foreach (var row in measure(job, parameters, bytesOnly))
			{
				measured.Add(row.Key);
				failures += Bytes(row, listed.GetValueOrDefault((row.Key, "bytes")), output);
				if (!bytesOnly)
				{
					failures += Time(row, listed.GetValueOrDefault((row.Key, "time")), output);
				}
			}
		}

		foreach (var entry in list)
		{
			if (!measured.Contains(entry.Key) && jobs.Contains(entry.Key[..entry.Key.IndexOf(' ', StringComparison.Ordinal)]) && !(bytesOnly && entry.Kind == "time"))
			{
				output.WriteLine($"{entry.Key}: listed {entry.Kind} row was not measured, because the engine no longer lays out the case or the case is gone. Remove it from {ListPath}.");
				failures++;
			}
		}

		output.WriteLine(failures == 0
			? $"{measured.Count} rows within the layered engine's budget"
			: $"{failures} rows over the layered engine's budget");
		return failures == 0 ? 0 : 1;
	}

	private static int Bytes(LayoutPairRow row, OverBudget? entry, TextWriter output)
	{
		var over = row.EngineBytes > row.DagreBytes;
		if (entry is null)
		{
			output.WriteLine(over
				? $"{row.Key}: allocation {row.EngineBytes} B is over the dagre port's {row.DagreBytes} B"
				: $"{row.Key}: allocation {row.EngineBytes} B, within the dagre port's {row.DagreBytes} B");
			return over ? 1 : 0;
		}

		if (!over)
		{
			output.WriteLine($"{row.Key}: allocation {row.EngineBytes} B is within the dagre port's {row.DagreBytes} B, so remove its bytes row from {ListPath}");
			return 1;
		}

		if (row.EngineBytes > entry.Limit)
		{
			output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{row.Key}: allocation {row.EngineBytes} B is over its listed {entry.Limit} B"));
			return 1;
		}

		output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{row.Key}: allocation {row.EngineBytes} B, within its listed {entry.Limit} B and over the dagre port's {row.DagreBytes} B"));
		return 0;
	}

	private static int Time(LayoutPairRow row, OverBudget? entry, TextWriter output)
	{
		var detail = string.Create(CultureInfo.InvariantCulture,
			$"{row.Ratio:F3} of the dagre port's time, the median of {row.Rounds} rounds ({row.EngineNanoseconds:F1} ns to {row.DagreNanoseconds:F1} ns)");
		var over = row.Ratio > 1;
		if (entry is null)
		{
			output.WriteLine($"{row.Key}: {(over ? "time is over the dagre port's" : "within the dagre port's time")}, {detail}");
			return over ? 1 : 0;
		}

		if (!over)
		{
			output.WriteLine($"{row.Key}: within the dagre port's time, {detail}, so remove its time row from {ListPath}");
			return 1;
		}

		if (row.Ratio > entry.Limit)
		{
			output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{row.Key}: time is over its listed ratio {entry.Limit:F3}, {detail}"));
			return 1;
		}

		output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{row.Key}: within its listed ratio {entry.Limit:F3}, {detail}"));
		return 0;
	}

	/// <summary>
	/// The rows of the committed list: lines of tab-separated <c>job</c>, <c>case</c>, <c>scratch</c>, <c>bytes</c> or
	/// <c>time</c>, the limit and why. Lines that start with <c>#</c> are comments.
	/// </summary>
	public static IReadOnlyList<OverBudget> ReadList(IEnumerable<string> lines)
	{
		var list = new List<OverBudget>();
		foreach (var line in lines)
		{
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			var cells = line.Split('\t');
			if (cells.Length != 6 || cells[3] is not ("bytes" or "time") || cells[5].Trim().Length == 0)
			{
				throw new FormatException($"{ListPath}: expected job, case, scratch, bytes or time, the limit and why, tab-separated, in '{line}'");
			}

			list.Add(new OverBudget($"{cells[0]} {cells[1]} {cells[2]}", cells[3], double.Parse(cells[4], CultureInfo.InvariantCulture), cells[5]));
		}

		return list;
	}

	/// <summary>A line of the paired program's <c>layout</c> mode, with the job it ran under.</summary>
	public static LayoutPairRow Parse(string job, string line)
	{
		var cells = line.Split('\t');
		if (cells.Length != 8)
		{
			throw new FormatException($"Expected 8 tab-separated cells in '{line}'");
		}

		var slash = cells[0].IndexOf('/', StringComparison.Ordinal);
		return new LayoutPairRow(
			$"{job} {cells[0][..slash]} {cells[0][(slash + 1)..]}",
			int.Parse(cells[1], CultureInfo.InvariantCulture),
			double.Parse(cells[3], CultureInfo.InvariantCulture),
			double.Parse(cells[4], CultureInfo.InvariantCulture),
			double.Parse(cells[5], CultureInfo.InvariantCulture),
			long.Parse(cells[6], CultureInfo.InvariantCulture),
			long.Parse(cells[7], CultureInfo.InvariantCulture));
	}
}
