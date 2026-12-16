using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Tools of the layout research in <c>research/layout</c>. Each is a test that does nothing unless its environment
/// variables are set, as the survey tests of this project are, so a normal test run is unchanged.
/// </summary>
/// <remarks>
/// The research code itself references nothing of STM. These two tools are the only place the research touches STM: one
/// uses STM's parser and text measurer to turn sources into graphs with sizes, and the other times STM's layout stage.
/// </remarks>
public class LayoutResearchTools
{
	/// <summary>An engine that places nothing, so the layout stage with it costs only what STM does around an engine.</summary>
	private sealed class Nothing : ILayoutEngine
	{
		public string Name => "nothing";

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			foreach (var group in graph.Groups)
			{
				group.Width = 1;
				group.Height = 1;
			}

			graph.Width = 1;
			graph.Height = 1;
		}
	}

	/// <summary>
	/// Writes <c>name.facts.txt</c> beside each <c>name.mmd</c> of the folder <c>STM_HARVEST_DIR</c> names: whether STM
	/// accepts the source, the fact lines of its nodes, edges and groups in the oracle's format, and a <c>size</c> line
	/// with the measured width and height of each node and each edge label. <c>research/layout/tools/pack.py</c> turns
	/// those files into the research data set.
	/// </summary>
	/// <remarks>
	/// Why it reads sizes from the boxes: the research lays out with real measured sizes, and STM's measurer is the only
	/// one at hand. Only the width and the height of a box are written. Its position comes from a layout and is left out,
	/// so the data set holds no coordinate of any layout.
	/// </remarks>
	[VerifyTest]
	[AllowNoChecks]
	public void WritesFactsWhenAsked()
	{
		var folder = Environment.GetEnvironmentVariable("STM_HARVEST_DIR");
		if (string.IsNullOrEmpty(folder))
		{
			return;
		}

		var provider = new StmFactsProvider();
		var stm = new Mermaid(new MermaidOptions { SiteConfig = StmFactsProvider.OracleSite, Limits = ResourceLimits.Unlimited });
		foreach (var path in Directory.EnumerateFiles(folder, "*.mmd"))
		{
			string text;
			try
			{
				var source = File.ReadAllText(path);
				var facts = provider.Facts(source);
				var error = "";
				if (!facts.Accepted)
				{
					var full = facts.Error ?? "";
					if (!stm.TryParse(source, out _, out var diagnostics))
					{
						var first = diagnostics.First(d => d.Severity == DiagnosticSeverity.Error);
						full = $"{first.Message}\n@{first.Line}:{first.Column}";
					}

					error = $"error\t{full.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\t", "\\t")}\n";
				}

				var sizes = new System.Text.StringBuilder();
				foreach (var box in facts.Boxes)
				{
					var parts = box.Split('\t');
					if (parts.Length == 7 && parts[1] is "node" or "edge-label")
					{
						sizes.Append($"size\t{parts[1]}\t{parts[2]}\t{parts[5]}\t{parts[6]}\n");
					}
				}

				text = $"accept\t{(facts.Accepted ? "yes" : "no")}\n{error}{string.Join('\n', facts.Facts)}\n{sizes}";
			}
			catch (Exception e)
			{
				text = $"accept\tno\nerror\tthrew {e.GetType().Name}: {e.Message.Split('\n')[0]}\n";
			}

			File.WriteAllText(Path.ChangeExtension(path, null) + ".facts.txt", text);
		}
	}

	/// <summary>
	/// Times STM's layout stage on each <c>.mmd</c> of the folder <c>STM_TIME_DIR</c> names, and writes one line per
	/// source and engine to the file <c>STM_TIME_OUT</c> names: the best of five runs in milliseconds, or the exception.
	/// <c>STM_TIME_ENGINES</c> lists the layouts, by default <c>dagre,sugiyama</c>. The name <c>nothing</c> is an engine
	/// that places nothing, so a layout's time less the time of <c>nothing</c> is the engine alone.
	/// </summary>
	/// <remarks>
	/// The owner allowed the research to compare its time with these engines, and only its time. Nothing here reads or
	/// writes what an engine drew. A run is cancelled after 60 seconds.
	/// </remarks>
	[VerifyTest]
	[AllowNoChecks]
	public void TimesLayoutsWhenAsked()
	{
		var folder = Environment.GetEnvironmentVariable("STM_TIME_DIR");
		var output = Environment.GetEnvironmentVariable("STM_TIME_OUT");
		if (string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(output))
		{
			return;
		}

		var lines = new List<string> { "id\tengine\tms\tnote" };
		foreach (var name in (Environment.GetEnvironmentVariable("STM_TIME_ENGINES") ?? "dagre,sugiyama").Split(','))
		{
			ILayoutEngine[] engines = name == "sugiyama" ? [new SplashTheMusical.Layout.Sugiyama.SugiyamaLayoutEngine()] : name == "nothing" ? [new Nothing()] : [];
			var mermaid = new Mermaid(
				new MermaidOptions
				{
					SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString(name) }),
					LockedKeys = ["layout"],
					Limits = ResourceLimits.Unlimited,
				},
				layoutEngines: engines);
			foreach (var path in Directory.EnumerateFiles(folder, "*.mmd").Order(StringComparer.Ordinal))
			{
				var id = Path.GetFileNameWithoutExtension(path);
				try
				{
					var document = mermaid.Parse(File.ReadAllText(path));
					var module = Mermaid.CoreModules.First(m => m.DiagramType == document.DiagramType);
					var styles = mermaid.ResolveStyles(document);
					var best = double.MaxValue;
					for (var run = 0; run < 5 && best > 0; run++)
					{
						using var cancel = new CancellationTokenSource(TimeSpan.FromSeconds(60));
						var context = new DiagramRenderContext(styles, "mermaid", TextMeasurer.Default, NoIcons.Instance, engines, ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, cancel.Token));
						var clock = System.Diagnostics.Stopwatch.StartNew();
						module.Layout(document, context);
						best = Math.Min(best, clock.Elapsed.TotalMilliseconds);
						if (best > 3000)
						{
							break;
						}
					}

					lines.Add($"{id}\t{name}\t{best:0.0000}\t");
				}
				catch (Exception e)
				{
					lines.Add($"{id}\t{name}\t\t{e.GetType().Name}: {e.Message.Split('\n')[0]}");
				}

				File.WriteAllLines(output, lines);
			}
		}
	}
}
