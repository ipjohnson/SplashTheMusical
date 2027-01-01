using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// The module of the diagram type <c>asyncapi</c>, STM's own: an AsyncAPI 2.x or 3.x document, drawn one level at a time.
/// <see cref="AsyncApiLevels"/> maps the document onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class AsyncApiModule : LevelModule<AsyncApiDocument>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static AsyncApiModule Instance { get; } = new();

	public override string DiagramType => AsyncApiDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => DocumentKey.IsFirst(text, AsyncApiDocument.Type, allowMarker: false);

	protected override AsyncApiDocument? AsDocument(MermaidDocument document) => document as AsyncApiDocument;

	public override AsyncApiDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => AsyncApiReader.Read(source, context);

	public override void Write(AsyncApiDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		DocumentKey.Write(document.Text, AsyncApiDocument.Type, output);
	}

	protected override LevelTree Tree(AsyncApiDocument document, ResourceLimits limits, Checkpoint checkpoint) => AsyncApiLevels.Build(document);
}
