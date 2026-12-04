using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s kanban extractor over <see cref="KanbanData"/>, the port of <c>getData</c>: each column with
/// its id and label, and each card with its column, id, label, assignee, ticket and priority. Text is what the
/// extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML, and a <c>br</c> tag as a space.
/// The labels are the columns' and cards' labels, assignees and tickets the SVG shows.
/// </summary>
internal static class KanbanFacts
{
	public static void Add(List<string> facts, KanbanDocument document, string svg)
	{
		var shown = new List<string>();
		foreach (var node in KanbanData.From(document).Nodes)
		{
			facts.Add(node.IsGroup
				? ConfigLines.Line("column", node.Id, Decode(node.Label))
				: ConfigLines.Line("card", node.ParentId ?? "", node.Id, Decode(node.Label), Decode(node.Assigned), Decode(node.Ticket), Decode(node.Priority)));
			shown.Add(Decode(node.Label));
			shown.Add(Decode(node.Assigned));
			shown.Add(Decode(node.Ticket));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="KanbanLayout"/>: for each node of <c>getData</c>, the first element of the
	/// SVG with its id, a column's rect and title or a card's rect and labels, as a <c>column</c> or a <c>card</c> by
	/// the node. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, KanbanDocument document, KanbanLayout layout)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var node in KanbanData.From(document).Nodes)
		{
			if (Box(layout, node.Id) is not { } box)
			{
				continue;
			}

			var kind = node.IsGroup ? "column" : "card";
			var key = kind + "\t" + node.Id;
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{node.Id} #{n}" : node.Id, box.X, box.Y, box.Width, box.Height));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>The box of the first column, else the first card, with the id.</summary>
	private static (double X, double Y, double Width, double Height)? Box(KanbanLayout layout, string id)
	{
		foreach (var section in layout.Sections)
		{
			if (section.Id == id)
			{
				var box = new Union();
				box.Add(section.X, section.Y, section.Width, section.Height);
				box.Add(section.Label, 0, 0);
				return box.Box;
			}
		}

		foreach (var card in layout.Cards)
		{
			if (card.Id == id)
			{
				var box = new Union();
				box.Add(card.X - (card.Width / 2), card.Y - (card.Height / 2), card.Width, card.Height);
				box.Add(card.Title, card.X, card.Y);
				box.Add(card.Ticket, card.X, card.Y);
				box.Add(card.Assigned, card.X, card.Y);
				return box.Box;
			}
		}

		return null;
	}

	private static string Decode(string? text) => text is null ? "" : FlowchartLabels.HtmlTextOf(text);

	private sealed class Union
	{
		private double _minX = double.PositiveInfinity;
		private double _minY = double.PositiveInfinity;
		private double _maxX = double.NegativeInfinity;
		private double _maxY = double.NegativeInfinity;

		public (double X, double Y, double Width, double Height)? Box =>
			double.IsInfinity(_minX) ? null : (_minX, _minY, _maxX - _minX, _maxY - _minY);

		public void Add(double x, double y, double width, double height)
		{
			if (width == 0 && height == 0)
			{
				return;
			}

			_minX = Math.Min(_minX, x);
			_minY = Math.Min(_minY, y);
			_maxX = Math.Max(_maxX, x + width);
			_maxY = Math.Max(_maxY, y + height);
		}

		public void Add(KanbanLabel label, double x, double y)
		{
			if (label.Box.HasText)
			{
				Add(x + label.X, y + label.Y, label.Box.Width, label.Box.Height);
			}
		}
	}
}
