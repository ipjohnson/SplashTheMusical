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
	/// <summary>The suffix of the sheen gradient's id, after the SVG's id.</summary>
	public const string SheenSuffix = "-stm-sheen";

	/// <summary>The class of the group of a node's sheen, which <see cref="MermaidStylesheet.LookSheen"/> paints.</summary>
	public const string SheenClass = "stm-sheen";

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
		svg.WriteAttribute("id", svgId + SheenSuffix);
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
			WriteShadow(svg, node, style, shadow);
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
		}

		svg.EndElement();
	}

	/// <summary>The shadow of one node, or its glow when it is of the class <c>active</c>.</summary>
	public static void WriteShadow(SvgWriter svg, FlowchartNodeDrawing node, FlowchartStyle style, LookShadow shadow)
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

		if (shadow.ActiveColor is { } glow && HasClass(node.Classes, "active"))
		{
			WriteLayers(svg, GlowClass, outlines, style.CornerRadius, node.X, node.Y, shadow.ActiveBlur, glow, shadow.ActiveOpacity);
		}
		else
		{
			WriteLayers(svg, ShadowClass, outlines, style.CornerRadius, node.X + shadow.OffsetX, node.Y + shadow.OffsetY, shadow.Blur, shadow.Color, shadow.Opacity);
		}
	}

	/// <summary>
	/// Whether a node's shadow or glow may reach a node or nested drawing written before it, by their boxes. A drawing
	/// where none does draws each shadow just before its node, in the node's group, and draws the same picture as with
	/// every shadow before every node.
	/// </summary>
	public static bool ShadowOverlapsANode(FlowchartDrawing drawing, LookShadow shadow)
	{
		var nodes = drawing.Nodes;
		for (var k = 0; k < nodes.Count; k++)
		{
			if (nodes[k] is not { Subgraph: null, IsDummy: false, Geometry: { } geometry } node || geometry.Bounds.IsEmpty)
			{
				continue;
			}

			var glow = shadow.ActiveColor is not null && HasClass(node.Classes, "active");
			var reach = glow ? shadow.ActiveBlur : shadow.Blur;
			var dx = node.X + (glow ? 0 : shadow.OffsetX);
			var dy = node.Y + (glow ? 0 : shadow.OffsetY);
			var cast = new ShapeBounds(geometry.Bounds.MinX + dx - reach, geometry.Bounds.MinY + dy - reach, geometry.Bounds.MaxX + dx + reach, geometry.Bounds.MaxY + dy + reach);
			for (var j = 0; j < k; j++)
			{
				if (Box(nodes[j]) is { IsEmpty: false } box
					&& Math.Min(cast.MaxX, box.MaxX) > Math.Max(cast.MinX, box.MinX)
					&& Math.Min(cast.MaxY, box.MaxY) > Math.Max(cast.MinY, box.MinY))
				{
					return true;
				}
			}
		}

		return false;

		static ShapeBounds? Box(FlowchartNodeDrawing node) => node switch
		{
			{ Subgraph: { } subgraph } => subgraph.Bounds().Offset(new ShapePoint(node.X, node.Y)),
			{ IsDummy: false, Geometry: { } geometry } => geometry.Bounds.Offset(new ShapePoint(node.X, node.Y)),
			_ => null,
		};
	}

	/// <summary>The sheen over a node's fill: its outlines again, filled with the sheen gradient.</summary>
	public static void WriteSheen(SvgWriter svg, ShapeGeometry geometry, FlowchartStyle style, string svgId)
	{
		var outlines = Outlines(geometry);
		if (outlines.Count == 0)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", SheenClass);
		var fill = $"url(#{svgId}{SheenSuffix})";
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
		svg.WriteAttribute("class", SheenClass);
		WriteCopy(svg, rect, null, $"url(#{svgId}{SheenSuffix})", null, 0, 1);
		svg.EndElement();
	}

	private static void WriteLayers(SvgWriter svg, string className, List<ShapeElement> outlines, double? cornerRadius, double dx, double dy, double blur, string color, double opacity)
	{
		// Each layer grows the outline by a stroke of its own colour. The layers overlap most under the shape, so the
		// opacity falls off towards the outer edge.
		var layers = blur <= 0 ? 1 : Math.Clamp((int)Math.Round(blur / 2), 3, 6);
		var each = 1 - Math.Pow(1 - opacity, 1.0 / layers);
		svg.BeginEffect();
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
		svg.EndEffect();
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
