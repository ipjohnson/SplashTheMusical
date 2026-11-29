// Upstream: packages/mermaid/src/diagrams/pie/pieRenderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// Writes a <see cref="PieLayout"/> as <c>draw</c> builds its DOM: a group translated to the middle of the chart, which
/// holds the group of the outer circle, the slices and their percentages, then the title and a group per legend entry.
/// </summary>
/// <remarks>
/// mermaid.js gives a legend swatch its colour and a percentage its <c>text-anchor</c> in <c>style</c> attributes, which
/// <see cref="SvgWriter"/> does not write, so STM writes them as presentation attributes. No rule of the stylesheet
/// sets them, so they draw the same. A highlighted slice gets the stylesheet's <c>scale: 1.05</c> as a <c>transform</c>.
/// </remarks>
internal static class PieRenderer
{
	public static void Render(PieLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("g");
		svg.WriteAttribute("transform", "translate(225,225)");

		svg.StartElement("g");
		if (layout.PieTransform is { } pieTransform)
		{
			svg.WriteAttribute("transform", pieTransform);
		}

		svg.StartElement("circle");
		svg.WriteAttribute("cx", 0);
		svg.WriteAttribute("cy", 0);
		svg.WriteAttribute("r", layout.OuterCircleRadius);
		svg.WriteAttribute("class", "pieOuterCircle");
		svg.EndElement();

		foreach (var slice in layout.Slices)
		{
			svg.StartElement("path");
			svg.WriteAttribute("d", slice.Path);
			if (slice.Fill is { } fill)
			{
				svg.WriteAttribute("fill", fill);
			}

			svg.WriteAttribute("class", slice.ClassName);
			if (slice.Highlighted)
			{
				svg.WriteAttribute("transform", "scale(1.05)");
			}

			svg.EndElement();
		}

		foreach (var slice in layout.Slices)
		{
			svg.StartElement("text");
			svg.WriteAttribute("transform", slice.LabelTransform);
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("class", "slice");
			svg.WriteText(slice.Percent);
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("text");
		svg.WriteAttribute("x", 0);
		svg.WriteAttribute("y", -200);
		svg.WriteAttribute("class", "pieTitleText");
		svg.WriteText(layout.Title);
		svg.EndElement();

		foreach (var entry in layout.Legend)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "legend");
			svg.WriteAttribute("transform", entry.Transform);
			svg.StartElement("rect");
			svg.WriteAttribute("width", 18);
			svg.WriteAttribute("height", 18);
			if (entry.Color is { } color)
			{
				svg.WriteAttribute("fill", color);
				svg.WriteAttribute("stroke", color);
			}

			svg.EndElement();
			svg.StartElement("text");
			svg.WriteAttribute("x", 22);
			svg.WriteAttribute("y", 14);
			svg.WriteText(entry.Text);
			svg.EndElement();
			svg.EndElement();
		}

		svg.EndElement();
	}
}
