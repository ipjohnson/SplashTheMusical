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

	// A node whose side has room for three ends side by side, so sharing one place there shows.
	private const string WideFanOut = """
		flowchart TB
		  a[a node with a name long enough for three ends] --> b
		  a --> c
		  a --> d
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
		var dread = Config(Front("dread", "    compaction: 0.5\n    levels:\n      margin: 30\n      strip: 4\n") + FanOut).Dread;

		dread.Compaction.Should().Be(0.5);
		dread.Levels.Margin.Should().Be(30);
		dread.Levels.Strip.Should().Be(4);
	}

	[VerifyTest]
	public void ADiagramWithoutTheBlockHasTheOneThatSetsNothing()
	{
		var dread = Config("---\nconfig:\n  layout: dread\n---\n" + FanOut).Dread;

		ReferenceEquals(dread, DreadConfig.Default).Should().BeTrue();
		dread.Compaction.Should().BeNull();
		dread.Levels.Margin.Should().BeNull();
		dread.Levels.Strip.Should().BeNull();
	}

	[VerifyTest]
	public void AValueOfAnotherTypeReadsAsNull()
	{
		var dread = Config(Front("dread", "    compaction: much\n    levels: 3\n") + FanOut).Dread;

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
		var apart = Mermaid.Default.RenderSvg(Front("dread", "    compaction: 0\n") + WideFanOut);
		var shared = Mermaid.Default.RenderSvg(Front("dread", "    compaction: 1\n") + WideFanOut);
		var source = Front("dread", "    compaction: 0\n") + WideFanOut;

		var sited = new Mermaid(new MermaidOptions { SiteConfig = site }).RenderSvg("---\nconfig:\n  layout: dread\n---\n" + WideFanOut);
		var open = new Mermaid(new MermaidOptions { SiteConfig = site }).RenderSvg(source);
		var locked = new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["dread"] }).RenderSvg(source);

		shared.Should().NotBe(apart);
		sited.Should().Be(shared);
		open.Should().Be(apart);
		locked.Should().Be(shared);
	}

	[VerifyTest]
	public void CompactionLetsEdgesThatLeaveOneNodeShareALine()
	{
		var none = Lay("---\nconfig:\n  layout: dread\n---\n" + FanOut, null);
		var apart = Lay("---\nconfig:\n  layout: dread\n---\n" + FanOut, new DreadConfig { Compaction = 0 });
		var shared = Lay("---\nconfig:\n  layout: dread\n---\n" + FanOut, new DreadConfig { Compaction = 1 });
		var over = Lay("---\nconfig:\n  layout: dread\n---\n" + FanOut, new DreadConfig { Compaction = 7 });
		var under = Lay("---\nconfig:\n  layout: dread\n---\n" + FanOut, new DreadConfig { Compaction = -1 });

		Starts(none).Should().Be(3);
		Starts(apart).Should().Be(3);
		Starts(shared).Should().BeLessThan(3);
		Starts(over).Should().Be(Starts(shared));
		Starts(under).Should().Be(3);
	}

	[VerifyTest]
	public void TheLevelsMarginWidensTheDrawing()
	{
		var source = "---\nconfig:\n  layout: dread.levels\n---\n" + Grouped;
		var narrow = Lay(source, new DreadConfig { Levels = new DreadLevelsConfig { Margin = 0 } });
		var usual = Lay(source, null);
		var wide = Lay(source, new DreadConfig { Levels = new DreadLevelsConfig { Margin = 60 } });
		var refused = Lay(source, new DreadConfig { Levels = new DreadLevelsConfig { Margin = -5 } });

		narrow.Width.Should().BeLessThan(usual.Width);
		wide.Width.Should().BeGreaterThan(usual.Width);
		refused.Width.Should().Be(usual.Width);
	}

	[VerifyTest]
	public void TheLevelsStripWidensAGroupWithEdgesAcrossItsFrame()
	{
		var source = "---\nconfig:\n  layout: dread.levels\n---\n" + Grouped;
		var usual = Lay(source, null);
		var wide = Lay(source, new DreadConfig { Levels = new DreadLevelsConfig { Strip = 50 } });

		wide.Groups[0].Width.Should().BeGreaterThan(usual.Groups[0].Width);
	}

	[VerifyTest]
	public void TheBlockReachesTheLevelsLayoutThroughTheCore()
	{
		var usual = Mermaid.Default.RenderSvg("---\nconfig:\n  layout: dread.levels\n---\n" + Grouped);
		var wide = Mermaid.Default.RenderSvg(Front("dread.levels", "    levels:\n      margin: 60\n") + Grouped);

		wide.Should().NotBe(usual);
	}

	private static string Front(string layout, string block) => $"---\nconfig:\n  layout: {layout}\n  dread:\n{block}---\n";

	private static MermaidConfig Config(string source)
	{
		var document = Mermaid.Default.Parse(source);
		return MermaidConfig.Resolve(null, document, document.DiagramType);
	}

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

	/// <summary>Lays <paramref name="source"/> out with the engine its layout names, given <paramref name="dread"/> as the core gives it the config's block.</summary>
	private static LayoutGraph Lay(string source, DreadConfig? dread)
	{
		var recorder = new Recorder(source.Contains("dread.levels", StringComparison.Ordinal), dread);
		new Mermaid(layoutEngines: [recorder]).RenderSvg(source, new RenderOptions { Limits = ResourceLimits.Unlimited });
		return Single(recorder.Graphs);
	}

	private sealed class Recorder(bool levels, DreadConfig? dread) : ILayoutEngine
	{
		public List<LayoutGraph> Graphs { get; } = [];

		public string Name => levels ? GraphLayoutChoice.DreadLevels : GraphLayoutChoice.Dread;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Graphs.Add(graph);
			if (levels)
			{
				DreadLevelsEngine.Instance.LayoutWith(graph, dread, null, cancellationToken);
			}
			else
			{
				DreadLayoutEngine.Instance.LayoutWith(graph, null, dread, cancellationToken);
			}
		}
	}
}
