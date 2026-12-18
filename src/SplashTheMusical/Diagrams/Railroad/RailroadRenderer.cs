// Upstream: packages/mermaid/src/diagrams/railroad/railroadRenderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// Writes a <see cref="RailroadLayout"/> as <c>RailroadRenderer</c> builds its DOM: a <c>g.railroad-rule</c> per rule
/// with its definition, its name, its start and end markers and the lines that join them. An expression's <c>g</c>
/// holds its children in order, each followed by the lines its method draws after placing it.
/// </summary>
/// <remarks>
/// <para>
/// mermaid.js sets <c>dominant-baseline: middle</c> on the box texts in its stylesheet. STM writes it as an attribute
/// of each, because the property is outside <see cref="CssDeclaration"/>'s allowlist.
/// </para>
/// <para>
/// mermaid.js writes a <c>path.railroad-line</c> per line. STM writes the lines it draws one after another, with no box
/// between them, as one path of a subpath each, which draws the same strokes in the same order. A path per line repeats
/// the line's paint in the attribute output, which then allocates more than the stylesheet output.
/// </para>
/// <para>
/// An animation puts each box in the layer of its <see cref="RailroadAnimation"/> id and, in the stylesheet output, in
/// a group of its class. The rule's layer holds the rest of the rule: each run of lines between the boxes, then its
/// name, its markers and the lines that join them, each run in a group of the rule's class. When a track scales the
/// rule, each of its groups ends with the rule's extent, in the group's coordinates.
/// </para>
/// </remarks>
internal static class RailroadRenderer
{
	/// <param name="animation">The animation of the stylesheet output, whose classes go on a group around each element, or <c>null</c>.</param>
	/// <param name="states">The states' overlays, drawn on the rules' names and the boxes after the diagram, or <c>null</c>.</param>
	/// <param name="scaled">The ids of the elements a scale track names, whose groups hold their extent, or <c>null</c>.</param>
	public static void Render(RailroadLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null, IReadOnlySet<string>? scaled = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		foreach (var rule in layout.Rules)
		{
			var drawing = new Drawing(svg, layout.CornerRadius, rule.Owner, animation, scaled is not null && scaled.Contains(rule.Owner) ? RailroadAnimation.Extent(rule, layout.Font.Size) : null);
			svg.StartElement("g");
			svg.WriteAttribute("class", "railroad-rule");
			svg.WriteAttribute("transform", new SvgTranslate(0, rule.Y));

			svg.StartElement("g");
			svg.WriteAttribute("transform", new SvgTranslate(rule.DefinitionX, rule.DefinitionY));
			drawing.WriteItem(rule.Definition, rule.DefinitionX, rule.Y + rule.DefinitionY);
			svg.EndElement();

			var classed = drawing.Begin(rule.Owner);
			svg.StartElement("g");
			svg.WriteAttribute("class", "railroad-rule-name-group");
			svg.StartElement("text");
			svg.WriteAttribute("class", "railroad-rule-name");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", rule.BaselineY);
			svg.WriteText(rule.Name);
			svg.EndElement();
			svg.EndElement();

			WriteMarker(svg, "railroad-start", rule.StartX, rule.BaselineY, rule.MarkerRadius);
			WriteMarker(svg, "railroad-end", rule.EndX, rule.BaselineY, rule.MarkerRadius);

			var definitionEnd = rule.DefinitionX + rule.Definition.Width;
			svg.StartElement("path");
			svg.WriteAttribute("class", "railroad-line");
			svg.WriteAttribute("d", $"M {rule.StartX + rule.MarkerRadius} {rule.BaselineY} L {rule.DefinitionX} {rule.BaselineY} M {definitionEnd} {rule.BaselineY} L {rule.EndX - rule.MarkerRadius} {rule.BaselineY}");
			svg.EndElement();
			drawing.End(classed, 0, rule.Y);
			svg.EndElement();
		}

		WriteStates(svg, layout, states);
	}

	/// <summary>The writer and the animation a rule is written with, and the rule's extent when a track scales it.</summary>
	private sealed class Drawing(SvgWriter svg, double? cornerRadius, string rule, AnimationStylesheet? animation, ShapeBounds? extent)
	{
		public bool Begin(string id)
		{
			svg.BeginLayer(id);
			return AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
		}

		/// <summary>Ends a run of the rule, with its extent moved into the coordinates at <paramref name="x"/> and <paramref name="y"/>.</summary>
		public void End(bool classed, double x, double y)
		{
			if (extent is { } box)
			{
				AnimationStylesheet.WriteExtent(svg, new ShapeBounds(box.MinX - x, box.MinY - y, box.MaxX - x, box.MaxY - y));
			}

			AnimationStylesheet.EndGroup(svg, classed);
			svg.EndLayer();
		}

		/// <param name="x">The x of the coordinates the item is placed in, in the root's.</param>
		/// <param name="y">The y of those coordinates.</param>
		public void WriteItem(RailroadItem item, double x, double y)
		{
			var box = item.Kind is RailroadItemKind.Terminal or RailroadItemKind.Nonterminal or RailroadItemKind.Special;
			var classed = box && Begin(item.Owner);
			RailroadRenderer.WriteItem(svg, item, cornerRadius, this, x, y);
			if (box)
			{
				AnimationStylesheet.EndGroup(svg, classed);
				svg.EndLayer();
			}
		}

		/// <summary>A run of lines of the rule, at <paramref name="x"/> and <paramref name="y"/> in the root's coordinates.</summary>
		public void WriteLines(IReadOnlyList<RailroadPath> paths, int start, int count, double x, double y)
		{
			var classed = Begin(rule);
			svg.StartElement("path");
			svg.WriteAttribute("class", "railroad-line");
			svg.WriteAttribute("d", new LineRun(paths, start, count));
			svg.EndElement();
			End(classed, x, y);
		}
	}

	// The state actions' drawings: on each rule's name and each box, after the whole diagram.
	private static void WriteStates(SvgWriter svg, RailroadLayout layout, StateDrawing? states)
	{
		if (states is null)
		{
			return;
		}

		var rings = new List<(string Id, ShapeBounds Bounds)>();
		foreach (var rule in layout.Rules)
		{
			rings.Add((rule.Owner, RailroadAnimation.NameBox(rule, layout.Font.Size)));
		}

		rings.AddRange(RailroadAnimation.Boxes(layout));
		if (!rings.Exists(r => states.Draws(r.Id)))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-states");
		foreach (var (id, box) in rings)
		{
			states.WriteOn(svg, id, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, box.Width, box.Height);
		}

		svg.EndElement();
	}

	/// <param name="x">The x of the coordinates the item is placed in, in the root's.</param>
	/// <param name="y">The y of those coordinates.</param>
	private static void WriteItem(SvgWriter svg, RailroadItem item, double? cornerRadius, Drawing drawing, double x, double y)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", Class(item.Kind));
		if (item.Placed)
		{
			svg.WriteAttribute("transform", new SvgTranslate(item.X, item.Y));
			x += item.X;
			y += item.Y;
		}

		if (item.Kind is RailroadItemKind.Terminal or RailroadItemKind.Nonterminal or RailroadItemKind.Special)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", 0);
			svg.WriteAttribute("width", item.Width);
			svg.WriteAttribute("height", item.Height);
			if (item.Kind == RailroadItemKind.Terminal)
			{
				svg.WriteAttribute("rx", 10);
				svg.WriteAttribute("ry", 10);
			}
			else if (cornerRadius is { } radius)
			{
				svg.WriteAttribute("rx", radius);
				svg.WriteAttribute("ry", radius);
			}

			svg.EndElement();

			svg.StartElement("text");
			svg.WriteAttribute("x", item.Width / 2);
			svg.WriteAttribute("y", item.Height / 2);
			svg.WriteAttribute("dominant-baseline", "middle");
			svg.WriteText(item.Text);
			svg.EndElement();
		}
		else
		{
			var next = 0;
			for (var i = 0; i < item.Children.Count; i++)
			{
				drawing.WriteItem(item.Children[i], x, y);
				var start = next;
				while (next < item.Paths.Count && item.Paths[next].After == i)
				{
					next++;
				}

				if (next > start)
				{
					drawing.WriteLines(item.Paths, start, next - start, x, y);
				}
			}
		}

		svg.EndElement();
	}

	/// <summary>The <c>d</c> of consecutive lines as one path, each line a subpath.</summary>
	private readonly struct LineRun(IReadOnlyList<RailroadPath> paths, int start, int count) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			written = 0;
			for (var i = start; i < start + count; i++)
			{
				if (i > start)
				{
					if (written >= destination.Length)
					{
						return false;
					}

					destination[written++] = ' ';
				}

				if (!paths[i].Data.TryFormat(destination[written..], out var length))
				{
					return false;
				}

				written += length;
			}

			return true;
		}
	}

	private static void WriteMarker(SvgWriter svg, string className, double x, double y, double radius)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", className);
		svg.StartElement("circle");
		svg.WriteAttribute("cx", x);
		svg.WriteAttribute("cy", y);
		svg.WriteAttribute("r", radius);
		svg.EndElement();
		svg.EndElement();
	}

	private static string Class(RailroadItemKind kind) => kind switch
	{
		RailroadItemKind.Terminal => "railroad-terminal",
		RailroadItemKind.Nonterminal => "railroad-nonterminal",
		RailroadItemKind.Special => "railroad-special",
		RailroadItemKind.Sequence => "railroad-sequence",
		RailroadItemKind.Choice => "railroad-choice",
		RailroadItemKind.Optional => "railroad-optional",
		_ => "railroad-repetition",
	};
}
