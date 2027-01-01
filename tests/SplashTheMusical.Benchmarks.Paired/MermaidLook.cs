namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>
/// STM in the look <c>mermaid</c>, which every pair but <see cref="OwnTypePair"/>'s draws in, so the budgets hold
/// mermaid.js's drawing whatever the look of a host that names none draws.
/// </summary>
public static class MermaidLook
{
	/// <summary>The look's name, for the options of a pair of its own.</summary>
	public static string Name => Looks.MermaidJsLook.Default.Name;

	public static Mermaid Mermaid { get; } = new(new MermaidOptions { Look = Name });
}
