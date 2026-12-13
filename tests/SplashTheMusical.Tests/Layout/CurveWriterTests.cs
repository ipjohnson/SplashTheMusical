using CsCheck;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The curve writers' formatting and names. tests/SplashTheMusical.Conformance/CurveTests.cs compares their paths with
/// d3-shape's and mermaid's.
/// </summary>
public class CurveWriterTests
{
	[VerifyTest]
	public void TheLayoutCopyOfJsNumberFormatsAsTheCores() =>
		Gen.Double.Sample(value =>
			SplashTheMusical.Layout.Paths.JsNumber.ToString(value).Should().Be(SplashTheMusical.JsNumber.ToString(value)));

	[VerifyTest]
	public void D3CurvesRoundToThreeDecimalsWithJavaScriptsRounding() =>
		CurveWriter.ToString(Curve.Linear, [new(0.0005, -0.0005), new(1.0015, 2e21)]).Should().Be("M0.001,0L1.002,2e+21");

	[VerifyTest]
	public void TheRoundedCurveWritesNumbersInFull() =>
		CurveWriter.ToString(Curve.Rounded, [new(0, 0), new(10, 0), new(10, 10.123456789)]).Should().Be("M0,0L5,0Q10,0 10,5L10,10.123456789");

	[VerifyTest]
	public void OnePointClosesAndNoPointsWriteNothing()
	{
		CurveWriter.ToString(Curve.Basis, [new(5, 5)]).Should().Be("M5,5Z");
		(CurveWriter.ToString(Curve.Natural, [])).Any().Should().BeFalse();
	}

	[VerifyTest]
	[Row("monotoneY", "monotoneY")]
	[Row("rounded", "rounded")]
	[Row("Basis", "basis")]
	[Row("curveLinear", "basis")]
	[Row(null, "basis")]
	public void UnknownNamesDrawBasisAsInsertEdgeDoes(string? name, string expected) =>
		CurveNames.Name(CurveNames.Parse(name)).Should().Be(expected);
}
