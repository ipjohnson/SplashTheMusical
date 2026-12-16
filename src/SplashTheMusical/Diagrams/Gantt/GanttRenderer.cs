// Upstream: packages/mermaid/src/diagrams/gantt/ganttRenderer.js
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// Draws a <see cref="GanttLayout"/> as <c>ganttRenderer.js</c> appends its elements: the excluded days, the bottom
/// axis and the top axis, the section bands, the task bars and then their texts, the section titles, the today marker
/// and the title.
/// </summary>
/// <remarks>
/// mermaid.js sets the axis labels' <c>text-anchor</c> as a <c>style</c>, which the SVG writer does not write, so it is
/// an attribute. The attributes <c>transform-origin</c> and <c>text-height</c> are outside the writer's allowlist and
/// draw nothing without the <c>.milestone</c> rule's <c>transform</c>, which a milestone's <c>transform</c> attribute
/// stands in for.
/// </remarks>
internal static class GanttRenderer
{
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each task's bar, each task's text and
	/// each section's title, or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on the bars after the section titles, or <c>null</c>.</param>
	/// <param name="messages">A sweep's growth of each bar after it, its copy of each name after the name, and its playhead after the bars, or <c>null</c>.</param>
	public static void Render(GanttLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null, MessageDrawing? messages = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var drawing = layout.Drawing;
		if (drawing.Excludes.Count > 0)
		{
			svg.StartElement("g");
			foreach (var range in drawing.Excludes)
			{
				svg.StartElement("rect");
				svg.WriteAttribute("id", range.Id);
				svg.WriteAttribute("x", range.X);
				svg.WriteAttribute("y", range.Y);
				svg.WriteAttribute("width", range.Width);
				svg.WriteAttribute("height", range.Height);
				svg.WriteAttribute("class", "exclude-range");
				svg.EndElement();
			}

			svg.EndElement();
		}

		Axis(svg, drawing.BottomAxis);
		if (drawing.TopAxis is { } top)
		{
			Axis(svg, top);
		}

		svg.StartElement("g");
		foreach (var band in drawing.Bands)
		{
			svg.StartElement("rect");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", band.Y);
			svg.WriteAttribute("width", band.Width);
			svg.WriteAttribute("height", band.Height);
			svg.WriteAttribute("class", band.Class);
			svg.EndElement();
		}

		svg.EndElement();
		Bars(svg, drawing.Bars, animation, messages);
		if (messages is { DrawsPlayheads: true })
		{
			messages.WritePlayheads(svg);
		}

		SectionTitles(svg, layout, animation);
		if (states is not null && DrawsAnyBar(drawing.Bars, states))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-states");
			foreach (var bar in drawing.Bars)
			{
				if (bar.Task.Id is { } id)
				{
					states.WriteOn(svg, id, bar.X + (bar.Width / 2), bar.Y + (bar.Height / 2), bar.Width, bar.Height);
				}
			}

			svg.EndElement();
		}

		if (drawing.Today is { } today)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "today");
			svg.StartElement("line");
			svg.WriteAttribute("x1", today.X);
			svg.WriteAttribute("x2", today.X);
			svg.WriteAttribute("y1", today.Y1);
			svg.WriteAttribute("y2", today.Y2);
			svg.WriteAttribute("class", today.StyleClass is { } style ? "today " + style : "today");
			svg.EndElement();
			svg.EndElement();
		}

		svg.StartElement("text");
		svg.WriteAttribute("x", drawing.Title.X);
		svg.WriteAttribute("y", drawing.Title.Y);
		svg.WriteAttribute("class", "titleText");
		svg.WriteText(drawing.Title.Text);
		svg.EndElement();
	}

	private static bool DrawsAnyBar(IReadOnlyList<GanttBar> bars, StateDrawing states)
	{
		foreach (var bar in bars)
		{
			if (bar.Task.Id is { } id && states.Draws(id))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>d3's axis in a <c>g.grid</c>, with the label attributes <c>makeGrid</c> sets.</summary>
	private static void Axis(SvgWriter svg, GanttAxis axis)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "grid");
		svg.WriteAttribute("transform", $"translate({axis.TranslateX}, {axis.TranslateY})");
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("font-size", 10);
		svg.WriteAttribute("font-family", "sans-serif");
		svg.WriteAttribute("text-anchor", "middle");
		svg.StartElement("path");
		svg.WriteAttribute("class", "domain");
		svg.WriteAttribute("stroke", "currentColor");
		svg.WriteAttribute("d", axis.Domain);
		svg.EndElement();
		var k = axis.Top ? -1 : 1;
		foreach (var tick in axis.Ticks)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "tick");
			svg.WriteAttribute("opacity", 1);
			svg.WriteAttribute("transform", $"translate({tick.X},0)");
			svg.StartElement("line");
			svg.WriteAttribute("stroke", "currentColor");
			svg.WriteAttribute("y2", k * axis.TickSize);
			svg.EndElement();
			svg.StartElement("text");
			svg.WriteAttribute("fill", "#000");
			svg.WriteAttribute("y", k * 3);
			svg.WriteAttribute("dy", axis.Top ? "0em" : "1em");
			svg.WriteAttribute("text-anchor", "middle");
			svg.WriteAttribute("stroke", "none");
			svg.WriteAttribute("font-size", 10);
			svg.WriteText(tick.Label);
			svg.EndElement();
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void Bars(SvgWriter svg, IReadOnlyList<GanttBar> bars, AnimationStylesheet? animation, MessageDrawing? messages)
	{
		svg.StartElement("g");
		foreach (var bar in bars)
		{
			var id = bar.Task.Id ?? "";
			svg.BeginLayer(id);
			var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
			svg.StartElement("rect");
			svg.WriteAttribute("id", bar.Id);
			svg.WriteAttribute("rx", 3);
			svg.WriteAttribute("ry", 3);
			svg.WriteAttribute("x", bar.X);
			svg.WriteAttribute("y", bar.Y);
			svg.WriteAttribute("width", bar.Width);
			svg.WriteAttribute("height", bar.Height);
			if (bar.Task.Milestone)
			{
				svg.WriteAttribute("transform", $"translate({bar.CenterX},{bar.CenterY}) rotate(45) scale(0.8,0.8) translate({-bar.CenterX},{-bar.CenterY})");
			}

			svg.WriteAttribute("class", bar.Class);
			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
			messages?.WriteLink(svg, id);
		}

		foreach (var bar in bars)
		{
			var id = bar.Task.Id ?? "";
			svg.BeginLayer(id);
			var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
			Text(svg, bar.Text, withId: true);
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
			messages?.WriteName(svg, id, writer => Text(writer, bar.Text, withId: false));
		}

		svg.EndElement();
	}

	/// <summary>A task's text, or a copy of it without its id, which a sweep shows while the task grows.</summary>
	private static void Text(SvgWriter svg, GanttBarText text, bool withId)
	{
		svg.StartElement("text");
		if (withId)
		{
			svg.WriteAttribute("id", text.Id);
		}

		svg.WriteAttribute("font-size", text.FontSize);
		svg.WriteAttribute("x", text.X);
		svg.WriteAttribute("y", text.Y);
		svg.WriteAttribute("class", text.Class);
		svg.WriteText(text.Text);
		svg.EndElement();
	}

	/// <summary>The title of the section with the animation id <paramref name="id"/>, <c>section:&lt;n&gt;</c>, or <c>null</c>.</summary>
	internal static GanttSectionTitle? SectionTitle(GanttLayout layout, string id)
	{
		foreach (var title in layout.Drawing.SectionTitles)
		{
			if (SectionId(layout, title) == id)
			{
				return title;
			}
		}

		return null;
	}

	/// <summary>
	/// The animation id of a section's title: <c>section:&lt;n&gt;</c> of the first section of its name, or <c>null</c>
	/// for a title of a name the chart's sections do not hold.
	/// </summary>
	private static string? SectionId(GanttLayout layout, GanttSectionTitle title)
	{
		var index = -1;
		for (var i = 0; i < layout.Sections.Count; i++)
		{
			if (layout.Sections[i] == title.Name)
			{
				index = i;
				break;
			}
		}

		return index < 0 ? null : GanttAnimation.SectionId(index);
	}

	private static void SectionTitles(SvgWriter svg, GanttLayout layout, AnimationStylesheet? animation)
	{
		svg.StartElement("g");
		foreach (var title in layout.Drawing.SectionTitles)
		{
			var id = SectionId(layout, title);
			if (id is not null)
			{
				svg.BeginLayer(id);
			}

			var animated = AnimationStylesheet.StartGroup(svg, id is null ? null : animation?.ClassOf(id));
			svg.StartElement("text");
			svg.WriteAttribute("dy", $"{title.Dy}em");
			svg.WriteAttribute("x", 10);
			svg.WriteAttribute("y", title.Y);
			svg.WriteAttribute("font-size", title.FontSize);
			svg.WriteAttribute("class", title.Class);
			for (var j = 0; j < title.Rows.Count; j++)
			{
				svg.StartElement("tspan");
				svg.WriteAttribute("alignment-baseline", "central");
				svg.WriteAttribute("x", "10");
				if (j > 0)
				{
					svg.WriteAttribute("dy", "1em");
				}

				svg.WriteText(title.Rows[j]);
				svg.EndElement();
			}

			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, animated);
			if (id is not null)
			{
				svg.EndLayer();
			}
		}

		svg.EndElement();
	}
}
