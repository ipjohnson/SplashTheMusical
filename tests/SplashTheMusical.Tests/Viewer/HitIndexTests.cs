using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class HitIndexTests
{
	private static HitIndex Index() =>
		new([
			new HitTarget("group", new ViewerRect(0, 0, 300, 200)),
			new HitTarget("A", new ViewerRect(20, 20, 80, 40)),
			new HitTarget("e1", new ViewerRect(100, 30, 60, 20)),
			new HitTarget("B", new ViewerRect(160, 20, 80, 40)),
			new HitTarget("e1", new ViewerRect(110, 0, 40, 16)),
		]);

	[VerifyTest]
	public void TheTopmostPartUnderAPointGivesItsId()
	{
		var index = Index();

		index.At(50, 40).Should().Be("A");
		index.At(100, 40).Should().Be("e1", "a later part is on top, and an edge belongs to its box");
		index.At(130, 10).Should().Be("e1");
		index.At(150, 150).Should().Be("group");
		index.At(-1, 40).Should().BeNull();
		index.At(300, 200).Should().Be("group");
	}

	[VerifyTest]
	public void TheIdsInABoxComeOnceInDrawingOrder()
	{
		var index = Index();

		VerifyEquivalent(index.Within(new ViewerRect(90, 10, 80, 20)), new List<string> { "group", "A", "e1", "B" });
		VerifyEquivalent(index.Within(new ViewerRect(120, 2, 5, 5)), new List<string> { "group", "e1" });
		index.Within(new ViewerRect(400, 400, 10, 10)).Should().BeEmpty();
	}

	[VerifyTest]
	public void TheBoundsOfAnIdHoldEachOfItsParts()
	{
		var index = Index();

		index.Bounds("e1").Should().Be(new ViewerRect(100, 0, 60, 50));
		index.Bounds("A").Should().Be(new ViewerRect(20, 20, 80, 40));
		index.Bounds("missing").Should().BeNull();
	}

	[VerifyTest]
	public void ZoomToAnElementFitsItsBounds()
	{
		var bounds = NotNull(Index().Bounds("B"));

		var camera = Camera.Fit(bounds, new ViewerSize(800, 600), 20, CameraLimits.Default);

		camera.Scale.Should().Be(8, "the fit of 9.5 is past the greatest scale");
		camera.ToScreen(200, 40).Should().Be(new ViewerPoint(400, 300));
	}

	[VerifyTest]
	public void TheIndexKeepsItsOwnCopyOfTheParts()
	{
		var targets = new List<HitTarget> { new("A", new ViewerRect(0, 0, 10, 10)) };
		var index = new HitIndex(targets);

		targets.Clear();

		index.Targets.Count.Should().Be(1);
		index.At(5, 5).Should().Be("A");
		new HitIndex([]).At(0, 0).Should().BeNull();
	}
}
