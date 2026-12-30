using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Rough;

namespace SplashTheMusical.Tests.Layout.Rough;

/// <summary><see cref="RoughLightPath"/>: the light drawing's path text, and the roughjs options that draw it.</summary>
public class RoughLightPathTests
{
	private static RoughOpSet Set(RoughOpSetType type, params RoughOp[] ops) => new(type, [.. ops]);

	[VerifyTest]
	public void WritesTwoDecimalsAndARelativeCommandWhereItIsShorter()
	{
		var set = Set(RoughOpSetType.Path, RoughOp.Move(10, 20), RoughOp.BCurveTo(11.004, 21, 12, 22, 13.456, -0.001));

		RoughLightPath.Format(set, straight: false).Should().Be("M10 20c1 1 2 2 3.46-20");
	}

	[VerifyTest]
	public void WritesAnAbsoluteCommandWhereItIsShorterOrAsShort()
	{
		var set = Set(RoughOpSetType.Path, RoughOp.Move(100, 100), RoughOp.LineTo(1, 1), RoughOp.LineTo(2, 1));

		RoughLightPath.Format(set, straight: false).Should().Be("M100 100L1 1L2 1");
	}

	[VerifyTest]
	public void RoundsHalfAwayFromZero()
	{
		var set = Set(RoughOpSetType.Path, RoughOp.Move(0.125, -0.125));

		RoughLightPath.Format(set, straight: false).Should().Be("M0.13-0.13");
	}

	[VerifyTest]
	public void KeepsTheCurrentPointRoundedSoRelativeCommandsDoNotDrift()
	{
		// Each step is 0.333, and the steps written add up to the third point rounded, 101.
		var set = Set(RoughOpSetType.Path, RoughOp.Move(100, 100), RoughOp.LineTo(100.333, 100), RoughOp.LineTo(100.666, 100), RoughOp.LineTo(100.999, 100));

		RoughLightPath.Format(set, straight: false).Should().Be("M100 100l0.33 0l0.34 0l0.33 0");
	}

	[VerifyTest]
	public void WritesAFillsCurvesAsLinesFromTheNearerEnd()
	{
		var set = Set(
			RoughOpSetType.FillSketch,
			RoughOp.Move(0, 0),
			RoughOp.BCurveTo(3, 1, 6, -1, 10, 0),
			RoughOp.Move(0, 2),
			RoughOp.BCurveTo(3, 3, 6, 1, 10.5, 2));

		RoughLightPath.Format(set, straight: true).Should().Be("M0 0L10 0m0.5 2L0 2");
	}

	[VerifyTest]
	public void WritesANumberItCannotRoundInFullAndTheNextCommandAbsolute()
	{
		var set = Set(RoughOpSetType.Path, RoughOp.Move(double.NaN, 1), RoughOp.LineTo(1, 1), RoughOp.LineTo(2, 1));

		RoughLightPath.Format(set, straight: false).Should().Be("MNaN 1L1 1L2 1");
	}

	[VerifyTest]
	public void FailsIntoASpanTooShortAndFitsALongerOne()
	{
		var set = Set(RoughOpSetType.Path, RoughOp.Move(100, 200), RoughOp.LineTo(300, 400));

		RoughLightPath.TryFormat(set, false, new char[8], LayoutCheck.None, RoughStrokeBudget.None, out _).Should().BeFalse();
		RoughLightPath.TryFormat(set, false, new char[64], LayoutCheck.None, RoughStrokeBudget.None, out var written).Should().BeTrue();
		written.Should().Be("M100 200L300 400".Length);
	}

	[VerifyTest]
	public void StraightensThePatternFillsButDots()
	{
		var hachure = RoughGenerator.Rectangle(0, 0, 40, 30, Options("hachure"));
		var dots = RoughGenerator.Rectangle(0, 0, 40, 30, new RoughOptions(Options("dots")) { Unseeded = new Random(1).NextDouble });

		RoughLightPath.Straight(hachure, hachure.Sets[0]).Should().BeTrue();
		RoughLightPath.Straight(hachure, hachure.Sets[1]).Should().BeFalse();
		RoughLightPath.Straight(dots, dots.Sets[0]).Should().BeFalse();
	}

	[VerifyTest]
	public void TheLightOptionsDrawEachOutlineSideAndEachFillLineOnce()
	{
		var light = RoughGenerator.Rectangle(0, 0, 40, 30, Options("hachure"));
		var exact = RoughGenerator.Rectangle(0, 0, 40, 30, new RoughOptions(Options("hachure")) { DisableMultiStroke = false, DisableMultiStrokeFill = false, Budget = RoughStrokeBudget.None });
		var fill = RoughSvg.DrawnPath(light, light.Sets[0]);
		var outline = RoughSvg.DrawnPath(light, light.Sets[1]);

		Moves(outline).Should().Be(4);
		Moves(RoughSvg.DrawnPath(exact, exact.Sets[1])).Should().Be(8);
		Moves(fill).Should().Be(Moves(RoughSvg.DrawnPath(exact, exact.Sets[0])) / 2);
		fill.IndexOfAny(['c', 'C']).Should().Be(-1, fill);
	}

	[VerifyTest]
	public void TheSameSeedDrawsTheSamePath()
	{
		var first = RoughGenerator.Rectangle(0, 0, 40, 30, Options("hachure"));
		var second = RoughGenerator.Rectangle(0, 0, 40, 30, Options("hachure"));

		RoughSvg.DrawnPath(second, second.Sets[0]).Should().Be(RoughSvg.DrawnPath(first, first.Sets[0]));
		RoughSvg.DrawnPath(second, second.Sets[1]).Should().Be(RoughSvg.DrawnPath(first, first.Sets[1]));
	}

	private static RoughOptions Options(string fillStyle) => new()
	{
		Seed = 7,
		Roughness = 0.7,
		Fill = "#f00",
		FillStyle = fillStyle,
		HachureGap = 4,
		DisableMultiStroke = true,
		DisableMultiStrokeFill = true,
		Budget = new RoughStrokeBudget(int.MaxValue, null, light: true),
	};

	private static int Moves(string data) => data.Count(c => c is 'M' or 'm');
}
