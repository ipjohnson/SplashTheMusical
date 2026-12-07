// Upstream: packages/mermaid/src/diagrams/eventmodeling/renderer.ts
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
/// </remarks>
internal static class EventModelingRenderer
{
	public static void Render(EventModelingLayout layout, SvgWriter svg, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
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

		foreach (var lane in layout.Lanes)
		{
			checkpoint.Check();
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
		}

		foreach (var box in layout.Boxes)
		{
			checkpoint.Check();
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
		}

		var marker = "url(#" + layout.MarkerId + ")";
		foreach (var relation in layout.Relations)
		{
			svg.StartElement("path");
			svg.WriteAttribute("class", "em-relation");
			svg.WriteAttribute("fill", "none");
			WritePaint(svg, "stroke", layout.RelationStroke);
			svg.WriteAttribute("stroke-width", 1);
			svg.WriteAttribute("marker-end", marker);
			svg.WriteAttribute("d", $"M{relation.X1} {relation.Y1} L{relation.X2} {relation.Y2}");
			svg.EndElement();
		}
	}

	private static void WritePaint(SvgWriter svg, string name, string? paint)
	{
		if (paint is not null)
		{
			svg.WriteAttribute(name, paint);
		}
	}
}
