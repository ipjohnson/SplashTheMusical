// Upstream: packages/mermaid/src/diagrams/wardley/wardleyRenderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// Writes a <see cref="WardleyLayout"/> as <c>draw</c> builds its DOM: the <c>g.wardley-map</c> with its shapes in the
/// order <c>draw</c> appends them, and the three markers <c>arrow-ID</c>, <c>link-arrow-end-ID</c> and
/// <c>link-arrow-start-ID</c>.
/// </summary>
/// <remarks>
/// mermaid.js appends its <c>defs</c> after the map, and STM writes them before it, so the attribute output has read
/// each marker before a line names it. Both draw the same. A paint outside <see cref="SvgValues.IsAllowedPaint"/> is
/// left out, as the browser ignores it.
/// </remarks>
internal static class WardleyRenderer
{
	public static void Render(WardleyLayout layout, SvgWriter svg, string svgId)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("defs");
		Marker(svg, "arrow-" + svgId, "6", "auto-start-reverse", 9, "M 0 0 L 10 5 L 0 10 z", layout.EvolutionStroke);
		Marker(svg, "link-arrow-end-" + svgId, "5", "auto", 9, "M 0 0 L 10 5 L 0 10 z", layout.LinkStroke);
		Marker(svg, "link-arrow-start-" + svgId, "5", "auto", 1, "M 10 0 L 0 5 L 10 10 z", layout.LinkStroke);
		svg.EndElement();
		Write(svg, layout.Map, svgId);
	}

	private static void Marker(SvgWriter svg, string id, string size, string orient, double refX, string path, string? fill)
	{
		svg.StartElement("marker");
		svg.WriteAttribute("id", id);
		svg.WriteAttribute("viewBox", "0 0 10 10");
		svg.WriteAttribute("refX", refX);
		svg.WriteAttribute("refY", 5);
		svg.WriteAttribute("markerWidth", size);
		svg.WriteAttribute("markerHeight", size);
		svg.WriteAttribute("orient", orient);
		svg.StartElement("path");
		svg.WriteAttribute("d", path);
		Paint(svg, "fill", fill);
		svg.WriteAttribute("stroke", "none");
		svg.EndElement();
		svg.EndElement();
	}

	private static void Write(SvgWriter svg, WardleyShape shape, string svgId)
	{
		switch (shape)
		{
			case WardleyGroup group:
				svg.StartElement("g");
				Class(svg, group.Class);
				foreach (var child in group.Children)
				{
					Write(svg, child, svgId);
				}

				svg.EndElement();
				break;
			case WardleyLine line:
				svg.StartElement("line");
				Class(svg, line.Class);
				Coordinate(svg, "x1", line.X1);
				Coordinate(svg, "y1", line.Y1);
				Coordinate(svg, "x2", line.X2);
				Coordinate(svg, "y2", line.Y2);
				Paint(svg, "stroke", line.Stroke);
				if (line.StrokeWidth > 0)
				{
					svg.WriteAttribute("stroke-width", line.StrokeWidth);
				}

				if (line.DashArray is { } dash)
				{
					svg.WriteAttribute("stroke-dasharray", dash);
				}

				if (line.Opacity is { } opacity)
				{
					svg.WriteAttribute("opacity", opacity);
				}

				MarkerAttribute(svg, "marker-end", line.MarkerEnd, svgId);
				MarkerAttribute(svg, "marker-start", line.MarkerStart, svgId);
				svg.EndElement();
				break;
			case WardleyCircle circle:
				svg.StartElement("circle");
				Class(svg, circle.Class);
				svg.WriteAttribute("cx", circle.Cx);
				svg.WriteAttribute("cy", circle.Cy);
				svg.WriteAttribute("r", circle.R);
				Paint(svg, "fill", circle.Fill);
				Paint(svg, "stroke", circle.Stroke);
				svg.WriteAttribute("stroke-width", circle.StrokeWidth);
				svg.EndElement();
				break;
			case WardleyRect rect:
				svg.StartElement("rect");
				Class(svg, rect.Class);
				if (rect.X is { } x)
				{
					svg.WriteAttribute("x", x);
				}

				if (rect.Y is { } y)
				{
					svg.WriteAttribute("y", y);
				}

				svg.WriteAttribute("width", rect.Width);
				svg.WriteAttribute("height", rect.Height);
				Paint(svg, "fill", rect.Fill);
				Paint(svg, "stroke", rect.Stroke);
				if (rect.StrokeWidth is { } strokeWidth)
				{
					svg.WriteAttribute("stroke-width", strokeWidth);
				}

				if (rect.Radius is { } radius)
				{
					svg.WriteAttribute("rx", radius);
					svg.WriteAttribute("ry", radius);
				}

				svg.EndElement();
				break;
			case WardleyArrowPath arrow:
				var p = arrow.Points;
				svg.StartElement("path");
				svg.WriteAttribute(
					"d",
					$"M {p[0].X} {p[0].Y} L {p[1].X} {p[1].Y} L {p[2].X} {p[2].Y} L {p[3].X} {p[3].Y} L {p[4].X} {p[4].Y} L {p[5].X} {p[5].Y} L {p[6].X} {p[6].Y} Z");
				Paint(svg, "fill", arrow.Fill);
				Paint(svg, "stroke", arrow.Stroke);
				svg.WriteAttribute("stroke-width", 1);
				svg.EndElement();
				break;
			case WardleyText text:
				svg.StartElement("text");
				Class(svg, text.Class);
				Coordinate(svg, "x", text.X);
				Coordinate(svg, "y", text.Y);
				Paint(svg, "fill", text.Fill);
				svg.WriteAttribute("font-size", text.FontSize);
				if (text.FontWeight is { } weight)
				{
					svg.WriteAttribute("font-weight", weight);
				}

				if (text.Anchor is { } anchor)
				{
					svg.WriteAttribute("text-anchor", anchor);
				}

				if (text.Baseline is { } baseline)
				{
					svg.WriteAttribute("dominant-baseline", baseline);
				}

				if (text.Rotation is { } rotation && double.IsFinite(rotation.Angle) && double.IsFinite(rotation.X) && double.IsFinite(rotation.Y))
				{
					svg.WriteAttribute("transform", $"rotate({rotation.Angle} {rotation.X} {rotation.Y})");
				}

				svg.WriteText(text.Text);
				svg.EndElement();
				break;
		}
	}

	/// <summary>
	/// A coordinate, left out when it is not finite. mermaid.js writes <c>NaN</c> for a link whose ends share a place,
	/// and Chromium ignores it and takes 0.
	/// </summary>
	private static void Coordinate(SvgWriter svg, string name, double value)
	{
		if (double.IsFinite(value))
		{
			svg.WriteAttribute(name, value);
		}
	}

	private static void Class(SvgWriter svg, string? cls)
	{
		if (cls is not null)
		{
			svg.WriteAttribute("class", cls);
		}
	}

	private static void MarkerAttribute(SvgWriter svg, string name, WardleyMarker marker, string svgId)
	{
		var prefix = marker switch
		{
			WardleyMarker.Trend => "url(#arrow-",
			WardleyMarker.LinkEnd => "url(#link-arrow-end-",
			WardleyMarker.LinkStart => "url(#link-arrow-start-",
			_ => null,
		};
		if (prefix is not null)
		{
			svg.WriteAttribute(name, prefix + svgId + ")");
		}
	}

	private static void Paint(SvgWriter svg, string name, string? value)
	{
		if (value is not null && SvgValues.IsAllowedPaint(value))
		{
			svg.WriteAttribute(name, value);
		}
	}
}
