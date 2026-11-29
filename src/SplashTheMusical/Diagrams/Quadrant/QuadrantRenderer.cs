// Upstream: packages/mermaid/src/diagrams/quadrant-chart/quadrantRenderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// Writes a <see cref="QuadrantLayout"/> as <c>quadrantRenderer.ts</c>'s <c>draw</c> builds its DOM: a <c>g.main</c>
/// with the groups <c>quadrants</c>, <c>border</c>, <c>data-points</c>, <c>labels</c> and <c>title</c>, in that order.
/// </summary>
/// <remarks>
/// mermaid.js sets each border line's <c>stroke</c> and <c>stroke-width</c> in a <c>style</c> attribute. No rule of the
/// stylesheet matches a <c>line</c>, so STM writes them as presentation attributes, which draw the same. A colour that
/// is not a paint, such as <c>ff0000</c>, is left out, as the browser ignores it.
/// </remarks>
internal static class QuadrantRenderer
{
	public static void Render(QuadrantLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("g");
		svg.WriteAttribute("class", "main");

		svg.StartElement("g");
		svg.WriteAttribute("class", "quadrants");
		foreach (var quadrant in layout.Quadrants)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "quadrant");
			svg.StartElement("rect");
			svg.WriteAttribute("x", quadrant.X);
			svg.WriteAttribute("y", quadrant.Y);
			svg.WriteAttribute("width", quadrant.Width);
			svg.WriteAttribute("height", quadrant.Height);
			Paint(svg, "fill", quadrant.Fill);
			svg.EndElement();
			Text(svg, quadrant.Text);
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "border");
		foreach (var line in layout.BorderLines)
		{
			svg.StartElement("line");
			svg.WriteAttribute("x1", line.X1);
			svg.WriteAttribute("y1", line.Y1);
			svg.WriteAttribute("x2", line.X2);
			svg.WriteAttribute("y2", line.Y2);
			Paint(svg, "stroke", line.Stroke);
			svg.WriteAttribute("stroke-width", line.StrokeWidth);
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "data-points");
		foreach (var point in layout.Points)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "data-point");
			svg.StartElement("circle");
			svg.WriteAttribute("cx", point.X);
			svg.WriteAttribute("cy", point.Y);
			svg.WriteAttribute("r", point.Radius);
			Paint(svg, "fill", point.Fill);
			Paint(svg, "stroke", point.Stroke);
			svg.WriteAttribute("stroke-width", point.StrokeWidth);
			svg.EndElement();
			Text(svg, point.Text);
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "labels");
		foreach (var label in layout.AxisLabels)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "label");
			Text(svg, label);
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "title");
		if (layout.Title is { } title)
		{
			Text(svg, title);
		}

		svg.EndElement();
		svg.EndElement();
	}

	private static void Text(SvgWriter svg, QuadrantText text)
	{
		svg.StartElement("text");
		svg.WriteAttribute("x", 0);
		svg.WriteAttribute("y", 0);
		Paint(svg, "fill", text.Fill);
		svg.WriteAttribute("font-size", text.FontSize);
		svg.WriteAttribute("dominant-baseline", text.Hanging ? "hanging" : "middle");
		svg.WriteAttribute("text-anchor", text.Start ? "start" : "middle");
		svg.WriteAttribute("transform", "translate(" + JsNumber.ToString(text.X) + ", " + JsNumber.ToString(text.Y) + ") rotate(" + JsNumber.ToString(text.Rotation) + ")");
		svg.WriteText(text.Text);
		svg.EndElement();
	}

	private static void Paint(SvgWriter svg, string name, string? value)
	{
		if (value is not null && SvgValues.IsAllowedPaint(value))
		{
			svg.WriteAttribute(name, value);
		}
	}
}
