using System.Text;
using SplashTheMusical.Levels;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.OpenApi;

/// <summary>
/// The module of the diagram type <c>openapi</c>, STM's own: an OpenAPI 3.0 or 3.1 spec, drawn one level at a
/// time. <see cref="OpenApiLevels"/> maps the spec onto the levels, and <see cref="LevelModule{TDocument}"/> draws one.
/// </summary>
internal sealed class OpenApiModule : LevelModule<OpenApiDocument>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static OpenApiModule Instance { get; } = new();

	public override string DiagramType => OpenApiDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => DocumentKey.IsFirst(text, OpenApiDocument.Type, allowMarker: false);

	protected override OpenApiDocument? AsDocument(MermaidDocument document) => document as OpenApiDocument;

	public override OpenApiDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => OpenApiReader.Read(source, context);

	public override void Write(OpenApiDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		DocumentKey.Write(document.Spec, OpenApiDocument.Type, output);
	}

	protected override LevelTree Tree(OpenApiDocument document, ResourceLimits limits, Checkpoint checkpoint) => OpenApiLevels.Build(document);
}
