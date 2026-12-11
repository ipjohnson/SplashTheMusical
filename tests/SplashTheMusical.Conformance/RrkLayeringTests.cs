using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine's layering on every flat recorded ELK call. Each call is imported and its root's processors run in
/// ELK's order up to <see cref="NetworkSimplexLayerer"/>, with the cycle breaker held at ELK's result: an edge is
/// reversed where ELK put its source in a later layer than its target. <see cref="LabelDummyInserter"/> gives each
/// centre label its dummy. Every node, label dummies included, must then be in the layer ELK's log puts it in after
/// <c>SortByInputModelProcessor</c>, which no processor of a flat graph between them moves.
/// </summary>
public sealed class RrkLayeringTests
{
	private const int MaxReported = 20;

	[Test]
	public void EveryNodeOfEveryFlatCallIsInElksLayerWithElksReversedEdges()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var flat = 0;
		var labelled = 0;
		var reversing = 0;
		var allocating = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!IsFlat(call))
				continue;
			flat++;
			if (!logs.TryGetValue((name, record.Number), out var log) || SortedLayers(log) is not { } expected)
			{
				problems.Add($"{name} layout {record.Number}: no layers in the log");
				continue;
			}

			var layering = new Layering(call, expected);
			var found = layering.Run();
			if (found is null)
			{
				labelled += layering.LabelDummies > 0 ? 1 : 0;
				reversing += layering.Reversed > 0 ? 1 : 0;
				if (layering.Run() is null && layering.Allocated != 0)
					allocating++;
			}

			if (found is not null)
				problems.Add($"{name} layout {record.Number}: {found}");
		}

		flat.Should().BeGreaterThan(0);
		labelled.Should().BeGreaterThan(0);
		reversing.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {flat} flat calls differ");
		allocating.Should().Be(0, "a second layering of a call on the same scratch allocates nothing");
	}

	[Test]
	public void TheFlatLayerLinesOfTheListUnderIssues436And452GetElksLayers()
	{
		var listed = ListedLayerCases("#436", "#452");
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var checkedCases = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (name, record) in RrkCall.Records())
		{
			if (!listed.Contains(name))
				continue;
			var call = new RrkCall(record);
			if (!IsFlat(call))
				continue;
			checkedCases.Add(name);
			if (!logs.TryGetValue((name, record.Number), out var log) || SortedLayers(log) is not { } expected)
				problems.Add($"{name} layout {record.Number}: no layers in the log");
			else if (new Layering(call, expected).Run() is { } found)
				problems.Add($"{name} layout {record.Number}: {found}");
		}

		checkedCases.Count.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}\nof the flat cases {string.Join(", ", checkedCases.Order(StringComparer.Ordinal))}");
	}

	[Test]
	public void ACallWhoseLayersDifferFromTheLogIsReported()
	{
		var (name, record) = RrkCall.Records().First(r => IsFlat(new RrkCall(r.Record)) && r.Record.Input.Edges.Count > 0);
		var log = ElkLogs.All().First(l => l.Case == name && l.Number == record.Number);
		var expected = SortedLayers(log)!;
		expected.Add([new ElkLogNode("no-such-node", null, 0)]);
		var found = new Layering(new RrkCall(record), expected).Run();
		found.Should().Be($"layer {expected.Count - 1} holds  and 0 label dummies, not no-such-node and 0");
	}

	private static bool IsFlat(RrkCall call) =>
		!call.Input.Root.Children.Any(n => n.Children.Count > 0);

	/// <summary>
	/// The root's layers after <c>SortByInputModelProcessor</c> in the log, none when ELK ran no network simplex, as for a
	/// root without children or of another algorithm, or null when it ran one and logged no layers.
	/// </summary>
	private static List<IReadOnlyList<ElkLogNode>>? SortedLayers(ElkLog log)
	{
		if (!log.Tasks.Any(t => t.Name == "Network simplex layering"))
			return [];
		return log.Tasks.FirstOrDefault(t => t.Sorted is { Graph: "root" })?.Sorted is { } sorted ? [.. sorted.Layers] : null;
	}

	/// <summary>The cases of the <c>layers</c> lines of <c>elk-layers-and-bends.txt</c> under the issues.</summary>
	private static HashSet<string> ListedLayerCases(params string[] issues)
	{
		var path = Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "elk-layers-and-bends.txt");
		var cases = new HashSet<string>(StringComparer.Ordinal);
		string? issue = null;
		foreach (var line in File.ReadLines(path))
		{
			if (line.Length == 0 || line[0] == '#')
				continue;
			var fields = line.Split('\t');
			if (fields.Length == 1)
				issue = issues.FirstOrDefault(i => line.EndsWith(i, StringComparison.Ordinal));
			else if (issue is not null && fields[0] == "layers")
				cases.Add(fields[1]);
		}

		return cases;
	}

	/// <summary>One flat call's layering by the new engine, compared with ELK's layers from its log.</summary>
	private sealed class Layering(RrkCall call, IReadOnlyList<IReadOnlyList<ElkLogNode>> expected)
	{
		private readonly GraphConfigurator _configurator = new();
		private readonly CompoundGraphPreprocessor _compound = new();
		private readonly GraphTransformer _transformer = new();
		private readonly LabelDummyInserter _labels = new();
		private readonly NetworkSimplexLayerer _layerer = new();

		public int Reversed { get; private set; }

		public int LabelDummies { get; private set; }

		/// <summary>The bytes the processors allocated in the last <see cref="Run"/>.</summary>
		public long Allocated { get; private set; }

		/// <summary>Lays out the call's layered run up to P2 and returns the first difference from ELK's layers, or null.</summary>
		public string? Run()
		{
			var graph = call.Fill();
			string? found = null;
			var layered = false;
			for (var i = 0; i < graph.LayoutRuns(); i++)
			{
				var run = graph.Run(i);
				if (!graph.IsLayered(run))
				{
					call.CopyRun(run);
					continue;
				}

				layered = true;
				var model = call.Scratch.Model;
				model.Reset();
				var top = call.Scratch.Importer.ImportGraph(graph, model, run);
				Layer(model, top);
				found ??= Difference(model, top);
			}

			if (!layered && expected.Count > 0)
				found = $"no run of ELK Layered, where ELK made {expected.Count} layers";
			return found;
		}

		private void Layer(RrkModel model, int top)
		{
			var layerOf = ElkLayerOfEachNode();
			var before = GC.GetAllocatedBytesForCurrentThread();
			_compound.Process(model, top);
			_configurator.PrepareGraphForLayout(model, top);
			var processors = model.Processors(top);
			for (var i = 0; i < model.Lists.Count(processors); i++)
			{
				switch ((LayoutProcessor)model.Lists.Get(processors, i))
				{
					case LayoutProcessor.DirectionPreprocessor:
						_transformer.Process(model, top, GraphTransformerMode.ToInputDirection);
						break;
					case LayoutProcessor.DepthFirstCycleBreaker:
						var after = GC.GetAllocatedBytesForCurrentThread();
						Reversed = ReverseElksReversedEdges(model, layerOf);
						before += GC.GetAllocatedBytesForCurrentThread() - after;
						break;
					case LayoutProcessor.LabelDummyInserter:
						_labels.Process(model, top);
						break;
					case LayoutProcessor.NetworkSimplexLayerer:
						_layerer.Process(model, top);
						Allocated = GC.GetAllocatedBytesForCurrentThread() - before;
						return;
				}
			}

			throw new InvalidOperationException("The root has no NetworkSimplexLayerer.");
		}

		/// <summary>ELK's layer of each node of the input, by its id.</summary>
		private Dictionary<string, int> ElkLayerOfEachNode()
		{
			var layerOf = new Dictionary<string, int>(StringComparer.Ordinal);
			for (var layer = 0; layer < expected.Count; layer++)
			{
				foreach (var node in expected[layer].Where(n => n.Id is not null))
					layerOf[node.Id!] = layer;
			}

			return layerOf;
		}

		/// <summary>Reverses each edge between two nodes whose source ELK put in a later layer than its target, and returns their number.</summary>
		private int ReverseElksReversedEdges(RrkModel model, Dictionary<string, int> layerOf)
		{
			var reversed = 0;
			for (var edge = 0; edge < model.EdgeCount; edge++)
			{
				var (source, target) = (model.Source(edge), model.Target(edge));
				var (from, to) = (model.PortNode(source), model.PortNode(target));
				if (from == to || !layerOf.TryGetValue(Id(model, from), out var fromLayer) || !layerOf.TryGetValue(Id(model, to), out var toLayer))
					continue;
				if (fromLayer > toLayer)
				{
					model.SetSource(edge, target);
					model.SetTarget(edge, source);
					reversed++;
				}
			}

			return reversed;
		}

		private string Id(RrkModel model, int node) => call.Nodes[model.NodeOrigin(node)].Id;

		/// <summary>The first layer whose nodes of the input or whose number of label dummies differ from the log's, or null.</summary>
		private string? Difference(RrkModel model, int top)
		{
			var lists = model.Lists;
			var layers = model.Layers(top);
			LabelDummies = 0;
			var count = Math.Max(lists.Count(layers), expected.Count);
			for (var l = 0; l < count; l++)
			{
				var own = new List<string>();
				var ownLabels = 0;
				if (l < lists.Count(layers))
				{
					var nodes = model.LayerNodes(lists.Get(layers, l));
					for (var n = 0; n < lists.Count(nodes); n++)
					{
						var node = lists.Get(nodes, n);
						if (model.TypeOf(node) == NodeType.Label)
							ownLabels++;
						else if (model.NodeOrigin(node) >= 0)
							own.Add(Id(model, node));
						else
							own.Add($"({model.TypeOf(node)})");
					}
				}

				LabelDummies += ownLabels;
				var logged = l < expected.Count ? expected[l] : [];
				var elk = logged.Where(n => n.Id is not null).Select(n => n.Id!).ToList();
				var elkLabels = logged.Count(n => n.DummyType == "label");
				own.Sort(StringComparer.Ordinal);
				elk.Sort(StringComparer.Ordinal);
				if (!own.SequenceEqual(elk) || ownLabels != elkLabels)
				{
					return $"layer {l} holds {string.Join(' ', own)} and {ownLabels} label dummies, not {string.Join(' ', elk)} and {elkLabels}";
				}
			}

			return null;
		}
	}
}
