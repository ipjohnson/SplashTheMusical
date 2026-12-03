namespace SplashTheMusical.Looks;

/// <summary>
/// The colours a <see cref="ColorSchemeLook"/> derives every theme variable from: a background and a foreground, and
/// optionally an accent, a line and a muted colour. Each is a CSS colour khroma reads, such as <c>#1a1b26</c>,
/// <c>rgb(26, 27, 38)</c> or <c>navy</c>, at full opacity.
/// </summary>
/// <param name="Background">The page the diagram is drawn on. STM draws no background, so the host paints it.</param>
/// <param name="Foreground">The text. A label's colour is moved towards black or white where it is too faint on its fill.</param>
public sealed record ColorScheme(string Background, string Foreground)
{
	/// <summary>
	/// The colour of highlights: the class <c>active</c>, notes, sequence activations and gantt tasks. Default:
	/// <c>#3b82f6</c> on a light background and <c>#60a5fa</c> on a dark one.
	/// </summary>
	public string? Accent { get; init; }

	/// <summary>Edges, arrowheads and node outlines. Default: <see cref="Muted"/> mixed 74% into the foreground.</summary>
	public string? Line { get; init; }

	/// <summary>
	/// The colour fills are tinted with, and the class <c>idle</c>. Default: the foreground mixed 60% into the
	/// background.
	/// </summary>
	public string? Muted { get; init; }
}
