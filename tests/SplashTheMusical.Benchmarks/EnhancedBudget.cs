using System.Globalization;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Benchmarks;

/// <summary>A line of <see cref="EnhancedBudget.Path"/>.</summary>
/// <param name="Case">The id of the case, such as <c>gantt-small</c>.</param>
/// <param name="Bytes">The most bytes one render in the default look may allocate.</param>
/// <param name="Ratio">The most the time of that render may be, divided by the time of a render in the look <c>mermaid</c>.</param>
public sealed record EnhancedLimit(string Case, long Bytes, double Ratio);

/// <summary>
/// The limits of the enhanced layouts, which the default look draws. Every other budget holds the look <c>mermaid</c>.
/// <c>tests/SplashTheMusical.Benchmarks.Tests</c> measures the cases and holds them to <see cref="Path"/>.
/// </summary>
public static class EnhancedBudget
{
	/// <summary>The limits, relative to the repository root.</summary>
	public const string Path = "docs/benchmarks/enhanced-budget.txt";

	/// <summary>
	/// The diagram types whose enhanced layout a source asks for with <c>%% @view</c>, which no case of the benchmark set
	/// does, so the default look draws their cases in the classic layout.
	/// </summary>
	public static IReadOnlyList<string> ByView { get; } = ["treemap", "flowchart-v2", "flowchart-elk"];

	/// <summary>The diagram types the default look draws in their enhanced layout whatever the source says.</summary>
	public static IReadOnlyList<string> Types { get; } = [.. EnhancedDiagrams.Types.Except(ByView, StringComparer.Ordinal)];

	/// <summary>The cases of <see cref="BenchmarkSet"/> of <see cref="Types"/>.</summary>
	public static IReadOnlyList<BenchmarkCase> Cases() =>
		[.. BenchmarkSet.Load().Where(c => Types.Contains(Mermaid.Default.Parse(c.Source).DiagramType, StringComparer.Ordinal))];

	/// <summary>The limits of <see cref="Path"/> by the id of their case.</summary>
	public static IReadOnlyDictionary<string, EnhancedLimit> Limits() =>
		Read(File.ReadLines(Repository.Resolve(Path)));

	/// <summary>Reads limits, one on a line: the case, the bytes and the ratio, with a tab between them.</summary>
	/// <exception cref="FormatException">A line has other cells, or a case has two lines.</exception>
	public static IReadOnlyDictionary<string, EnhancedLimit> Read(IEnumerable<string> lines)
	{
		var limits = new Dictionary<string, EnhancedLimit>(StringComparer.Ordinal);
		foreach (var line in lines.Where(l => l.Length > 0 && l[0] != '#'))
		{
			var cells = line.Split('\t');
			if (cells.Length != 3
				|| !long.TryParse(cells[1], NumberStyles.None, CultureInfo.InvariantCulture, out var bytes)
				|| !double.TryParse(cells[2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var ratio)
				|| !limits.TryAdd(cells[0], new EnhancedLimit(cells[0], bytes, ratio)))
			{
				throw new FormatException($"{Path}: expected a case, its bytes and its ratio, each case once, in '{line}'");
			}
		}

		return limits;
	}

	/// <summary>A line of <see cref="Path"/>.</summary>
	public static string Line(EnhancedLimit limit) =>
		string.Create(CultureInfo.InvariantCulture, $"{limit.Case}\t{limit.Bytes}\t{limit.Ratio:0.00}");
}
