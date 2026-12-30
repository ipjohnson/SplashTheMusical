namespace SplashTheMusical.Layout.Rough;

internal readonly struct RoughPoint(double x, double y)
{
	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>roughjs's <c>OpType</c>.</summary>
internal enum RoughOpKind
{
	Move,
	BCurveTo,
	LineTo,
}

/// <summary>
/// roughjs's <c>Op</c>. A <c>move</c> or a <c>lineTo</c> has the data <c>[x, y]</c>, and a <c>bcurveTo</c> the data
/// <c>[x1, y1, x2, y2, x, y]</c>, its two control points and its end.
/// </summary>
internal readonly struct RoughOp(RoughOpKind kind, double x1, double y1, double x2, double y2, double x, double y)
{
	public RoughOpKind Kind { get; } = kind;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	public double X { get; } = x;

	public double Y { get; } = y;

	public static RoughOp Move(double x, double y) => new(RoughOpKind.Move, 0, 0, 0, 0, x, y);

	public static RoughOp LineTo(double x, double y) => new(RoughOpKind.LineTo, 0, 0, 0, 0, x, y);

	public static RoughOp BCurveTo(double x1, double y1, double x2, double y2, double x, double y) => new(RoughOpKind.BCurveTo, x1, y1, x2, y2, x, y);

	/// <summary>The length of roughjs's <c>data</c> array.</summary>
	public int Count => Kind == RoughOpKind.BCurveTo ? 6 : 2;

	/// <summary>The value at an index of roughjs's <c>data</c> array.</summary>
	public double this[int index] => Kind == RoughOpKind.BCurveTo
		? index switch
		{
			0 => X1,
			1 => Y1,
			2 => X2,
			3 => Y2,
			4 => X,
			5 => Y,
			_ => throw new ArgumentOutOfRangeException(nameof(index)),
		}
		: index switch
		{
			0 => X,
			1 => Y,
			_ => throw new ArgumentOutOfRangeException(nameof(index)),
		};
}

/// <summary>roughjs's <c>OpSetType</c>.</summary>
internal enum RoughOpSetType
{
	Path,
	FillPath,
	FillSketch,

	/// <summary>
	/// STM's own, which roughjs does not have: a fill that is one line across a rectangle, <see cref="RoughRenderer.Band"/>,
	/// stroked as a <see cref="FillSketch"/> is and as wide as <see cref="RoughOpSet.Width"/>.
	/// </summary>
	FillBand,
}

/// <summary>roughjs's <c>OpSet</c>: the ops of one path.</summary>
internal sealed class RoughOpSet(RoughOpSetType type, List<RoughOp> ops)
{
	public RoughOpSetType Type { get; } = type;

	public List<RoughOp> Ops { get; } = ops;

	/// <summary>
	/// The stroke width of a <see cref="RoughOpSetType.FillBand"/>, which its move holds in <see cref="RoughOp.X1"/>, a
	/// number a move does not read, so the set is no larger. 0 for any other set, whose width its options give.
	/// </summary>
	public double Width => Type == RoughOpSetType.FillBand ? Ops[0].X1 : 0;
}

/// <summary>What <c>generateEllipseParams</c> gives: the angle between the ellipse's points and its radii with their random offsets.</summary>
internal readonly struct RoughEllipseParams(double increment, double rx, double ry)
{
	public double Increment { get; } = increment;

	public double Rx { get; } = rx;

	public double Ry { get; } = ry;
}

/// <summary>roughjs's <c>Drawable</c>: the generator's shape name, its op sets in drawing order, and the options it drew with.</summary>
internal sealed class RoughDrawable(string shape, List<RoughOpSet> sets, RoughOptions options)
{
	public string Shape { get; } = shape;

	public List<RoughOpSet> Sets { get; } = sets;

	public RoughOptions Options { get; } = options;
}
