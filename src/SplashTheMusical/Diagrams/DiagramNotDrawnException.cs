namespace SplashTheMusical.Diagrams;

/// <summary>
/// What the layout of a core module throws when STM parses and writes its type and does not draw it yet, so a render
/// fails instead of returning an empty SVG.
/// </summary>
internal sealed class DiagramNotDrawnException(string diagramType)
	: NotSupportedException($"STM parses and writes the {diagramType} diagram but does not draw it yet.")
{
	public string DiagramType { get; } = diagramType;
}
