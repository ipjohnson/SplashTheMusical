using SplashTheMusical.Benchmarks;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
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

	[VerifyTest]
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

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AMermaidWithAPoolThatKeepsNothingDrawsWhatTheDefaultDraws()
	{
		var unpooled = new Mermaid(bufferPool: MermaidBufferPool.None);
		foreach (var source in Sources)
		{
			unpooled.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(source));
		}

		MermaidBufferPool.None.MaxRetained.Should().Be(0);
		MermaidBufferPool.None.Count.Should().Be(0);
	}

	[VerifyTest]
	public void AHostsPoolKeepsTheBuffersOfItsRenders()
	{
		var pool = new MermaidBufferPool(maxRetained: 2);
		var mermaid = new Mermaid(bufferPool: pool);

		var first = mermaid.RenderSvg(Flowchart);
		pool.Count.Should().Be(1);
		var again = mermaid.RenderSvg(Flowchart);

		first.Should().Be(again);
		first.Should().Be(Mermaid.Default.RenderSvg(Flowchart));
		pool.Count.Should().Be(1);
		mermaid.BufferPool.Should().BeSameAs(pool);
		Mermaid.Default.BufferPool.Should().NotBeSameAs(pool);
	}

	[VerifyTest]
	public void ASecondRenderWithLayoutDreadReusesTheEnginesBuffers()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var mermaid = new Mermaid(bufferPool: pool);
		var source = DreadLayoutTests.WithLayout("dread", Flowchart);
		var first = mermaid.RenderSvg(source);
		var scratch = pool.Rent();
		var buffers = NotNull(scratch.Dagre.Engine(() => throw new InvalidOperationException("The render kept no engine buffers.")) as DreadLayoutEngine.DreadBuffers);
		var size = buffers.Size;
		pool.Return(scratch);

		var again = mermaid.RenderSvg(source);

		again.Should().Be(first);
		var next = pool.Rent();
		next.Should().BeSameAs(scratch);
		(next.Dagre.Engine(() => throw new InvalidOperationException("The render kept no engine buffers.")) as DreadLayoutEngine.DreadBuffers).Should().BeSameAs(buffers);
		buffers.HoldsNoGraph.Should().BeTrue();
		size.Should().BeGreaterThan(0);
		buffers.Size.Should().Be(size);
		pool.Return(next);
		var (steady, afterCollection) = Allocations.MeasureAfterCollection(() => mermaid.RenderSvg(source));
		afterCollection.Should().Be(steady);
	}

	[VerifyTest]
	public void ARenderToABufferWriterRentsAndReturnsToo()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var mermaid = new Mermaid(bufferPool: pool);
		var document = mermaid.Parse(Flowchart);
		var output = new System.Buffers.ArrayBufferWriter<byte>();

		mermaid.RenderSvg(document, output);

		System.Text.Encoding.UTF8.GetString(output.WrittenSpan).Should().Be(Mermaid.Default.RenderSvg(Flowchart));
		pool.Count.Should().Be(1);
	}

	[VerifyTest]
	public void AReturnedScratchHoldsNothingOfTheRender()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		_ = new Mermaid(bufferPool: pool).RenderSvg(Flowchart);

		var scratch = pool.Rent();

		scratch.Output.WrittenSpan.Length.Should().Be(0);
		scratch.Output.Capacity.Should().BeGreaterThanOrEqualTo(PooledBufferWriter.InitialCapacity);
		scratch.Dagre.HoldsNoGraph.Should().BeTrue();
		scratch.Dagre.Size.Should().BeGreaterThan(0);
		scratch.Path.Length.Should().Be(0);
		scratch.SvgElements.Any(name => name is not null).Should().BeFalse($"{string.Join(',', scratch.SvgElements)}");
		scratch.SvgAttributes.Any(name => name is not null).Should().BeFalse($"{string.Join(',', scratch.SvgAttributes)}");
	}

	[VerifyTest]
	public void AttributeOutputRendersThroughOneScratchDrawWhatNewScratchesDraw()
	{
		var attributes = new RenderOptions { Output = SvgOutput.Attributes };
		var pooled = new Mermaid(bufferPool: new MermaidBufferPool(maxRetained: 1));
		var unpooled = new Mermaid(bufferPool: MermaidBufferPool.None);
		string[] sources = [.. Sources, "flowchart LR\n  classDef hot fill:#f96,stroke-dasharray:5 5\n  a:::hot --> b\n  linkStyle 0 stroke:red\n"];

		// Twice round, so each render follows one of another document, and a render that throws in between.
		foreach (var source in sources.Concat(sources))
		{
			pooled.RenderSvg(source, attributes).Should().Be(unpooled.RenderSvg(source, attributes));
			Throws<ArgumentException>(() => pooled.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes, SvgId = "not an id" }));
		}
	}

	[VerifyTest]
	public void AReturnedScratchKeepsTheAttributeOutputWithoutItsDocument()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		_ = new Mermaid(bufferPool: pool).RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });

		var scratch = pool.Rent();

		NotNull(scratch.Attributes);
		scratch.Attributes!.Markers.Count.Should().Be(0);
		scratch.Attributes!.MarkerStyles.Should().BeEmpty();
		scratch.Attributes!.Elements.Length.Should().Be(0);
		scratch.Attributes!.Nodes.Any(node => node is not null).Should().BeFalse($"{scratch.Attributes.Nodes.Count(node => node is not null)} nodes are held");
		scratch.RetainedBytes.Should().BeGreaterThan(scratch.Attributes!.RetainedBytes);

		scratch.Trim();
		scratch.Attributes.Should().BeNull();
	}

	[VerifyTest]
	public void AnAttributeOutputRenderAllocatesNoMoreThanAStylesheetRender()
	{
		var mermaid = new Mermaid(bufferPool: new MermaidBufferPool(maxRetained: 1));
		var attributes = new RenderOptions { Output = SvgOutput.Attributes };
		foreach (var source in Sources)
		{
			var stylesheet = Allocations.Measure(() => mermaid.RenderSvg(source));
			var attribute = Allocations.Measure(() => mermaid.RenderSvg(source, attributes));
			attribute.Should().BeLessThanOrEqualTo(stylesheet, $"{source}");
		}
	}

	/// <summary>
	/// class-large's namespaces draw hachure fills of over 100,000 characters each, which the attribute output keeps in its
	/// document. Held in the writer's value buffer too, they took the scratch past the pool's limit.
	/// </summary>
	[VerifyTest]
	[Row("class-large")]
	[Row("requirement-small")]
	[Row("state-medium")]
	[Row("venn-large")]
	public void AHandDrawnAttributeOutputRenderAllocatesNoMoreThanAStylesheetRender(string id)
	{
		var source = BenchmarkSet.Find(id).Source;
		var mermaid = new Mermaid(bufferPool: new MermaidBufferPool(maxRetained: 1));
		var stylesheet = Allocations.Measure(() => mermaid.RenderSvg(source));
		var attribute = Allocations.Measure(() => mermaid.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }));
		attribute.Should().BeLessThanOrEqualTo(stylesheet);
	}

	[VerifyTest]
	public void ALayoutKeepsNothingThatTheNextLayoutWithTheSameScratchChanges()
	{
		var scratch = new RenderScratch();
		var (module, document, context) = Prepare(Flowchart, scratch);
		var layout = module.LayoutDocument(document, context);
		var drawn = Draw(module, document, layout, context);

		var (otherModule, otherDocument, otherContext) = Prepare(Other, scratch);
		_ = otherModule.LayoutDocument(otherDocument, otherContext);

		Draw(module, document, layout, context).Should().Be(drawn);
	}

	[VerifyTest]
	public void ARenderThatThrowsDoesNotGiveItsScratchBack()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var mermaid = new Mermaid(bufferPool: pool);
		_ = mermaid.RenderSvg(Flowchart);
		pool.Count.Should().Be(1);

		var tooShort = new RenderOptions { Limits = ResourceLimits.Default with { MaxOutputLength = 100 } };
		Throws<MermaidResourceLimitException>(() => mermaid.RenderSvg(Flowchart, tooShort));

		pool.Count.Should().Be(0);
		mermaid.RenderSvg(Flowchart).Should().Be(Mermaid.Default.RenderSvg(Flowchart));
		pool.Count.Should().Be(1);
	}

	[VerifyTest]
	public void AScratchOverTheLimitIsCutBackWhenItComesBack()
	{
		var pool = new MermaidBufferPool(maxRetained: 1, maxRetainedBytes: 1);
		_ = new Mermaid(bufferPool: pool).RenderSvg(Flowchart);

		var scratch = pool.Rent();

		scratch.RetainedBytes.Should().Be(new RenderScratch().RetainedBytes);
		scratch.Dagre.Size.Should().Be(0);
	}

	[VerifyTest]
	public void AScratchUnderTheLimitKeepsItsBuffers()
	{
		var pool = new MermaidBufferPool(maxRetained: 1);
		var large = string.Concat(Enumerable.Range(0, 60).Select(i => $"  n{i} --> n{i + 1}\n"));
		_ = new Mermaid(bufferPool: pool).RenderSvg("flowchart TD\n" + large);

		var scratch = pool.Rent();

		scratch.Output.Capacity.Should().BeGreaterThan(PooledBufferWriter.InitialCapacity);
		scratch.RetainedBytes.Should().BeLessThanOrEqualTo(pool.MaxRetainedBytes);
	}

	[VerifyTest]
	public void ThePoolKeepsNoMoreScratchesThanItsLimit()
	{
		var pool = new MermaidBufferPool(maxRetained: 2);
		var rented = Enumerable.Range(0, 5).Select(_ => pool.Rent()).ToList();
		rented.Distinct().Count().Should().Be(5);

		foreach (var scratch in rented)
		{
			pool.Return(scratch);
		}

		pool.Count.Should().Be(2);
		pool.Rent().Should().NotBeSameAs(pool.Rent());
		pool.Count.Should().Be(0);
	}

	[VerifyTest]
	public void ThePoolRefusesNegativeLimits()
	{
		Throws<ArgumentOutOfRangeException>(() => new MermaidBufferPool(maxRetained: -1));
		Throws<ArgumentOutOfRangeException>(() => new MermaidBufferPool(maxRetainedBytes: -1));
	}

	[VerifyTest]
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

		failures.IsEmpty.Should().BeTrue($"{string.Join('\n', failures.Take(10))}");
		pool.Count.Should().BeLessThanOrEqualTo(3);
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
			state.module.RenderDocument(state.document, state.layout, svg, state.context);
			svg.EndElement();
		});
}
