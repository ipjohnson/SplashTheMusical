using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine's processors before crossing minimisation on every flat recorded ELK call that ELK Layered lays out,
/// with ELK's state before <see cref="LongEdgeSplitter"/> held from its log: each node in its logged layer, in the
/// order <see cref="NetworkSimplexLayerer"/> puts nodes in layers, each edge that runs back against the layers
/// reversed, self loops out of the graph and a label dummy on each edge with a centre label. The splitter,
/// <see cref="PortSideProcessor"/>, <see cref="PortListSorter"/> and <see cref="SortByInputModelProcessor"/> then run,
/// and each layer and each port list ELK logs must be the log's, the indices of nodes and ports at the moment ELK
/// logged them included.
/// </summary>
/// <remarks>
/// The log names a label dummy by its index in its layer, so where an edge spans more than two layers it may leave the
/// dummy's layer open until <c>NetworkSimplex</c> is built. A call whose log leaves more than one placement of its
/// label dummies passes when one of them gives the log.
/// </remarks>
public sealed class RrkPreOrderTests
{
	private const int MaxReported = 20;

	[Test]
	public void EachLayerAndEachPortListAfterSortByInputModelProcessorIsElksOnEveryFlatCall()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var flat = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (call.Input.Root.Children.Any(n => n.Children.Count > 0))
				continue;
			var graph = call.Fill();
			if (graph.LayoutRuns() == 0 || !graph.IsLayered(graph.Run(0)))
				continue;
			flat++;
			if (!logs.TryGetValue((name, record.Number), out var log)
				|| log.Tasks.FirstOrDefault(t => t.Sorted is not null)?.Sorted is not { } sorted)
			{
				problems.Add($"{name} layout {record.Number}: the log has no sorted layers");
				continue;
			}

			if (FirstDifference(call, sorted) is { } difference)
				problems.Add($"{name} layout {record.Number}: {difference}");
		}

		flat.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {flat} flat calls differ");
	}

	/// <summary>
	/// Runs the processors on each held state the log allows until one gives the log, and returns null then, or else the
	/// first place where the first state's result differs from the log.
	/// </summary>
	private static string? FirstDifference(RrkCall call, ElkLogSorted sorted)
	{
		var placements = 1;
		string? first = null;
		for (var pick = 0; pick < placements; pick++)
		{
			var graph = call.Fill();
			var scratch = call.Scratch;
			var model = scratch.Model;
			var root = graph.Run(0);
			if (graph.LayoutRuns() != 1 || !graph.IsLayered(root))
				return "the call is not one layered run";
			model.Reset();
			var top = scratch.Importer.ImportGraph(graph, model, root);
			if (model.GraphDirection(top) != Direction.Right)
				new GraphTransformer().Process(model, top, GraphTransformerMode.ToInputDirection);

			var (held, count) = Hold(call, sorted, top, pick);
			if (held is not null)
				return held;
			placements = count;

			var sorter = scratch.Layered.SortByInputModel;
			LongEdgeSplitter.Process(model, top);
			PortSideProcessor.Process(model, top);
			new PortListSorter(scratch).Process(top);
			sorter.StartTrace();
			sorter.Process(top);
			sorter.StopTrace();
			var difference = LayerDifference(call, sorted, top) ?? PortDifference(call, sorted);
			if (difference is null)
				return null;
			first ??= difference;
		}

		return placements == 1 ? first : $"none of the {placements} placements of the label dummies the log allows gives it, and the first: {first}";
	}

	/// <summary>
	/// Puts the graph in ELK's state before <see cref="LongEdgeSplitter"/>, or says why it cannot. Real nodes take their
	/// logged layers. Self loops leave the graph with their ports. An edge whose source is in a later layer than its
	/// target is reversed. <see cref="LabelDummyInserter"/> then runs, and its dummies take the layers
	/// <see cref="LabelLayers"/> finds. <see cref="NetworkSimplexLayerer.PutInLayers"/> puts the nodes in their layers in
	/// ELK's order.
	/// </summary>
	private static (string? Problem, int Placements) Hold(RrkCall call, ElkLogSorted sorted, int top, int pick)
	{
		var model = call.Scratch.Model;
		var layerOf = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var layer = 0; layer < sorted.Layers.Count; layer++)
		{
			foreach (var node in sorted.Layers[layer].Where(n => n.Id is not null))
				layerOf[node.Id!] = layer;
		}

		var nodeLayer = new Dictionary<int, int>();
		foreach (var lnode in Items(model, model.LayerlessNodes(top)))
		{
			var id = call.Nodes[model.NodeOrigin(lnode)].Id;
			if (!layerOf.TryGetValue(id, out var layer))
				return ($"the log has no layer of {id}", 0);
			nodeLayer[lnode] = layer;
		}

		for (var edge = 0; edge < model.EdgeCount; edge++)
		{
			var (source, target) = (model.Source(edge), model.Target(edge));
			if (model.PortNode(source) != model.PortNode(target))
				continue;
			model.SetSource(edge, -1);
			model.SetTarget(edge, -1);
			model.SetNode(source, -1);
			model.SetNode(target, -1);
		}

		var edges = model.EdgeCount;
		for (var edge = 0; edge < edges; edge++)
		{
			if (model.Source(edge) < 0)
				continue;
			var (from, to) = (nodeLayer[model.PortNode(model.Source(edge))], nodeLayer[model.PortNode(model.Target(edge))]);
			if (from == to)
				return ($"the edge {call.Input.Edges[model.EdgeOrigin(edge)].Id} has both ends in layer {from}", 0);
			if (from > to)
				model.Reverse(edge);
		}

		var real = model.NodeCount;
		new LabelDummyInserter().Process(model, top);
		var dummies = new List<(int Dummy, int Source, int Target)>();
		for (var dummy = real; dummy < model.NodeCount; dummy++)
			dummies.Add((dummy, model.PortNode(model.LongEdgeSource(dummy)), model.PortNode(model.LongEdgeTarget(dummy))));

		var layerer = new NetworkSimplexLayerer();
		var order = Enumerable.Range(0, layerer.OrderNodes(model, top)).Select(layerer.OrderedNode).ToList();
		var fitting = LabelLayers(call, sorted, dummies, nodeLayer, order);
		if (fitting.Count == 0)
			return ("no placement of the label dummies fits the log", 0);
		var labelLayers = fitting[pick];
		var layerOfNode = new int[model.NodeCount];
		foreach (var (node, layer) in nodeLayer)
			layerOfNode[node] = layer;
		foreach (var (dummy, layer) in labelLayers)
			layerOfNode[dummy] = layer;
		layerer.PutInLayers(model, top, layerOfNode);
		return (null, fitting.Count);
	}

	/// <summary>
	/// The placements of the label dummies the log allows, each a layer per dummy, up to 64. A dummy lies between its
	/// edge's ends. A placement gives each layer the log's number of label dummies, each node as many label dummies next
	/// to it as its logged ports reach, and the label dummies after each node the indices its logged ports give them
	/// before their layer is sorted, which follow from <paramref name="order"/>.
	/// </summary>
	private static List<Dictionary<int, int>> LabelLayers(
		RrkCall call, ElkLogSorted sorted, List<(int Dummy, int Source, int Target)> dummies, Dictionary<int, int> nodeLayer, List<int> order)
	{
		const int MaxTries = 1_000_000;
		const int MaxPlacements = 64;
		var model = call.Scratch.Model;
		var logged = sorted.Ports.Where(p => p.Node.Id is not null).ToDictionary(p => p.Node.Id!, StringComparer.Ordinal);
		var counts = sorted.Layers.Select(l => l.Count(n => n.DummyType == "label")).ToList();
		var after = new Dictionary<int, List<int>>();
		var before = new Dictionary<int, int>();
		foreach (var node in nodeLayer.Keys)
		{
			if (!logged.TryGetValue(call.Nodes[model.NodeOrigin(node)].Id, out var ports))
				continue;
			after[node] = [.. ports.Ports.Where(p => p.Arrow == ">>" && p.OtherNode?.DummyType == "label").Select(p => p.OtherNode!.Index).Order()];
			before[node] = ports.Ports.Count(p => p.Arrow == "<<" && p.OtherNode?.DummyType == "label");
		}

		var candidates = dummies.Select(d => Enumerable.Range(nodeLayer[d.Source] + 1, Math.Max(0, nodeLayer[d.Target] - nodeLayer[d.Source] - 1)).ToList()).ToList();
		Narrow();
		var searchOrder = Enumerable.Range(0, dummies.Count).OrderBy(d => candidates[d].Count).ToList();
		var choice = new int[dummies.Count];
		var inLayer = new int[counts.Count];
		var nextTo = new Dictionary<(int Node, bool Out), int>();
		var found = new List<Dictionary<int, int>>();
		var tries = 0;
		Place(0);
		return found;

		void Place(int at)
		{
			if (found.Count >= MaxPlacements || ++tries > MaxTries)
				return;
			if (at == dummies.Count)
			{
				if (Fits())
					found.Add(dummies.Select((x, i) => (x.Dummy, choice[i])).ToDictionary(p => p.Dummy, p => p.Item2));
				return;
			}

			for (var layer = 0; layer < counts.Count; layer++)
			{
				if (inLayer[layer] + searchOrder.Skip(at).Count(d => candidates[d].Contains(layer)) < counts[layer])
					return;
			}

			var d = searchOrder[at];
			var (_, source, target) = dummies[d];
			foreach (var layer in candidates[d])
			{
				var outgoing = layer == nodeLayer[source] + 1 && after.ContainsKey(source);
				var incoming = layer == nodeLayer[target] - 1 && before.ContainsKey(target);
				if (inLayer[layer] == counts[layer]
					|| (outgoing && nextTo.GetValueOrDefault((source, true)) == after[source].Count)
					|| (incoming && nextTo.GetValueOrDefault((target, false)) == before[target]))
					continue;
				choice[d] = layer;
				inLayer[layer]++;
				if (outgoing)
					nextTo[(source, true)] = nextTo.GetValueOrDefault((source, true)) + 1;
				if (incoming)
					nextTo[(target, false)] = nextTo.GetValueOrDefault((target, false)) + 1;
				Place(at + 1);
				inLayer[layer]--;
				if (outgoing)
					nextTo[(source, true)]--;
				if (incoming)
					nextTo[(target, false)]--;
			}
		}

		// Takes out each layer that a count rules out for a dummy until no count rules out another.
		void Narrow()
		{
			var changed = true;
			while (changed)
			{
				changed = false;
				for (var layer = 0; layer < counts.Count; layer++)
				{
					var fixedHere = Enumerable.Range(0, dummies.Count).Count(d => candidates[d].Count == 1 && candidates[d][0] == layer);
					changed |= Rule(Enumerable.Range(0, dummies.Count).Where(d => candidates[d].Count > 1 && candidates[d].Contains(layer)).ToList(), layer, counts[layer] - fixedHere);
				}

				foreach (var (node, indices) in after)
					changed |= RuleNear(node, true, nodeLayer[node] + 1, indices.Count);
				foreach (var (node, count) in before)
					changed |= RuleNear(node, false, nodeLayer[node] - 1, count);
			}
		}

		bool RuleNear(int node, bool outgoing, int layer, int count)
		{
			var near = Enumerable.Range(0, dummies.Count).Where(d => (outgoing ? dummies[d].Source : dummies[d].Target) == node).ToList();
			var fixedHere = near.Count(d => candidates[d].Count == 1 && candidates[d][0] == layer);
			return Rule(near.Where(d => candidates[d].Count > 1 && candidates[d].Contains(layer)).ToList(), layer, count - fixedHere);
		}

		// With no room left, the open dummies leave the layer, and with room for all of them, they take it.
		bool Rule(List<int> open, int layer, int left)
		{
			if (open.Count == 0 || (left != 0 && left != open.Count))
				return false;
			foreach (var d in open)
				candidates[d] = left == 0 ? [.. candidates[d].Where(l => l != layer)] : [layer];
			return true;
		}

		bool Fits()
		{
			var layerOf = new Dictionary<int, int>(nodeLayer);
			for (var d = 0; d < dummies.Count; d++)
				layerOf[dummies[d].Dummy] = choice[d];
			for (var layer = 0; layer < counts.Count; layer++)
			{
				if (choice.Count(c => c == layer) != counts[layer])
					return false;
			}

			var index = new Dictionary<int, int>();
			var filled = new int[counts.Count];
			foreach (var node in order)
				index[node] = filled[layerOf[node]]++;
			foreach (var (node, indices) in after)
			{
				var own = dummies.Where(d => d.Source == node && layerOf[d.Dummy] == nodeLayer[node] + 1).Select(d => index[d.Dummy]).Order();
				if (!own.SequenceEqual(indices))
					return false;
			}

			foreach (var (node, count) in before)
			{
				if (dummies.Count(d => d.Target == node && layerOf[d.Dummy] == nodeLayer[node] - 1) != count)
					return false;
			}

			return true;
		}
	}

	/// <summary>The first layer whose nodes differ from the log's, by id for a real node and by type for a dummy, or null.</summary>
	private static string? LayerDifference(RrkCall call, ElkLogSorted sorted, int top)
	{
		var model = call.Scratch.Model;
		var layers = Items(model, model.Layers(top));
		if (layers.Count != sorted.Layers.Count)
			return $"{layers.Count} layers, not {sorted.Layers.Count}";
		for (var layer = 0; layer < layers.Count; layer++)
		{
			var own = Items(model, model.LayerNodes(layers[layer])).Select(n => Name(call, n)).ToList();
			var logged = sorted.Layers[layer].Select(n => n.Id ?? $"({n.DummyType})").ToList();
			if (!own.SequenceEqual(logged))
				return $"layer {layer} is [{string.Join(' ', own)}], not [{string.Join(' ', logged)}]";
		}

		return null;
	}

	/// <summary>The first node whose ports, as ELK logs them when it sorts them, differ from the log's, or null.</summary>
	private static string? PortDifference(RrkCall call, ElkLogSorted sorted)
	{
		var model = call.Scratch.Model;
		var sorter = call.Scratch.Layered.SortByInputModel;
		var logged = sorted.Ports.Select(p => (p.Node.ToString(), string.Join('\t', p.Ports.Select(Port)))).ToList();
		var own = new List<(string Node, string Ports)>();
		for (var t = 0; t < sorter.TraceNodeCount; t++)
		{
			var ports = new List<string>();
			for (var p = sorter.TraceFirstPort(t); p < sorter.TraceFirstPort(t) + sorter.TracePortCount(t); p++)
			{
				var index = p - sorter.TraceFirstPort(t);
				var other = sorter.TraceOtherPort(p);
				if (other < 0)
				{
					ports.Add($"{index}");
					continue;
				}

				var port = sorter.TracePort(p);
				var arrow = model.Lists.Count(model.Outgoing(port)) > 0 ? ">>" : "<<";
				var node = model.PortNode(other);
				var name = model.TypeOf(node) == NodeType.Normal ? Name(call, node) : $"{Name(call, node)}{sorter.TraceOtherNodeIndex(p)}";
				ports.Add($"{index} {arrow} {sorter.TraceOtherPortIndex(p)} {name}");
			}

			own.Add((Name(call, sorter.TraceNode(t)), string.Join('\t', ports)));
		}

		for (var i = 0; i < Math.Max(own.Count, logged.Count); i++)
		{
			var mine = i < own.Count ? $"{own[i].Node}: {own[i].Ports}" : "nothing";
			var theirs = i < logged.Count ? $"{logged[i].Item1}: {logged[i].Item2}" : "nothing";
			if (mine != theirs)
				return $"ports {i} are '{mine}', not '{theirs}'";
		}

		return null;
	}

	private static string Port(ElkLogPort port) =>
		port.Arrow is null ? port.Port : $"{port.Port} {port.Arrow} {port.OtherPort} {port.OtherNode}";

	/// <summary>A node as the log names it: a real node by its id, a dummy by its type in brackets.</summary>
	private static string Name(RrkCall call, int node)
	{
		var model = call.Scratch.Model;
		return model.TypeOf(node) switch
		{
			NodeType.Normal => call.Nodes[model.NodeOrigin(node)].Id,
			NodeType.LongEdge => "(long_edge)",
			NodeType.Label => "(label)",
			var other => $"({other})",
		};
	}

	private static List<int> Items(RrkModel model, int list) =>
		[.. Enumerable.Range(0, model.Lists.Count(list)).Select(index => model.Lists.Get(list, index))];
}
