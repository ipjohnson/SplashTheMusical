namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// One box of the tree PickwickTriplets lays out: the values of the CSS properties that place it, its children, and
/// after <see cref="PwtLayout.Run"/> its place. Every box is a flex container, and it sizes as
/// <c>box-sizing: border-box</c> does.
/// </summary>
/// <remarks>
/// A length is a unit and a value. A margin, a padding, a border and a gap are in pixels. The place is the box's
/// border box, with <see cref="X"/> and <see cref="Y"/> from the border box of its parent. An absolute box's place is
/// from its parent too, whichever box its offsets are of.
/// </remarks>
internal sealed class PwtBox
{
	public PwtBox[] Children { get; set; } = [];

	/// <summary>The index <see cref="IPwtContent"/> measures the box's content by, or -1 for a box that holds only boxes.</summary>
	public int Content { get; set; } = -1;

	/// <summary><c>display: none</c>. The box takes no space and gets no place.</summary>
	public bool Hidden { get; set; }

	/// <summary><c>flex-direction: row</c>. A box is a column without it.</summary>
	public bool Row { get; set; }

	public bool Wrap { get; set; }

	/// <summary>
	/// <c>display: table</c>, which <see cref="PwtTable"/> places. Its shown children that are not absolute are its rows,
	/// and theirs are its cells. A row and a cell are boxes as any other, and a cell is a flex container for what it holds.
	/// </summary>
	public bool Table { get; set; }

	/// <summary>
	/// A child of a table that groups rows, as <c>thead</c>, <c>tbody</c> and <c>tfoot</c> do. Its shown children that
	/// are not absolute are rows of the table, and it is as wide as the table's content box and as tall as its rows.
	/// </summary>
	public bool RowGroup { get; set; }

	/// <summary>
	/// A table's caption, which stands above the table's border as wide as the table's border box, and is not one of
	/// its rows. Its margins count, and the table is never narrower than the caption's min-content width.
	/// </summary>
	public bool Caption { get; set; }

	/// <summary>
	/// A fieldset's legend, which stands on its parent's top border and is not one of its parent's items. It is as wide
	/// as its content up to the width of its parent's content box, at the start of that box. The content starts below
	/// the legend's border box and its bottom margin, or below the border when that is taller, and a legend shorter than
	/// the border is centred on it. Its top margin is not used, as in Chromium.
	/// </summary>
	public bool Legend { get; set; }

	/// <summary>
	/// The height a caption or a legend adds at the top of the box past its top border, which the layout gives. The
	/// box's padding and content start below it.
	/// </summary>
	public double TopSpace { get; internal set; }

	/// <summary><c>table-layout: fixed</c>, which a table follows only when its width is not <c>auto</c>, as Chromium does.</summary>
	public bool FixedLayout { get; set; }

	/// <summary>A cell's <c>colspan</c>: how many columns it spans. A value under 1 is 1.</summary>
	public int ColumnSpan { get; set; } = 1;

	/// <summary>Where a cell's content stands in its row. A browser's own stylesheet gives a cell <c>middle</c>.</summary>
	public PwtVerticalAlign VerticalAlign { get; set; } = PwtVerticalAlign.Middle;

	/// <summary>
	/// <c>display: grid</c>, which <see cref="PwtGrid"/> places. <see cref="GridColumnUnits"/> and
	/// <see cref="GridColumnValues"/> are its column tracks, each a length, a percentage or a number of <c>fr</c>.
	/// </summary>
	public bool Grid { get; set; }

	public PwtUnit[] GridColumnUnits { get; set; } = [];

	public double[] GridColumnValues { get; set; } = [];

	/// <summary>How many columns of its grid an item spans, with 0 for every column, as <c>grid-column: 1 / -1</c>.</summary>
	public int GridColumnSpan { get; set; } = 1;

	/// <summary><c>display: inline-flex</c> or <c>inline-block</c>.</summary>
	public bool Inline { get; set; }

	/// <summary>
	/// A column that puts its inline items in lines, as an HTML block does: each run of inline items beside each other
	/// is a row that wraps, placed at the column's start and not stretched. Without it an inline item is an item as any.
	/// </summary>
	public bool InlineLines { get; set; }

	/// <summary>An anonymous row the engine makes for a run of inline items, which no element has.</summary>
	internal bool Anonymous { get; set; }

	/// <summary><c>overflow: hidden</c>, which lets the box shrink below its content as a flex item.</summary>
	public bool Clips { get; set; }

	public PwtJustify Justify { get; set; }

	public PwtAlign AlignItems { get; set; } = PwtAlign.Stretch;

	public PwtAlign AlignSelf { get; set; }

	public double RowGap { get; set; }

	public double ColumnGap { get; set; }

	public double Grow { get; set; }

	public double Shrink { get; set; } = 1;

	public PwtUnit BasisUnit { get; set; }

	public double BasisValue { get; set; }

	public PwtUnit WidthUnit { get; set; }

	public double WidthValue { get; set; }

	public PwtUnit HeightUnit { get; set; }

	public double HeightValue { get; set; }

	public PwtUnit MinWidthUnit { get; set; }

	public double MinWidthValue { get; set; }

	public PwtUnit MinHeightUnit { get; set; }

	public double MinHeightValue { get; set; }

	public PwtUnit MaxWidthUnit { get; set; }

	public double MaxWidthValue { get; set; }

	public PwtUnit MaxHeightUnit { get; set; }

	public double MaxHeightValue { get; set; }

	public double PaddingTop { get; set; }

	public double PaddingRight { get; set; }

	public double PaddingBottom { get; set; }

	public double PaddingLeft { get; set; }

	public double BorderTop { get; set; }

	public double BorderRight { get; set; }

	public double BorderBottom { get; set; }

	public double BorderLeft { get; set; }

	public double MarginTop { get; set; }

	public double MarginRight { get; set; }

	public double MarginBottom { get; set; }

	public double MarginLeft { get; set; }

	/// <summary>A margin of <c>auto</c>, which takes free space. Its value is 0 until the layout gives it some.</summary>
	public bool MarginTopAuto { get; set; }

	public bool MarginRightAuto { get; set; }

	public bool MarginBottomAuto { get; set; }

	public bool MarginLeftAuto { get; set; }

	public PwtPosition Position { get; set; }

	public PwtUnit TopUnit { get; set; }

	public double TopValue { get; set; }

	public PwtUnit RightUnit { get; set; }

	public double RightValue { get; set; }

	public PwtUnit BottomUnit { get; set; }

	public double BottomValue { get; set; }

	public PwtUnit LeftUnit { get; set; }

	public double LeftValue { get; set; }

	/// <summary>Whether the box is one of its parent's flex items: it is shown, not absolute, and not a caption or a legend.</summary>
	public bool InFlow => !Hidden && Position != PwtPosition.Absolute && !Caption && !Legend;

	/// <summary>Whether the box is its parent's caption or legend: shown and not absolute.</summary>
	public bool Heads => !Hidden && Position != PwtPosition.Absolute && (Caption || Legend);

	public double X { get; set; }

	public double Y { get; set; }

	/// <summary>How far a relative box is drawn from <see cref="X"/> and <see cref="Y"/>, where the layout has it.</summary>
	public double ShiftX { get; set; }

	public double ShiftY { get; set; }

	public double BoxWidth { get; set; }

	public double BoxHeight { get; set; }

	/// <summary>Whether the box has a place, and the width and kind of height it was placed with, which a second call with the same ones reuses.</summary>
	internal bool Placed { get; set; }

	internal double PlacedWidth { get; set; }

	internal bool PlacedDefinite { get; set; }

	internal bool HasMinContent { get; set; }

	internal double MinContent { get; set; }

	internal bool HasMaxContent { get; set; }

	internal double MaxContent { get; set; }

	public double FrameWidth => PaddingLeft + PaddingRight + BorderLeft + BorderRight;

	/// <summary>The padding and border above and below the content, with <see cref="TopSpace"/>.</summary>
	public double FrameHeight => TopSpace + PaddingTop + PaddingBottom + BorderTop + BorderBottom;

	/// <summary>How far under the top of the border box the content box starts.</summary>
	public double ContentTop => TopSpace + BorderTop + PaddingTop;

	/// <summary>The first child that is the box's caption or legend, or <c>null</c>.</summary>
	public PwtBox? Head()
	{
		for (var i = 0; i < Children.Length; i++)
		{
			if (Children[i].Heads)
			{
				return Children[i];
			}
		}

		return null;
	}
}
