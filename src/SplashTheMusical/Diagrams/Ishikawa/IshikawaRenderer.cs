// Upstream: packages/mermaid/src/diagrams/ishikawa/ishikawaRenderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// Writes an <see cref="IshikawaLayout"/> as <c>draw</c> builds its DOM: the <c>g.ishikawa</c> with the arrowhead's
/// marker, the spine, the head and a <c>g.ishikawa-pair</c> per two causes, with every branch and bone starting at the
/// arrowhead.
/// </summary>
/// <remarks>
/// The styles give some texts their <c>dominant-baseline</c>, which STM writes as the attribute, because the writer's
/// stylesheet has no such property. A diagram without a root draws nothing, as <c>draw</c> returns before it.
/// An animation puts the head, each cause's line and label, and each bone in the layer of its
/// <see cref="IshikawaAnimation"/> id and, in the stylesheet output, in a group of its class.
/// </remarks>
internal static class IshikawaRenderer
{
	/// <param name="animation">The animation of the stylesheet output, whose classes go on a group around each element, or <c>null</c>.</param>
	/// <param name="states">The states' overlays, drawn on the elements after the diagram, or <c>null</c>.</param>
	/// <param name="scaled">The ids of the elements a scale track names, whose groups hold their extent, or <c>null</c>.</param>
	public static void Render(IshikawaLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null, IReadOnlySet<string>? scaled = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		if (layout.Drawing is not { } drawing)
		{
			return;
		}

		var named = animation is not null || states is not null || scaled is not null || svg.RecordsLayers;
		var markerUrl = "url(#" + drawing.MarkerId + ")";
		svg.StartElement("g");
		svg.WriteAttribute("class", "ishikawa");
		svg.StartElement("defs");
		svg.StartElement("marker");
		svg.WriteAttribute("id", drawing.MarkerId);
		svg.WriteAttribute("viewBox", "0 0 10 10");
		svg.WriteAttribute("refX", 0);
		svg.WriteAttribute("refY", 5);
		svg.WriteAttribute("markerWidth", 6);
		svg.WriteAttribute("markerHeight", 6);
		svg.WriteAttribute("orient", "auto");
		svg.StartElement("path");
		svg.WriteAttribute("d", "M 10 0 L 0 5 L 10 10 Z");
		svg.WriteAttribute("class", "ishikawa-arrow");
		svg.EndElement();
		svg.EndElement();
		svg.EndElement();

		Line(svg, "ishikawa-spine", drawing.Spine, null);

		var head = drawing.Head;
		var classed = Begin(svg, Id(head.Node), animation);
		svg.StartElement("g");
		svg.WriteAttribute("class", "ishikawa-head-group");
		svg.WriteAttribute("transform", $"translate(0,{head.Y})");
		svg.StartElement("path");
		svg.WriteAttribute("class", "ishikawa-head");
		svg.WriteAttribute("d", $"M 0 {-head.Height / 2} L 0 {head.Height / 2} Q {head.Width * 2.4} 0 0 {-head.Height / 2} Z");
		svg.EndElement();
		Text(svg, head.Label, (head.LabelDx, head.LabelDy));
		svg.EndElement();
		End(svg, Id(head.Node), IshikawaAnimation.Bounds(head.Box), classed, scaled);

		foreach (var pair in drawing.Pairs)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "ishikawa-pair");
			foreach (var branch in pair.Branches)
			{
				classed = Begin(svg, Id(branch.Node), animation);
				Line(svg, "ishikawa-branch", branch.Line, markerUrl);
				svg.StartElement("g");
				svg.WriteAttribute("class", "ishikawa-label-group");
				svg.StartElement("rect");
				svg.WriteAttribute("class", "ishikawa-label-box");
				svg.WriteAttribute("x", branch.LabelBox.X);
				svg.WriteAttribute("y", branch.LabelBox.Y);
				svg.WriteAttribute("width", branch.LabelBox.Width);
				svg.WriteAttribute("height", branch.LabelBox.Height);
				svg.EndElement();
				Text(svg, branch.Label, null);
				svg.EndElement();
				End(svg, Id(branch.Node), IshikawaAnimation.Bounds(branch.Extent), classed, scaled);

				foreach (var bone in branch.Bones)
				{
					classed = Begin(svg, Id(bone.Node), animation);
					svg.StartElement("g");
					svg.WriteAttribute("class", "ishikawa-sub-group");
					Line(svg, "ishikawa-sub-branch", bone.Line, markerUrl);
					Text(svg, bone.Label, null);
					svg.EndElement();
					End(svg, Id(bone.Node), IshikawaAnimation.Bounds(bone.Extent), classed, scaled);
				}
			}

			svg.EndElement();
		}

		WriteStates(svg, layout, drawing, states);
		svg.EndElement();

		// A still render names no element, so it does not work out the ids.
		string Id(IshikawaNode node) => named ? layout.IdOf(node) : "";
	}

	private static bool Begin(SvgWriter svg, string id, AnimationStylesheet? animation)
	{
		svg.BeginLayer(id);
		return AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
	}

	private static void End(SvgWriter svg, string id, ShapeBounds extent, bool classed, IReadOnlySet<string>? scaled)
	{
		if (scaled is not null && scaled.Contains(id))
		{
			AnimationStylesheet.WriteExtent(svg, extent);
		}

		AnimationStylesheet.EndGroup(svg, classed);
		svg.EndLayer();
	}

	// The state actions' drawings: on the head, on a cause's label box and on a bone's text, after the whole diagram.
	private static void WriteStates(SvgWriter svg, IshikawaLayout layout, IshikawaDrawing drawing, StateDrawing? states)
	{
		if (states is null)
		{
			return;
		}

		var rings = new List<(string Id, IshikawaBox Box)> { (layout.IdOf(drawing.Head.Node), drawing.Head.Box) };
		foreach (var pair in drawing.Pairs)
		{
			foreach (var branch in pair.Branches)
			{
				rings.Add((layout.IdOf(branch.Node), branch.LabelBox));
				foreach (var bone in branch.Bones)
				{
					rings.Add((layout.IdOf(bone.Node), bone.Label.Box));
				}
			}
		}

		if (!rings.Exists(r => states.Draws(r.Id)))
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-states");
		foreach (var (id, box) in rings)
		{
			states.WriteOn(svg, id, box.X + (box.Width / 2), box.Y + (box.Height / 2), box.Width, box.Height);
		}

		svg.EndElement();
	}

	private static void Line(SvgWriter svg, string className, IshikawaLine line, string? markerUrl)
	{
		svg.StartElement("line");
		svg.WriteAttribute("class", className);
		svg.WriteAttribute("x1", line.X1);
		svg.WriteAttribute("y1", line.Y1);
		svg.WriteAttribute("x2", line.X2);
		svg.WriteAttribute("y2", line.Y2);
		if (markerUrl is not null)
		{
			svg.WriteAttribute("marker-start", markerUrl);
		}

		svg.EndElement();
	}

	private static void Text(SvgWriter svg, IshikawaText text, (double X, double Y)? translate)
	{
		svg.StartElement("text");
		svg.WriteAttribute("class", text.ClassName);
		svg.WriteAttribute("text-anchor", text.Anchor);
		if (text.Baseline is { } baseline)
		{
			svg.WriteAttribute("dominant-baseline", baseline);
		}

		svg.WriteAttribute("x", text.X);
		svg.WriteAttribute("y", text.Y);
		if (translate is { } by)
		{
			svg.WriteAttribute("transform", $"translate({by.X},{by.Y})");
		}

		for (var i = 0; i < text.Lines.Count; i++)
		{
			svg.StartElement("tspan");
			svg.WriteAttribute("x", text.X);
			svg.WriteAttribute("dy", i == 0 ? 0 : text.LineHeight);
			svg.WriteText(text.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
	}
}
