using System.Diagnostics;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The host's <see cref="DreadCheck"/>, the limits of <see cref="DreadOptions"/> that scale with the graph, and the
/// bound of <see cref="DreadOptions.MostItems"/>: a callback that throws stops a layout and leaves a scratch that serves
/// the next one, a check that does not throw changes no coordinate, a graph over the bound gets
/// <see cref="DreadTooLargeException"/> before the engine allocates its items, and a dense graph ends inside the render
/// deadline.
/// </summary>
public class DreadLimitsTests
{
	[VerifyTest]
	public void ACallbackThatThrowsStopsALayoutAndTheScratchServesTheNext()
	{
		var input = DreadTimes.Dense(3, 250, 750, 4);
		var used = new DreadScratch();
		var calls = 0;
		var check = new DreadCheck(() =>
		{
			calls++;
			if (calls == 40)
			{
				throw new StoppedException();
			}
		});

		Throws<StoppedException>(() => DreadLayout.Run(input, used, new DreadOptions(), check));

		calls.Should().Be(40);
		var fromUsed = DreadFixtureTests.Hash(DreadLayout.Run(input, used, new DreadOptions()));
		var fromNew = DreadFixtureTests.Hash(DreadLayout.Run(input, new DreadScratch(), new DreadOptions()));
		fromUsed.Should().Be(fromNew);
	}

	[VerifyTest]
	public void ACallbackThatThrowsStopsTheTreePath()
	{
		var input = new DreadInput(5000, 4999, 0, 0, 0);
		for (var v = 0; v < input.NodeCount; v++)
		{
			input.NodeWidth[v] = 60;
			input.NodeHeight[v] = 30;
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			input.EdgeSource[e] = e / 3;
			input.EdgeTarget[e] = e + 1;
		}

		var scratch = new DreadScratch();
		scratch.Forest.Classify(input).Should().Be(DreadForestKind.Rooted);
		var calls = 0;
		var check = new DreadCheck(() =>
		{
			calls++;
			if (calls == 3)
			{
				throw new StoppedException();
			}
		});

		Throws<StoppedException>(() => DreadLayout.Run(input, scratch, new DreadOptions(), check));

		calls.Should().Be(3);
	}

	[VerifyTest]
	[Row("ms-azure-samples-chat-with-your-data-solution-accelerator-3")]
	[Row("docs-flowchart-007")]
	[Row("dense")]
	[Row("tree")]
	public void ACheckThatDoesNotThrowChangesNoCoordinate(string name)
	{
		var input = name switch
		{
			"dense" => DreadTimes.Dense(5, 120, 360, 3),
			"tree" => DreadTreeTests.Graph(DreadDirection.TopToBottom, [(60, 30, 0), (60, 30, 1), (60, 30, 2)], [(0, 1, 0, 0), (0, 2, 0, 0)]),
			_ => Fixture(name),
		};
		var calls = 0;
		var check = new DreadCheck(() => calls++);

		var checkedHash = DreadFixtureTests.Hash(DreadLayout.Run(input, new DreadScratch(), new DreadOptions(), check));
		var plainHash = DreadFixtureTests.Hash(DreadLayout.Run(input, new DreadScratch(), new DreadOptions()));

		checkedHash.Should().Be(plainHash);
		calls.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void ATickCallsTheCallbackOnceEachInterval()
	{
		var calls = 0;
		var check = new DreadCheck(() => calls++);

		for (var i = 0; i < 3 * DreadCheck.Interval - 1; i++)
		{
			check.Tick();
		}

		calls.Should().Be(2);
		check.Now();
		calls.Should().Be(3);
		for (var i = 0; i < DreadCheck.Interval - 1; i++)
		{
			check.Tick();
		}

		calls.Should().Be(3);
		check.Tick();
		calls.Should().Be(4);
	}

	[VerifyTest]
	[AllowNoChecks]
	public void ACheckWithoutACallbackDoesNothing()
	{
		var check = new DreadCheck(null);

		for (var i = 0; i < 2 * DreadCheck.Interval; i++)
		{
			check.Tick();
		}

		check.Now();
	}

	[VerifyTest]
	public void AGraphOverTheItemBoundGetsTheExceptionBeforeItsItemsAreAllocated()
	{
		var input = DreadTimes.Dense(1, 2000, 6000, 0);
		var scratch = new DreadScratch();

		var thrown = Throws<DreadTooLargeException>(() => DreadLayout.Run(input, scratch, new DreadOptions()));

		thrown.What.Should().Be("items");
		thrown.Bound.Should().Be(new DreadOptions().MostItems);
		thrown.Count.Should().BeGreaterThan(thrown.Bound);
		thrown.Message.Should().Be($"The layout would make {thrown.Count} items, over the bound of {thrown.Bound}.");
		scratch.ItemCount.Should().Be(0);
		scratch.ItemKind.Length.Should().Be(0);
		scratch.Chain.Length.Should().Be(0);
	}

	[VerifyTest]
	public void AGraphAtTheItemBoundIsDrawn()
	{
		var input = DreadTimes.Dense(2, 12, 30, 0);
		var scratch = new DreadScratch();
		DreadLayout.Run(input, scratch, new DreadOptions());
		var items = scratch.ItemCount;

		DreadLayout.Run(input, scratch, new DreadOptions { MostItems = items });

		Throws<DreadTooLargeException>(() => DreadLayout.Run(input, new DreadScratch(), new DreadOptions { MostItems = items - 1 })).Count.Should().Be(items);
	}

	[VerifyTest]
	public void TooManySlotsOfBordersGetTheException()
	{
		// A chain of 30 ranks and 30 groups of one node each: 30 nodes and 60 borders, but 900 slots.
		var input = new DreadInput(30, 29, 30, 0, 0);
		for (var v = 0; v < 30; v++)
		{
			input.NodeWidth[v] = 40;
			input.NodeHeight[v] = 20;
			input.NodeGroup[v] = v;
		}

		for (var e = 0; e < 29; e++)
		{
			input.EdgeSource[e] = e;
			input.EdgeTarget[e] = e + 1;
		}

		var thrown = Throws<DreadTooLargeException>(() => DreadLayout.Run(input, new DreadScratch(), new DreadOptions { MostItems = 500 }));

		thrown.What.Should().Be("slots of the groups' borders");
		thrown.Count.Should().Be(900);
	}

	[VerifyTest]
	public void ALimitIsFullUpToTheFullItemsAndFallsAsTheSquareAfter()
	{
		var options = new DreadOptions();

		options.Steps(1).Should().Be(DreadOptions.FullSteps);
		options.Steps(options.FullItems).Should().Be(DreadOptions.FullSteps);
		options.Steps(2 * options.FullItems).Should().Be(DreadOptions.FullSteps / 4);
		options.Trades(10 * options.FullItems).Should().Be(DreadOptions.FullTrades / 100);
		options.Checks(3 * options.FullItems).Should().Be(DreadOptions.FullChecks / 9);
		options.Compares(4 * options.FullItems).Should().Be(DreadOptions.FullCompares / 16);
		options.Tries(5 * options.FullItems).Should().Be(DreadOptions.FullTries / 25);
		options.Work(2 * options.FullItems).Should().Be(DreadOptions.FullWork / 4);
		options.NetChecks(2 * options.FullItems).Should().Be(DreadOptions.FullNetChecks / 4);
	}

	[VerifyTest]
	public void ALimitThatIsSetIsUsedAtAnySize()
	{
		var options = new DreadOptions { StepLimit = 7, TradeLimit = 6, CheckLimit = 5, CompareLimit = 4, TryLimit = 3, WorkLimit = 2, NetCheckLimit = 1 };

		options.Steps(1_000_000).Should().Be(7);
		options.Trades(1_000_000).Should().Be(6);
		options.Checks(1_000_000).Should().Be(5);
		options.Compares(1_000_000).Should().Be(4);
		options.Tries(1_000_000).Should().Be(3);
		options.Work(1_000_000).Should().Be(2);
		options.NetChecks(1_000_000).Should().Be(1);
		new DreadOptions { CrowdedSlideWork = 9 }.Work(options.CrowdedItems + 1).Should().Be(9);
	}

	[VerifyTest]
	public void AScaledLimitStopsTheSearchOfALargeGraph()
	{
		var input = DreadTimes.Dense(1, 120, 360, 0);
		var scratch = new DreadScratch();
		var options = new DreadOptions();

		DreadLayout.Run(input, scratch, options);

		scratch.ItemCount.Should().BeGreaterThan(options.CrowdedItems);
		scratch.Steps.Should().BeGreaterThanOrEqualTo(options.Steps(scratch.ItemCount));
		scratch.Steps.Should().BeLessThan(300_000);
	}

	[VerifyTest]
	public void ANetCheckLimitOfZeroKeepsTheFirstOrderOfTheNets()
	{
		var input = DreadTimes.Dense(4, 40, 120, 0);
		var scratch = new DreadScratch();

		DreadLayout.Run(input, scratch, new DreadOptions { NetCheckLimit = 0 });

		scratch.NetChecks.Should().Be(0);
		DreadLayout.Run(input, scratch, new DreadOptions());
		scratch.NetChecks.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	[Trait("Category", "Deadline")]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Row(2000, 6000)]
	[Row(300, 900)]
	public void ADenseGraphEndsInsideTheRenderDeadline(int nodes, int edges)
	{
		var input = DreadTimes.Dense(1, nodes, edges, 0);
		var deadline = ResourceLimits.Default.RenderDeadline!.Value;
		var watch = Stopwatch.StartNew();

		try
		{
			var result = DreadLayout.Run(input, new DreadScratch(), new DreadOptions());
			result.NodeCount.Should().Be(nodes);
		}
		catch (DreadTooLargeException e)
		{
			e.Count.Should().BeGreaterThan(e.Bound);
		}

		watch.Elapsed.TotalMilliseconds.Should().BeLessThan(deadline.TotalMilliseconds);
	}

	private static DreadInput Fixture(string name)
	{
		var path = Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Fixtures", "DeathRattleDazzle", "graphs.txt");
		foreach (var spec in DreadFixtureTests.Graphs(File.ReadAllText(path)))
		{
			if (spec.StartsWith($"graph {name} |", StringComparison.Ordinal))
			{
				return DreadOrderTests.Parse(spec).Input;
			}
		}

		throw new ArgumentException($"No graph {name} in the fixture.");
	}

	private sealed class StoppedException : Exception
	{
	}
}
