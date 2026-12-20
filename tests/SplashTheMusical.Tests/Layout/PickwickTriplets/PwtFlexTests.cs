using SplashTheMusical.Layout.PickwickTriplets;

namespace SplashTheMusical.Tests.Layout.PickwickTriplets;

/// <summary>
/// <see cref="PwtLayout"/> on small trees whose places follow from CSS Flexible Box Layout 1 by hand. The numbers are
/// whole, so each check is exact.
/// </summary>
public class PwtFlexTests
{
	[VerifyTest]
	public void AColumnStacksItsItemsAndStretchesThem()
	{
		var first = Sized(null, 30);
		var second = Sized(null, 50);
		var root = Run(new PwtBox { Children = [first, second] }, 200);

		root.BoxHeight.Should().Be(80);
		Place(first).Should().Be((0, 0, 200, 30));
		Place(second).Should().Be((0, 30, 200, 50));
	}

	[VerifyTest]
	public void ARowGivesItsFreeSpaceToTheItemsThatGrow()
	{
		var first = Sized(100, 20);
		var second = new PwtBox { Grow = 1, BasisUnit = PwtUnit.Px };
		var root = Run(new PwtBox { Row = true, Children = [first, second] }, 300);

		Place(first).Should().Be((0, 0, 100, 20));
		Place(second).Should().Be((100, 0, 200, 20));
		root.BoxHeight.Should().Be(20);
	}

	[VerifyTest]
	public void ABasisOfZeroKeepsAnItemsPaddingAndBorder()
	{
		var first = new PwtBox { Grow = 1, BasisUnit = PwtUnit.Px, PaddingLeft = 9, PaddingRight = 9, BorderLeft = 1, BorderRight = 1 };
		var second = new PwtBox { Grow = 1, BasisUnit = PwtUnit.Px };
		Run(new PwtBox { Row = true, Children = [first, second] }, 300);

		(first.BoxWidth, second.X, second.BoxWidth).Should().Be((160, 160, 140));
	}

	[VerifyTest]
	public void ARowShrinksItsItemsInProportionToTheirShrinkAndBase()
	{
		var first = Sized(200, 10);
		var second = Sized(200, 10);
		second.Shrink = 3;
		Run(new PwtBox { Row = true, Children = [first, second] }, 200);

		first.BoxWidth.Should().Be(150);
		second.BoxWidth.Should().Be(50);
		second.X.Should().Be(150);
	}

	[VerifyTest]
	public void AnItemDoesNotShrinkBelowItsContentUnlessItClips()
	{
		var text = new PwtBox { Content = 0 };
		var other = Sized(60, 10);
		Run(new PwtBox { Row = true, Children = [text, other] }, 100, new Content(least: 90, most: 300, height: 10));

		text.BoxWidth.Should().Be(90);
		other.BoxWidth.Should().Be(10);

		var clipped = new PwtBox { Content = 0, Clips = true };
		var beside = Sized(60, 10);
		beside.Shrink = 0;
		Run(new PwtBox { Row = true, Children = [clipped, beside] }, 100, new Content(least: 90, most: 300, height: 10));

		clipped.BoxWidth.Should().Be(40);
	}

	[VerifyTest]
	[Row("Start", 0, 20, 40)]
	[Row("Center", 30, 50, 70)]
	[Row("End", 60, 80, 100)]
	[Row("SpaceBetween", 0, 50, 100)]
	[Row("SpaceAround", 10, 50, 90)]
	[Row("SpaceEvenly", 15, 50, 85)]
	public void JustifyContentPlacesTheItemsAlongTheLine(string name, double first, double second, double third)
	{
		var justify = Enum.Parse<PwtJustify>(name);
		PwtBox[] items = [Sized(20, 10), Sized(20, 10), Sized(20, 10)];
		Run(new PwtBox { Row = true, Justify = justify, Children = items }, 120);

		(items[0].X, items[1].X, items[2].X).Should().Be((first, second, third));
	}

	[VerifyTest]
	[Row("Start", 0, 40)]
	[Row("Center", 30, 40)]
	[Row("End", 60, 40)]
	[Row("Stretch", 0, 40)]
	public void AlignItemsPlacesAnItemAcrossTheLine(string name, double y, double height)
	{
		var align = Enum.Parse<PwtAlign>(name);
		var item = Sized(50, 40);
		var row = new PwtBox { Row = true, AlignItems = align, Children = [item], HeightUnit = PwtUnit.Px, HeightValue = 100 };
		Run(new PwtBox { Children = [row] }, 200);

		(item.Y, item.BoxHeight).Should().Be((y, height));
	}

	[VerifyTest]
	public void AStretchedItemOfARowIsAsTallAsTheTallest()
	{
		var tall = Sized(50, 60);
		var auto = new PwtBox { WidthUnit = PwtUnit.Px, WidthValue = 50 };
		var top = new PwtBox { WidthUnit = PwtUnit.Px, WidthValue = 50, AlignSelf = PwtAlign.Start };
		Run(new PwtBox { Row = true, Children = [tall, auto, top] }, 200);

		auto.BoxHeight.Should().Be(60);
		top.BoxHeight.Should().Be(0);
	}

	[VerifyTest]
	public void ARowThatWrapsStartsANewLineWhenAnItemDoesNotFit()
	{
		PwtBox[] items = [Sized(60, 20), Sized(60, 30), Sized(30, 10), Sized(60, 20)];
		var root = Run(new PwtBox { Row = true, Wrap = true, RowGap = 5, ColumnGap = 10, Children = items }, 100);

		Place(items[0]).Should().Be((0, 0, 60, 20));
		Place(items[1]).Should().Be((0, 25, 60, 30));
		Place(items[2]).Should().Be((70, 25, 30, 10));
		Place(items[3]).Should().Be((0, 60, 60, 20));
		root.BoxHeight.Should().Be(80);
	}

	[VerifyTest]
	public void PaddingBorderAndMarginsMoveAnItemAndAddToItsContainer()
	{
		var item = Sized(null, 20);
		(item.MarginTop, item.MarginRight, item.MarginBottom, item.MarginLeft) = (5, 5, 5, 5);
		var root = new PwtBox { Children = [item] };
		(root.PaddingTop, root.PaddingRight, root.PaddingBottom, root.PaddingLeft) = (10, 10, 10, 10);
		(root.BorderTop, root.BorderRight, root.BorderBottom, root.BorderLeft) = (2, 2, 2, 2);
		Run(root, 200);

		Place(item).Should().Be((17, 17, 166, 20));
		root.BoxHeight.Should().Be(54);
	}

	[VerifyTest]
	public void AContentIsAsTallAsItsWidthMakesIt()
	{
		var text = new PwtBox { Content = 0 };
		var root = Run(new PwtBox { Children = [text] }, 80, new Content(least: 30, most: 150, height: 20));

		// 150 wide in a box of 80 is two lines.
		Place(text).Should().Be((0, 0, 80, 40));
		root.BoxHeight.Should().Be(40);
	}

	[VerifyTest]
	public void AHiddenItemTakesNoSpaceAndAPercentageIsOfTheContainer()
	{
		var hidden = Sized(null, 30);
		hidden.Hidden = true;
		var half = new PwtBox { WidthUnit = PwtUnit.Percent, WidthValue = 50, HeightUnit = PwtUnit.Px, HeightValue = 10 };
		var root = Run(new PwtBox { Children = [hidden, half] }, 200);

		Place(half).Should().Be((0, 0, 100, 10));
		root.BoxHeight.Should().Be(10);
	}

	[VerifyTest]
	public void AColumnOfAGivenHeightSharesItBetweenTheItemsThatGrow()
	{
		var head = Sized(null, 20);
		var body = new PwtBox { Grow = 1, BasisUnit = PwtUnit.Px };
		var foot = Sized(null, 30);
		var root = new PwtBox { Children = [head, body, foot] };
		PwtLayout.Run(root, 100, 200, true, new Content(0, 0, 0));

		Place(body).Should().Be((0, 20, 100, 150));
		foot.Y.Should().Be(170);
		root.BoxHeight.Should().Be(200);
	}

	[VerifyTest]
	public void AnAbsoluteBoxTakesNoSpaceAndStandsByItsOffsetsInItsContainingBlock()
	{
		var flow = Sized(null, 20);
		var corner = Sized(30, 10);
		(corner.Position, corner.RightUnit, corner.RightValue, corner.BottomUnit, corner.BottomValue) = (PwtPosition.Absolute, PwtUnit.Px, 5, PwtUnit.Px, 7);
		var filling = new PwtBox { Position = PwtPosition.Absolute, TopUnit = PwtUnit.Px, RightUnit = PwtUnit.Px, BottomUnit = PwtUnit.Px, LeftUnit = PwtUnit.Percent, LeftValue = 50 };
		var frame = new PwtBox { Position = PwtPosition.Relative, HeightUnit = PwtUnit.Px, HeightValue = 100, Children = [flow, corner, filling] };
		(frame.BorderTop, frame.BorderRight, frame.BorderBottom, frame.BorderLeft, frame.PaddingLeft) = (2, 2, 2, 2, 10);
		var above = Sized(null, 40);
		var root = Run(new PwtBox { Children = [above, frame] }, 200);

		root.BoxHeight.Should().Be(140);
		Place(flow).Should().Be((12, 2, 186, 20));

		// The offsets are from the frame's padding box, which is 196 by 96 inside its border.
		Place(corner).Should().Be((163, 81, 30, 10));
		Place(filling).Should().Be((100, 2, 98, 96));
	}

	[VerifyTest]
	public void AnAbsoluteBoxWithoutOffsetsStandsWhereItsParentWouldPutItsOnlyItem()
	{
		var item = Sized(20, 10);
		item.Position = PwtPosition.Absolute;
		var parent = new PwtBox { Row = true, Justify = PwtJustify.Center, AlignItems = PwtAlign.End, HeightUnit = PwtUnit.Px, HeightValue = 50, Children = [item] };
		Run(new PwtBox { Children = [parent] }, 100);

		Place(item).Should().Be((40, 40, 20, 10));
	}

	[VerifyTest]
	public void ARelativeBoxKeepsItsPlaceInTheLayoutAndIsShifted()
	{
		var first = Sized(null, 20);
		(first.Position, first.LeftUnit, first.LeftValue, first.BottomUnit, first.BottomValue) = (PwtPosition.Relative, PwtUnit.Px, 15, PwtUnit.Px, 4);
		var second = Sized(null, 20);
		Run(new PwtBox { Children = [first, second] }, 100);

		(first.X, first.Y, first.ShiftX, first.ShiftY).Should().Be((0, 0, 15, -4));
		second.Y.Should().Be(20);
	}

	[VerifyTest]
	public void AnAutoMarginAlongARowTakesTheFreeSpaceBeforeJustifyContent()
	{
		PwtBox[] items = [Sized(50, 10), Sized(50, 10), Sized(50, 10)];
		items[1].MarginLeftAuto = true;
		Run(new PwtBox { Row = true, Justify = PwtJustify.Center, Children = items }, 300);

		(items[0].X, items[1].X, items[2].X).Should().Be((0, 200, 250));

		var centred = Sized(50, 10);
		(centred.MarginLeftAuto, centred.MarginRightAuto) = (true, true);
		Run(new PwtBox { Row = true, Justify = PwtJustify.End, Children = [centred] }, 200);

		centred.X.Should().Be(75);
	}

	[VerifyTest]
	public void AnAutoMarginAcrossAColumnKeepsTheItemFromStretching()
	{
		var item = new PwtBox { Content = 0 };
		(item.MarginLeftAuto, item.MarginRightAuto) = (true, true);
		var start = new PwtBox { Content = 0, MarginRightAuto = true };
		Run(new PwtBox { Children = [item, start] }, 200, new Content(least: 10, most: 60, height: 10));

		(item.X, item.BoxWidth, start.X, start.BoxWidth).Should().Be((70, 60, 0, 60));
	}

	[VerifyTest]
	public void AnAutoMarginDownAColumnPushesTheItemToItsEnd()
	{
		var first = Sized(null, 20);
		var last = Sized(null, 20);
		last.MarginTopAuto = true;
		var column = new PwtBox { HeightUnit = PwtUnit.Px, HeightValue = 100, Children = [first, last] };
		Run(new PwtBox { Children = [column] }, 100);

		last.Y.Should().Be(80);
	}

	[VerifyTest]
	public void AColumnWithInlineLinesPutsEachRunOfInlineItemsInARowThatWraps()
	{
		var before = Sized(null, 10);
		PwtBox[] inline = [Sized(40, 10), Sized(40, 12), Sized(40, 10)];
		foreach (var item in inline)
		{
			item.Inline = true;
		}

		var after = Sized(null, 10);
		var root = Run(new PwtBox { InlineLines = true, Children = [before, .. inline, after] }, 100);

		Place(before).Should().Be((0, 0, 100, 10));
		inline.Select(Place).Should().Equal([(0, 10, 40, 10), (40, 10, 40, 12), (0, 22, 40, 10)]);
		Place(after).Should().Be((0, 32, 100, 10));
		root.BoxHeight.Should().Be(42);
	}

	[VerifyTest]
	public void AnInlineItemIsStretchedOnlyInAColumnWithoutInlineLines()
	{
		var content = new Content(least: 20, most: 30, height: 10);
		var lined = new PwtBox { Content = 0, Inline = true };
		Run(new PwtBox { InlineLines = true, Children = [lined] }, 100, content);
		var item = new PwtBox { Content = 0, Inline = true };
		Run(new PwtBox { Children = [item] }, 100, content);

		(lined.BoxWidth, item.BoxWidth).Should().Be((30, 100));
	}

	[VerifyTest]
	public void ARunOfInlineItemsIsAsWideAsAllOfThemAtTheColumnsWidest()
	{
		PwtBox[] inline = [Sized(40, 10), Sized(30, 10)];
		foreach (var item in inline)
		{
			item.Inline = true;
		}

		var column = new PwtBox { InlineLines = true, Children = [Sized(50, 10), .. inline] };
		var content = new Content(0, 0, 0);

		(PwtIntrinsic.MaxWidth(column, content), PwtIntrinsic.MinWidth(column, content)).Should().Be((70, 50));
	}

	[VerifyTest]
	public void AFieldsetsLegendStandsOnItsTopBorderAndItsContentStartsBelowTheLegend()
	{
		var legend = new PwtBox { Legend = true, Content = 0 };
		var item = Sized(null, 20);
		var fieldset = Framed(2, legend, item);
		var root = Run(new PwtBox { Children = [fieldset] }, 300, new Content(30, 50, 20));

		Place(legend).Should().Be((12, 0, 50, 20));
		fieldset.TopSpace.Should().Be(18);
		Place(item).Should().Be((12, 25, 276, 20));
		Place(fieldset).Should().Be((0, 0, 300, 55));
		root.BoxHeight.Should().Be(55);
	}

	[VerifyTest]
	public void ALegendShorterThanTheBorderIsCentredOnItAndItsTopMarginIsNotUsed()
	{
		var thick = new PwtBox { Legend = true, Content = 0, MarginTop = 6, MarginBottom = 2 };
		var thickItem = Sized(null, 20);
		var spaced = new PwtBox { Legend = true, Content = 0, MarginTop = 6, MarginBottom = 10 };
		var spacedItem = Sized(null, 20);
		var first = Framed(40, thick, thickItem);
		var second = Framed(2, spaced, spacedItem);
		Run(new PwtBox { Children = [first, second] }, 300, new Content(30, 50, 20));

		(thick.Y, first.TopSpace, thickItem.Y).Should().Be((10, 0, 45));
		(spaced.Y, second.TopSpace, spacedItem.Y).Should().Be((0, 28, 35));
	}

	[VerifyTest]
	public void AFieldsetIsAsWideAsItsLegendAndTheLegendWrapsInANarrowOne()
	{
		var legend = new PwtBox { Legend = true, Content = 0 };
		var fieldset = Framed(2, legend, Sized(20, 10));
		var narrowLegend = new PwtBox { Legend = true, Content = 0 };
		var narrow = Framed(2, narrowLegend, Sized(null, 10));
		narrow.WidthUnit = PwtUnit.Px;
		narrow.WidthValue = 40;
		var content = new Content(30, 50, 20);
		Run(new PwtBox { Row = true, AlignItems = PwtAlign.Start, Children = [fieldset, narrow] }, 300, content);

		(PwtIntrinsic.MinWidth(fieldset, content), PwtIntrinsic.MaxWidth(fieldset, content)).Should().Be((54, 74));
		fieldset.BoxWidth.Should().Be(74);
		(narrowLegend.BoxWidth, narrowLegend.BoxHeight).Should().Be((30, 40));
	}

	/// <summary>A fieldset with a border of 2 but at the top, and a padding of 5 at the top, 10 at the sides and 8 at the bottom.</summary>
	private static PwtBox Framed(double top, params PwtBox[] children) => new()
	{
		BorderTop = top,
		BorderRight = 2,
		BorderBottom = 2,
		BorderLeft = 2,
		PaddingTop = 5,
		PaddingRight = 10,
		PaddingBottom = 8,
		PaddingLeft = 10,
		Children = children,
	};

	private static PwtBox Sized(double? width, double height)
	{
		var box = new PwtBox { HeightUnit = PwtUnit.Px, HeightValue = height };
		if (width is { } pixels)
		{
			(box.WidthUnit, box.WidthValue) = (PwtUnit.Px, pixels);
		}

		return box;
	}

	private static PwtBox Run(PwtBox root, double width, IPwtContent? content = null)
	{
		PwtLayout.Run(root, width, 0, false, content ?? new Content(0, 0, 0));
		return root;
	}

	private static (double X, double Y, double Width, double Height) Place(PwtBox box) => (box.X, box.Y, box.BoxWidth, box.BoxHeight);

	/// <summary>A content of one line <paramref name="most"/> wide, which wraps to as many lines of <paramref name="height"/> as its box needs.</summary>
	private sealed class Content(double least, double most, double height) : IPwtContent
	{
		public double MinWidth(int content) => least;

		public double MaxWidth(int content) => most;

		public double Height(int content, double width) => width <= 0 ? height : Math.Ceiling(most / width) * height;
	}
}
