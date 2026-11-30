using System.Globalization;

namespace SplashTheMusical.Benchmarks;

/// <summary>STM's time against Mermaider's on one row, measured in alternating rounds of one process.</summary>
/// <param name="Key">The key of the row, as <see cref="ResultRow.Key"/>.</param>
/// <param name="Rounds">The measured rounds.</param>
/// <param name="StmNanoseconds">The median over the rounds of STM's time per call.</param>
/// <param name="MermaiderNanoseconds">The median over the rounds of Mermaider's time per call.</param>
/// <param name="Ratio">The median over the rounds of STM's time divided by Mermaider's in the same round.</param>
public sealed record PairedRow(string Key, int Rounds, double StmNanoseconds, double MermaiderNanoseconds, double Ratio);

/// <summary>Measures STM and Mermaider on the cases, stages and jobs of the rows it is given, in alternating rounds of one process.</summary>
public delegate IReadOnlyList<PairedRow> Pair(IReadOnlyList<ResultRow> rows);

/// <summary>
/// Holds STM's numbers to the Mermaider baseline. Section 6 of the parity plan sets the budget: no slower and no more
/// allocation than Mermaider on the same case, job and stage.
/// </summary>
public static class Budget
{
	/// <summary>The stages the budget holds. Mermaider's <c>render</c> row is the budget of STM's <c>render</c>, which also parses.</summary>
	public static readonly IReadOnlySet<string> Stages = new HashSet<string>(StringComparer.Ordinal) { "parse" };

	/// <summary>
	/// Writes one line per STM row of a held stage that is slower or allocates more than its Mermaider row, and one per
	/// Mermaider row of a measured type that STM's results lack.
	/// </summary>
	/// <param name="pair">
	/// When given, the time of every held row is judged by it instead of by the two files, and a row fails when the median
	/// ratio of STM's time to Mermaider's is over 1. The files' rows come from separate processes minutes apart, and on a
	/// shared runner one process can run 30% slower than another for its whole run, so their ratio swings past 1 on rows
	/// that are not slower. Allocation does not vary between runs, so it is always read from the files.
	/// </param>
	/// <returns>0 when every held row is within the budget, and 1 otherwise.</returns>
	public static int Run(string baselinePath, string stmPath, IReadOnlySet<string> types, TextWriter output, Pair? pair = null)
	{
		var stm = ResultFile.Read(stmPath).ToDictionary(r => r.Key, StringComparer.Ordinal);
		var failures = 0;
		var held = 0;
		var timed = new List<ResultRow>();
		foreach (var budget in ResultFile.Read(baselinePath))
		{
			if (!Stages.Contains(budget.Stage) || !types.Contains(TypeOf(budget.Case)))
			{
				continue;
			}

			held++;
			if (!stm.TryGetValue(budget.Key, out var actual))
			{
				output.WriteLine($"{budget.Key}: missing from {stmPath}");
				failures++;
				continue;
			}

			if (pair is not null)
			{
				timed.Add(actual);
			}
			else if (actual.Nanoseconds > budget.Nanoseconds)
			{
				output.WriteLine(string.Create(CultureInfo.InvariantCulture,
					$"{actual.Key}: time {actual.Nanoseconds:F1} ns is over Mermaider's {budget.Nanoseconds:F1} ns"));
				failures++;
			}

			if (actual.Bytes > budget.Bytes)
			{
				output.WriteLine($"{budget.Key}: allocation {actual.Bytes} B is over Mermaider's {budget.Bytes} B");
				failures++;
			}
		}

		if (timed.Count > 0)
		{
			failures += Paired(timed, pair!, output);
		}

		output.WriteLine(failures == 0
			? $"{held} rows within the budget of {baselinePath}"
			: $"{failures} rows over the budget of {baselinePath}");
		return failures == 0 ? 0 : 1;
	}

	/// <summary>Measures the rows in alternating rounds and writes a line for each, counting the ones over Mermaider's time.</summary>
	private static int Paired(List<ResultRow> rows, Pair pair, TextWriter output)
	{
		output.WriteLine($"Timing {rows.Count} rows against Mermaider's in alternating rounds.");
		var measured = pair(rows).ToDictionary(r => r.Key, StringComparer.Ordinal);
		var failures = 0;
		foreach (var row in rows)
		{
			if (!measured.TryGetValue(row.Key, out var result))
			{
				output.WriteLine($"{row.Key}: the paired measurement gave no row");
				failures++;
				continue;
			}

			var over = result.Ratio > 1;
			output.WriteLine(string.Create(CultureInfo.InvariantCulture,
				$"{row.Key}: {(over ? "time is over Mermaider's" : "within Mermaider's time")}, {result.Ratio:F3} of it, the median of {result.Rounds} rounds ({result.StmNanoseconds:F1} ns to {result.MermaiderNanoseconds:F1} ns)"));
			if (over)
			{
				failures++;
			}
		}

		return failures;
	}

	/// <summary>The corpus folder of a case id such as <c>flowchart-small</c>.</summary>
	private static string TypeOf(string id) => id[..id.LastIndexOf('-')];
}
