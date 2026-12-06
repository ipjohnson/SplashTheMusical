using SplashTheMusical.Benchmarks;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests;

public class MermaidBufferPoolTests
{
	private const string Flowchart = "flowchart TD\n  subgraph S\n    direction LR\n    a --> b --> c\n  end\n  x -->|label| y --> z\n  z --> a\n";

	private const string Other = "flowchart LR\n  p --> q\n  q --> r\n  r --> p\n";

	private static readonly string[] Sources =
	[
		Flowchart,
		Other,
		"stateDiagram-v2\n  [*] --> Active\n  state Active {\n    X --> Y\n  }\n  Active --> [*]\n",
		"classDiagram\n  Animal <|-- Duck\n  Animal : +int age\n  class Duck{\n    +swim()\n  }\n",
		"erDiagram\n  CUSTOMER ||--o{ ORDER : places\n  ORDER ||--|{ LINE-ITEM : contains\n",
		"sequenceDiagram\n  Alice->>Bob: Hello\n  Bob-->>Alice: Hi\n",
		"pie title Pets\n  \"Dogs\" : 386\n  \"Cats\" : 85\n",
		"info",
	];

	[Test]
	public void ARenderAllocatesTheSameBytesAfterAGarbageCollection()
	{
		var mermaid = new Mermaid();
		var problems = new List<string>();
		foreach (var c in BenchmarkSet.Selected().Where(c => StmBenchmarks.Measured.Contains(c.Type)))
		{
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var options = new RenderOptions { Output = output };
				var (steady, afterCollection) = Allocations.MeasureAfterCollection(() => mermaid.RenderSvg(c.Source, options));
				if (afterCollection != steady)
				{
					problems.Add($"{c.Id} {output}: {steady} B, {afterCollection} B after a collection");
				}
			}
		}

		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}

	[Test]
	public void AMermaidWithAPoolThatKeepsNothingDrawsWhatTheDefaultDraws()
	{
		var unpooled = new Mermaid(bufferPool: MermaidBufferPool.None);
		foreach (var source in Sources)
		{
			Verify(() => unpooled.RenderSvg(source) == Mermaid.Default.RenderSvg(source));
		}

		Verify(() => MermaidBufferPool.None.MaxRetained == 0);
		Verify(() => MermaidBufferPool.None.Count == 0);
	}

	[Test]
	public void AHostsPoolKeepsTheBuffersOfItsRenders()
	{
		var pool = new MermaidBufferPool(maxRetained: 2);
		var mermaid = new Mermaid(bufferPool: pool);

		var first = mermaid.RenderSvg(Flowchart);
		Verify(() => pool.Count == 1);
		var again = mermaid.RenderSvg(Flowchart);

		Verify(() => first == again);
		Verify(() => first == Mermaid.Default.RenderSvg(Flowchart));
		Verify(() => pool.Count == 1);
		Verify(() => mermaid.BufferPool == pool);
		Verify(() => Mermaid.Default.BufferPool != pool);
	}

	[Test]
	public void ARenderToABufferWriterRentsAndReturnsToo()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var mermaid = new Mermaid(bufferPool: pool);
		var document = mermaid.Parse(Flowchart);
		var output = new System.Buffers.ArrayBufferWriter<byte>();

		mermaid.RenderSvg(document, output);

		Verify(() => System.Text.Encoding.UTF8.GetString(output.WrittenSpan) == Mermaid.Default.RenderSvg(Flowchart));
		Verify(() => pool.Count == 1);
	}

	[Test]
	public void AReturnedScratchHoldsNothingOfTheRender()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		_ = new Mermaid(bufferPool: pool).RenderSvg(Flowchart);

		var scratch = pool.Rent();

		Verify(() => scratch.Output.WrittenSpan.Length == 0);
		Verify(() => scratch.Output.Capacity >= PooledBufferWriter.InitialCapacity);
		Verify(() => scratch.Dagre.HoldsNoGraph);
		Verify(() => scratch.Dagre.Size > 0);
		Verify(() => scratch.Path.Length == 0);
		Verify(!scratch.SvgElements.Any(name => name is not null), $"{string.Join(',', scratch.SvgElements)}");
		Verify(!scratch.SvgAttributes.Any(name => name is not null), $"{string.Join(',', scratch.SvgAttributes)}");
	}

	[Test]
	public void AttributeOutputRendersThroughOneScratchDrawWhatNewScratchesDraw()
	{
		var attributes = new RenderOptions { Output = SvgOutput.Attributes };
		var pooled = new Mermaid(bufferPool: new MermaidBufferPool(maxRetained: 1));
		var unpooled = new Mermaid(bufferPool: MermaidBufferPool.None);
		string[] sources = [.. Sources, "flowchart LR\n  classDef hot fill:#f96,stroke-dasharray:5 5\n  a:::hot --> b\n  linkStyle 0 stroke:red\n"];

		// Twice round, so each render follows one of another document, and a render that throws in between.
		foreach (var source in sources.Concat(sources))
		{
			Verify(() => pooled.RenderSvg(source, attributes) == unpooled.RenderSvg(source, attributes));
			Throws<ArgumentException>(() => pooled.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes, SvgId = "not an id" }));
		}
	}

	[Test]
	public void AReturnedScratchKeepsTheAttributeOutputWithoutItsDocument()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		_ = new Mermaid(bufferPool: pool).RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });

		var scratch = pool.Rent();

		Verify(scratch.Attributes is not null);
		Verify(() => scratch.Attributes!.Markers.Count == 0);
		Verify(() => scratch.Attributes!.MarkerStyles.Count == 0);
		Verify(() => scratch.Attributes!.Elements.Length == 0);
		Verify(!scratch.Attributes!.Nodes.Any(node => node is not null), $"{scratch.Attributes.Nodes.Count(node => node is not null)} nodes are held");
		Verify(() => scratch.RetainedBytes > scratch.Attributes!.RetainedBytes);

		scratch.Trim();
		Verify(scratch.Attributes is null);
	}

	[Test]
	public void AnAttributeOutputRenderAllocatesNoMoreThanAStylesheetRender()
	{
		var mermaid = new Mermaid(bufferPool: new MermaidBufferPool(maxRetained: 1));
		var attributes = new RenderOptions { Output = SvgOutput.Attributes };
		foreach (var source in Sources)
		{
			var stylesheet = Allocations.Measure(() => mermaid.RenderSvg(source));
			var attribute = Allocations.Measure(() => mermaid.RenderSvg(source, attributes));
			Verify(() => attribute <= stylesheet, $"{source}");
		}
	}

	[Test]
	public void ALayoutKeepsNothingThatTheNextLayoutWithTheSameScratchChanges()
	{
		var scratch = new RenderScratch();
		var (module, document, context) = Prepare(Flowchart, scratch);
		var layout = module.Layout(document, context);
		var drawn = Draw(module, document, layout, context);

		var (otherModule, otherDocument, otherContext) = Prepare(Other, scratch);
		_ = otherModule.Layout(otherDocument, otherContext);

		Verify(() => Draw(module, document, layout, context) == drawn);
	}

	[Test]
	public void ARenderThatThrowsDoesNotGiveItsScratchBack()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var mermaid = new Mermaid(bufferPool: pool);
		_ = mermaid.RenderSvg(Flowchart);
		Verify(() => pool.Count == 1);

		var tooShort = new RenderOptions { Limits = ResourceLimits.Default with { MaxOutputLength = 100 } };
		Throws<MermaidResourceLimitException>(() => mermaid.RenderSvg(Flowchart, tooShort));

		Verify(() => pool.Count == 0);
		Verify(() => mermaid.RenderSvg(Flowchart) == Mermaid.Default.RenderSvg(Flowchart));
		Verify(() => pool.Count == 1);
	}

	[Test]
	public void AScratchOverTheLimitIsCutBackWhenItComesBack()
	{
		var pool = new MermaidBufferPool(maxRetained: 1, maxRetainedBytes: 1);
		_ = new Mermaid(bufferPool: pool).RenderSvg(Flowchart);

		var scratch = pool.Rent();

		Verify(() => scratch.RetainedBytes == new RenderScratch().RetainedBytes);
		Verify(() => scratch.Dagre.Size == 0);
	}

	[Test]
	public void AScratchUnderTheLimitKeepsItsBuffers()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var large = string.Concat(Enumerable.Range(0, 60).Select(i => $"  n{i} --> n{i + 1}\n"));
		_ = new Mermaid(bufferPool: pool).RenderSvg("flowchart TD\n" + large);

		var scratch = pool.Rent();

		Verify(() => scratch.Output.Capacity > PooledBufferWriter.InitialCapacity);
		Verify(() => scratch.RetainedBytes <= pool.MaxRetainedBytes);
	}

	[Test]
	public void ThePoolKeepsNoMoreScratchesThanItsLimit()
	{
		var pool = new MermaidBufferPool(maxRetained: 2);
		var rented = Enumerable.Range(0, 5).Select(_ => pool.Rent()).ToList();
		Verify(() => rented.Distinct().Count() == 5);

		foreach (var scratch in rented)
		{
			pool.Return(scratch);
		}

		Verify(() => pool.Count == 2);
		Verify(() => pool.Rent() != pool.Rent());
		Verify(() => pool.Count == 0);
	}

	[Test]
	public void ThePoolRefusesNegativeLimits()
	{
		Throws<ArgumentOutOfRangeException>(() => new MermaidBufferPool(maxRetained: -1));
		Throws<ArgumentOutOfRangeException>(() => new MermaidBufferPool(maxRetainedBytes: -1));
	}

	[Test]
	public async Task RendersFromManyThreadsAtOnceDrawWhatOneThreadDraws()
	{
		var expected = Sources.Select(source => new Mermaid(bufferPool: MermaidBufferPool.None).RenderSvg(source)).ToArray();
		var pool = new MermaidBufferPool(maxRetained: 3);
		var mermaid = new Mermaid(bufferPool: pool);
		var failures = new System.Collections.Concurrent.ConcurrentBag<string>();

		await Parallel.ForAsync(0, 400, new ParallelOptions { MaxDegreeOfParallelism = 16 }, (i, _) =>
		{
			var index = i % Sources.Length;
			var svg = mermaid.RenderSvg(Sources[index]);
			if (svg != expected[index])
			{
				failures.Add($"render {i} of source {index} differs");
			}

			return ValueTask.CompletedTask;
		});

		Verify(failures.IsEmpty, $"{string.Join('\n', failures.Take(10))}");
		Verify(pool.Count <= 3);
	}

	private static (IDiagramModule Module, MermaidDocument Document, DiagramRenderContext Context) Prepare(string source, RenderScratch scratch)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);
		var context = new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited)
		{
			Scratch = scratch,
		};
		return (new FlowchartModule(document.DiagramType), document, context);
	}

	private static string Draw(IDiagramModule module, MermaidDocument document, DiagramLayout layout, DiagramRenderContext context) =>
		SvgWriter.Write((module, document, layout, context), static (svg, state) =>
		{
			svg.StartElement("svg");
			state.module.Render(state.document, state.layout, svg, state.context);
			svg.EndElement();
		});
}
