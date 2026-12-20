using SplashTheMusical.Layout.PickwickTriplets;

namespace SplashTheMusical.Tests.Layout.PickwickTriplets;

/// <summary>
/// <see cref="PwtTable"/> on small tables whose places follow by hand from the Tables section of docs/mockup.md and
/// Chromium's table layout. The numbers are whole or halves, so each check is exact.
/// </summary>
public class PwtTableTests
{
	[VerifyTest]
	public void AFixedTableTakesItsColumnsFromItsFirstRowAndSharesTheRest()
	{
		var first = Cell(100, 20);
		var second = Cell(null, 30);
		var third = Cell(null, 10);
		var wide = Cell(250, 10);
		var below = Cell(null, 10);
		var table = Table(Tr(first, second, third), Tr(wide, below));
		(table.FixedLayout, table.WidthUnit, table.WidthValue) = (true, PwtUnit.Px, 300);
		Run(new PwtBox { Children = [table] }, 500);

		Place(table).Should().Be((0, 0, 300, 40));
		Place(first).Should().Be((0, 0, 100, 30));
		Place(second).Should().Be((100, 0, 100, 30));
		Place(third).Should().Be((200, 0, 100, 30));
		Place(wide).Should().Be((0, 0, 100, 10));
		Place(below).Should().Be((100, 0, 100, 10));
		Place(table.Children[1]).Should().Be((0, 30, 300, 10));
	}

	[VerifyTest]
	public void ARowGroupHoldsItsRowsAndSharesTheTablesColumns()
	{
		var head = Cell(100, 20);
		var body = Cell(null, 30);
		var bare = Cell(null, 15);
		var foot = Cell(null, 10);
		var empty = Group();
		var thead = Group(Tr(head, Cell(null, 20)));
		var tbody = Group(Tr(body, Cell(null, 30)), Tr(Cell(null, 5), Cell(null, 5)));
		var tfoot = Group(Tr(foot, Cell(null, 10)));
		var table = FixedTable(300, thead, empty, tbody, Tr(bare, Cell(null, 15)), tfoot);
		Run(new PwtBox { Children = [table] }, 500);

		Place(table).Should().Be((0, 0, 300, 80));
		Place(thead).Should().Be((0, 0, 300, 20));
		Place(empty).Should().Be((0, 20, 300, 0));
		Place(tbody).Should().Be((0, 20, 300, 35));
		Place(tbody.Children[1]).Should().Be((0, 30, 300, 5));
		Place(table.Children[3]).Should().Be((0, 55, 300, 15));
		Place(tfoot).Should().Be((0, 70, 300, 10));
		Place(tfoot.Children[0]).Should().Be((0, 0, 300, 10));
		(head.BoxWidth, body.BoxWidth, bare.BoxWidth, foot.BoxWidth).Should().Be((100, 100, 100, 100));
	}

	[VerifyTest]
	public void AFixedTableWithoutAnAutomaticColumnWidensItsColumnsInProportion()
	{
		var narrow = Cell(50, 10);
		var wide = Cell(150, 10);
		var table = FixedTable(400, Tr(narrow, wide));
		Run(new PwtBox { Children = [table] }, 500);

		(narrow.BoxWidth, wide.BoxWidth, wide.X).Should().Be((100, 300, 100));
	}

	[VerifyTest]
	public void AFixedTableIsAsWideAsItsColumnsWhenTheyPassItsWidth()
	{
		var auto = Cell(null, 10);
		var table = FixedTable(300, Tr(Cell(200, 10), Cell(200, 10), auto));
		Run(new PwtBox { Children = [table] }, 500);

		table.BoxWidth.Should().Be(400);
		(auto.X, auto.BoxWidth).Should().Be((400, 0));
	}

	[VerifyTest]
	public void AFixedTableSpreadsASpanningCellsWidthOverItsColumns()
	{
		var span = Cell(100, 10);
		span.ColumnSpan = 2;
		var rest = Cell(null, 10);
		PwtBox[] below = [Cell(null, 10), Cell(null, 10), Cell(null, 10)];
		var table = FixedTable(300, Tr(span, rest), Tr(below));
		Run(new PwtBox { Children = [table] }, 500);

		Place(span).Should().Be((0, 0, 100, 10));
		Place(rest).Should().Be((100, 0, 200, 10));
		(below[0].X, below[1].X, below[2].X, below[2].BoxWidth).Should().Be((0, 50, 100, 200));
	}

	[VerifyTest]
	public void TableLayoutFixedNeedsAWidthOnTheTable()
	{
		var texts = new Texts((80, 80), (0, 20));

		var narrow = Text(0, 50);
		var other = Text(1, null);
		var withWidth = FixedTable(300, Tr(narrow, other));
		Run(new PwtBox { Children = [withWidth] }, 300, texts);

		(narrow.BoxWidth, other.BoxWidth).Should().Be((50, 250));

		// Without a width the table is automatic, so the first column holds its content.
		var held = Text(0, 50);
		var rest = Text(1, null);
		var withoutWidth = Table(Tr(held, rest));
		withoutWidth.FixedLayout = true;
		Run(new PwtBox { Children = [withoutWidth] }, 300, texts);

		(held.BoxWidth, rest.BoxWidth).Should().Be((80, 220));
	}

	[VerifyTest]
	[Row(200, 200, 125, 75, 10)]
	[Row(160, 160, 100, 60, 10)]
	[Row(110, 110, 60, 50, 20)]
	[Row(60, 60, 20, 40, 50)]
	[Row(30, 60, 20, 40, 50)]
	public void AnAutomaticTableSharesItsWidthBetweenItsColumnsLeastAndWidest(double width, double tableWidth, double first, double second, double rowHeight)
	{
		// The first text is 20 at its narrowest and 100 on one line, and the second 40 and 60.
		var texts = new Texts((20, 100), (40, 60));
		var a = Text(0, null);
		var b = Text(1, null);
		var table = Table(Tr(a, b));
		(table.WidthUnit, table.WidthValue) = (PwtUnit.Px, width);
		Run(new PwtBox { Children = [table] }, 300, texts);

		(table.BoxWidth, a.BoxWidth, b.BoxWidth, b.X).Should().Be((tableWidth, first, second, first));
		(a.BoxHeight, b.BoxHeight, table.BoxHeight).Should().Be((rowHeight, rowHeight, rowHeight));
	}

	[VerifyTest]
	[Row(60, 50, 10)]
	[Row(90, 80, 10)]
	[Row(300, 80, 220)]
	public void AColumnWithAWidthGrowsBeforeTheAutomaticOnesAndTheExcessGoesToThem(double width, double first, double second)
	{
		var texts = new Texts((20, 30), (10, 100));
		var sized = Text(0, 80);
		var auto = Text(1, null);
		var table = Table(Tr(sized, auto));
		(table.WidthUnit, table.WidthValue) = (PwtUnit.Px, width);
		Run(new PwtBox { Children = [table] }, 400, texts);

		(sized.BoxWidth, auto.BoxWidth).Should().Be((first, second));
	}

	[VerifyTest]
	public void AnAutomaticTableShrinksToItsContentAndASpanningCellWidensItsColumns()
	{
		var texts = new Texts((10, 20), (10, 60), (0, 160));
		var a = Text(0, null);
		var b = Text(1, null);
		var span = Text(2, null);
		span.ColumnSpan = 2;
		var table = Table(Tr(a, b), Tr(span));
		Run(new PwtBox { AlignItems = PwtAlign.Start, Children = [table] }, 300, texts);

		// The span's 160 is past the columns' widest of 80, so each gets the excess in proportion to its widest.
		table.BoxWidth.Should().Be(160);
		(a.BoxWidth, b.X, b.BoxWidth).Should().Be((40, 40, 120));
		Place(span).Should().Be((0, 0, 160, 10));
		table.Children[1].Y.Should().Be(10);
	}

	[VerifyTest]
	public void ASpanGoesToItsColumnsInProportionToTheirWidestOrAlikeWhenTheyHaveNone()
	{
		var texts = new Texts((10, 10), (0, 100));
		var a = Text(0, null);
		var span = Text(1, null);
		span.ColumnSpan = 2;
		var table = Table(Tr(a), Tr(span));
		Run(new PwtBox { AlignItems = PwtAlign.Start, Children = [table] }, 300, texts);

		// The columns' widest are 10 and 0, so the column of the text takes all of the span's excess of 90.
		table.BoxWidth.Should().Be(100);
		a.BoxWidth.Should().Be(100);
		(span.X, span.BoxWidth).Should().Be((0, 100));

		var empty = Cell(null, 10);
		var spanOverEmpty = Text(1, null);
		spanOverEmpty.ColumnSpan = 2;
		var even = Table(Tr(empty), Tr(spanOverEmpty));
		Run(new PwtBox { AlignItems = PwtAlign.Start, Children = [even] }, 300, texts);

		(even.BoxWidth, empty.BoxWidth).Should().Be((100, 50));
	}

	[VerifyTest]
	public void AColumnOfAPercentageTakesItsShareAndWidensTheTablesWidest()
	{
		var texts = new Texts((10, 20), (10, 50));
		var quarter = Text(0, null);
		(quarter.WidthUnit, quarter.WidthValue) = (PwtUnit.Percent, 25);
		var auto = Text(1, null);
		var table = Table(Tr(quarter, auto));
		(table.WidthUnit, table.WidthValue) = (PwtUnit.Px, 400);
		Run(new PwtBox { Children = [table] }, 500, texts);

		(quarter.BoxWidth, auto.BoxWidth).Should().Be((100, 300));

		// Its widest of 20 as 25% of the table makes the table 80 wide, more than the columns' 70.
		var shrunkQuarter = Text(0, null);
		(shrunkQuarter.WidthUnit, shrunkQuarter.WidthValue) = (PwtUnit.Percent, 25);
		var shrunkAuto = Text(1, null);
		var shrunk = Table(Tr(shrunkQuarter, shrunkAuto));
		Run(new PwtBox { AlignItems = PwtAlign.Start, Children = [shrunk] }, 300, texts);

		(shrunk.BoxWidth, shrunkQuarter.BoxWidth, shrunkAuto.BoxWidth).Should().Be((80, 20, 60));
	}

	[VerifyTest]
	public void VerticalAlignPlacesACellsContentInItsRow()
	{
		var tall = Cell(null, 60);
		var top = Holding(PwtVerticalAlign.Top);
		var middle = Holding(PwtVerticalAlign.Middle);
		var bottom = Holding(PwtVerticalAlign.Bottom);
		var padded = Holding(PwtVerticalAlign.Middle);
		padded.Cell.PaddingTop = 4;
		var table = Table(Tr(tall, top.Cell, middle.Cell, bottom.Cell, padded.Cell));
		var root = Run(new PwtBox { Children = [table] }, 250);

		(top.Cell.BoxHeight, middle.Cell.BoxHeight, bottom.Cell.BoxHeight).Should().Be((60, 60, 60));
		(top.Content.Y, middle.Content.Y, bottom.Content.Y).Should().Be((0, 20, 40));

		// The padded cell's content box is 24 tall, so it moves down 18 from its padding.
		padded.Content.Y.Should().Be(22);

		// A second run of the same tree, as a canvas of a given height has, moves no content twice.
		PwtLayout.Run(root, 250, 100, true, new Texts());
		(top.Content.Y, middle.Content.Y, bottom.Content.Y, padded.Content.Y).Should().Be((0, 20, 40, 22));
	}

	[VerifyTest]
	public void ATableOfAGivenHeightSharesItBetweenItsRowsInsideItsFrame()
	{
		var low = Cell(null, 10);
		var high = Cell(null, 30);
		var table = Table(Tr(low), Tr(high));
		(table.HeightUnit, table.HeightValue) = (PwtUnit.Px, 80);
		(table.PaddingTop, table.PaddingRight, table.PaddingBottom, table.PaddingLeft) = (5, 5, 5, 5);
		(table.BorderTop, table.BorderRight, table.BorderBottom, table.BorderLeft) = (1, 1, 1, 1);
		Run(new PwtBox { Children = [table] }, 200);

		// 80 less the frame of 12 and the rows' 40 leaves 28, a quarter of it to the first row and the rest to the second.
		table.BoxHeight.Should().Be(80);
		Place(table.Children[0]).Should().Be((6, 6, 188, 17));
		Place(table.Children[1]).Should().Be((6, 23, 188, 51));
		Place(high).Should().Be((0, 0, 188, 51));
	}

	[VerifyTest]
	public void HiddenRowsAndCellsTakeNoColumnAndNoHeight()
	{
		var hiddenCell = Cell(null, 50);
		hiddenCell.Hidden = true;
		var first = Cell(null, 10);
		var second = Cell(null, 20);
		var hiddenRow = Tr(Cell(null, 40));
		hiddenRow.Hidden = true;
		var last = Cell(null, 5);
		var table = Table(Tr(hiddenCell, first, second), hiddenRow, Tr(last));
		Run(new PwtBox { Children = [table] }, 100);

		(first.X, second.X, first.BoxWidth).Should().Be((0, 50, 50));
		Place(table.Children[2]).Should().Be((0, 20, 100, 5));
		Place(last).Should().Be((0, 0, 50, 5));
		table.BoxHeight.Should().Be(25);
	}

	[VerifyTest]
	public void ATableInARowIsNoNarrowerThanItsColumnsLeast()
	{
		var texts = new Texts((70, 90));
		var cell = Text(0, null);
		var table = Table(Tr(cell));
		var other = new PwtBox { Grow = 1, BasisUnit = PwtUnit.Px, BasisValue = 100, HeightUnit = PwtUnit.Px, HeightValue = 10 };
		Run(new PwtBox { Row = true, Children = [table, other] }, 120, texts);

		(table.BoxWidth, cell.BoxWidth, other.X).Should().Be((70, 70, 70));
	}

	[VerifyTest]
	public void ACaptionStandsAboveTheTablesBorderAsWideAsTheTable()
	{
		var caption = Text(0, null);
		caption.Caption = true;
		(caption.MarginTop, caption.MarginBottom, caption.MarginLeft, caption.MarginRight) = (5, 5, 7, 7);
		var cell = Cell(null, 10);
		var table = Table(caption, Tr(cell));
		(table.BorderTop, table.BorderRight, table.BorderBottom, table.BorderLeft) = (3, 3, 3, 3);
		(table.PaddingTop, table.PaddingRight, table.PaddingBottom, table.PaddingLeft) = (5, 5, 5, 5);
		Run(new PwtBox { Children = [table] }, 200, new Texts((30, 60)));

		Place(caption).Should().Be((7, 5, 186, 10));
		table.TopSpace.Should().Be(20);
		Place(table.Children[1]).Should().Be((8, 28, 184, 10));
		Place(table).Should().Be((0, 0, 200, 46));
	}

	[VerifyTest]
	public void ATableIsNeverNarrowerThanItsCaptionsLeastWidth()
	{
		var caption = Text(0, null);
		caption.Caption = true;
		var cell = Cell(23, 10);
		var table = Table(caption, Tr(cell));
		var texts = new Texts((45, 100));
		Run(new PwtBox { Row = true, AlignItems = PwtAlign.Start, Children = [table] }, 300, texts);

		(PwtIntrinsic.MinWidth(table, texts), PwtIntrinsic.MaxWidth(table, texts)).Should().Be((45, 45));
		Place(caption).Should().Be((0, 0, 45, 30));
		Place(cell).Should().Be((0, 0, 45, 10));
		table.BoxHeight.Should().Be(40);
	}

	private static PwtBox Table(params PwtBox[] rows) => new() { Table = true, Children = rows };

	private static PwtBox FixedTable(double width, params PwtBox[] rows) =>
		new() { Table = true, FixedLayout = true, WidthUnit = PwtUnit.Px, WidthValue = width, Children = rows };

	private static PwtBox Tr(params PwtBox[] cells) => new() { Children = cells };

	private static PwtBox Group(params PwtBox[] rows) => new() { RowGroup = true, Children = rows };

	/// <summary>An empty cell of a given width, if any, and height.</summary>
	private static PwtBox Cell(double? width, double height)
	{
		var cell = new PwtBox { HeightUnit = PwtUnit.Px, HeightValue = height };
		if (width is { } pixels)
		{
			(cell.WidthUnit, cell.WidthValue) = (PwtUnit.Px, pixels);
		}

		return cell;
	}

	/// <summary>A cell that holds the text <paramref name="index"/> of <see cref="Texts"/>.</summary>
	private static PwtBox Text(int index, double? width)
	{
		var cell = new PwtBox { Content = index };
		if (width is { } pixels)
		{
			(cell.WidthUnit, cell.WidthValue) = (PwtUnit.Px, pixels);
		}

		return cell;
	}

	/// <summary>A cell that holds one box 20 tall.</summary>
	private static (PwtBox Cell, PwtBox Content) Holding(PwtVerticalAlign align)
	{
		var content = new PwtBox { HeightUnit = PwtUnit.Px, HeightValue = 20 };
		return (new PwtBox { VerticalAlign = align, Children = [content] }, content);
	}

	private static PwtBox Run(PwtBox root, double width, IPwtContent? content = null)
	{
		PwtLayout.Run(root, width, 0, false, content ?? new Texts());
		return root;
	}

	private static (double X, double Y, double Width, double Height) Place(PwtBox box) => (box.X, box.Y, box.BoxWidth, box.BoxHeight);

	/// <summary>Texts of a least and a greatest width each, which wrap to as many lines 10 tall as their width needs.</summary>
	private sealed class Texts(params (double Least, double Most)[] texts) : IPwtContent
	{
		public double MinWidth(int content) => texts[content].Least;

		public double MaxWidth(int content) => texts[content].Most;

		public double Height(int content, double width) => width <= 0 ? 10 : Math.Ceiling(texts[content].Most / width) * 10;
	}
}
