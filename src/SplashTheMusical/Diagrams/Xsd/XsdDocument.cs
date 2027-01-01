namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>An XML Schema after the keyword line <c>xsd</c>, drawn one level at a time. The type is STM's own.</summary>
internal sealed class XsdDocument : LevelDocument
{
	public const string Type = AddedTypes.Xsd;

	public override string DiagramType => Type;

	/// <summary>The schema's text, after the keyword line. The writer writes it back as it is.</summary>
	public required string Text { get; init; }

	internal required XsdSchema Schema { get; init; }
}
