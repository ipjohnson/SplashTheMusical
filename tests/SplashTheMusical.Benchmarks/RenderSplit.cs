using System.Buffers;
using System.Diagnostics;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// Splits one render of each benchmark case into its parse, its layout with a pooled scratch, as a render runs it, and
/// its drawing into a buffer with room for the output, in each output. Bytes are exact, from
/// <see cref="GC.GetAllocatedBytesForCurrentThread"/> over many calls. Times are means over about 100 ms, without
/// BenchmarkDotNet, so they are proportions only.
/// </summary>
internal static class RenderSplit
{
	public static int Print(TextWriter output, string? filter)
	{
		output.WriteLine("| Case | parse ns | parse B | layout ns | layout B | draw ns | draw B | draw-attributes ns | draw-attributes B | render ns | render B | render to buffer ns | render to buffer B |");
		output.WriteLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
		foreach (var c in BenchmarkSet.Selected().Where(c => StmBenchmarks.Measured.Contains(c.Type)))
		{
			if (filter is not null && !c.Id.Contains(filter, StringComparison.Ordinal))
			{
				continue;
			}

			var source = c.Source;
			var document = Mermaid.Default.Parse(source);
			var module = Mermaid.CoreModules.First(m => m.DiagramType == document.DiagramType);
			var styles = Mermaid.Default.ResolveStyles(document);
			var scratch = new RenderScratch();
			DiagramRenderContext Context() =>
				new(styles, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default)) { Scratch = scratch };
			var layout = module.LayoutDocument(document, Context());
			var own = MermaidStylesheet.Own(styles.Config, layout.Classes, layout.ElementRules);
			var buffer = new ArrayBufferWriter<byte>(1 << 20);
			var attributeScratch = new RenderScratch();
			var sink = new ArrayBufferWriter<byte>(1 << 20);

			var parse = Measure(() => Mermaid.Default.Parse(source));
			var lay = Measure(() =>
			{
				module.LayoutDocument(document, Context());
				scratch.Release();
			});
			var context = Context();
			var draw = Measure(() => Draw(SvgOutput.Stylesheet, null));
			var drawAttributes = Measure(() => Draw(SvgOutput.Attributes, attributeScratch));
			var render = Measure(() => Mermaid.Default.RenderSvg(source));
			var toBuffer = Measure(() =>
			{
				sink.ResetWrittenCount();
				Mermaid.Default.RenderSvg(Mermaid.Default.Parse(source), sink);
			});
			output.WriteLine($"| {c.Id} | {parse.Ns:F0} | {parse.Bytes:F0} | {lay.Ns:F0} | {lay.Bytes:F0} | {draw.Ns:F0} | {draw.Bytes:F0} | {drawAttributes.Ns:F0} | {drawAttributes.Bytes:F0} | {render.Ns:F0} | {render.Bytes:F0} | {toBuffer.Ns:F0} | {toBuffer.Bytes:F0} |");

			void Draw(SvgOutput svgOutput, RenderScratch? writerScratch)
			{
				buffer.ResetWrittenCount();
				var svg = new SvgWriter(buffer, svgOutput, TextMeasurer.Default, writerScratch);
				Mermaid.WriteStart(svg, document, layout, "mermaid", styles, own);
				module.RenderDocument(document, layout, svg, context);
				svg.EndElement();
				if (writerScratch is not null)
				{
					svg.GiveStacks(writerScratch);
				}
			}
		}

		return 0;
	}

	/// <summary>
	/// The types the runtime's allocation ticks name while the stage of the case runs, one tick per about 100 KB, so a
	/// type's share of the ticks is about its share of the bytes.
	/// </summary>
	public static int Types(TextWriter output, string id, string stage)
	{
		var c = BenchmarkSet.Selected().Single(c => c.Id == id);
		var document = Mermaid.Default.Parse(c.Source);
		var module = Mermaid.CoreModules.First(m => m.DiagramType == document.DiagramType);
		var styles = Mermaid.Default.ResolveStyles(document);
		var scratch = new RenderScratch();
		DiagramRenderContext Context() =>
			new(styles, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default)) { Scratch = scratch };
		var layout = module.LayoutDocument(document, Context());
		var own = MermaidStylesheet.Own(styles.Config, layout.Classes, layout.ElementRules);
		var buffer = new ArrayBufferWriter<byte>(1 << 20);
		var context = Context();
		var attributeScratch = new RenderScratch();
		Action action = stage switch
		{
			"layout" => () =>
			{
				module.LayoutDocument(document, Context());
				scratch.Release();
			}
			,
			"draw" or "draw-attributes" => () =>
			{
				buffer.ResetWrittenCount();
				var svg = new SvgWriter(buffer, stage == "draw" ? SvgOutput.Stylesheet : SvgOutput.Attributes, TextMeasurer.Default, attributeScratch);
				Mermaid.WriteStart(svg, document, layout, "mermaid", styles, own);
				module.RenderDocument(document, layout, svg, context);
				svg.EndElement();
				svg.GiveStacks(attributeScratch);
			}
			,
			"render" => () => Mermaid.Default.RenderSvg(c.Source),
			_ => () => Mermaid.Default.Parse(c.Source),
		};
		return Ticks(output, $"{id} {stage}", action);
	}

	/// <summary>
	/// Runs the action until it has allocated 2 GB, or for a minute, and prints the bytes of a call and each type's share
	/// of them by the allocation ticks.
	/// </summary>
	public static int Ticks(TextWriter output, string title, Action action)
	{
		using var listener = new AllocationListener();
		var before = GC.GetAllocatedBytesForCurrentThread();
		var watch = Stopwatch.StartNew();
		var calls = 0;
		while (GC.GetAllocatedBytesForCurrentThread() - before < 2_000_000_000L && watch.Elapsed.TotalSeconds < 60)
		{
			action();
			calls++;
		}

		var perCall = (double)(GC.GetAllocatedBytesForCurrentThread() - before) / calls;
		output.WriteLine($"{title}: {perCall:F0} bytes per call, {calls} calls, {listener.Total} ticks");
		foreach (var (type, count) in listener.Counts.OrderByDescending(p => p.Value).Take(40))
		{
			output.WriteLine($"{count * perCall / Math.Max(1, listener.Total),10:F0}  {type}");
		}

		return 0;
	}

	private sealed class AllocationListener : System.Diagnostics.Tracing.EventListener
	{
		public readonly Dictionary<string, long> Counts = [];
		public long Total;

		protected override void OnEventSourceCreated(System.Diagnostics.Tracing.EventSource source)
		{
			if (source.Name == "Microsoft-Windows-DotNETRuntime")
			{
				EnableEvents(source, System.Diagnostics.Tracing.EventLevel.Verbose, (System.Diagnostics.Tracing.EventKeywords)0x1);
			}
		}

		protected override void OnEventWritten(System.Diagnostics.Tracing.EventWrittenEventArgs data)
		{
			if (data.EventName is not { } name || !name.StartsWith("GCAllocationTick", StringComparison.Ordinal) || data.PayloadNames is null)
			{
				return;
			}

			var at = data.PayloadNames.IndexOf("TypeName");
			var type = at >= 0 ? data.Payload![at] as string ?? "?" : "?";
			lock (Counts)
			{
				Counts[type] = Counts.GetValueOrDefault(type) + 1;
				Total++;
			}
		}
	}

	private static (double Ns, double Bytes) Measure(Action action)
	{
		for (var i = 0; i < 20; i++)
		{
			action();
		}

		var watch = Stopwatch.StartNew();
		var calls = 0;
		var before = GC.GetAllocatedBytesForCurrentThread();
		while (watch.ElapsedMilliseconds < 100 || calls < 10)
		{
			action();
			calls++;
		}

		var bytes = GC.GetAllocatedBytesForCurrentThread() - before;
		watch.Stop();
		return (watch.Elapsed.TotalNanoseconds / calls, (double)bytes / calls);
	}
}
