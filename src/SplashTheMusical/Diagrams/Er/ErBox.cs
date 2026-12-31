// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/erBox.ts
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>The <c>er</c> config and theme values <c>erBox</c> reads.</summary>
internal sealed class ErBoxSettings(double diagramPadding, double entityPadding, double minEntityWidth, string? rowOdd, string? rowEven,
	string? nodeBorder, bool scalePadding, FontSpec configFont)
{
	/// <summary><c>er.diagramPadding</c>, or 10.</summary>
	public double DiagramPadding { get; } = diagramPadding;

	/// <summary><c>er.entityPadding</c>, or 6.</summary>
	public double EntityPadding { get; } = entityPadding;

	/// <summary><c>er.minEntityWidth</c>.</summary>
	public double MinEntityWidth { get; } = minEntityWidth;

	/// <summary>The theme's <c>rowOdd</c>, which fills the odd attribute rows.</summary>
	public string? RowOdd { get; } = rowOdd;

	/// <summary>The theme's <c>rowEven</c>, which fills the even attribute rows.</summary>
	public string? RowEven { get; } = rowEven;

	/// <summary>The theme's <c>nodeBorder</c>, which strokes the attribute rows.</summary>
	public string? NodeBorder { get; } = nodeBorder;

	/// <summary>
	/// Whether the root <c>htmlLabels</c> is unset or false, which scales an entity's paddings by 1.25. The labels are
	/// still HTML when it is unset.
	/// </summary>
	public bool ScalePadding { get; } = scalePadding;

	/// <summary>
	/// The root <c>fontFamily</c> and <c>fontSize</c>, which <c>calculateTextWidth</c> measures a name in to decide whether
	/// the entity takes <c>er.minEntityWidth</c>. The label itself is drawn in the theme's font.
	/// </summary>
	public FontSpec ConfigFont { get; } = configFont;
}

/// <summary>
/// <c>erBox</c>: an entity without attributes is <c>drawRect</c>'s rectangle around its name, at least
/// <c>er.minEntityWidth</c> wide. An entity with attributes is its name over a row per attribute, with a column each
/// for the type, the name, the keys and the comment, and the keys and the comment columns only when one attribute has
/// them.
/// </summary>
/// <remarks>
/// Each text goes through <c>addText</c>, which gives <c>createText</c> a width 100 more than the text's, so it does not
/// wrap.
/// </remarks>
internal static class ErBox
{
	public static void Draw(FlowchartMeasure measure, ErBoxSettings settings, FlowNode node)
	{
		var html = measure.NodeHtmlLabels;
		var padding = settings.DiagramPadding;
		var textPadding = settings.EntityPadding;
		var attributes = node.Attributes ?? [];
		RefuseBlankLine(node.Label);
		for (var i = 0; i < attributes.Count; i++)
		{
			var attribute = attributes[i];
			RefuseBlankLine(attribute.Type);
			RefuseBlankLine(attribute.Name);
			RefuseBlankLine(attribute.Comment);
		}

		if (attributes.Count == 0 && node.Label.Length > 0)
		{
			Plain(measure, settings, node, html, padding);
			return;
		}

		if (settings.ScalePadding)
		{
			padding *= 1.25;
			textPadding *= 1.25;
		}

		var name = Text(measure, node.Label, html);
		var nameHeight = name.Height + textPadding;
		var shapeWidth = name.Width;
		var cells = new List<(FlowchartLabelBox Type, FlowchartLabelBox Name, FlowchartLabelBox Keys, FlowchartLabelBox Comment)>(attributes.Count);
		var rows = new List<(double Y, double Height)>(attributes.Count);
		double maxType = 0, maxName = 0, maxKeys = 0, maxComment = 0, yOffset = 0;
		foreach (var attribute in attributes)
		{
			var type = Text(measure, attribute.Type, html);
			var attributeName = Text(measure, attribute.Name, html);
			var keys = Text(measure, string.Join(',', attribute.Keys), html);
			var comment = Text(measure, attribute.Comment ?? "", html);
			maxType = Math.Max(maxType, type.Width + padding);
			maxName = Math.Max(maxName, attributeName.Width + padding);
			maxKeys = Math.Max(maxKeys, keys.Width + padding);
			maxComment = Math.Max(maxComment, comment.Width + padding);
			shapeWidth = Math.Max(shapeWidth, Math.Max(Math.Max(type.Width, attributeName.Width), Math.Max(keys.Width, comment.Width)));
			var rowHeight = Math.Max(Math.Max(type.Height, attributeName.Height), Math.Max(keys.Height, comment.Height)) + textPadding;
			cells.Add((type, attributeName, keys, comment));
			rows.Add((yOffset, rowHeight));
			yOffset += rowHeight;
		}

		var sections = 4;
		var keysPresent = maxKeys > padding;
		if (!keysPresent)
		{
			maxKeys = 0;
			sections--;
		}

		var commentPresent = maxComment > padding;
		if (!commentPresent)
		{
			maxComment = 0;
			sections--;
		}

		var difference = name.Width + (padding * 2) - (maxType + maxName + maxKeys + maxComment);
		if (difference > 0)
		{
			maxType += difference / sections;
			maxName += difference / sections;
			if (maxKeys > 0)
			{
				maxKeys += difference / sections;
			}

			if (maxComment > 0)
			{
				maxComment += difference / sections;
			}
		}

		var maxWidth = maxType + maxName + maxKeys + maxComment;
		var w = Math.Max(shapeWidth + (padding * 2), maxWidth);
		var h = Math.Max(yOffset + nameHeight, 0);
		var x = -w / 2;
		var y = -h / 2;
		var labels = new List<(FlowchartLabelBox Box, double X, double Y)>(1 + (4 * cells.Count)) { (name, -name.Width / 2, y + (textPadding / 2)) };
		var top = y + nameHeight + (textPadding / 2);
		for (var i = 0; i < cells.Count; i++)
		{
			var (type, attributeName, keys, comment) = cells[i];
			var rowY = rows[i].Y + top;
			var left = x + (padding / 2);
			labels.Add((type, left, rowY));
			labels.Add((attributeName, left + maxType, rowY));
			labels.Add((keys, left + maxType + maxName, rowY));
			labels.Add((comment, left + maxType + maxName + maxKeys, rowY));
		}

		var right = x + w;
		if (!html)
		{
			// Chromium's getBBox of the group takes in an empty SVG text at its origin, so the empty keys and comment
			// texts at the right of a row widen the node past the rectangle.
			foreach (var (box, labelX, _) in labels)
			{
				if (box.Lines.Count == 0 || box.Width == 0)
				{
					right = Math.Max(right, labelX);
				}
			}
		}

		node.Labels = labels;
		var columns = new Columns(x, y, w, h, nameHeight, maxType, maxName, maxKeys, keysPresent, commentPresent);
		if (measure.HandDrawn is { } hand)
		{
			// The background erBox measures the name and the four texts of each attribute, then the entity measures them
			// again.
			var texts = 1 + (4 * attributes.Count);
			var styles = BackgroundStyles(hand);
			hand.Queue(texts, () =>
			{
				var options = new RoughOptions(hand.NodeOverrides(node.CssCompiledStyles, styles)) { Roughness = 0, FillStyle = "solid" };
				var elements = RoughBox(settings, options, columns, rows);
				node.Background = Geometry(new ShapeBounds(x, y, right, y + h), elements);
				node.BackgroundStyles = styles;
			});
			hand.Queue(2 * texts, () =>
			{
				var elements = RoughBox(settings, hand.NodeOverrides(node.CssCompiledStyles, node.CssStyles), columns, rows);
				// The node is as large as its group, whose strokes stray past the rectangle.
				var drawn = ShapeDrawings.BoundsOf(elements, null, default);
				Place(node, Geometry(drawn with { MaxX = Math.Max(drawn.MaxX, right) }, elements));
			});
			return;
		}

		Place(node, Geometry(new ShapeBounds(x, y, right, y + h), Classic(node, settings, columns, rows)));
	}

	/// <summary>The box of an entity with attributes and the places of its dividers.</summary>
	private sealed class Columns(double x, double y, double w, double h, double nameHeight, double maxType, double maxName, double maxKeys,
		bool keysPresent, bool commentPresent)
	{
		public double X { get; } = x;

		public double Y { get; } = y;

		public double W { get; } = w;

		public double H { get; } = h;

		public double NameHeight { get; } = nameHeight;

		public double MaxType { get; } = maxType;

		public double MaxName { get; } = maxName;

		public double MaxKeys { get; } = maxKeys;

		public bool KeysPresent { get; } = keysPresent;

		public bool CommentPresent { get; } = commentPresent;
	}

	/// <summary>The <c>cssStyles</c> of <c>erBox</c>'s background node: no stroke, and the theme's <c>background</c> as the fill.</summary>
	private static string[] BackgroundStyles(HandDrawn hand) => ["stroke: none", "fill: " + (hand.Theme("background") ?? "undefined")];

	private static ShapeGeometry Geometry(ShapeBounds bounds, List<ShapeElement> elements) => new()
	{
		Width = bounds.Width,
		Height = bounds.Height,
		Bounds = bounds,
		Elements = elements,
		Intersect = ShapeIntersect.Rect,
	};

	private static void Place(FlowNode node, ShapeGeometry geometry)
	{
		node.Geometry = geometry;
		node.Width = geometry.Width;
		node.Height = geometry.Height;
	}

	/// <summary>
	/// <c>erBox</c>'s roughjs calls in their order: the frame, a rectangle per attribute row filled with the theme's
	/// <c>rowOdd</c> or <c>rowEven</c> and stroked with its <c>nodeBorder</c>, and a polygon per divider, the line under the
	/// name twice.
	/// </summary>
	private static List<ShapeElement> RoughBox(ErBoxSettings settings, RoughOptions options, Columns c, List<(double Y, double Height)> rows)
	{
		var (x, y, w, h) = (c.X, c.Y, c.W, c.H);
		var elements = new List<ShapeElement>(rows.Count + 6)
		{
			new() { Kind = ShapeElementKind.Rect, Class = "outer-path", Rough = true, X = x, Y = y, Width = w, Height = h, Drawable = RoughGenerator.Rectangle(x, y, w, h, options) },
		};
		for (var i = 0; i < rows.Count; i++)
		{
			var (rowY, rowHeight) = rows[i];
			var even = (i + 1) % 2 == 0 && rowY != 0;
			var fill = even ? settings.RowEven : settings.RowOdd;
			var rowOptions = new RoughOptions(options) { Fill = string.IsNullOrEmpty(fill) ? null : fill, Stroke = settings.NodeBorder ?? "undefined" };
			var top = c.NameHeight + y + rowY;
			elements.Add(new ShapeElement
			{
				Kind = ShapeElementKind.Rect,
				Class = even ? "row-rect-even" : "row-rect-odd",
				Rough = true,
				X = x,
				Y = top,
				Width = w,
				Height = rowHeight,
				Drawable = RoughGenerator.Rectangle(x, top, w, rowHeight, rowOptions),
			});
		}

		var bottom = h + y;
		var nameLine = c.NameHeight + y;
		ShapeElement Divider(double x1, double y1, double x2, double y2)
		{
			var points = LineToPolygon(x1, y1, x2, y2, 0.0001);
			var roughPoints = new RoughPoint[points.Length];
			for (var i = 0; i < points.Length; i++)
			{
				roughPoints[i] = new RoughPoint(points[i].X, points[i].Y);
			}

			return new() { Kind = ShapeElementKind.Polygon, Class = "divider", Rough = true, Points = points, Drawable = RoughGenerator.Polygon(roughPoints, options) };
		}

		elements.Add(Divider(x, nameLine, w + x, nameLine));
		elements.Add(Divider(c.MaxType + x, nameLine, c.MaxType + x, bottom));
		if (c.KeysPresent)
		{
			elements.Add(Divider(c.MaxType + c.MaxName + x, nameLine, c.MaxType + c.MaxName + x, bottom));
		}

		if (c.CommentPresent)
		{
			elements.Add(Divider(c.MaxType + c.MaxName + c.MaxKeys + x, nameLine, c.MaxType + c.MaxName + c.MaxKeys + x, bottom));
		}

		elements.Add(Divider(x, nameLine, w + x, nameLine));
		return elements;
	}

	/// <summary><c>lineToPolygon</c> of <c>erBox</c>: an axis-aligned line widened by the thickness.</summary>
	private static ShapePoint[] LineToPolygon(double x1, double y1, double x2, double y2, double thickness) =>
		x1 == x2
			? [new(x1 - (thickness / 2), y1), new(x1 + (thickness / 2), y1), new(x2 + (thickness / 2), y2), new(x2 - (thickness / 2), y2)]
			: [new(x1, y1 - (thickness / 2)), new(x1, y1 + (thickness / 2)), new(x2, y2 + (thickness / 2)), new(x2, y2 - (thickness / 2))];

	/// <summary>The frame, rows and dividers roughjs draws at roughness 0 with a solid fill, in any look but <c>handDrawn</c>.</summary>
	private static List<ShapeElement> Classic(FlowNode node, ErBoxSettings settings, Columns c, List<(double Y, double Height)> rows)
	{
		var (x, y, w, h, nameHeight, maxType, maxName, maxKeys) = (c.X, c.Y, c.W, c.H, c.NameHeight, c.MaxType, c.MaxName, c.MaxKeys);
		var (keysPresent, commentPresent) = (c.KeysPresent, c.CommentPresent);
		var paint = RoughOutline.Paint(node);
		var elements = new List<ShapeElement>(rows.Count + 6)
		{
			new() { Kind = ShapeElementKind.Rect, Class = "outer-path", Rough = true, X = x, Y = y, Width = w, Height = h, Roughjs = paint },
		};
		for (var i = 0; i < rows.Count; i++)
		{
			var (rowY, rowHeight) = rows[i];
			var even = (i + 1) % 2 == 0 && rowY != 0;
			var fill = even ? settings.RowEven : settings.RowOdd;
			var stroke = settings.NodeBorder is { } border && Rendering.SvgValues.IsAllowedPaint(border) ? border : null;
			var rowPaint = new RoughPaint(fill is not null && Rendering.SvgValues.IsAllowedPaint(fill) ? fill : null, stroke, paint.StrokeWidth, paint.Dash)
			{
				Filled = !string.IsNullOrEmpty(fill),
			};
			elements.Add(new ShapeElement
			{
				Kind = ShapeElementKind.Rect,
				Class = even ? "row-rect-even" : "row-rect-odd",
				Rough = true,
				X = x,
				Y = nameHeight + y + rowY,
				Width = w,
				Height = rowHeight,
				Roughjs = rowPaint,
			});
		}

		var bottom = h + y;
		var nameLine = nameHeight + y;
		elements.Add(Divider(x, nameLine, w + x, nameLine, paint));
		elements.Add(Divider(maxType + x, nameLine, maxType + x, bottom, paint));
		if (keysPresent)
		{
			elements.Add(Divider(maxType + maxName + x, nameLine, maxType + maxName + x, bottom, paint));
		}

		if (commentPresent)
		{
			elements.Add(Divider(maxType + maxName + maxKeys + x, nameLine, maxType + maxName + maxKeys + x, bottom, paint));
		}

		elements.Add(Divider(x, nameLine, w + x, nameLine, paint));
		return elements;
	}

	/// <summary>
	/// <c>drawRect</c> with no corner radius and the name padded by <c>er.diagramPadding</c> across and 1.5 times it down.
	/// The name wraps at <c>er.minEntityWidth</c> when the entity takes it, and at the wrapping width otherwise.
	/// </summary>
	private static void Plain(FlowchartMeasure measure, ErBoxSettings settings, FlowNode node, bool html, double padding)
	{
		var paddingY = padding * 1.5;
		var minimum = MermaidText.CalculateTextWidth(node.Label, settings.ConfigFont, measure.Font.Measurer) + (padding * 2) < settings.MinEntityWidth
			? settings.MinEntityWidth
			: 0;
		// labelHelper's label takes the font-size of the entity's style and classDef. Their font-weight does not show:
		// the text's tspan sets its own.
		FlowchartFont? font = null;
		if (FlowchartStyles.LabelFontSize(node.CssCompiledStyles, node.CssStyles) is { } size)
		{
			font = new FlowchartFont(measure.Font.Measurer, measure.Font.Family, size) { Checkpoint = measure.Font.Checkpoint };
		}

		var label = measure.Text(node.Label, node.LabelType, minimum > 0 ? minimum : measure.WrappingWidth, html, font);
		label.FontSize = font is null ? null : font.Size;
		label.RunsSetStyle = !html;
		label.AtTextOrigin = !html;
		var w = Math.Max(label.Width + (padding * 2), minimum);
		var h = label.Height + (paddingY * 2);
		var x = -w / 2;
		var y = -h / 2;
		var rect = new ShapeElement { Kind = ShapeElementKind.Rect, Class = "basic label-container", X = x, Y = y, Width = w, Height = h };
		var geometry = Geometry(new ShapeBounds(x, y, x + w, y + h), [rect]);
		node.Labels = [(label, -label.Width / 2, -label.Height / 2)];
		if (measure.HandDrawn is { } hand)
		{
			// The background is drawRect's rect in the default look, which roughjs does not draw.
			node.Background = geometry;
			node.BackgroundStyles = BackgroundStyles(hand);
			hand.Queue(2, () =>
			{
				var roughRect = rect with { Rough = true };
				Place(node, hand.Apply(Geometry(geometry.Bounds, [roughRect]), node.CssCompiledStyles, node.CssStyles));
			});
			return;
		}

		Place(node, geometry);
	}

	/// <summary>
	/// <c>calculateTextDimensions</c>, which <c>erBox</c> calls on the name and <c>addText</c> on each attribute's texts,
	/// throws when a line of the text is only spaces, tabs or line ends, because Chromium gives that SVG text an empty box.
	/// </summary>
	private static void RefuseBlankLine(string? text)
	{
		foreach (var line in MermaidText.SplitBreaks(text))
		{
			if (!line.IsEmpty && line.IndexOfAnyExcept(" \t\n\r") < 0)
			{
				throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, "svg element not in render tree", 0, 0));
			}
		}
	}

	/// <summary>
	/// <c>addText</c>'s label, whose lines start at the left: an HTML label's div is set to <c>text-align: start</c>, and
	/// an SVG label's tspans start at x 0. A text whose <c>~</c> pairs <c>parseGenericTypes</c>
	/// reads as <c>&lt;</c> and <c>&gt;</c> is drawn as the text its Markdown gives, in one plain run: <c>addText</c> sets
	/// the <c>textContent</c> of an HTML label's div, and of an SVG label's first line.
	/// </summary>
	private static FlowchartLabelBox Text(FlowchartMeasure measure, string text, bool html)
	{
		if (text.Length == 0)
		{
			return FlowchartLabelBox.Empty(html);
		}

		var generic = Class.ClassMemberText.GenericTypes(text);
		if (generic == text)
		{
			var box = measure.Text(text, FlowchartLabelType.Markdown, double.PositiveInfinity, html);
			box.AlignStart = true;
			box.AtTextOrigin = !html;
			return box;
		}

		var escaped = generic.Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal);
		if (html)
		{
			var lines = FlowchartLabelText.Lines(escaped, FlowchartLabelType.Markdown, true, measure.MarkdownAutoWrap);
			var joined = new StringBuilder();
			foreach (var line in lines)
			{
				foreach (var run in line)
				{
					joined.Append(run.Text);
				}
			}

			List<List<LabelRun>> flat = [[new LabelRun(joined.ToString(), false, false)]];
			var box = FlowchartLabelText.Measure(flat, measure.Font, double.PositiveInfinity, 0, true);
			box.AlignStart = true;
			return box;
		}

		var svgLines = FlowchartLabels.SvgLines(escaped, FlowchartLabelType.Markdown);
		if (svgLines.Count > 0)
		{
			var joined = new StringBuilder();
			foreach (var run in svgLines[0])
			{
				joined.Append(run.Text);
			}

			svgLines[0] = [new LabelRun(joined.ToString(), false, false)];
		}

		var svgBox = FlowchartLabelText.MeasureSvg(svgLines, measure.Font, double.PositiveInfinity, 0, false);
		svgBox.AtTextOrigin = true;
		svgBox.AlignStart = true;
		return svgBox;
	}

	/// <summary>A divider: <c>lineToPolygon</c>'s polygon, <see cref="RoughOutline.DividerThickness"/> thick.</summary>
	private static ShapeElement Divider(double x1, double y1, double x2, double y2, RoughPaint paint) =>
		new() { Kind = ShapeElementKind.Polygon, Class = "divider", Points = RoughOutline.Thick(x1, y1, x2, y2, RoughOutline.DividerThickness), Roughjs = paint };
}
