namespace SplashTheMusical.Diagrams;

/// <summary>
/// The base of the document of a type drawn one level at a time, such as an OpenAPI spec or a data document, which a
/// <see cref="LevelModule{TDocument}"/> draws.
/// </summary>
internal abstract class LevelDocument : MermaidDocument
{
	internal sealed override bool DrawnInLevels => true;
}
