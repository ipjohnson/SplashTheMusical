using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

public class GraphLayoutChoiceTests
{
	private const string Body = "flowchart TD\n  A -->|go| B\n  subgraph S\n    direction LR\n    C --> D\n  end\n  B --> S\n";

	[VerifyTest]
	public void ElkGoesToTheLayeredEngine()
	{
		var choice = GraphLayoutChoice.For("elk", new ElkConfig());

		choice.Engine.Should().Be(GraphLayoutEngine.Layered);
		choice.Warning.Should().BeNull();
	}

	[VerifyTest]
	public void TheDefaultConfigGoesToTheLayeredEngine()
	{
		var choice = GraphLayoutChoice.For(new MermaidConfig());

		choice.Engine.Should().Be(GraphLayoutEngine.Layered);
	}

	[VerifyTest]
	public void DagreGoesToTheDagrePortWithoutAWarning()
	{
		var choice = GraphLayoutChoice.For("dagre", new ElkConfig());

		choice.Engine.Should().Be(GraphLayoutEngine.Dagre);
		choice.Warning.Should().BeNull();
	}

	[VerifyTest]
	public void ElkBoxGoesToTheLayeredEngine()
	{
		var choice = GraphLayoutChoice.For("elk.box", new ElkConfig());

		choice.Engine.Should().Be(GraphLayoutEngine.Layered);
		choice.Warning.Should().BeNull();
	}

	[VerifyTest]
	[Row("elk.stress")]
	[Row("elk.rectpacking")]
	[Row("swimlane")]
	[Row("cose-bilkent")]
	public void ARegisteredLayoutSTMLacksGoesToTheDagrePortWithAWarning(string layout)
	{
		var choice = GraphLayoutChoice.For(layout, new ElkConfig());

		choice.Engine.Should().Be(GraphLayoutEngine.Dagre);
		choice.Warning.Should().Be($"STM does not have the layout {layout}, so the diagram is laid out with dagre.");
	}

	[VerifyTest]
	public void AnUnknownLayoutGoesToTheDagrePortWithMermaidsWarning()
	{
		var choice = GraphLayoutChoice.For("sideways", new ElkConfig());

		choice.Engine.Should().Be(GraphLayoutEngine.Dagre);
		choice.Warning.Should().Be("Layout algorithm sideways is not registered. Using dagre as fallback.");
	}

	[VerifyTest]
	public void AnElkOptionOutsideTheScopeGoesToTheDagrePortAndIsNamed()
	{
		GraphLayoutChoice.OutOfScope(new ElkConfig { MergeEdges = true }).Should().Be("mergeEdges=true");
		GraphLayoutChoice.OutOfScope(new ElkConfig { Preset = "legacy" }).Should().Be("preset=legacy");
		GraphLayoutChoice.OutOfScope(new ElkConfig { NodePlacementStrategy = "LINEAR_SEGMENTS" }).Should().Be("nodePlacementStrategy=LINEAR_SEGMENTS");
		GraphLayoutChoice.OutOfScope(new ElkConfig { ConsiderModelOrder = "NONE" }).Should().Be("considerModelOrder=NONE");
		var choice = GraphLayoutChoice.For("elk", new ElkConfig { CycleBreakingStrategy = "GREEDY" });
		choice.Engine.Should().Be(GraphLayoutEngine.Dagre);
		choice.Warning!.Should().Contain("cycleBreakingStrategy=GREEDY");
	}

	[VerifyTest]
	public void TheDefaultPresetSpelledOutAndAnUnknownPresetStayInScope()
	{
		GraphLayoutChoice.OutOfScope(new ElkConfig()).Should().BeNull();
		GraphLayoutChoice.OutOfScope(new ElkConfig { Preset = "nonsense" }).Should().BeNull();
		GraphLayoutChoice.OutOfScope(new ElkConfig { NodePlacementStrategy = "BRANDES_KOEPF", NodePlacementAlignment = "BALANCED", CycleBreakingStrategy = "DEPTH_FIRST", LayeringStrategy = "NETWORK_SIMPLEX" }).Should().BeNull();
	}

	[VerifyTest]
	public void AFlowchartAtTheDefaultConfigIsLaidOutByTheEngine()
	{
		var engine = new ColumnElkEngine();
		var (layout, diagnostics) = Layout(Body, engine);

		layout.DagreInputs.Should().BeEmpty();
		diagnostics.Should().BeEmpty();
		engine.Calls.Should().Be(1);
	}

	[VerifyTest]
	public void AFlowchartAtTheDefaultConfigWithoutAnEngineIsLaidOutByDeathRattleDazzle()
	{
		var (layout, diagnostics) = Layout(Body);

		layout.DagreInputs.Should().BeEmpty();
		diagnostics.Should().BeEmpty();
	}

	[VerifyTest]
	public void AFlowchartWithLayoutDagreIsLaidOutByTheDagrePort()
	{
		var (layout, diagnostics) = Layout("---\nconfig:\n  layout: dagre\n---\n" + Body);

		layout.DagreInputs.Count.Should().BeGreaterThan(0);
		diagnostics.Should().BeEmpty();
	}

	[VerifyTest]
	public void AFlowchartWithAnUnknownLayoutIsLaidOutByTheDagrePortWithAWarning()
	{
		var (layout, diagnostics) = Layout("---\nconfig:\n  layout: sideways\n---\n" + Body);

		layout.DagreInputs.Count.Should().BeGreaterThan(0);
		diagnostics.Should().HaveCount(1);
		diagnostics[0].Severity.Should().Be(DiagnosticSeverity.Warning);
		diagnostics[0].Message.Should().Be("Layout algorithm sideways is not registered. Using dagre as fallback.");
	}

	[VerifyTest]
	public void ARenderReportsTheWarningInItsDiagnostics()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		Mermaid.Default.RenderSvg("---\nconfig:\n  layout: elk.force\n---\n" + Body, new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("STM does not have the layout elk.force, so the diagram is laid out with dagre.");
	}

	[VerifyTest]
	public void FlowchartElkUsesTheEngineWhateverTheLayout()
	{
		var (layout, diagnostics) = Layout("---\nconfig:\n  layout: dagre\n---\nflowchart-elk TD\n  A --> B\n", new ColumnElkEngine());

		layout.DagreInputs.Should().BeEmpty();
		diagnostics.Should().BeEmpty();
	}

	private static (FlowchartLayout Layout, List<MermaidDiagnostic> Diagnostics) Layout(string source, IElkLayoutEngine? engine = null)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, new LayoutEngines([], engine), ResourceLimits.Unlimited, diagnostics: diagnostics) { RecordDagreInputs = true };
		return (new FlowchartModule(document.DiagramType).Layout(document, context), diagnostics);
	}
}
