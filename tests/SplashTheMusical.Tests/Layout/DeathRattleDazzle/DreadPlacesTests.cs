using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadPlaces"/> against the reference of Fixtures/DeathRattleDazzle/flat.txt: the place of every item across the flow
/// after mermaid 13's <c>position</c>, for each call that records it.
/// </summary>
public class DreadPlacesTests
{
	[VerifyTest]
	public void EveryCallGivesTheReferencesPlaces()
	{
		var scratch = new DreadScratch();
		var problems = new List<string>();
		var compared = 0;
		foreach (var call in DreadFlatCalls.Read())
		{
			if (call.Places is null)
			{
				continue;
			}

			compared++;
			var options = DreadOrderTests.Options(call);
			var g = DreadOrderTests.Order(call.Given, options, scratch);
			if (g.HasEnds)
			{
				scratch.Ends.Spread(call.Given, g, options.Metrics);
			}

			var places = scratch.Places.Run(g, options);
			for (var i = 0; i < g.N; i++)
			{
				if (places[i] != call.Places[i])
				{
					problems.Add($"{call.Name}: item {i} stands at {places[i]:R}, the reference {call.Places[i]:R}");
					break;
				}
			}
		}

		compared.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{problems.Count} calls differ:\n{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void AParentStandsOverItsMiddleChild()
	{
		// A root with three children. The second child has two children of its own, so the three are not evenly spread.
		var level = new DreadLevel(6, 5);
		for (var i = 0; i < 6; i++)
		{
			level.NodeWidth[i] = 100;
			level.NodeHeight[i] = 40;
		}

		Join(level, 0, 0, 1);
		Join(level, 1, 0, 2);
		Join(level, 2, 0, 3);
		Join(level, 3, 1, 4);
		Join(level, 4, 1, 5);
		var scratch = new DreadScratch();
		var options = new DreadOptions();

		var g = DreadOrderTests.Order(level, options, scratch);
		var places = scratch.Places.Run(g, options);

		places[0].Should().Be(places[2]);
	}

	[VerifyTest]
	public void WithCentringAParentStandsOverTheMiddleOfItsChildren()
	{
		// The root's first child has four children and its second has two, so the root's three children are not evenly spread.
		var level = new DreadLevel(10, 9);
		for (var i = 0; i < 10; i++)
		{
			level.NodeWidth[i] = 100;
			level.NodeHeight[i] = 40;
		}

		Join(level, 0, 0, 1);
		Join(level, 1, 0, 2);
		Join(level, 2, 0, 3);
		Join(level, 3, 1, 4);
		Join(level, 4, 1, 5);
		Join(level, 5, 1, 6);
		Join(level, 6, 1, 7);
		Join(level, 7, 2, 8);
		Join(level, 8, 2, 9);
		var scratch = new DreadScratch();
		var options = new DreadOptions();
		var g = DreadOrderTests.Order(level, options, scratch);
		var places = scratch.Places.Run(g, options);
		var before = places[0];

		scratch.Places.Centre(g, places);

		before.Should().NotBe((places[1] + places[3]) / 2);
		places[0].Should().Be((places[1] + places[3]) / 2);
		places[1].Should().Be((places[4] + places[7]) / 2);
		for (var r = 0; r <= g.MaxRank; r++)
		{
			for (var i = g.LayerStart[r] + 1; i < g.LayerStart[r + 1]; i++)
			{
				(places[g.Order[i]] - places[g.Order[i - 1]]).Should().BeGreaterThanOrEqualTo(150);
			}
		}
	}

	private static void Join(DreadLevel level, int edge, int tail, int head)
	{
		level.EdgeTail[edge] = tail;
		level.EdgeHead[edge] = head;
	}
}
