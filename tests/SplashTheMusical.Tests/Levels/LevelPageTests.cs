using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.Levels;

public class LevelPageTests
{
	[VerifyTest]
	[Row(16, 8, 0, 0, 2, 0, 8, "1–8 of 16")]
	[Row(16, 8, 1, 1, 2, 8, 8, "9–16 of 16")]
	[Row(17, 8, 2, 2, 3, 16, 1, "17–17 of 17")]
	[Row(5, 8, 0, 0, 1, 0, 5, "1–5 of 5")]
	[Row(16, 8, -3, 0, 2, 0, 8, "1–8 of 16")]
	[Row(16, 8, 9, 1, 2, 8, 8, "9–16 of 16")]
	[Row(0, 8, 0, 0, 1, 0, 0, "0 of 0")]
	[Row(0, 8, 4, 0, 1, 0, 0, "0 of 0")]
	public void PagingSplitsRowsForTheFrame(int total, int rowsPerPage, int index, int page, int pages, int first, int count, string label)
	{
		var result = LevelPage.Of(total, rowsPerPage, index);
		(result.Index, result.Pages, result.First, result.Count, result.Total).Should().Be((page, pages, first, count, total));
		result.Label.Should().Be(label);
	}

	[VerifyTest]
	public void APageKnowsWhetherAnotherLiesEitherSide()
	{
		var first = LevelPage.Of(24, 8, 0);
		var middle = LevelPage.Of(24, 8, 1);
		var last = LevelPage.Of(24, 8, 2);
		first.HasPrevious.Should().BeFalse();
		first.HasNext.Should().BeTrue();
		middle.HasPrevious.Should().BeTrue();
		middle.HasNext.Should().BeTrue();
		last.HasPrevious.Should().BeTrue();
		last.HasNext.Should().BeFalse();
		LevelPage.Of(0, 8, 0).HasNext.Should().BeFalse();
	}

	[VerifyTest]
	[Row(0, 0)]
	[Row(7, 0)]
	[Row(8, 1)]
	[Row(16, 2)]
	public void APageHoldsARow(int row, int page)
	{
		LevelPage.Holding(17, 8, row).Index.Should().Be(page);
	}

	[VerifyTest]
	public void PagingRefusesWhatItCannotSplit()
	{
		Throws<ArgumentOutOfRangeException>(() => LevelPage.Of(16, 0, 0));
		Throws<ArgumentOutOfRangeException>(() => LevelPage.Of(-1, 8, 0));
		Throws<ArgumentOutOfRangeException>(() => LevelPage.Holding(16, 8, 16));
		Throws<ArgumentOutOfRangeException>(() => LevelPage.Holding(16, 8, -1));
	}
}
