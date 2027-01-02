using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>A flowchart as a matrix, as <see cref="FlowchartMatrixLayoutStep"/> places it on the canvas.</summary>
internal sealed class FlowchartMatrixDrawing(FrameLayout frame, FlowchartMatrixColors colors, FlowchartMatrixGrid grid)
{
	public FrameLayout Frame { get; } = frame;

	public FlowchartMatrixColors Colors { get; } = colors;

	public FlowchartMatrixGrid Grid { get; } = grid;

	/// <summary>The nodes in their order, each a row and a column.</summary>
	public List<FlowchartMatrixNode> Nodes { get; } = [];

	/// <summary>The bands from top to bottom, one that holds another before it.</summary>
	public List<FlowchartMatrixBand> Bands { get; } = [];

	/// <summary>The cells with an edge, by rows.</summary>
	public List<FlowchartMatrixCell> Cells { get; } = [];

	/// <summary>The numbers after the names and the titles, whose texts are under the picture.</summary>
	public List<FlowchartMatrixMark> Marks { get; } = [];

	/// <summary>The cells of each edge by its id, in the order of the source: two for one with an arrowhead at both ends.</summary>
	public Dictionary<string, List<FlowchartMatrixCell>> CellsOf { get; } = new(StringComparer.Ordinal);

	/// <summary>The edges that mermaid.js's <c>step</c> plays, or <c>null</c>.</summary>
	public EdgeAnimations? Steps { get; init; }

	/// <summary>The right of the counts at the ends of the rows, which a badge stands after.</summary>
	public required double Right { get; init; }

	/// <summary>The words that say what the counts at the end of the rows and the columns are.</summary>
	public List<FlowchartMatrixText> Captions { get; } = [];
}

/// <summary>What the parts of a matrix are drawn in, each colour as <c>#rrggbb</c>.</summary>
internal sealed class FlowchartMatrixColors
{
	public required DiagramTones Tones { get; init; }

	/// <summary>The lines between the cells.</summary>
	public required string Line { get; init; }

	/// <summary>The title row of a band.</summary>
	public required string Band { get; init; }

	/// <summary>The outline of a band's own cells.</summary>
	public required string Block { get; init; }

	/// <summary>The cells of a node with itself.</summary>
	public required string Diagonal { get; init; }

	/// <summary>A cell whose edge points from its row to its column, and the outline of one whose edge has no arrowhead.</summary>
	public required string Edge { get; init; }

	public required string Background { get; init; }

	/// <summary>A cell whose edge closes a cycle.</summary>
	public required TonePaint Cycle { get; init; }

	/// <summary>The outline of a cell whose edge closes a cycle.</summary>
	public required string CycleOutline { get; init; }
}

/// <summary>The lines between the cells.</summary>
internal sealed class FlowchartMatrixGrid(List<double> columns, List<double> rows, ShapeBounds box)
{
	/// <summary>The <c>x</c> of each line from top to bottom.</summary>
	public List<double> Columns { get; } = columns;

	/// <summary>The <c>y</c> of each line from left to right.</summary>
	public List<double> Rows { get; } = rows;

	public ShapeBounds Box { get; } = box;
}

/// <summary>A node, or a subgraph that an edge ends at: its name before its row and over its column, and the counts after them.</summary>
internal sealed class FlowchartMatrixNode(string id, FlowchartMatrixText row, FlowchartMatrixText column, FlowchartMatrixText rowCount, FlowchartMatrixText columnCount, ShapeBounds diagonal)
{
	public string Id { get; } = id;

	public FlowchartMatrixText Row { get; } = row;

	public FlowchartMatrixText Column { get; } = column;

	/// <summary>The number of filled cells in the row.</summary>
	public FlowchartMatrixText RowCount { get; } = rowCount;

	/// <summary>The number of filled cells in the column.</summary>
	public FlowchartMatrixText ColumnCount { get; } = columnCount;

	/// <summary>The cell where its row and its column meet.</summary>
	public ShapeBounds Diagonal { get; } = diagonal;

	/// <summary>The room of the name before the row, from its first letter to the end of the longest name.</summary>
	public required ShapeBounds RowHead { get; init; }

	/// <summary>The room of the name over the column, from its first letter to the end of the longest name.</summary>
	public required ShapeBounds ColumnHead { get; init; }
}

/// <summary>The rows of a subgraph that stand together, under its title.</summary>
internal sealed class FlowchartMatrixBand(string id, FlowchartMatrixText? title, ShapeBounds bar, ShapeBounds block, double guideX)
{
	public string Id { get; } = id;

	/// <summary>The title, or <c>null</c> when the first row is the subgraph's own, whose name is the title.</summary>
	public FlowchartMatrixText? Title { get; } = title;

	/// <summary>The row of the title.</summary>
	public ShapeBounds Bar { get; } = bar;

	/// <summary>The cells where the band's rows meet its own columns.</summary>
	public ShapeBounds Block { get; } = block;

	/// <summary>The <c>x</c> of the line at the left of the band's names, from the title down.</summary>
	public double GuideX { get; } = guideX;
}

/// <summary>A cell with an edge from the node of its row to the node of its column.</summary>
internal sealed class FlowchartMatrixCell(List<string> edges, int from, int to, ShapeBounds box, bool points, bool closesCycle, int mark)
{
	/// <summary>The ids of the edges, at least one.</summary>
	public List<string> Edges { get; } = edges;

	public int From { get; } = from;

	public int To { get; } = to;

	public ShapeBounds Box { get; } = box;

	/// <summary>Whether an edge has an arrowhead at the column's node.</summary>
	public bool Points { get; } = points;

	/// <summary>Whether the cell is on the diagonal or on the side of it that only a cycle reaches.</summary>
	public bool ClosesCycle { get; } = closesCycle;

	/// <summary>The number whose text under the picture is the edge's label and its notes, or 0.</summary>
	public int Mark { get; } = mark;
}

/// <summary>The number of a note about a node or a subgraph, with the box of its mark.</summary>
internal sealed class FlowchartMatrixMark(string owner, string element, int number, ShapeBounds box)
{
	/// <summary>The id of the node or the subgraph.</summary>
	public string Owner { get; } = owner;

	/// <summary>The id an animation plays the mark with, a follower of the node or the subgraph.</summary>
	public string Element { get; } = element;

	public int Number { get; } = number;

	public ShapeBounds Box { get; } = box;
}

internal enum FlowchartMatrixTextKind
{
	/// <summary>The name of a node.</summary>
	Name,

	/// <summary>The title of a subgraph.</summary>
	Title,

	Count,

	/// <summary>What the counts are.</summary>
	Caption,
}

/// <summary>A text of a matrix. Its lines start at the left of its box, or at the bottom when it runs up.</summary>
internal sealed class FlowchartMatrixText(FlowchartMatrixTextKind kind, List<string> lines, ShapeBounds box, string color, bool runsUp = false, bool isBold = false)
{
	public FlowchartMatrixTextKind Kind { get; } = kind;

	public List<string> Lines { get; } = lines;

	public ShapeBounds Box { get; } = box;

	public string Color { get; } = color;

	/// <summary>Whether the text reads from the bottom to the top, as the names of the columns do.</summary>
	public bool RunsUp { get; } = runsUp;

	public bool IsBold { get; } = isBold;
}
