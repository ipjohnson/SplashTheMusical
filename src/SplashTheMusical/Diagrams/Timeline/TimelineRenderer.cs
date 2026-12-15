// Upstream: packages/mermaid/src/diagrams/timeline/timelineRenderer.ts
// Upstream: packages/mermaid/src/diagrams/timeline/timelineRendererVertical.ts
// Upstream: packages/mermaid/src/diagrams/timeline/svgDraw.js
using System.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// Writes a <see cref="TimelineLayout"/> as the timeline renderers build their DOM: the arrowhead of
/// <c>initGraphics</c>, each node of <c>drawNode</c> in its wrapper, the lines in their <c>g.lineWrapper</c>, and the
/// title.
/// </summary>
/// <remarks>
/// The title's <c>font-size: 4ex</c> is written as the pixels it comes to, which the attribute output reads. The node
/// paths' ids are the SVG's id, <c>-node-</c> and their number, where the <c>TD</c> renderer writes
/// <c>undefined-node-</c>.
/// </remarks>
internal static class TimelineRenderer
{
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each part of a period or a section,
	/// or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on the periods' and sections' nodes after the drawing, or <c>null</c>.</param>
	public static void Render(TimelineLayout layout, SvgWriter svg, string svgId, AnimationStylesheet? animation = null, StateDrawing? states = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		if (layout.HasMarker || layout.Gradient is not null || layout.DropShadow is not null)
		{
			WriteDefinitions(layout, svg, svgId);
		}

		for (var i = 0; i < layout.Parts.Count; i++)
		{
			if (i == layout.TitleAt)
			{
				WriteTitle(layout.Title, svg);
			}

			var part = layout.Parts[i];
			if (part.Owner is { } owner)
			{
				svg.BeginLayer(owner);
			}

			var animated = AnimationStylesheet.StartGroup(svg, part.Owner is { } id ? animation?.ClassOf(id) : null);
			switch (part)
			{
				case TimelineNode node:
					WriteNode(node, svg, svgId);
					break;
				case TimelineLine line:
					WriteLine(line, svg, svgId);
					break;
			}

			AnimationStylesheet.EndGroup(svg, animated);
			if (part.Owner is not null)
			{
				svg.EndLayer();
			}
		}

		if (layout.TitleAt >= layout.Parts.Count)
		{
			WriteTitle(layout.Title, svg);
		}

		var owners = layout.Nodes.Where(n => n.Kind != TimelineNodeKind.Event && n.Owner is not null).ToList();
		if (states is not null && owners.Exists(n => states.Draws(n.Owner!)))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-states");
			foreach (var node in owners)
			{
				states.WriteOn(svg, node.Owner!, node.X + (node.Width / 2), node.Y + (node.Height / 2), node.Width, node.Height);
			}

			svg.EndElement();
		}
	}

	private static void WriteDefinitions(TimelineLayout layout, SvgWriter svg, string svgId)
	{
		svg.StartElement("defs");
		if (layout.HasMarker)
		{
			svg.StartElement("marker");
			svg.WriteAttribute("id", svgId + "-arrowhead");
			svg.WriteAttribute("refX", 5);
			svg.WriteAttribute("refY", 2);
			svg.WriteAttribute("markerWidth", 6);
			svg.WriteAttribute("markerHeight", 4);
			svg.WriteAttribute("orient", "auto");
			svg.StartElement("path");
			svg.WriteAttribute("d", "M 0,0 V 4 L6,2 Z");
			svg.EndElement();
			svg.EndElement();
		}

		if (layout.DropShadow is { } shadow)
		{
			svg.StartElement("filter");
			svg.WriteAttribute("id", svgId + "-drop-shadow");
			svg.WriteAttribute("height", "130%");
			svg.WriteAttribute("width", "130%");
			svg.StartElement("feDropShadow");
			svg.WriteAttribute("dx", 4);
			svg.WriteAttribute("dy", 4);
			svg.WriteAttribute("stdDeviation", 0);
			svg.WriteAttribute("flood-opacity", shadow.Opacity);
			svg.WriteAttribute("flood-color", shadow.Color);
			svg.EndElement();
			svg.EndElement();
		}

		if (layout.Gradient is { } gradient)
		{
			svg.StartElement("linearGradient");
			svg.WriteAttribute("id", svgId + "-gradient");
			svg.WriteAttribute("gradientUnits", "objectBoundingBox");
			svg.WriteAttribute("x1", "0%");
			svg.WriteAttribute("y1", "0%");
			svg.WriteAttribute("x2", "100%");
			svg.WriteAttribute("y2", "0%");
			foreach (var (offset, color) in new[] { ("0%", gradient.Start), ("100%", gradient.Stop) })
			{
				svg.StartElement("stop");
				svg.WriteAttribute("offset", offset);
				if (SvgValues.IsAllowedPaint(color))
				{
					svg.WriteAttribute("stop-color", color);
				}

				svg.WriteAttribute("stop-opacity", 1);
				svg.EndElement();
			}

			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void WriteNode(TimelineNode node, SvgWriter svg, string svgId)
	{
		svg.StartElement("g");
		if (node.WrapperClass is { } wrapper)
		{
			svg.WriteAttribute("class", wrapper);
		}

		svg.WriteAttribute("transform", new SvgTranslate(node.X, node.Y));
		svg.StartElement("g");
		svg.WriteAttribute("class", "timeline-node section-" + node.Section);
		if (node.Neo)
		{
			svg.WriteAttribute("data-look", "neo");
		}

		svg.StartElement("g");
		svg.StartElement("path");
		svg.WriteAttribute("id", svgId + "-node-" + node.Number.ToString(System.Globalization.CultureInfo.InvariantCulture));
		svg.WriteAttribute("class", "node-bkg node-undefined");
		var (w, h) = (node.Width, node.Height);
		if (node.Square)
		{
			svg.WriteAttribute("d", $"M0 {h - 5} v{-(h - 5)} h{w} v{h} H0 Z");
		}
		else
		{
			svg.WriteAttribute("d", $"M0 {h - 5} v{-h + 10} q0,-5,5,-5 h{w - 10} q5,0,5,5 v{h - 5} H0 Z");
		}

		svg.EndElement();
		if (!node.Square)
		{
			svg.StartElement("line");
			svg.WriteAttribute("class", "node-line-" + node.Section);
			svg.WriteAttribute("x1", 0);
			svg.WriteAttribute("y1", h);
			svg.WriteAttribute("x2", w);
			svg.WriteAttribute("y2", h);
			svg.EndElement();
		}

		svg.EndElement();
		svg.StartElement("g");
		svg.WriteAttribute("transform", new SvgTranslate(node.TextX, node.TextY));
		svg.StartElement("text");
		svg.WriteAttribute("dy", "1em");
		svg.WriteAttribute("alignment-baseline", "middle");
		svg.WriteAttribute("dominant-baseline", "middle");
		svg.WriteAttribute("text-anchor", "middle");
		for (var i = 0; i < node.Text.Lines.Count; i++)
		{
			svg.StartElement("tspan");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("dy", i == 0 ? "1em" : "1.1em");
			svg.WriteText(node.Text.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
		svg.EndElement();
		svg.EndElement();
		svg.EndElement();
	}

	private static void WriteLine(TimelineLine line, SvgWriter svg, string svgId)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "lineWrapper");
		svg.StartElement("line");
		svg.WriteAttribute("x1", line.X1);
		svg.WriteAttribute("y1", line.Y1);
		svg.WriteAttribute("x2", line.X2);
		svg.WriteAttribute("y2", line.Y2);
		svg.WriteAttribute("stroke-width", line.StrokeWidth);
		svg.WriteAttribute("stroke", "black");
		if (line.Arrow)
		{
			svg.WriteAttribute("marker-end", "url(#" + svgId + "-arrowhead)");
		}

		if (line.Dashed)
		{
			svg.WriteAttribute("stroke-dasharray", "5,5");
		}

		svg.EndElement();
		svg.EndElement();
	}

	private static void WriteTitle(TimelineTitle? title, SvgWriter svg)
	{
		if (title is null)
		{
			return;
		}

		svg.StartElement("text");
		svg.WriteAttribute("x", title.X);
		svg.WriteAttribute("font-size", title.FontSize);
		svg.WriteAttribute("font-weight", "bold");
		svg.WriteAttribute("y", title.Y);
		svg.WriteText(title.Text);
		svg.EndElement();
	}
}
