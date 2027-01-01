using InauguralSwim;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The layout of a git graph as <c>draw</c> in <c>gitGraphRenderer.ts</c> places it: the branches with their lines and
/// labels, the arrows between commits, each commit's bullet, label and tags in the order of their sequence numbers, and
/// the title, in the viewBox <c>setupGraphViewbox</c> gives their box.
/// </summary>
public sealed class GitLayout : DiagramLayout
{
	internal GitLayout(double width, double? height, SvgViewBox? viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The stops of the <c>linearGradient</c> written when the theme's <c>useGradient</c> is on, or <c>null</c>.</summary>
	internal (string Start, string Stop)? Gradient { get; init; }

	/// <summary>The flood colour of the drop shadow a redux theme's <c>neo</c> look defines, or <c>null</c> for none.</summary>
	internal string? DropShadow { get; init; }

	/// <summary>The branches of <c>drawBranches</c>, none when <c>showBranches</c> is off.</summary>
	internal IReadOnlyList<GitBranchPart> Branches { get; init; } = [];

	/// <summary>The arrows of <c>drawArrows</c>, in its order.</summary>
	internal IReadOnlyList<GitArrow> Arrows { get; init; } = [];

	/// <summary>The commits of the second <c>drawCommits</c>, in the order it draws them.</summary>
	internal IReadOnlyList<GitCommitPart> Commits { get; init; } = [];

	/// <summary>The title's <c>text</c>, or <c>null</c> when the diagram has none.</summary>
	internal GitTitle? Title { get; init; }

	/// <summary>The graph in the enhanced layout, or <c>null</c> in mermaid.js's. The other parts are empty with it.</summary>
	internal GitLaneDrawing? Enhanced { get; init; }
}

/// <summary>An axis-aligned box in user units.</summary>
internal readonly struct GitBox(double x, double y, double width, double height)
{
	public double X { get; init; } = x;

	public double Y { get; init; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double Right => X + Width;

	public double Bottom => Y + Height;

	public GitBox Offset(double dx, double dy) => this with { X = X + dx, Y = Y + dy };

	/// <summary>The box of this box's corners turned by <paramref name="degrees"/> about (<paramref name="cx"/>, <paramref name="cy"/>) and then moved, as <c>translate(tx, ty) rotate(degrees, cx, cy)</c> maps it.</summary>
	public GitBox Rotated(double degrees, double cx, double cy, double tx = 0, double ty = 0)
	{
		var radians = degrees * Math.PI / 180;
		var (sin, cos) = (JsMath.Sin(radians), JsMath.Cos(radians));
		var left = double.PositiveInfinity;
		var top = double.PositiveInfinity;
		var right = double.NegativeInfinity;
		var bottom = double.NegativeInfinity;
		foreach (var (px, py) in new[] { (X, Y), (Right, Y), (X, Bottom), (Right, Bottom) })
		{
			var dx = px - cx;
			var dy = py - cy;
			var x = cx + (dx * cos) - (dy * sin) + tx;
			var y = cy + (dx * sin) + (dy * cos) + ty;
			left = Math.Min(left, x);
			top = Math.Min(top, y);
			right = Math.Max(right, x);
			bottom = Math.Max(bottom, y);
		}

		return new GitBox(left, top, right - left, bottom - top);
	}
}

/// <summary>A box that grows by each box it is given, from none, as Chromium's <c>getBBox</c> of a group unites its children's.</summary>
internal struct GitBounds
{
	private bool _any;
	private double _left;
	private double _top;
	private double _right;
	private double _bottom;

	public readonly GitBox? Box => _any ? new GitBox(_left, _top, _right - _left, _bottom - _top) : null;

	public void Add(GitBox? box)
	{
		if (box is not { } b)
		{
			return;
		}

		if (!_any)
		{
			(_any, _left, _top, _right, _bottom) = (true, b.X, b.Y, b.Right, b.Bottom);
			return;
		}

		_left = Math.Min(_left, b.X);
		_top = Math.Min(_top, b.Y);
		_right = Math.Max(_right, b.Right);
		_bottom = Math.Max(_bottom, b.Bottom);
	}
}

/// <summary>
/// A branch of <c>drawBranches</c>: its dashed line, the background <c>rect</c> of its label and the label's
/// <c>g.branchLabel</c>, whose text has a <c>tspan</c> per row.
/// </summary>
internal sealed class GitBranchPart
{
	public required string Name { get; init; }

	/// <summary>
	/// The number of the classes <c>branchN</c>, <c>labelN</c> and <c>branch-labelN</c>, which is NaN when a redux
	/// theme's <c>THEME_COLOR_LIMIT</c> is 0 or not a number, as JavaScript's remainder gives it.
	/// </summary>
	public required double Color { get; init; }

	public required double X1 { get; init; }

	public required double Y1 { get; init; }

	public required double X2 { get; init; }

	public required double Y2 { get; init; }

	public required GitBox Background { get; init; }

	/// <summary>The corner radius of the background.</summary>
	public required double Radius { get; init; }

	/// <summary>The translate of the background, or <c>null</c> when it has none.</summary>
	public (double X, double Y)? BackgroundMove { get; init; }

	/// <summary>Whether the background carries <c>data-look="neo"</c>.</summary>
	public bool Neo { get; init; }

	/// <summary>The translate of the label's <c>g</c>.</summary>
	public required double LabelX { get; init; }

	public required double LabelY { get; init; }

	/// <summary>The text of each <c>tspan</c>, each at <c>x="0"</c> and <c>dy="1em"</c>.</summary>
	public required IReadOnlyList<string> Rows { get; init; }

	/// <summary>The box of the line.</summary>
	public GitBox LineBox => new(Math.Min(X1, X2), Math.Min(Y1, Y2), Math.Abs(X2 - X1), Math.Abs(Y2 - Y1));

	/// <summary>The box of the background and the label together.</summary>
	public required GitBox LabelBox { get; init; }
}

/// <summary>
/// An arrow of <c>drawArrow</c>: a path from the parent to the child that is straight, turns once with arcs of 20, or,
/// rerouted around commits between them, turns twice with arcs of 10.
/// </summary>
internal sealed class GitArrow
{
	/// <summary>
	/// The points of the path: <c>M</c> and <c>L</c> for a straight arrow; <c>M</c>, <c>L</c>, the arc's end and
	/// <c>L</c> for one turn; and <c>M</c>, <c>L</c>, an arc's end, <c>L</c>, an arc's end and <c>L</c> for two.
	/// </summary>
	public required IReadOnlyList<(double X, double Y)> Points { get; init; }

	/// <summary>The radius of the arcs.</summary>
	public double Radius { get; init; }

	/// <summary>The sweep flag of the first arc.</summary>
	public int Sweep1 { get; init; }

	/// <summary>The sweep flag of the second arc.</summary>
	public int Sweep2 { get; init; }

	/// <summary>The number of the class <c>arrowN</c>.</summary>
	public required int Color { get; init; }

	/// <summary>The drawn id of the parent the arrow leaves.</summary>
	public required string From { get; init; }

	/// <summary>The drawn id of the commit the arrow enters.</summary>
	public required string To { get; init; }

	public GitBox Box
	{
		get
		{
			var bounds = default(GitBounds);
			foreach (var (x, y) in Points)
			{
				bounds.Add(new GitBox(x, y, 0, 0));
			}

			return bounds.Box!.Value;
		}
	}
}

/// <summary>What a shape of a commit's bullet is.</summary>
internal enum GitShapeKind
{
	Circle,
	Rect,
	Line,
	Path,
}

/// <summary>
/// A shape of <c>drawCommitBullet</c>: a circle at (<see cref="X"/>, <see cref="Y"/>) of radius <see cref="Size"/>, a
/// square at (<see cref="X"/>, <see cref="Y"/>) of side <see cref="Size"/>, a line from (<see cref="X"/>, <see cref="Y"/>)
/// to (<see cref="X2"/>, <see cref="Y2"/>), or a reverse commit's cross of half width <see cref="Size"/> about
/// (<see cref="X"/>, <see cref="Y"/>).
/// </summary>
internal sealed class GitShape(GitShapeKind kind, string @class, double x, double y, double size, double x2 = 0, double y2 = 0)
{
	public GitShapeKind Kind { get; } = kind;

	public string Class { get; } = @class;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Size { get; } = size;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	/// <summary>The <c>fill</c> of a cherry-pick's inner circle or the <c>stroke</c> of its lines, or <c>null</c>.</summary>
	public string? Paint { get; init; }

	public GitBox Box => Kind switch
	{
		GitShapeKind.Circle => new GitBox(X - Size, Y - Size, 2 * Size, 2 * Size),
		GitShapeKind.Rect => new GitBox(X, Y, Size, Size),
		GitShapeKind.Line => new GitBox(Math.Min(X, X2), Math.Min(Y, Y2), Math.Abs(X2 - X), Math.Abs(Y2 - Y)),
		_ => new GitBox(X - Size, Y - Size, 2 * Size, 2 * Size),
	};
}

/// <summary>How a text or a background of a commit is turned.</summary>
internal enum GitTurn
{
	None,

	/// <summary><c>rotate(-45, x, y)</c> on the element.</summary>
	Rotate,

	/// <summary><c>translate(tx, ty) rotate(a, x, y)</c> on the element, with the comma of a tag's rotation.</summary>
	TranslateRotate,
}

/// <summary>A transform of <see cref="GitTurn"/>.</summary>
internal readonly struct GitTransform(GitTurn turn, double angle, double cx, double cy, double tx = 0, double ty = 0)
{
	public GitTurn Turn { get; } = turn;

	public double Angle { get; } = angle;

	public double Cx { get; } = cx;

	public double Cy { get; } = cy;

	public double Tx { get; } = tx;

	public double Ty { get; } = ty;

	public static readonly GitTransform None = default;

	public GitBox Apply(GitBox box) => Turn == GitTurn.None ? box : box.Rotated(Angle, Cx, Cy, Tx, Ty);
}

/// <summary>
/// A commit's label of <c>drawCommitLabel</c>: a <c>g</c> with the background <c>rect.commit-label-bkg</c> and the
/// <c>text.commit-label</c>, turned on the <c>g</c> for <c>LR</c> and on each child for <c>TB</c> and <c>BT</c>.
/// </summary>
internal sealed class GitCommitLabel
{
	public required string Text { get; init; }

	public required double TextX { get; init; }

	public required double TextY { get; init; }

	public required GitBox Background { get; init; }

	/// <summary>The transform of the <c>g</c>, whose rotation the renderer writes with the label's <c>pos</c>.</summary>
	public GitTransform Wrapper { get; init; }

	/// <summary>The transform of the background and of the text.</summary>
	public GitTransform Children { get; init; }

	/// <summary>The box of the label's <c>g</c>.</summary>
	public required GitBox Box { get; init; }
}

/// <summary>A tag of <c>drawCommitTags</c>: its <c>polygon</c>, the <c>circle</c> of its hole and its <c>text</c>.</summary>
internal sealed class GitTag
{
	public required string Text { get; init; }

	public required IReadOnlyList<ShapePoint> Points { get; init; }

	public required double HoleX { get; init; }

	public required double HoleY { get; init; }

	public required double TextX { get; init; }

	public required double TextY { get; init; }

	/// <summary>The transform of the polygon and the hole.</summary>
	public GitTransform Shape { get; init; }

	/// <summary>The transform of the text.</summary>
	public GitTransform TextTransform { get; init; }

	/// <summary>The box of the text and the polygon.</summary>
	public required GitBox Box { get; init; }

	/// <summary>The box of the hole.</summary>
	public required GitBox HoleBox { get; init; }
}

/// <summary>A commit as the second <c>drawCommits</c> draws it.</summary>
internal sealed class GitCommitPart
{
	/// <summary>The commit's index in <see cref="GitData.Commits"/>, which names its boxes.</summary>
	public required int Index { get; init; }

	public required string Id { get; init; }

	/// <summary>The number of the bullet's class <c>commitN</c>, as its class writes it.</summary>
	public string Color { get; init; } = "0";

	public required IReadOnlyList<GitShape> Bullet { get; init; }

	public GitCommitLabel? Label { get; init; }

	public required IReadOnlyList<GitTag> Tags { get; init; }
}

/// <summary>The title of <c>insertTitle</c>, centred on the box of everything before it.</summary>
internal sealed class GitTitle(string text, double x, double y, GitBox box)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public GitBox Box { get; } = box;
}
