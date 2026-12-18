// Upstream: packages/mermaid/src/diagrams/treemap/renderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// Writes a <see cref="TreemapLayout"/> as <c>draw</c> builds its DOM: the title, then the <c>treemapContainer</c>
/// group with a group per section and a group per leaf, each with its rectangles, clip path and texts.
/// </summary>
/// <remarks>
/// mermaid.js writes the root section's rectangles and texts with <c>display: none</c>, and the labels and values that
/// do not fit with it too. STM leaves them out. The <c>style</c> attributes mermaid.js writes are rules of the
/// layout's <see cref="DiagramLayout.ElementRules"/>, on the element's <c>stm-style-N</c> class, where a rule of the
/// stylesheet matches the element, and otherwise presentation attributes. <c>dominant-baseline</c> and
/// <c>text-anchor</c>, which no rule sets, are attributes on every text.
/// </remarks>
internal static class TreemapRenderer
{
	private const double SectionHeaderHeight = 25;

	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each section and each tile, or
	/// <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on the sections and the tiles after the tiles, or <c>null</c>.</param>
	public static void Render(TreemapLayout layout, SvgWriter svg, string svgId, AnimationStylesheet? animation = null, StateDrawing? states = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		if (layout.Title is { } title)
		{
			svg.StartElement("text");
			svg.WriteAttribute("x", layout.TitleX);
			svg.WriteAttribute("y", layout.TitleHeight / 2);
			svg.WriteAttribute("class", "treemapTitle");
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("dominant-baseline", "middle");
			svg.WriteText(title);
			svg.EndElement();
		}

		svg.StartElement("g");
		svg.WriteAttribute("transform", $"translate(0, {layout.TitleHeight})");
		svg.WriteAttribute("class", "treemapContainer");
		var ids = svg.RecordsLayers || animation is not null || states is not null ? layout.AnimationIds : null;
		foreach (var section in layout.Sections)
		{
			var id = section is { Node: not null, Label: not null } ? ids?.GetValueOrDefault(section.Node) : null;
			var animated = Begin(svg, id, animation);
			Section(section, svg, svgId);
			End(svg, id, animated);
		}

		foreach (var leaf in layout.Leaves)
		{
			var id = leaf.Node is { } node ? ids?.GetValueOrDefault(node) : null;
			var animated = Begin(svg, id, animation);
			Leaf(leaf, svg, svgId);
			End(svg, id, animated);
		}

		if (states is not null && ids is not null)
		{
			WriteStates(layout, svg, ids, states);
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

	// The state actions' drawings on the tiles and the shown sections, after every tile, so none is drawn over them.
	private static void WriteStates(TreemapLayout layout, SvgWriter svg, IReadOnlyDictionary<TreemapNode, string> ids, StateDrawing states)
	{
		var boxes = new List<(string Id, TreemapBox Box)>();
		foreach (var section in layout.Sections)
		{
			if (section is { Node: not null, Label: not null } && ids.TryGetValue(section.Node, out var id) && states.Draws(id))
			{
				boxes.Add((id, section.Box));
			}
		}

		foreach (var leaf in layout.Leaves)
		{
			if (leaf.Node is { } node && ids.TryGetValue(node, out var id) && states.Draws(id))
			{
				boxes.Add((id, leaf.Box));
			}
		}

		if (boxes.Count == 0)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-states");
		foreach (var (id, box) in boxes)
		{
			states.WriteOn(svg, id, box.X + (box.Width / 2), box.Y + (box.Height / 2), box.Width, box.Height);
		}

		svg.EndElement();
	}

	private static void Section(TreemapSectionDrawing section, SvgWriter svg, string svgId)
	{
		var box = section.Box;
		svg.StartElement("g");
		svg.WriteAttribute("class", "treemapSection");
		svg.WriteAttribute("transform", $"translate({box.X},{box.Y})");
		var shown = section.Label is not null;
		if (shown)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("width", box.Width);
			svg.WriteAttribute("height", SectionHeaderHeight);
			svg.WriteAttribute("class", "treemapSectionHeader");
			svg.WriteAttribute("fill", "none");
			svg.WriteAttribute("fill-opacity", 0.6);
			svg.WriteAttribute("stroke-width", 0.6);
			svg.EndElement();
		}

		svg.StartElement("clipPath");
		svg.WriteAttribute("id", $"clip-section-{svgId}-{section.Index}");
		svg.StartElement("rect");
		svg.WriteAttribute("width", Math.Max(0, box.Width - 12));
		svg.WriteAttribute("height", SectionHeaderHeight);
		svg.EndElement();
		svg.EndElement();

		if (shown)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("width", box.Width);
			svg.WriteAttribute("height", box.Height);
			svg.WriteAttribute("class", section.RectClass is { } rectClass ? $"treemapSection section{section.Index} {rectClass}" : $"treemapSection section{section.Index}");
			if (section.Fill is { } fill)
			{
				svg.WriteAttribute("fill", fill);
			}

			svg.WriteAttribute("fill-opacity", 0.6);
			if (section.Stroke is { } stroke)
			{
				svg.WriteAttribute("stroke", stroke);
			}

			svg.WriteAttribute("stroke-width", 2);
			svg.WriteAttribute("stroke-opacity", 0.4);
			svg.EndElement();

			var label = section.Label!;
			svg.StartElement("text");
			svg.WriteAttribute("class", label.StyleClass is { } labelClass ? "treemapSectionLabel " + labelClass : "treemapSectionLabel");
			svg.WriteAttribute("x", 6);
			svg.WriteAttribute("y", label.Y);
			svg.WriteAttribute("dominant-baseline", "middle");
			svg.WriteAttribute("font-weight", "bold");
			svg.WriteAttribute("clip-path", $"url(#clip-section-{svgId}-{section.Index})");
			svg.WriteAttribute("font-size", label.FontSize);
			if (label.Fill is { } labelFill)
			{
				svg.WriteAttribute("fill", labelFill);
			}

			svg.WriteText(label.Text);
			svg.EndElement();

			if (section.Value is { } value)
			{
				svg.StartElement("text");
				svg.WriteAttribute("class", value.StyleClass is { } valueClass ? "treemapSectionValue " + valueClass : "treemapSectionValue");
				svg.WriteAttribute("x", box.Width - 10);
				svg.WriteAttribute("y", value.Y);
				svg.WriteAttribute("text-anchor", "end");
				svg.WriteAttribute("dominant-baseline", "middle");
				svg.WriteAttribute("font-style", "italic");
				svg.WriteAttribute("font-size", value.FontSize);
				if (value.Fill is { } valueFill)
				{
					svg.WriteAttribute("fill", valueFill);
				}

				svg.WriteText(value.Text);
				svg.EndElement();
			}
		}

		svg.EndElement();
	}

	private static void Leaf(TreemapLeafDrawing leaf, SvgWriter svg, string svgId)
	{
		var box = leaf.Box;
		svg.StartElement("g");
		svg.WriteAttribute("class", leaf.GroupClass);
		svg.WriteAttribute("transform", $"translate({box.X},{box.Y})");

		svg.StartElement("rect");
		svg.WriteAttribute("width", box.Width);
		svg.WriteAttribute("height", box.Height);
		svg.WriteAttribute("class", leaf.RectClass is { } rectClass ? "treemapLeaf " + rectClass : "treemapLeaf");
		if (leaf.Fill is { } fill)
		{
			svg.WriteAttribute("fill", fill);
		}

		svg.WriteAttribute("fill-opacity", 0.3);
		if (leaf.Fill is { } stroke)
		{
			svg.WriteAttribute("stroke", stroke);
		}

		svg.WriteAttribute("stroke-width", 3);
		svg.EndElement();

		svg.StartElement("clipPath");
		svg.WriteAttribute("id", $"clip-{svgId}-{leaf.Index}");
		svg.StartElement("rect");
		svg.WriteAttribute("width", Math.Max(0, box.Width - 4));
		svg.WriteAttribute("height", Math.Max(0, box.Height - 4));
		svg.EndElement();
		svg.EndElement();

		if (leaf.Label is { } label)
		{
			svg.StartElement("text");
			svg.WriteAttribute("class", label.StyleClass is { } labelClass ? "treemapLabel " + labelClass : "treemapLabel");
			svg.WriteAttribute("x", box.Width / 2);
			svg.WriteAttribute("y", label.Y);
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("dominant-baseline", "middle");
			svg.WriteAttribute("clip-path", $"url(#clip-{svgId}-{leaf.Index})");
			svg.WriteText(label.Text);
			svg.EndElement();
		}

		if (leaf.Value is { } value)
		{
			svg.StartElement("text");
			svg.WriteAttribute("class", value.StyleClass is { } valueClass ? "treemapValue " + valueClass : "treemapValue");
			svg.WriteAttribute("x", box.Width / 2);
			svg.WriteAttribute("y", value.Y);
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("dominant-baseline", "hanging");
			svg.WriteAttribute("clip-path", $"url(#clip-{svgId}-{leaf.Index})");
			svg.WriteText(value.Text);
			svg.EndElement();
		}

		svg.EndElement();
	}
}
