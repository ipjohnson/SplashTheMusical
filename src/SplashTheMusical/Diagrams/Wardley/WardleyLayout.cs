namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// A laid out Wardley map: the <c>g.wardley-map</c> that <c>draw</c> in <c>wardleyRenderer.ts</c> builds, as a tree of
/// shapes in the order <c>draw</c> appends them, and the colours of its three markers.
/// </summary>
public sealed class WardleyLayout : DiagramLayout
{
	internal WardleyLayout(double top, double width, double height, bool useMaxWidth, WardleyGroup map, string? evolutionStroke, string? linkStroke)
		: base(width, useMaxWidth ? null : height - top)
	{
		ViewBox = new SvgViewBox(0, top, width, height - top);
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
internal sealed class WardleyGroup(string? cls, string? nodeId = null) : IWardleyShape
{
	public string? Class { get; } = cls;

	/// <summary>The id of the node a <c>g.wardley-node</c> draws, which names its box. It is not written.</summary>
	public string? NodeId { get; } = nodeId;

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

internal sealed class WardleyLine(string? cls, double x1, double y1, double x2, double y2, string? stroke, double strokeWidth) : IWardleyShape
{
	public string? Class { get; } = cls;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	public string? Stroke { get; } = stroke;

	public double StrokeWidth { get; } = strokeWidth;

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

internal sealed class WardleyCircle(string? cls, double cx, double cy, double r, string? fill, string? stroke, double strokeWidth) : IWardleyShape
{
	public string? Class { get; } = cls;

	public double Cx { get; } = cx;

	public double Cy { get; } = cy;

	public double R { get; } = r;

	public string? Fill { get; } = fill;

	public string? Stroke { get; } = stroke;

	public double StrokeWidth { get; } = strokeWidth;

	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}
}

/// <summary>A <c>rect</c>, at the origin when <see cref="X"/> and <see cref="Y"/> are <c>null</c>.</summary>
internal sealed class WardleyRect(string? cls, double? x, double? y, double width, double height, string? fill) : IWardleyShape
{
	public string? Class { get; } = cls;

	public double? X { get; } = x;

	public double? Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string? Fill { get; } = fill;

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
internal sealed class WardleyArrowPath(IReadOnlyList<(double X, double Y)> points, string? fill, string? stroke) : IWardleyShape
{
	public IReadOnlyList<(double X, double Y)> Points { get; } = points;

	public string? Fill { get; } = fill;

	public string? Stroke { get; } = stroke;

	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}
}

/// <summary>A <c>text</c> on one line, with the text the browser shows.</summary>
internal sealed class WardleyText(string? cls, double x, double y, string text, string? fill, double fontSize) : IWardleyShape
{
	public string? Class { get; } = cls;

	public double X { get; } = x;

	public double Y { get; } = y;

	public string Text { get; } = text;

	public string? Fill { get; } = fill;

	public double FontSize { get; } = fontSize;

	private readonly string? _owner;

	public string? Owner
	{
		get => _owner;
		init => _owner = value;
	}

	public string? FontWeight { get; init; }

	public string? Anchor { get; init; }

	public string? Baseline { get; init; }

	/// <summary>The angle and centre of its <c>rotate</c> transform, or <c>null</c> for none.</summary>
	public (double Angle, double X, double Y)? Rotation { get; init; }
}
