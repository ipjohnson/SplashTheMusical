namespace SplashTheMusical.Diagrams;

/// <summary>
/// What the layout of a core module throws when STM parses and writes its type, or a form of its type, and does not draw
/// it yet, so a render fails instead of returning an empty SVG.
/// </summary>
/// <param name="form">The form that is not drawn, such as <c>a figure with 'questions:'</c>, or <c>null</c> for the whole type.</param>
internal sealed class DiagramNotDrawnException(string diagramType, string? form = null)
	: NotSupportedException($"STM parses and writes {form ?? $"the {diagramType} diagram"} but does not draw it yet.")
{
	public string DiagramType { get; } = diagramType;
}
