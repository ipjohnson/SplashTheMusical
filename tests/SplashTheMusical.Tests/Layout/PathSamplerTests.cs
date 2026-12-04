using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout;

public class PathSamplerTests
{
	[Test]
	[Arguments("M0,0L30,40", 50)]
	[Arguments("M0,0H10V10Z", 34.142135623730951)]
	[Arguments("m1,1 l3,4 l0,5", 10)]
	[Arguments("M0,0L10,0M100,100L100,110", 20)]
	[Arguments("M0,0A5,5 0 0 1 10,0", 15.707963267948966)]
	[Arguments("M0,0C0,0,10,0,10,0", 10)]
	[Arguments("M0,0Q5,0 10,0", 10)]
	[Arguments("M0,0", 0)]
	public void TheLengthIsTheDrawnSegments(string data, double length) =>
		Verify(Math.Abs(PathSampler.Read(data)!.TotalLength - length) < 1e-3);

	[Test]
	public void APointIsFoundByLengthAndClampedToTheEnds()
	{
		var path = PathSampler.Read("M0,0L10,0L10,10")!;

		Verify(path.PointAtLength(15) == new PathPoint(10, 5));
		Verify(path.PointAtLength(-1) == new PathPoint(0, 0));
		Verify(path.PointAtLength(99) == new PathPoint(10, 10));
	}

	[Test]
	public void AMoveIsSkipped()
	{
		var path = PathSampler.Read("M0,0L10,0M100,0L110,0")!;

		Verify(path.PointAtLength(15) == new PathPoint(105, 0));
	}

	[Test]
	public void AnArcIsMeasuredAlongItsCurve()
	{
		// A line jump's half circle over (5, 0), bending up.
		var path = PathSampler.Read("M0,0A5,5 0 0 1 10,0")!;
		var top = path.PointAtLength(path.TotalLength / 2)!.Value;

		Verify(Math.Abs(top.X - 5) < 1e-3 && Math.Abs(top.Y + 5) < 1e-3, $"{top}");
	}

	[Test]
	public void ACubicIsMeasuredAlongItsCurve()
	{
		// d3's basis curve through three points, whose arc length is 39.8464 to 4 decimals.
		var path = PathSampler.Read("M0,0L1.667,1.667C3.333,3.333,6.667,16.667,10,16.667C13.333,16.667,16.667,3.333,18.333,1.667L20,0")!;

		Verify(Math.Abs(path.TotalLength - 39.8464) < 1e-3, $"{path.TotalLength}");
	}

	[Test]
	[Arguments("")]
	[Arguments("L1,1")]
	[Arguments("M1,x")]
	[Arguments("M0,0A5,5 0 2 1 10,0")]
	public void DataItDoesNotReadGivesNull(string data)
	{
		var path = PathSampler.Read(data);

		Verify(data.Length == 0 ? path is { TotalLength: 0 } : path is null);
	}
}
