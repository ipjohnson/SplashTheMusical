namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>
/// STM drawing a source with <c>layout: dread</c> whatever layout the source sets, which the paired program times
/// against <see cref="MermaidLook.Mermaid"/>'s render of the same source with the default layout. It is
/// <c>DreadRender</c> of <c>SplashTheMusical.Benchmarks</c>, which the benchmarks' stage of the same name renders with.
/// </summary>
public static class DreadPair
{
	/// <summary>The paired program's stage, which the budget and the benchmarks name as <c>DreadRender.Stage</c>.</summary>
	public const string Stage = "render-dread";

	/// <summary>
	/// A <see cref="SplashTheMusical.Mermaid"/> whose site config sets <c>layout: dread</c> and locks <c>layout</c> with
	/// mermaid's default <c>secure</c> keys, so the front matter and directives cannot change it.
	/// </summary>
	public static Mermaid Mermaid { get; } = new(new MermaidOptions
	{
		Look = MermaidLook.Name,
		SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["layout"] = MermaidValue.FromString("dread") }),
		LockedKeys = [.. new Config.MermaidConfig().Secure ?? [], "layout"],
	});
}
