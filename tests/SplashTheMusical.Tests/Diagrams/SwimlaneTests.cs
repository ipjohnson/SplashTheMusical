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

	[VerifyTest]
	public void ASwimlaneParsesAsAFlowchartOfItsOwnType()
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(Source);

		document.DiagramType.Should().Be("swimlane");
		document.Keyword.Should().Be("swimlane-beta");
		document.Direction.Should().Be("LR");
		string.Join(',', document.Subgraphs.Select(s => s.Id + ":" + string.Join(' ', s.Nodes))).Should().Be("Customer:Pay Browse,Warehouse:Pick");
		string.Join(',', document.Edges.Select(e => e.Start + ">" + e.End)).Should().Be("Browse>Pay,Pay>Pick");
	}

	[VerifyTest]
	public void TheKeywordNeedsAWordBoundary()
	{
		Mermaid.Default.TryParse("swimlane-betas LR\n  A --> B\n", out _, out var diagnostics).Should().BeFalse();
		diagnostics[0].Message.Should().StartWith("No diagram type detected");
		Mermaid.Default.Parse("swimlane-beta\n  A --> B\n").DiagramType.Should().Be("swimlane");
	}

	[VerifyTest]
	public void TheModuleDetectsOnlyItsOwnKeyword()
	{
		var swimlane = new FlowchartModule(FlowchartModule.Swimlane);
		var flowchart = new FlowchartModule(FlowchartModule.FlowchartV2);

		swimlane.Detect("swimlane-beta LR").Should().BeTrue();
		swimlane.Detect("swimlane-beta").Should().BeTrue();
		swimlane.Detect("swimlane-beta_x").Should().BeFalse();
		swimlane.Detect("flowchart LR").Should().BeFalse();
		flowchart.Detect("swimlane-beta LR").Should().BeFalse();
		new FlowchartModule(FlowchartModule.FlowchartElk).Detect("swimlane-beta LR").Should().BeFalse();
	}

	[VerifyTest]
	public void AnotherTypeIsRefused()
	{
		var thrown = Throws<ArgumentException>(() => new FlowchartModule("swimlanes"));

		thrown.Message.Should().StartWith("A flowchart module's type is flowchart-v2, flowchart-elk or swimlane, not 'swimlanes'.");
	}

	[VerifyTest]
	public void TheWrittenTextKeepsTheKeyword()
	{
		var written = Mermaid.Default.Write(Mermaid.Default.Parse(Source));

		written.Should().StartWith("swimlane-beta LR\n");
		Mermaid.Default.Parse(written).DiagramType.Should().Be("swimlane");
	}

	[VerifyTest]
	public void ADocumentMadeInCodeStartsWithItsTypesKeyword()
	{
		var swimlane = new FlowchartDocument(FlowchartModule.Swimlane) { Nodes = { new FlowchartNode("A") } };

		swimlane.Keyword.Should().Be("swimlane-beta");
		new FlowchartDocument(FlowchartModule.FlowchartElk).Keyword.Should().Be("flowchart-elk");
		new FlowchartDocument().Keyword.Should().Be("flowchart");
		Mermaid.Default.Parse(Mermaid.Default.Write(swimlane)).DiagramType.Should().Be("swimlane");
	}

	[VerifyTest]
	[Row(FlowchartModule.FlowchartV2)]
	[Row(FlowchartModule.FlowchartElk)]
	[Row(FlowchartModule.Swimlane)]
	public void TheFactoryMakesTheDocumentTheConstructorMakes(string diagramType)
	{
		var made = FlowchartDocument.OfType(diagramType);
		var constructed = new FlowchartDocument(diagramType);

		made.DiagramType.Should().Be(constructed.DiagramType);
		made.Keyword.Should().Be(constructed.Keyword);
		new FlowchartDocument().DiagramType.Should().Be(FlowchartModule.FlowchartV2);
		Throws<ArgumentNullException>(() => FlowchartDocument.OfType(null!));
	}

	[VerifyTest]
	public void TheSwimlaneSectionSetsTheThemeLookAndLayout()
	{
		var document = Mermaid.Default.Parse(Source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);

		config.Theme.Should().Be("redux-color");
		config.Look.Should().Be("neo");
		config.Layout.Should().Be("swimlane");
	}

	[VerifyTest]
	[Row("swimlane-beta TB\n  A --> A\n")]
	[Row("swimlane-beta TB\n  subgraph L\n    A\n  end\n  L ~~~ L\n")]
	[Row("---\nconfig:\n  layout: swimlane\n---\nflowchart TB\n  A --> A\n")]
	public void TheSwimlaneLayoutRefusesASelfLoopAsMermaidJsDoes(string source)
	{
		var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(source));

		thrown.Diagnostics[0].Message.Should().Be("Cannot read properties of undefined (reading 'filter')");
	}

	[VerifyTest]
	[Row("---\nconfig:\n  layout: dagre\n---\nswimlane-beta TB\n  A --> A\n")]
	[Row("---\nconfig:\n  swimlane:\n    layout: elk\n---\nswimlane-beta TB\n  A --> A\n")]
	[Row("swimlane-beta TB\n  A --> B --> A\n")]
	public void ASelfLoopIsDrawnUnderAnotherLayoutAndACycleUnderTheSwimlaneLayout(string source)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));

		svg.Should().Contain("aria-roledescription=\"swimlane\"");
	}
}
