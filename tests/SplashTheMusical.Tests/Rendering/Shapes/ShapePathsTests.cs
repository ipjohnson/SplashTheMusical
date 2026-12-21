using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Tests.Rendering.Shapes;

public class ShapePathsTests
{
	[VerifyTest]
	public void ARoundedRectWritesItsFlagsAsIntegers()
	{
		// util.ts createRoundedRectPathD joins the numbers 0, 0 and 1 of each arc as JavaScript writes them.
		ShapePaths.RoundedRect(0, 0, 100, 50, 10).Should().Be(
			"M 10 0 H 90 A 10 10 0 0 1 100 10 V 40 A 10 10 0 0 1 90 50 H 10 A 10 10 0 0 1 0 40 V 10 A 10 10 0 0 1 10 0 Z");
		ShapePaths.RoundedRect(0.5, 1, 20, 10, 2.5).Should().Be(
			"M 3 1 H 18 A 2.5 2.5 0 0 1 20.5 3.5 V 8.5 A 2.5 2.5 0 0 1 18 11 H 3 A 2.5 2.5 0 0 1 0.5 8.5 V 3.5 A 2.5 2.5 0 0 1 3 1 Z");
		ShapePaths.RoundedRect(1, 2, 3, 4, 0).Should().Be(
			"M 1 2 H 4 A 0 0 0 0 1 4 2 V 6 A 0 0 0 0 1 4 6 H 1 A 0 0 0 0 1 1 6 V 2 A 0 0 0 0 1 1 2 Z");
	}
}
