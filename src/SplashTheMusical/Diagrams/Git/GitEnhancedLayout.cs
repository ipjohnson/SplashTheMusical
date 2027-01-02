using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>A git graph in the enhanced layout. Every place is on the canvas.</summary>
internal sealed class GitLaneDrawing(FrameLayout frame, GitColors colors, double cornerRadius, bool isUpright)
{
	public FrameLayout Frame { get; } = frame;

	public GitColors Colors { get; } = colors;

	/// <summary>The radius of the corners of a branch's name.</summary>
	public double CornerRadius { get; } = cornerRadius;

	/// <summary>Whether the lanes run from top to bottom or from bottom to top, with the texts at their right.</summary>
	public bool IsUpright { get; } = isUpright;

	/// <summary>The lines from commit to commit, those at the back first.</summary>
	public List<GitPath> Paths { get; } = [];

	public List<GitDot> Dots { get; } = [];

	/// <summary>The branches that are drawn, in the order they were made.</summary>
	public List<GitLane> Lanes { get; } = [];

	public List<GitBreak> Breaks { get; } = [];

	/// <summary>The boxes of the texts, with what each stands in, and of the words of the frame.</summary>
	public List<ShapeBounds> TextBoxes()
	{
		var boxes = new List<ShapeBounds>();
		foreach (var dot in Dots)
		{
			boxes.AddRange(dot.Parts.Boxes);
		}

		foreach (var lane in Lanes)
		{
			boxes.AddRange(lane.Parts.Boxes);
			foreach (var name in lane.Later)
			{
				boxes.Add(name.Box);
			}
		}

		foreach (var (_, x, y, width, height) in Frame.TextBoxes())
		{
			boxes.Add(new ShapeBounds(x, y, x + width, y + height));
		}

		return boxes;
	}
}

/// <summary>What stands at a commit beside its sign, or at the start of a branch.</summary>
internal sealed class GitParts
{
	/// <summary>The name of a branch, or <c>null</c> for a commit and when the names are off.</summary>
	public GitName? Name { get; set; }

	public List<GitChip> Chips { get; } = [];

	/// <summary>The numbers in the place of the labels and the notes that stand under the picture, each by its middle.</summary>
	public List<(int Number, double X, double Y)> Marks { get; } = [];

	/// <summary>The label and the date of a commit, or the sentence of a branch.</summary>
	public List<GitText> Texts { get; } = [];

	/// <summary>The notes that stand in the graph.</summary>
	public List<GitCard> Cards { get; } = [];

	/// <summary>The box of each part.</summary>
	public List<ShapeBounds> Boxes { get; } = [];

	public ShapeBounds Bounds()
	{
		var bounds = ShapeBounds.None;
		foreach (var box in Boxes)
		{
			bounds = bounds.Union(box);
		}

		return bounds;
	}
}

/// <summary>What the enhanced layout draws in, each as <c>#rrggbb</c>.</summary>
internal sealed class GitColors(DiagramTones tones, string background, string text, string quiet, List<GitBranchPaint> branches)
{
	public DiagramTones Tones { get; } = tones;

	public string Background { get; } = background;

	public string Text { get; } = text;

	/// <summary>A message under its commit's id, where a cherry-pick comes from, a date, a break and the signs of the legend.</summary>
	public string Quiet { get; } = quiet;

	/// <summary>The paints of the branches. After the last one they repeat from the second, so no branch looks like the main one.</summary>
	public List<GitBranchPaint> Branches { get; } = branches;

	public GitBranchPaint Of(GitHistoryBranch branch) => Branches[branch.Index < Branches.Count ? branch.Index : 1 + ((branch.Index - 1) % (Branches.Count - 1))];
}

/// <summary>The paint of a branch.</summary>
internal sealed class GitBranchPaint(string line, string fill, string text)
{
	public string Line { get; } = line;

	/// <summary>The fill under the name.</summary>
	public string Fill { get; } = fill;

	public string Text { get; } = text;
}

/// <summary>A line with round corners. One that goes on in another row has a run in each.</summary>
/// <param name="owner">
/// The id of <see cref="GitAnimation.ArrowId"/>. For the start of a branch it is the one of its first commit, or of
/// <see cref="GitAnimation.BranchId"/> when it has none.
/// </param>
internal sealed class GitPath(GitLinkKind kind, string owner, bool isStart, List<List<(double X, double Y)>> runs, string color)
{
	public GitLinkKind Kind { get; } = kind;

	public string Owner { get; } = owner;

	/// <summary>Whether the line is the start of a branch and no arrow.</summary>
	public bool IsStart { get; } = isStart;

	public List<List<(double X, double Y)>> Runs { get; } = runs;

	/// <summary>
	/// The arrow heads at the right of the rows, where the line goes on in the next one. Two lines on one lane share theirs,
	/// and the second one draws it only in an animation, where the first may not show.
	/// </summary>
	public List<(double X, double Y, bool IsShared)> Onward { get; } = [];

	public string Color { get; } = color;
}

/// <summary>The sign of a commit.</summary>
internal enum GitSign
{
	Commit,
	Merge,
	CherryPick,
	Highlight,

	/// <summary>A merge with <c>type: HIGHLIGHT</c>.</summary>
	HighlightMerge,
	Reverse,
}

/// <summary>A commit, by the middle of its sign, with what stands at it.</summary>
internal sealed class GitDot(string id, GitSign sign, double x, double y, string color)
{
	public string Id { get; } = id;

	public GitSign Sign { get; } = sign;

	public double X { get; } = x;

	public double Y { get; } = y;

	public string Color { get; } = color;

	public GitParts Parts { get; } = new();
}

/// <summary>A branch, with what stands at its start.</summary>
/// <param name="id">The id of <see cref="GitAnimation.BranchId"/>.</param>
/// <param name="line">The box of the line of its lane, over every row it is in.</param>
internal sealed class GitLane(string id, ShapeBounds line)
{
	public string Id { get; } = id;

	public ShapeBounds Line { get; } = line;

	public GitParts Parts { get; } = new();

	public List<GitDot> Dots { get; } = [];

	/// <summary>The name again in each row the lane goes on in.</summary>
	public List<GitName> Later { get; } = [];
}

/// <summary>The name of a branch.</summary>
internal sealed class GitName(List<string> lines, ShapeBounds box, GitBranchPaint paint)
{
	public List<string> Lines { get; } = lines;

	public ShapeBounds Box { get; } = box;

	public GitBranchPaint Paint { get; } = paint;
}

/// <summary>A tag.</summary>
internal sealed class GitChip(List<string> lines, ShapeBounds box)
{
	public List<string> Lines { get; } = lines;

	public ShapeBounds Box { get; } = box;
}

internal enum GitTextKind
{
	/// <summary>The id and the message of a commit.</summary>
	Label,
	Date,

	/// <summary>What a branch is for.</summary>
	About,

	/// <summary>The time that a break leaves out.</summary>
	Break,
}

/// <summary>Lines around a middle height, which start at <see cref="X"/> or are centred there.</summary>
internal sealed class GitText(GitTextKind kind, List<string> lines, double x, double middle, bool isCentred)
{
	public GitTextKind Kind { get; } = kind;

	public List<string> Lines { get; } = lines;

	/// <summary>The number of the first line of a label that is quiet.</summary>
	public int QuietFrom { get; init; } = int.MaxValue;

	public double X { get; } = x;

	public double Middle { get; } = middle;

	public bool IsCentred { get; } = isCentred;
}

/// <summary>A note beside its commit or its branch.</summary>
internal sealed class GitCard(List<string> heading, List<string> lines, ShapeBounds box)
{
	public List<string> Heading { get; } = heading;

	public List<string> Lines { get; } = lines;

	public ShapeBounds Box { get; } = box;
}

/// <summary>A break through the lanes of a row, by the two ends of its middle line, with its words.</summary>
/// <param name="commit">The id of the commit after it, which it comes with.</param>
internal sealed class GitBreak(string commit, (double X, double Y) from, (double X, double Y) to, GitText words)
{
	public string Commit { get; } = commit;

	public (double X, double Y) From { get; } = from;

	public (double X, double Y) To { get; } = to;

	public GitText Words { get; } = words;
}
