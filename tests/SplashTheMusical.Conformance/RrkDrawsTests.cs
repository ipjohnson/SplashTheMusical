using SplashTheMusical.Common;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The random draws of crossing minimisation on two recorded calls, recorded by <see cref="JavaRandomLog"/> while the
/// new engine's <see cref="BarycenterHeuristic"/>, <see cref="ForsterConstraintResolver"/>, port distributors and
/// crossing counter order the layers. Until row 11 ports <c>LayerSweepCrossingMinimizer</c>, <see cref="Minimizer"/>
/// makes the minimiser's own draws and sweeps in the order of the design's section "The random source". Each expected
/// sequence is the one elkjs 0.12.1 draws on the call, read from its <c>$nextInternal</c> and <c>$setSeed</c>.
/// </summary>
public sealed class RrkDrawsTests
{
	private const string Root = "root";

	/// <summary>
	/// A flat call whose first try sweeps forwards from the initial order over 9 nodes and back over 8 without fewer
	/// crossings, and whose second try randomises the 2 nodes of the last layer and sweeps back to no crossing.
	/// </summary>
	[Test]
	public void TheDrawsOnTheBlogSchemaComeInElksOrder()
	{
		var call = new RrkCall(Record("er/mermaider-compat-er-blog-schema"));
		List<string>? drawn = null;
		call.Drive(LayoutProcessor.SortByInputOrderOfModel, (_, top) => drawn = Minimizer.Run(call.Scratch, [top], [Root]));

		LineAssert.Equal(NotNull(drawn), [
			"root NextLong",
			"root NextBoolean",
			"root SetSeed",
			"root NextBoolean",
			.. Repeat(17, "root NextFloat"),
			"root NextBoolean",
			"root NextDouble",
			"root NextDouble",
			.. Repeat(8, "root NextFloat"),
		]);
	}

	/// <summary>
	/// A nested call whose container's graph, two nodes with edges to two others, is swept on its own before the root
	/// with its own random source, and keeps one crossing on all 7 tries. The root keeps its order on its first try.
	/// </summary>
	[Test]
	public void TheDrawsOnTheSubgraphCaseComeInElksOrder()
	{
		var call = new RrkCall(Record("flowchart/parser-subgraph-037"));
		var log = ElkLogs.All().First(l => l.Case == "flowchart/parser-subgraph-037" && l.Number == 1);
		var rootLayers = log.Tasks.First(t => t.Sorted is { Graph: "root" }).Sorted!.Layers.Select(l => l.Select(n => n.Id!).ToArray()).ToArray();
		List<string>? drawn = null;
		call.Drive(LayoutProcessor.SortByInputOrderOfModel, (_, top) =>
		{
			var model = call.Scratch.Model;
			var container = Node(call, model, model.LayerlessNodes(top), "myTitle");
			var child = model.NestedGraph(container);
			PlaceInLayers(call, top, rootLayers);
			PlaceInLayers(call, child, [["a", "b"], ["c", "e"]]);
			drawn = Minimizer.Run(call.Scratch, [top, child], [Root, "myTitle"]);
		});

		VerifyEquivalent(rootLayers, new[] { new[] { "myTitle", "A" }, ["B"] });
		LineAssert.Equal(NotNull(drawn), [
			"root NextLong",
			"root NextBoolean",
			"myTitle NextBoolean",
			"root SetSeed",
			.. Repeat(7, ["root NextBoolean", "myTitle NextDouble", "myTitle NextDouble", .. Repeat(4, "myTitle NextFloat")]),
			"root SetSeed",
			"root NextBoolean",
		]);
	}

	private static ElkRecord Record(string name) =>
		ElkRecords.ReadLayered(Path.Combine(CorpusCheck.CorpusRoot, $"{name}.elk.txt"))[0];

	private static string[] Repeat(int times, params string[] draws) => [.. Enumerable.Repeat(draws, times).SelectMany(d => d)];

	private static int Node(RrkCall call, RrkModel model, int list, string id)
	{
		var lists = model.Lists;
		for (var i = 0; i < lists.Count(list); i++)
		{
			var node = lists.Get(list, i);
			if (model.NodeOrigin(node) >= 0 && call.Nodes[model.NodeOrigin(node)].Id == id)
				return node;
		}

		throw new InvalidOperationException($"no node {id}");
	}

	/// <summary>
	/// Puts the graph's layerless nodes in layers of the given ids, as P2 would, and sorts their ports as
	/// <see cref="PortListSorter"/> does, because the driver keeps P1 and P2 as gaps on a nested run until row 21.
	/// </summary>
	private static void PlaceInLayers(RrkCall call, int graph, string[][] layers)
	{
		var model = call.Scratch.Model;
		var lists = model.Lists;
		var layerless = model.LayerlessNodes(graph);
		foreach (var ids in layers)
		{
			var layer = model.AddLayer(graph);
			lists.Add(model.Layers(graph), layer);
			foreach (var id in ids)
				model.SetLayer(Node(call, model, layerless, id), layer);
		}

		lists.Count(layerless).Should().Be(layers.Sum(l => l.Length));
		lists.Clear(layerless);
		new PortListSorter(call.Scratch).Process(graph);
	}

	/// <summary>
	/// The draws and sweeps of <c>LayerSweepCrossingMinimizer</c> as the design's section "The random source" lists
	/// them, for graphs that are each swept on their own, with one random source per graph seeded with 1.
	/// </summary>
	private static class Minimizer
	{
		private const int Thoroughness = 7;

		/// <summary>
		/// Sweeps <paramref name="graphs"/>, the root first and its children in breadth-first order, and returns the
		/// draws, each as the name of its graph's source and the call.
		/// </summary>
		public static List<string> Run(RrkScratch scratch, int[] graphs, string[] names)
		{
			var log = new JavaRandomLog();
			var randoms = new JavaRandom[graphs.Length];
			for (var g = 0; g < graphs.Length; g++)
			{
				randoms[g] = new JavaRandom(1);
				randoms[g].RecordIn(log, g);
			}

			var root = randoms[0];
			var seed = root.NextLong();
			var holders = new Holder[graphs.Length];
			for (var g = 0; g < graphs.Length; g++)
				holders[g] = new Holder(scratch, graphs[g], randoms[g]);
			for (var g = graphs.Length - 1; g >= 0; g--)
				CompareDifferentRandomizedLayouts(scratch.Model, holders[g], root, seed);

			return [.. Enumerable.Range(0, log.Count).Select(i => $"{names[log.Source(i)]} {log.Draw(i)}")];
		}

		private static void CompareDifferentRandomizedLayouts(RrkModel model, Holder holder, JavaRandom root, JavaLong seed)
		{
			root.SetSeedLong(seed);
			var withInitialOrder = model.ConsidersModelOrder(holder.Graph);
			var bestCrossings = int.MaxValue;
			for (var i = 0; i < Thoroughness; i++)
			{
				var crossings = MinimizeCrossingsWithCounter(model, holder, root, ref withInitialOrder);
				if (crossings < bestCrossings)
				{
					bestCrossings = crossings;
					if (bestCrossings == 0)
						break;
				}
			}
		}

		/// <summary>
		/// One try. ELK's two flags of a try with the initial order share one key, so only the first try of a graph that
		/// considers model order keeps the initial order, and every later try randomises its first layer.
		/// </summary>
		private static int MinimizeCrossingsWithCounter(RrkModel model, Holder holder, JavaRandom root, ref bool withInitialOrder)
		{
			var forward = root.NextBoolean();
			var initialCrossings = holder.Counter.CountAllCrossings(holder.Order);
			if (initialCrossings == 0 && withInitialOrder)
				return 0;
			if (withInitialOrder)
				forward = true;
			else
				holder.Heuristic.SetFirstLayerOrder(holder.Order, forward);
			Sweep(model, holder, forward, !withInitialOrder);
			withInitialOrder = false;
			var crossings = holder.Counter.CountAllCrossings(holder.Order);
			while (true)
			{
				if (crossings == 0)
					return 0;
				forward = !forward;
				var old = crossings;
				Sweep(model, holder, forward, false);
				crossings = holder.Counter.CountAllCrossings(holder.Order);
				if (old <= crossings)
					return old;
			}
		}

		private static void Sweep(RrkModel model, Holder holder, bool forward, bool isFirstSweep)
		{
			var length = model.Lists.Count(holder.Order);
			holder.Distributor.DistributePortsWhileSweeping(holder.Order, forward ? 0 : length - 1, forward);
			for (var i = forward ? 1 : length - 2; forward ? i < length : i >= 0; i += forward ? 1 : -1)
			{
				holder.Heuristic.MinimizeCrossings(holder.Order, i, forward, isFirstSweep);
				holder.Distributor.DistributePortsWhileSweeping(holder.Order, i, forward);
			}
		}
	}

	/// <summary>A graph's node order with its counter, distributor, resolver and heuristic, as a <c>GraphInfoHolder</c> makes them.</summary>
	private sealed class Holder
	{
		public readonly int Graph;
		public readonly int Order;
		public readonly AllCrossingsCounter Counter;
		public readonly AbstractBarycenterPortDistributor Distributor;
		public readonly BarycenterHeuristic Heuristic;

		public Holder(RrkScratch scratch, int graph, JavaRandom random)
		{
			var model = scratch.Model;
			Graph = graph;
			Order = model.ToNodeArray(graph);
			var layers = model.Lists.Count(Order);
			Counter = new AllCrossingsCounter(scratch, Order);
			Distributor = random.NextBoolean()
				? NodeRelativePortDistributor.Create(scratch, layers)
				: LayerTotalPortDistributor.Create(scratch, layers);
			var resolver = new ForsterConstraintResolver(model, layers);
			Heuristic = new BarycenterHeuristic(scratch, resolver, random, Distributor);
			Initialize(model, resolver);
		}

		/// <summary>Walks the order as <c>IInitializable.init</c> does, with the ids <c>LayerSweepTypeDecider</c> sets.</summary>
		private void Initialize(RrkModel model, ForsterConstraintResolver resolver)
		{
			var lists = model.Lists;
			for (var l = 0; l < lists.Count(Order); l++)
			{
				var layer = lists.Get(Order, l);
				model.LayerId[model.Layer(lists.Get(layer, 0))] = l;
				Distributor.InitAtLayerLevel(l, Order);
				resolver.InitAtLayerLevel(l, Order);
				Heuristic.InitAtLayerLevel(l, Order);
				for (var n = 0; n < lists.Count(layer); n++)
				{
					Counter.InitAtNodeLevel(l, n, Order);
					model.NodeId[lists.Get(layer, n)] = n;
					Distributor.InitAtNodeLevel(l, n, Order);
					resolver.InitAtNodeLevel(l, n, Order);
					var ports = model.Ports(lists.Get(layer, n));
					for (var p = 0; p < lists.Count(ports); p++)
					{
						Counter.InitAtPortLevel(l, n, p, Order);
						Distributor.InitAtPortLevel(l, n, p, Order);
						var port = lists.Get(ports, p);
						for (var e = 0; e < model.Degree(port); e++)
							Counter.InitAtEdgeLevel(l, n, p, e, model.ConnectedEdge(port, e), Order);
					}
				}
			}

			Counter.InitAfterTraversal();
			Distributor.InitAfterTraversal();
			Heuristic.InitAfterTraversal();
		}
	}
}
