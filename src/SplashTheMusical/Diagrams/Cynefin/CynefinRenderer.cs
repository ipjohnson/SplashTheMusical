// Upstream: packages/mermaid/src/diagrams/cynefin/cynefinRenderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// Writes a <see cref="CynefinLayout"/> as <c>draw</c> builds its DOM: the accessibility title and description, then a
/// group moved by the padding with the backgrounds, the boundaries, the confusion ellipse, the domain labels and
/// descriptions, the items, the arrows and the title.
/// </summary>
/// <remarks>
/// mermaid.js appends the arrowhead's <c>defs</c> after the group. STM writes it before, because the attribute output
/// draws a marker only at a path that follows it. Where the <c>defs</c> sits does not change the picture.
/// An animation puts each domain's label, its descriptions, each item and each arrow with its label in the layer of
/// its <see cref="CynefinAnimation"/> id and, in the stylesheet output, in a group of its class. A domain's label and
/// its descriptions are two groups, and when a track scales the domain each holds the domain's whole extent.
/// </remarks>
internal static class CynefinRenderer
{
	/// <param name="context">
	/// The render's context, whose animation, state drawings and travels the renderer draws, or <c>null</c> for none.
	/// </param>
	public static void Render(CynefinLayout layout, SvgWriter svg, DiagramRenderContext? context = null)
	{
		var animation = context?.Animation;
		var states = context?.States;
		var messages = context?.Messages;
		var scaled = context?.Scaled;
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		WriteText(svg, "title", layout.AccessibilityTitle);
		WriteText(svg, "desc", layout.AccessibilityDescription);
		if (layout.Arrows.Count > 0)
		{
			svg.StartElement("defs");
			svg.StartElement("marker");
			svg.WriteAttribute("id", layout.MarkerId);
			svg.WriteAttribute("viewBox", "0 0 10 10");
			svg.WriteAttribute("refX", 9);
			svg.WriteAttribute("refY", 5);
			svg.WriteAttribute("markerWidth", 6);
			svg.WriteAttribute("markerHeight", 6);
			svg.WriteAttribute("orient", "auto-start-reverse");
			svg.StartElement("path");
			svg.WriteAttribute("d", "M 0 0 L 10 5 L 0 10 z");
			svg.WriteAttribute("class", "cynefinArrowHead");
			svg.EndElement();
			svg.EndElement();
			svg.EndElement();
		}

		svg.StartElement("g");
		svg.WriteAttribute("transform", new SvgTranslate(layout.Padding, layout.Padding));

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-backgrounds");
		foreach (var quadrant in layout.Quadrants)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("class", "cynefinDomain");
			svg.WriteAttribute("x", quadrant.X);
			svg.WriteAttribute("y", quadrant.Y);
			svg.WriteAttribute("width", quadrant.Width);
			svg.WriteAttribute("height", quadrant.Height);
			WriteFill(svg, quadrant.Fill);
			svg.WriteAttribute("fill-opacity", 0.4);
			svg.WriteAttribute("stroke", "none");
			svg.EndElement();
		}

		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-boundaries");
		foreach (var boundary in layout.Boundaries)
		{
			WriteCurve(svg, "cynefinBoundary", boundary);
		}

		WriteCurve(svg, "cynefinCliff", layout.Cliff);
		svg.EndElement();

		var confusion = layout.Confusion;
		var (left, right) = (confusion.X - confusion.RadiusX, confusion.X + confusion.RadiusX);
		svg.StartElement("path");
		svg.WriteAttribute("class", "cynefinConfusion");
		svg.WriteAttribute("d", $"M{left},{confusion.Y} A{confusion.RadiusX},{confusion.RadiusY} 0 1,1 {right},{confusion.Y} A{confusion.RadiusX},{confusion.RadiusY} 0 1,1 {left},{confusion.Y} Z");
		WriteFill(svg, confusion.Fill);
		svg.WriteAttribute("fill-opacity", 0.5);
		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-labels");
		foreach (var label in layout.DomainLabels)
		{
			var classed = Begin(svg, label.Owner, animation);
			WriteText(svg, "cynefinDomainLabel", label, "middle");
			End(svg, label.Owner, layout, classed, scaled);
		}

		svg.EndElement();

		if (layout.Subtitles.Count > 0)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "cynefin-subtitles");
			// A domain's descriptions follow each other, and are one run of its layer.
			var start = 0;
			while (start < layout.Subtitles.Count)
			{
				var owner = layout.Subtitles[start].Owner;
				var end = start + 1;
				while (end < layout.Subtitles.Count && layout.Subtitles[end].Owner == owner)
				{
					end++;
				}

				var classed = Begin(svg, owner, animation);
				for (var i = start; i < end; i++)
				{
					WriteText(svg, "cynefinSubtitle", layout.Subtitles[i], "middle");
				}

				End(svg, owner, layout, classed, scaled);
				start = end;
			}

			svg.EndElement();
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "cynefin-items");
		foreach (var item in layout.Items)
		{
			var classed = Begin(svg, item.Owner, animation);
			svg.StartElement("g");
			svg.WriteAttribute("transform", new SvgTranslate(item.X, item.Y));
			svg.StartElement("rect");
			svg.WriteAttribute("class", item.Overflow ? "cynefinItemOverflow" : "cynefinItem");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", 0);
			svg.WriteAttribute("width", item.Width);
			svg.WriteAttribute("height", 26);
			svg.WriteAttribute("rx", 4);
			svg.WriteAttribute("ry", 4);
			WriteFill(svg, item.Fill);
			svg.WriteAttribute("fill-opacity", item.Overflow ? 0.6 : 0.95);
			svg.EndElement();
			WriteText(svg, "cynefinItemText", new CynefinText(item.Text, item.Width / 2, 13), "central");
			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, classed);
			svg.EndLayer();
		}

		svg.EndElement();

		if (layout.Arrows.Count > 0)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "cynefin-arrows");
			var marker = "url(#" + layout.MarkerId + ")";
			foreach (var arrow in layout.Arrows)
			{
				var classed = Begin(svg, arrow.Owner, animation);
				svg.StartElement("path");
				svg.WriteAttribute("class", "cynefinArrowLine");
				svg.WriteAttribute("d", $"M{arrow.X1},{arrow.Y1} Q{arrow.ControlX},{arrow.ControlY} {arrow.X2},{arrow.Y2}");
				svg.WriteAttribute("fill", "none");
				svg.WriteAttribute("marker-end", marker);
				if (classed)
				{
					svg.WriteAttribute("data-edge", "true");
				}

				svg.EndElement();
				if (classed)
				{
					animation!.WriteTravels(svg, arrow.Owner);
				}

				if (arrow.Label is { } text)
				{
					WriteText(svg, "cynefinArrowLabel", new CynefinText(text, arrow.ControlX, arrow.ControlY - 6), "auto");
				}

				AnimationStylesheet.EndGroup(svg, classed);
				svg.EndLayer();
				if (states is not null)
				{
					states.WriteLink(svg, arrow.Owner, CynefinAnimation.PathData(arrow), CynefinAnimation.ArrowWidth(context!.Config), null);
				}

				messages?.WriteLink(svg, arrow.Owner);
			}

			svg.EndElement();
		}

		WriteStates(svg, layout, states);
		if (messages is not null && DrawsTokens(layout, messages))
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-tokens");
			foreach (var arrow in layout.Arrows)
			{
				messages.WriteTokens(svg, arrow.Owner);
			}

			svg.EndElement();
		}

		if (layout.Title is { } title)
		{
			WriteText(svg, "cynefinTitle", title, "middle");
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

	/// <summary>Ends a domain's group, with the domain's extent in it when a track scales the domain.</summary>
	private static void End(SvgWriter svg, string? id, CynefinLayout layout, bool classed, IReadOnlySet<string>? scaled)
	{
		if (id is null)
		{
			return;
		}

		if (scaled is not null && scaled.Contains(id) && layout.DomainExtents.TryGetValue(id, out var extent))
		{
			AnimationStylesheet.WriteExtent(svg, extent);
		}

		AnimationStylesheet.EndGroup(svg, classed);
		svg.EndLayer();
	}

	// The state actions' drawings on the domains and the items, after the arrows, so no arrow is drawn over them.
	private static void WriteStates(SvgWriter svg, CynefinLayout layout, StateDrawing? states)
	{
		if (states is null || !DrawsStates(layout, states))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-states");
		foreach (var (id, box) in layout.DomainExtents)
		{
			states.WriteOn(svg, id, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, box.Width, box.Height);
		}

		foreach (var item in layout.Items)
		{
			var box = CynefinAnimation.Badge(item);
			states.WriteOn(svg, item.Owner, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, box.Width, box.Height);
		}

		svg.EndElement();
	}

	private static bool DrawsTokens(CynefinLayout layout, MessageDrawing messages)
	{
		foreach (var arrow in layout.Arrows)
		{
			if (messages.DrawsTokens(arrow.Owner))
			{
				return true;
			}
		}

		return false;
	}

	private static bool DrawsStates(CynefinLayout layout, StateDrawing states)
	{
		foreach (var id in layout.DomainExtents.Keys)
		{
			if (states.Draws(id))
			{
				return true;
			}
		}

		foreach (var item in layout.Items)
		{
			if (states.Draws(item.Owner))
			{
				return true;
			}
		}

		return false;
	}

	private static void WriteCurve(SvgWriter svg, string className, CynefinCurve curve)
	{
		svg.StartElement("path");
		svg.WriteAttribute("class", className);
		svg.WriteAttribute("d", curve);
		svg.WriteAttribute("fill", "none");
		svg.EndElement();
	}

	private static void WriteFill(SvgWriter svg, string? fill)
	{
		if (fill is not null)
		{
			svg.WriteAttribute("fill", fill);
		}
	}

	private static void WriteText(SvgWriter svg, string className, CynefinText text, string baseline)
	{
		svg.StartElement("text");
		svg.WriteAttribute("class", className);
		svg.WriteAttribute("x", text.X);
		svg.WriteAttribute("y", text.Y);
		svg.WriteAttribute("text-anchor", "middle");
		svg.WriteAttribute("dominant-baseline", baseline);
		svg.WriteText(text.Text);
		svg.EndElement();
	}

	private static void WriteText(SvgWriter svg, string name, string? text)
	{
		if (text is null)
		{
			return;
		}

		svg.StartElement(name);
		svg.WriteText(text);
		svg.EndElement();
	}
}
