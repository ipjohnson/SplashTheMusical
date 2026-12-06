// Upstream: packages/mermaid/src/diagrams/railroad/railroadRenderer.ts
using SplashTheMusical.Rendering;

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
/// </remarks>
internal static class RailroadRenderer
{
	public static void Render(RailroadLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		foreach (var rule in layout.Rules)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "railroad-rule");
			svg.WriteAttribute("transform", new SvgTranslate(0, rule.Y));

			svg.StartElement("g");
			svg.WriteAttribute("transform", new SvgTranslate(rule.DefinitionX, rule.DefinitionY));
			WriteItem(svg, rule.Definition, layout.CornerRadius);
			svg.EndElement();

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
			svg.EndElement();
		}
	}

	private static void WriteItem(SvgWriter svg, RailroadItem item, double? cornerRadius)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", Class(item.Kind));
		if (item.Placed)
		{
			svg.WriteAttribute("transform", new SvgTranslate(item.X, item.Y));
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
				WriteItem(svg, item.Children[i], cornerRadius);
				var start = next;
				while (next < item.Paths.Count && item.Paths[next].After == i)
				{
					next++;
				}

				if (next > start)
				{
					svg.StartElement("path");
					svg.WriteAttribute("class", "railroad-line");
					svg.WriteAttribute("d", new LineRun(item.Paths, start, next - start));
					svg.EndElement();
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
