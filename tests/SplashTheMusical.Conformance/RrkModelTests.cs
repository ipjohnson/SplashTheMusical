using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine's graph model filled from every recorded ELK call's input: every node with its size and nested graph,
/// one port per edge end in the order of the edges, every edge and label, and each graph's spacings. The fill stands in
/// for <c>ElkGraphImporter</c>, which a later row ports, and the checks walk the input on their own.
/// </summary>
public sealed class RrkModelTests
{
	/// <summary>
	/// ELK's value of each <see cref="SpacingOption"/> for each set of spacing options mermaid gives a graph, as
	/// <c>LayeredSpacings</c> derives it: elkjs's <c>(default / 20) * base</c>, worked out in JavaScript.
	/// </summary>
	private static readonly Dictionary<(double Base, double? NodeNode, double? EdgeEdge, double? EdgeNodeBetweenLayers), double[]> Expected = new()
	{
		[(20, null, null, null)] = [20, 20, 10, 2, 10, 0, 5, 1, 1, 10, 10, 10, 10, 20],
		[(40, null, null, null)] = [40, 40, 20, 4, 20, 0, 10, 2, 2, 20, 20, 20, 20, 40],
		[(24, 50, 20, 30)] = [50, 24, 20, 2.4000000000000004, 12, 0, 6, 1.2000000000000002, 1.2000000000000002, 12, 12, 12, 30, 24],
		[(15, 15, null, null)] = [15, 15, 7.5, 1.5, 7.5, 0, 3.75, 0.75, 0.75, 7.5, 7.5, 7.5, 7.5, 15],
		[(15, 15, 20, 30)] = [15, 15, 20, 1.5, 7.5, 0, 3.75, 0.75, 0.75, 7.5, 7.5, 7.5, 30, 15],
	};

	[Test]
	public void AModelFilledFromEachRecordedInputHoldsItWithElksSpacingsAndASecondFillAllocatesNothing()
	{
		var problems = new List<string>();
		var calls = 0;
		foreach (var file in ElkRecords.Files(CorpusCheck.CorpusRoot, thirdParty: true))
		{
			foreach (var record in ElkRecords.ReadLayered(Path.Combine(CorpusCheck.CorpusRoot, file)))
			{
				calls++;
				var call = $"{file} #{record.Number}";
				var input = ElkLayeredInput.From(record.Input);
				var flat = new Flat(input);
				var scratch = new RrkScratch();
				Fill(scratch.Model, flat);
				Check(scratch.Model, input, call, problems);
				var before = GC.GetAllocatedBytesForCurrentThread();
				Fill(scratch.Model, flat);
				var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
				if (allocated != 0)
					problems.Add($"{call}: the second fill allocated {allocated} bytes");
				Check(scratch.Model, input, call, problems);
			}
		}

		calls.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	/// <summary>The input's nodes in preorder, the root first, with each one's parent and each edge's ends by that order.</summary>
	private sealed class Flat
	{
		public readonly List<LayeredNode> Nodes = [];
		public readonly List<int> Parents = [];
		public readonly int[] ModelNodes;
		public readonly int[] ModelGraphs;
		public readonly LayeredEdge[] Edges;
		public readonly int[] Sources;
		public readonly int[] Targets;

		public Flat(LayeredInput input)
		{
			var index = new Dictionary<string, int>(StringComparer.Ordinal);
			void Walk(LayeredNode node, int parent)
			{
				index[node.Id] = Nodes.Count;
				var own = Nodes.Count;
				Nodes.Add(node);
				Parents.Add(parent);
				foreach (var child in node.Children)
					Walk(child, own);
			}

			Walk(input.Root, -1);
			ModelNodes = new int[Nodes.Count];
			ModelGraphs = new int[Nodes.Count];
			Edges = [.. input.Edges];
			Sources = [.. Edges.Select(e => index[e.Source])];
			Targets = [.. Edges.Select(e => index[e.Target])];
		}
	}

	/// <summary>Fills the model from the flat input with nothing of its own allocated, so what a fill allocates is the model's.</summary>
	private static void Fill(RrkModel model, Flat flat)
	{
		model.Reset();
		for (var i = 0; i < flat.Nodes.Count; i++)
		{
			var node = flat.Nodes[i];
			var id = -1;
			if (flat.Parents[i] >= 0)
			{
				var graph = flat.ModelGraphs[flat.Parents[i]];
				id = model.AddNode(graph);
				model.NodeWidth[id] = node.Width;
				model.NodeHeight[id] = node.Height;
				model.Lists.Add(model.LayerlessNodes(graph), id);
			}

			flat.ModelNodes[i] = id;
			flat.ModelGraphs[i] = -1;
			if (node.Graph is { } options)
			{
				var graph = model.AddGraph(id);
				flat.ModelGraphs[i] = graph;
				if (options.NodeNode is { } nodeNode)
					model.SetSpacing(graph, SpacingOption.NodeNode, nodeNode);
				if (options.EdgeEdge is { } edgeEdge)
					model.SetSpacing(graph, SpacingOption.EdgeEdge, edgeEdge);
				if (options.EdgeNodeBetweenLayers is { } edgeNode)
					model.SetSpacing(graph, SpacingOption.EdgeNodeBetweenLayers, edgeNode);
				LayeredSpacings.ApplyBaseValue(model, graph, options.SpacingBase);
				model.NodeTypeSpacings.Prepare(graph);
				if (id >= 0 && options.Header is { } header)
				{
					var label = model.AddLabel();
					model.LabelWidth[label] = header.Width;
					model.LabelHeight[label] = header.Height;
					model.Lists.Add(model.NodeLabels(id), label);
				}
			}
		}

		for (var e = 0; e < flat.Edges.Length; e++)
		{
			var source = model.AddPort();
			model.SetNode(source, flat.ModelNodes[flat.Sources[e]]);
			var target = model.AddPort();
			model.SetNode(target, flat.ModelNodes[flat.Targets[e]]);
			var edge = model.AddEdge();
			model.SetSource(edge, source);
			model.SetTarget(edge, target);
			var labels = flat.Edges[e].Labels;
			for (var l = 0; l < labels.Length; l++)
			{
				var label = model.AddLabel();
				model.LabelWidth[label] = labels[l].Width;
				model.LabelHeight[label] = labels[l].Height;
				model.Lists.Add(model.EdgeLabels(edge), label);
			}
		}
	}

	private static List<int> Items(RrkModel model, int list) =>
		[.. Enumerable.Range(0, model.Lists.Count(list)).Select(index => model.Lists.Get(list, index))];

	/// <summary>Checks the model against the input, walked from the root graph through each container's nested graph.</summary>
	private static void Check(RrkModel model, LayeredInput input, string call, List<string> problems)
	{
		var nodes = new Dictionary<string, int>(StringComparer.Ordinal);
		var graphs = 0;
		var labels = 0;
		void Graph(LayeredNode owner, int graph)
		{
			graphs++;
			var options = owner.Graph!;
			var key = (options.SpacingBase, options.NodeNode, options.EdgeEdge, options.EdgeNodeBetweenLayers);
			if (!Expected.TryGetValue(key, out var spacings))
				problems.Add($"{call}: no expected spacings for {key}");
			else if (!Enumerable.Range(0, RrkModel.SpacingOptions).Select(o => model.Spacing(graph, (SpacingOption)o)).SequenceEqual(spacings))
				problems.Add($"{call}: the spacings of {owner.Id} are {string.Join(' ', Enumerable.Range(0, RrkModel.SpacingOptions).Select(o => model.Spacing(graph, (SpacingOption)o)))}");

			var members = Items(model, model.LayerlessNodes(graph));
			if (members.Count != owner.Children.Count)
			{
				problems.Add($"{call}: {owner.Id}'s graph holds {members.Count} nodes, not {owner.Children.Count}");
				return;
			}

			for (var i = 0; i < members.Count; i++)
			{
				var (child, node) = (owner.Children[i], members[i]);
				nodes[child.Id] = node;
				if (model.NodeGraph(node) != graph || model.NodeWidth[node] != child.Width || model.NodeHeight[node] != child.Height || model.TypeOf(node) != NodeType.Normal)
					problems.Add($"{call}: {child.Id} is {model.NodeWidth[node]} by {model.NodeHeight[node]} in graph {model.NodeGraph(node)}");
				var nested = model.NestedGraph(node);
				if ((nested >= 0) != (child.Graph is not null) || (nested >= 0 && model.ParentNode(nested) != node))
				{
					problems.Add($"{call}: {child.Id} has the nested graph {nested}");
					continue;
				}

				if (child.Graph?.Header is { } header)
				{
					labels++;
					var label = Items(model, model.NodeLabels(node));
					if (label.Count != 1 || model.LabelWidth[label[0]] != header.Width || model.LabelHeight[label[0]] != header.Height)
						problems.Add($"{call}: {child.Id}'s label is not {header}");
				}

				if (nested >= 0)
					Graph(child, nested);
			}
		}

		if (model.ParentNode(0) != -1)
			problems.Add($"{call}: the root graph has a parent node");
		Graph(input.Root, 0);
		if (model.GraphCount != graphs)
			problems.Add($"{call}: {model.GraphCount} graphs, not {graphs}");
		if (model.NodeCount != nodes.Count)
			problems.Add($"{call}: {model.NodeCount} nodes, not {nodes.Count}");
		if (model.EdgeCount != input.Edges.Count || model.PortCount != 2 * input.Edges.Count)
			problems.Add($"{call}: {model.EdgeCount} edges and {model.PortCount} ports for {input.Edges.Count} edges");

		var ports = nodes.Keys.ToDictionary(id => id, _ => new List<(int Edge, bool Source)>(), StringComparer.Ordinal);
		for (var e = 0; e < input.Edges.Count && e < model.EdgeCount; e++)
		{
			var edge = input.Edges[e];
			ports[edge.Source].Add((e, true));
			ports[edge.Target].Add((e, false));
			var (source, target) = (model.Source(e), model.Target(e));
			if (model.PortNode(source) != nodes[edge.Source] || model.PortNode(target) != nodes[edge.Target]
				|| !Items(model, model.Outgoing(source)).SequenceEqual([e]) || !Items(model, model.Incoming(target)).SequenceEqual([e])
				|| Items(model, model.Incoming(source)).Count != 0 || Items(model, model.Outgoing(target)).Count != 0)
				problems.Add($"{call}: the edge {edge.Id} does not join {edge.Source} to {edge.Target} through ports of its own");

			labels += edge.Labels.Length;
			var own = Items(model, model.EdgeLabels(e));
			if (!own.Select(l => (model.LabelWidth[l], model.LabelHeight[l])).SequenceEqual(edge.Labels.Select(l => (l.Width, l.Height))))
				problems.Add($"{call}: the labels of {edge.Id} differ");
		}

		if (model.LabelCount != labels)
			problems.Add($"{call}: {model.LabelCount} labels, not {labels}");

		foreach (var (id, expected) in ports)
		{
			var actual = Items(model, model.Ports(nodes[id])).Select(p =>
				model.Lists.Count(model.Outgoing(p)) == 1 ? (model.Lists.Get(model.Outgoing(p), 0), true) : (model.Lists.Get(model.Incoming(p), 0), false));
			if (!actual.SequenceEqual(expected))
				problems.Add($"{call}: the ports of {id} are not in the order of its edges");
		}
	}
}
