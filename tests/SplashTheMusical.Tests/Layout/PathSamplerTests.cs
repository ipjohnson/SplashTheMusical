using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout;

public class PathSamplerTests
{
	[VerifyTest]
	[Row("M0,0L30,40", 50)]
	[Row("M0,0H10V10Z", 34.142135623730951)]
	[Row("m1,1 l3,4 l0,5", 10)]
	[Row("M0,0L10,0M100,100L100,110", 20)]
	[Row("M0,0A5,5 0 0 1 10,0", 15.707963267948966)]
	[Row("M0,0C0,0,10,0,10,0", 10)]
	[Row("M0,0Q5,0 10,0", 10)]
	[Row("M0,0", 0)]
	public void TheLengthIsTheDrawnSegments(string data, double length) =>
		Math.Abs(PathSampler.Read(data)!.TotalLength - length).Should().BeLessThan(1e-3);

	[VerifyTest]
	public void APointIsFoundByLengthAndClampedToTheEnds()
	{
		var path = PathSampler.Read("M0,0L10,0L10,10")!;

		Coordinates(path.PointAtLength(15)).Should().Be((10, 5));
		Coordinates(path.PointAtLength(-1)).Should().Be((0, 0));
		Coordinates(path.PointAtLength(99)).Should().Be((10, 10));
	}

	[VerifyTest]
	public void AMoveIsSkipped()
	{
		var path = PathSampler.Read("M0,0L10,0M100,0L110,0")!;

		Coordinates(path.PointAtLength(15)).Should().Be((105, 0));
	}

	[VerifyTest]
	public void AnArcIsMeasuredAlongItsCurve()
	{
		// A line jump's half circle over (5, 0), bending up.
		var path = PathSampler.Read("M0,0A5,5 0 0 1 10,0")!;
		var top = path.PointAtLength(path.TotalLength / 2)!.Value;

		Math.Abs(top.X - 5).Should().BeLessThan(1e-3, $"{top.X},{top.Y}");
		Math.Abs(top.Y + 5).Should().BeLessThan(1e-3, $"{top.X},{top.Y}");
	}

	[VerifyTest]
	public void ACubicIsMeasuredAlongItsCurve()
	{
		// d3's basis curve through three points, whose arc length is 39.8464 to 4 decimals.
		var path = PathSampler.Read("M0,0L1.667,1.667C3.333,3.333,6.667,16.667,10,16.667C13.333,16.667,16.667,3.333,18.333,1.667L20,0")!;

		Math.Abs(path.TotalLength - 39.8464).Should().BeLessThan(1e-3, $"{path.TotalLength}");
	}

	[VerifyTest]
	[Row("")]
	[Row("L1,1")]
	[Row("M1,x")]
	[Row("M0,0A5,5 0 2 1 10,0")]
	public void DataItDoesNotReadGivesNull(string data)
	{
		var path = PathSampler.Read(data);

		(data.Length == 0 ? path is { TotalLength: 0 } : path is null).Should().BeTrue();
	}

	private static (double X, double Y) Coordinates(PathPoint? point) => (point!.Value.X, point.Value.Y);
}
