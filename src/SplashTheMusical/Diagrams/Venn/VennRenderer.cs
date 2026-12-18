// Upstream: packages/mermaid/src/diagrams/venn/vennRenderer.ts
using SplashTheMusical.Animations;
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
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each area and each area's text nodes,
	/// or <c>null</c>.
	/// </param>
	/// <param name="states">
	/// The states' overlays: the region a focus lights before each overlap, and the others on the areas after the text
	/// nodes, or <c>null</c>.
	/// </param>
	public static void Render(VennLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null)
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
		var animates = svg.RecordsLayers || animation is not null || states is not null;
		foreach (var area in layout.Areas)
		{
			var id = animates ? VennAnimation.Id(area.Sets) : null;
			if (id is not null && area.Sets.Count > 1 && states is not null)
			{
				WriteRegion(svg, states, id, layout, area);
			}

			var animated = Begin(svg, id, animation);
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
			End(svg, id, animated);
		}

		if (layout.HasTextNodes)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "venn-text-nodes");
			foreach (var textArea in layout.TextAreas)
			{
				var id = animates ? TextAreaId(layout, textArea) : null;
				var animated = Begin(svg, id, animation);
				WriteTextArea(textArea, svg);
				End(svg, id, animated);
			}

			svg.EndElement();
		}

		if (states is not null)
		{
			WriteStates(layout, svg, states);
		}

		svg.EndElement();
	}

	private static bool Begin(SvgWriter svg, string? id, AnimationStylesheet? animation)
	{
		if (id is null)
		{
			return false;
		}

		svg.BeginLayer(id);
		return AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
	}

	private static void End(SvgWriter svg, string? id, bool animated)
	{
		if (id is not null)
		{
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
		}
	}

	// Out of Render's loops, so a render that does not animate allocates no closure for these lambdas.
	private static void WriteRegion(SvgWriter svg, StateDrawing states, string id, VennLayout layout, VennAreaDrawing area) =>
		states.WriteRegion(svg, id, writer => WriteRegion(writer, layout, area));

	private static string? TextAreaId(VennLayout layout, VennTextAreaDrawing textArea)
	{
		foreach (var area in layout.Areas)
		{
			if (VennWriter.SameIds(area.Sets, textArea.Sets))
			{
				return VennAnimation.Id(textArea.Sets);
			}
		}

		return null;
	}

	private static VennAreaDrawing? Circle(VennLayout layout, string set)
	{
		foreach (var area in layout.Areas)
		{
			if (area.Sets is [var only] && only == set)
			{
				return area;
			}
		}

		return null;
	}

	/// <summary>
	/// The region of an overlap a focus lights: its outline filled once in each of its sets' fills at the set's
	/// <c>fill-opacity</c>, as the circles under it are filled before the focus dims them.
	/// </summary>
	private static void WriteRegion(SvgWriter svg, VennLayout layout, VennAreaDrawing area)
	{
		foreach (var set in area.Sets)
		{
			if (Circle(layout, set) is not { Fill: not null } circle || !SvgValues.IsAllowedPaint(circle.Fill))
			{
				continue;
			}

			svg.StartElement("path");
			svg.WriteAttribute("d", area.Path);
			svg.WriteAttribute("fill", circle.Fill);
			svg.WriteAttribute("fill-opacity", VennAnimation.Opacity(circle.FillOpacity));
			svg.WriteAttribute("stroke", "none");
			svg.EndElement();
		}
	}

	// The state actions' drawings on the areas, after the text nodes, so none is drawn over them.
	private static void WriteStates(VennLayout layout, SvgWriter svg, StateDrawing states)
	{
		var drawn = new List<(string Id, Rendering.Shapes.ShapeBounds Box)>();
		foreach (var area in layout.Areas)
		{
			var id = VennAnimation.Id(area.Sets);
			if (states.Draws(id) && VennAnimation.Box(area) is { } box)
			{
				drawn.Add((id, box));
			}
		}

		if (drawn.Count == 0)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-states");
		foreach (var (id, box) in drawn)
		{
			states.WriteOn(svg, id, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, box.Width, box.Height);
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
