namespace SplashTheMusical.Diagrams.Wsdl;

/// <summary>A WSDL 1.1 document after the keyword line <c>wsdl</c>, drawn one level at a time. The type is STM's own.</summary>
internal sealed class WsdlDocument : LevelDocument
{
	public const string Type = AddedTypes.Wsdl;

	public override string DiagramType => Type;

	/// <summary>The document's text, after the keyword line. The writer writes it back as it is.</summary>
	public required string Text { get; init; }

	internal required WsdlDefinitions Definitions { get; init; }
}
