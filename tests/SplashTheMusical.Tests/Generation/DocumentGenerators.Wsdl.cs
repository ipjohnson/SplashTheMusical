using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddWsdl(List<DocumentGenerator> all) =>
		all.Add(new("wsdl", WsdlGenerator.Document.Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
