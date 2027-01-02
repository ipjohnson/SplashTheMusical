// Upstream: packages/mermaid/src/diagrams/kanban/kanbanRenderer.ts
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/clusters.js
// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/kanbanItem.ts
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// <c>draw</c> in <c>kanbanRenderer.ts</c>: each column of <see cref="KanbanData"/> as <c>kanbanSection</c> draws it,
/// <c>sectionWidth</c> wide and placed side by side, then the cards of each column stacked below the tallest column
/// title as <c>kanbanItem</c> draws them, and each column's rect grown to hold its cards. The viewBox is
/// <c>setupGraphViewbox</c>'s, with the <c>mindmap</c> config's padding that <c>draw</c> reads.
/// </summary>
/// <remarks>
/// <c>getData</c> makes a new object for a card each time a column of its parent's id lists it, and <c>kanbanItem</c>
/// keeps the height it gives a card on that object. A column whose id another column has draws the cards of both, and
/// the second time a card's object is drawn its height starts from the first, so it grows by the half of its ticket's
/// or assignee's height again.
/// </remarks>
internal static class KanbanLayoutStep
{
	public const string DiagramType = "kanban";

	/// <summary><c>draw</c>'s <c>padding</c>.</summary>
	private const double Padding = 10;

	/// <summary><c>maxLabelHeight</c>'s start, the height the cards are placed below when no column title is taller.</summary>
	private const double TitleHeight = 25;

	/// <summary><c>kanbanItem</c>'s <c>labelPaddingX</c> and <c>labelPaddingY</c>.</summary>
	private const double LabelPadding = 10;

	/// <summary>The <c>rx</c> and <c>ry</c> of a card, which <c>getData</c> sets, and of a column, which <c>draw</c> sets.</summary>
	public const double CornerRadius = 5;

	public static KanbanLayout Run(KanbanDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var nodes = KanbanData.From(document).Nodes;
		var measure = new FlowchartMeasure(config, context.SvgId, DiagramType, context.TextMeasurer, checkpoint: context.Checkpoint);
		var width = config.Kanban.SectionWidth is { } sectionWidth && sectionWidth != 0 && !double.IsNaN(sectionWidth) ? sectionWidth : 200;
		var titleTop = config.Flowchart.SubGraphTitleMargin.Top ?? 0;
		var linked = config.Kanban.TicketBaseUrl is { Length: > 0 };

		var titles = new List<(KanbanDataNode Section, double X, FlowchartLabelBox Label)>();
		var maxLabelHeight = TitleHeight;
		foreach (var node in nodes)
		{
			if (!node.IsGroup)
			{
				continue;
			}

			context.Checkpoint.Check();
			var count = titles.Count + 1;
			var x = (width * count) + ((count - 1) * Padding / 2);
			var label = measure.Text(node.Label, FlowchartLabelType.Markdown, width, measure.EdgeHtmlLabels);
			maxLabelHeight = Math.Max(maxLabelHeight, label.Height);
			titles.Add((node, x, label));
		}

		var bounds = new Bounds();
		var sections = new List<KanbanSectionDrawing>(titles.Count);
		var cards = new List<KanbanCardDrawing>();
		var heights = new double[nodes.Count];
		var top = (-width * 3 / 2) + maxLabelHeight;
		for (var i = 0; i < titles.Count; i++)
		{
			var (section, x, label) = titles[i];
			var y = top;
			for (var j = 0; j < nodes.Count; j++)
			{
				if (nodes[j] is not { IsGroup: false } item || item.ParentId != section.Id)
				{
					continue;
				}

				context.Checkpoint.Check();
				var (card, boxTop) = Card(measure, item, section.Id, x, y, width - (1.5 * Padding), linked, ref heights[j]);
				cards.Add(card);
				bounds.AddCard(card, boxTop + card.Y, card.Stack);
				y = card.Y + (card.Stack / 2) + (Padding / 2);
			}

			var rect = (X: x - (width / 2), Y: -width * 3 / 2);
			var height = Math.Max(y - top + (3 * Padding), 50) + (maxLabelHeight - TitleHeight);
			var title = new KanbanLabel(label, x - (label.Width / 2) + label.X, (-width * 3 / 2) + titleTop + label.Y);
			sections.Add(new KanbanSectionDrawing(section.Id, i + 1, rect.X, rect.Y, width, height, title) { Index = section.Index });
			bounds.Add(rect.X, rect.Y, width, height);
			bounds.AddLabel(title, 0, 0);
		}

		var padding = config.Mindmap.Padding ?? config.Kanban.Padding ?? 10;
		var (minX, minY, drawnWidth, drawnHeight) = bounds.Box();
		var svgWidth = drawnWidth + (padding * 2);
		var svgHeight = drawnHeight + (padding * 2);
		var useMaxWidth = config.Mindmap.UseMaxWidth ?? config.Kanban.UseMaxWidth ?? true;
		return new KanbanLayout(svgWidth, useMaxWidth ? null : svgHeight, sections, cards)
		{
			ViewBox = new(minX - padding, minY - padding, svgWidth, svgHeight),
			Look = config.Look ?? "classic",
			FontSize = measure.Font.Size,
			CardsTop = top,
			TitleExtra = maxLabelHeight - TitleHeight,
			Padding = padding,
		};
	}

	/// <summary>The height of a column whose cards stack <paramref name="stack"/> high, each with the gap after it.</summary>
	internal static double ColumnHeight(double stack, double titleExtra) => Math.Max(stack + (3 * Padding), 50) + titleExtra;

	/// <summary>The gap between two cards of a column.</summary>
	internal const double CardGap = Padding / 2;

	/// <summary>
	/// <c>kanbanItem</c>'s card, and the top of its <c>getBBox</c> above the card's centre. <c>draw</c> stacks the cards by
	/// that box: the rect's, and more where a wrapped ticket or assignee reaches past it.
	/// </summary>
	/// <param name="column">The id of the card's column.</param>
	/// <param name="centreX">The centre of the column.</param>
	/// <param name="stackTop">Where the card's box starts in the column.</param>
	/// <param name="width">The card's <c>width</c>, which its labels wrap at less 10.</param>
	/// <param name="linked">Whether <c>kanban.ticketBaseUrl</c> is set, which puts a ticket in a link.</param>
	/// <param name="drawnHeight">The height the card's object kept from an earlier draw, or 0, and then the height it keeps.</param>
	private static (KanbanCardDrawing Card, double Top) Card(FlowchartMeasure measure, KanbanDataNode item, string column, double centreX, double stackTop, double width, bool linked, ref double drawnHeight)
	{
		var labelWidth = width - 10;
		var title = measure.Text(item.Label, FlowchartLabelType.Markdown, labelWidth, measure.NodeHtmlLabels);
		var ticket = measure.Text(item.Ticket ?? "", FlowchartLabelType.Markdown, labelWidth, measure.EdgeHtmlLabels);
		var assigned = measure.Text(item.Assigned ?? "", FlowchartLabelType.Markdown, labelWidth, measure.EdgeHtmlLabels);
		var heightAdjust = Math.Max(ticket.Height, assigned.Height) / 2;
		var totalHeight = Math.Max(title.Height + (LabelPadding * 2), drawnHeight) + heightAdjust;
		drawnHeight = totalHeight;
		var x = -width / 2;
		var y = -totalHeight / 2;
		var lineY = Math.Floor(CornerRadius / 2);
		var titleLabel = Placed(title, Padding - (width / 2), -heightAdjust - (title.Height / 2));
		var ticketLabel = Placed(ticket, Padding - (width / 2), -heightAdjust + (title.Height / 2));
		var assignedLabel = Placed(assigned, Padding + (width / 2) - assigned.Width - (2 * LabelPadding), -heightAdjust + (title.Height / 2));

		var boxTop = y;
		var boxBottom = y + totalHeight;
		foreach (var label in (ReadOnlySpan<KanbanLabel>)[titleLabel, ticketLabel, assignedLabel])
		{
			if (label.Box.HasText)
			{
				boxTop = Math.Min(boxTop, label.Y);
				boxBottom = Math.Max(boxBottom, label.Y + label.Box.Height);
			}
		}

		var boxHeight = boxBottom - boxTop;
		var card = new KanbanCardDrawing(
			item.Id,
			centreX,
			stackTop + (boxHeight / 2),
			width,
			totalHeight,
			titleLabel,
			ticketLabel,
			linked && item.Ticket is { Length: > 0 },
			assignedLabel,
			item.Priority is { Length: > 0 } priority ? new KanbanPriorityLine(x + 2, y + lineY, y + totalHeight - lineY, Stroke(priority)) : null)
		{
			Column = column,
			Stack = boxHeight,
			Index = item.Index,
		};
		return (card, boxTop);
	}

	/// <summary>
	/// A card's label whose group is translated to <paramref name="x"/> and <paramref name="y"/>, at the top left of its
	/// box. An HTML label's lines start at the box's left, because the card's <c>text-align: left !important</c> on the
	/// label's <c>span</c> reaches its <c>p</c>, which a wrapped label shows.
	/// </summary>
	private static KanbanLabel Placed(FlowchartLabelBox box, double x, double y)
	{
		box.AlignStart = box.Html;
		return new(box, x + box.X, y + box.Y);
	}

	/// <summary><c>colorFromPriority</c>: <c>null</c> for <c>Medium</c> and for a priority it does not name.</summary>
	private static string? Stroke(string priority) => priority switch
	{
		"Very High" => "red",
		"High" => "orange",
		"Low" => "blue",
		"Very Low" => "lightblue",
		_ => null,
	};

	/// <summary>The union of the boxes the SVG's <c>getBBox</c> sees.</summary>
	private sealed class Bounds
	{
		private double _minX = double.PositiveInfinity;
		private double _minY = double.PositiveInfinity;
		private double _maxX = double.NegativeInfinity;
		private double _maxY = double.NegativeInfinity;

		public void Add(double x, double y, double width, double height)
		{
			_minX = Math.Min(_minX, x);
			_minY = Math.Min(_minY, y);
			_maxX = Math.Max(_maxX, x + width);
			_maxY = Math.Max(_maxY, y + height);
		}

		public void AddLabel(KanbanLabel label, double x, double y)
		{
			if (label.Box.HasText)
			{
				Add(x + label.X, y + label.Y, label.Box.Width, label.Box.Height);
			}
		}

		public void AddCard(KanbanCardDrawing card, double top, double height)
		{
			Add(card.X - (card.Width / 2), top, card.Width, height);
			AddLabel(card.Title, card.X, card.Y);
			AddLabel(card.Ticket, card.X, card.Y);
			AddLabel(card.Assigned, card.X, card.Y);
		}

		public (double X, double Y, double Width, double Height) Box() =>
			double.IsInfinity(_minX) ? (0, 0, 0, 0) : (_minX, _minY, _maxX - _minX, _maxY - _minY);
	}
}
