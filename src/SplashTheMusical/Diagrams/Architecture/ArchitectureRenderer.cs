// Upstream: packages/mermaid/src/diagrams/architecture/architectureRenderer.ts and svgDraw.ts
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// Draws an <see cref="ArchitectureLayout"/> as <c>architectureRenderer.ts</c>'s <c>draw</c> does: the edges, then the
/// services and junctions, then the groups, each in a <c>g</c> of its own with mermaid.js's ids and classes. An icon is
/// the sanitized content of the <see cref="MermaidIcon"/> in a nested <c>svg</c>. A service's icon text, which
/// mermaid.js writes as HTML in a <c>foreignObject</c>, is SVG text, white as the HTML is, centred on the blank icon. A
/// label is <c>createText</c>'s SVG text without the empty background <c>rect</c> and without the
/// <c>font-style</c> and <c>font-weight</c> of each word, which are the defaults.
/// </summary>
internal static class ArchitectureRenderer
{
	public static void Render(ArchitectureLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		var idPrefix = context.SvgId + "-";
		svg.StartElement("g");
		svg.WriteAttribute("class", "architecture-edges");
		foreach (var edge in layout.Edges)
		{
			WriteEdge(svg, edge, layout.FontSize, idPrefix);
		}

		svg.EndElement();

		var icons = 0;
		svg.StartElement("g");
		svg.WriteAttribute("class", "architecture-services");
		foreach (var service in layout.Services)
		{
			WriteService(svg, service, layout.FontSize, idPrefix, ref icons);
		}

		foreach (var junction in layout.Junctions)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "architecture-junction");
			svg.WriteAttribute("transform", $"translate({junction.X},{junction.Y})");
			svg.StartElement("g");
			svg.StartElement("rect");
			svg.WriteAttribute("id", idPrefix + "node-" + junction.Id);
			svg.WriteAttribute("fill-opacity", "0");
			svg.WriteAttribute("width", junction.Size);
			svg.WriteAttribute("height", junction.Size);
			svg.EndElement();
			svg.EndElement();
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "architecture-groups");
		foreach (var group in layout.Groups)
		{
			WriteGroup(svg, group, layout.FontSize, idPrefix, context.Look.CornerRadius, ref icons);
		}

		svg.EndElement();
	}

	private static void WriteEdge(SvgWriter svg, ArchitectureEdgeDrawing edge, double fontSize, string idPrefix)
	{
		svg.StartElement("g");
		svg.StartElement("path");
		svg.WriteAttribute("d", $"M {edge.Start.X},{edge.Start.Y} L {edge.Middle.X},{edge.Middle.Y} L{edge.End.X},{edge.End.Y}");
		svg.WriteAttribute("class", "edge");
		svg.WriteAttribute("id", idPrefix + "L_" + edge.Source + "_" + edge.Target + "_0");
		svg.EndElement();
		foreach (var arrow in (ReadOnlySpan<ArchitectureArrow?>)[edge.SourceArrow, edge.TargetArrow])
		{
			if (arrow is { } a)
			{
				svg.StartElement("polygon");
				svg.WriteAttribute("points", a.Points);
				svg.WriteAttribute("transform", $"translate({a.X},{a.Y})");
				svg.WriteAttribute("class", "arrow");
				svg.EndElement();
			}
		}

		if (edge.Label is { } label)
		{
			WriteLabel(svg, label, fontSize);
		}

		svg.EndElement();
	}

	private static void WriteService(SvgWriter svg, ArchitectureServiceDrawing service, double fontSize, string idPrefix, ref int icons)
	{
		svg.StartElement("g");
		svg.WriteAttribute("id", idPrefix + "service-" + service.Id);
		svg.WriteAttribute("class", "architecture-service");
		svg.WriteAttribute("transform", $"translate({service.X},{service.Y})");
		if (service.Title is { } title)
		{
			WriteLabel(svg, title, fontSize);
		}

		svg.StartElement("g");
		if (service.Icon is { } icon)
		{
			WriteIcon(svg, icon, service.IconSize, idPrefix + "icon" + icons++.ToString(System.Globalization.CultureInfo.InvariantCulture) + "-");
			if (service.IconText is { } text)
			{
				WriteIconText(svg, text, service.IconSize);
			}
		}
		else
		{
			var size = service.IconSize;
			svg.StartElement("path");
			svg.WriteAttribute("class", "node-bkg");
			svg.WriteAttribute("id", idPrefix + "node-" + service.Id);
			svg.WriteAttribute("d", $"M0,{size} V5 Q0,0 5,0 H{size - 5} Q{size},0 {size},5 V{size} Z");
			svg.EndElement();
		}

		svg.EndElement();
		svg.EndElement();
	}

	private static void WriteGroup(SvgWriter svg, ArchitectureGroupDrawing group, double fontSize, string idPrefix, double? cornerRadius, ref int icons)
	{
		svg.StartElement("rect");
		svg.WriteAttribute("id", idPrefix + "group-" + group.Id);
		svg.WriteAttribute("x", group.Box.X);
		svg.WriteAttribute("y", group.Box.Y);
		svg.WriteAttribute("width", group.Box.Width);
		svg.WriteAttribute("height", group.Box.Height);
		if (cornerRadius is > 0 and var radius)
		{
			svg.WriteAttribute("rx", radius);
			svg.WriteAttribute("ry", radius);
		}

		svg.WriteAttribute("class", "node-bkg");
		svg.EndElement();
		svg.StartElement("g");
		if (group.Icon is { } icon)
		{
			svg.StartElement("g");
			svg.WriteAttribute("transform", $"translate({group.IconX}, {group.IconY})");
			WriteIcon(svg, icon, group.IconSize, idPrefix + "icon" + icons++.ToString(System.Globalization.CultureInfo.InvariantCulture) + "-");
			svg.EndElement();
		}

		if (group.Title is { } title)
		{
			WriteLabel(svg, title, fontSize);
		}

		svg.EndElement();
	}

	/// <summary><c>getIconSVG</c>'s nested <c>svg</c> of the icon, <paramref name="size"/> square.</summary>
	private static void WriteIcon(SvgWriter svg, MermaidIcon icon, double size, string idPrefix)
	{
		var (left, top, width, height, transform) = icon.Drawing();
		svg.StartElement("g");
		svg.StartElement("svg");
		svg.WriteAttribute("width", size);
		svg.WriteAttribute("height", size);
		svg.WriteAttribute("viewBox", $"{left} {top} {width} {height}");
		if (transform is not null)
		{
			svg.StartElement("g");
			svg.WriteAttribute("transform", transform);
		}

		foreach (var element in icon.Content)
		{
			FlowchartPictures.WriteContent(svg, element, idPrefix);
		}

		if (transform is not null)
		{
			svg.EndElement();
		}

		svg.EndElement();
		svg.EndElement();
	}

	private static void WriteIconText(SvgWriter svg, ArchitectureIconText text, double iconSize)
	{
		if (text.Lines.Count == 0)
		{
			return;
		}

		svg.StartElement("g");
		svg.StartElement("text");
		svg.WriteAttribute("class", "node-icon-text");
		svg.WriteAttribute("text-anchor", "middle");
		for (var i = 0; i < text.Lines.Count; i++)
		{
			svg.StartElement("tspan");
			svg.WriteAttribute("x", iconSize / 2);
			svg.WriteAttribute("y", text.FirstBaseline + (i * text.LineHeight));
			svg.WriteText(text.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
		svg.EndElement();
	}

	/// <summary>
	/// <c>createText</c>'s SVG text in the <c>g</c> the renderer places: an outer <c>tspan</c> per line, 1.1em apart,
	/// holding a <c>tspan</c> per word.
	/// </summary>
	private static void WriteLabel(SvgWriter svg, ArchitectureLabel label, double fontSize)
	{
		svg.StartElement("g");
		svg.WriteAttribute("alignment-baseline", "middle");
		svg.WriteAttribute("dominant-baseline", label.Baseline);
		svg.WriteAttribute("text-anchor", label.Anchor);
		svg.WriteAttribute("transform", label.Transform);
		svg.StartElement("g");
		svg.StartElement("text");
		var lines = label.Text.Lines;
		for (var i = 0; i < lines.Count; i++)
		{
			if (lines[i].Count == 0)
			{
				continue;
			}

			svg.StartElement("tspan");
			svg.WriteAttribute("class", "text-outer-tspan row");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", ((i * 1.1) - 0.1) * fontSize);
			svg.WriteAttribute("dy", 1.1 * fontSize);
			foreach (var word in lines[i])
			{
				svg.StartElement("tspan");
				svg.WriteAttribute("class", "text-inner-tspan");
				svg.WriteText(word.Text);
				svg.EndElement();
			}

			svg.EndElement();
		}

		svg.EndElement();
		svg.EndElement();
		svg.EndElement();
	}
}
