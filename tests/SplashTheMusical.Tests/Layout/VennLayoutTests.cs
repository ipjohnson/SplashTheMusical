using SplashTheMusical.Layout.Venn;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The port of @upsetjs/venn.js's layout on the inputs mermaid.js refuses or the corpus lacks. VennLayoutTests in the
/// conformance project holds it to venn.js's results.
/// </summary>
public class VennLayoutTests
{
	private static double Random() => 0.5;

	[Test]
	public void Mulberry32GivesTheOraclesNumbers()
	{
		var random = new Mulberry32(1);
		Verify(() => random.Next() == 0.6270739405881613);
		Verify(() => random.Next() == 0.002735721180215478);
		Verify(() => random.Next() == 0.5274470399599522);
	}

	[Test]
	public void KeysEnumerateInJavaScriptsOrder()
	{
		var values = new JsObject<int>();
		foreach (var key in new[] { "b", "10", "a", "2", "02", "b" })
		{
			values[key] = values.Count;
		}

		Verify(() => string.Join(' ', values.Keys) == "2 10 b a 02");
		Verify(() => values["b"] == 5);
	}

	[Test]
	public void InFindsTheKeysOfObjectPrototype()
	{
		var values = new JsObject<bool>();
		Verify(() => values.In("constructor") && values.In("toString"));
		Verify(() => !values.HasOwn("constructor") && !values.In("A"));
	}

	[Test]
	public void ANegativeOverlapStopsTheBisection()
	{
		var thrown = Throws<VennException>(() => VennLayout.DistanceFromIntersectArea(1, 1, -1));
		Verify(() => thrown.Message == "Initial bisect points must have opposite signs");
	}

	[Test]
	public void AnOverlapAsLargeAsTheSmallerCircleNestsIt() =>
		Verify(() => VennLayout.DistanceFromIntersectArea(3, 1, Math.PI) == 2);

	[Test]
	public void NoAreasCannotBeLaidOut() =>
		Throws<VennException>(() => VennLayout.Layout([], 800, 450, 15, Random));

	[Test]
	public void TheChartOfNoAreasIsEmpty()
	{
		var solution = VennLayout.Chart([new VennArea(["A"], 0)], 800, 450, 15, Random);
		Verify(() => solution.Circles.Count == 0 && solution.TextCentres.Count == 0);
	}

	[Test]
	public void AnAreaOfAnUnknownSetCannotBeLaidOut() =>
		Throws<VennException>(() => VennLayout.Layout([new VennArea(["A"], 10), new VennArea(["A", "B"], 2)], 800, 450, 15, Random));

	[Test]
	public void OneSetFillsTheHeight()
	{
		var solution = VennLayout.Layout([new VennArea(["A"], 10)], 800, 450, 15, Random);
		var circle = solution.Circles["A"];
		Verify(() => circle.X == 400 && circle.Y == 225 && circle.Radius == 210);
		Verify(() => solution.TextCentres["A"] == new VennTextCentre(400, 225, false));
	}

	[Test]
	public void TheChartLeavesOutASetOfSizeZero()
	{
		VennArea[] areas = [new(["A"], 10), new(["B"], 0), new(["A", "B"], 0)];
		var chart = VennLayout.Chart(areas, 800, 450, 15, Random);
		var layout = VennLayout.Layout(areas, 800, 450, 15, Random);
		Verify(() => string.Join(' ', chart.Circles.Keys) == "A");
		Verify(() => string.Join(' ', layout.Circles.Keys) == "A B");
	}

	[Test]
	public void FourSetsDrawTheirStartFromTheRandomSource()
	{
		VennArea[] areas =
		[
			new(["A"], 10), new(["B"], 10), new(["C"], 10), new(["D"], 10),
			new(["A", "B"], 2.5), new(["B", "C"], 2.5), new(["C", "D"], 2.5), new(["A", "D"], 2.5),
		];
		var calls = 0;
		VennLayout.Layout(areas, 800, 450, 15, () =>
		{
			calls++;
			return 0.5;
		});
		Verify(() => calls == 10 * 8);
	}
}
