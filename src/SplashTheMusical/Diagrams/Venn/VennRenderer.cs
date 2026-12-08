// Upstream: packages/mermaid/src/diagrams/venn/vennRenderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// Writes a <see cref="VennLayout"/> as <c>draw</c> builds its DOM: the title, then a group moved down by its height
/// that holds venn.js's <c>g.venn-area</c> of each subset, with its path and label, and the <c>g.venn-text-nodes</c>.
/// </summary>
/// <remarks>
/// The <c>style</c> attributes mermaid.js and venn.js write are the classes of <see cref="VennLayout.ElementRules"/>.
/// mermaid.js puts the title at <c>x="50%"</c> of a viewBox as wide as the chart, which STM writes as the number. A text
/// node is SVG text in place of the HTML of a <c>foreignObject</c>.
/// </remarks>
internal static class VennRenderer
{
	public static void Render(VennLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		if (layout.Title is { } title)
		{
			svg.StartElement("text");
			svg.WriteAttribute("class", title.StyleClass is { } titleClass ? "venn-title " + titleClass : "venn-title");
			svg.WriteAttribute("font-size", title.FontSize);
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("dominant-baseline", "middle");
			svg.WriteAttribute("x", title.X);
			svg.WriteAttribute("y", title.Y);
			svg.WriteText(title.Text);
			svg.EndElement();
		}

		svg.StartElement("g");
		svg.WriteAttribute("transform", new SvgTranslate(0, layout.OffsetY));
		foreach (var area in layout.Areas)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", area.ClassName);
			svg.WriteAttribute("data-venn-sets", string.Join('_', area.Sets));

			if (area.Rough is { } rough)
			{
				svg.StartElement("g");
				RoughElements.WritePaths(svg, rough);
				svg.EndElement();
			}
			else
			{
				svg.StartElement("path");
				svg.WriteAttribute("d", area.Path);
				if (area.PathStyleClass is { } pathClass)
				{
					svg.WriteAttribute("class", pathClass);
				}

				svg.EndElement();
			}

			svg.StartElement("text");
			svg.WriteAttribute("class", area.LabelStyleClass is { } labelClass ? "label " + labelClass : "label");
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("dy", ".35em");
			svg.WriteAttribute("x", area.LabelX);
			svg.WriteAttribute("y", area.LabelY);
			svg.StartElement("tspan");
			svg.WriteAttribute("x", area.LabelX);
			svg.WriteAttribute("y", area.LabelY);
			svg.WriteAttribute("dy", "0.35em");
			svg.WriteText(area.Label);
			svg.EndElement();
			svg.EndElement();

			svg.EndElement();
		}

		if (layout.HasTextNodes)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "venn-text-nodes");
			foreach (var textArea in layout.TextAreas)
			{
				WriteTextArea(textArea, svg);
			}

			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void WriteTextArea(VennTextAreaDrawing area, SvgWriter svg)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "venn-text-area");
		svg.WriteAttribute("font-size", area.FontSize);
		if (area.Debug is { } circle)
		{
			svg.StartElement("circle");
			svg.WriteAttribute("class", "venn-text-debug-circle");
			svg.WriteAttribute("cx", circle.X);
			svg.WriteAttribute("cy", circle.Y);
			svg.WriteAttribute("r", circle.Radius);
			svg.WriteAttribute("fill", "none");
			svg.WriteAttribute("stroke", "purple");
			svg.WriteAttribute("stroke-width", 1.5 * circle.Scale);
			svg.WriteAttribute("stroke-dasharray", $"{6 * circle.Scale} {4 * circle.Scale}");
			svg.EndElement();
		}

		foreach (var node in area.Nodes)
		{
			if (node.Debug is { } cell)
			{
				svg.StartElement("rect");
				svg.WriteAttribute("class", "venn-text-debug-cell");
				svg.WriteAttribute("x", cell.X);
				svg.WriteAttribute("y", cell.Y);
				svg.WriteAttribute("width", cell.Width);
				svg.WriteAttribute("height", cell.Height);
				svg.WriteAttribute("fill", "none");
				svg.WriteAttribute("stroke", "teal");
				svg.WriteAttribute("stroke-width", cell.Scale);
				svg.WriteAttribute("stroke-dasharray", $"{4 * cell.Scale} {3 * cell.Scale}");
				svg.EndElement();
			}

			var centre = node.X + (node.Width / 2);
			svg.StartElement("text");
			svg.WriteAttribute("class", node.StyleClass is { } nodeClass ? "venn-text-node " + nodeClass : "venn-text-node");
			svg.WriteAttribute("text-anchor", "middle");
			foreach (var (text, baseline) in node.Lines)
			{
				svg.StartElement("tspan");
				svg.WriteAttribute("x", centre);
				svg.WriteAttribute("y", baseline);
				svg.WriteText(text);
				svg.EndElement();
			}

			svg.EndElement();
		}

		svg.EndElement();
	}
}
