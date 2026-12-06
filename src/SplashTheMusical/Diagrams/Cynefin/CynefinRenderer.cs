// Upstream: packages/mermaid/src/diagrams/cynefin/cynefinRenderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// Writes a <see cref="CynefinLayout"/> as <c>draw</c> builds its DOM: the accessibility title and description, then a
/// group moved by the padding with the backgrounds, the boundaries, the confusion ellipse, the domain labels and
/// descriptions, the items, the arrows and the title.
/// </summary>
/// <remarks>
/// mermaid.js appends the arrowhead's <c>defs</c> after the group. STM writes it before, because the attribute output
/// draws a marker only at a path that follows it. Where the <c>defs</c> sits does not change the picture.
/// </remarks>
internal static class CynefinRenderer
{
	public static void Render(CynefinLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		WriteText(svg, "title", layout.AccessibilityTitle);
		WriteText(svg, "desc", layout.AccessibilityDescription);
		if (layout.Arrows.Count > 0)
		{
			svg.StartElement("defs");
			svg.StartElement("marker");
			svg.WriteAttribute("id", layout.MarkerId);
			svg.WriteAttribute("viewBox", "0 0 10 10");
			svg.WriteAttribute("refX", 9);
			svg.WriteAttribute("refY", 5);
			svg.WriteAttribute("markerWidth", 6);
			svg.WriteAttribute("markerHeight", 6);
			svg.WriteAttribute("orient", "auto-start-reverse");
			svg.StartElement("path");
			svg.WriteAttribute("d", "M 0 0 L 10 5 L 0 10 z");
			svg.WriteAttribute("class", "cynefinArrowHead");
			svg.EndElement();
			svg.EndElement();
			svg.EndElement();
		}

		svg.StartElement("g");
		svg.WriteAttribute("transform", new SvgTranslate(layout.Padding, layout.Padding));

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-backgrounds");
		foreach (var quadrant in layout.Quadrants)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("class", "cynefinDomain");
			svg.WriteAttribute("x", quadrant.X);
			svg.WriteAttribute("y", quadrant.Y);
			svg.WriteAttribute("width", quadrant.Width);
			svg.WriteAttribute("height", quadrant.Height);
			WriteFill(svg, quadrant.Fill);
			svg.WriteAttribute("fill-opacity", 0.4);
			svg.WriteAttribute("stroke", "none");
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-boundaries");
		foreach (var boundary in layout.Boundaries)
		{
			WriteCurve(svg, "cynefinBoundary", boundary);
		}

		WriteCurve(svg, "cynefinCliff", layout.Cliff);
		svg.EndElement();

		var confusion = layout.Confusion;
		var (left, right) = (confusion.X - confusion.RadiusX, confusion.X + confusion.RadiusX);
		svg.StartElement("path");
		svg.WriteAttribute("class", "cynefinConfusion");
		svg.WriteAttribute("d", $"M{left},{confusion.Y} A{confusion.RadiusX},{confusion.RadiusY} 0 1,1 {right},{confusion.Y} A{confusion.RadiusX},{confusion.RadiusY} 0 1,1 {left},{confusion.Y} Z");
		WriteFill(svg, confusion.Fill);
		svg.WriteAttribute("fill-opacity", 0.5);
		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-labels");
		foreach (var label in layout.DomainLabels)
		{
			WriteText(svg, "cynefinDomainLabel", label, "middle");
		}

		svg.EndElement();

		if (layout.Subtitles.Count > 0)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "cynefin-subtitles");
			foreach (var subtitle in layout.Subtitles)
			{
				WriteText(svg, "cynefinSubtitle", subtitle, "middle");
			}

			svg.EndElement();
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-items");
		foreach (var item in layout.Items)
		{
			svg.StartElement("g");
			svg.WriteAttribute("transform", new SvgTranslate(item.X, item.Y));
			svg.StartElement("rect");
			svg.WriteAttribute("class", item.Overflow ? "cynefinItemOverflow" : "cynefinItem");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", 0);
			svg.WriteAttribute("width", item.Width);
			svg.WriteAttribute("height", 26);
			svg.WriteAttribute("rx", 4);
			svg.WriteAttribute("ry", 4);
			WriteFill(svg, item.Fill);
			svg.WriteAttribute("fill-opacity", item.Overflow ? 0.6 : 0.95);
			svg.EndElement();
			WriteText(svg, "cynefinItemText", new CynefinText(item.Text, item.Width / 2, 13), "central");
			svg.EndElement();
		}

		svg.EndElement();

		if (layout.Arrows.Count > 0)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "cynefin-arrows");
			var marker = "url(#" + layout.MarkerId + ")";
			foreach (var arrow in layout.Arrows)
			{
				svg.StartElement("path");
				svg.WriteAttribute("class", "cynefinArrowLine");
				svg.WriteAttribute("d", $"M{arrow.X1},{arrow.Y1} Q{arrow.ControlX},{arrow.ControlY} {arrow.X2},{arrow.Y2}");
				svg.WriteAttribute("fill", "none");
				svg.WriteAttribute("marker-end", marker);
				svg.EndElement();
				if (arrow.Label is { } text)
				{
					WriteText(svg, "cynefinArrowLabel", new CynefinText(text, arrow.ControlX, arrow.ControlY - 6), "auto");
				}
			}

			svg.EndElement();
		}

		if (layout.Title is { } title)
		{
			WriteText(svg, "cynefinTitle", title, "middle");
		}

		svg.EndElement();
	}

	private static void WriteCurve(SvgWriter svg, string className, CynefinCurve curve)
	{
		svg.StartElement("path");
		svg.WriteAttribute("class", className);
		svg.WriteAttribute("d", curve);
		svg.WriteAttribute("fill", "none");
		svg.EndElement();
	}

	private static void WriteFill(SvgWriter svg, string? fill)
	{
		if (fill is not null)
		{
			svg.WriteAttribute("fill", fill);
		}
	}

	private static void WriteText(SvgWriter svg, string className, CynefinText text, string baseline)
	{
		svg.StartElement("text");
		svg.WriteAttribute("class", className);
		svg.WriteAttribute("x", text.X);
		svg.WriteAttribute("y", text.Y);
		svg.WriteAttribute("text-anchor", "middle");
		svg.WriteAttribute("dominant-baseline", baseline);
		svg.WriteText(text.Text);
		svg.EndElement();
	}

	private static void WriteText(SvgWriter svg, string name, string? text)
	{
		if (text is null)
		{
			return;
		}

		svg.StartElement(name);
		svg.WriteText(text);
		svg.EndElement();
	}
}
