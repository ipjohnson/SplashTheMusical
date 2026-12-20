using SplashTheMusical.Layout.PickwickTriplets;

namespace SplashTheMusical.Tests.Layout.PickwickTriplets;

/// <summary>
/// <see cref="PwtGrid"/> on small grids whose places follow from CSS Grid Layout 1 by hand. The numbers are whole, so
/// each check is exact.
/// </summary>
public class PwtGridTests
{
	[VerifyTest]
	public void ItemsFillTheCellsInOrderAndASpanThatDoesNotFitStartsTheNextRow()
	{
		PwtBox[] items = [Sized(null, 20), Sized(null, 30), Sized(null, 10), Sized(null, 10), Sized(null, 10)];
		(items[3].GridColumnSpan, items[4].GridColumnSpan) = (2, 2);
		var grid = Grid(items, Fr(1), Fr(1), Fr(1));
		(grid.RowGap, grid.ColumnGap) = (10, 10);
		Run(grid, 320);

		Place(items[0]).Should().Be((0, 0, 100, 20));
		Place(items[1]).Should().Be((110, 0, 100, 30));
		Place(items[2]).Should().Be((220, 0, 100, 10));
		Place(items[3]).Should().Be((0, 40, 210, 10));
		Place(items[4]).Should().Be((0, 60, 210, 10));
		grid.BoxHeight.Should().Be(70);
	}

	[VerifyTest]
	public void ASpanOfZeroTakesEveryColumn()
	{
		PwtBox[] items = [Sized(null, 10), Sized(null, 10)];
		items[1].GridColumnSpan = 0;
		Run(Grid(items, Px(50), Fr(1)), 200);

		Place(items[1]).Should().Be((0, 10, 200, 10));
	}

	[VerifyTest]
	public void FixedTracksTakeTheirWidthAndTheFrTracksShareTheRest()
	{
		PwtBox[] items = [Sized(null, 10), Sized(null, 10), Sized(null, 10), Sized(null, 10)];
		Run(Grid(items, Px(100), Percent(25), Fr(1), Fr(3)), 400);

		items.Select(item => (item.X, item.BoxWidth)).Should().Equal([(0, 100), (100, 100), (200, 50), (250, 150)]);
	}

	[VerifyTest]
	public void AnFrTrackIsNeverNarrowerThanItsItemsLeastWidth()
	{
		PwtBox[] items = [new PwtBox { Content = 0 }, Sized(null, 10), Sized(null, 10)];
		Run(Grid(items, Fr(1), Fr(1), Fr(1)), 150, new Content(least: 90, most: 300, height: 10));

		items.Select(item => (item.X, item.BoxWidth)).Should().Equal([(0, 90), (90, 30), (120, 30)]);
	}

	[VerifyTest]
	public void AnItemThatSpansFrTracksAddsOnlyItsOwnWidthToThem()
	{
		var wide = Sized(160, 10);
		wide.GridColumnSpan = 2;
		var after = Sized(null, 10);
		Run(Grid([wide, Sized(null, 10), after], Fr(1), Fr(1)), 100);

		(wide.BoxWidth, after.X, after.BoxWidth).Should().Be((160, 80, 80));

		var text = new PwtBox { Content = 0, GridColumnSpan = 2 };
		var second = Sized(null, 10);
		Run(Grid([text, Sized(null, 10), second], Fr(1), Fr(1)), 100, new Content(least: 90, most: 300, height: 10));

		(text.BoxWidth, second.X).Should().Be((100, 50));
	}

	[VerifyTest]
	public void AnItemIsStretchedToItsRowUnlessItIsAlignedOrHasAnAutoMargin()
	{
		var tall = Sized(null, 40);
		var stretched = new PwtBox();
		var centred = new PwtBox { HeightUnit = PwtUnit.Px, HeightValue = 10, AlignSelf = PwtAlign.Center };
		var auto = Sized(20, 10);
		(auto.MarginLeftAuto, auto.MarginRightAuto, auto.MarginTopAuto) = (true, true, true);
		Run(Grid([tall, stretched, centred, auto], Fr(1), Fr(1), Fr(1), Fr(1)), 400);

		Place(stretched).Should().Be((100, 0, 100, 40));
		Place(centred).Should().Be((200, 15, 100, 10));
		Place(auto).Should().Be((340, 30, 20, 10));
	}

	[VerifyTest]
	public void AGridGivenAHeightSharesWhatItsRowsLeave()
	{
		PwtBox[] items = [new PwtBox(), new PwtBox()];
		var grid = Grid(items, Fr(1));
		(grid.HeightUnit, grid.HeightValue) = (PwtUnit.Px, 100);
		Run(new PwtBox { Children = [grid] }, 100);

		(Place(items[0]), Place(items[1])).Should().Be(((0, 0, 100, 50), (0, 50, 100, 50)));
	}

	[VerifyTest]
	public void AGridInARowIsAsWideAsItsFixedTracksAndItsItemsAtTheirWidest()
	{
		var grid = Grid([Sized(null, 10), new PwtBox { Content = 0 }], Px(100), Fr(1));
		grid.ColumnGap = 10;
		Run(new PwtBox { Row = true, Children = [grid] }, 500, new Content(least: 20, most: 50, height: 10));

		grid.BoxWidth.Should().Be(160);
		PwtIntrinsic.MinWidth(grid, new Content(least: 20, most: 50, height: 10)).Should().Be(130);
	}

	private static PwtBox Grid(PwtBox[] items, params (PwtUnit Unit, double Value)[] tracks) => new()
	{
		Grid = true,
		Children = items,
		GridColumnUnits = [.. tracks.Select(t => t.Unit)],
		GridColumnValues = [.. tracks.Select(t => t.Value)],
	};

	private static (PwtUnit, double) Px(double value) => (PwtUnit.Px, value);

	private static (PwtUnit, double) Percent(double value) => (PwtUnit.Percent, value);

	private static (PwtUnit, double) Fr(double value) => (PwtUnit.Fr, value);

	private static PwtBox Sized(double? width, double height)
	{
		var box = new PwtBox { HeightUnit = PwtUnit.Px, HeightValue = height };
		if (width is { } pixels)
		{
			(box.WidthUnit, box.WidthValue) = (PwtUnit.Px, pixels);
		}

		return box;
	}

	private static void Run(PwtBox root, double width, IPwtContent? content = null) =>
		PwtLayout.Run(root, width, 0, false, content ?? new Content(0, 0, 0));

	private static (double X, double Y, double Width, double Height) Place(PwtBox box) => (box.X, box.Y, box.BoxWidth, box.BoxHeight);

	/// <summary>A content of one line <paramref name="most"/> wide, which wraps to as many lines of <paramref name="height"/> as its box needs.</summary>
	private sealed class Content(double least, double most, double height) : IPwtContent
	{
		public double MinWidth(int content) => least;

		public double MaxWidth(int content) => most;

		public double Height(int content, double width) => width <= 0 ? height : Math.Ceiling(most / width) * height;
	}
}
