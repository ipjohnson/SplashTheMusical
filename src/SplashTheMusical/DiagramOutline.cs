namespace SplashTheMusical;

/// <summary>
/// What a <see cref="DiagramLevel"/> drawn as an outline shows: its rows with what a click on each does and where each is
/// drawn. A viewer plans a click and its motion from it, and measures nothing in the drawing.
/// </summary>
/// <param name="Rows">The rows shown, from the top down.</param>
/// <param name="OpenRows">
/// The list of open rows the drawing was made with, in its order, which <see cref="RenderOptions.OpenRows"/> reads back to
/// the same drawing. A trail that names a row shown is that row's <see cref="DiagramOutlineRow.Trail"/>, however the list
/// wrote it. A trail that is not shown, or that names no row, stays in it as it was written. For a render given no list,
/// the rows it opened.
/// </param>
/// <param name="Head">The box of the head, the line with the top's title and note.</param>
/// <param name="Height">
/// The height of the drawing and of its view box, at most <see cref="DiagramLevel.Height"/>. The pager, when the top has
/// more than one page, is between the last row and this height.
/// </param>
public sealed record DiagramOutline(
	IReadOnlyList<DiagramOutlineRow> Rows,
	IReadOnlyList<string> OpenRows,
	DiagramBox Head,
	double Height);

/// <summary>One row of a <see cref="DiagramOutline"/>.</summary>
/// <param name="Name">The row's name, and <c>…</c> for a <see cref="DiagramOutlineMark.More"/> row.</param>
/// <param name="Trail">
/// The row's trail from the root, written as <see cref="RenderOptions.Focus"/> and <see cref="RenderOptions.OpenRows"/>
/// write it. It is the same in every drawing that shows the row. A <see cref="DiagramOutlineMark.More"/> row has the trail
/// of the branch it cuts, so the trail and whether the mark is <see cref="DiagramOutlineMark.More"/> name a row together.
/// Only rows of one level that share a key share both.
/// </param>
/// <param name="Indent">The number of rows open in place above the row, from 0 for a row of the top.</param>
/// <param name="Mark">What a click on the row does.</param>
/// <param name="Id">The id of the row's part in the SVG.</param>
/// <param name="Box">
/// The band the row is drawn in: the frame's width and the height of a row. The bands of two rows that follow each other
/// meet. The ground of the row's part lies inside it, at most 1 from each side.
/// </param>
/// <param name="Focus">
/// The focus that a click on the row asks for, or <c>null</c> for a mark that leaves the top as it is:
/// <see cref="DiagramOutlineMark.None"/>, <see cref="DiagramOutlineMark.Open"/> and <see cref="DiagramOutlineMark.Close"/>.
/// The host opens and closes a row with the <paramref name="Trail"/> and its own list of open rows.
/// </param>
public sealed record DiagramOutlineRow(
	string Name,
	string Trail,
	int Indent,
	DiagramOutlineMark Mark,
	string Id,
	DiagramBox Box,
	string? Focus);

/// <summary>What a click on a <see cref="DiagramOutlineRow"/> does.</summary>
public enum DiagramOutlineMark
{
	/// <summary>Nothing. The row has no mark: it is a leaf, or it refers to the top.</summary>
	None,

	/// <summary><c>+</c>: opens the row in place.</summary>
	Open,

	/// <summary><c>–</c>: closes the row, which is open in place.</summary>
	Close,

	/// <summary><c>›</c>: makes the row's level the top.</summary>
	Top,

	/// <summary><c>↑</c>: makes the top the level the row refers to, which is on the row's own way down from the root.</summary>
	Up,

	/// <summary><c>›</c> on a <c>…</c> row: makes the branch the row cuts the top.</summary>
	More,
}

/// <summary>A box in the coordinates of a drawing's view box.</summary>
public sealed record DiagramBox(double X, double Y, double Width, double Height);
