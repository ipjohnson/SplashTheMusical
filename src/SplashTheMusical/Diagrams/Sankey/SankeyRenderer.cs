// Upstream: packages/mermaid/src/diagrams/sankey/sankeyRenderer.ts
using SplashTheMusical.Animations;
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
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each node's group, each label and each
	/// flow's path, or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on each flow after it and on the nodes after the flows, or <c>null</c>.</param>
	/// <param name="messages">The drawings and trails of each flow after it, and the tokens after the flows, or <c>null</c>.</param>
	public static void Render(SankeyLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null, MessageDrawing? messages = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var animates = svg.RecordsLayers || animation is not null || states is not null || messages is not null;
		svg.StartElement("g");
		svg.WriteAttribute("class", "nodes");
		foreach (var node in layout.Nodes)
		{
			var animated = Begin(svg, animates ? node.Id : null, animation);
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
			End(svg, animates ? node.Id : null, animated);
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "node-labels");
		svg.WriteAttribute("font-size", 14);
		if (layout.Outlined)
		{
			Labels(layout, svg, "sankey-label-bg", animates, animation);
			Labels(layout, svg, "sankey-label-fg", animates, animation);
		}
		else
		{
			Labels(layout, svg, null, animates, animation);
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "links");
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("stroke-opacity", 0.5);
		for (var i = 0; i < layout.Links.Count; i++)
		{
			var link = layout.Links[i];
			var id = animates ? SankeyAnimation.LinkId(i) : null;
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

			var animated = Begin(svg, id, animation);
			svg.StartElement("path");
			svg.WriteAttribute("d", link.Path);
			if (link.Stroke is { } stroke)
			{
				svg.WriteAttribute("stroke", stroke);
			}

			svg.WriteAttribute("stroke-width", link.StrokeWidth);
			if (animated)
			{
				svg.WriteAttribute("data-edge", "true");
			}

			svg.EndElement();
			if (animated)
			{
				animation!.WriteTravels(svg, id!);
			}

			End(svg, id, animated);
			svg.EndElement();
			if (id is not null)
			{
				states?.WriteLink(svg, id, link.Path, link.StrokeWidth, null);
				messages?.WriteLink(svg, id);
			}
		}

		svg.EndElement();
		if (states is not null)
		{
			WriteStates(layout, svg, states);
		}

		if (messages is not null)
		{
			WriteTokens(layout, svg, messages);
		}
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

	// The state actions' drawings on the nodes, after the flows, so none is drawn over them.
	private static void WriteStates(SankeyLayout layout, SvgWriter svg, StateDrawing states)
	{
		var drawsAny = false;
		foreach (var node in layout.Nodes)
		{
			if (states.Draws(node.Id))
			{
				drawsAny = true;
				break;
			}
		}

		if (!drawsAny)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-states");
		foreach (var node in layout.Nodes)
		{
			states.WriteOn(svg, node.Id, (node.X0 + node.X1) / 2, (node.Y0 + node.Y1) / 2, node.X1 - node.X0, node.Y1 - node.Y0);
		}

		svg.EndElement();
	}

	// The travels' tokens along the flows, after the flows and the states, so none is drawn over them.
	private static void WriteTokens(SankeyLayout layout, SvgWriter svg, MessageDrawing messages)
	{
		var drawsAny = false;
		for (var i = 0; i < layout.Links.Count && !drawsAny; i++)
		{
			drawsAny = messages.DrawsTokens(SankeyAnimation.LinkId(i));
		}

		if (!drawsAny)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-tokens");
		for (var i = 0; i < layout.Links.Count; i++)
		{
			messages.WriteTokens(svg, SankeyAnimation.LinkId(i));
		}

		svg.EndElement();
	}

	private static void Labels(SankeyLayout layout, SvgWriter svg, string? className, bool animates, AnimationStylesheet? animation)
	{
		for (var i = 0; i < layout.Labels.Count; i++)
		{
			var label = layout.Labels[i];
			var id = animates && i < layout.Nodes.Count ? layout.Nodes[i].Id : null;
			var animated = Begin(svg, id, animation);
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
			End(svg, id, animated);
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
