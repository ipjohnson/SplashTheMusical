namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// A laid out Wardley map: the <c>g.wardley-map</c> that <c>draw</c> in <c>wardleyRenderer.ts</c> builds, as a tree of
/// shapes in the order <c>draw</c> appends them, and the colours of its three markers.
/// </summary>
public sealed class WardleyLayout : DiagramLayout
{
	internal WardleyLayout(double width, double height, bool useMaxWidth, WardleyGroup map, string? evolutionStroke, string? linkStroke)
		: base(width, useMaxWidth ? null : height)
	{
		ViewBox = new SvgViewBox(0, 0, width, height);
		Map = map;
		EvolutionStroke = evolutionStroke;
		LinkStroke = linkStroke;
	}

	internal WardleyGroup Map { get; }

	/// <summary>The fill of the trend arrow's marker, the theme's <c>evolutionStroke</c>.</summary>
	internal string? EvolutionStroke { get; }

	/// <summary>The fill of the link arrows' markers, the theme's <c>linkStroke</c>.</summary>
	internal string? LinkStroke { get; }
}

/// <summary>A shape of a <see cref="WardleyLayout"/>. A paint that is <c>null</c> is not written.</summary>
internal interface IWardleyShape
{
	/// <summary>
	/// The <see cref="WardleyAnimation"/> id of the element the shape draws: a node's group, a link's line or label, or
	/// an evolve's arrow. <c>null</c> for a shape of no element.
	/// </summary>
	string? Owner { get; }
}

/// <summary>A <c>g</c> and its children.</summary>
/// <param name="NodeId">The id of the node a <c>g.wardley-node</c> draws, which names its box. It is not written.</param>
internal sealed record WardleyGroup(string? Class, string? NodeId = null) : IWardleyShape
{
	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}

	public List<IWardleyShape> Children { get; } = [];

	/// <summary>The box of a node's shapes and label, which its scale is about, or <c>null</c> for another group.</summary>
	public Rendering.Shapes.ShapeBounds? Extent { get; set; }

	/// <summary>The box of a node's mark, its circle or square, or its label when it has neither, or <c>null</c> for another group.</summary>
	public Rendering.Shapes.ShapeBounds? Mark { get; set; }
}

/// <summary>The markers a line can name.</summary>
internal enum WardleyMarker
{
	None,

	/// <summary><c>arrow-ID</c>, the trend's arrow.</summary>
	Trend,

	/// <summary><c>link-arrow-end-ID</c>.</summary>
	LinkEnd,

	/// <summary><c>link-arrow-start-ID</c>.</summary>
	LinkStart,
}

internal sealed record WardleyLine(string? Class, double X1, double Y1, double X2, double Y2, string? Stroke, double StrokeWidth) : IWardleyShape
{
	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}

	public string? DashArray { get; init; }

	public double? Opacity { get; init; }

	public WardleyMarker MarkerStart { get; init; }

	public WardleyMarker MarkerEnd { get; init; }
}

internal sealed record WardleyCircle(string? Class, double Cx, double Cy, double R, string? Fill, string? Stroke, double StrokeWidth) : IWardleyShape
{
	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}
}

/// <summary>A <c>rect</c>, at the origin when <see cref="X"/> and <see cref="Y"/> are <c>null</c>.</summary>
internal sealed record WardleyRect(string? Class, double? X, double? Y, double Width, double Height, string? Fill) : IWardleyShape
{
	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}

	public string? Stroke { get; init; }

	public double? StrokeWidth { get; init; }

	/// <summary>The <c>rx</c> and <c>ry</c>, or <c>null</c> for none.</summary>
	public double? Radius { get; init; }
}

/// <summary>An accelerator's or deaccelerator's arrow: a closed path through <see cref="Points"/>.</summary>
internal sealed record WardleyArrowPath(IReadOnlyList<(double X, double Y)> Points, string? Fill, string? Stroke) : IWardleyShape
{
	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}
}

/// <summary>A <c>text</c> on one line, with the text the browser shows.</summary>
/// <param name="Rotation">The angle and centre of its <c>rotate</c> transform, or <c>null</c> for none.</param>
internal sealed record WardleyText(string? Class, double X, double Y, string Text, string? Fill, double FontSize) : IWardleyShape
{
	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}

	public string? FontWeight { get; init; }

	public string? Anchor { get; init; }

	public string? Baseline { get; init; }

	public (double Angle, double X, double Y)? Rotation { get; init; }
}
