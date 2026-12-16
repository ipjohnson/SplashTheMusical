// Upstream: packages/mermaid/src/diagrams/kanban/kanbanRenderer.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/clusters.js
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/kanbanItem.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// Writes a <see cref="KanbanLayout"/> as <c>draw</c> builds its DOM: <c>g.sections</c> with a <c>g.cluster</c> per
/// column, then <c>g.items</c> with a <c>g.node</c> per card. mermaid.js gives a column the class <c>undefined</c> and a
/// card the class <c>undefined</c>, from the <c>cssClasses</c> <c>getData</c> does not set, and STM writes them too.
/// </summary>
/// <remarks>
/// A label is SVG <c>text</c> where mermaid.js draws an HTML label, with no <c>fill</c> of its own, so it takes the
/// colour of <c>.cluster-label</c> and <c>.label</c> as the HTML label's <c>color</c> does. A ticket in a link is in a
/// <c>g.kanban-ticket-link</c> with no <c>href</c>, because STM writes no links. Its text carries the link's underline
/// itself, because Chromium paints an underline a <c>g</c> gives in the <c>g</c>'s fill and stroke, and mermaid.js's
/// HTML label paints it in the text's colour.
/// </remarks>
internal static class KanbanRenderer
{
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each column's rect and title and each
	/// card, or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on the cards after them, or <c>null</c>.</param>
	/// <param name="messages">
	/// A move's copies of each column's rect at the heights it grows to, after the rect, and the column's counts after
	/// its title, or <c>null</c>.
	/// </param>
	public static void Render(KanbanLayout layout, SvgWriter svg, string svgId, AnimationStylesheet? animation = null, StateDrawing? states = null, MessageDrawing? messages = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("g");
		svg.WriteAttribute("class", "sections");
		var drawn = new HashSet<string>(StringComparer.Ordinal);
		foreach (var section in layout.Sections)
		{
			var first = drawn.Add(section.Id);
			svg.StartElement("g");
			svg.WriteAttribute("class", $"cluster undefined section-{section.Number}");
			svg.WriteAttribute("id", $"{svgId}-{section.Id}");
			svg.WriteAttribute("data-look", layout.Look);
			svg.BeginLayer(section.Id);
			var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(section.Id));
			WriteRect(svg, section.X, section.Y, section.Width, section.Height);
			if (first && messages is not null && messages.DrawsGrown(section.Id))
			{
				// A grown copy covers the rect and not the title, so the column's layer is cut around it.
				AnimationStylesheet.EndGroup(svg, animated);
				svg.EndLayer();
				messages.WriteGrown(svg, section.Id, (writer, box) => WriteRect(writer, box.X, box.Y, box.Width, box.Height));
				svg.BeginLayer(section.Id);
				animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(section.Id));
			}

			WriteLabel(svg, section.Label, "cluster-label", layout.FontSize);
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
			if (first)
			{
				messages?.WriteTokens(svg, section.Id);
			}

			svg.EndElement();
		}

		svg.EndElement();
		svg.StartElement("g");
		svg.WriteAttribute("class", "items");
		foreach (var card in layout.Cards)
		{
			svg.BeginLayer(card.Id);
			var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(card.Id));
			WriteCard(svg, card, svgId, layout.FontSize);
			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
		}

		svg.EndElement();
		if (states is not null && DrawsAny(layout.Cards, states))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-states");
			var seen = new HashSet<string>(StringComparer.Ordinal);
			foreach (var card in layout.Cards)
			{
				if (seen.Add(card.Id))
				{
					states.WriteOn(svg, card.Id, card.X, card.Y, card.Width, card.Height);
				}
			}

			svg.EndElement();
		}
	}

	private static bool DrawsAny(IReadOnlyList<KanbanCardDrawing> cards, StateDrawing states)
	{
		foreach (var card in cards)
		{
			if (states.Draws(card.Id))
			{
				return true;
			}
		}

		return false;
	}

	private static void WriteRect(SvgWriter svg, double x, double y, double width, double height)
	{
		svg.StartElement("rect");
		svg.WriteAttribute("rx", KanbanLayoutStep.CornerRadius);
		svg.WriteAttribute("ry", KanbanLayoutStep.CornerRadius);
		svg.WriteAttribute("x", x);
		svg.WriteAttribute("y", y);
		svg.WriteAttribute("width", width);
		svg.WriteAttribute("height", height);
		svg.EndElement();
	}

	/// <summary><c>kanbanItem</c>'s children in its order: the rect, the ticket's link, the title, the ticket, the assignee and the priority's line.</summary>
	private static void WriteCard(SvgWriter svg, KanbanCardDrawing card, string svgId, double fontSize)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "node undefined");
		svg.WriteAttribute("id", $"{svgId}-{card.Id}");
		svg.WriteAttribute("transform", new SvgTranslate(card.X, card.Y));
		svg.StartElement("rect");
		svg.WriteAttribute("class", "basic label-container __APA__");
		svg.WriteAttribute("rx", KanbanLayoutStep.CornerRadius);
		svg.WriteAttribute("ry", KanbanLayoutStep.CornerRadius);
		svg.WriteAttribute("x", -card.Width / 2);
		svg.WriteAttribute("y", -card.Height / 2);
		svg.WriteAttribute("width", card.Width);
		svg.WriteAttribute("height", card.Height);
		svg.EndElement();
		if (card.TicketLinked && card.Ticket.Box.HasText)
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "kanban-ticket-link");
			WriteLabel(svg, card.Ticket, "label", fontSize, underline: true);
			svg.EndElement();
		}

		WriteLabel(svg, card.Title, "label", fontSize);
		if (!card.TicketLinked)
		{
			WriteLabel(svg, card.Ticket, "label", fontSize);
		}

		WriteLabel(svg, card.Assigned, "label", fontSize);
		if (card.Priority is { } priority)
		{
			svg.StartElement("line");
			svg.WriteAttribute("x1", priority.X);
			svg.WriteAttribute("y1", priority.Y1);
			svg.WriteAttribute("x2", priority.X);
			svg.WriteAttribute("y2", priority.Y2);
			svg.WriteAttribute("stroke-width", "4");
			if (priority.Stroke is { } stroke)
			{
				svg.WriteAttribute("stroke", stroke);
			}

			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>
	/// The label's group at the top left of its box, with its lines as <c>tspan</c> elements centred in the box, or
	/// starting at its left when <see cref="FlowchartLabelBox.AlignStart"/>, each line's baseline in the middle of its
	/// line box as a browser sets an HTML label's lines. An empty label writes nothing.
	/// </summary>
	private static void WriteLabel(SvgWriter svg, KanbanLabel label, string cls, double fontSize, bool underline = false)
	{
		var box = label.Box;
		if (!box.HasText)
		{
			return;
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", cls);
		svg.WriteAttribute("transform", new SvgTranslate(label.X, label.Y));
		svg.StartElement("text");
		svg.WriteAttribute("text-anchor", box.AlignStart ? "start" : "middle");
		svg.WriteAttribute("font-size", fontSize);
		if (underline)
		{
			svg.WriteAttribute("text-decoration", "underline");
		}

		var baseline = (box.LineHeight / 2) + (fontSize * 0.35);
		for (var i = 0; i < box.Lines.Count; i++)
		{
			var line = box.Lines[i];
			for (var j = 0; j < line.Count; j++)
			{
				var run = line[j];
				svg.StartElement("tspan");
				if (j == 0)
				{
					svg.WriteAttribute("x", box.AlignStart ? 0 : box.Width / 2);
					svg.WriteAttribute("y", (i * box.LineHeight) + baseline);
				}

				if (run.Bold)
				{
					svg.WriteAttribute("font-weight", "bold");
				}

				if (run.Italic)
				{
					svg.WriteAttribute("font-style", "italic");
				}

				svg.WriteText(run.Text);
				svg.EndElement();
			}
		}

		svg.EndElement();
		svg.EndElement();
	}
}
