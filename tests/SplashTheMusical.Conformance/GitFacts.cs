using System.Globalization;
using System.Text;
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

	/// <summary>
	/// The extractor's boxes over <see cref="GitLayout"/>: each branch's line and label by the first of the elements
	/// with its colour's classes, each commit's bullet and label by the id its <c>n</c>th drawn bullet carries, and each
	/// tag by the first tag text with its text. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, GitDocument document, GitLayout layout)
	{
		var data = GitData.Build(document);
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, GitBox? box)
		{
			if (box is not { } b || (b.Width == 0 && b.Height == 0))
			{
				return;
			}

			var key = kind + "\t" + Norm(name);
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{Norm(name)} #{n}" : Norm(name), b.X, b.Y, b.Width, b.Height));
		}

		var branches = layout.Branches;
		for (var i = 0; i < branches.Count; i++)
		{
			var name = WardleyFacts.Db(branches[i].Name);
			var first = branches.FirstOrDefault(b => b.Color == i);
			Add("branch", name, first?.LineBox);
			Add("branch-label", name, first?.LabelBox);
		}

		var drawnIds = new List<string>();
		foreach (var commit in layout.Commits)
		{
			foreach (var shape in commit.Bullet)
			{
				if (shape.Class.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(c => c != "commit" && !IsCommitClass(c)) is { } id && !drawnIds.Contains(id))
				{
					drawnIds.Add(id);
				}
			}
		}

		var takenLabels = new HashSet<GitCommitLabel>();
		var takenTags = new HashSet<GitTag>();
		var labels = layout.Commits.Where(c => c.Label is not null).Select(c => c.Label!).ToList();
		var tags = layout.Commits.SelectMany(c => c.Tags).ToList();
		for (var i = 0; i < data.Commits.Count; i++)
		{
			var index = i.ToString(CultureInfo.InvariantCulture);
			var drawnId = i < drawnIds.Count ? drawnIds[i] : null;
			var bullet = default(GitBounds);
			if (drawnId is not null)
			{
				foreach (var shape in layout.Commits.SelectMany(c => c.Bullet))
				{
					if (shape.Class.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(drawnId))
					{
						bullet.Add(shape.Box);
					}
				}
			}

			Add("commit", index, bullet.Box);
			if (drawnId is not null && Key(drawnId) is { Length: > 0 } want && labels.FirstOrDefault(l => !takenLabels.Contains(l) && Key(l.Text) == want) is { } label)
			{
				takenLabels.Add(label);
				Add("commit-label", index, label.Box);
			}

			foreach (var tag in data.Commits[i].Tags)
			{
				var text = WardleyFacts.Db(tag);
				if (Key(text) is { Length: > 0 } key && tags.FirstOrDefault(t => !takenTags.Contains(t) && Key(t.Text) == key) is { } drawn)
				{
					takenTags.Add(drawn);
					Add("tag", $"{index} / {text}", drawn.Box);
				}
			}
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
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

	/// <summary>The extractor's <c>/^commit[-\d]/</c>.</summary>
	private static bool IsCommitClass(string name) =>
		name.Length > 6 && name.StartsWith("commit", StringComparison.Ordinal) && (name[6] == '-' || char.IsAsciiDigit(name[6]));

	/// <summary>The extractor's <c>/^\d+-[0-9a-f]{7}$/</c>.</summary>
	internal static bool LooksGenerated(string id)
	{
		var dash = id.IndexOf('-', StringComparison.Ordinal);
		return dash > 0
			&& id.AsSpan(0, dash).IndexOfAnyExceptInRange('0', '9') < 0
			&& id.Length - dash - 1 == 7
			&& id.AsSpan(dash + 1).IndexOfAnyExcept("0123456789abcdef") < 0;
	}

	/// <summary>The extractor's <c>norm</c>: runs of white space as one space, trimmed.</summary>
	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	/// <summary>The extractor's <c>key</c>: the letters and digits, case-folded.</summary>
	private static string Key(string text)
	{
		var builder = new StringBuilder(text.Length);
		foreach (var rune in Norm(text).ToLowerInvariant().EnumerateRunes())
		{
			if (Rune.IsLetter(rune) || Rune.IsNumber(rune))
			{
				builder.Append(rune.ToString());
			}
		}

		return builder.ToString();
	}
}
