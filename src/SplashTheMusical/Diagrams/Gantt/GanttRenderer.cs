// Upstream: packages/mermaid/src/diagrams/gantt/ganttRenderer.js
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// Draws a <see cref="GanttLayout"/> as <c>ganttRenderer.js</c> appends its elements: the excluded days, the bottom
/// axis and the top axis, the section bands, the task bars and then their texts, the section titles, the today marker
/// and the title.
/// </summary>
/// <remarks>
/// mermaid.js sets the axis labels' <c>text-anchor</c> as a <c>style</c>, which the SVG writer does not write, so it is
/// an attribute. The attributes <c>transform-origin</c> and <c>text-height</c> are outside the writer's allowlist and
/// draw nothing without the <c>.milestone</c> rule's <c>transform</c>, which a milestone's <c>transform</c> attribute
/// stands in for.
/// </remarks>
internal static class GanttRenderer
{
	public static void Render(GanttLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var drawing = layout.Drawing;
		if (drawing.Excludes.Count > 0)
		{
			svg.StartElement("g");
			foreach (var range in drawing.Excludes)
			{
				svg.StartElement("rect");
				svg.WriteAttribute("id", range.Id);
				svg.WriteAttribute("x", range.X);
				svg.WriteAttribute("y", range.Y);
				svg.WriteAttribute("width", range.Width);
				svg.WriteAttribute("height", range.Height);
				svg.WriteAttribute("class", "exclude-range");
				svg.EndElement();
			}

			svg.EndElement();
		}

		Axis(svg, drawing.BottomAxis);
		if (drawing.TopAxis is { } top)
		{
			Axis(svg, top);
		}

		svg.StartElement("g");
		foreach (var band in drawing.Bands)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", band.Y);
			svg.WriteAttribute("width", band.Width);
			svg.WriteAttribute("height", band.Height);
			svg.WriteAttribute("class", band.Class);
			svg.EndElement();
		}

		svg.EndElement();
		Bars(svg, drawing.Bars);
		SectionTitles(svg, drawing.SectionTitles);
		if (drawing.Today is { } today)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "today");
			svg.StartElement("line");
			svg.WriteAttribute("x1", today.X);
			svg.WriteAttribute("x2", today.X);
			svg.WriteAttribute("y1", today.Y1);
			svg.WriteAttribute("y2", today.Y2);
			svg.WriteAttribute("class", today.StyleClass is { } style ? "today " + style : "today");
			svg.EndElement();
			svg.EndElement();
		}

		svg.StartElement("text");
		svg.WriteAttribute("x", drawing.Title.X);
		svg.WriteAttribute("y", drawing.Title.Y);
		svg.WriteAttribute("class", "titleText");
		svg.WriteText(drawing.Title.Text);
		svg.EndElement();
	}

	/// <summary>d3's axis in a <c>g.grid</c>, with the label attributes <c>makeGrid</c> sets.</summary>
	private static void Axis(SvgWriter svg, GanttAxis axis)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "grid");
		svg.WriteAttribute("transform", string.Concat("translate(", JsNumber.ToString(axis.TranslateX), ", ", JsNumber.ToString(axis.TranslateY), ")"));
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("font-size", 10);
		svg.WriteAttribute("font-family", "sans-serif");
		svg.WriteAttribute("text-anchor", "middle");
		svg.StartElement("path");
		svg.WriteAttribute("class", "domain");
		svg.WriteAttribute("stroke", "currentColor");
		svg.WriteAttribute("d", axis.Domain);
		svg.EndElement();
		var k = axis.Top ? -1 : 1;
		foreach (var tick in axis.Ticks)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "tick");
			svg.WriteAttribute("opacity", 1);
			svg.WriteAttribute("transform", string.Concat("translate(", JsNumber.ToString(tick.X), ",0)"));
			svg.StartElement("line");
			svg.WriteAttribute("stroke", "currentColor");
			svg.WriteAttribute("y2", k * axis.TickSize);
			svg.EndElement();
			svg.StartElement("text");
			svg.WriteAttribute("fill", "#000");
			svg.WriteAttribute("y", k * 3);
			svg.WriteAttribute("dy", axis.Top ? "0em" : "1em");
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("stroke", "none");
			svg.WriteAttribute("font-size", 10);
			svg.WriteText(tick.Label);
			svg.EndElement();
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void Bars(SvgWriter svg, IReadOnlyList<GanttBar> bars)
	{
		svg.StartElement("g");
		foreach (var bar in bars)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("id", bar.Id);
			svg.WriteAttribute("rx", 3);
			svg.WriteAttribute("ry", 3);
			svg.WriteAttribute("x", bar.X);
			svg.WriteAttribute("y", bar.Y);
			svg.WriteAttribute("width", bar.Width);
			svg.WriteAttribute("height", bar.Height);
			if (bar.Task.Milestone)
			{
				var cx = JsNumber.ToString(bar.CenterX);
				var cy = JsNumber.ToString(bar.CenterY);
				svg.WriteAttribute("transform", string.Concat("translate(", cx, ",", cy, ") rotate(45) scale(0.8,0.8) translate(", JsNumber.ToString(-bar.CenterX), ",", JsNumber.ToString(-bar.CenterY), ")"));
			}

			svg.WriteAttribute("class", bar.Class);
			svg.EndElement();
		}

		foreach (var bar in bars)
		{
			var text = bar.Text;
			svg.StartElement("text");
			svg.WriteAttribute("id", text.Id);
			svg.WriteAttribute("font-size", text.FontSize);
			svg.WriteAttribute("x", text.X);
			svg.WriteAttribute("y", text.Y);
			svg.WriteAttribute("class", text.Class);
			svg.WriteText(text.Text);
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void SectionTitles(SvgWriter svg, IReadOnlyList<GanttSectionTitle> titles)
	{
		svg.StartElement("g");
		foreach (var title in titles)
		{
			svg.StartElement("text");
			svg.WriteAttribute("dy", JsNumber.ToString(title.Dy) + "em");
			svg.WriteAttribute("x", 10);
			svg.WriteAttribute("y", title.Y);
			svg.WriteAttribute("font-size", title.FontSize);
			svg.WriteAttribute("class", title.Class);
			for (var j = 0; j < title.Rows.Count; j++)
			{
				svg.StartElement("tspan");
				svg.WriteAttribute("alignment-baseline", "central");
				svg.WriteAttribute("x", "10");
				if (j > 0)
				{
					svg.WriteAttribute("dy", "1em");
				}

				svg.WriteText(title.Rows[j]);
				svg.EndElement();
			}

			svg.EndElement();
		}

		svg.EndElement();
	}
}
