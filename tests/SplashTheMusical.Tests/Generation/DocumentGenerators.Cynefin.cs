using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddCynefin(List<DocumentGenerator> all) => all.Add(new("cynefin", CynefinGenerator.Document.Select(d => (MermaidDocument)d)));
}
