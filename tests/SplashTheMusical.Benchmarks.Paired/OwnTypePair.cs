namespace SplashTheMusical.Benchmarks.Paired;

// The mockup type is experimental.
#pragma warning disable STM0001

/// <summary>
/// STM drawing a case of a type of its own, which the paired program times against Mermaider's render of a fixed
/// source. Mermaider draws none of STM's own types, so its render of the same source cannot be the reference.
/// </summary>
public static class OwnTypePair
{
	/// <summary>The paired program's stage, which the budget names as <c>Budget.OwnTypeStage</c>.</summary>
	public const string Stage = "render-own";

	/// <summary>A <see cref="SplashTheMusical.Mermaid"/> that draws every type of STM's own, as the benchmarks' stages of those types draw them.</summary>
	public static Mermaid Mermaid => Mockup.Default;
}
