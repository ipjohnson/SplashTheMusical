using System.Globalization;
using System.Text;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The order stage, <see cref="DreadOrder"/>, gives the research code's lists, places, cost and counters, which
/// <see cref="DreadOrderResearch"/> holds, for graphs made by hand and seeded random graphs of
/// <see cref="DreadOrderSpecs"/>. The tests also show what the stage is for: the search removes the crossings an order
/// can avoid, the swap rule removes one no single move does, a band keeps its items together, a crowded graph takes the
/// sweeps, and a search that reaches its limit gives the same order on every run.
/// </summary>
public class DreadOrderTests
{
	/// <summary>
	/// The graphs whose research text <see cref="DreadOrderResearch"/> holds, but for those with a group inside a group,
	/// which the stage lays out as a band of its own where the research code does not.
	/// </summary>
	public static IEnumerable<string> Cases()
	{
		foreach (var name in DreadOrderResearch.Names)
		{
			if (!Nested(Parse(DreadOrderSpecs.Of(name)).Input))
			{
				yield return name;
			}
		}
	}

	/// <summary>Whether a group of <paramref name="input"/> lies inside another.</summary>
	internal static bool Nested(DreadInput input)
	{
		for (var g = 0; g < input.GroupCount; g++)
		{
			if (input.GroupParent[g] >= 0)
			{
				return true;
			}
		}

		return false;
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheStageGivesTheResearchCodesOrder(string name)
	{
		var (input, options) = Parse(DreadOrderSpecs.Of(name));

		var scratch = Lay(input, options, new DreadScratch());

		LineAssert.Equal(Describe(name, scratch).Split('\n'), DreadOrderResearch.Of(name).Split('\n'));
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void AUsedScratchGivesWhatANewOneGives(string name)
	{
		var used = new DreadScratch();
		Lay(Parse(DreadOrderSpecs.Of("random 3 crowded")).Input, new DreadOptions { CrowdedStepLimit = 2000 }, used);
		foreach (var other in new[] { "hand bands", "random 9", "hand swap" })
		{
			var (otherInput, otherOptions) = Parse(DreadOrderSpecs.Of(other));
			Lay(otherInput, otherOptions, used);
		}

		var (input, options) = Parse(DreadOrderSpecs.Of(name));

		var fromUsed = Describe(name, Lay(input, options, used));
		var fromNew = Describe(name, Lay(input, options, new DreadScratch()));

		LineAssert.Equal(fromUsed.Split('\n'), fromNew.Split('\n'));
	}

	[VerifyTest]
	[Row("hand cross")]
	[Row("hand weave")]
	[Row("hand long")]
	[Row("hand bands")]
	public void TheSearchRemovesEveryCrossingAnOrderCanAvoid(string name)
	{
		var (input, options) = Parse(DreadOrderSpecs.Of(name));
		var scratch = new DreadScratch();
		DreadLayersTests.Lay(input, scratch, options);
		DreadBlocks.Run(scratch);
		var before = Crossings(scratch);
		var least = LeastCrossings(scratch, 0);

		Lay(input, options, scratch);

		Crossings(scratch).Should().Be(least);
		before.Should().BeGreaterThan(least);
	}

	[VerifyTest]
	public void TheSwapRuleRemovesACrossingNoSingleMoveDoes()
	{
		var (input, options) = Parse(DreadOrderSpecs.Of("hand swap"));
		options.SwapRule = false;
		var searched = Lay(input, options, new DreadScratch());
		var left = Crossings(searched);
		var bestMove = LeastAfterOneMove(searched);

		options.SwapRule = true;
		var swapped = Lay(input, options, new DreadScratch());

		left.Should().Be(2);
		bestMove.Should().Be(left);
		swapped.Swaps.Should().Be(1);
		Crossings(swapped).Should().Be(1);
	}

	[VerifyTest]
	public void ABandKeepsItsItemsBetweenItsBordersAndItsSide()
	{
		var (input, options) = Parse(DreadOrderSpecs.Of("hand bands"));

		var s = Lay(input, options, new DreadScratch());

		for (var r = 0; r < s.RankCount; r++)
		{
			for (var b = 0; b < s.BandCount; b++)
			{
				var top = s.BorderTop[r * s.BandCount + b];
				if (top < 0)
				{
					continue;
				}

				var bottom = s.BorderBottom[r * s.BandCount + b];
				for (var i = 0; i < s.ItemCount; i++)
				{
					var inside = s.ItemPlace[i] > s.ItemPlace[top] && s.ItemPlace[i] < s.ItemPlace[bottom];
					var own = s.ItemRank[i] == r && s.ItemBand[i] == b && s.ItemKind[i] < DreadItemKind.Top;
					(inside && s.ItemRank[i] == r).Should().Be(own, $"item {i} and band {b} in rank {r}");
				}
			}
		}

		s.BandCount.Should().Be(2);
		DreadCost.Bands(s).Should().Be(0);
		Math.Sign(s.ItemPlace[s.BorderTop[1 * 2 + 0]] - s.ItemPlace[s.BorderTop[1 * 2 + 1]])
			.Should().Be(Math.Sign(s.ItemPlace[s.BorderTop[2 * 2 + 0]] - s.ItemPlace[s.BorderTop[2 * 2 + 1]]));
	}

	[VerifyTest]
	public void ACrowdedGraphTakesTheSweeps()
	{
		var (input, options) = Parse(DreadOrderSpecs.Of("random 4 crowded"));

		var s = Lay(input, options, new DreadScratch());

		s.ItemCount.Should().BeGreaterThan(options.CrowdedItems);
		s.Sweeps.Should().Be(12);
		s.Steps.Should().BeGreaterThanOrEqualTo(options.CrowdedStepLimit);
		s.Steps.Should().BeLessThan(options.StepLimit);
	}

	[VerifyTest]
	public void AGraphThatIsNotCrowdedTakesNoSweep()
	{
		var (input, options) = Parse(DreadOrderSpecs.Of("hand weave"));

		var s = Lay(input, options, new DreadScratch());

		s.Sweeps.Should().Be(0);
	}

	[VerifyTest]
	public void ASearchThatReachesItsLimitGivesTheSameOrderOnEveryRun()
	{
		const string name = "hand weave StepLimit=5";
		var (input, options) = Parse(DreadOrderSpecs.Of(name));
		var (_, unlimited) = Parse(DreadOrderSpecs.Of("hand weave"));
		var full = Lay(input, unlimited, new DreadScratch()).Steps;
		var used = Lay(input, options, new DreadScratch());

		var runs = new List<string>();
		for (var run = 0; run < 3; run++)
		{
			runs.Add(Describe(name, Lay(input, options, new DreadScratch())));
			runs.Add(Describe(name, Lay(input, options, used)));
		}

		used.Steps.Should().BeGreaterThanOrEqualTo(options.StepLimit);
		used.Steps.Should().BeLessThan(full);
		runs.Distinct().Should().HaveCount(1);
		LineAssert.Equal(runs[0].Split('\n'), DreadOrderResearch.Of(name).Split('\n'));
	}

	[VerifyTest]
	[Row("StepLimit")]
	[Row("TradeLimit")]
	[Row("CheckLimit")]
	[Row("CompareLimit")]
	[Row("CrowdedItems")]
	[Row("CrowdedStepLimit")]
	[Row("CrowdedSlideWork")]
	[Row("Reach")]
	public void ANegativeLimitIsRefused(string limit)
	{
		var (input, _) = Parse(DreadOrderSpecs.Of("hand cross"));
		var options = new DreadOptions();
		switch (limit)
		{
			case "StepLimit": options.StepLimit = -2; break;
			case "TradeLimit": options.TradeLimit = -2; break;
			case "CheckLimit": options.CheckLimit = -2; break;
			case "CompareLimit": options.CompareLimit = -2; break;
			case "CrowdedItems": options.CrowdedItems = -1; break;
			case "CrowdedStepLimit": options.CrowdedStepLimit = -2; break;
			case "CrowdedSlideWork": options.CrowdedSlideWork = -2; break;
			default: options.Reach = -1; break;
		}

		var scratch = DreadLayersTests.Lay(input, new DreadScratch());

		Throws<ArgumentException>(() => DreadOrder.Run(input, scratch, options));
	}

	[VerifyTest]
	public void ZeroLimitsLeaveTheStartOrder()
	{
		var (input, _) = Parse(DreadOrderSpecs.Of("hand cross"));
		var options = new DreadOptions { StepLimit = 0, TradeLimit = 0 };

		var s = Lay(input, options, new DreadScratch());

		s.Steps.Should().Be(0);
		s.Trades.Should().Be(0);
		Crossings(s).Should().Be(1);
	}

	[VerifyTest]
	public void AGraphOfNoNodesHasNoList()
	{
		var input = new DreadInput(0, 0, 0, 0, 0);

		var s = Lay(input, new DreadOptions(), new DreadScratch());

		s.ListCount.Should().Be(0);
		s.OrderCost.Should().Be(0);
	}

	/// <summary>
	/// The fewest crossings of any order of the lists from list <paramref name="l"/> on, with the lists before it as
	/// they are, found by trying every permutation. It leaves the lists as it found them.
	/// </summary>
	private static int LeastCrossings(DreadScratch s, int l)
	{
		if (l == s.ListCount)
		{
			DreadBlocks.Flatten(s);
			return Crossings(s);
		}

		var start = s.ListStart[l];
		var count = s.ListStart[l + 1] - start;
		var least = int.MaxValue;
		foreach (var permutation in Permutations(s.Blocks[start..(start + count)]))
		{
			var kept = s.Blocks[start..(start + count)];
			permutation.CopyTo(s.Blocks, start);
			least = Math.Min(least, LeastCrossings(s, l + 1));
			kept.CopyTo(s.Blocks, start);
		}

		DreadBlocks.Flatten(s);
		return least;
	}

	/// <summary>The fewest crossings after one block moves to another place of its list.</summary>
	private static int LeastAfterOneMove(DreadScratch s)
	{
		var least = int.MaxValue;
		for (var l = 0; l < s.ListCount; l++)
		{
			var start = s.ListStart[l];
			var count = s.ListStart[l + 1] - start;
			for (var from = 0; from < count; from++)
			{
				for (var to = 0; to < count; to++)
				{
					DreadBlocks.Move(s.Blocks, start, from, to);
					DreadBlocks.Flatten(s);
					least = Math.Min(least, Crossings(s));
					DreadBlocks.Move(s.Blocks, start, to, from);
				}
			}
		}

		DreadBlocks.Flatten(s);
		return least;
	}

	private static IEnumerable<int[]> Permutations(int[] items)
	{
		if (items.Length <= 1)
		{
			yield return items;
			yield break;
		}

		for (var i = 0; i < items.Length; i++)
		{
			var rest = items.Where((_, k) => k != i).ToArray();
			foreach (var tail in Permutations(rest))
			{
				yield return [items[i], .. tail];
			}
		}
	}

	/// <summary>Builds the input and the options a spec of <see cref="DreadOrderSpecs"/> describes.</summary>
	internal static (DreadInput Input, DreadOptions Options) Parse(string spec)
	{
		var lines = spec.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var head = lines[0].Split(' ');
		var bar = Array.IndexOf(head, "|");
		var groups = 0;
		var nodes = 0;
		var edges = 0;
		foreach (var line in lines)
		{
			groups += line[0] == 'g' && line[1] == ' ' ? 1 : 0;
			nodes += line[0] == 'n' ? 1 : 0;
			edges += line[0] == 'e' ? 1 : 0;
		}

		var input = new DreadInput(nodes, edges, groups, 0, 0)
		{
			Direction = head[bar + 1] switch
			{
				"TB" => DreadDirection.TopToBottom,
				"BT" => DreadDirection.BottomToTop,
				"LR" => DreadDirection.LeftToRight,
				_ => DreadDirection.RightToLeft,
			},
			Compaction = D(head[bar + 2]),
		};
		// The research texts the specs are held to were printed with slides: false and the research code's fixed limits.
		var options = Research();
		options.Slides = false;
		for (var i = bar + 3; i < head.Length; i++)
		{
			var pair = head[i].Split('=');
			var value = long.Parse(pair[1], CultureInfo.InvariantCulture);
			switch (pair[0])
			{
				case "StepLimit": options.StepLimit = value; break;
				case "TradeLimit": options.TradeLimit = value; break;
				case "CheckLimit": options.CheckLimit = value; break;
				case "CompareLimit": options.CompareLimit = value; break;
				case "CrowdedItems": options.CrowdedItems = (int)value; break;
				case "CrowdedStepLimit": options.CrowdedStepLimit = value; break;
				case "Reach": options.Reach = (int)value; break;
				case "SwapRule": options.SwapRule = value != 0; break;
				default: throw new ArgumentException($"No limit {pair[0]}.");
			}
		}

		int g = 0, v = 0, e = 0;
		foreach (var line in lines[1..])
		{
			var f = line.Split(' ');
			switch (f[0])
			{
				case "g":
					input.GroupParent[g] = int.Parse(f[1], CultureInfo.InvariantCulture);

					// A title of that many characters, as the research code measures one.
					input.GroupTitleWidth[g++] = f.Length > 2 ? int.Parse(f[2], CultureInfo.InvariantCulture) * 13 * 0.56 : 0;
					break;
				case "n":
					input.NodeWidth[v] = D(f[1]);
					input.NodeHeight[v] = D(f[2]);
					input.NodeDeclared[v] = int.Parse(f[3], CultureInfo.InvariantCulture);
					input.NodeGroup[v++] = int.Parse(f[4], CultureInfo.InvariantCulture);
					break;
				default:
					input.EdgeSource[e] = int.Parse(f[1], CultureInfo.InvariantCulture);
					input.EdgeTarget[e] = int.Parse(f[2], CultureInfo.InvariantCulture);
					input.EdgeLine[e] = int.Parse(f[3], CultureInfo.InvariantCulture);
					var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
					input.LabelShown[label] = D(f[4]) > 0;
					input.LabelWidth[label] = D(f[4]);
					input.LabelHeight[label] = D(f[5]);
					e++;
					break;
			}
		}

		DeclareBackEdgesLast(input);
		input.Validate();
		return (input, options);
	}

	/// <summary>
	/// Declares last the edges the research code's cycle stage turns: the back edges of a depth-first walk from the nodes
	/// in declared order, with each node's edges in the order of their index. The other edges make no cycle, and each back
	/// edge's head reaches its tail through the walk's tree, so <see cref="DreadCycles"/> turns those edges and no other,
	/// and the research texts hold the stages after it. The specs have no pair of nodes that share a rank.
	/// </summary>
	internal static void DeclareBackEdgesLast(DreadInput input)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var order = Enumerable.Range(0, n).OrderBy(v => input.NodeDeclared[v] < 0 ? 1e9 + v : input.NodeDeclared[v]).ThenBy(v => v).ToArray();
		var state = new int[n];
		var back = new bool[m];
		void Walk(int v)
		{
			state[v] = 1;
			for (var e = 0; e < m; e++)
			{
				var w = input.EdgeTarget[e];
				if (input.EdgeSource[e] != v || w < 0 || w == v)
				{
					continue;
				}

				if (state[w] == 1)
				{
					back[e] = true;
				}
				else if (state[w] == 0)
				{
					Walk(w);
				}
			}

			state[v] = 2;
		}

		foreach (var v in order)
		{
			if (state[v] == 0)
			{
				Walk(v);
			}
		}

		for (var e = 0; e < m; e++)
		{
			input.EdgeDeclared[e] = back[e] ? m + e : e;
		}
	}

	/// <summary>
	/// Options with the research code's fixed limits at every size, which the texts of ipjohnson/SplashTheMusical#824
	/// were printed with.
	/// </summary>
	internal static DreadOptions Research() => new()
	{
		StepLimit = 2_000_000,
		TradeLimit = DreadOptions.FullTrades,
		CheckLimit = DreadOptions.FullChecks,
		CompareLimit = DreadOptions.FullCompares,
		CrowdedStepLimit = 300_000,
		CrowdedSlideWork = 5_000_000,
		TryLimit = DreadOptions.FullTries,
		WorkLimit = 100_000_000,
		NetCheckLimit = long.MaxValue,
		MostItems = int.MaxValue,
		ClearFrames = false,
	};

	/// <summary>Runs the stages up to the order on <paramref name="scratch"/>.</summary>
	internal static DreadScratch Lay(DreadInput input, DreadOptions options, DreadScratch scratch)
	{
		DreadLayersTests.Lay(input, scratch, options);
		DreadOrder.Run(input, scratch, options);
		return scratch;
	}

	/// <summary>
	/// The order in <paramref name="s"/>, in the text the research code was printed in: the counters, each list and
	/// each item's place, or for more than 200 items the digest of the lists and places.
	/// </summary>
	internal static string Describe(string name, DreadScratch s)
	{
		var b = new StringBuilder();
		b.Append(CultureInfo.InvariantCulture, $"graph {name}\n");
		b.Append(CultureInfo.InvariantCulture, $"items {s.ItemCount} best {s.OrderCost.ToString("R", CultureInfo.InvariantCulture)} steps {s.Steps} trades {s.Trades} ");
		b.Append(CultureInfo.InvariantCulture, $"compared {s.Compared} checked {s.Checked} swaps {s.Swaps}\n");
		var order = new StringBuilder();
		for (var l = 0; l < s.ListCount; l++)
		{
			order.Append(CultureInfo.InvariantCulture, $"list {s.ListRank[l]}: ").AppendJoin(' ', s.Blocks[s.ListStart[l]..s.ListStart[l + 1]]).Append('\n');
		}

		order.Append("place: ").AppendJoin(' ', s.ItemPlace[..s.ItemCount]).Append('\n');
		if (s.ItemCount <= 200)
		{
			b.Append(order);
		}
		else
		{
			b.Append(CultureInfo.InvariantCulture, $"digest {DreadOrderSpecs.Digest(order.ToString())}\n");
		}

		return b.ToString();
	}

	/// <summary>The pairs of segments between two neighbouring ranks whose ends lie in opposite orders.</summary>
	internal static int Crossings(DreadScratch s)
	{
		var crossings = 0;
		for (var r = 0; r < s.RankCount; r++)
		{
			for (var i = s.RankSegmentStart[r]; i < s.RankSegmentStart[r + 1]; i++)
			{
				for (var j = i + 1; j < s.RankSegmentStart[r + 1]; j++)
				{
					var near = s.ItemPlace[s.SegmentFrom[s.RankSegments[i]]] - s.ItemPlace[s.SegmentFrom[s.RankSegments[j]]];
					var far = s.ItemPlace[s.SegmentTo[s.RankSegments[i]]] - s.ItemPlace[s.SegmentTo[s.RankSegments[j]]];
					crossings += (near < 0 && far > 0) || (near > 0 && far < 0) ? 1 : 0;
				}
			}
		}

		return crossings;
	}

	private static double D(string s) => double.Parse(s, CultureInfo.InvariantCulture);
}
