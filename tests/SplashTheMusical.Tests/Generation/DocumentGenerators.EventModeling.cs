using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddEventModeling(List<DocumentGenerator> all) => all.Add(new("eventmodeling", EventModelingGenerator.Document.Select(d => (MermaidDocument)d)));
}
