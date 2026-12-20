using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

public class DiagramModuleTests
{
	private const string Flowchart = "flowchart LR\n  A --> B\n";

	[VerifyTest]
	public void AModuleRefusesADocumentOfAnotherClass()
	{
		var flowchart = Mermaid.Default.Parse(Flowchart);

		var thrown = Throws<ArgumentException>(() => new PieModule().WriteDocument(flowchart, new StringBuilder()));

		thrown.Message.Should().Be("A flowchart-v2 document is not one the pie module reads. (Parameter 'document')");
	}

	[VerifyTest]
	public void AModuleRefusesALayoutOfAnotherClass()
	{
		var flowchart = Mermaid.Default.Parse(Flowchart);
		var pie = Mermaid.Default.Parse("pie\n\"A\" : 1\n");
		var context = Context(flowchart);
		var layout = new FlowchartModule(flowchart.DiagramType).LayoutDocument(flowchart, context);

		var thrown = Throws<ArgumentException>(() => SvgWriter.Write((pie, layout, context), static (svg, state) =>
		{
			svg.StartElement("svg");
			new PieModule().RenderDocument(state.pie, state.layout, svg, state.context);
			svg.EndElement();
		}));

		thrown.Message.Should().Be("The layout is not one the pie module's layout step makes. (Parameter 'layout')");
	}

	private static DiagramRenderContext Context(MermaidDocument document) =>
		new(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited);
}
