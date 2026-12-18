using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddMockup(List<DocumentGenerator> all) =>
		all.Add(new("mockup", MockupGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
