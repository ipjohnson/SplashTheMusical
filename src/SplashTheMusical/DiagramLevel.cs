namespace SplashTheMusical;

/// <summary>
/// The level a diagram drawn one level at a time shows, as <see cref="Mermaid.Level"/> gives it for a render: the way
/// down to it, its rows with the focus each opens, its switch and its page. A viewer reads it to move the trail on a
/// click, and draws the next level with <see cref="RenderOptions.Focus"/>, <see cref="RenderOptions.LevelPage"/> and
/// <see cref="RenderOptions.LevelFilter"/>.
/// </summary>
/// <param name="SvgId">The SVG's id, which starts the id of each crumb, row, segment of the switch and pager arrow.</param>
/// <param name="Focus">The trail of the level shown, which <see cref="RenderOptions.Focus"/> reads back. Empty at the top level.</param>
/// <param name="Crumbs">The breadcrumbs from the top level to the level shown.</param>
/// <param name="Rows">
/// Every row of the level, in its order, whichever filter and page show it. For a data document drawn as an outline, the
/// rows shown, those open in place and each <c>…</c> row included. The row at index <c>i</c> has the id <c>{SvgId}-row-{i}</c>.
/// </param>
/// <param name="Filters">The filters of the level's switch, empty for a level with none. The filter at index <c>i</c> has the id <c>{SvgId}-filter-{i}</c>.</param>
/// <param name="Filter">The index in <paramref name="Filters"/> of the filter shown, or -1 for a level with no switch.</param>
/// <param name="Page">The page of the filter's rows shown, from 0.</param>
/// <param name="Pages">The number of pages of the filter's rows, 1 or more.</param>
/// <param name="RowsPerPage">The rows a page holds.</param>
/// <param name="Width">The frame's width, the same for every level.</param>
/// <param name="Height">
/// The frame's height, the same for every level. For an outline it is the most the drawing is tall, and
/// <see cref="DiagramOutline.Height"/> is the height drawn.
/// </param>
/// <param name="BarHeight">The height of the bar of breadcrumbs across the top of the frame.</param>
public sealed record DiagramLevel(
	string SvgId,
	string Focus,
	IReadOnlyList<DiagramCrumb> Crumbs,
	IReadOnlyList<DiagramLevelRow> Rows,
	IReadOnlyList<DiagramLevelFilter> Filters,
	int Filter,
	int Page,
	int Pages,
	int RowsPerPage,
	double Width,
	double Height,
	double BarHeight)
{
	/// <summary>
	/// The outline of a data document whose rows open in place, or <c>null</c> for a level drawn alone. Its rows are those
	/// of <see cref="Rows"/>, at the same indexes.
	/// </summary>
	public DiagramOutline? Outline { get; init; }
}

/// <summary>One breadcrumb of a <see cref="DiagramLevel"/>. The crumb at depth <c>d</c> has the id <c>{SvgId}-crumb-{d}</c> when it is drawn.</summary>
/// <param name="Text">The crumb's text.</param>
/// <param name="Focus">The trail of the crumb's level.</param>
/// <param name="Page">
/// The page of the crumb's level, under the filter it shows first, that holds the row the trail went down through, or 0.
/// The last crumb's is the page shown.
/// </param>
public sealed record DiagramCrumb(string Text, string Focus, int Page);

/// <summary>One row of a <see cref="DiagramLevel"/>.</summary>
/// <param name="Name">The row's name.</param>
/// <param name="Focus">
/// The trail of the level the row opens, or <c>null</c> for a row that opens none, as a leaf. A row that refers to a
/// level above on the trail, as a cycle of references does, has that crumb's trail, and a row that refers to the level
/// shown opens none.
/// </param>
public sealed record DiagramLevelRow(string Name, string? Focus);

/// <summary>One filter of a <see cref="DiagramLevel"/>'s switch.</summary>
/// <param name="Name">The filter's name, which <see cref="RenderOptions.LevelFilter"/> takes.</param>
/// <param name="Rows">The indexes in <see cref="DiagramLevel.Rows"/> of the rows the filter shows, in order.</param>
public sealed record DiagramLevelFilter(string Name, IReadOnlyList<int> Rows);
