using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddXsd(List<DocumentGenerator> all) =>
		all.Add(new("xsd", XsdGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
