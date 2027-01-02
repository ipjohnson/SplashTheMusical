using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>A git graph in the enhanced layout. Every place is on the canvas.</summary>
internal sealed class GitLaneDrawing(FrameLayout frame, GitColors colors, double cornerRadius)
{
	public FrameLayout Frame { get; } = frame;

	public GitColors Colors { get; } = colors;

	/// <summary>The radius of the corners of a branch's name.</summary>
	public double CornerRadius { get; } = cornerRadius;

	/// <summary>The lines from commit to commit, those at the back first. One that goes on in another row has a path in each.</summary>
	public List<GitPath> Paths { get; } = [];

	/// <summary>The arrow heads at the right of a row, where a line goes on in the next one.</summary>
	public List<(double X, double Y, string Color)> Onward { get; } = [];

	public List<GitDot> Dots { get; } = [];

	public List<GitName> Names { get; } = [];

	public List<GitChip> Chips { get; } = [];

	/// <summary>The numbers in the place of the labels and the notes that stand under the picture, each by its middle.</summary>
	public List<(int Number, double X, double Y)> Marks { get; } = [];

	/// <summary>The labels and the dates of the commits, the sentences of the branches and the words of the breaks.</summary>
	public List<GitText> Texts { get; } = [];

	/// <summary>The notes that stand in the graph.</summary>
	public List<GitCard> Cards { get; } = [];

	public List<GitBreak> Breaks { get; } = [];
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

/// <summary>A line with round corners.</summary>
/// <param name="id">The id of <see cref="GitAnimation.ArrowId"/>, or <c>null</c> for the start of a branch without commits.</param>
internal sealed class GitPath(GitLinkKind kind, string? id, List<(double X, double Y)> points, string color)
{
	public GitLinkKind Kind { get; } = kind;

	public string? Id { get; } = id;

	public List<(double X, double Y)> Points { get; } = points;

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

/// <summary>A commit, by the middle of its sign.</summary>
internal sealed class GitDot(string id, GitSign sign, double x, double y, string color)
{
	public string Id { get; } = id;

	public GitSign Sign { get; } = sign;

	public double X { get; } = x;

	public double Y { get; } = y;

	public string Color { get; } = color;
}

/// <summary>The name of a branch at the start of its lane, and again where the lane goes on in another row.</summary>
internal sealed class GitName(string id, List<string> lines, ShapeBounds box, GitBranchPaint paint)
{
	/// <summary>The id of <see cref="GitAnimation.BranchId"/>.</summary>
	public string Id { get; } = id;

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

/// <summary>A break through the lanes of a row, by the two ends of its middle line.</summary>
internal sealed class GitBreak((double X, double Y) from, (double X, double Y) to)
{
	public (double X, double Y) From { get; } = from;

	public (double X, double Y) To { get; } = to;
}
