// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/requirementBox.ts
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Requirement;

/// <summary>The texts <c>requirementBox</c> draws for a requirement or an element.</summary>
internal sealed class RequirementBoxContent(string type, string name, IReadOnlyList<string> body, FontSpec configFont)
{
	/// <summary>The first line, such as <c>&amp;lt;&amp;lt;Requirement&amp;gt;&amp;gt;</c>, as the shape writes it.</summary>
	public string Type { get; } = type;

	/// <summary>The name, drawn in bold.</summary>
	public string Name { get; } = name;

	/// <summary>
	/// The lines under the divider, each empty when the requirement or element lacks it: a requirement's id, text, risk and
	/// verify method, or an element's type and document reference.
	/// </summary>
	public IReadOnlyList<string> Body { get; } = body;

	/// <summary>The root <c>fontFamily</c> and <c>fontSize</c>, which <c>calculateTextWidth</c> measures a text in.</summary>
	public FontSpec ConfigFont { get; } = configFont;
}

/// <summary>
/// <c>requirementBox</c>: the type and the name centred over the body lines, each through <c>addText</c>, in a rectangle
/// 20 wider and 20 taller than the box of the texts, with a divider under the name when the body has a line that counts
/// towards its height.
/// </summary>
/// <remarks>
/// <c>addText</c> gives <c>createText</c> a width 50 more than <c>calculateTextWidth</c> of the text as written, entity
/// codes and all, so a line does not wrap.
/// </remarks>
internal static class RequirementBox
{
	private const double Padding = 20;
	private const double Gap = 20;

	/// <summary>The height an SVG label's box gets on top of its text's, so it is as tall as an HTML label.</summary>
	private const double SvgExtraHeight = 6;

	public static void Draw(FlowchartMeasure measure, RequirementBoxContent content, FlowNode node)
	{
		var html = measure.NodeHtmlLabels;

		// styles2String puts a font-weight of the node's styles in the label style every text is drawn with.
		var boldStyle = IsBold(FlowchartStyles.StyleValue(node.CssCompiledStyles, node.CssStyles, "font-weight"));
		var texts = new List<(FlowchartLabelBox Box, double X, double Y)>(2 + content.Body.Count);
		var bounds = ShapeBounds.None;

		// addText: the label at translate(-width / 2, -height / 2 + yOffset), and its height, or 0 for an empty text.
		double Add(string text, double yOffset, bool bold)
		{
			if (text.Length == 0)
			{
				return 0;
			}

			var box = Text(measure, content.ConfigFont, text, bold || boldStyle, html);
			var height = html ? box.Height : box.Height + SvgExtraHeight;
			var x = -box.Width / 2;
			var y = (-height / 2) + yOffset;
			texts.Add((box, x, y));
			var top = y + (html ? 0 : box.Y);
			bounds = bounds.Union(new ShapeBounds(x, top, x + box.Width, top + box.Height));
			return height;
		}

		var typeHeight = Add(content.Type, 0, false);
		var accumulated = typeHeight;
		var nameHeight = Add(content.Name, accumulated, true);
		accumulated += nameHeight + Gap;
		for (var i = 0; i < content.Body.Count; i++)
		{
			var height = Add(content.Body[i], accumulated, false);

			// The last line of a requirement's and of an element's body does not count towards the height.
			if (i < content.Body.Count - 1)
			{
				accumulated += height;
			}
		}

		var totalWidth = (bounds.IsEmpty ? 0 : bounds.Width) + Padding;
		var totalHeight = (bounds.IsEmpty ? 0 : bounds.Height) + Padding;
		var x0 = -totalWidth / 2;
		var y0 = -totalHeight / 2;
		var labels = new List<(FlowchartLabelBox Box, double X, double Y)>(texts.Count);
		for (var i = 0; i < texts.Count; i++)
		{
			var (box, x, y) = texts[i];

			// The body lines all start at the same x, which an HTML label's div shows whatever its text-align.
			box.AlignStart = i >= 2;
			labels.Add((box, i < 2 ? x : x0 + (Padding / 2), y - (totalHeight / 2) + Padding));
		}

		var divided = accumulated > typeHeight + nameHeight + Gap;
		var lineY = y0 + typeHeight + nameHeight + Gap;
		node.Labels = labels;
		if (measure.HandDrawn is { } hand)
		{
			// addText measures the type, the name and each body line, empty or not.
			hand.Queue(2 + content.Body.Count, () =>
			{
				var options = hand.NodeOverrides(node.CssCompiledStyles, node.CssStyles);
				var rect = RoughGenerator.Rectangle(x0, y0, totalWidth, totalHeight, options);
				var outer = new ShapeElement { Kind = ShapeElementKind.Rect, Class = "basic label-container outer-path", Rough = true, X = x0, Y = y0, Width = totalWidth, Height = totalHeight, Drawable = rect };
				List<ShapeElement> rough = [outer];
				if (divided)
				{
					var line = RoughGenerator.Line(x0, lineY, x0 + totalWidth, lineY, options);
					rough.Add(new ShapeElement { Kind = ShapeElementKind.Line, Class = "divider", Rough = true, X = x0, Y = lineY, Width = x0 + totalWidth, Height = lineY, Drawable = line });
				}

				// The node is as large as its group, whose strokes stray past the rectangle.
				Place(node, ShapeDrawings.BoundsOf(rough, null, default), rough);
			});
			return;
		}

		Place(node, new ShapeBounds(x0, y0, x0 + totalWidth, y0 + totalHeight), Classic(measure, node, x0, y0, totalWidth, totalHeight, divided, lineY));
	}

	private static void Place(FlowNode node, ShapeBounds bounds, List<ShapeElement> elements)
	{
		var geometry = new ShapeGeometry
		{
			Width = bounds.Width,
			Height = bounds.Height,
			Bounds = bounds,
			Elements = elements,
			Intersect = ShapeIntersect.Rect,
		};
		node.Geometry = geometry;
		node.Width = bounds.Width;
		node.Height = bounds.Height;
	}

	/// <summary>The rectangle and divider roughjs draws at roughness 0 with a solid fill, in any look but <c>handDrawn</c>.</summary>
	private static List<ShapeElement> Classic(FlowchartMeasure measure, FlowNode node, double x0, double y0, double totalWidth, double totalHeight, bool divided, double lineY)
	{
		var paint = RoughOutline.Paint(node);
		var elements = new List<ShapeElement>
		{
			new() { Kind = ShapeElementKind.Rect, Class = "basic label-container outer-path", Rough = true, X = x0, Y = y0, Width = totalWidth, Height = totalHeight, Roughjs = paint },
		};
		if (divided)
		{
			// The neo look draws the divider as a thin polygon, so that a gradient stroke has a box to paint.
			const double Thickness = RoughOutline.DividerThickness;
			ShapeElement divider;
			if (measure.Look == "neo")
			{
				divider = new ShapeElement
				{
					Kind = ShapeElementKind.Polygon,
					Class = "divider",
					Points = [new(x0, lineY), new(x0 + totalWidth, lineY), new(x0 + totalWidth, lineY + Thickness), new(x0, lineY + Thickness)],
					Roughjs = paint,
				};
			}
			else
			{
				divider = new ShapeElement { Kind = ShapeElementKind.Line, Class = "divider", X = x0, Y = lineY, Width = x0 + totalWidth, Height = lineY, Roughjs = paint };
			}

			elements.Add(divider);
		}

		return elements;
	}

	/// <summary>Whether a <c>font-weight</c> value draws a bold face: <c>bold</c>, <c>bolder</c> or a weight of 600 or more.</summary>
	private static bool IsBold(string? weight)
	{
		if (weight is null)
		{
			return false;
		}

		weight = weight.Replace("!important", "", StringComparison.Ordinal).Trim();
		return weight is "bold" or "bolder"
			|| (int.TryParse(weight, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number) && number >= 600);
	}

	/// <summary>
	/// <c>addText</c>'s <c>createText</c>: Markdown, at <c>calculateTextWidth</c> of the text and 50, in bold for the name.
	/// </summary>
	private static FlowchartLabelBox Text(FlowchartMeasure measure, FontSpec configFont, string text, bool bold, bool html)
	{
		var width = MermaidText.CalculateTextWidth(text, configFont, measure.Font.Measurer) + 50;
		var lines = html
			? FlowchartLabelText.Lines(text, FlowchartLabelType.Markdown, true, measure.MarkdownAutoWrap)
			: FlowchartLabels.SvgLines(text, FlowchartLabelType.Markdown);
		if (bold)
		{
			for (var i = 0; i < lines.Count; i++)
			{
				var bolded = new List<LabelRun>(lines[i].Count);
				foreach (var run in lines[i])
				{
					bolded.Add(run with { Bold = true });
				}

				lines[i] = bolded;
			}
		}

		var box = html
			? FlowchartLabelText.Measure(lines, measure.Font, width, 0, true)
			: FlowchartLabelText.MeasureSvg(lines, measure.Font, width, 0, false);
		box.AtTextOrigin = !html;
		return box;
	}
}
