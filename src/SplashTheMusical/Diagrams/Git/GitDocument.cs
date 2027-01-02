namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// A git graph: the header's direction, a title and the statements of <c>gitGraph.langium</c> in source order, which
/// <c>gitGraphAst.ts</c> runs one after another. Text keeps entity codes such as <c>#quot;</c> as written. The db
/// reads branch names, commit ids, the tags of a commit or cherry-pick and a cherry-pick's parent through
/// <c>sanitizeText</c>, and compares the results. An <c>@about</c> of <see cref="MermaidDocument.DiagramAnnotations"/>
/// is about the main branch, which no statement makes.
/// </summary>
public sealed class GitDocument : MermaidDocument
{
	public override string DiagramType => "gitGraph";

	/// <summary>The direction of <c>gitGraph LR:</c>, <c>gitGraph TB:</c> or <c>gitGraph BT:</c>, or <c>null</c>, which is LR.</summary>
	public GitDirection? Direction { get; set; }

	/// <summary>The text of the last <c>title</c> statement, or <c>null</c> when there is none.</summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The commits, branches, merges, checkouts and cherry-picks in source order.</summary>
	public List<GitStatement> Statements { get; init; } = [];
}

/// <summary>The direction of a git graph's header.</summary>
public enum GitDirection
{
	LR,
	TB,
	BT,
}

/// <summary>The <c>type:</c> of a commit or a merge.</summary>
public enum GitCommitType
{
	Normal,
	Reverse,
	Highlight,
}

/// <summary>A statement of a git graph.</summary>
public abstract class GitStatement
{
	/// <summary>
	/// The annotations above the statement, such as <c>%% @date 2027-02-01</c>, in source order. A write puts them above it again.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>
/// <c>commit</c> with any of <c>id:</c>, <c>msg:</c> or a bare string, <c>tag:</c> and <c>type:</c>, in any order. A
/// repeated <c>id:</c>, message or <c>type:</c> keeps the last, and each <c>tag:</c> adds a tag. A commit whose id is
/// missing or empty gets a random one. A commit with the id of an earlier commit takes its place.
/// </summary>
public sealed class GitCommit : GitStatement
{
	/// <summary>The text of <c>id:</c>, or <c>null</c> when the statement has none.</summary>
	public string? Id { get; set; }

	/// <summary>The text of the message, or <c>null</c> when the statement has none.</summary>
	public string? Message { get; set; }

	/// <summary>The texts of the <c>tag:</c> options, in order.</summary>
	public List<string> Tags { get; init; } = [];

	/// <summary>The <c>type:</c>, or <c>null</c> when the statement has none, which is <see cref="GitCommitType.Normal"/>.</summary>
	public GitCommitType? Type { get; set; }
}

/// <summary>
/// <c>branch name</c> with an optional <c>order: n</c>: a new branch at the current commit, which becomes the current
/// branch. The db refuses a name it has.
/// </summary>
public sealed class GitBranch : GitStatement
{
	public GitBranch(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		Name = name;
	}

	/// <summary>The name, a <c>REFERENCE</c> as written or the text of a <c>STRING</c>.</summary>
	public string Name { get; }

	/// <summary>
	/// The <c>order:</c>, which <c>parseInt</c> reads, so a long one is the nearest double, or <c>null</c> when the
	/// statement has none, which the parser reads as 0.
	/// </summary>
	public double? Order { get; set; }
}

/// <summary>
/// <c>merge name</c> with any of <c>id:</c>, <c>tag:</c> and <c>type:</c>: a merge commit of the named branch's head
/// into the current branch. The db refuses a merge of a branch into itself, from or to a branch without commits, of two
/// branches with the same head, and with the id of an earlier commit.
/// </summary>
public sealed class GitMerge : GitStatement
{
	public GitMerge(string branch)
	{
		ArgumentNullException.ThrowIfNull(branch);
		Branch = branch;
	}

	/// <summary>The name of the branch to merge.</summary>
	public string Branch { get; }

	/// <summary>The text of <c>id:</c>, or <c>null</c> when the statement has none.</summary>
	public string? Id { get; set; }

	/// <summary>The texts of the <c>tag:</c> options, in order. The db keeps them without <c>sanitizeText</c>.</summary>
	public List<string> Tags { get; init; } = [];

	/// <summary>The <c>type:</c>, or <c>null</c> when the statement has none.</summary>
	public GitCommitType? Type { get; set; }
}

/// <summary><c>checkout name</c> or <c>switch name</c>: the named branch becomes the current branch.</summary>
public sealed class GitCheckout : GitStatement
{
	public GitCheckout(string branch)
	{
		ArgumentNullException.ThrowIfNull(branch);
		Branch = branch;
	}

	/// <summary>The name of the branch.</summary>
	public string Branch { get; }
}

/// <summary>
/// <c>cherry-pick</c> with any of <c>id:</c>, <c>tag:</c> and <c>parent:</c>: a copy of the commit <see cref="Id"/>
/// names on the current branch. The db refuses an id it does not have, a commit of the current branch, a current branch
/// without commits, a merge commit without <see cref="Parent"/>, and a parent that is not one of the commit's.
/// </summary>
public sealed class GitCherryPick : GitStatement
{
	/// <summary>The text of <c>id:</c>, or <c>null</c> when the statement has none, which the db refuses.</summary>
	public string? Id { get; set; }

	/// <summary>The text of <c>parent:</c>, or <c>null</c> when the statement has none.</summary>
	public string? Parent { get; set; }

	/// <summary>
	/// The texts of the <c>tag:</c> options, in order. With none the commit gets the tag <c>cherry-pick:id</c>, and an
	/// empty one is dropped, so <c>tag:""</c> gives the commit no tag.
	/// </summary>
	public List<string> Tags { get; init; } = [];
}
