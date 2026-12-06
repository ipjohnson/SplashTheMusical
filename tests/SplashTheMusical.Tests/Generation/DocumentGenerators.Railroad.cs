using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddRailroad(List<DocumentGenerator> all) => all.Add(new("railroad", RailroadGenerator.Document.Select(d => (MermaidDocument)d)));
}
