// Upstream: packages/mermaid/src/diagrams/treeView/renderer.ts
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// Writes a <see cref="TreeViewLayout"/> as <c>draw</c> builds its DOM: <c>g.tree-view</c> with a group per row,
/// holding its highlight, its icon in a nested <c>svg</c>, its label and its description, and the lines between rows.
/// </summary>
internal static class TreeViewRenderer
{
	private const double IconSize = 14;

	public static void Render(TreeViewLayout layout, SvgWriter svg, string svgId)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var icons = 0;
		svg.StartElement("g");
		svg.WriteAttribute("class", "tree-view");
		foreach (var part in layout.Parts)
		{
			switch (part)
			{
				case TreeViewRow row:
					Row(row, svg, svgId, ref icons);
					break;
				case TreeViewLine line:
					svg.StartElement("line");
					svg.WriteAttribute("x1", line.X1);
					svg.WriteAttribute("y1", line.Y1);
					svg.WriteAttribute("x2", line.X2);
					svg.WriteAttribute("y2", line.Y2);
					svg.WriteAttribute("stroke-width", layout.LineThickness);
					svg.WriteAttribute("class", "treeView-node-line");
					svg.EndElement();
					break;
			}
		}

		svg.EndElement();
	}

	private static void Row(TreeViewRow row, SvgWriter svg, string svgId, ref int icons)
	{
		svg.StartElement("g");
		if (row.Highlight is { } highlight)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("x", highlight.X);
			svg.WriteAttribute("y", highlight.Y);
			svg.WriteAttribute("width", highlight.Width);
			svg.WriteAttribute("height", highlight.Height);
			svg.WriteAttribute("rx", 3);
			svg.WriteAttribute("class", "treeView-highlight-bg");
			svg.EndElement();
		}

		if (row.Icon is { } icon)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "treeView-node-icon");
			svg.WriteAttribute("transform", new SvgTranslate(row.IconX, row.IconY));
			Icon(svg, icon, svgId + "-icon" + icons++.ToString(CultureInfo.InvariantCulture) + "-");
			svg.EndElement();
		}

		Text(svg, row.Name, row.Classes, row.LabelX, row.CenterY);
		if (row.Description is { } description)
		{
			Text(svg, description, "treeView-node-description", row.DescriptionX, row.CenterY);
		}

		svg.EndElement();
	}

	private static void Text(SvgWriter svg, string text, string classes, double x, double y)
	{
		svg.StartElement("text");
		svg.WriteAttribute("dominant-baseline", "middle");
		svg.WriteAttribute("class", classes);
		svg.WriteAttribute("x", x);
		svg.WriteAttribute("y", y);
		svg.WriteText(text);
		svg.EndElement();
	}

	/// <summary><c>getIconSVG</c>'s <c>svg</c> of the icon, 14 square.</summary>
	private static void Icon(SvgWriter svg, MermaidIcon icon, string idPrefix)
	{
		var (left, top, width, height, transform) = icon.Drawing();
		svg.StartElement("svg");
		svg.WriteAttribute("width", IconSize);
		svg.WriteAttribute("height", IconSize);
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
	}
}
