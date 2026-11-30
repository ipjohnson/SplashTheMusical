using System.Security.Cryptography;
using System.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The comparison results of every corpus case as text: one line per case and level with its outcome, and under it one
/// indented line per difference. CI writes it from the JIT run and the native run, and fails when the two differ.
/// </summary>
public static class ResultsFile
{
	/// <summary>The environment variable that names the file <see cref="LedgerTests"/> writes the corpus results to.</summary>
	public const string Variable = "STM_RESULTS_FILE";

	public static string Text(IEnumerable<CaseComparison> results)
	{
		var text = new StringBuilder();
		foreach (var result in results.OrderBy(r => r.Name.Replace('\\', '/'), StringComparer.Ordinal))
		{
			var name = result.Name.Replace('\\', '/');
			foreach (var level in result.Levels)
			{
				text.Append(name).Append('\t').Append(level.Level).Append('\t').Append(Outcome(level.Outcome)).Append('\n');
				foreach (var difference in level.Differences)
				{
					text.Append('\t').Append(difference).Append('\n');
				}
			}
		}

		return text.ToString();
	}

	/// <summary>Writes the results to the file <see cref="Variable"/> names, when it is set.</summary>
	public static void WriteIfRequested(IEnumerable<CaseComparison> results)
	{
		if (Environment.GetEnvironmentVariable(Variable) is not { Length: > 0 } path)
		{
			return;
		}

		_ = Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, Text(results));
	}

	/// <summary>
	/// The environment variable that names the file <see cref="AttributeOutputCorpusTests"/> writes the attribute output
	/// of every corpus case to.
	/// </summary>
	public const string AttributeVariable = "STM_ATTRIBUTE_RESULTS_FILE";

	/// <summary>
	/// The attribute output of each case as a line: the case, a tab and the SHA-256 of its SVG, or its outcome when it
	/// has no SVG. The JIT run and the native run write the same text when they write the same SVGs.
	/// </summary>
	public static string AttributeText(IEnumerable<(string Name, string Outcome)> cases)
	{
		var text = new StringBuilder();
		foreach (var (name, outcome) in cases.Select(c => (Name: c.Name.Replace('\\', '/'), c.Outcome)).OrderBy(c => c.Name, StringComparer.Ordinal))
		{
			text.Append(name).Append('\t').Append(outcome).Append('\n');
		}

		return text.ToString();
	}

	/// <summary>The outcome of an SVG in <see cref="AttributeText"/>: <c>svg</c>, a tab and its SHA-256 in hex.</summary>
	public static string SvgOutcome(string svg) =>
		"svg\t" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(svg)));

	/// <summary>Writes the attribute output's lines to the file <see cref="AttributeVariable"/> names, when it is set.</summary>
	public static void WriteAttributesIfRequested(IEnumerable<(string Name, string Outcome)> cases)
	{
		if (Environment.GetEnvironmentVariable(AttributeVariable) is not { Length: > 0 } path)
		{
			return;
		}

		_ = Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, AttributeText(cases));
	}

	private static string Outcome(Outcome outcome) =>
		outcome switch
		{
			Conformance.Outcome.Pass => "pass",
			Conformance.Outcome.Fail => "fail",
			Conformance.Outcome.NotApplicable => "n/a",
			Conformance.Outcome.ReportOnly => "report",
			_ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, null),
		};
}
