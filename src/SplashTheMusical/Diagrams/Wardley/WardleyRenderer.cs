// Upstream: packages/mermaid/src/diagrams/wardley/wardleyRenderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// Writes a <see cref="WardleyLayout"/> as <c>draw</c> builds its DOM: the <c>g.wardley-map</c> with its shapes in the
/// order <c>draw</c> appends them, and the three markers <c>arrow-ID</c>, <c>link-arrow-end-ID</c> and
/// <c>link-arrow-start-ID</c>.
/// </summary>
/// <remarks>
/// mermaid.js appends its <c>defs</c> after the map, and STM writes them before it, so the attribute output has read
/// each marker before a line names it. Both draw the same. A paint outside <see cref="SvgValues.IsAllowedPaint"/> is
/// left out, as the browser ignores it.
/// <para>
/// An animation puts each node's group, each link's line and label, and each evolve's arrow in the layer of its
/// <see cref="WardleyAnimation"/> id and, in the stylesheet output, in a group of its class. A link's or an evolve's
/// line then carries <c>data-edge</c> for the paint rules, and is followed by its travels, its state lines and its
/// drawings. The rings and tokens follow the map.
/// </para>
/// </remarks>
internal static class WardleyRenderer
{
	/// <param name="context">The render's context, whose animation, state drawings and travels the renderer draws, or <c>null</c> for none.</param>
	public static void Render(WardleyLayout layout, SvgWriter svg, string svgId, DiagramRenderContext? context = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("defs");
		Marker(svg, "arrow-" + svgId, "6", "auto-start-reverse", 9, "M 0 0 L 10 5 L 0 10 z", layout.EvolutionStroke);
		Marker(svg, "link-arrow-end-" + svgId, "5", "auto", 9, "M 0 0 L 10 5 L 0 10 z", layout.LinkStroke);
		Marker(svg, "link-arrow-start-" + svgId, "5", "auto", 1, "M 10 0 L 0 5 L 10 10 z", layout.LinkStroke);
		svg.EndElement();
		var drawing = new Drawing(svg, svgId, context?.Animation, context?.States, context?.Messages, context?.Scaled);
		drawing.Write(layout.Map);
		drawing.WriteAfter(layout.Map);
	}

	/// <summary>The writer, the SVG's id and the animation's drawings, which every shape of the map is written with.</summary>
	private sealed class Drawing(SvgWriter svg, string svgId, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages, IReadOnlySet<string>? scaled)
	{
		public void Write(IWardleyShape shape)
		{
			if (shape is not WardleyGroup group)
			{
				WardleyRenderer.Write(svg, shape, svgId, edge: false);
				return;
			}

			svg.StartElement("g");
			Class(svg, group.Class);

			// The children of one element that follow each other are one run of its layer, in one group.
			var at = 0;
			while (at < group.Children.Count)
			{
				var owner = group.Children[at].Owner;
				var end = at + 1;
				while (owner is not null && end < group.Children.Count && group.Children[end].Owner == owner)
				{
					end++;
				}

				if (owner is null)
				{
					Write(group.Children[at]);
				}
				else
				{
					WriteRun(group.Children, at, end, owner);
				}

				at = end;
			}

			svg.EndElement();
		}

		private void WriteRun(List<IWardleyShape> shapes, int start, int end, string owner)
		{
			svg.BeginLayer(owner);
			var classed = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(owner));
			WardleyLine? edge = null;
			for (var i = start; i < end; i++)
			{
				if (shapes[i] is WardleyLine { Class: "wardley-trend" or "wardley-link" or "wardley-link wardley-link--dashed" } line)
				{
					edge = line;
					WardleyRenderer.Write(svg, line, svgId, edge: classed);
					if (classed)
					{
						animation!.WriteTravels(svg, owner);
					}
				}
				else
				{
					Write(shapes[i]);
				}

				if (shapes[i] is WardleyGroup scaledGroup && scaledGroup.Extent.HasValue && scaled is not null && scaled.Contains(owner))
				{
					AnimationStylesheet.WriteExtent(svg, scaledGroup.Extent.Value);
				}
			}

			AnimationStylesheet.EndGroup(svg, classed);
			svg.EndLayer();
			if (edge is not null && WardleyAnimation.PathData(edge) is { } path)
			{
				states?.WriteLink(svg, owner, path, edge.StrokeWidth, edge.DashArray);
				messages?.WriteLink(svg, owner);
			}
		}

		/// <summary>The rings, badges and counts on the nodes, and the travels' tokens, after the map.</summary>
		public void WriteAfter(WardleyGroup map)
		{
			var nodes = new List<WardleyGroup>();
			var edges = new List<string>();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			foreach (var shape in WardleyAnimation.Shapes(map))
			{
				if (shape is WardleyGroup { NodeId: not null, Mark: not null } node)
				{
					nodes.Add(node);
				}
				else if (shape is WardleyLine ownedLine && ownedLine.Owner is { } owner && seen.Add(owner))
				{
					edges.Add(owner);
				}
			}

			if (states is not null && nodes.Exists(n => states.Draws(n.NodeId!)))
			{
				svg.StartElement(SvgName.G);
				svg.WriteAttribute(SvgName.Class, "stm-states");
				foreach (var node in nodes)
				{
					var box = node.Mark!.Value;
					states.WriteOn(svg, node.NodeId!, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, box.Width, box.Height);
				}

				svg.EndElement();
			}

			if (messages is not null && edges.Exists(messages.DrawsTokens))
			{
				svg.StartElement(SvgName.G);
				svg.WriteAttribute(SvgName.Class, "stm-tokens");
				foreach (var edge in edges)
				{
					messages.WriteTokens(svg, edge);
				}

				svg.EndElement();
			}
		}
	}

	private static void Marker(SvgWriter svg, string id, string size, string orient, double refX, string path, string? fill)
	{
		svg.StartElement("marker");
		svg.WriteAttribute("id", id);
		svg.WriteAttribute("viewBox", "0 0 10 10");
		svg.WriteAttribute("refX", refX);
		svg.WriteAttribute("refY", 5);
		svg.WriteAttribute("markerWidth", size);
		svg.WriteAttribute("markerHeight", size);
		svg.WriteAttribute("orient", orient);
		svg.StartElement("path");
		svg.WriteAttribute("d", path);
		Paint(svg, "fill", fill);
		svg.WriteAttribute("stroke", "none");
		svg.EndElement();
		svg.EndElement();
	}

	/// <param name="edge">Whether a line is a link's in a group of the stylesheet output's animation, so it carries <c>data-edge</c>.</param>
	private static void Write(SvgWriter svg, IWardleyShape shape, string svgId, bool edge)
	{
		switch (shape)
		{
			case WardleyLine line:
				svg.StartElement("line");
				Class(svg, line.Class);
				Coordinate(svg, "x1", line.X1);
				Coordinate(svg, "y1", line.Y1);
				Coordinate(svg, "x2", line.X2);
				Coordinate(svg, "y2", line.Y2);
				Paint(svg, "stroke", line.Stroke);
				if (line.StrokeWidth > 0)
				{
					svg.WriteAttribute("stroke-width", line.StrokeWidth);
				}

				if (line.DashArray is { } dash)
				{
					svg.WriteAttribute("stroke-dasharray", dash);
				}

				if (line.Opacity is { } opacity)
				{
					svg.WriteAttribute("opacity", opacity);
				}

				MarkerAttribute(svg, "marker-end", line.MarkerEnd, svgId);
				MarkerAttribute(svg, "marker-start", line.MarkerStart, svgId);
				if (edge)
				{
					svg.WriteAttribute("data-edge", "true");
				}

				svg.EndElement();
				break;
			case WardleyCircle circle:
				svg.StartElement("circle");
				Class(svg, circle.Class);
				svg.WriteAttribute("cx", circle.Cx);
				svg.WriteAttribute("cy", circle.Cy);
				svg.WriteAttribute("r", circle.R);
				Paint(svg, "fill", circle.Fill);
				Paint(svg, "stroke", circle.Stroke);
				svg.WriteAttribute("stroke-width", circle.StrokeWidth);
				svg.EndElement();
				break;
			case WardleyRect rect:
				svg.StartElement("rect");
				Class(svg, rect.Class);
				if (rect.X is { } x)
				{
					svg.WriteAttribute("x", x);
				}

				if (rect.Y is { } y)
				{
					svg.WriteAttribute("y", y);
				}

				svg.WriteAttribute("width", rect.Width);
				svg.WriteAttribute("height", rect.Height);
				Paint(svg, "fill", rect.Fill);
				Paint(svg, "stroke", rect.Stroke);
				if (rect.StrokeWidth is { } strokeWidth)
				{
					svg.WriteAttribute("stroke-width", strokeWidth);
				}

				if (rect.Radius is { } radius)
				{
					svg.WriteAttribute("rx", radius);
					svg.WriteAttribute("ry", radius);
				}

				svg.EndElement();
				break;
			case WardleyArrowPath arrow:
				var p = arrow.Points;
				svg.StartElement("path");
				svg.WriteAttribute(
					"d",
					$"M {p[0].X} {p[0].Y} L {p[1].X} {p[1].Y} L {p[2].X} {p[2].Y} L {p[3].X} {p[3].Y} L {p[4].X} {p[4].Y} L {p[5].X} {p[5].Y} L {p[6].X} {p[6].Y} Z");
				Paint(svg, "fill", arrow.Fill);
				Paint(svg, "stroke", arrow.Stroke);
				svg.WriteAttribute("stroke-width", 1);
				svg.EndElement();
				break;
			case WardleyText text:
				svg.StartElement("text");
				Class(svg, text.Class);
				Coordinate(svg, "x", text.X);
				Coordinate(svg, "y", text.Y);
				Paint(svg, "fill", text.Fill);
				svg.WriteAttribute("font-size", text.FontSize);
				if (text.FontWeight is { } weight)
				{
					svg.WriteAttribute("font-weight", weight);
				}

				if (text.Anchor is { } anchor)
				{
					svg.WriteAttribute("text-anchor", anchor);
				}

				if (text.Baseline is { } baseline)
				{
					svg.WriteAttribute("dominant-baseline", baseline);
				}

				if (text.Rotation is { } rotation && double.IsFinite(rotation.Angle) && double.IsFinite(rotation.X) && double.IsFinite(rotation.Y))
				{
					svg.WriteAttribute("transform", $"rotate({rotation.Angle} {rotation.X} {rotation.Y})");
				}

				svg.WriteText(text.Text);
				svg.EndElement();
				break;
		}
	}

	/// <summary>
	/// A coordinate, left out when it is not finite. mermaid.js writes <c>NaN</c> for a link whose ends share a place,
	/// and Chromium ignores it and takes 0.
	/// </summary>
	private static void Coordinate(SvgWriter svg, string name, double value)
	{
		if (double.IsFinite(value))
		{
			svg.WriteAttribute(name, value);
		}
	}

	private static void Class(SvgWriter svg, string? cls)
	{
		if (cls is not null)
		{
			svg.WriteAttribute("class", cls);
		}
	}

	private static void MarkerAttribute(SvgWriter svg, string name, WardleyMarker marker, string svgId)
	{
		var prefix = marker switch
		{
			WardleyMarker.Trend => "url(#arrow-",
			WardleyMarker.LinkEnd => "url(#link-arrow-end-",
			WardleyMarker.LinkStart => "url(#link-arrow-start-",
			_ => null,
		};
		if (prefix is not null)
		{
			svg.WriteAttribute(name, prefix + svgId + ")");
		}
	}

	private static void Paint(SvgWriter svg, string name, string? value)
	{
		if (value is not null && SvgValues.IsAllowedPaint(value))
		{
			svg.WriteAttribute(name, value);
		}
	}
}
