using SplashTheMusical.Layout.Venn;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The port of @upsetjs/venn.js's layout on the inputs mermaid.js refuses or the corpus lacks. VennLayoutTests in the
/// conformance project holds it to venn.js's results.
/// </summary>
public class VennLayoutTests
{
	private static double Random() => 0.5;

	[VerifyTest]
	public void Mulberry32GivesTheOraclesNumbers()
	{
		var random = new Mulberry32(1);
		random.Next().Should().Be(0.6270739405881613);
		random.Next().Should().Be(0.002735721180215478);
		random.Next().Should().Be(0.5274470399599522);
	}

	[VerifyTest]
	public void KeysEnumerateInJavaScriptsOrder()
	{
		var values = new JsObject<int>();
		foreach (var key in new[] { "b", "10", "a", "2", "02", "b" })
		{
			values[key] = values.Count;
		}

		string.Join(' ', values.Keys).Should().Be("2 10 b a 02");
		values["b"].Should().Be(5);
	}

	[VerifyTest]
	public void InFindsTheKeysOfObjectPrototype()
	{
		var values = new JsObject<bool>();
		values.In("constructor").Should().BeTrue();
		values.In("toString").Should().BeTrue();
		values.HasOwn("constructor").Should().BeFalse();
		values.In("A").Should().BeFalse();
	}

	[VerifyTest]
	public void ANegativeOverlapStopsTheBisection()
	{
		var thrown = Throws<VennException>(() => VennLayout.DistanceFromIntersectArea(1, 1, -1));
		thrown.Message.Should().Be("Initial bisect points must have opposite signs");
	}

	[VerifyTest]
	public void AnOverlapAsLargeAsTheSmallerCircleNestsIt() =>
		VennLayout.DistanceFromIntersectArea(3, 1, Math.PI).Should().Be(2);

	[VerifyTest]
	public void NoAreasCannotBeLaidOut() =>
		Throws<VennException>(() => VennLayout.Layout([], 800, 450, 15, Random));

	[VerifyTest]
	public void TheChartOfNoAreasIsEmpty()
	{
		var solution = VennLayout.Chart([new VennArea(["A"], 0)], 800, 450, 15, Random);
		solution.Circles.Count.Should().Be(0);
		solution.TextCentres.Count.Should().Be(0);
	}

	[VerifyTest]
	public void AnAreaOfAnUnknownSetCannotBeLaidOut() =>
		Throws<VennException>(() => VennLayout.Layout([new VennArea(["A"], 10), new VennArea(["A", "B"], 2)], 800, 450, 15, Random));

	[VerifyTest]
	public void OneSetFillsTheHeight()
	{
		var solution = VennLayout.Layout([new VennArea(["A"], 10)], 800, 450, 15, Random);
		var circle = solution.Circles["A"];
		circle.X.Should().Be(400);
		circle.Y.Should().Be(225);
		circle.Radius.Should().Be(210);
		var text = solution.TextCentres["A"];
		(text.X, text.Y, text.Disjoint).Should().Be((400.0, 225.0, false));
	}

	[VerifyTest]
	public void TheChartLeavesOutASetOfSizeZero()
	{
		VennArea[] areas = [new(["A"], 10), new(["B"], 0), new(["A", "B"], 0)];
		var chart = VennLayout.Chart(areas, 800, 450, 15, Random);
		var layout = VennLayout.Layout(areas, 800, 450, 15, Random);
		string.Join(' ', chart.Circles.Keys).Should().Be("A");
		string.Join(' ', layout.Circles.Keys).Should().Be("A B");
	}

	[VerifyTest]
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
		calls.Should().Be(10 * 8);
	}
}
