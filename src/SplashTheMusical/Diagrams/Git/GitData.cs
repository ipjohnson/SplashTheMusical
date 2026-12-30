using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>A branch of <c>branchConfig</c>: its name after <c>sanitizeText</c>, and its order, or <c>null</c> for the main branch, whose order is <c>mainBranchOrder</c>.</summary>
internal sealed class GitDataBranch(string name, double? order)
{
	public string Name { get; } = name;

	public double? Order { get; } = order;
}

/// <summary>
/// A commit of <c>getCommitsArray</c>: its id after <c>sanitizeText</c>, or <c>null</c> for a generated one, its branch,
/// its kind, its tags, the branch of its second parent for a merge, and a merge's <c>type:</c>.
/// </summary>
internal sealed class GitDataCommit(string? id, string branch, GitCommitKind kind, IReadOnlyList<string> tags, string? mergedFrom,
	GitCommitType? customType)
{
	public string? Id { get; } = id;

	public string Branch { get; } = branch;

	public GitCommitKind Kind { get; } = kind;

	public IReadOnlyList<string> Tags { get; } = tags;

	public string? MergedFrom { get; } = mergedFrom;

	public GitCommitType? CustomType { get; } = customType;

	/// <summary>The db's sequence number, which orders the commits.</summary>
	public int Seq { get; init; }

	/// <summary>The id the SVG shows and its classes carry: <see cref="Id"/>, or the one <see cref="GitData.GeneratedId"/> gives.</summary>
	public string DrawnId { get; init; } = "";

	/// <summary>The drawn ids of the parents, which the db's map of commits resolves when the renderer reads them.</summary>
	public IReadOnlyList<string> Parents { get; init; } = [];

	/// <summary>The text of a <c>commit</c> statement's message as written, which mermaid.js does not draw, or <c>null</c>.</summary>
	public string? Message { get; init; }
}

/// <summary>
/// What <c>gitGraphAst.ts</c>'s db holds after a document's statements: the branches in the order they were made, and
/// the commits in the order of their sequence numbers, without those a later commit of the same id replaced.
/// </summary>
internal sealed class GitData
{
	/// <summary>The digits of a generated id: the hexadecimal digits Liberation Sans draws 0.556 em wide.</summary>
	private const string IdDigits = "0123456789abde";

	private GitData(List<GitDataBranch> branches, List<GitDataCommit> commits, List<GitDataCommit> mapOrder)
	{
		Branches = branches;
		Commits = commits;
		MapOrder = mapOrder;
	}

	public IReadOnlyList<GitDataBranch> Branches { get; }

	public IReadOnlyList<GitDataCommit> Commits { get; }

	/// <summary>
	/// The commits in the order of the keys of the db's map: the order each id was first used, with the last commit of
	/// that id, which <c>drawArrows</c> follows.
	/// </summary>
	public IReadOnlyList<GitDataCommit> MapOrder { get; }

	/// <summary>Runs the statements through <see cref="GitDb"/>, and throws when the db refuses one, as mermaid.js does.</summary>
	public static GitData Build(GitDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var db = GitDb.Start();
		try
		{
			var tags = new List<IReadOnlyList<string>>();
			for (var i = 0; i < document.Statements.Count; i++)
			{
				var statement = document.Statements[i];
				if (db.Apply(statement, i) is { } error)
				{
					throw new ArgumentException($"mermaid.js refuses the git graph: {error}", nameof(document));
				}

				if (db.Commits.Length > tags.Count)
				{
					tags.Add(TagsOf(statement, ref db));
				}
			}

			var branches = new List<GitDataBranch>(db.BranchCount) { new(db.BranchName(0), null) };
			foreach (var statement in document.Statements)
			{
				if (statement is GitBranch branch)
				{
					branches.Add(new GitDataBranch(db.BranchName(branches.Count), branch.Order ?? 0));
				}
			}

			var bySeq = new GitDataCommit?[db.Commits.Length];
			var commits = new List<GitDataCommit>(db.Commits.Length);
			for (var seq = 0; seq < db.Commits.Length; seq++)
			{
				if (!db.IsKept(seq))
				{
					continue;
				}

				var commit = db.Commits[seq];
				var merge = commit.Kind == GitCommitKind.Merge ? (GitMerge)document.Statements[commit.Statement] : null;
				var parents = new List<string>(2);
				if (commit.Parent != GitDb.None)
				{
					parents.Add(DrawnId(commit.Parent, ref db));
					if (commit.OtherParent != GitDb.None)
					{
						parents.Add(DrawnId(commit.OtherParent, ref db));
					}
				}

				var data = new GitDataCommit(
					db.IdOf(commit.Id),
					db.BranchName(commit.Branch),
					commit.Kind,
					tags[seq],
					merge is null ? null : db.BranchName(db.Commits[db.Resolve(commit.OtherParent)].Branch),
					merge is null ? null : merge.Type)
				{
					Seq = seq,
					DrawnId = DrawnId(commit.Id, ref db),
					Parents = parents,
					Message = (document.Statements[commit.Statement] as GitCommit)?.Message,
				};
				bySeq[seq] = data;
				commits.Add(data);
			}

			var mapOrder = new List<GitDataCommit>(commits.Count);
			var used = new HashSet<int>();
			for (var seq = 0; seq < db.Commits.Length; seq++)
			{
				var id = db.Commits[seq].Id;
				if (id < 0 || used.Add(id))
				{
					mapOrder.Add(bySeq[db.Resolve(id)]!);
				}
			}

			return new GitData(branches, commits, mapOrder);
		}
		finally
		{
			db.Dispose();
		}
	}

	/// <summary>
	/// The id the db makes for a commit without one: its sequence number, a <c>-</c> and seven digits. mermaid.js draws
	/// seven random hexadecimal digits, and STM draws digits of the same width that depend only on the number.
	/// </summary>
	public static string GeneratedId(int seq)
	{
		Span<char> digits = stackalloc char[7];
		var state = unchecked((uint)seq * 2654435761u) ^ 0x9e3779b9u;
		for (var i = 0; i < digits.Length; i++)
		{
			state ^= state << 13;
			state ^= state >> 17;
			state ^= state << 5;
			digits[i] = IdDigits[(int)(state % (uint)IdDigits.Length)];
		}

		return string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{seq}-{digits}");
	}

	private static string DrawnId(int reference, ref GitDb db) => db.IdOf(reference) ?? GeneratedId(~reference);

	/// <summary>The tags of the commit the statement just made.</summary>
	private static IReadOnlyList<string> TagsOf(GitStatement statement, ref GitDb db)
	{
		switch (statement)
		{
			case GitCommit commit:
				var sanitized = new string[commit.Tags.Count];
				for (var i = 0; i < sanitized.Length; i++)
				{
					sanitized[i] = FlowchartLabels.Sanitized(commit.Tags[i]);
				}

				return sanitized;
			case GitMerge merge:
				return [.. merge.Tags];
			case GitCherryPick cherryPick when cherryPick.Tags.Count > 0:
				var tags = new List<string>(cherryPick.Tags.Count);
				foreach (var tag in cherryPick.Tags)
				{
					var text = FlowchartLabels.Sanitized(tag);
					if (text.Length > 0)
					{
						tags.Add(text);
					}
				}

				return tags;
			default:
				var source = db.Commits[^1].OtherParent;
				var merged = db.Commits[db.Resolve(source)].Kind == GitCommitKind.Merge;
				var parent = FlowchartLabels.Sanitized(((GitCherryPick)statement).Parent ?? "");
				return [$"cherry-pick:{db.IdOf(source)}{(merged ? "|parent:" + parent : "")}"];
		}
	}
}
