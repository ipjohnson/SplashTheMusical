using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>A branch of <c>branchConfig</c>: its name after <c>sanitizeText</c>, and its order, or <c>null</c> for the main branch, whose order is <c>mainBranchOrder</c>.</summary>
internal sealed record GitDataBranch(string Name, double? Order);

/// <summary>
/// A commit of <c>getCommitsArray</c>: its id after <c>sanitizeText</c>, or <c>null</c> for a generated one, its branch,
/// its kind, its tags, the branch of its second parent for a merge, and a merge's <c>type:</c>.
/// </summary>
internal sealed record GitDataCommit(string? Id, string Branch, GitCommitKind Kind, IReadOnlyList<string> Tags, string? MergedFrom, GitCommitType? CustomType);

/// <summary>
/// What <c>gitGraphAst.ts</c>'s db holds after a document's statements: the branches in the order they were made, and
/// the commits in the order of their sequence numbers, without those a later commit of the same id replaced.
/// </summary>
internal sealed class GitData
{
	private GitData(List<GitDataBranch> branches, List<GitDataCommit> commits)
	{
		Branches = branches;
		Commits = commits;
	}

	public IReadOnlyList<GitDataBranch> Branches { get; }

	public IReadOnlyList<GitDataCommit> Commits { get; }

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

			var commits = new List<GitDataCommit>(db.Commits.Length);
			for (var seq = 0; seq < db.Commits.Length; seq++)
			{
				if (!db.IsKept(seq))
				{
					continue;
				}

				var commit = db.Commits[seq];
				var merge = commit.Kind == GitCommitKind.Merge ? (GitMerge)document.Statements[commit.Statement] : null;
				commits.Add(new GitDataCommit(
					db.IdOf(commit.Id),
					db.BranchName(commit.Branch),
					commit.Kind,
					tags[seq],
					merge is null ? null : db.BranchName(db.Commits[db.Resolve(commit.OtherParent)].Branch),
					merge?.Type));
			}

			return new GitData(branches, commits);
		}
		finally
		{
			db.Dispose();
		}
	}

	/// <summary>The tags of the commit the statement just made.</summary>
	private static IReadOnlyList<string> TagsOf(GitStatement statement, ref GitDb db)
	{
		switch (statement)
		{
			case GitCommit commit:
				return [.. commit.Tags.Select(FlowchartLabels.Sanitized)];
			case GitMerge merge:
				return [.. merge.Tags];
			case GitCherryPick cherryPick when cherryPick.Tags.Count > 0:
				return [.. cherryPick.Tags.Select(FlowchartLabels.Sanitized).Where(t => t.Length > 0)];
			default:
				var source = db.Commits[^1].OtherParent;
				var merged = db.Commits[db.Resolve(source)].Kind == GitCommitKind.Merge;
				var parent = FlowchartLabels.Sanitized(((GitCherryPick)statement).Parent ?? "");
				return [$"cherry-pick:{db.IdOf(source)}{(merged ? "|parent:" + parent : "")}"];
		}
	}
}
