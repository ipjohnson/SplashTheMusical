using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>The kinds of commit of <c>commitType</c> in <c>gitGraphTypes.ts</c>, in its order.</summary>
internal enum GitCommitKind : byte
{
	Normal,
	Reverse,
	Highlight,
	Merge,
	CherryPick,
}

/// <summary>
/// A commit as <see cref="GitDb"/> keeps it: the statement that made it, its kind, its branch and the references of its
/// id and its parents. A reference is the index of a given id in <see cref="GitDb"/>'s ids, or the complement of the
/// commit's sequence number for an id the db generated, or <see cref="GitDb.None"/>.
/// </summary>
internal readonly struct GitDbCommit(int statement, GitCommitKind kind, int branch, int id, int parent, int otherParent)
{
	public int Statement { get; } = statement;

	public GitCommitKind Kind { get; } = kind;

	public int Branch { get; } = branch;

	public int Id { get; } = id;

	public int Parent { get; } = parent;

	public int OtherParent { get; } = otherParent;
}

/// <summary>
/// The state and actions of <c>gitGraphAst.ts</c> at mermaid 12.3.0 over pooled tables, so the parser runs them without
/// allocating. Each action takes a statement of the document and returns the message of the error the db throws, or
/// <c>null</c>.
/// </summary>
/// <remarks>
/// The db keys branches and commits by their text after <c>sanitizeText</c>, which <see cref="FlowchartLabels.Sanitized"/>
/// ports and which allocates only for text with a <c>&lt;</c>. A generated id is <c>seq-</c> and 7 random hexadecimal
/// digits, so no given id finds it. The db starts with the branch <see cref="MainBranch"/>: it reads
/// <c>mainBranchName</c> from the config before the front matter and directives are applied, so the oracle's db has
/// <c>main</c> whatever a document sets. A copy shares the tables, so pass it by reference.
/// </remarks>
internal struct GitDb : IDisposable
{
	public const string MainBranch = "main";

	/// <summary>The reference of no commit.</summary>
	public const int None = int.MinValue;

	private PooledStringTable _branches;
	private PooledInts _heads;
	private PooledStringTable _ids;
	private PooledInts _latest;
	private PooledList<GitDbCommit> _commits;
	private int _current;

	public static GitDb Start()
	{
		var db = new GitDb();
		db._branches.GetOrAdd(MainBranch);
		db._heads.Add(None);
		return db;
	}

	/// <summary>Every commit the db made, in the order of their sequence numbers, with those a later commit replaced.</summary>
	public readonly ReadOnlySpan<GitDbCommit> Commits => _commits.AsSpan();

	public readonly int BranchCount => _branches.Count;

	/// <summary>A branch's name after <c>sanitizeText</c>.</summary>
	public readonly string BranchName(int branch) => _branches[branch];

	/// <summary>Whether the db's map of commits still holds the commit of <paramref name="seq"/>, which a later commit of the same id replaces.</summary>
	public readonly bool IsKept(int seq) => _commits[seq].Id < 0 || _latest[_commits[seq].Id] == seq;

	/// <summary>The given id of a reference, after <c>sanitizeText</c>, or <c>null</c> for a generated one.</summary>
	public readonly string? IdOf(int reference) => reference >= 0 ? _ids[reference] : null;

	/// <summary>The sequence number of the commit the db's map gives for a reference.</summary>
	public readonly int Resolve(int reference) => reference >= 0 ? _latest[reference] : ~reference;

	public void Dispose()
	{
		_branches.Dispose();
		_heads.Dispose();
		_ids.Dispose();
		_latest.Dispose();
		_commits.Dispose();
	}

	/// <summary>Runs the statement at <paramref name="index"/>, and returns the db's error or <c>null</c>.</summary>
	public string? Apply(GitStatement statement, int index) =>
		statement switch
		{
			GitCommit commit => Commit(commit, index),
			GitBranch branch => Branch(branch),
			GitMerge merge => Merge(merge, index),
			GitCheckout checkout => Checkout(checkout.Branch),
			GitCherryPick cherryPick => CherryPick(cherryPick, index),
			_ => throw new ArgumentException($"A git graph has no statement {statement.GetType().Name}.", nameof(statement)),
		};

	private string? Commit(GitCommit commit, int index)
	{
		var id = commit.Id is null ? "" : FlowchartLabels.Sanitized(commit.Id);
		var kind = commit.Type switch
		{
			GitCommitType.Reverse => GitCommitKind.Reverse,
			GitCommitType.Highlight => GitCommitKind.Highlight,
			_ => GitCommitKind.Normal,
		};
		Add(index, kind, id, _heads[_current], None);
		return null;
	}

	private string? Branch(GitBranch branch)
	{
		var name = FlowchartLabels.Sanitized(branch.Name);
		if (_branches.TryGetIndex(name, out _))
		{
			return $"Trying to create an existing branch. (Help: Either use a new name if you want create a new branch or try using \"checkout {name}\")";
		}

		_branches.GetOrAdd(name);
		_heads.Add(_heads[_current]);
		_current = _branches.Count - 1;
		return null;
	}

	private string? Checkout(string branch)
	{
		var name = FlowchartLabels.Sanitized(branch);
		if (!_branches.TryGetIndex(name, out var index))
		{
			return $"Trying to checkout branch which is not yet created. (Help try using \"branch {name}\")";
		}

		_current = index;
		return null;
	}

	private string? Merge(GitMerge merge, int index)
	{
		var other = FlowchartLabels.Sanitized(merge.Branch);
		var id = merge.Id is { Length: > 0 } given ? FlowchartLabels.Sanitized(given) : "";
		var current = _heads[_current] is var head && head != None ? Resolve(head) : -1;
		var exists = _branches.TryGetIndex(other, out var otherBranch);
		var otherHead = exists ? _heads[otherBranch] : None;
		var otherCommit = otherHead != None ? Resolve(otherHead) : -1;
		if (current >= 0 && otherCommit >= 0 && _commits[current].Branch == otherBranch)
		{
			return $"Cannot merge branch '{other}' into itself.";
		}

		if (exists && otherBranch == _current)
		{
			return "Incorrect usage of \"merge\". Cannot merge a branch to itself";
		}

		if (current < 0)
		{
			return $"Incorrect usage of \"merge\". Current branch ({_branches[_current]})has no commits";
		}

		if (!exists)
		{
			return $"Incorrect usage of \"merge\". Branch to be merged ({other}) does not exist";
		}

		if (otherCommit < 0)
		{
			return $"Incorrect usage of \"merge\". Branch to be merged ({other}) has no commits";
		}

		if (current == otherCommit)
		{
			return "Incorrect usage of \"merge\". Both branches have same head";
		}

		if (id.Length > 0 && _ids.TryGetIndex(id, out _))
		{
			return $"Incorrect usage of \"merge\". Commit with id:{id} already exists, use different custom id";
		}

		Add(index, GitCommitKind.Merge, id, _heads[_current], otherHead);
		return null;
	}

	private string? CherryPick(GitCherryPick cherryPick, int index)
	{
		const string Missing = "Incorrect usage of \"cherryPick\". Source commit id should exist and provided";
		var id = cherryPick.Id is null ? "" : FlowchartLabels.Sanitized(cherryPick.Id);
		if (id.Length == 0 || !_ids.TryGetIndex(id, out var source))
		{
			return Missing;
		}

		var commit = _commits[_latest[source]];
		var parent = cherryPick.Parent is null ? "" : FlowchartLabels.Sanitized(cherryPick.Parent);
		if (parent.Length > 0 && IdOf(commit.Parent) != parent && IdOf(commit.OtherParent) != parent)
		{
			return "Invalid operation: The specified parent commit is not an immediate parent of the cherry-picked commit.";
		}

		if (commit.Kind == GitCommitKind.Merge && parent.Length == 0)
		{
			return "Incorrect usage of cherry-pick: If the source commit is a merge commit, an immediate parent commit must be specified.";
		}

		if (commit.Branch == _current)
		{
			return "Incorrect usage of \"cherryPick\". Source commit is already on current branch";
		}

		if (_heads[_current] == None)
		{
			return $"Incorrect usage of \"cherry-pick\". Current branch ({_branches[_current]})has no commits";
		}

		Add(index, GitCommitKind.CherryPick, "", _heads[_current], source);
		return null;
	}

	/// <summary>Adds a commit with a given id, or a generated one when <paramref name="id"/> is empty, as the current branch's head.</summary>
	private void Add(int statement, GitCommitKind kind, string id, int parent, int otherParent)
	{
		var seq = _commits.Count;
		int reference;
		if (id.Length == 0)
		{
			reference = ~seq;
		}
		else if (_ids.TryGetIndex(id, out reference))
		{
			_latest[reference] = seq;
		}
		else
		{
			reference = _ids.GetOrAdd(id);
			_latest.Add(seq);
		}

		_commits.Add(new GitDbCommit(statement, kind, _current, reference, parent, otherParent));
		_heads[_current] = reference;
	}
}
