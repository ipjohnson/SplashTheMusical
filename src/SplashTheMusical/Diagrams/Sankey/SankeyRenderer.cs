// Upstream: packages/mermaid/src/diagrams/sankey/sankeyRenderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// Writes a <see cref="SankeyLayout"/> as <c>draw</c> builds its DOM: <c>g.nodes</c> with a group and a rect per node,
/// <c>g.node-labels</c> with a text per node, or two with <c>labelStyle: outlined</c>, and <c>g.links</c> with a group
/// per link that holds its gradient and its path.
/// </summary>
/// <remarks>
/// mermaid.js gives each <c>g.link</c> <c>mix-blend-mode: multiply</c> in a <c>style</c> attribute, which
/// <see cref="SvgWriter"/> does not write. The <c>.link</c> rule of <see cref="SankeyStyles"/> sets it too, so the
/// stylesheet output draws the same. The attribute output has no blend modes, so where links cross it draws them over
/// each other.
/// </remarks>
internal static class SankeyRenderer
{
	public static void Render(SankeyLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("g");
		svg.WriteAttribute("class", "nodes");
		foreach (var node in layout.Nodes)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "node");
			svg.WriteAttribute("id", node.ElementId);
			svg.WriteAttribute("transform", $"translate({node.X0},{node.Y0})");
			svg.WriteAttribute("x", node.X0);
			svg.WriteAttribute("y", node.Y0);
			svg.StartElement("rect");
			svg.WriteAttribute("height", node.Y1 - node.Y0);
			svg.WriteAttribute("width", node.X1 - node.X0);
			if (node.Fill is { } fill)
			{
				svg.WriteAttribute("fill", fill);
			}

			svg.EndElement();
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "node-labels");
		svg.WriteAttribute("font-size", 14);
		if (layout.Outlined)
		{
			Labels(layout, svg, "sankey-label-bg");
			Labels(layout, svg, "sankey-label-fg");
		}
		else
		{
			Labels(layout, svg, null);
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "links");
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("stroke-opacity", 0.5);
		foreach (var link in layout.Links)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "link");
			if (link.GradientId is { } gradientId)
			{
				svg.StartElement("linearGradient");
				svg.WriteAttribute("id", gradientId);
				svg.WriteAttribute("gradientUnits", "userSpaceOnUse");
				svg.WriteAttribute("x1", link.GradientX1);
				svg.WriteAttribute("x2", link.GradientX2);
				Stop(svg, "0%", link.StartColor);
				Stop(svg, "100%", link.EndColor);
				svg.EndElement();
			}

			svg.StartElement("path");
			svg.WriteAttribute("d", link.Path);
			if (link.Stroke is { } stroke)
			{
				svg.WriteAttribute("stroke", stroke);
			}

			svg.WriteAttribute("stroke-width", link.StrokeWidth);
			svg.EndElement();
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void Labels(SankeyLayout layout, SvgWriter svg, string? className)
	{
		foreach (var label in layout.Labels)
		{
			svg.StartElement("text");
			if (className is not null)
			{
				svg.WriteAttribute("class", className);
			}

			svg.WriteAttribute("x", label.X);
			svg.WriteAttribute("y", label.Y);
			svg.WriteAttribute("dy", layout.LabelDy);
			svg.WriteAttribute("text-anchor", label.AnchorEnd ? "end" : "start");
			svg.WriteText(label.Text);
			svg.EndElement();
		}
	}

	private static void Stop(SvgWriter svg, string offset, string? color)
	{
		svg.StartElement("stop");
		svg.WriteAttribute("offset", offset);
		if (color is not null)
		{
			svg.WriteAttribute("stop-color", color);
		}

		svg.EndElement();
	}
}
