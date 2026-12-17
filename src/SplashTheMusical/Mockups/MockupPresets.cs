namespace SplashTheMusical.Mockups;

/// <summary>
/// STM's own stylesheets for a mockup, each written in the subset a source's <c>style</c> is: the tags' defaults, which
/// sit under every preset, and the presets a source names.
/// </summary>
internal static class MockupPresets
{
	public const string Default = "wireframe";

	/// <summary>The defaults of the canvas and of the tags, which the preset <c>none</c> draws alone.</summary>
	internal const string TagsText = """
		:root { background: var(--bg); color: var(--text); font-family: var(--font) }
		h1 { font-size: 28px; font-weight: bold }
		h2 { font-size: 22px; font-weight: bold }
		h3 { font-size: 17px; font-weight: bold }
		h4 { font-size: 15px; font-weight: bold }
		h5 { font-size: 14px; font-weight: bold }
		h6 { font-size: 12px; font-weight: bold }
		strong { font-weight: bold }
		em { font-style: italic }
		small { font-size: 12px }
		a { color: var(--accent); text-decoration: underline }
		button { flex-direction: row; align-items: center; justify-content: center }
		hr { border-top: 1px solid var(--border) }
		input, select { width: 200px; height: 32px; min-width: 0; min-height: 0 }
		textarea { width: 300px; height: 80px; min-width: 0; min-height: 0 }
		input[type=checkbox], input[type=radio] { width: 16px; height: 16px; flex: none }
		img { width: 160px; height: 120px; min-width: 0; min-height: 0 }
		icon { width: 20px; height: 20px; flex: none }
		""";

	internal const string WireframeText = """
		:root { font-size: 14px; line-height: 1.4 }
		h1, h2, h3, h4, h5, h6 { line-height: 1.25 }
		button { padding: 6px 12px; border: 1px solid var(--border); border-radius: var(--radius); background: var(--surface); white-space: nowrap }
		input, select, textarea { padding: 0 8px; border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg) }
		select { padding-right: 28px }
		textarea { padding: 6px 8px }
		input[type=checkbox], input[type=radio] { padding: 0; border-color: var(--muted) }
		input[type=radio] { border-radius: 50% }
		input[checked] { background: var(--accent); border-color: var(--accent); color: var(--on-accent) }
		img { border: 1px solid var(--border); background: var(--surface); color: var(--muted) }
		.row { flex-direction: row; align-items: center; gap: 8px }
		.grow, .spacer { flex: 1 }
		.window { border: 1px solid var(--border); border-radius: var(--radius); background: var(--bg); overflow: hidden }
		.panel { padding: 12px; gap: 8px; border: 1px solid var(--border); border-radius: var(--radius) }
		.card { padding: 12px; gap: 6px; background: var(--surface); border: 1px solid var(--border); border-radius: var(--radius) }
		.dialog { padding: 16px; gap: 12px; background: var(--bg); border: 1px solid var(--border); border-radius: var(--radius); box-shadow: 0 4px rgba(0, 0, 0, 0.15) }
		.overlay { position: absolute; top: 0; right: 0; bottom: 0; left: 0; background: rgba(0, 0, 0, 0.35); justify-content: center; align-items: center }
		.toolbar { flex-direction: row; align-items: center; gap: 8px; padding: 8px 12px; background: var(--surface); border-bottom: 1px solid var(--border) }
		.sidebar { padding: 12px; gap: 4px; background: var(--surface); border-right: 1px solid var(--border) }
		.tabs { flex-direction: row; gap: 4px; border-bottom: 1px solid var(--border) }
		.tab { padding: 6px 12px; color: var(--muted) }
		.tab.selected { color: var(--text); background: transparent; border-bottom: 2px solid var(--accent) }
		.item { flex-direction: row; align-items: center; gap: 8px; padding: 8px 12px; border-bottom: 1px solid var(--border) }
		.chip { align-self: flex-start; padding: 2px 8px; border: 1px solid var(--border); border-radius: 10px; font-size: 12px }
		.badge { align-self: flex-start; padding: 2px 8px; border-radius: 10px; background: var(--accent); color: var(--on-accent); font-size: 12px; font-weight: bold }
		.avatar { width: 32px; height: 32px; border-radius: 50%; background: var(--border); align-items: center; justify-content: center }
		.selected { background: var(--border) }
		.disabled { opacity: 0.5 }
		.primary { background: var(--accent); color: var(--on-accent); border-color: var(--accent) }
		.danger { color: var(--fail); border-color: var(--fail) }
		.muted { color: var(--muted) }
		.ok { color: var(--ok) }
		.warn { color: var(--warn) }
		.fail { color: var(--fail) }
		.info { color: var(--info) }
		.badge.ok { background: var(--ok); color: var(--on-accent) }
		.badge.warn { background: var(--warn); color: var(--on-accent) }
		.badge.fail { background: var(--fail); color: var(--on-accent) }
		.badge.info { background: var(--info); color: var(--on-accent) }
		""";

	private static readonly string[] AllNames = [Default, "none"];

	private static readonly MockupRule[] Tags = Read(TagsText);

	private static readonly MockupRule[] Wireframe = Read(WireframeText);

	public static ReadOnlySpan<string> Names => AllNames;

	public static bool Has(string name) => Array.IndexOf(AllNames, name) >= 0;

	/// <summary>The rules under every preset.</summary>
	public static IReadOnlyList<MockupRule> TagRules => Tags;

	public static IReadOnlyList<MockupRule> Rules(string name) => name == Default ? Wireframe : [];

	/// <summary>
	/// The custom properties the canvas starts with, for a light or a dark look. They are STM's own until a look gives
	/// its colours.
	/// </summary>
	public static Dictionary<string, string> Variables(bool dark) => new(StringComparer.Ordinal)
	{
		["--bg"] = dark ? "#1e1e1e" : "#ffffff",
		["--surface"] = dark ? "#2b2b2b" : "#f4f4f4",
		["--text"] = dark ? "#e8e8e8" : "#222222",
		["--muted"] = dark ? "#a0a0a0" : "#707070",
		["--border"] = dark ? "#5a5a5a" : "#c2c2c2",
		["--accent"] = dark ? "#d6d6d6" : "#444444",
		["--on-accent"] = dark ? "#1e1e1e" : "#ffffff",
		["--ok"] = dark ? "#66bb6a" : "#2e7d32",
		["--warn"] = dark ? "#ffb74d" : "#b26a00",
		["--fail"] = dark ? "#ef5350" : "#c62828",
		["--info"] = dark ? "#64b5f6" : "#1565c0",
		["--radius"] = "4px",
		["--font"] = "sans-serif",
		["--mono"] = "monospace",
	};

	private static MockupRule[] Read(string text)
	{
		var rules = new List<MockupRule>();
		var problems = new List<MermaidDiagnostic>();
		MockupCssReader.ReadRules(text, new MockupTextPlace(1, 1, 0), rules, problems.Add);
		return problems.Count == 0 ? [.. rules] : throw new InvalidOperationException($"A preset of STM's own has a problem: {problems[0]}");
	}
}
