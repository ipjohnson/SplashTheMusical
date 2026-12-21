using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The config's <c>dread</c> block, <see cref="DreadConfig"/>, which STM's own layouts read.</summary>
public class DreadConfigTests
{
	/// <summary>Two edges leave a and pass the same two ranks, so they can share a line.</summary>
	private const string FanOut = """
		flowchart LR
		  a --> b --> c --> d --> e
		  a --> d
		  a --> e
		""";

	private const string Grouped = """
		flowchart LR
		  a --> b
		  subgraph g [Group]
		    b --> c
		  end
		  c --> d
		""";

	[VerifyTest]
	public void TheFrontMatterSetsTheBlock()
	{
		var dread = Lay(Front("dread", "    compaction: 0.5\n    levels:\n      margin: 30\n      strip: 4\n") + FanOut).Dread;

		NotNull(dread);
		dread.Compaction.Should().Be(0.5);
		dread.Levels.Margin.Should().Be(30);
		dread.Levels.Strip.Should().Be(4);
	}

	[VerifyTest]
	public void ADiagramWithoutTheBlockSetsNothing()
	{
		var dread = Lay("---\nconfig:\n  layout: dread\n---\n" + FanOut).Dread;

		NotNull(dread);
		dread.Compaction.Should().BeNull();
		dread.Levels.Margin.Should().BeNull();
		dread.Levels.Strip.Should().BeNull();
	}

	[VerifyTest]
	public void AValueOfAnotherTypeReadsAsNull()
	{
		var dread = Lay(Front("dread", "    compaction: much\n    levels: 3\n") + FanOut).Dread;

		NotNull(dread);
		dread.Compaction.Should().BeNull();
		dread.Levels.Margin.Should().BeNull();
	}

	[VerifyTest]
	public void TheSiteConfigSetsTheBlockAndALockedKeyKeepsIt()
	{
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
		{
			["dread"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["compaction"] = MermaidValue.FromNumber(1) }),
		});
		var source = Front("dread", "    compaction: 0.25\n") + FanOut;

		var open = Lay(source, new MermaidOptions { SiteConfig = site }).Dread;
		var locked = Lay(source, new MermaidOptions { SiteConfig = site, LockedKeys = ["dread"] }).Dread;

		NotNull(open);
		NotNull(locked);
		open.Compaction.Should().Be(0.25);
		locked.Compaction.Should().Be(1);
	}

	[VerifyTest]
	public void CompactionLetsEdgesThatLeaveOneNodeShareALine()
	{
		var apart = Lay(Front("dread", "    compaction: 0\n") + FanOut);
		var shared = Lay(Front("dread", "    compaction: 1\n") + FanOut);
		var over = Lay(Front("dread", "    compaction: 7\n") + FanOut);

		Starts(apart).Should().Be(3);
		Starts(shared).Should().BeLessThan(3);
		Starts(over).Should().Be(Starts(shared));
	}

	[VerifyTest]
	public void TheLevelsMarginWidensTheDrawing()
	{
		var narrow = Lay(Front("dread.levels", "    levels:\n      margin: 0\n") + Grouped);
		var usual = Lay("---\nconfig:\n  layout: dread.levels\n---\n" + Grouped);
		var wide = Lay(Front("dread.levels", "    levels:\n      margin: 60\n") + Grouped);
		var refused = Lay(Front("dread.levels", "    levels:\n      margin: -5\n") + Grouped);

		narrow.Width.Should().BeLessThan(usual.Width);
		wide.Width.Should().BeGreaterThan(usual.Width);
		refused.Width.Should().Be(usual.Width);
	}

	[VerifyTest]
	public void TheLevelsStripWidensAGroupWithEdgesAcrossItsFrame()
	{
		var usual = Lay("---\nconfig:\n  layout: dread.levels\n---\n" + Grouped);
		var wide = Lay(Front("dread.levels", "    levels:\n      strip: 50\n") + Grouped);

		wide.Groups[0].Width.Should().BeGreaterThan(usual.Groups[0].Width);
	}

	private static string Front(string layout, string block) => $"---\nconfig:\n  layout: {layout}\n  dread:\n{block}---\n";

	/// <summary>The places where the edges that leave node a start, which fall as the edges share a line.</summary>
	private static int Starts(LayoutGraph graph)
	{
		var a = graph.Nodes.FindIndex(node => node.Id == "a");
		var starts = new HashSet<LayoutPoint>();
		foreach (var edge in graph.Edges)
		{
			if (edge.Source == a)
			{
				starts.Add(edge.Points[0]);
			}
		}

		return starts.Count;
	}

	private static LayoutGraph Lay(string source, MermaidOptions? options = null)
	{
		var recorder = new Recorder(source.Contains("dread.levels", StringComparison.Ordinal));
		new Mermaid(options ?? new MermaidOptions(), layoutEngines: [recorder]).RenderSvg(source, new RenderOptions { Limits = ResourceLimits.Unlimited });
		return Single(recorder.Graphs);
	}

	private sealed class Recorder(bool levels) : ILayoutEngine
	{
		public List<LayoutGraph> Graphs { get; } = [];

		public string Name => levels ? GraphLayoutChoice.DreadLevels : GraphLayoutChoice.Dread;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Graphs.Add(graph);
			if (levels)
			{
				DreadLevelsEngine.Instance.Layout(graph, cancellationToken);
			}
			else
			{
				DreadLayoutEngine.Instance.Layout(graph, cancellationToken);
			}
		}
	}
}
