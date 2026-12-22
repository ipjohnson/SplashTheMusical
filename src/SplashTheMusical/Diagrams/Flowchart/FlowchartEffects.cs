using InauguralSwim;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The shadows and sheens of <see cref="LookOptions.Shadow"/> and <see cref="LookOptions.Sheen"/>. Both are drawn as
/// copies of a node's outline, with no filter, so the attribute output draws them as the stylesheet output does.
/// </summary>
internal static class FlowchartEffects
{
	/// <summary>The class of the group of a node's shadow.</summary>
	public const string ShadowClass = "stm-shadow";

	/// <summary>The class of the group of the glow under a node of the class <c>active</c>.</summary>
	public const string GlowClass = "stm-glow";

	/// <summary>
	/// The class of the group of every node's shadow, written before the nodes where <see cref="ShadowOverlapsANode"/>
	/// holds.
	/// </summary>
	public const string ShadowsClass = "stm-shadows";

	/// <summary>The vertical gradient a sheen fills with.</summary>
	public static void WriteSheenGradient(SvgWriter svg, string svgId, LookSheen sheen)
	{
		svg.StartElement("linearGradient");
		svg.WriteAttribute("id", svgId + MermaidStylesheet.SheenSuffix);
		svg.WriteAttribute("gradientUnits", "objectBoundingBox");
		svg.WriteAttribute("x1", "0%");
		svg.WriteAttribute("y1", "0%");
		svg.WriteAttribute("x2", "0%");
		svg.WriteAttribute("y2", "100%");
		foreach (var (offset, color, opacity) in new[] { ("0%", sheen.Color, sheen.TopOpacity), ("100%", sheen.BottomColor ?? sheen.Color, sheen.BottomOpacity) })
		{
			svg.StartElement("stop");
			svg.WriteAttribute("offset", offset);
			svg.WriteAttribute("stop-color", color);
			svg.WriteAttribute("stop-opacity", opacity);
			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>
	/// A group of the shadows of the drawing's nodes, written before the nodes, so a shadow that reaches past its node
	/// is drawn under every node. Each node's shadow is in the node's layer and, with <paramref name="animation"/>, in a
	/// group of the node's animated classes, so the node's tracks show and move it with the node.
	/// </summary>
	public static void WriteShadows(SvgWriter svg, FlowchartDrawing drawing, FlowchartStyle style, LookShadow shadow, AnimationStylesheet? animation = null)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", ShadowsClass);
		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is not null || node.IsDummy || node.Geometry is null)
			{
				continue;
			}

			svg.BeginLayer(node.Id);
			var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(node.Id));
			WriteShadow(svg, node, style, shadow, apart: true, centred: animated);
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
		}

		svg.EndElement();
	}

	/// <summary>
	/// The shadow of one node, or its glow when it is of the class <c>active</c>. A shadow <paramref name="apart"/> from
	/// its node, in <see cref="WriteShadows"/>' group, is left out of the box its node's scale is about.
	/// <paramref name="centred"/> first writes an unpainted rect around the node's box, grown by the shadow's offset on
	/// each side, so the group of the node's classes it is in has the node's centre, and a <c>scale</c> moves the shadow
	/// with the node in the stylesheet output as it does in the layered output, where every layer of an element scales
	/// about one centre.
	/// </summary>
	public static void WriteShadow(SvgWriter svg, FlowchartNodeDrawing node, FlowchartStyle style, LookShadow shadow, bool apart = false, bool centred = false)
	{
		if (node.Geometry is not { } geometry)
		{
			return;
		}

		var outlines = Outlines(geometry);
		if (outlines.Count == 0)
		{
			return;
		}

		var glow = shadow.ActiveColor is not null && HasClass(node.Classes, "active");
		if (centred && !geometry.Bounds.IsEmpty)
		{
			var (dx, dy) = glow ? (0.0, 0.0) : (Math.Abs(shadow.OffsetX), Math.Abs(shadow.OffsetY));
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.X, node.X + geometry.Bounds.MinX - dx);
			svg.WriteAttribute(SvgName.Y, node.Y + geometry.Bounds.MinY - dy);
			svg.WriteAttribute(SvgName.Width, geometry.Bounds.Width + (2 * dx));
			svg.WriteAttribute(SvgName.Height, geometry.Bounds.Height + (2 * dy));
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, "none");
			svg.EndElement();
		}

		if (glow)
		{
			WriteLayers(svg, GlowClass, outlines, style.CornerRadius, node.X, node.Y, shadow.ActiveBlur, shadow.ActiveColor!, shadow.ActiveOpacity, apart);
		}
		else
		{
			WriteLayers(svg, ShadowClass, outlines, style.CornerRadius, node.X + shadow.OffsetX, node.Y + shadow.OffsetY, shadow.Blur, shadow.Color, shadow.Opacity, apart);
		}
	}

	/// <summary>
	/// Whether a node's shadow or glow may reach what a node or nested drawing written before it draws, by the boxes
	/// <see cref="Extent"/> gives. A drawing where none does draws each shadow just before its node, in the node's group,
	/// and draws the same picture as with every shadow before every node.
	/// </summary>
	public static bool ShadowOverlapsANode(FlowchartDrawing drawing, LookShadow shadow)
	{
		var nodes = drawing.Nodes;
		ShapeBounds[]? earlier = null;
		for (var k = 0; k < nodes.Count; k++)
		{
			if (Cast(nodes[k], shadow) is not { IsEmpty: false } cast)
			{
				continue;
			}

			if (earlier is null)
			{
				earlier = new ShapeBounds[nodes.Count];
				for (var i = 0; i < nodes.Count; i++)
				{
					earlier[i] = Extent(nodes[i], shadow);
				}
			}

			for (var j = 0; j < k; j++)
			{
				if (Overlap(cast, earlier[j]))
				{
					return true;
				}
			}
		}

		return false;
	}

	// The stylesheet output draws a label's text in the font its CSS names, which the render's ITextMeasurer may not
	// measure, so the text can run past the label's measured box. A font up to this many times as wide as the measured
	// one stays inside the box Text gives.
	private const double WidestFontRatio = 2;

	// A node's stroke and an edge's marker draw past the boxes of their outline and path.
	private const double StrokeMargin = 4;

	private const double MarkerMargin = 12;

	/// <summary>The box a node's shadow or glow covers, in its drawing's coordinates, or <c>null</c> when it has none.</summary>
	private static ShapeBounds? Cast(FlowchartNodeDrawing node, LookShadow shadow)
	{
		if (node is not { Subgraph: null, IsDummy: false } || node.Geometry is not { } geometry || geometry.Bounds.IsEmpty || Outlines(geometry).Count == 0)
		{
			return null;
		}

		var glow = shadow.ActiveColor is not null && HasClass(node.Classes, "active");
		var reach = glow ? shadow.ActiveBlur : shadow.Blur;
		var dx = node.X + (glow ? 0 : shadow.OffsetX);
		var dy = node.Y + (glow ? 0 : shadow.OffsetY);
		return new ShapeBounds(geometry.Bounds.MinX + dx - reach, geometry.Bounds.MinY + dy - reach, geometry.Bounds.MaxX + dx + reach, geometry.Bounds.MaxY + dy + reach);
	}

	/// <summary>
	/// The box of what a node or nested drawing may draw, in its drawing's coordinates: its outline and picture with
	/// their strokes, its labels' text in a font up to <see cref="WidestFontRatio"/> times as wide, and for a nested
	/// drawing its frames, edges with their markers, edge labels, nodes and their shadows.
	/// </summary>
	private static ShapeBounds Extent(FlowchartNodeDrawing node, LookShadow shadow)
	{
		var origin = new ShapePoint(node.X, node.Y);
		if (node.Subgraph is { } subgraph)
		{
			return Drawn(subgraph, shadow).Offset(origin);
		}

		if (node.IsDummy || node.Geometry is not { } geometry)
		{
			return ShapeBounds.None;
		}

		var box = Grow(geometry.Bounds, StrokeMargin, StrokeMargin);
		if (geometry.Picture is { } picture)
		{
			box = box.Union(picture);
		}

		if (node.LabelGroups is { } groups)
		{
			foreach (var group in groups)
			{
				foreach (var (label, y) in group.Labels)
				{
					box = box.Union(Text(label, group.X, group.Y + y));
				}
			}
		}
		else if (node.Labels is { } labels)
		{
			foreach (var (label, x, y) in labels)
			{
				box = box.Union(Text(label, x, y));
			}
		}
		else if (node.Label is { } single)
		{
			box = box.Union(Text(single, geometry.LabelTranslate.X, geometry.LabelTranslate.Y));
		}

		return box.Offset(origin);
	}

	private static ShapeBounds Drawn(FlowchartDrawing drawing, LookShadow shadow)
	{
		var box = drawing.Bounds();
		foreach (var cluster in drawing.Clusters)
		{
			box = box.Union(Grow(new ShapeBounds(cluster.X, cluster.Y, cluster.X + cluster.Width, cluster.Y + cluster.Height), StrokeMargin, StrokeMargin));
			box = box.Union(Text(cluster.Label, cluster.LabelX, cluster.LabelY));
		}

		foreach (var edge in drawing.Edges)
		{
			if (!edge.PathBounds.IsEmpty)
			{
				box = box.Union(Grow(edge.PathBounds, MarkerMargin, MarkerMargin));
			}

			if (edge.Label is { } label)
			{
				box = box.Union(Text(label, edge.LabelX - (label.Width / 2), edge.LabelY - (label.Height / 2)));
			}

			foreach (var terminal in edge.Terminals)
			{
				box = box.Union(Text(terminal.Label, terminal.X - (terminal.Label.Width / 2), terminal.Y - (terminal.Label.Height / 2)));
			}
		}

		foreach (var node in drawing.Nodes)
		{
			box = box.Union(Extent(node, shadow));
			if (Cast(node, shadow) is { } cast)
			{
				box = box.Union(cast);
			}
		}

		return box;
	}

	// A label's box with its left at x and its top at y, widened for text in a wider font: about its centre, or to the
	// right of a label that starts each line at its left, and by half a line above and below.
	private static ShapeBounds Text(FlowchartLabelBox label, double x, double y)
	{
		if (!label.HasText)
		{
			return ShapeBounds.None;
		}

		var spread = label.Width * (WidestFontRatio - 1);
		var line = label.Height / Math.Max(1, label.Lines.Count);
		var (left, right) = label.AlignStart ? (0.0, spread) : (spread / 2, spread / 2);
		return new ShapeBounds(x - left, y - (line / 2), x + label.Width + right, y + label.Height + (line / 2));
	}

	private static ShapeBounds Grow(ShapeBounds box, double x, double y) =>
		box.IsEmpty ? box : new ShapeBounds(box.MinX - x, box.MinY - y, box.MaxX + x, box.MaxY + y);

	private static bool Overlap(ShapeBounds a, ShapeBounds b) =>
		!a.IsEmpty && !b.IsEmpty && Math.Min(a.MaxX, b.MaxX) > Math.Max(a.MinX, b.MinX) && Math.Min(a.MaxY, b.MaxY) > Math.Max(a.MinY, b.MinY);

	/// <summary>The sheen over a node's fill: its outlines again, filled with the sheen gradient.</summary>
	public static void WriteSheen(SvgWriter svg, ShapeGeometry geometry, FlowchartStyle style, string svgId)
	{
		var outlines = Outlines(geometry);
		if (outlines.Count == 0)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", MermaidStylesheet.SheenClass);
		var fill = $"url(#{svgId}{MermaidStylesheet.SheenSuffix})";
		foreach (var element in outlines)
		{
			WriteCopy(svg, element, style.CornerRadius, fill, null, 0, 1);
		}

		svg.EndElement();
	}

	/// <summary>The shadow of a rect in absolute coordinates, for a renderer that draws no <see cref="ShapeGeometry"/>.</summary>
	public static void WriteRectShadow(SvgWriter svg, double x, double y, double width, double height, double radius, LookShadow shadow)
	{
		var rect = new ShapeElement { Kind = ShapeElementKind.Rect, X = x, Y = y, Width = width, Height = height, Rx = radius, Ry = radius };
		WriteLayers(svg, ShadowClass, [rect], null, shadow.OffsetX, shadow.OffsetY, shadow.Blur, shadow.Color, shadow.Opacity);
	}

	/// <summary>The sheen over a rect in absolute coordinates.</summary>
	public static void WriteRectSheen(SvgWriter svg, double x, double y, double width, double height, double radius, string svgId)
	{
		var rect = new ShapeElement { Kind = ShapeElementKind.Rect, X = x, Y = y, Width = width, Height = height, Rx = radius, Ry = radius };
		svg.StartElement("g");
		svg.WriteAttribute("class", MermaidStylesheet.SheenClass);
		WriteCopy(svg, rect, null, $"url(#{svgId}{MermaidStylesheet.SheenSuffix})", null, 0, 1);
		svg.EndElement();
	}

	private static void WriteLayers(SvgWriter svg, string className, List<ShapeElement> outlines, double? cornerRadius, double dx, double dy, double blur, string color, double opacity, bool apart = false)
	{
		// Each layer grows the outline by a stroke of its own colour. The layers overlap most under the shape, so the
		// opacity falls off towards the outer edge.
		var layers = blur <= 0 ? 1 : Math.Clamp((int)Math.Round(blur / 2), 3, 6);
		var each = 1 - JsMath.Pow(1 - opacity, 1.0 / layers);
		svg.BeginEffect(apart);
		svg.StartElement("g");
		svg.WriteAttribute("class", className);
		svg.WriteAttribute(SvgName.Transform, new SvgTranslate(dx, dy));
		for (var i = 0; i < layers; i++)
		{
			var spread = layers == 1 ? 0 : blur * (i + 1) / layers;
			foreach (var element in outlines)
			{
				WriteCopy(svg, element, cornerRadius, color, color, spread * 2, each);
			}
		}

		svg.EndElement();
		svg.EndEffect(apart);
	}

	private static void WriteCopy(SvgWriter svg, ShapeElement element, double? cornerRadius, string fill, string? stroke, double strokeWidth, double opacity)
	{
		switch (element.Kind)
		{
			case ShapeElementKind.Rect:
				svg.StartElement(SvgName.Rect);
				svg.WriteAttribute(SvgName.X, element.X);
				svg.WriteAttribute(SvgName.Y, element.Y);
				svg.WriteAttribute(SvgName.Width, element.Width);
				svg.WriteAttribute(SvgName.Height, element.Height);
				var radius = element.Rx != 0 ? element.Rx : cornerRadius ?? 0;
				if (radius != 0)
				{
					svg.WriteAttribute("rx", radius);
					svg.WriteAttribute("ry", element.Rx != 0 ? element.Ry : radius);
				}

				break;
			case ShapeElementKind.Polygon:
				svg.StartElement("polygon");
				svg.WriteAttribute("points", new SvgPoints(element.Points!));
				break;
			case ShapeElementKind.Path:
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, element.PathData!);
				break;
			case ShapeElementKind.Circle:
				svg.StartElement("circle");
				svg.WriteAttribute("cx", element.X);
				svg.WriteAttribute("cy", element.Y);
				svg.WriteAttribute("r", element.Rx);
				break;
			case ShapeElementKind.Ellipse:
				svg.StartElement("ellipse");
				svg.WriteAttribute("cx", element.X);
				svg.WriteAttribute("cy", element.Y);
				svg.WriteAttribute("rx", element.Rx);
				svg.WriteAttribute("ry", element.Ry);
				break;
			default:
				return;
		}

		if (element.Translate is { } translate)
		{
			svg.WriteAttribute(SvgName.Transform, new SvgTranslate(translate.X, translate.Y));
		}

		svg.WriteAttribute(SvgName.Fill, fill);
		if (stroke is not null && strokeWidth > 0)
		{
			svg.WriteAttribute(SvgName.Stroke, stroke);
			svg.WriteAttribute("stroke-width", strokeWidth);
			svg.WriteAttribute("stroke-linejoin", "round");
		}
		else
		{
			svg.WriteAttribute(SvgName.Stroke, "none");
		}

		if (opacity < 1)
		{
			svg.WriteAttribute("opacity", Math.Round(opacity, 4));
		}

		svg.EndElement();
	}

	/// <summary>
	/// The elements of a node's outline: those of class <c>label-container</c> or <c>outer-path</c>, or else the first
	/// element that encloses an area.
	/// </summary>
	private static List<ShapeElement> Outlines(ShapeGeometry geometry)
	{
		var outlines = new List<ShapeElement>();
		Collect(geometry.Elements, outlines);
		if (outlines.Count == 0)
		{
			foreach (var element in geometry.Elements)
			{
				if (element.Kind is ShapeElementKind.Rect or ShapeElementKind.Polygon or ShapeElementKind.Path or ShapeElementKind.Circle or ShapeElementKind.Ellipse
					&& !IsUnfilled(element))
				{
					outlines.Add(element);
					break;
				}
			}
		}

		return outlines;

		static void Collect(IReadOnlyList<ShapeElement> elements, List<ShapeElement> outlines)
		{
			foreach (var element in elements)
			{
				if (element.Kind == ShapeElementKind.Group)
				{
					if (element.Translate is null)
					{
						Collect(element.Children ?? [], outlines);
					}
				}
				else if (HasClass(element.Class, "label-container") || HasClass(element.Class, "outer-path"))
				{
					outlines.Add(element);
				}
			}
		}
	}

	private static bool IsUnfilled(ShapeElement element)
	{
		if (element.Attributes is not { } attributes)
		{
			return false;
		}

		foreach (var attribute in attributes)
		{
			if (attribute.Key == "fill" && attribute.Value == "none")
			{
				return true;
			}
		}

		return false;
	}

	internal static bool HasClass(string? classes, string name)
	{
		foreach (var range in (classes ?? "").AsSpan().Split(' '))
		{
			if (classes.AsSpan()[range].SequenceEqual(name))
			{
				return true;
			}
		}

		return false;
	}
}
