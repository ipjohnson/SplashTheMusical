using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The core's seam to an ELK engine, <see cref="IElkLayoutEngine"/>.</summary>
public class ElkLayoutEngineTests
{
	/// <summary>Graph diagrams that lay out with <c>elk</c> by default, with groups, labels and directions.</summary>
	private static readonly string[] Sources =
	[
		"flowchart TD\n  A -->|go| B\n  subgraph S\n    direction LR\n    C --> D\n  end\n  B --> S\n  D -.-> A\n",
		"flowchart LR\n  a[Start] --> b{Choice}\n  b -->|yes| c((End))\n  b -->|no| a\n",
		"classDiagram\nnamespace N {\n  class A\n  class B\n}\nA <|-- B : extends\nB --> C\n",
		"stateDiagram-v2\n  [*] --> S\n  state S {\n    a --> b\n  }\n  S --> [*]\n",
		"erDiagram\n  CUSTOMER ||--o{ ORDER : places\n  ORDER ||--|{ LINE : contains\n",
	];

	[VerifyTest]
	public void AnEngineWithOnlyThePublicInterfaceDrawsTheSameSvgs()
	{
		var engine = new PublicOnly(RrkElkEngine.Instance);
		var mermaid = new Mermaid(elkEngine: engine);
		var looks = new string?[] { null, StmLook.Calm.Name };

		foreach (var source in Sources)
		{
			foreach (var look in looks)
			{
				var options = new RenderOptions { Look = look };
				SvgDocuments.Checked(mermaid.RenderSvg(source, options)).Should().Be(Mermaid.Default.RenderSvg(source, options), source);
			}
		}

		engine.Calls.Should().Be(Sources.Length * looks.Length);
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
		var engine = new PublicOnly(RrkElkEngine.Instance);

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
		var plain = RrkElkEngine.Input(Graph(Source, 1), [], []).Root;
		var spaced = RrkElkEngine.Input(Graph(Source, 1.5), [], []).Root;

		foreach (var (a, b) in new[] { (plain, spaced), (plain.Children.Single(n => n.Id == "S"), spaced.Children.Single(n => n.Id == "S")) })
		{
			b.Graph!.SpacingBase.Should().Be(a.Graph!.SpacingBase * 1.5);
			b.Graph!.NodeNode.Should().Be(a.Graph!.NodeNode * 1.5);
			b.Graph!.EdgeEdge.Should().Be(a.Graph!.EdgeEdge * 1.5);
			b.Graph!.EdgeNodeBetweenLayers.Should().Be(a.Graph!.EdgeNodeBetweenLayers * 1.5);
			b.Graph!.Padding.Should().Be(a.Graph!.Padding);
		}

		plain.Children.Single(n => n.Id == "A").Graph.Should().BeNull();
	}

	[VerifyTest]
	public void AddSplashTheMusicalRegistersTheLayeredEngineAndAHostsEngineWins()
	{
		var services = new ServiceCollection();
		services.AddSplashTheMusical();
		using (var provider = services.BuildServiceProvider())
		{
			provider.GetRequiredService<IElkLayoutEngine>().Should().BeSameAs(RrkElkEngine.Instance);
		}

		var engine = new PublicOnly(RrkElkEngine.Instance);
		var hosted = new ServiceCollection().AddSingleton<IElkLayoutEngine>(engine);
		hosted.AddSplashTheMusical();
		using (var provider = hosted.BuildServiceProvider())
		{
			provider.GetRequiredService<IMermaid>().RenderSvg("flowchart TD\n  A --> B\n");
		}

		engine.Calls.Should().Be(1);
	}

	[VerifyTest]
	public void TheCoreNamesNoTypeOfTheEngineProjectButTheEngine()
	{
		var engine = typeof(RrkElkEngine).Assembly.GetName().Name;
		using var stream = File.OpenRead(typeof(Mermaid).Assembly.Location);
		using var pe = new PEReader(stream);
		var metadata = pe.GetMetadataReader();
		var named = new HashSet<string>();
		foreach (var handle in metadata.TypeReferences)
		{
			var type = metadata.GetTypeReference(handle);
			if (type.ResolutionScope.Kind == HandleKind.AssemblyReference
				&& metadata.GetString(metadata.GetAssemblyReference((AssemblyReferenceHandle)type.ResolutionScope).Name) == engine)
			{
				named.Add(metadata.GetString(type.Namespace) + "." + metadata.GetString(type.Name));
			}
		}

		VerifyEquivalent(named, new HashSet<string> { typeof(RrkElkEngine).FullName! });
	}

	private static ElkNode Graph(string source, double spacing)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return FlowchartElk.EngineGraph(new FlowchartModule().ElkInput(document, context), spacing);
	}

	/// <summary>An engine of a host: it has only the public interface, so the core gives it a token and no scratch.</summary>
	private sealed class PublicOnly(IElkLayoutEngine inner) : IElkLayoutEngine
	{
		private int _calls;

		public int Calls => _calls;

		public void Layout(ElkNode graph, CancellationToken cancellationToken = default)
		{
			Interlocked.Increment(ref _calls);
			inner.Layout(graph, cancellationToken);
		}
	}

	private sealed class Refusing : IElkLayoutEngine
	{
		public void Layout(ElkNode graph, CancellationToken cancellationToken = default) => throw new ElkLayoutException("No graph today.");
	}
}
