using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary><see cref="RrkElkEngine"/>, the layered engine behind <see cref="IElkLayoutEngine"/>.</summary>
public class RrkElkEngineTests
{
	[VerifyTest]
	public void WritesTheLayeredEnginesResultIntoTheGraph()
	{
		var graph = Graph();
		var expected = LayeredEngine.Run(RrkElkEngine.Input(Graph()));

		RrkElkEngine.Instance.Layout(graph);

		ElkNode[] all = [graph, .. graph.Children!, .. graph.Children![1].Children!];
		foreach (var node in all)
		{
			var box = expected.Nodes[node.Id];
			(node.X, node.Y, node.Width, node.Height).Should().Be((box.X, box.Y, box.Width, box.Height), node.Id);
		}

		foreach (var edge in graph.Edges!)
		{
			var route = expected.Edges[edge.Id];
			edge.Container.Should().Be(route.Container);
			var section = NotNull(edge.Sections).Single();
			ElkPoint[] points = [section.StartPoint, .. NotNull(section.BendPoints), section.EndPoint];
			VerifyEquivalent(points.Select(p => (p.X, p.Y)).ToList(), route.Points.Select(p => (p.X, p.Y)).ToList());
			var labels = edge.Labels ?? [];
			labels.Should().HaveCount(route.Labels.Count);
			for (var i = 0; i < labels.Count; i++)
			{
				(labels[i].X, labels[i].Y, labels[i].Width, labels[i].Height).Should().Be((route.Labels[i].X, route.Labels[i].Y, route.Labels[i].Width, route.Labels[i].Height));
			}
		}

		graph.Edges![0].Labels![0].X.Should().NotBeNull();
	}

	[VerifyTest]
	public void GivesTheSameLayoutWithATokenAndWithAScratchAndACheck()
	{
		using var source = new CancellationTokenSource();
		var withToken = Graph();
		var withScratch = Graph();
		var ticks = 0;

		RrkElkEngine.Instance.Layout(withToken, source.Token);
		((IElkScratchLayoutEngine)RrkElkEngine.Instance).Layout(withScratch, new DagreScratch(), new LayoutCheck(() => ticks++));

		Dump(withScratch).Should().Be(Dump(withToken));
		ticks.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void ReadsTheOptionsMermaidSetsOnTheGraph()
	{
		var input = RrkElkEngine.Input(Graph());

		var root = input.Root;
		root.Graph!.Direction.Should().Be(LayeredDirection.Right);
		root.Graph!.SpacingBase.Should().Be(30);
		root.Graph!.NodeNode.Should().Be(45);
		root.Graph!.PortsSurrounding.Should().Be(12);
		var group = root.Children[1];
		group.Graph!.Direction.Should().Be(LayeredDirection.Right);
		group.Graph!.SpacingBase.Should().Be(20);
		group.Graph!.Padding.Should().Be(new LayeredPadding(24, 8, 24, 24));
		group.Graph!.Header.Should().Be((30.0, 10.0));
		root.Children[0].FirstLayer.Should().BeTrue();
		root.Children[0].Graph.Should().BeNull();
		var label = input.Edges[0].Labels.Single();
		(label.Placement, label.Inline, label.Blank).Should().Be((LabelPlacement.Center, true, false));
		var blank = input.Edges[1].Labels.Single();
		(blank.Placement, blank.Blank).Should().Be((LabelPlacement.Tail, true));
	}

	[VerifyTest]
	public void ReadsTheOptionsOfABox()
	{
		var graph = new ElkNode
		{
			Id = "root",
			LayoutOptions = new Dictionary<string, string> { ["elk.algorithm"] = "elk.box", ["elk.aspectRatio"] = "1.6", ["elk.expandNodes"] = "true", ["elk.contentAlignment"] = "[H_CENTER, V_TOP]" },
			Children = [new ElkNode { Id = "a", Width = 10, Height = 10 }],
		};

		var box = (LayeredBoxOptions)RrkElkEngine.Input(graph).Root.Graph!;

		(box.AspectRatio, box.ExpandNodes, box.ContentAlignment).Should().Be((1.6, true, LayeredContentAlignment.HCenter | LayeredContentAlignment.VTop));
	}

	[VerifyTest]
	public void RefusesAnEdgeOfTwoSources()
	{
		var graph = Graph();
		graph.Edges![0].Sources = ["a", "b"];

		var thrown = Throws<ElkLayoutException>(() => RrkElkEngine.Instance.Layout(graph));

		thrown.Message.Should().Be("The edge 'e1' has 2 sources and 1 targets.");
	}

	[VerifyTest]
	public void RefusesAnEdgeToANodeTheGraphLacks()
	{
		var graph = Graph();
		graph.Edges![0].Targets = ["nowhere"];

		var thrown = Throws<ElkLayoutException>(() => RrkElkEngine.Instance.Layout(graph));

		thrown.Message.Should().Be("The edge 'e1' ends on a node the graph lacks.");
	}

	[VerifyTest]
	public void RefusesTwoEdgesOfOneId()
	{
		var graph = Graph();
		graph.Edges![2].Id = "e1";

		var thrown = Throws<ElkLayoutException>(() => RrkElkEngine.Instance.Layout(graph));

		thrown.Message.Should().Be("Two edges have the id 'e1'.");
	}

	[VerifyTest]
	public void RefusesTwoNodesOfOneIdAndANodeTwiceInTheTree()
	{
		var twoIds = Graph();
		twoIds.Children![0].Id = "c";
		var twice = Graph();
		twice.Children![1].Children![1] = twice.Children![0];

		Throws<ElkLayoutException>(() => RrkElkEngine.Instance.Layout(twoIds)).Message.Should().Be("Two nodes have the id 'c'.");
		Throws<ElkLayoutException>(() => RrkElkEngine.Instance.Layout(twice)).Message.Should().Be("The node 'a' appears twice in the tree.");
	}

	[VerifyTest]
	public void ACancelledTokenStopsTheLayout()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();

		var thrown = Throws<OperationCanceledException>(() => RrkElkEngine.Instance.Layout(Graph(), source.Token));

		thrown.CancellationToken.Should().Be(source.Token);
	}

	/// <summary>A graph as mermaid.js's ELK glue builds it: a node, a group with a title and two nodes, and labelled edges on the root.</summary>
	private static ElkNode Graph() => new()
	{
		Id = "root",
		LayoutOptions = new Dictionary<string, string>
		{
			["elk.direction"] = "RIGHT",
			["spacing.baseValue"] = "30",
			["spacing.nodeNode"] = "45",
			["elk.spacing.portsSurrounding"] = "[top=12,left=12,bottom=12,right=12]",
		},
		Children =
		[
			new ElkNode { Id = "a", Width = 40, Height = 20, LayoutOptions = new Dictionary<string, string> { ["elk.layered.layering.layerConstraint"] = "FIRST" } },
			new ElkNode
			{
				Id = "g",
				LayoutOptions = new Dictionary<string, string> { ["elk.padding"] = "[top=24,left=8,bottom=24,right=24]", ["nodeLabels.placement"] = "[H_CENTER, V_TOP, INSIDE]" },
				Labels = [new ElkLabel { Text = "Group", Width = 30, Height = 10 }],
				Children =
				[
					new ElkNode { Id = "b", Width = 50, Height = 30 },
					new ElkNode { Id = "c", Width = 30, Height = 30 },
				],
			},
		],
		Edges =
		[
			new ElkEdge
			{
				Id = "e1",
				Sources = ["a"],
				Targets = ["b"],
				Labels = [new ElkLabel { Text = "go", Width = 16, Height = 12, LayoutOptions = new Dictionary<string, string> { ["edgeLabels.inline"] = "true" } }],
			},
			new ElkEdge
			{
				Id = "e2",
				Sources = ["b"],
				Targets = ["c"],
				Labels = [new ElkLabel { Text = " ", Width = 0, Height = 0, LayoutOptions = new Dictionary<string, string> { ["edgeLabels.placement"] = "TAIL" } }],
			},
			new ElkEdge { Id = "e3", Sources = ["a"], Targets = ["c"] },
		],
	};

	private static string Dump(ElkNode graph)
	{
		var text = new System.Text.StringBuilder();
		var pending = new Stack<ElkNode>([graph]);
		while (pending.TryPop(out var node))
		{
			text.Append($"{node.Id} {node.X} {node.Y} {node.Width} {node.Height}\n");
			foreach (var child in node.Children ?? [])
			{
				pending.Push(child);
			}
		}

		foreach (var edge in graph.Edges!)
		{
			text.Append($"{edge.Id} {edge.Container}");
			foreach (var section in edge.Sections ?? [])
			{
				text.Append($" ({section.StartPoint}) {string.Join(' ', section.BendPoints ?? [])} ({section.EndPoint})");
			}

			foreach (var label in edge.Labels ?? [])
			{
				text.Append($" [{label.X} {label.Y} {label.Width} {label.Height}]");
			}

			text.Append('\n');
		}

		return text.ToString();
	}
}
