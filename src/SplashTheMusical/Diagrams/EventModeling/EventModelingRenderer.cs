// Upstream: packages/mermaid/src/diagrams/eventmodeling/renderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// Writes an <see cref="EventModelingLayout"/> as <c>draw</c> builds its DOM: a <c>g.em-swimlane</c> per lane, a
/// <c>g.em-box</c> per frame and a <c>path.em-relation</c> per relation, with the arrowhead's <c>marker</c>.
/// </summary>
/// <remarks>
/// A box's text, which mermaid.js writes as HTML in a <c>foreignObject</c>, is a <c>text</c> per line, black as the
/// HTML is through <see cref="EventModelingStyles"/>. mermaid.js appends the arrowhead's <c>defs</c> last. STM writes
/// it first, because the attribute output draws a marker only at a path that follows it. Where the <c>defs</c> sits
/// does not change the picture.
/// <para>
/// An animation puts each lane, each box and each relation in the layer of its <see cref="EventModelingAnimation"/> id
/// and, in the stylesheet output, in a group of its class. A relation's path then carries <c>data-edge</c> for the paint
/// rules, and is followed by its travels, its state lines and its drawings. The rings and tokens follow the relations.
/// </para>
/// </remarks>
internal static class EventModelingRenderer
{
	/// <param name="animation">The animation of the stylesheet output, whose classes go on a group around each element, or <c>null</c>.</param>
	/// <param name="states">The state actions' drawings: each relation's line after it, and the rings after the relations, or <c>null</c>.</param>
	/// <param name="messages">The travels' drawings, which follow each relation, and their tokens, after the relations, or <c>null</c>.</param>
	public static void Render(
		EventModelingLayout layout,
		SvgWriter svg,
		Checkpoint checkpoint,
		AnimationStylesheet? animation = null,
		StateDrawing? states = null,
		MessageDrawing? messages = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var animated = animation is not null || states is not null || messages is not null || svg.RecordsLayers;
		var laneIds = animated ? EventModelingAnimation.DrawingLaneIds(layout.Lanes) : null;
		if (layout.Relations.Count > 0)
		{
			svg.StartElement("defs");
			svg.StartElement("marker");
			svg.WriteAttribute("id", layout.MarkerId);
			svg.WriteAttribute("markerWidth", 10);
			svg.WriteAttribute("markerHeight", 7);
			svg.WriteAttribute("refX", 10);
			svg.WriteAttribute("refY", 3.5);
			svg.WriteAttribute("orient", "auto");
			svg.StartElement("polygon");
			svg.WriteAttribute("points", "0 0, 10 3.5, 0 7");
			WritePaint(svg, "fill", layout.ArrowheadFill);
			svg.EndElement();
			svg.EndElement();
			svg.EndElement();
		}

		for (var i = 0; i < layout.Lanes.Count; i++)
		{
			checkpoint.Check();
			var lane = layout.Lanes[i];
			var classed = Begin(svg, laneIds?[i], animation);
			svg.StartElement("g");
			svg.WriteAttribute("class", "em-swimlane");
			svg.StartElement("rect");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", lane.Y);
			svg.WriteAttribute("rx", 3);
			svg.WriteAttribute("width", layout.LaneWidth);
			svg.WriteAttribute("height", lane.Height);
			WritePaint(svg, "fill", layout.LaneFill);
			WritePaint(svg, "stroke", layout.LaneStroke);
			svg.EndElement();
			svg.StartElement("text");
			svg.WriteAttribute("font-weight", "bold");
			svg.WriteAttribute("x", 30);
			svg.WriteAttribute("y", lane.Y + 30);
			svg.WriteText(lane.Label);
			svg.EndElement();
			svg.EndElement();
			End(svg, classed);
		}

		foreach (var box in layout.Boxes)
		{
			checkpoint.Check();
			var classed = Begin(svg, box.Name, animation);
			svg.StartElement("g");
			svg.WriteAttribute("class", "em-box");
			svg.StartElement("rect");
			svg.WriteAttribute("x", box.X);
			svg.WriteAttribute("y", box.Y);
			svg.WriteAttribute("rx", 3);
			svg.WriteAttribute("width", box.Width);
			svg.WriteAttribute("height", box.Height);
			WritePaint(svg, "stroke", box.Stroke);
			WritePaint(svg, "fill", box.Fill);
			svg.EndElement();
			foreach (var line in box.Lines)
			{
				svg.StartElement("text");
				svg.WriteAttribute("class", "em-box-text");
				svg.WriteAttribute("x", line.X);
				svg.WriteAttribute("y", line.Y);
				if (line.Bold)
				{
					svg.WriteAttribute("text-anchor", "middle");
					svg.WriteAttribute("font-weight", "bold");
				}

				svg.WriteText(line.Text);
				svg.EndElement();
			}

			svg.EndElement();
			End(svg, classed);
		}

		var marker = "url(#" + layout.MarkerId + ")";
		for (var i = 0; i < layout.Relations.Count; i++)
		{
			var relation = layout.Relations[i];
			var id = animated ? EventModelingAnimation.RelationId(i + 1) : null;
			var classed = Begin(svg, id, animation);
			svg.StartElement("path");
			svg.WriteAttribute("class", "em-relation");
			svg.WriteAttribute("fill", "none");
			WritePaint(svg, "stroke", layout.RelationStroke);
			svg.WriteAttribute("stroke-width", 1);
			svg.WriteAttribute("marker-end", marker);
			svg.WriteAttribute("d", $"M{relation.X1} {relation.Y1} L{relation.X2} {relation.Y2}");
			if (classed)
			{
				svg.WriteAttribute("data-edge", "true");
			}

			svg.EndElement();
			if (classed)
			{
				animation!.WriteTravels(svg, id!);
			}

			End(svg, classed);
			if (id is not null)
			{
				states?.WriteLink(svg, id, EventModelingAnimation.PathData(relation), 1, null);
				messages?.WriteLink(svg, id);
			}
		}

		WriteStates(svg, layout, laneIds, states);
		WriteTokens(svg, layout, messages);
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

	private static void End(SvgWriter svg, bool classed)
	{
		AnimationStylesheet.EndGroup(svg, classed);
		svg.EndLayer();
	}

	// The state actions' drawings on the lanes and the boxes, after the relations.
	private static void WriteStates(SvgWriter svg, EventModelingLayout layout, List<string>? laneIds, StateDrawing? states)
	{
		if (states is null || laneIds is null || !(laneIds.Exists(states.Draws) || DrawsBox(layout, states)))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-states");
		for (var i = 0; i < layout.Lanes.Count; i++)
		{
			var lane = layout.Lanes[i];
			states.WriteOn(svg, laneIds[i], layout.LaneWidth / 2, lane.Y + (lane.Height / 2), layout.LaneWidth, lane.Height);
		}

		foreach (var box in layout.Boxes)
		{
			states.WriteOn(svg, box.Name, box.X + (box.Width / 2), box.Y + (box.Height / 2), box.Width, box.Height);
		}

		svg.EndElement();
	}

	private static void WriteTokens(SvgWriter svg, EventModelingLayout layout, MessageDrawing? messages)
	{
		if (messages is null || !DrawsTokens(layout, messages))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-tokens");
		for (var n = 1; n <= layout.Relations.Count; n++)
		{
			messages.WriteTokens(svg, EventModelingAnimation.RelationId(n));
		}

		svg.EndElement();
	}

	private static bool DrawsBox(EventModelingLayout layout, StateDrawing states)
	{
		foreach (var box in layout.Boxes)
		{
			if (states.Draws(box.Name))
			{
				return true;
			}
		}

		return false;
	}

	private static bool DrawsTokens(EventModelingLayout layout, MessageDrawing messages)
	{
		for (var n = 1; n <= layout.Relations.Count; n++)
		{
			if (messages.DrawsTokens(EventModelingAnimation.RelationId(n)))
			{
				return true;
			}
		}

		return false;
	}

	private static void WritePaint(SvgWriter svg, string name, string? paint)
	{
		if (paint is not null)
		{
			svg.WriteAttribute(name, paint);
		}
	}
}
