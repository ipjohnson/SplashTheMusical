using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>A branch of a <see cref="GitHistory"/>: where it starts, how long its lane is its own, and the lane.</summary>
internal sealed class GitHistoryBranch(string name, int index, double order)
{
	public string Name { get; } = name;

	/// <summary>The number of the branch in the order the branches were made.</summary>
	public int Index { get; } = index;

	public double Order { get; } = order;

	/// <summary>The branch this one starts from, or <c>null</c> for one that starts from no commit.</summary>
	public GitHistoryBranch? From => FromCommit?.Branch;

	/// <summary>The commit of <see cref="From"/> this branch starts at.</summary>
	public GitHistoryCommit? FromCommit { get; set; }

	/// <summary>The rank of <see cref="FromCommit"/>, or -1.</summary>
	public int FromRank => FromCommit?.Rank ?? -1;

	/// <summary>What the annotations above the <c>branch</c> say, and the notes above each <c>checkout</c> of it.</summary>
	public GitDetails Details { get; } = new();

	/// <summary>The commits of the branch that are drawn, in order.</summary>
	public List<GitHistoryCommit> Commits { get; } = [];

	/// <summary>The steps the branch starts and ends at, as <see cref="GitHistory.Before"/> and the others number them.</summary>
	public int Start { get; set; }

	public int End { get; set; }

	/// <summary>Whether the last commit of the branch was merged, so another branch may have the lane after <see cref="End"/>.</summary>
	public bool IsFinished { get; set; }

	/// <summary>The number of the lane, or -1 for a branch that is not drawn.</summary>
	public int Lane { get; set; } = -1;
}

/// <summary>A commit that is drawn.</summary>
internal sealed class GitHistoryCommit(GitDataCommit data, GitHistoryBranch branch, int index)
{
	public GitDataCommit Data { get; } = data;

	public GitHistoryBranch Branch { get; } = branch;

	/// <summary>The number of the commit in <see cref="GitHistory.Commits"/>.</summary>
	public int Index { get; } = index;

	/// <summary>The place of the commit along the graph. With <c>parallelCommits</c> several commits share one.</summary>
	public int Rank { get; set; }

	public GitDetails Details { get; } = new();

	/// <summary>
	/// When the commit stands on the scale of a graph that has one: at its date, or at the time of a commit before it in the
	/// graph that is later.
	/// </summary>
	public double Time { get; set; }

	/// <summary>The id and the parent that a cherry-pick without a <c>tag:</c> names.</summary>
	public (string Id, string? Parent)? Picked { get; set; }
}

internal enum GitLinkKind
{
	/// <summary>From a commit to the next one of its branch.</summary>
	Lane,

	/// <summary>From a commit to the first one of another branch.</summary>
	Fork,
	Merge,
	CherryPick,
}

/// <summary>A line from a commit to one that comes after it.</summary>
internal sealed class GitLink(GitLinkKind kind, GitHistoryCommit from, GitHistoryCommit to, GitHistoryBranch via)
{
	public GitLinkKind Kind { get; } = kind;

	public GitHistoryCommit From { get; } = from;

	public GitHistoryCommit To { get; } = to;

	/// <summary>The branch that gives the line its colour, and a merge the lane it runs on.</summary>
	public GitHistoryBranch Via { get; } = via;

	/// <summary>
	/// Whether the line runs between two lanes, because the lane of <see cref="Via"/> has other commits before
	/// <see cref="To"/>.
	/// </summary>
	public bool HasTrack { get; set; }

	/// <summary>The lane that the track is over, or the number of lanes for one under the last.</summary>
	public int Gap { get; set; }

	/// <summary>The number of the track in its gap.</summary>
	public int Track { get; set; }
}

/// <summary>
/// The branches, the commits and the links of a git graph as its statements made them, with a lane for each branch. A
/// branch starts at the commit it was made from. One whose last commit was merged frees its lane.
/// </summary>
/// <remarks>
/// A commit with the id of an earlier one takes its place, as in <see cref="GitData"/>, so the earlier one is not drawn.
/// A line that would start at it starts at the last commit before it that is drawn.
/// When every commit has a <c>@date</c>, the ranks follow the dates and not the source.
/// </remarks>
internal sealed class GitHistory
{
	private readonly Dictionary<string, GitHistoryBranch> _byName = new(StringComparer.Ordinal);

	/// <summary>The branch and the rank of each commit that a statement made, with those that are not drawn.</summary>
	private readonly List<(GitHistoryBranch Branch, int Rank)> _made = [];

	/// <summary>The number of each branch's last commit, or -1.</summary>
	private readonly List<int> _heads = [];

	/// <summary>The number of the last commit of each branch that was merged.</summary>
	private readonly List<int> _merged = [];
	private readonly Dictionary<int, GitHistoryCommit> _drawn = [];

	public List<GitHistoryBranch> Branches { get; } = [];

	/// <summary>The commits that are drawn, in the order of the source.</summary>
	public List<GitHistoryCommit> Commits { get; } = [];

	/// <summary>The links of a commit before those of the next one.</summary>
	public List<GitLink> Links { get; } = [];

	public int Ranks { get; private set; }

	/// <summary>The time of each rank, or <c>null</c> when a commit has no date.</summary>
	public List<double>? Times { get; private set; }

	/// <summary>The notes above a commit that is not drawn, because a later one took its place.</summary>
	public List<FrameNote> LooseNotes { get; } = [];

	public int Lanes { get; private set; }

	/// <summary>The step between the commits of the rank before and those of <paramref name="rank"/>, where the merges into them stand.</summary>
	public static int Before(int rank) => 3 * rank;

	public static int At(int rank) => (3 * rank) + 1;

	/// <summary>The step after the commits of <paramref name="rank"/>, where the branches that start at them stand.</summary>
	public static int After(int rank) => (3 * rank) + 2;

	/// <param name="document">A document that <see cref="GitData.Build"/> does not refuse.</param>
	public static GitHistory Of(GitDocument document, GitGraphDiagramConfig config, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(config);
		var data = GitData.Build(document);
		var history = new GitHistory();
		history.Replay(document, data, config, checkpoint);
		history.PlaceLanes(config.ShowBranches ?? true, checkpoint);
		history.PlaceTracks(checkpoint);
		return history;
	}

	private void Replay(GitDocument document, GitData data, GitGraphDiagramConfig config, Checkpoint checkpoint)
	{
		var kept = new Dictionary<int, GitDataCommit>();
		foreach (var commit in data.Commits)
		{
			kept[commit.Seq] = commit;
		}

		var parallel = config.ParallelCommits ?? false;
		var ids = new Dictionary<string, int>(StringComparer.Ordinal);
		var current = AddBranch(data.Branches[0].Name, config.MainBranchOrder ?? 0);
		current.Details.ReadAbout(document.DiagramAnnotations);
		foreach (var statement in document.Statements)
		{
			checkpoint.Check();
			if (statement is GitBranch branch)
			{
				var head = _heads[current.Index];
				current = AddBranch(FlowchartLabels.Sanitized(branch.Name), branch.Order ?? 0);
				_heads[current.Index] = head;
				current.FromCommit = Drawn(head);
				current.Details.Read(branch.Annotations);
				continue;
			}

			if (statement is GitCheckout checkout)
			{
				current = _byName[FlowchartLabels.Sanitized(checkout.Branch)];
				current.Details.Read(checkout.Annotations);
				continue;
			}

			var number = _made.Count;
			var parent = _heads[current.Index];
			var via = statement is GitMerge merge ? _byName[FlowchartLabels.Sanitized(merge.Branch)] : null;
			var pick = statement as GitCherryPick;
			var other = via is not null ? _heads[via.Index] : pick is not null ? ids[FlowchartLabels.Sanitized(pick.Id!)] : -1;
			var rank = parallel ? Math.Max(RankOf(parent), RankOf(other)) + 1 : number;
			_made.Add((current, rank));
			_heads[current.Index] = number;
			if (via is not null)
			{
				_merged[via.Index] = other;
			}

			var id = statement switch
			{
				GitCommit c => c.Id,
				GitMerge m => m.Id,
				_ => null,
			};
			if (id is { Length: > 0 } && FlowchartLabels.Sanitized(id) is { Length: > 0 } given)
			{
				ids[given] = number;
			}

			if (kept.TryGetValue(number, out var drawn))
			{
				var commit = new GitHistoryCommit(drawn, current, Commits.Count)
				{
					Rank = rank,
					Picked = pick is not null && pick.Tags.Count == 0 ? (pick.Id!, pick.Parent is { Length: > 0 } of ? of : null) : null,
				};
				commit.Details.Read(statement.Annotations);
				AddCommit(commit, number, parent, other, via);
			}
			else
			{
				var replaced = new GitDetails();
				replaced.Read(statement.Annotations);
				LooseNotes.AddRange(replaced.Notes);
			}
		}

		var hasScale = OrderByDate(parallel);
		CloseRanks();
		if (hasScale)
		{
			var times = new double[Ranks];
			foreach (var commit in Commits)
			{
				times[commit.Rank] = commit.Time;
			}

			Times = [.. times];
		}
	}

	private GitHistoryBranch AddBranch(string name, double order)
	{
		var branch = new GitHistoryBranch(name, Branches.Count, order);
		Branches.Add(branch);
		_byName[name] = branch;
		_heads.Add(-1);
		_merged.Add(-1);
		return branch;
	}

	private int RankOf(int number) => number < 0 ? -1 : _made[number].Rank;

	/// <summary>The commit <paramref name="number"/>, or the last one before it, back through the starts of the branches, that is drawn.</summary>
	private GitHistoryCommit? Drawn(int number)
	{
		if (number < 0)
		{
			return null;
		}

		if (_drawn.TryGetValue(number, out var commit))
		{
			return commit;
		}

		for (var branch = _made[number].Branch; branch is not null; branch = branch.From)
		{
			for (var i = branch.Commits.Count - 1; i >= 0; i--)
			{
				// A branch goes on after another one starts at it, so only what it had then counts.
				if (branch.Commits[i].Data.Seq < number)
				{
					return branch.Commits[i];
				}
			}
		}

		return null;
	}

	private void AddCommit(GitHistoryCommit commit, int number, int parent, int other, GitHistoryBranch? via)
	{
		var branch = commit.Branch;
		if (branch.Commits.Count > 0)
		{
			Links.Add(new GitLink(GitLinkKind.Lane, branch.Commits[^1], commit, branch));
		}
		else if (Drawn(parent) is { } start && start.Branch != branch)
		{
			Links.Add(new GitLink(GitLinkKind.Fork, start, commit, branch));
		}

		if (Drawn(other) is { } from)
		{
			var lane = via ?? from.Branch;
			Links.Add(new GitLink(via is null ? GitLinkKind.CherryPick : GitLinkKind.Merge, from, commit, lane));
		}

		branch.Commits.Add(commit);
		Commits.Add(commit);
		_drawn[number] = commit;
	}

	/// <summary>
	/// Ranks the commits by their dates when each has one. A commit never stands before one that a line leads from to it, so
	/// one with an earlier date has the time of that one and stands right after it. With <paramref name="isParallel"/> those of
	/// one time share a rank where no line leads from one to the other.
	/// </summary>
	private bool OrderByDate(bool isParallel)
	{
		foreach (var commit in Commits)
		{
			if (commit.Details.Date is null)
			{
				return false;
			}
		}

		// The latest time on each day, which a date without a time takes. So the commits of one day stay in order.
		var latest = new Dictionary<int, double>();
		var depths = new int[Commits.Count];
		var next = 0;
		foreach (var commit in Commits)
		{
			var date = commit.Details.Date!;
			var time = date.HasTime ? date.Time : Math.Max(date.Time, latest.GetValueOrDefault((int)JsDate.Day(date.Time), date.Time));
			var first = next;
			for (; next < Links.Count && Links[next].To == commit; next++)
			{
				time = Math.Max(time, Links[next].From.Time);
			}

			for (var i = first; i < next; i++)
			{
				if (Links[i].From.Time == time)
				{
					depths[commit.Index] = Math.Max(depths[commit.Index], depths[Links[i].From.Index] + 1);
				}
			}

			commit.Time = time;
			var day = (int)JsDate.Day(time);
			latest[day] = Math.Max(time, latest.GetValueOrDefault(day, time));
		}

		var order = new List<GitHistoryCommit>(Commits);
		order.Sort((a, b) =>
			a.Time != b.Time ? a.Time.CompareTo(b.Time)
			: isParallel && depths[a.Index] != depths[b.Index] ? depths[a.Index].CompareTo(depths[b.Index])
			: a.Index.CompareTo(b.Index));
		for (var i = 0; i < order.Count; i++)
		{
			var isBeside = isParallel && i > 0 && order[i].Time == order[i - 1].Time && depths[order[i].Index] == depths[order[i - 1].Index];
			order[i].Rank = isBeside ? order[i - 1].Rank : i;
		}

		return order.Count > 0;
	}

	/// <summary>Numbers the ranks again without those that have no commit left.</summary>
	private void CloseRanks()
	{
		var used = new List<int>();
		foreach (var commit in Commits)
		{
			used.Add(commit.Rank);
		}

		used.Sort();
		var numbers = new Dictionary<int, int>();
		foreach (var rank in used)
		{
			if (!numbers.ContainsKey(rank))
			{
				numbers[rank] = numbers.Count;
			}
		}

		foreach (var commit in Commits)
		{
			commit.Rank = numbers[commit.Rank];
		}

		foreach (var link in Links)
		{
			link.HasTrack = link.Kind switch
			{
				GitLinkKind.CherryPick => link.From.Rank + 1 < link.To.Rank,
				GitLinkKind.Merge => HasCommitBetween(link.Via, link.From.Rank, link.To.Rank),
				_ => false,
			};
		}

		Ranks = Math.Max(1, numbers.Count);
	}

	private static bool HasCommitBetween(GitHistoryBranch branch, int from, int to)
	{
		for (var i = branch.Commits.Count - 1; i >= 0 && branch.Commits[i].Rank > from; i--)
		{
			if (branch.Commits[i].Rank < to)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Gives each branch the highest lane that is free while it lasts, under every branch of a lower <c>order:</c> that it
	/// stands beside.
	/// </summary>
	private void PlaceLanes(bool showBranches, Checkpoint checkpoint)
	{
		var branches = new List<GitHistoryBranch>();
		foreach (var branch in Branches)
		{
			branch.Start = branch.From is not null ? After(branch.FromRank) : Before(branch.Commits.Count > 0 ? branch.Commits[0].Rank : 0);
			branch.End = branch.Commits.Count > 0 ? At(branch.Commits[^1].Rank) : branch.Start;
			branch.IsFinished = _merged[branch.Index] >= 0 && _merged[branch.Index] == _heads[branch.Index];
			branches.Add(branch);
		}

		var used = new HashSet<int>();
		foreach (var link in Links)
		{
			if (link.Kind == GitLinkKind.Merge && !link.HasTrack)
			{
				link.Via.End = Math.Max(link.Via.End, Before(link.To.Rank));
				used.Add(link.Via.Index);
			}
		}

		branches.Sort(static (a, b) => a.Order.CompareTo(b.Order) is var order && order != 0 ? order : a.Index.CompareTo(b.Index));
		var placed = new List<GitHistoryBranch>();
		foreach (var branch in branches)
		{
			var hasWords = branch.Details.About is not null || branch.Details.Notes.Count > 0;
			if (!showBranches && !hasWords && branch.Commits.Count == 0 && !used.Contains(branch.Index))
			{
				continue;
			}

			checkpoint.Check();
			var least = 0;
			var taken = new HashSet<int>();
			foreach (var other in placed)
			{
				if (branch.Start <= LastOf(other) && other.Start <= LastOf(branch))
				{
					taken.Add(other.Lane);
					least = other.Order < branch.Order ? Math.Max(least, other.Lane + 1) : least;
				}
			}

			while (taken.Contains(least))
			{
				least++;
			}

			branch.Lane = least;
			placed.Add(branch);
			Lanes = Math.Max(Lanes, least + 1);
		}
	}

	private static int LastOf(GitHistoryBranch branch) => branch.IsFinished ? branch.End : int.MaxValue;

	/// <summary>Gives each link with a track a place beside the lane it goes to, apart from the others there.</summary>
	private void PlaceTracks(Checkpoint checkpoint)
	{
		var placed = new List<GitLink>();
		foreach (var link in Links)
		{
			if (!link.HasTrack)
			{
				continue;
			}

			checkpoint.Check();
			link.Gap = link.From.Branch.Lane < link.To.Branch.Lane ? link.To.Branch.Lane : link.To.Branch.Lane + 1;
			var taken = new HashSet<int>();
			foreach (var other in placed)
			{
				if (other.Gap == link.Gap && other.From.Rank < link.To.Rank && link.From.Rank < other.To.Rank)
				{
					taken.Add(other.Track);
				}
			}

			while (taken.Contains(link.Track))
			{
				link.Track++;
			}

			placed.Add(link);
		}
	}
}
