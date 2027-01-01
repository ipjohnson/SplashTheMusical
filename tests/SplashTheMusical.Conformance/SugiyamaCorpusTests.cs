using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.Sugiyama;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Every flowchart, state, class, ER, requirement and agentflow case STM draws, laid out with <c>layout: sugiyama</c>: without an
/// exception, inside <see cref="ResourceLimits.Default"/>'s deadline, with no two node boxes overlapping, and to the same
/// SVG twice. The layout claims no parity with mermaid.js, so nothing is compared with the oracle.
/// </summary>
public class SugiyamaCorpusTests
{
	/// <summary>How far two node boxes may reach into each other, for rounding.</summary>
	private const double OverlapTolerance = 0.5;

	private static readonly MermaidValue SugiyamaSite = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["startOnLoad"] = MermaidValue.False,
		["securityLevel"] = MermaidValue.FromString("strict"),
		["layout"] = MermaidValue.FromString(SugiyamaLayoutEngine.LayoutName),
	});

	[VerifyTest]
	[Trait("Category", "Deadline")]
	[Row("flowchart")]
	[Row("state")]
	[Row("class")]
	[Row("er")]
	[Row("requirement")]
	[Row("agentflow")]
	public void EveryCaseLaysOutWithSugiyama(string type)
	{
		var builtIn = new Mermaid(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, SiteConfig = StmFactsProvider.OracleSite, Limits = ResourceLimits.Unlimited });
		var engine = new CheckedSugiyama();
		// A case's own layout key would choose another engine, so the site config locks it.
		var sugiyama = new Mermaid(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, SiteConfig = SugiyamaSite, LockedKeys = ["layout"], Limits = ResourceLimits.Default }, layoutEngines: [engine]);
		var problems = new List<string>();
		var drawn = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith(type + "/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (!builtIn.TryParse(source, out var document, out _))
			{
				continue;
			}

			try
			{
				builtIn.RenderSvg(document!);
			}
			catch (MermaidParseException)
			{
				continue;
			}

			drawn++;
			engine.Start(name);
			try
			{
				var first = sugiyama.RenderSvg(document!);
				var calls = engine.Calls;
				var second = sugiyama.RenderSvg(document!);
				if (first != second)
				{
					problems.Add($"{name}: two renders differ");
				}

				// flowchart-elk's detector sets layout over the site config, as mermaid.js's does.
				if (calls == 0 && document!.DiagramType != "flowchart-elk")
				{
					problems.Add($"{name}: not laid out with sugiyama");
				}
			}
			catch (Exception exception)
			{
				problems.Add($"{name}: {exception.GetType().Name}: {exception.Message}");
			}

			problems.AddRange(engine.Problems);
		}

		drawn.Should().BeGreaterThan(50);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>The layout <c>sugiyama</c>, which notes each case's node boxes that overlap.</summary>
	private sealed class CheckedSugiyama : ILayoutEngine
	{
		private readonly SugiyamaLayoutEngine _engine = new();

		private string _case = "";

		public string Name => _engine.Name;

		public int Calls { get; private set; }

		public List<string> Problems { get; } = [];

		public void Start(string name)
		{
			_case = name;
			Calls = 0;
			Problems.Clear();
		}

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Calls++;
			_engine.Layout(graph, cancellationToken);
			var nodes = graph.Nodes;
			for (var i = 0; i < nodes.Count; i++)
			{
				for (var j = i + 1; j < nodes.Count; j++)
				{
					var (a, b) = (nodes[i], nodes[j]);
					var across = Math.Min(a.X + (a.Width / 2), b.X + (b.Width / 2)) - Math.Max(a.X - (a.Width / 2), b.X - (b.Width / 2));
					var down = Math.Min(a.Y + (a.Height / 2), b.Y + (b.Height / 2)) - Math.Max(a.Y - (a.Height / 2), b.Y - (b.Height / 2));
					if (across > OverlapTolerance && down > OverlapTolerance)
					{
						Problems.Add($"{_case}: the boxes of {a.Id} and {b.Id} overlap by {across:0.##} by {down:0.##}");
					}
				}
			}
		}
	}
}
