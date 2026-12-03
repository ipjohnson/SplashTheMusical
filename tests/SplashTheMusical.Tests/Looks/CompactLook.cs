using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// mermaid.js's look with <see cref="LookOptions.CompactOutput"/> on, and nothing else changed, so its SVG draws what
/// the mermaid.js look's draws. The conformance project compiles this file too, for <c>mise run same-picture-compact</c>.
/// </summary>
public sealed class CompactLook : IDiagramLook
{
	public const string LookName = "compact";

	public static CompactLook Instance { get; } = new();

	public string Name => LookName;

	public MermaidValue? ConfigDefaults => null;

	public LookOptions Options { get; } = new() { CompactOutput = true };
}
