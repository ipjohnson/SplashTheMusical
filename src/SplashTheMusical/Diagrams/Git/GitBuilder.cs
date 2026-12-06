namespace SplashTheMusical.Diagrams.Git;

/// <summary>A short fluent way to build a <see cref="GitDocument"/>: its statements, in order.</summary>
/// <example>
/// <code>
/// var document = new GitBuilder()
///     .Commit("init")
///     .Branch("develop")
///     .Commit("feature", tag: "v0.1")
///     .Checkout("main")
///     .Merge("develop")
///     .Build();
/// </code>
/// </example>
public sealed class GitBuilder
{
	private readonly GitDocument _document = new();

	/// <param name="direction">The direction, or <c>null</c> for the default, LR.</param>
	/// <param name="title">The title, or <c>null</c> for none.</param>
	public GitBuilder(GitDirection? direction = null, string? title = null)
	{
		_document.Direction = direction;
		_document.DiagramTitle = title;
	}

	/// <summary>Adds a commit on the current branch, with an id, a tag and a type when they are given.</summary>
	public GitBuilder Commit(string? id = null, string? tag = null, GitCommitType? type = null)
	{
		var commit = new GitCommit { Id = id, Type = type };
		if (tag is not null)
		{
			commit.Tags.Add(tag);
		}

		return Add(commit);
	}

	/// <summary>Adds a branch at the current commit, which becomes the current branch.</summary>
	public GitBuilder Branch(string name, double? order = null) => Add(new GitBranch(name) { Order = order });

	/// <summary>Makes the named branch the current branch.</summary>
	public GitBuilder Checkout(string branch) => Add(new GitCheckout(branch));

	/// <summary>Merges the named branch into the current branch, with an id and a tag when they are given.</summary>
	public GitBuilder Merge(string branch, string? id = null, string? tag = null)
	{
		var merge = new GitMerge(branch) { Id = id };
		if (tag is not null)
		{
			merge.Tags.Add(tag);
		}

		return Add(merge);
	}

	/// <summary>Copies the commit <paramref name="id"/> onto the current branch, naming its parent when it is a merge.</summary>
	public GitBuilder CherryPick(string id, string? parent = null)
	{
		ArgumentNullException.ThrowIfNull(id);
		return Add(new GitCherryPick { Id = id, Parent = parent });
	}

	public GitDocument Build() => _document;

	private GitBuilder Add(GitStatement statement)
	{
		_document.Statements.Add(statement);
		return this;
	}
}
