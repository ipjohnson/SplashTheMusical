// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/usecaseActor.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/usecaseActorHollow.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/usecaseActorAwesome.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/usecaseActorIcon.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/usecaseEllipse.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/usecaseBusiness.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/usecaseJsonTable.ts
using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The shapes of a use case diagram's actors, ellipse use cases and JSON tables. Each sets the node's size, its
/// outline and its labels as the shape's drawing function does. An actor is its glyph above its label, with a stereotype
/// between them, inside an invisible outline. A use case is an ellipse 20 wider and taller on each side than its label.
/// A business use case adds a stroke through the ellipse's right end and draws its stereotype over the label. A JSON
/// table is the table's id over a row of its key and value cells for each value.
/// </summary>
/// <remarks>
/// <c>insertLabel</c> measures a stereotype and a cell in the font the node's styles give a <c>.nodeLabel</c>, the
/// actor's or the use case's, and wraps it at the node's wrapping width, or at <c>flowchart.wrappingWidth</c> in a
/// JSON table, <see cref="UsecaseNodeContent.CellWrapWidth"/>. The labels are SVG text, so their boxes have no offsets.
/// </remarks>
internal static class UsecaseShapes
{
	private const double ActorFigureWidth = 56;
	private const double ActorFigureHeight = 72;
	private const double ActorLabelGap = 8;
	private const double StereotypeLabelGap = 2;
	private const double IconFrameSize = 52;
	private const double IconSize = 42;
	private const double IconCenterY = -2;
	private const double CellPaddingX = 8;
	private const double CellPaddingY = 4;

	private const string StickFigure =
		"M 0 -12 C 6.627 -12 12 -17.373 12 -24 C 12 -30.627 6.627 -36 0 -36 C -6.627 -36 -12 -30.627 -12 -24 C -12 -17.373 -6.627 -12 0 -12 Z M 0 -12 V 8 M -17 -5 H 17 M 0 8 L -15 28 M 0 8 L 15 28";

	private const string HollowBody = "M -22 -10 H 22 V 0 H 6 L 22 17 L 13 28 L 0 13 L -13 28 L -22 17 L -6 0 H -22 Z";

	private const string AwesomeSilhouette =
		"M 0 -34 C 7.18 -34 13 -28.18 13 -21 C 13 -13.82 7.18 -8 0 -8 C -7.18 -8 -13 -13.82 -13 -21 C -13 -28.18 -7.18 -34 0 -34 Z M -24 25 C -24 7 -14 -3 0 -3 C 14 -3 24 7 24 25 C 24 28 21 30 18 30 H -18 C -21 30 -24 28 -24 25 Z";

	private static readonly KeyValuePair<string, string>[] NoFill = BuildNoFill();

	private static KeyValuePair<string, string>[] BuildNoFill() => [new("fill", "none")];

	public static void Draw(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node)
	{
		switch (content.Kind)
		{
			case UsecaseNodeKind.Actor:
				Actor(measure, content, node);
				break;
			case UsecaseNodeKind.Ellipse:
				Ellipse(measure, node);
				break;
			case UsecaseNodeKind.Business:
				Business(measure, content, node);
				break;
			case UsecaseNodeKind.Json:
				JsonTable(measure, content, node);
				break;
			default:
				// dagre draws a boundary without members as a node, and insertNode has no shape of the name.
				throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, "No such shape: usecaseSystemBoundary. Please check your syntax.", 0, 0));
		}
	}

	/// <summary><c>renderUsecaseActor</c>.</summary>
	private static void Actor(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node)
	{
		var font = node.LabelFont ?? measure.Font;
		var label = Text(measure, node.Label, node.LabelType, font, measure.WrappingWidth, 0);
		var stereotype = content.Stereotype is { } text ? Text(measure, $"«{text}»", FlowchartLabelType.String, font, measure.WrappingWidth, 0) : null;
		var padding = node.Padding;
		var stereotypeHeight = stereotype?.Height ?? 0;
		var contentHeight = ActorFigureHeight + ActorLabelGap + label.Height + (stereotype is null ? 0 : stereotypeHeight + StereotypeLabelGap);
		var totalWidth = Math.Max(Math.Max(ActorFigureWidth, label.Width), stereotype?.Width ?? 0) + (padding * 2);
		var totalHeight = contentHeight + (padding * 2);
		var contentTop = -contentHeight / 2;
		var glyphY = contentTop + (ActorFigureHeight / 2);

		var labels = new List<(FlowchartLabelBox Box, double X, double Y)>(2);
		var nextLabelCenter = contentTop + ActorFigureHeight + ActorLabelGap;
		if (stereotype is not null)
		{
			nextLabelCenter += stereotypeHeight / 2;
			labels.Add((stereotype, -stereotype.Width / 2, nextLabelCenter - (stereotypeHeight / 2)));
			nextLabelCenter += (stereotypeHeight / 2) + StereotypeLabelGap;
		}

		labels.Add((label, -label.Width / 2, nextLabelCenter));

		var glyph = new List<ShapeElement>(4);
		ShapeBounds? picture = null;
		string variantClass;
		switch (content.ActorType)
		{
			case "hollow":
				variantClass = "usecase-actor-hollow";
				glyph.Add(new ShapeElement { Kind = ShapeElementKind.Circle, Class = "usecase-actor-hollow-head", X = 0, Y = -23, Rx = 9, Unpainted = true, Attributes = NoFill });
				glyph.Add(Path(HollowBody, "usecase-actor-hollow-body", NoFill));
				break;
			case "awesome":
				variantClass = "usecase-actor-awesome";
				glyph.Add(Path(AwesomeSilhouette, "usecase-actor-awesome-silhouette"));
				break;
			case "icon":
				variantClass = "usecase-actor-icon";
				glyph.Add(new ShapeElement
				{
					Kind = ShapeElementKind.Rect,
					Class = "usecase-actor-icon-frame",
					X = -IconFrameSize / 2,
					Y = IconCenterY - (IconFrameSize / 2),
					Width = IconFrameSize,
					Height = IconFrameSize,
					Rx = 4,
					Ry = 4,
					Unpainted = true,
				});
				var top = glyphY + IconCenterY - (IconSize / 2);
				picture = new ShapeBounds(-IconSize / 2, top, IconSize / 2, top + IconSize);
				break;
			default:
				variantClass = "usecase-actor-shape usecase-actor-normal";
				glyph.Add(Path(StickFigure, "usecase-actor-stick"));
				break;
		}

		if (content.Business)
		{
			glyph.Add(Path(BusinessMarker(content.ActorType), "usecase-business-marker usecase-actor-business-marker", NoFill));
		}

		var outline = new ShapeElement
		{
			Kind = ShapeElementKind.Rect,
			Class = "usecase-actor-outline",
			X = -totalWidth / 2,
			Y = -totalHeight / 2,
			Width = totalWidth,
			Height = totalHeight,
			Attributes = [new("opacity", "0")],
		};
		var group = new ShapeElement
		{
			Kind = ShapeElementKind.Group,
			Class = "usecase-actor-glyph " + variantClass,
			Translate = new ShapePoint(0, glyphY),
			Children = glyph,
		};
		var geometry = new ShapeGeometry
		{
			Width = totalWidth,
			Height = totalHeight,
			Bounds = new ShapeBounds(-totalWidth / 2, -totalHeight / 2, totalWidth / 2, totalHeight / 2),
			Elements = [outline, group],
			Intersect = ShapeIntersect.Rect,
			Picture = picture,
		};
		node.Geometry = geometry;
		node.Labels = labels;
		node.Width = totalWidth;
		node.Height = totalHeight;
	}

	/// <summary><c>businessMarkerPath</c>: a chord across the head of the actor's glyph.</summary>
	private static string BusinessMarker(string actorType)
	{
		if (actorType == "icon")
		{
			return "M 12 -8 L 26 -26";
		}

		var (centerY, radius) = actorType switch
		{
			"hollow" => (-23.0, 9.0),
			"awesome" => (-21.0, 13.0),
			_ => (-24.0, 12.0),
		};
		const double Angle = Math.PI / 3;
		const double Ratio = 0.6;
		var centerOffset = radius * Ratio;
		var halfChord = radius * Math.Sqrt(1 - (Ratio * Ratio));
		var directionX = JsMath.Cos(Angle);
		var directionY = -JsMath.Sin(Angle);
		var centerX = centerOffset * -directionY;
		var markerCenterY = centerY + (centerOffset * directionX);
		var deltaX = halfChord * directionX;
		var deltaY = halfChord * directionY;
		return $"M {Js(centerX - deltaX)} {Js(markerCenterY - deltaY)} L {Js(centerX + deltaX)} {Js(markerCenterY + deltaY)}";
	}

	/// <summary><c>usecaseEllipse</c>: an ellipse twice the half padding wider and taller on each side than the label.</summary>
	private static void Ellipse(FlowchartMeasure measure, FlowNode node)
	{
		var label = NodeLabel(measure, node);
		var padding = node.Padding / 2;
		var rx = (label.Width / 2) + (padding * 2);
		var ry = (label.Height / 2) + (padding * 2);
		var ellipse = new ShapeElement { Kind = ShapeElementKind.Ellipse, Class = "basic label-container", X = 0, Y = 0, Rx = rx, Ry = ry };
		var geometry = new ShapeGeometry
		{
			Width = rx * 2,
			Height = ry * 2,
			Bounds = new ShapeBounds(-rx, -ry, rx, ry),
			Elements = [ellipse],
			Label = label.ToShapeLabel(),
			LabelTranslate = new ShapePoint(-label.Width / 2, -label.Height / 2),
			Intersect = ShapeIntersect.Ellipse(rx, ry),
		};
		node.Geometry = geometry;
		node.LabelBox = label;
		node.Width = rx * 2;
		node.Height = ry * 2;
	}

	/// <summary><c>usecaseBusiness</c>: the ellipse around the stereotype over the label, and a stroke through its right end.</summary>
	private static void Business(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node)
	{
		var font = node.LabelFont ?? measure.Font;
		var label = NodeLabel(measure, node);
		var stereotype = content.Stereotype is { } text ? Text(measure, $"«{text}»", FlowchartLabelType.String, font, measure.WrappingWidth, 0) : null;
		var labelGap = stereotype is null ? 0 : 2;
		var labelHeight = label.Height + (stereotype?.Height ?? 0) + labelGap;
		var labelWidth = Math.Max(label.Width, stereotype?.Width ?? 0);
		var padding = node.Padding / 2;
		var rx = (labelWidth / 2) + (padding * 2);
		var ry = (labelHeight / 2) + (padding * 2);
		var markerInset = Math.Min(Math.Max(padding / 5, 1), padding / 2);
		var markerStartX = (labelWidth / 2) + markerInset;
		var markerEndX = rx - markerInset;
		var startX = markerStartX / rx;
		var endX = markerEndX / rx;
		var markerStartY = ry * Math.Sqrt(Math.Max(0, 1 - (startX * startX)));
		var markerEndY = -ry * Math.Sqrt(Math.Max(0, 1 - (endX * endX)));

		var labels = new List<(FlowchartLabelBox Box, double X, double Y)>(2);
		if (stereotype is not null)
		{
			labels.Add((stereotype, -stereotype.Width / 2, -labelHeight / 2));
		}

		labels.Add((label, -label.Width / 2, (labelHeight / 2) - label.Height));
		var ellipse = new ShapeElement { Kind = ShapeElementKind.Ellipse, Class = "basic label-container usecase-business-ellipse", X = 0, Y = 0, Rx = rx, Ry = ry };
		var geometry = new ShapeGeometry
		{
			Width = rx * 2,
			Height = ry * 2,
			Bounds = new ShapeBounds(-rx, -ry, rx, ry),
			Elements =
			[
				ellipse,
				Path($"M {Js(markerStartX)} {Js(markerStartY)} L {Js(markerEndX)} {Js(markerEndY)}", "usecase-business-marker", NoFill),
			],
			Intersect = ShapeIntersect.Ellipse(rx, ry),
		};
		node.Geometry = geometry;
		node.Labels = labels;
		node.Width = rx * 2;
		node.Height = ry * 2;
	}

	/// <summary><c>usecaseJsonTable</c>: a title cell over the key and value cells of each row, inside a border.</summary>
	private static void JsonTable(FlowchartMeasure measure, UsecaseNodeContent content, FlowNode node)
	{
		var title = NodeLabel(measure, node);
		var rows = new List<(FlowchartLabelBox Key, FlowchartLabelBox Value)>();
		var wrap = content.CellWrapWidth;
		foreach (var row in content.Rows ?? [])
		{
			rows.Add((
				Text(measure, row.Key, FlowchartLabelType.String, measure.Font, wrap, 0),
				Text(measure, row.Value, FlowchartLabelType.String, measure.Font, wrap, 0)));
		}

		var widestKey = 0.0;
		var widestValue = 0.0;
		foreach (var row in rows)
		{
			if (row.Key.Width > widestKey)
			{
				widestKey = row.Key.Width;
			}

			if (row.Value.Width > widestValue)
			{
				widestValue = row.Value.Width;
			}
		}

		var keyWidth = widestKey + (CellPaddingX * 2);
		var measuredValueWidth = widestValue + (CellPaddingX * 2);
		var titleWidth = title.Width + (CellPaddingX * 2);
		var innerWidth = Math.Max(titleWidth, keyWidth + measuredValueWidth);
		var valueWidth = measuredValueWidth + Math.Max(0, innerWidth - keyWidth - measuredValueWidth);
		var titleHeight = title.Height + (CellPaddingY * 2);
		var rowHeights = new List<double>(rows.Count);
		var rowsHeight = 0.0;
		foreach (var row in rows)
		{
			var rowHeight = Math.Max(row.Key.Height, row.Value.Height) + (CellPaddingY * 2);
			rowHeights.Add(rowHeight);
			rowsHeight += rowHeight;
		}

		var innerHeight = titleHeight + rowsHeight;
		var borderWidth = BorderWidth(node);
		var totalWidth = innerWidth + (borderWidth * 2);
		var totalHeight = innerHeight + (borderWidth * 2);
		var left = -innerWidth / 2;
		var top = -innerHeight / 2;

		var grid = new List<ShapeElement>(1 + rows.Count) { Cell("usecase-json-cell usecase-json-title-cell", left, top, innerWidth, titleHeight) };
		var labels = new List<(FlowchartLabelBox Box, double X, double Y)>(1 + (rows.Count * 2)) { (title, -title.Width / 2, top + (titleHeight / 2) - (title.Height / 2)) };
		var rowTop = top + titleHeight;
		for (var i = 0; i < rows.Count; i++)
		{
			var (key, value) = rows[i];
			var rowHeight = rowHeights[i];
			grid.Add(new ShapeElement
			{
				Kind = ShapeElementKind.Group,
				Class = "usecase-json-row",
				Translate = new ShapePoint(0, rowTop),
				Children =
				[
					Cell("usecase-json-cell usecase-json-key-cell", left, 0, keyWidth, rowHeight),
					Cell("usecase-json-cell usecase-json-value-cell", left + keyWidth, 0, valueWidth, rowHeight),
				],
			});
			labels.Add((key, left + (keyWidth / 2) - (key.Width / 2), rowTop + (rowHeight / 2) - (key.Height / 2)));
			labels.Add((value, left + keyWidth + (valueWidth / 2) - (value.Width / 2), rowTop + (rowHeight / 2) - (value.Height / 2)));
			rowTop += rowHeight;
		}

		var border = Cell("label-container usecase-json-border", -totalWidth / 2, -totalHeight / 2, totalWidth, totalHeight);
		var table = new ShapeElement { Kind = ShapeElementKind.Group, Class = "usecase-json-table-grid", Children = grid };
		var geometry = new ShapeGeometry
		{
			Width = totalWidth,
			Height = totalHeight,
			Bounds = new ShapeBounds(-totalWidth / 2, -totalHeight / 2, totalWidth / 2, totalHeight / 2),
			Elements = [border, table],
			Intersect = ShapeIntersect.Rect,
		};
		node.Geometry = geometry;
		node.Labels = labels;
		node.Width = totalWidth;
		node.Height = totalHeight;
	}

	/// <summary><c>numericStrokeWidth</c> of the node's <c>stroke-width</c>: the number it starts with when it is finite and not negative, or 1.</summary>
	private static double BorderWidth(FlowNode node)
	{
		var style = FlowchartStyles.StyleValue(node.CssCompiledStyles, node.CssStyles, "stroke-width");
		var value = style?.Trim();
		if (value is null)
		{
			return 1;
		}

		var end = 0;
		while (end < value.Length && (char.IsAsciiDigit(value[end]) || value[end] is '.' or '-' or '+' or 'e' or 'E'))
		{
			end++;
		}

		return double.TryParse(value.AsSpan(0, end), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) && double.IsFinite(width) && width >= 0 ? width : 1;
	}

	private static ShapeElement Cell(string cls, double x, double y, double width, double height) =>
		new() { Kind = ShapeElementKind.Rect, Class = cls, X = x, Y = y, Width = width, Height = height };

	private static ShapeElement Path(string data, string cls, KeyValuePair<string, string>[]? attributes = null) =>
		new() { Kind = ShapeElementKind.Path, Class = cls, PathData = data, Unpainted = true, Attributes = attributes };

	/// <summary><c>labelHelper</c>'s label of the node: at the wrapping width, at least the minimum width when it has text.</summary>
	private static FlowchartLabelBox NodeLabel(FlowchartMeasure measure, FlowNode node) =>
		Text(measure, node.Label, node.LabelType, node.LabelFont ?? measure.Font, measure.WrappingWidth, node.Label.Length > 0 ? measure.MinNodeWidth : 0);

	private static FlowchartLabelBox Text(FlowchartMeasure measure, string text, FlowchartLabelType type, FlowchartFont font, double wrapWidth, double minWidth)
	{
		var box = measure.NodeHtmlLabels
			? FlowchartLabelText.Measure(FlowchartLabelText.Lines(text, type, true, measure.MarkdownAutoWrap), font, wrapWidth, minWidth, true)
			: FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(text, type), font, wrapWidth, minWidth, false);
		box.FontSize = font.Size;
		return box;
	}

	private static string Js(double value) => JsNumber.ToString(value);
}
