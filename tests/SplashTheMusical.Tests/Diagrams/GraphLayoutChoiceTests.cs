using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

public class GraphLayoutChoiceTests
{
	private const string Body = "flowchart TD\n  A -->|go| B\n  subgraph S\n    direction LR\n    C --> D\n  end\n  B --> S\n";

	[Test]
	public void ElkGoesToTheLayeredEngine()
	{
		var choice = GraphLayoutChoice.For("elk", new ElkConfig());

		Verify(() => choice.Engine == GraphLayoutEngine.Layered);
		Verify(() => choice.Warning == null);
	}

	[Test]
	public void TheDefaultConfigGoesToTheLayeredEngine()
	{
		var choice = GraphLayoutChoice.For(new MermaidConfig());

		Verify(() => choice.Engine == GraphLayoutEngine.Layered);
	}

	[Test]
	public void DagreGoesToTheDagrePortWithoutAWarning()
	{
		var choice = GraphLayoutChoice.For("dagre", new ElkConfig());

		Verify(() => choice.Engine == GraphLayoutEngine.Dagre);
		Verify(() => choice.Warning == null);
	}

	[Test]
	[Arguments("elk.stress")]
	[Arguments("elk.box")]
	[Arguments("swimlane")]
	[Arguments("cose-bilkent")]
	public void ARegisteredLayoutSTMLacksGoesToTheDagrePortWithAWarning(string layout)
	{
		var choice = GraphLayoutChoice.For(layout, new ElkConfig());

		Verify(() => choice.Engine == GraphLayoutEngine.Dagre);
		Verify(() => choice.Warning == $"STM does not have the layout {layout}, so the diagram is laid out with dagre.");
	}

	[Test]
	public void AnUnknownLayoutGoesToTheDagrePortWithMermaidsWarning()
	{
		var choice = GraphLayoutChoice.For("sideways", new ElkConfig());

		Verify(() => choice.Engine == GraphLayoutEngine.Dagre);
		Verify(() => choice.Warning == "Layout algorithm sideways is not registered. Using dagre as fallback.");
	}

	[Test]
	public void AnElkOptionOutsideTheScopeGoesToTheDagrePortAndIsNamed()
	{
		Verify(() => GraphLayoutChoice.OutOfScope(new ElkConfig { MergeEdges = true }) == "mergeEdges=true");
		Verify(() => GraphLayoutChoice.OutOfScope(new ElkConfig { Preset = "legacy" }) == "preset=legacy");
		Verify(() => GraphLayoutChoice.OutOfScope(new ElkConfig { NodePlacementStrategy = "LINEAR_SEGMENTS" }) == "nodePlacementStrategy=LINEAR_SEGMENTS");
		Verify(() => GraphLayoutChoice.OutOfScope(new ElkConfig { ConsiderModelOrder = "NONE" }) == "considerModelOrder=NONE");
		var choice = GraphLayoutChoice.For("elk", new ElkConfig { CycleBreakingStrategy = "GREEDY" });
		Verify(() => choice.Engine == GraphLayoutEngine.Dagre);
		Verify(() => choice.Warning!.Contains("cycleBreakingStrategy=GREEDY", StringComparison.Ordinal));
	}

	[Test]
	public void TheDefaultPresetSpelledOutAndAnUnknownPresetStayInScope()
	{
		Verify(() => GraphLayoutChoice.OutOfScope(new ElkConfig()) == null);
		Verify(() => GraphLayoutChoice.OutOfScope(new ElkConfig { Preset = "nonsense" }) == null);
		Verify(() => GraphLayoutChoice.OutOfScope(new ElkConfig { NodePlacementStrategy = "BRANDES_KOEPF", NodePlacementAlignment = "BALANCED", CycleBreakingStrategy = "DEPTH_FIRST", LayeringStrategy = "NETWORK_SIMPLEX" }) == null);
	}

	[Test]
	public void AFlowchartAtTheDefaultConfigIsLaidOutByTheEngine()
	{
		var (layout, diagnostics) = Layout(Body);

		Verify(() => layout.DagreInputs.Count == 0);
		Verify(() => diagnostics.Count == 0);
	}

	[Test]
	public void AFlowchartWithLayoutDagreIsLaidOutByTheDagrePort()
	{
		var (layout, diagnostics) = Layout("---\nconfig:\n  layout: dagre\n---\n" + Body);

		Verify(() => layout.DagreInputs.Count > 0);
		Verify(() => diagnostics.Count == 0);
	}

	[Test]
	public void AFlowchartWithAnUnknownLayoutIsLaidOutByTheDagrePortWithAWarning()
	{
		var (layout, diagnostics) = Layout("---\nconfig:\n  layout: sideways\n---\n" + Body);

		Verify(() => layout.DagreInputs.Count > 0);
		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Severity == DiagnosticSeverity.Warning);
		Verify(() => diagnostics[0].Message == "Layout algorithm sideways is not registered. Using dagre as fallback.");
	}

	[Test]
	public void ARenderReportsTheWarningInItsDiagnostics()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		Mermaid.Default.RenderSvg("---\nconfig:\n  layout: elk.force\n---\n" + Body, new RenderOptions { Diagnostics = diagnostics });

		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "STM does not have the layout elk.force, so the diagram is laid out with dagre.");
	}

	[Test]
	public void FlowchartElkUsesTheEngineWhateverTheLayout()
	{
		var (layout, diagnostics) = Layout("---\nconfig:\n  layout: dagre\n---\nflowchart-elk TD\n  A --> B\n");

		Verify(() => layout.DagreInputs.Count == 0);
		Verify(() => diagnostics.Count == 0);
	}

	[Test]
	public void TheEngineInputReadsTheGlueOptions()
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(Body);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		var input = FlowchartElk.EngineInput(new FlowchartModule().ElkInput(document, context));

		var root = input.Root;
		Verify(() => root.Graph!.Direction == LayeredDirection.Down);
		Verify(() => root.Graph!.SpacingBase == 40);
		Verify(() => root.Graph!.PortsSurrounding == 12);
		var group = root.Children.Single(n => n.Id == "S");
		Verify(() => group.Graph!.Direction == LayeredDirection.Right);
		Verify(() => group.Graph!.SpacingBase == 24);
		Verify(() => group.Graph!.NodeNode == 50);
		Verify(() => group.Graph!.EdgeEdge == 20);
		Verify(() => group.Graph!.EdgeNodeBetweenLayers == 30);
		Verify(() => group.Graph!.Padding == new LayeredPadding(24, 24, 24, 24));
		Verify(() => group.Graph!.MinimumSize!.Value.Width > 0);
		Verify(() => group.Graph!.Header != null);
		var edge = input.Edges.Single(e => e.Source == "A");
		Verify(() => edge.Labels.Length == 1);
		Verify(() => edge.Labels[0].Placement == LabelPlacement.Center);
		Verify(() => edge.Labels[0].Inline);
	}

	private static (FlowchartLayout Layout, List<MermaidDiagnostic> Diagnostics) Layout(string source)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, diagnostics: diagnostics) { RecordDagreInputs = true };
		return (new FlowchartModule(document.DiagramType).Layout(document, context), diagnostics);
	}
}
