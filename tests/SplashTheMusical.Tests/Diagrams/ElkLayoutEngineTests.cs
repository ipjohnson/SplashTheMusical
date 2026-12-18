using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The core's seam to an ELK engine, <see cref="IElkLayoutEngine"/>.</summary>
public class ElkLayoutEngineTests
{
	[VerifyTest]
	public void WithoutAnEngineADiagramIsLaidOutWithDeathRattleDazzleAndNoWarning()
	{
		const string Source = "flowchart TD\n  A -->|go| B\n  subgraph S\n    C --> D\n  end\n  B --> S\n";
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = new Mermaid().RenderSvg(Source, new RenderOptions { Diagnostics = diagnostics });

		svg.Should().Be(new Mermaid().RenderSvg("---\nconfig:\n  layout: dread\n---\n" + Source));
		diagnostics.Should().BeEmpty();
	}

	[VerifyTest]
	public void AnEngineTheHostGivesLaysOutTheDiagram()
	{
		var engine = new ColumnElkEngine();

		new Mermaid(elkEngine: engine).RenderSvg("flowchart TD\n  A --> B\n");

		engine.Calls.Should().Be(1);
	}

	[VerifyTest]
	public void AnEngineThatRefusesTheGraphFailsTheRenderWithItsMessage()
	{
		var mermaid = new Mermaid(elkEngine: new Refusing());

		var thrown = Throws<MermaidParseException>(() => mermaid.RenderSvg("flowchart TD\n  A --> B\n"));

		thrown.Message.Should().Contain("No graph today.");
	}

	[VerifyTest]
	public void ADiagramThatAsksForDagreDoesNotCallTheEngine()
	{
		var engine = new ColumnElkEngine();

		new Mermaid(elkEngine: engine).RenderSvg("---\nconfig:\n  layout: dagre\n---\nflowchart TD\n  A --> B\n");

		engine.Calls.Should().Be(0);
	}

	[VerifyTest]
	public void TheGraphHoldsTheOptionsMermaidJsGivesElkAndEveryEdgeOnTheRoot()
	{
		var graph = Graph("flowchart TD\n  A -->|go| B\n  subgraph S\n    direction LR\n    C --> D\n  end\n  B --> S\n", 1);

		NotNull(graph.LayoutOptions)["elk.direction"].Should().Be("DOWN");
		var group = NotNull(graph.Children).Single(n => n.Id == "S");
		NotNull(group.LayoutOptions)["elk.direction"].Should().Be("RIGHT");
		NotNull(group.Labels).Should().HaveCount(1);
		var edges = NotNull(graph.Edges);
		edges.Should().HaveCount(3);
		var labelled = edges.Single(e => e.Sources.Single() == "A");
		labelled.Targets.Single().Should().Be("B");
		NotNull(NotNull(labelled.Labels).Single().LayoutOptions)["edgeLabels.inline"].Should().Be("true");
		group.Edges.Should().BeNull();
	}

	[VerifyTest]
	public void TheLooksSpacingMultipliesTheSpacingsOfEveryGraph()
	{
		const string Source = "flowchart TD\n  A --> B\n  subgraph S\n    C --> D\n  end\n  B --> S\n";
		var plain = Graph(Source, 1);
		var spaced = Graph(Source, 1.5);

		foreach (var (a, b) in new[] { (plain, spaced), (NotNull(plain.Children).Single(n => n.Id == "S"), NotNull(spaced.Children).Single(n => n.Id == "S")) })
		{
			var before = NotNull(a.LayoutOptions);
			var after = NotNull(b.LayoutOptions);
			Number(after["spacing.baseValue"]).Should().Be(Number(before.GetValueOrDefault("spacing.baseValue") ?? "20") * 1.5);
			foreach (var key in new[] { "spacing.nodeNode", "elk.spacing.edgeEdge", "elk.layered.spacing.edgeNodeBetweenLayers" })
			{
				if (before.TryGetValue(key, out var value))
				{
					Number(after[key]).Should().Be(Number(value) * 1.5);
				}
			}
		}
	}

	[VerifyTest]
	public void AddSplashTheMusicalRegistersNoEngineAndAHostsEngineWins()
	{
		var services = new ServiceCollection();
		services.AddSplashTheMusical();
		using (var provider = services.BuildServiceProvider())
		{
			provider.GetService<IElkLayoutEngine>().Should().BeNull();
		}

		var engine = new ColumnElkEngine();
		var hosted = new ServiceCollection().AddSingleton<IElkLayoutEngine>(engine);
		hosted.AddSplashTheMusical();
		using (var provider = hosted.BuildServiceProvider())
		{
			provider.GetRequiredService<IMermaid>().RenderSvg("flowchart TD\n  A --> B\n");
		}

		engine.Calls.Should().Be(1);
	}

	private static double Number(string text) => double.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

	private static ElkNode Graph(string source, double spacing)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return FlowchartElk.EngineGraph(new FlowchartModule().ElkInput(document, context), spacing);
	}

	private sealed class Refusing : IElkLayoutEngine
	{
		public void Layout(ElkNode graph, CancellationToken cancellationToken = default) => throw new ElkLayoutException("No graph today.");
	}
}
