using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddData(List<DocumentGenerator> all) =>
		all.Add(new("data", DataGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
