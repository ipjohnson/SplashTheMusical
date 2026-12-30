using SplashTheMusical.Layout.Rough;

namespace SplashTheMusical.Tests.Layout.Rough;

/// <summary>
/// The fills of the light drawing, which <see cref="RoughOptions.Light"/> asks <see cref="RoughGenerator"/> for: a
/// hachure fill whose lines cover its shape as one filled path, a fill a rule colours by its stroke as one line, and no
/// fill of <c>none</c>.
/// </summary>
public class RoughLightFillTests
{
	private static readonly RoughStrokeBudget LightBudget = new(int.MaxValue, null, light: true);

	/// <summary><c>userNodeOverrides</c>' fill, lines 1.5 wide and 1.5 apart, in the light drawing or the exact one.</summary>
	private static RoughOptions Covering(bool light) => new()
	{
		Seed = 1,
		Roughness = 0.7,
		Fill = "#ffffff",
		FillWeight = 1.5,
		HachureGap = 1.5,
		Budget = light ? LightBudget : RoughStrokeBudget.None,
		DisableMultiStroke = light,
		DisableMultiStrokeFill = light,
	};

	[VerifyTest]
	public void ACoveringHachureFillIsOneFilledPath()
	{
		var rect = RoughGenerator.Rectangle(0, 0, 100, 40, Covering(light: true));
		var polygon = RoughGenerator.Polygon([new(0, 0), new(50, 30), new(0, 60)], Covering(light: true));
		var path = RoughGenerator.Path("M0 0L100 0L100 40L0 40Z", Covering(light: true));

		foreach (var drawable in new[] { rect, polygon, path })
		{
			drawable.Sets.Should().HaveCount(2);
			drawable.Sets[0].Type.Should().Be(RoughOpSetType.FillPath);
			drawable.Sets[0].Ops.Count.Should().BeLessThan(20);
			RoughSvg.Paint(drawable, drawable.Sets[0]).Fill.Should().Be("#ffffff");
		}
	}

	[VerifyTest]
	public void TheExactDrawingKeepsItsHachureLines()
	{
		var rect = RoughGenerator.Rectangle(0, 0, 100, 40, Covering(light: false));

		rect.Sets[0].Type.Should().Be(RoughOpSetType.FillSketch);
		rect.Sets[0].Ops.Count.Should().BeGreaterThan(100);
		rect.Sets[0].Width.Should().Be(0);
	}

	[VerifyTest]
	public void AHachureFillWithLinesFurtherApartThanTheyAreWideStaysLines()
	{
		var rect = RoughGenerator.Rectangle(0, 0, 100, 40, new RoughOptions(Covering(light: true)) { FillWeight = 2, HachureGap = 6 });

		rect.Sets[0].Type.Should().Be(RoughOpSetType.FillSketch);
		rect.Sets[0].Ops.Count.Should().BeGreaterThan(20);
	}

	[VerifyTest]
	[Row(100.0, 40.0, "M0 20l100 0", 40.0)]
	[Row(40.0, 100.0, "M20 0l0 100", 40.0)]
	public void AFillColouredByItsStrokeIsOneLineAsWideAsTheRectangle(double width, double height, string d, double strokeWidth)
	{
		var rect = RoughGenerator.Rectangle(0, 0, width, height, new RoughOptions(Covering(light: true)) { Fill = "none", FillStyle = RoughOptions.StrokedHachure });
		var fill = rect.Sets[0];

		rect.Sets.Should().HaveCount(2);
		fill.Type.Should().Be(RoughOpSetType.FillBand);
		RoughLightPath.Format(fill, RoughLightPath.Straight(rect, fill)).Should().Be(d);
		RoughSvg.Paint(rect, fill).StrokeWidth.Should().Be(strokeWidth);
		RoughSvg.Paint(rect, fill).Fill.Should().Be("none");
	}

	[VerifyTest]
	public void TheExactDrawingIgnoresAFillColouredByItsStroke()
	{
		var plain = RoughGenerator.Rectangle(0, 0, 100, 40, Covering(light: false));
		var stroked = RoughGenerator.Rectangle(0, 0, 100, 40, new RoughOptions(Covering(light: false)) { FillStyle = RoughOptions.StrokedHachure });

		RoughSvg.OpsToPath(stroked.Sets[0]).Should().Be(RoughSvg.OpsToPath(plain.Sets[0]));
		Values(RoughSvg.Paint(stroked, stroked.Sets[0])).Should().Be(Values(RoughSvg.Paint(plain, plain.Sets[0])));

		static (string Stroke, double StrokeWidth, string Fill, string? FillRule, IReadOnlyList<double>? DashArray, double DashOffset) Values(RoughPathPaint paint) =>
			(paint.Stroke, paint.StrokeWidth, paint.Fill, paint.FillRule, paint.DashArray, paint.DashOffset);
	}

	[VerifyTest]
	[Row("none")]
	[Row("transparent")]
	public void AFillOfNoColourIsLeftOut(string fill)
	{
		var light = RoughGenerator.Rectangle(0, 0, 100, 40, new RoughOptions(Covering(light: true)) { Fill = fill });
		var exact = RoughGenerator.Rectangle(0, 0, 100, 40, new RoughOptions(Covering(light: false)) { Fill = fill });

		light.Sets.Should().HaveCount(1);
		light.Sets[0].Type.Should().Be(RoughOpSetType.Path);
		exact.Sets.Should().HaveCount(2);
	}
}
