using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// Which groups a flowchart draws collapsed: the source's <c>view: collapsed</c>, the config's <c>dread.collapse</c>
/// block, a host's <see cref="RenderOptions.CollapsedGroups"/>, and <see cref="Mermaid.Groups(string, RenderOptions?)"/>.
/// </summary>
public class DreadCollapseTests
{
	private const string Nested = """
		flowchart LR
		  a --> b
		  subgraph outer [Outer]
		    b --> c
		    subgraph inner [Inner]
		      c --> d
		    end
		  end
		  subgraph other [Other]
		    e --> f
		  end
		  d --> e

		""";

	[VerifyTest]
	public void TheSourceCollapsesAGroup()
	{
		var graph = Lay(Front("") + Nested + "  outer@{ view: collapsed }\n");

		VerifyEquivalent(Closed(graph), new HashSet<string> { "outer" });
		VerifyEquivalent(Open(graph), new HashSet<string> { "other" });
	}

	[VerifyTest]
	public void AHostsGroupsReplaceTheSources()
	{
		var source = Front("") + Nested + "  outer@{ view: collapsed }\n";

		var named = Lay(source, new RenderOptions { CollapsedGroups = ["other", "inner", "nothing"] });
		var none = Lay(source, new RenderOptions { CollapsedGroups = [] });

		VerifyEquivalent(Closed(named), new HashSet<string> { "other", "inner" });
		VerifyEquivalent(Open(named), new HashSet<string> { "outer" });
		Closed(none).Should().BeEmpty();
		VerifyEquivalent(Open(none), new HashSet<string> { "outer", "inner", "other" });
	}

	[VerifyTest]
	[Row(1, "outer,other", "")]
	[Row(2, "inner", "outer,other")]
	[Row(3, "", "outer,inner,other")]
	public void TheConfigCollapsesGroupsFromADepth(int depth, string closed, string open)
	{
		var graph = Lay(Front($"  dread:\n    collapse:\n      depth: {depth}\n") + Nested);

		VerifyEquivalent(Closed(graph), Ids(closed));
		VerifyEquivalent(Open(graph), Ids(open));
	}

	[VerifyTest]
	public void TheConfigCollapsesOnlyADiagramOverANumberOfNodes()
	{
		var small = Lay(Front("  dread:\n    collapse:\n      over: 6\n") + Nested);
		var large = Lay(Front("  dread:\n    collapse:\n      over: 5\n") + Nested);

		Closed(small).Should().BeEmpty();
		VerifyEquivalent(Closed(large), new HashSet<string> { "outer", "other" });
	}

	[VerifyTest]
	public void AGroupTheSourceExpandsStaysOpen()
	{
		var graph = Lay(Front("  dread:\n    collapse:\n      depth: 1\n") + Nested + "  other@{ view: expanded }\n");

		VerifyEquivalent(Closed(graph), new HashSet<string> { "outer" });
		VerifyEquivalent(Open(graph), new HashSet<string> { "other" });
	}

	[VerifyTest]
	public void ADiagramWithoutTheBlockCollapsesNothing()
	{
		var graph = Lay(Front("") + Nested);

		Closed(graph).Should().BeEmpty();
	}

	[VerifyTest]
	public void GroupsGivesEachGroupAndWhetherARenderCollapsesIt()
	{
		var source = Front("  dread:\n    collapse:\n      depth: 2\n") + Nested;

		var groups = Mermaid.Default.Groups(source);
		var hosted = Mermaid.Default.Groups(source, new RenderOptions { CollapsedGroups = ["other"] });

		VerifyEquivalent(
			groups.ToHashSet(),
			new HashSet<DiagramGroup>
			{
				new("outer", "Outer", null, 1, 3, false),
				new("inner", "Inner", "outer", 2, 2, true),
				new("other", "Other", null, 1, 2, false),
			});
		Single(hosted, group => group.Collapsed).Id.Should().Be("other");
	}

	[VerifyTest]
	public void ADiagramOfAnotherTypeHasNoGroups()
	{
		Mermaid.Default.Groups("stateDiagram-v2\n  state Busy {\n    Working --> Done\n  }\n").Should().BeEmpty();
	}

	private static string Front(string block) => $"---\nconfig:\n  layout: dread\n{block}---\n";

	private static HashSet<string> Ids(string list) => [.. list.Split(',', StringSplitOptions.RemoveEmptyEntries)];

	/// <summary>The ids of the groups that are drawn as one node, which is how a collapsed group reaches the layout.</summary>
	private static HashSet<string> Closed(LayoutGraph graph)
	{
		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in graph.Nodes)
		{
			if (node.Id is "outer" or "inner" or "other")
			{
				ids.Add(node.Id);
			}
		}

		return ids;
	}

	private static HashSet<string> Open(LayoutGraph graph)
	{
		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var group in graph.Groups)
		{
			ids.Add(group.Id);
		}

		return ids;
	}

	private static LayoutGraph Lay(string source, RenderOptions? options = null)
	{
		var recorder = new Recorder();
		new Mermaid(layoutEngines: [recorder]).RenderSvg(source, (options ?? new RenderOptions()) with { Limits = ResourceLimits.Unlimited });
		return Single(recorder.Graphs);
	}

	private sealed class Recorder : ILayoutEngine
	{
		public List<LayoutGraph> Graphs { get; } = [];

		public string Name => GraphLayoutChoice.Dread;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Graphs.Add(graph);
			DreadLayoutEngine.Instance.Layout(graph, cancellationToken);
		}
	}
}
