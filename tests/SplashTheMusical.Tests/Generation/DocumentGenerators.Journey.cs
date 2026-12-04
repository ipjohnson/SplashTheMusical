using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddJourney(List<DocumentGenerator> all) => all.Add(new("journey", JourneyGenerator.Document.Select(d => (MermaidDocument)d)));
}
