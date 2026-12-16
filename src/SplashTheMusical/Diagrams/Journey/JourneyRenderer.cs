// Upstream: packages/mermaid/src/diagrams/user-journey/journeyRenderer.ts
// Upstream: packages/mermaid/src/diagrams/user-journey/svgDraw.js
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// Draws a <see cref="JourneyLayout"/> as <c>journeyRenderer.ts</c> appends its elements: the arrowhead's
/// <c>defs</c>, the legend, a <c>g</c> per section header and per task, the title and the activity line.
/// </summary>
/// <remarks>
/// mermaid.js writes a label's <c>text-anchor</c>, <c>font-size</c> and <c>font-family</c> as a <c>style</c>, which
/// the SVG writer does not write, so they are attributes. A <c>foreignObject</c> label is a <c>text.label</c> per line,
/// and the <c>switch</c> and its fallback text, which Chromium does not draw, are left out. The face's
/// <c>overflow</c>, which a circle does not read, is left out.
/// </remarks>
internal static class JourneyRenderer
{
	/// <summary><c>d3.arc</c> from π/2 to 3π/2 between radii 7.5 and 15/2.2, as d3-path rounds it to 3 decimals.</summary>
	private const string SmilePath = "M7.5,0A7.5,7.5,0,1,1,-7.5,0L-6.818,0A6.818,6.818,0,1,0,6.818,0Z";

	/// <summary><c>d3.arc</c> from 3π/2 to 5π/2 between the same radii.</summary>
	private const string SadPath = "M-7.5,0A7.5,7.5,0,1,1,7.5,0L6.818,0A6.818,6.818,0,1,0,-6.818,0Z";

	/// <param name="sections">The sections' names, each once, which number the sections an animation names.</param>
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each section's header and each task,
	/// or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on each task's face after the tasks, or <c>null</c>.</param>
	public static void Render(JourneyLayout layout, SvgWriter svg, IReadOnlyList<string>? sections = null, AnimationStylesheet? animation = null, StateDrawing? states = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var drawing = layout.Drawing;
		svg.StartElement("defs");
		svg.StartElement("marker");
		svg.WriteAttribute("id", drawing.MarkerId);
		svg.WriteAttribute("refX", 5);
		svg.WriteAttribute("refY", 2);
		svg.WriteAttribute("markerWidth", 6);
		svg.WriteAttribute("markerHeight", 4);
		svg.WriteAttribute("orient", "auto");
		svg.StartElement("path");
		svg.WriteAttribute("d", "M 0,0 V 4 L6,2 Z");
		svg.EndElement();
		svg.EndElement();
		svg.EndElement();

		foreach (var entry in drawing.Legend)
		{
			Actor(svg, entry.Circle);
			foreach (var line in entry.Lines)
			{
				svg.StartElement("text");
				svg.WriteAttribute("x", line.X);
				svg.WriteAttribute("y", line.Y);
				svg.WriteAttribute("class", "legend");
				svg.StartElement("tspan");
				svg.WriteAttribute("x", line.TextX);
				svg.WriteText(line.Text);
				svg.EndElement();
				svg.EndElement();
			}
		}

		var tasks = 0;
		foreach (var part in drawing.Parts)
		{
			var id = part switch
			{
				JourneyTaskPart => JourneyAnimation.TaskId(tasks++),
				JourneySectionPart header => JourneyAnimation.SectionId(sections ?? [], header.Name),
				_ => null,
			};
			if (id is not null)
			{
				svg.BeginLayer(id);
			}

			var animated = AnimationStylesheet.StartGroup(svg, id is null ? null : animation?.ClassOf(id));
			svg.StartElement("g");
			if (part is JourneySectionPart section)
			{
				Rect(svg, section.Rect);
				Label(svg, section.Label, drawing);
			}
			else if (part is JourneyTaskPart task)
			{
				Task(svg, task, drawing);
			}

			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, animated);
			if (id is not null)
			{
				svg.EndLayer();
			}
		}

		var faces = new List<JourneyTaskPart>();
		foreach (var part in drawing.Parts)
		{
			if (part is JourneyTaskPart face)
			{
				faces.Add(face);
			}
		}

		if (states is not null && DrawsFace(faces.Count, states))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-states");
			for (var i = 0; i < faces.Count; i++)
			{
				var face = JourneyAnimation.Face(faces[i].Face);
				states.WriteOn(svg, JourneyAnimation.TaskId(i), (face.MinX + face.MaxX) / 2, (face.MinY + face.MaxY) / 2, face.Width, face.Height);
			}

			svg.EndElement();
		}

		if (drawing.Title is { } title)
		{
			svg.StartElement("text");
			svg.WriteAttribute("x", title.X);
			svg.WriteAttribute("font-size", title.FontSize);
			svg.WriteAttribute("font-weight", "bold");
			svg.WriteAttribute("y", title.Y);
			if (title.Fill is { } fill)
			{
				svg.WriteAttribute("fill", fill);
			}

			if (title.FontFamily is { } family)
			{
				svg.WriteAttribute("font-family", family);
			}

			svg.WriteText(title.Text);
			svg.EndElement();
		}

		var activity = drawing.ActivityLine;
		svg.StartElement("line");
		svg.WriteAttribute("x1", activity.X1);
		svg.WriteAttribute("y1", activity.Y);
		svg.WriteAttribute("x2", activity.X2);
		svg.WriteAttribute("y2", activity.Y);
		svg.WriteAttribute("stroke-width", 4);
		svg.WriteAttribute("stroke", "black");
		svg.WriteAttribute("marker-end", "url(#" + drawing.MarkerId + ")");
		svg.EndElement();
	}

	/// <summary><c>drawTask</c>: the dashed line, the face, the card, the people's circles and the label.</summary>
	private static void Task(SvgWriter svg, JourneyTaskPart task, JourneyDrawing drawing)
	{
		svg.StartElement("line");
		svg.WriteAttribute("id", task.LineId);
		svg.WriteAttribute("x1", task.Center);
		svg.WriteAttribute("y1", task.LineTop);
		svg.WriteAttribute("x2", task.Center);
		svg.WriteAttribute("y2", task.LineBottom);
		svg.WriteAttribute("class", "task-line");
		svg.WriteAttribute("stroke-width", "1px");
		svg.WriteAttribute("stroke-dasharray", "4 2");
		svg.WriteAttribute("stroke", "#666");
		svg.EndElement();

		Face(svg, task.Face);
		Rect(svg, task.Rect);
		foreach (var person in task.People)
		{
			Actor(svg, person);
		}

		Label(svg, task.Label, drawing);
	}

	/// <summary><c>drawFace</c>: the circle, then a <c>g</c> of the eyes and the mouth.</summary>
	private static void Face(SvgWriter svg, JourneyFace face)
	{
		const double Radius = 15;
		svg.StartElement("circle");
		svg.WriteAttribute("cx", face.Cx);
		svg.WriteAttribute("cy", JourneyFace.Drawn(face.Cy));
		svg.WriteAttribute("class", "face");
		svg.WriteAttribute("r", Radius);
		svg.WriteAttribute("stroke-width", 2);
		svg.EndElement();

		svg.StartElement("g");
		Eye(svg, face.Cx - (Radius / 3), face.Cy - (Radius / 3));
		Eye(svg, face.Cx + (Radius / 3), face.Cy - (Radius / 3));
		if (face.Mood == JourneyMood.Ambivalent)
		{
			svg.StartElement("line");
			svg.WriteAttribute("class", "mouth");
			svg.WriteAttribute("stroke", "#666");
			svg.WriteAttribute("x1", face.Cx - 5);
			svg.WriteAttribute("y1", JourneyFace.Drawn(face.Cy + 7));
			svg.WriteAttribute("x2", face.Cx + 5);
			svg.WriteAttribute("y2", JourneyFace.Drawn(face.Cy + 7));
			svg.WriteAttribute("stroke-width", "1px");
			svg.EndElement();
		}
		else
		{
			var smile = face.Mood == JourneyMood.Smile;
			var y = face.Cy + (smile ? 2 : 7);
			svg.StartElement("path");
			svg.WriteAttribute("class", "mouth");
			svg.WriteAttribute("d", smile ? SmilePath : SadPath);

			// A translate by a number that is not finite does not parse, and Chromium draws the mouth untransformed.
			if (double.IsFinite(y))
			{
				svg.WriteAttribute("transform", new SvgTranslate(face.Cx, y));
			}

			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void Eye(SvgWriter svg, double cx, double cy)
	{
		svg.StartElement("circle");
		svg.WriteAttribute("cx", cx);
		svg.WriteAttribute("cy", JourneyFace.Drawn(cy));
		svg.WriteAttribute("r", 1.5);
		svg.WriteAttribute("stroke-width", 2);
		svg.WriteAttribute("fill", "#666");
		svg.WriteAttribute("stroke", "#666");
		svg.EndElement();
	}

	/// <summary><c>drawCircle</c>: a person's circle, with the person's name as its <c>title</c> on a task.</summary>
	private static void Actor(SvgWriter svg, JourneyActor actor)
	{
		svg.StartElement("circle");
		svg.WriteAttribute("cx", actor.Cx);
		svg.WriteAttribute("cy", actor.Cy);
		svg.WriteAttribute("class", "actor-" + actor.Position.ToString(System.Globalization.CultureInfo.InvariantCulture));
		if (actor.Fill is { } fill)
		{
			svg.WriteAttribute("fill", fill);
		}

		svg.WriteAttribute("stroke", "#000");
		svg.WriteAttribute("r", 7);
		if (actor.Title is { } title)
		{
			svg.StartElement("title");
			svg.WriteText(title);
			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary><c>svgDrawCommon.drawRect</c> of a section header or a task card.</summary>
	private static void Rect(SvgWriter svg, JourneyRect rect)
	{
		svg.StartElement("rect");
		svg.WriteAttribute("x", rect.X);
		svg.WriteAttribute("y", rect.Y);
		if (rect.Fill is { } fill)
		{
			svg.WriteAttribute("fill", fill);
		}

		svg.WriteAttribute("stroke", "#666");
		svg.WriteAttribute("width", rect.Width);
		svg.WriteAttribute("height", rect.Height);
		svg.WriteAttribute("rx", 3);
		svg.WriteAttribute("ry", 3);
		svg.WriteAttribute("class", rect.Class);
		svg.EndElement();
	}

	private static void Label(SvgWriter svg, JourneyLabel label, JourneyDrawing drawing)
	{
		foreach (var line in label.Lines)
		{
			svg.StartElement("text");
			svg.WriteAttribute("x", label.X);
			svg.WriteAttribute("y", line.Y);
			switch (drawing.Placement)
			{
				case JourneyTextPlacement.ForeignObject:
					svg.WriteAttribute("class", "label");
					svg.WriteAttribute("text-anchor", "middle");
					svg.WriteText(line.Text);
					break;
				case JourneyTextPlacement.Text:
					svg.WriteAttribute("text-anchor", "middle");
					svg.WriteAttribute("class", label.Class);
					svg.WriteText(line.Text);
					break;
				default:
					if (label.Fill is { } fill)
					{
						svg.WriteAttribute("fill", fill);
					}

					svg.WriteAttribute("dominant-baseline", "central");
					svg.WriteAttribute("alignment-baseline", "central");
					svg.WriteAttribute("class", label.Class);
					svg.WriteAttribute("text-anchor", "middle");
					if (drawing.TaskFontSize is { } size)
					{
						svg.WriteAttribute("font-size", size);
					}

					if (drawing.TaskFontFamily is { } family)
					{
						svg.WriteAttribute("font-family", family);
					}

					svg.StartElement("tspan");
					svg.WriteAttribute("x", label.X);
					if (double.IsFinite(line.Dy))
					{
						svg.WriteAttribute("dy", line.Dy);
					}

					svg.WriteText(line.Text);
					svg.EndElement();
					break;
			}

			svg.EndElement();
		}
	}

	private static bool DrawsFace(int count, StateDrawing states)
	{
		for (var i = 0; i < count; i++)
		{
			if (states.Draws(JourneyAnimation.TaskId(i)))
			{
				return true;
			}
		}

		return false;
	}
}
