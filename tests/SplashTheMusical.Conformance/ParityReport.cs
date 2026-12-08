using System.Globalization;
using System.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The parity report of section 7 of docs/mermaid-parity-plan.md: a README and one file per diagram type with the pass
/// rate of each level and the ledger counts. The documentation site adds the rows up.
/// </summary>
public static class ParityReport
{
	/// <summary>The environment variable that writes the reports to <see cref="Folder"/> when it is set to any value.</summary>
	public const string WriteVariable = "STM_WRITE_REPORT";

	/// <summary>The table's header and separator lines, which tools/site/parity.mjs reads.</summary>
	public const string Header =
		"| Type | Cases | Refused by mermaid.js | L0 | L1 | L2 | L3 | L4 | bug | by-design | out-of-scope |\n"
		+ "|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|\n";

	/// <summary>
	/// The README <see cref="Write"/> puts beside the reports, which the site's parity page starts with. Its links are
	/// relative to the repository's root.
	/// </summary>
	public const string Readme =
		"# Parity report\n\n"
		+ "Each `<type>.md` in this folder holds the parity of one diagram type: STM against mermaid.js on that type's cases of\n"
		+ "`corpus/`. `mise run parity` writes them. The\n"
		+ "[parity page of the documentation site](https://ipjohnson.github.io/SplashTheMusical/parity) shows every type's row\n"
		+ "and adds them up, which `tools/site/parity.mjs` does.\n\n"
		+ "Each level compares one thing STM gives with what mermaid.js gives for the same case:\n\n"
		+ "| Level | What it checks | Bar |\n"
		+ "|---|---|---|\n"
		+ "| L0 Acceptance | STM accepts and refuses the same sources as mermaid.js. | Exact |\n"
		+ "| L1 Model | STM parses the same nodes, edges, labels and options. | Exact |\n"
		+ "| L2 Structure | STM draws the same elements, shapes, markers and labels. | Exact |\n"
		+ "| L3 Geometry | STM's boxes are in the same order, rank and place, at about the same size. | The type's tolerance. By default the canvas is within 5%, each box overlaps its counterpart by at least 80%, and STM has no overlap that mermaid.js does not have. |\n"
		+ "| L4 Visual | A raster of STM's SVG looks like mermaid.js's, both drawn in the same Chromium. | Structural similarity of at least the type's threshold, 0.90 by default, and in its least similar 32 by 32 pixel region of at least the type's floor, 0.60 by default. A force-directed type is report-only, and its scores are not judged. |\n\n"
		+ "The last three columns count the entries of the type's ledger, one per case and level where STM differs:\n\n"
		+ "| Column | What it counts |\n"
		+ "|---|---|\n"
		+ "| bug | Differences that are bugs, each under an issue. |\n"
		+ "| by-design | Differences STM makes on purpose. |\n"
		+ "| out-of-scope | Differences in what STM does not support. |\n\n"
		+ "A level's rate is the cases that pass it out of the cases it applies to. L1 to L4 do not apply to a case that both\n"
		+ "mermaid.js and STM refuse. Section 7 of [the parity plan](docs/mermaid-parity-plan.md) describes the levels in\n"
		+ "detail, [the tolerances README](corpus/tolerances/README.md) the L3 and L4 tolerances, and\n"
		+ "[the ledger README](corpus/ledger/README.md) the categories of the ledger counts. L4 comes from `corpus/l4`,\n"
		+ "which `mise run raster` writes with Node.\n";

	/// <summary>The folder <c>mise run parity</c> writes, which the site's parity page reads.</summary>
	public static string Folder => Path.Combine(CorpusCheck.RepositoryRoot, ".artifacts", "parity");

	public static string FileName(string type) => type + ".md";

	/// <param name="l4">The L4 outcome of each case from <see cref="RasterOutcomes"/>. A case without one does not count at L4.</param>
	/// <param name="provider">The name of the provider that produced the results.</param>
	/// <param name="mermaid">The mermaid version tools/oracle pins.</param>
	/// <returns>The report of each type that has results, by type.</returns>
	public static IReadOnlyDictionary<string, string> Render(
		IReadOnlyList<CaseComparison> results,
		IReadOnlyList<Ledger> ledgers,
		IReadOnlyDictionary<string, Outcome> l4,
		string provider,
		string mermaid
	)
	{
		var byType = ledgers.ToDictionary(l => l.Type, StringComparer.Ordinal);
		var reports = new SortedDictionary<string, string>(StringComparer.Ordinal);
		foreach (var group in results.GroupBy(r => r.Type))
		{
			var entries = byType.TryGetValue(group.Key, out var ledger) ? ledger.Entries : [];
			var text = new StringBuilder();
			text.Append(CultureInfo.InvariantCulture, $"# Parity of {group.Key}\n\n");
			text.Append(
				CultureInfo.InvariantCulture,
				$"STM, as `{provider}`, against mermaid.js {mermaid} on the {group.Key} cases of `corpus/`. `mise run parity` writes\n"
			);
			text.Append("this file. [The README](README.md) describes the columns.\n\n");
			text.Append(Header);
			Row(text, group.Key, [.. group], l4, entries);
			reports[group.Key] = text.ToString();
		}

		return reports;
	}

	/// <summary>
	/// Writes <see cref="Readme"/> and each report to <paramref name="folder"/>, and deletes the report of a type that has
	/// none.
	/// </summary>
	public static void Write(string folder, IReadOnlyDictionary<string, string> reports)
	{
		_ = Directory.CreateDirectory(folder);
		foreach (var stale in Types(folder).Where(t => !reports.ContainsKey(t)))
		{
			File.Delete(Path.Combine(folder, FileName(stale)));
		}

		File.WriteAllText(Path.Combine(folder, "README.md"), Readme);
		foreach (var (type, text) in reports)
		{
			File.WriteAllText(Path.Combine(folder, FileName(type)), text);
		}
	}

	/// <summary>The type of each report in <paramref name="folder"/>.</summary>
	public static IReadOnlyList<string> Types(string folder) =>
		Directory.Exists(folder)
			? [
				.. Directory
					.EnumerateFiles(folder, "*.md")
					.Select(f => Path.GetFileNameWithoutExtension(f))
					.Where(t => t != "README")
					.Order(StringComparer.Ordinal),
			]
			: [];

	private static void Row(
		StringBuilder text,
		string type,
		IReadOnlyList<CaseComparison> results,
		IReadOnlyDictionary<string, Outcome> l4,
		IReadOnlyList<LedgerEntry> entries
	)
	{
		var refused = results.Count(OracleRefuses);
		text.Append(CultureInfo.InvariantCulture, $"| {type} | {Count(results.Count)} | {Count(refused)} |");
		foreach (var level in Comparer.Levels)
		{
			var passed = results.Count(r => r[level].Outcome == Outcome.Pass);
			var applies = results.Count(r => r[level].Outcome != Outcome.NotApplicable);
			text.Append(' ').Append(Rate(passed, applies)).Append(" |");
		}

		var raster = results.Select(r => l4.GetValueOrDefault(RasterOutcomes.Key(r.Name), Outcome.NotApplicable)).ToList();
		var judged = raster.Count(o => o is Outcome.Pass or Outcome.Fail);
		text.Append(' ')
			.Append(
				judged == 0 && raster.Contains(Outcome.ReportOnly) ? "report-only" : Rate(raster.Count(o => o == Outcome.Pass), judged)
			)
			.Append(" |");

		foreach (var category in new[] { LedgerCategory.Bug, LedgerCategory.ByDesign, LedgerCategory.OutOfScope })
		{
			text.Append(' ').Append(Count(entries.Count(e => e.Category == category))).Append(" |");
		}

		text.Append('\n');
	}

	// L1 does not apply when both sides refuse, and L0 misses the oracle's refusal when only the provider accepts.
	private static bool OracleRefuses(CaseComparison result) =>
		result[Level.L1].Outcome == Outcome.NotApplicable || result[Level.L0].Differences.Any(d => d.Missing && d.Line == "accept\tno");

	private static string Rate(int passed, int applies) =>
		applies == 0
			? "n/a"
			: string.Create(CultureInfo.InvariantCulture, $"{100.0 * passed / applies:0.0}% ({Count(passed)} of {Count(applies)})");

	private static string Count(int count) => count.ToString("#,0", CultureInfo.InvariantCulture);
}
