using System.Globalization;
using SplashTheMusical.Config;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// Measures what a <see cref="MermaidStyleCache"/> keeps alive: one instance per theme, each of which has drawn one small
/// diagram of every type, so its cache holds one entry per type with the stylesheet text and the markers, and with
/// <c>--attributes</c> also the rules compiled for the attribute output.
/// </summary>
public static class StyleMemory
{
	public static readonly string[] Themes =
		["base", "dark", "default", "forest", "neo", "neo-dark", "neutral", "redux", "redux-color", "redux-dark", "redux-dark-color"];

	/// <summary>
	/// One small source of each type the core draws. The instances of the other types draw info first, so their rows hold
	/// their entry alone, and info's row also what an instance computes once for its theme.
	/// </summary>
	public static readonly (string Type, string Source)[] Sources =
	[
		("info", "info"),
		("flowchart-v2", "flowchart LR\n  A --> B\n"),
		("stateDiagram", "stateDiagram-v2\n  [*] --> A\n  A --> [*]\n"),
		("classDiagram", "classDiagram\n  A <|-- B\n"),
		("er", "erDiagram\n  A ||--o{ B : has\n"),
		("requirement", "requirementDiagram\n  requirement r {\n    id: 1\n  }\n"),
		("block", "block-beta\n  a b\n"),
		("c4", "C4Context\n  Person(a, \"A\")\n  System(b, \"B\")\n  Rel(a, b, \"Uses\")\n"),
		("sequence", "sequenceDiagram\n  Alice->>Bob: Hi\n"),
		("zenuml", "zenuml\n  A.m()\n"),
		("pie", "pie\n  \"a\": 1\n"),
		("xychart", "xychart-beta\n  x-axis [a, b]\n  bar [1, 2]\n"),
		("gantt", "gantt\n  dateFormat YYYY-MM-DD\n  section S\n  t :2024-01-01, 1d\n"),
		("quadrantChart", "quadrantChart\n  x-axis a --> b\n  y-axis c --> d\n  P: [0.5, 0.5]\n"),
	];

	/// <summary>Whether the instances only resolve the styles, so an entry holds the resolved config alone.</summary>
	private static bool ConfigOnly { get; set; }

	/// <param name="configOnly">Resolve the styles without drawing, so an entry holds the resolved config alone.</param>
	public static int Run(TextWriter output, bool attributes, bool configOnly = false)
	{
		ConfigOnly = configOnly;
		// A first pass on instances that are dropped runs the static constructors and fills the static tables.
		foreach (var (_, source) in Sources)
		{
			Fill(Instances(), source, attributes);
		}

		// Each type on instances of its own, the heap with them alive before and after their renders. The shared array
		// pool may trim between two collections, so each type is measured three times and the smallest kept.
		var bytes = new Dictionary<string, long>(StringComparer.Ordinal);
		foreach (var (type, source) in Sources)
		{
			var smallest = long.MaxValue;
			for (var attempt = 0; attempt < 3; attempt++)
			{
				var mermaids = Instances();
				if (type != "info")
				{
					Fill(mermaids, Sources[0].Source, attributes);
				}

				var before = Heap();
				Fill(mermaids, source, attributes);
				smallest = Math.Min(smallest, Heap() - before);
				GC.KeepAlive(mermaids);
			}

			bytes[type] = smallest;
		}

		var total = bytes.Values.Sum();
		output.WriteLine(configOnly ? "Resolved config only" : attributes ? "Stylesheet and attribute output" : "Stylesheet output");
		output.WriteLine();
		output.WriteLine("| Type | Bytes for 11 themes | Bytes per entry |");
		output.WriteLine("|---|---:|---:|");
		foreach (var (type, _) in Sources)
		{
			output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"| {type} | {bytes[type]:N0} | {bytes[type] / Themes.Length:N0} |"));
		}

		output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"| All {Sources.Length} types | {total:N0} | {total / Themes.Length:N0} per theme |"));
		return 0;
	}

	private static Mermaid[] Instances() =>
	[
		.. Themes.Select(theme => new Mermaid(new MermaidOptions
		{
			SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["theme"] = MermaidValue.FromString(theme) }),
		})),
	];

	private static void Fill(Mermaid[] mermaids, string source, bool attributes)
	{
		if (ConfigOnly)
		{
			foreach (var mermaid in mermaids)
			{
				mermaid.ResolveStyles(mermaid.Parse(source));
			}

			return;
		}

		var options = new RenderOptions { Now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) };
		var attributeOptions = options with { Output = SvgOutput.Attributes };
		foreach (var mermaid in mermaids)
		{
			mermaid.RenderSvg(source, options);
			if (attributes)
			{
				mermaid.RenderSvg(source, attributeOptions);
			}
		}
	}

	private static long Heap()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
		return GC.GetTotalMemory(forceFullCollection: true);
	}
}
