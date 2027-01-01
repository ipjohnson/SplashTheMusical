using SplashTheMusical.Config;

namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>
/// STM drawing a source in the classic look whatever look the source sets: the reference that
/// <c>docs/benchmarks/own-budget.txt</c> times STM's render of a case against.
/// </summary>
public static class ClassicLook
{
	/// <summary>
	/// The paired program's stage that times STM's <c>render</c> of a case against <see cref="Mermaid"/>'s, which the
	/// budget names as <c>Budget.OwnStage</c>.
	/// </summary>
	public const string Stage = "render-classic";

	/// <summary>
	/// A <see cref="SplashTheMusical.Mermaid"/> whose site config sets <c>look: classic</c> and locks <c>look</c> with
	/// mermaid's default <c>secure</c> keys, so the front matter and directives cannot change it. It reads the same source
	/// text as <see cref="MermaidLook.Mermaid"/>, so the two renders parse alike and differ only in the look.
	/// </summary>
	public static Mermaid Mermaid { get; } = new(new MermaidOptions
	{
		Look = MermaidLook.Name,
		SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["look"] = MermaidValue.FromString("classic") }),
		LockedKeys = [.. new MermaidConfig().Secure ?? [], "look"],
	});
}
