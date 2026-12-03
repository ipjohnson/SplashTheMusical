using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The <c>swimlane</c> type: <see cref="FlowchartModule"/> with <see cref="FlowchartModule.Swimlane"/>, which reads and
/// writes a <c>swimlane-beta</c> source with the flowchart's parser and writer, as mermaid.js's
/// <c>swimlanesDiagram.ts</c> does.
/// </summary>
public class SwimlaneTests
{
	private const string Source = """
		swimlane-beta LR
		  subgraph Customer
		    Browse[Browse catalogue] --> Pay
		  end
		  subgraph Warehouse
		    Pick[Pick items]
		  end
		  Pay --> Pick
		""";

	[Test]
	public void ASwimlaneParsesAsAFlowchartOfItsOwnType()
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(Source);

		Verify(() => document.DiagramType == "swimlane");
		Verify(() => document.Keyword == "swimlane-beta");
		Verify(() => document.Direction == "LR");
		Verify(() => string.Join(',', document.Subgraphs.Select(s => s.Id + ":" + string.Join(' ', s.Nodes))) == "Customer:Pay Browse,Warehouse:Pick");
		Verify(() => string.Join(',', document.Edges.Select(e => e.Start + ">" + e.End)) == "Browse>Pay,Pay>Pick");
	}

	[Test]
	public void TheKeywordNeedsAWordBoundary()
	{
		Verify(!Mermaid.Default.TryParse("swimlane-betas LR\n  A --> B\n", out _, out var diagnostics));
		Verify(() => diagnostics[0].Message.StartsWith("No diagram type detected", StringComparison.Ordinal));
		Verify(() => Mermaid.Default.Parse("swimlane-beta\n  A --> B\n").DiagramType == "swimlane");
	}

	[Test]
	public void TheModuleDetectsOnlyItsOwnKeyword()
	{
		var swimlane = new FlowchartModule(FlowchartModule.Swimlane);
		var flowchart = new FlowchartModule(FlowchartModule.FlowchartV2);

		Verify(swimlane.Detect("swimlane-beta LR"));
		Verify(swimlane.Detect("swimlane-beta"));
		Verify(!swimlane.Detect("swimlane-beta_x"));
		Verify(!swimlane.Detect("flowchart LR"));
		Verify(!flowchart.Detect("swimlane-beta LR"));
		Verify(!new FlowchartModule(FlowchartModule.FlowchartElk).Detect("swimlane-beta LR"));
	}

	[Test]
	public void AnotherTypeIsRefused()
	{
		var thrown = Throws<ArgumentException>(() => new FlowchartModule("swimlanes"));

		Verify(() => thrown.Message.StartsWith("A flowchart module's type is flowchart-v2, flowchart-elk or swimlane, not 'swimlanes'.", StringComparison.Ordinal));
	}

	[Test]
	public void TheWrittenTextKeepsTheKeyword()
	{
		var written = Mermaid.Default.Write(Mermaid.Default.Parse(Source));

		Verify(() => written.StartsWith("swimlane-beta LR\n", StringComparison.Ordinal));
		Verify(() => Mermaid.Default.Parse(written).DiagramType == "swimlane");
	}

	[Test]
	public void ADocumentMadeInCodeStartsWithItsTypesKeyword()
	{
		var swimlane = new FlowchartDocument(FlowchartModule.Swimlane) { Nodes = { new FlowchartNode("A") } };

		Verify(() => swimlane.Keyword == "swimlane-beta");
		Verify(() => new FlowchartDocument(FlowchartModule.FlowchartElk).Keyword == "flowchart-elk");
		Verify(() => new FlowchartDocument().Keyword == "flowchart");
		Verify(() => Mermaid.Default.Parse(Mermaid.Default.Write(swimlane)).DiagramType == "swimlane");
	}

	[Test]
	public void TheSwimlaneSectionSetsTheThemeLookAndLayout()
	{
		var document = Mermaid.Default.Parse(Source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);

		Verify(() => config.Theme == "redux-color");
		Verify(() => config.Look == "neo");
		Verify(() => config.Layout == "swimlane");
	}

	[Test]
	[Arguments("swimlane-beta TB\n  A --> A\n")]
	[Arguments("swimlane-beta TB\n  subgraph L\n    A\n  end\n  L ~~~ L\n")]
	[Arguments("---\nconfig:\n  layout: swimlane\n---\nflowchart TB\n  A --> A\n")]
	public void TheSwimlaneLayoutRefusesASelfLoopAsMermaidJsDoes(string source)
	{
		var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(source));

		Verify(() => thrown.Diagnostics[0].Message == "Cannot read properties of undefined (reading 'filter')");
	}

	[Test]
	[Arguments("---\nconfig:\n  layout: dagre\n---\nswimlane-beta TB\n  A --> A\n")]
	[Arguments("---\nconfig:\n  swimlane:\n    layout: elk\n---\nswimlane-beta TB\n  A --> A\n")]
	[Arguments("swimlane-beta TB\n  A --> B --> A\n")]
	public void ASelfLoopIsDrawnUnderAnotherLayoutAndACycleUnderTheSwimlaneLayout(string source)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));

		Verify(() => svg.Contains("aria-roledescription=\"swimlane\"", StringComparison.Ordinal));
	}

	[Test]
	public void ASwimlaneIsDrawnWithDagreAndAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source, new RenderOptions { Diagnostics = diagnostics }));

		Verify(() => svg.Contains("aria-roledescription=\"swimlane\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("Browse catalogue", StringComparison.Ordinal));
		Verify(() => diagnostics.Count == 1);
		Verify(() => diagnostics[0].Message == "STM does not have the layout swimlane, so the diagram is laid out with dagre.");
	}
}
