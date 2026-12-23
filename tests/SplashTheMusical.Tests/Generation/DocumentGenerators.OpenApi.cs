using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddOpenApi(List<DocumentGenerator> all) =>
		all.Add(new("openapi", OpenApiGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
