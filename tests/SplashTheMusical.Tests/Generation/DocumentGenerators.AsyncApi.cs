using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddAsyncApi(List<DocumentGenerator> all) =>
		all.Add(new("asyncapi", AsyncApiGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
