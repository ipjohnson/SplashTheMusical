using System.Globalization;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s git graph extractor over <see cref="GitData"/>: each branch, and each commit by its index with
/// its branch, kind, tags, the branch of a merge's second parent and its id. An id that looks like one mermaid.js
/// generates, digits, a <c>-</c> and 7 hexadecimal digits, is left out, as the extractor leaves out the random ones.
/// The texts are the db's as they are, so an entity code such as <c>#quot;</c> is mermaid.js's placeholder for it.
/// </summary>
internal static class GitFacts
{
	public static void Add(List<string> facts, GitDocument document, string svg)
	{
		var data = GitData.Build(document);
		var shown = new List<string>();
		foreach (var branch in data.Branches)
		{
			facts.Add(ConfigLines.Line("branch", WardleyFacts.Db(branch.Name)));
			shown.Add(WardleyFacts.Db(branch.Name));
		}

		for (var i = 0; i < data.Commits.Count; i++)
		{
			var commit = data.Commits[i];
			var id = commit.Id is { } given && !LooksGenerated(given) ? WardleyFacts.Db(given) : "";
			var tags = commit.Tags.Select(WardleyFacts.Db).ToList();
			facts.Add(ConfigLines.Line(
				"commit",
				i.ToString(CultureInfo.InvariantCulture),
				WardleyFacts.Db(commit.Branch),
				Kind(commit.Kind),
				string.Join(',', tags),
				commit.MergedFrom is { } from ? WardleyFacts.Db(from) : "",
				id));
			shown.Add(id);
			shown.AddRange(tags);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Kind(GitCommitKind kind) =>
		kind switch
		{
			GitCommitKind.Reverse => "reverse",
			GitCommitKind.Highlight => "highlight",
			GitCommitKind.Merge => "merge",
			GitCommitKind.CherryPick => "cherry-pick",
			_ => "normal",
		};

	/// <summary>The extractor's <c>/^\d+-[0-9a-f]{7}$/</c>.</summary>
	private static bool LooksGenerated(string id)
	{
		var dash = id.IndexOf('-', StringComparison.Ordinal);
		return dash > 0
			&& id.AsSpan(0, dash).IndexOfAnyExceptInRange('0', '9') < 0
			&& id.Length - dash - 1 == 7
			&& id.AsSpan(dash + 1).IndexOfAnyExcept("0123456789abcdef") < 0;
	}
}
