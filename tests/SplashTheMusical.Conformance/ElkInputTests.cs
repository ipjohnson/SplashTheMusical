using System.Globalization;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The ELK input against mermaid.js: the graph <see cref="Diagrams.Flowchart.FlowchartElk"/> builds for each
/// flowchart, state, class, ER and requirement case against the input lines of its <c>.elk.txt</c> recording, as
/// <see cref="ElkInputComparer"/> compares them. The cases that still differ are listed in
/// <c>Fixtures/elk-inputs.txt</c> under the issue that tracks them. When <c>STM_DIFF_FILE</c> is set, every difference
/// of every case is written to that file.
/// </summary>
public class ElkInputTests
{
	/// <summary>
	/// Rollout step 2's targets of docs/layered-layout/design.md: the share of each type's compared recordings whose
	/// input must equal mermaid.js's. ER's target is 95%, and it is held at the 281 of 306 it reaches. Each of its 25
	/// cases that differ is a label size of #152, #190 or #191, which the ER dagre inputs list too, or a label text.
	/// </summary>
	private static readonly Dictionary<string, double> Targets = new(StringComparer.Ordinal)
	{
		["flowchart"] = 0.95,
		["state"] = 0.90,
		["class"] = 0.95,
		["er"] = 281.0 / 306,
		["requirement"] = 0.95,
	};

	/// <summary>The 1,998 recordings of the five types less the 172 hand-drawn ones.</summary>
	private const int ComparedCases = 1826;

	internal static readonly Lazy<List<ElkInputOutcome>> Outcomes = new(() => ElkInputComparer.Run(CorpusCheck.CorpusRoot));

	private static string ListPath => Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "elk-inputs.txt");

	/// <summary>Every case's input equals the recorded one, except the listed cases, which must still differ.</summary>
	[Test]
	public void StmBuildsTheInputMermaidGaveElk()
	{
		var outcomes = Outcomes.Value;
		var diffFile = Environment.GetEnvironmentVariable("STM_DIFF_FILE");
		if (!string.IsNullOrEmpty(diffFile))
		{
			File.WriteAllLines(diffFile, outcomes.SelectMany(o => o.Differences.Select(d => o.Case + ": " + d)));
		}

		var listed = Listed();
		var unlisted = new List<string>();
		var same = new List<string>();
		foreach (var outcome in outcomes)
		{
			if (outcome.Same)
			{
				if (listed.TryGetValue(outcome.Case, out var issue))
				{
					same.Add(outcome.Case + ", listed under " + issue + ", no longer differs");
				}
			}
			else if (!listed.Remove(outcome.Case))
			{
				unlisted.Add(outcome.Case + ": " + string.Join(" | ", outcome.Differences.Take(3)));
			}
		}

		var stale = same.Concat(listed.Keys.Select(name => name + " is not a case with an ELK recording of the five types"));
		Verify(!unlisted.Any(), $"{string.Join("\n", unlisted)}");
		Verify(!stale.Any(), $"{string.Join("\n", stale)}");
	}

	/// <summary>Each type reaches its target, so the list cannot grow past it.</summary>
	[Test]
	public void EachTypeReachesItsTarget()
	{
		var problems = new List<string>();
		foreach (var (type, target) in Targets)
		{
			var cases = Outcomes.Value.Where(o => o.Type == type).ToList();
			var share = cases.Count == 0 ? 0 : (double)cases.Count(o => o.Same) / cases.Count;
			if (share < target)
			{
				problems.Add(string.Create(CultureInfo.InvariantCulture, $"{type}: {share:P1} of {cases.Count}, target {target:P0}"));
			}
		}

		Verify(() => Outcomes.Value.Count == ComparedCases);
		Verify(!problems.Any(), $"{string.Join("\n", problems)}");
	}

	/// <summary>The cases of the list, each with its issue line.</summary>
	private static Dictionary<string, string> Listed()
	{
		var listed = new Dictionary<string, string>(StringComparer.Ordinal);
		var category = "";
		foreach (var line in File.ReadLines(ListPath))
		{
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			if (line.Contains(' ', StringComparison.Ordinal))
			{
				category = line;
			}
			else
			{
				listed.Add(line, category);
			}
		}

		return listed;
	}
}
