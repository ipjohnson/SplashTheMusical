namespace SplashTheMusical.Benchmarks;

/// <summary>
/// STM drawing a source with <c>layout: dread</c> whatever layout the source sets: the benchmark stage
/// <see cref="Stage"/> and the paired program's stage of the same name, which times it against
/// <see cref="Mermaid.Default"/>'s render of the same source with the default layout. The paired program's
/// <c>DreadPair</c> is the same.
/// </summary>
public static class DreadRender
{
	/// <summary>The stage of <c>StmBenchmarks</c>, of the paired program and of <c>docs/benchmarks/own-budget.txt</c>.</summary>
	public const string Stage = "render-dread";

	/// <summary>The corpus folders of the diagram types the stage measures.</summary>
	public static readonly IReadOnlySet<string> Types = new HashSet<string>(StringComparer.Ordinal) { "flowchart" };

	/// <summary>
	/// A site config that sets <c>layout: dread</c> and locks <c>layout</c> with mermaid's default <c>secure</c> keys, so
	/// the front matter and directives cannot change it.
	/// </summary>
	public static MermaidOptions Options { get; } = new()
	{
		SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["layout"] = MermaidValue.FromString("dread") }),
		LockedKeys = [.. new Config.MermaidConfig().Secure ?? [], "layout"],
	};

	/// <summary>A <see cref="SplashTheMusical.Mermaid"/> of <see cref="Options"/> with no engine of the host's, so it lays out with DeathRattleDazzle.</summary>
	public static Mermaid Mermaid { get; } = new(Options);
}
