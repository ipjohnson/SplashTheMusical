using System.Text;
using SplashTheMusical.Levels;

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

	public override bool Detect(ReadOnlySpan<char> text) => OpenApiDetector.IsSpec(text, allowMarker: false);

	protected override OpenApiDocument? AsDocument(MermaidDocument document) => document as OpenApiDocument;

	public override OpenApiDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => OpenApiReader.Read(source, context);

	/// <summary>
	/// Writes the spec as it is. A spec that starts with the YAML document marker gets the front matter <c>{}</c> before
	/// it when the preamble wrote none, so the marker is not read as the start of front matter. Front matter with nothing
	/// between its fences is not front matter.
	/// </summary>
	public override void Write(OpenApiDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (OpenApiDetector.StartsWithMarker(document.Spec) && !OpenApiDetector.HasFrontMatter(output.ToString()))
		{
			output.Insert(0, "---\n{}\n---\n");
		}

		output.Append(document.Spec);
	}

	protected override LevelTree Tree(OpenApiDocument document, ResourceLimits limits, Checkpoint checkpoint) => OpenApiLevels.Build(document);
}
