using System.Globalization;
using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Themes;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests.Memory;

/// <summary>
/// What a style cache holds: one entry per diagram type under each of the 11 themes, each with its stylesheet, its
/// markers and its layout value made, measured by <see cref="RetainedSize"/> with only the entries kept.
/// </summary>
public class StyleMemoryTests
{
	public const string ReportVariable = "STM_STYLE_MEMORY";

	private static readonly string[] Themes =
		["base", "dark", "default", "forest", "neo", "neo-dark", "neutral", "redux", "redux-color", "redux-dark", "redux-dark-color"];

	/// <summary>One small source of each type the core draws.</summary>
	private static readonly (string Type, string? Source)[] Sources =
	[
		("info", "info"),
		("flowchart-v2", "flowchart LR\n  A --> B\n"),
		("flowchart-elk", null),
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
		("sankey", "sankey\n  a,b,1\n"),
	];

	/// <summary>The most an entry of the stylesheet output may hold.</summary>
	private const long EntryLimit = 30 * 1024;

	/// <summary>The most a theme may hold besides its entries' own bytes: its theme variables, its site config and its shared rules.</summary>
	private const long ThemeLimit = 75 * 1024;

	[Test]
	public void AnEntryAndATheme()
	{
		var report = Measure(attributes: false);
		WriteReport(report, attributes: false);
		var over = report.Entries.Where(e => e.Value > (IsColorFlowchart(e.Key) ? ColorFlowchartLimit : EntryLimit)).ToList();
		over.Should().BeEmpty($"{string.Join('\n', over)}");
		report.ThemeShared.All(t => t.Value <= ThemeLimit).Should().BeTrue($"{string.Join('\n', report.ThemeShared.Where(t => t.Value > ThemeLimit))}");
	}

	/// <summary>
	/// A flowchart under a colour theme, whose own stylesheet holds the rules of the 12 colour slots of
	/// <c>FlowchartStyles.AddColorSlots</c>: about 23 KB of text no other type has.
	/// </summary>
	private static bool IsColorFlowchart((string Type, string Theme) key) =>
		key.Type.StartsWith("flowchart", StringComparison.Ordinal) && key.Theme is "redux-color" or "redux-dark-color";

	private const long ColorFlowchartLimit = 36 * 1024;

	[Test]
	public void AnEntryWithTheAttributeOutput()
	{
		var report = Measure(attributes: true);
		WriteReport(report, attributes: true);
		report.Entries.Count.Should().Be(Sources.Length * Themes.Length);
	}

	internal sealed record Report(Dictionary<(string Type, string Theme), long> Entries, Dictionary<string, long> Themes, Dictionary<string, long> ThemeShared);

	private static Report Measure(bool attributes)
	{
		var all = new Dictionary<(string Type, string Theme), MermaidStyles>();
		foreach (var theme in Themes)
		{
			var mermaid = new Mermaid(new MermaidOptions { SiteConfig = Site(theme) });
			foreach (var (type, source) in Sources)
			{
				var styles = mermaid.ResolveStyles(type);
				_ = styles.Stylesheet;
				if (attributes)
				{
					_ = styles.CompiledRules;
				}

				if (source is not null)
				{
					mermaid.RenderSvg(source, new RenderOptions { Styles = styles, Now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) });
				}

				all[(type, theme)] = styles;
			}
		}

		var shared = new HashSet<object>(ReferenceEqualityComparer.Instance) { MermaidThemes.Default };
		foreach (var module in Mermaid.CoreModules)
		{
			shared.Add(module);
		}

		// For each object, the one entry that reaches it, or none when several do, and the one theme whose entries reach it.
		var walker = new RetainedSize(item => shared.Contains(item) || item is IDiagramModule);
		var owners = new Dictionary<object, ((string Type, string Theme)? Entry, string? Theme, long Size)>(ReferenceEqualityComparer.Instance);
		foreach (var (key, styles) in all)
		{
			foreach (var (item, size) in walker.Reach([styles]))
			{
				owners[item] = owners.TryGetValue(item, out var owner)
					? (null, owner.Theme == key.Theme ? key.Theme : null, size)
					: (key, key.Theme, size);
			}
		}

		var entries = all.Keys.ToDictionary(key => key, _ => 0L);
		var themes = Themes.ToDictionary(theme => theme, _ => 0L, StringComparer.Ordinal);
		foreach (var (entry, theme, size) in owners.Values)
		{
			if (entry is { } key)
			{
				entries[key] += size;
			}

			if (theme is not null)
			{
				themes[theme] += size;
			}
		}

		if (Environment.GetEnvironmentVariable(ReportVariable) is { Length: > 0 } folder)
		{
			// What the redux-color theme shares and what its info and flowchart entries hold, by the type of each object.
			var lines = owners
				.Where(pair => pair.Value.Theme == "redux-color" && pair.Value.Entry is null or ("info", _) or ("flowchart-v2", _))
				.GroupBy(pair => (Holder: pair.Value.Entry?.Type ?? "theme", Type: pair.Key.GetType().Name))
				.Select(group => (group.Key, Bytes: group.Sum(pair => pair.Value.Size), Count: group.Count()))
				.OrderBy(group => group.Key.Holder, StringComparer.Ordinal)
				.ThenByDescending(group => group.Bytes)
				.Select(group => string.Create(CultureInfo.InvariantCulture, $"{group.Key.Holder}\t{group.Key.Type}\t{group.Count}\t{group.Bytes}"));
			Directory.CreateDirectory(folder);
			File.WriteAllLines(Path.Combine(folder, attributes ? "attributes-types.txt" : "stylesheet-types.txt"), lines);
		}

		var themeShared = Themes.ToDictionary(theme => theme, theme => themes[theme] - entries.Where(e => e.Key.Theme == theme).Sum(e => e.Value), StringComparer.Ordinal);
		return new Report(entries, themes, themeShared);
	}

	private static void WriteReport(Report report, bool attributes)
	{
		if (Environment.GetEnvironmentVariable(ReportVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var text = new StringBuilder();
		text.AppendLine(CultureInfo.InvariantCulture, $"Bytes an entry holds that no other entry holds, {(attributes ? "with the rules compiled for the attribute output" : "in the stylesheet output")}.");
		text.AppendLine();
		text.AppendLine("| Type | Smallest | Mean | Largest |");
		text.AppendLine("|---|---:|---:|---:|");
		foreach (var (type, _) in Sources)
		{
			var sizes = report.Entries.Where(e => e.Key.Type == type).Select(e => e.Value).ToList();
			text.AppendLine(CultureInfo.InvariantCulture, $"| {type} | {sizes.Min():N0} | {sizes.Average():N0} | {sizes.Max():N0} |");
		}

		text.AppendLine();
		text.AppendLine("| Theme | Held by the theme's entries together | Of that, shared by its entries |");
		text.AppendLine("|---|---:|---:|");
		foreach (var theme in Themes)
		{
			text.AppendLine(CultureInfo.InvariantCulture, $"| {theme} | {report.Themes[theme]:N0} | {report.ThemeShared[theme]:N0} |");
		}

		Directory.CreateDirectory(folder);
		File.WriteAllText(Path.Combine(folder, attributes ? "attributes.md" : "stylesheet.md"), text.ToString());
	}

	private static MermaidValue Site(string theme) => MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["theme"] = MermaidValue.FromString(theme),
	});
}
