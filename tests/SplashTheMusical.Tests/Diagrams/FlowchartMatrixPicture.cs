using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A flowchart with <c>%% @view matrix</c> as its SVG gives it: its rows and columns with their names, its cells, and its other texts.</summary>
public sealed class FlowchartMatrixPicture
{
	private readonly SchemeColor _background;
	private readonly List<Box> _bars;

	public FlowchartMatrixPicture(string svg, string background = "#ffffff")
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the matrix: {string.Join(", ", result.Violations)}");
		}

		var root = XDocument.Parse(svg, LoadOptions.PreserveWhitespace).Root!;
		_background = SchemeColor.FromKhroma(background);
		var view = ((string)root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		var matrix = root.Descendants().Single(e => Class(e) == "stm-matrix");
		Texts = [.. root.Descendants().Where(e => IsText(e) && e.Ancestors().All(a => Class(a) != "stm-mark")).Select(e => new Text(e))];
		Marks = [.. root.Descendants().Where(e => Class(e) == "stm-mark").Select(e => ((int)Parse(e.Value), new Box(e.Elements().First(r => r.Name.LocalName == "rect"))))];
		Rows = [.. Texts.Where(t => t.Id is not null && !t.RunsUp && t.Kind is "stm-matrix-name" or "stm-matrix-title").Where(IsRow).OrderBy(t => t.MiddleY)];
		Columns = [.. Texts.Where(t => t.Kind == "stm-matrix-column").OrderBy(t => t.MiddleX)];
		Titles = [.. Texts.Where(t => t.Kind == "stm-matrix-title" && !Rows.Contains(t)).OrderBy(t => t.MiddleY)];
		_bars = [.. matrix.Elements().Where(e => Class(e) == "stm-matrix-bar").Select(e => new Box(e))];
		Cells = [.. matrix.Elements().Where(e => Class(e) == "stm-matrix-cell").Select(CellOf)];

		// The names of the columns name the subgraphs that have a row of their own. Such a name stands on the level of its self cell.
		bool IsRow(Text text) => matrix.Elements().Where(e => Class(e) == "stm-matrix-self").Select(e => new Box(e)).Any(self => Math.Abs(self.MiddleY - text.MiddleY) < 0.1);
	}

	public double Width { get; }

	public double Height { get; }

	/// <summary>The names before the rows, from top to bottom.</summary>
	public List<Text> Rows { get; }

	/// <summary>The names over the columns, from left to right.</summary>
	public List<Text> Columns { get; }

	/// <summary>The titles of the bands whose first row is not their own.</summary>
	public List<Text> Titles { get; }

	public List<Cell> Cells { get; }

	/// <summary>Every text but the numbers of the marks.</summary>
	public List<Text> Texts { get; }

	/// <summary>The numbers of the notes and the labels, each once in the matrix and once under it.</summary>
	public List<(int Number, Box Box)> Marks { get; }

	/// <summary>The lines of the frame's texts, in their order: the title, the legend, the notes and the rest.</summary>
	public List<string> FrameLines => [.. Texts.Where(t => !t.Kind.StartsWith("stm-matrix", StringComparison.Ordinal)).SelectMany(t => t.Lines)];

	public List<string> Order => Rows.ConvertAll(r => r.Id!);

	/// <summary>The cells as <c>row>column</c>, each that closes a cycle with a <c>*</c> and each that is an outline with a <c>-</c>.</summary>
	public List<string> Edges => Cells.ConvertAll(c => $"{c.From}>{c.To}{(c.ClosesCycle ? "*" : "")}{(c.IsOutline ? "-" : "")}{(c.Mark > 0 ? $" {c.Mark}" : "")}");

	/// <summary>The counts at the ends of the rows, or of the columns.</summary>
	public List<int> Counts(bool ofColumns)
	{
		var counts = Texts.Where(t => t.Kind == "stm-matrix-count").ToList();
		return ofColumns
			? [.. Columns.Select(c => (int)Parse(counts.Where(t => Math.Abs(t.MiddleX - c.MiddleX) < 0.1).MaxBy(t => t.MiddleY)!.Lines[0]))]
			: [.. Rows.Select(r => (int)Parse(counts.Where(t => Math.Abs(t.MiddleY - r.MiddleY) < 0.1).MaxBy(t => t.MiddleX)!.Lines[0]))];
	}

	/// <summary>
	/// One line for each text that is cut, covers another text or a cell, or has too little contrast, and for each row, cell and
	/// count that is missing, wrong or on the wrong side.
	/// </summary>
	public List<string> Problems(FlowchartDocument document)
	{
		var problems = new List<string>();
		var bars = _bars.ConvertAll(b => (Box: b, Color: SchemeColor.FromKhroma(b.Fill)));
		for (var i = 0; i < Texts.Count; i++)
		{
			var text = Texts[i];
			if (text.Left < 0 || text.Top < 0 || text.Right > Width + 0.1 || text.Bottom > Height + 0.1)
			{
				problems.Add($"{text} is cut");
			}

			var color = SchemeColor.FromKhroma(text.Color);
			if (SchemeColor.Contrast(color, _background) < 4.5 || bars.Any(b => b.Box.Meets(text) && SchemeColor.Contrast(color, b.Color) < 4.5))
			{
				problems.Add($"{text} in {text.Color} has too little contrast");
			}

			problems.AddRange(Texts.Skip(i + 1).Where(text.Meets).Select(other => $"{text} is over {other}"));
			problems.AddRange(Cells.Where(c => text.Meets(c)).Select(c => $"{text} is over the cell {c.From}>{c.To}"));
		}

		for (var i = 0; i < Marks.Count; i++)
		{
			var (number, box) = Marks[i];
			if (box.Left < 0 || box.Top < 0 || box.Right > Width + 0.1 || box.Bottom > Height + 0.1)
			{
				problems.Add($"mark {number} is cut");
			}

			problems.AddRange(Texts.Where(box.Meets).Select(text => $"mark {number} is over {text}"));
			problems.AddRange(Marks.Skip(i + 1).Where(m => m.Box.Meets(box)).Select(m => $"mark {number} is over mark {m.Number}"));
		}

		if (Marks.GroupBy(m => m.Number).Any(g => g.Count() != 2))
		{
			problems.Add($"the marks are {string.Join(' ', Marks.Select(m => m.Number))}, and each stands in the matrix and under it");
		}

		if (!Order.SequenceEqual(Columns.Select(c => c.Id)))
		{
			problems.Add($"The rows are {string.Join(' ', Order)} and the columns {string.Join(' ', Columns.Select(c => c.Id))}");
		}

		CheckCounts(problems);
		if (!document.Subgraphs.Exists(FlowchartCollapse.Collapsed))
		{
			CheckCells(document, problems);
		}

		CheckSides(problems);
		return problems;
	}

	private void CheckCounts(List<string> problems)
	{
		var (rows, columns) = (Counts(ofColumns: false), Counts(ofColumns: true));
		for (var i = 0; i < Rows.Count; i++)
		{
			var id = Order[i];
			if (rows[i] != Cells.Count(c => c.From == id) || columns[i] != Cells.Count(c => c.To == id))
			{
				problems.Add($"{id} has the counts {rows[i]} and {columns[i]}");
			}
		}
	}

	/// <summary>Holds the rows and the cells to the source: a row for each node, and a cell for each pair of nodes an edge joins.</summary>
	private void CheckCells(FlowchartDocument document, List<string> problems)
	{
		var drawn = document.Edges.Where(e => e.Stroke != FlowchartStroke.Invisible).ToList();
		var subgraphs = document.Subgraphs.Select(s => s.Id).ToHashSet();
		var linked = drawn.SelectMany(e => new[] { e.Start, e.End }).ToHashSet();
		var rows = document.Nodes.Select(n => n.Id).Where(n => !subgraphs.Contains(n))
			.Concat(document.Subgraphs.Where(s => s.Nodes.Count == 0 || linked.Contains(s.Id)).Select(s => s.Id))
			.ToHashSet();
		if (!rows.SetEquals(Order) || rows.Count != Order.Count)
		{
			problems.Add($"The rows are {string.Join(' ', Order)} and not {string.Join(' ', rows)}");
		}

		static bool IsDouble(FlowchartEdge e) => e.Type is FlowchartEdgeType.DoublePoint or FlowchartEdgeType.DoubleCircle or FlowchartEdgeType.DoubleCross;
		var cells = drawn.Select(e => (e.Start, e.End)).Concat(drawn.Where(IsDouble).Select(e => (e.End, e.Start))).ToHashSet();
		if (!cells.SetEquals(Cells.Select(c => (c.From, c.To))) || cells.Count != Cells.Count)
		{
			problems.Add($"The cells are {string.Join(' ', Edges)} and not {string.Join(' ', cells)}");
		}
	}

	/// <summary>A cell is past the diagonal, or it is on a cycle and looks so.</summary>
	private void CheckSides(List<string> problems)
	{
		var next = Cells.ToLookup(c => c.From, c => c.To);
		bool Reaches(string from, string to)
		{
			var seen = new HashSet<string>();
			var open = new Stack<string>([from]);
			while (open.TryPop(out var at))
			{
				if (at == to)
				{
					return true;
				}

				if (seen.Add(at))
				{
					foreach (var id in next[at])
					{
						open.Push(id);
					}
				}
			}

			return false;
		}

		foreach (var cell in Cells)
		{
			var isBack = Order.IndexOf(cell.From) >= Order.IndexOf(cell.To);
			if (isBack && !Reaches(cell.To, cell.From))
			{
				problems.Add($"The cell {cell.From}>{cell.To} is before the diagonal and closes no cycle");
			}

			if (isBack != cell.ClosesCycle)
			{
				problems.Add($"The cell {cell.From}>{cell.To} is {(isBack ? "before" : "past")} the diagonal and is drawn as if it was not");
			}
		}
	}

	private Cell CellOf(XElement element)
	{
		var box = new Box(element);
		var row = Rows.MinBy(r => Math.Abs(r.MiddleY - box.MiddleY))!;
		var column = Columns.MinBy(c => Math.Abs(c.MiddleX - box.MiddleX))!;
		if (Math.Abs(row.MiddleY - box.MiddleY) > 0.1 || Math.Abs(column.MiddleX - box.MiddleX) > 0.1)
		{
			throw new InvalidOperationException($"The cell at {box.MiddleX},{box.MiddleY} is in no row and column");
		}

		var mark = element.ElementsAfterSelf().FirstOrDefault(e => !(e.Name.LocalName == "text" && e.Value.Length == 0));
		return new Cell(element, row.Id!, column.Id!, mark is not null && Class(mark) == "stm-mark" ? (int)Parse(mark.Value) : 0);
	}

	/// <summary>Whether an element is a text that shows. The attribute output writes an empty one before a shape for flutter_svg.</summary>
	private static bool IsText(XElement element) => element.Name.LocalName == "text" && element.Value.Length > 0;

	private static string Class(XElement element) => ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	public class Box
	{
		internal Box(XElement rect)
		{
			(Left, Top) = (Number(rect, "x"), Number(rect, "y"));
			(Right, Bottom) = (Left + Number(rect, "width"), Top + Number(rect, "height"));
			Fill = (string?)rect.Attribute("fill") ?? "";
			Id = (string?)rect.Attribute("data-id");
		}

		private protected Box(string? id) => Id = id;

		public double Left { get; private protected init; }

		public double Top { get; private protected init; }

		public double Right { get; private protected init; }

		public double Bottom { get; private protected init; }

		public double MiddleX => (Left + Right) / 2;

		public double MiddleY => (Top + Bottom) / 2;

		public string Fill { get; } = "";

		public string? Id { get; }

		public bool Meets(Box other) => Left < other.Right && other.Left < Right && Top < other.Bottom && other.Top < Bottom;
	}

	/// <summary>A filled cell, from the node of its row to the node of its column.</summary>
	public sealed class Cell : Box
	{
		internal Cell(XElement element, string from, string to, int mark)
			: base(element)
		{
			(From, To, Mark) = (from, to, mark);
			var classes = ((string)element.Attribute("class")!).Split(' ');
			ClosesCycle = classes.Contains("stm-matrix-cycle");
			IsOutline = classes.Contains("stm-matrix-open");
		}

		public string From { get; }

		public string To { get; }

		public int Mark { get; }

		public bool ClosesCycle { get; }

		/// <summary>Whether the cell is hollow, as one whose edge has no arrowhead is.</summary>
		public bool IsOutline { get; }
	}

	public sealed class Text : Box
	{
		internal Text(XElement element)
			: base((string?)element.Attribute("data-id"))
		{
			Kind = Class(element);
			Color = (string)element.Attribute("fill")!;
			var spans = element.Elements().Where(e => e.Name.LocalName == "tspan" && e.Attribute("y") is not null).ToList();
			var parts = spans.Count > 0 ? spans : [element];
			var weight = element.Attribute("font-weight") is null ? 400 : (int)Number(element, "font-weight");
			var font = new FontSpec((string)element.Attribute("font-family")!, Number(element, "font-size"), weight);
			var metrics = TextMeasurer.Default.Measure("x", font);
			var left = parts.Min(p => Number(p, "x"));
			var right = parts.Max(p => Number(p, "x") + TextMeasurer.Default.Measure(p.Value, font).Width);
			var top = parts.Min(p => Number(p, "y") - metrics.Ascent);
			var bottom = parts.Max(p => Number(p, "y") + metrics.Descent);
			Lines = [.. parts.Select(p => p.Value)];
			if ((string?)element.Attribute("transform") is { } transform)
			{
				var numbers = transform["translate(".Length..transform.IndexOf(')', StringComparison.Ordinal)].Split(',');
				var (x, y) = (Parse(numbers[0]), Parse(numbers[1]));
				RunsUp = true;
				(Left, Right, Top, Bottom) = (x + top, x + bottom, y - right, y - left);
			}
			else
			{
				(Left, Right, Top, Bottom) = (left, right, top, bottom);
			}
		}

		/// <summary>The first class.</summary>
		public string Kind { get; }

		public string Color { get; }

		public bool RunsUp { get; }

		public List<string> Lines { get; }

		public override string ToString() => $"\"{string.Join('|', Lines)}\" at {Left:0.#},{Top:0.#}";
	}
}
