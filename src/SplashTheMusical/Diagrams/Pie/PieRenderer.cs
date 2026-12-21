// Upstream: packages/mermaid/src/diagrams/pie/pieRenderer.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// Writes a <see cref="PieLayout"/> as <c>draw</c> builds its DOM: a group translated to the middle of the chart, which
/// holds the group of the outer circle, the slices and their percentages, then the title and a group per legend entry.
/// </summary>
/// <remarks>
/// mermaid.js gives a legend swatch its colour and a percentage its <c>text-anchor</c> in <c>style</c> attributes, which
/// <see cref="SvgWriter"/> does not write, so STM writes them as presentation attributes. No rule of the stylesheet
/// sets them, so they draw the same. A highlighted slice gets the stylesheet's <c>scale: 1.05</c> as a <c>transform</c>.
/// </remarks>
internal static class PieRenderer
{
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each slice's arc and its percentage, and
	/// around each legend entry of a slice, or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on the slices after the chart, or <c>null</c>.</param>
	public static void Render(PieLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("g");
		svg.WriteAttribute("transform", "translate(225,225)");

		svg.StartElement("g");
		if (layout.PieTransform is { } pieTransform)
		{
			svg.WriteAttribute("transform", pieTransform);
		}

		svg.StartElement("circle");
		svg.WriteAttribute("cx", 0);
		svg.WriteAttribute("cy", 0);
		svg.WriteAttribute("r", layout.OuterCircleRadius);
		svg.WriteAttribute("class", "pieOuterCircle");
		svg.EndElement();

		for (var i = 0; i < layout.Slices.Count; i++)
		{
			var slice = layout.Slices[i];
			var id = PieAnimation.SliceId(i);
			svg.BeginLayer(id);
			var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
			svg.StartElement("path");
			svg.WriteAttribute("d", slice.Path);
			if (slice.Fill is { } fill)
			{
				svg.WriteAttribute("fill", fill);
			}

			svg.WriteAttribute("class", slice.ClassName);
			if (slice.Highlighted)
			{
				svg.WriteAttribute("transform", "scale(1.05)");
			}

			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
		}

		for (var i = 0; i < layout.Slices.Count; i++)
		{
			var slice = layout.Slices[i];
			var id = PieAnimation.SliceId(i);
			svg.BeginLayer(id);
			var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
			svg.StartElement("text");
			svg.WriteAttribute("transform", slice.LabelTransform);
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("class", "slice");
			svg.WriteText(slice.Percent);
			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
		}

		svg.EndElement();

		svg.StartElement("text");
		svg.WriteAttribute("x", 0);
		svg.WriteAttribute("y", -200);
		svg.WriteAttribute("class", "pieTitleText");
		svg.WriteText(layout.Title);
		svg.EndElement();

		foreach (var entry in layout.Legend)
		{
			var follower = entry.Slice is { } slice ? PieAnimation.LegendId(slice) : null;
			if (follower is not null)
			{
				svg.BeginLayer(follower);
			}

			var followed = AnimationStylesheet.StartGroup(svg, follower is null ? null : animation?.ClassOf(follower));
			svg.StartElement("g");
			svg.WriteAttribute("class", "legend");
			svg.WriteAttribute("transform", entry.Transform);
			svg.StartElement("rect");
			svg.WriteAttribute("width", 18);
			svg.WriteAttribute("height", 18);
			if (entry.Color is { } color)
			{
				svg.WriteAttribute("fill", color);
				svg.WriteAttribute("stroke", color);
			}

			svg.EndElement();
			svg.StartElement("text");
			svg.WriteAttribute("x", 22);
			svg.WriteAttribute("y", 14);
			svg.WriteText(entry.Text);
			svg.EndElement();
			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, followed);
			if (follower is not null)
			{
				svg.EndLayer();
			}
		}

		svg.EndElement();
		if (states is not null && DrawsAny(states, layout.Slices.Count))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-states");
			for (var i = 0; i < layout.Slices.Count; i++)
			{
				var ring = PieAnimation.Ring(layout.Slices[i]);
				states.WriteOn(svg, PieAnimation.SliceId(i), (ring.MinX + ring.MaxX) / 2, (ring.MinY + ring.MaxY) / 2, ring.Width, ring.Height);
			}

			svg.EndElement();
		}
	}

	private static bool DrawsAny(StateDrawing states, int slices)
	{
		for (var i = 0; i < slices; i++)
		{
			if (states.Draws(PieAnimation.SliceId(i)))
			{
				return true;
			}
		}

		return false;
	}
}
