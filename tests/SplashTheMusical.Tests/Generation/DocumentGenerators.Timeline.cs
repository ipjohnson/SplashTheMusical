using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddTimeline(List<DocumentGenerator> all) => all.Add(new("timeline", TimelineGenerator.Document.Select(d => (MermaidDocument)d)));
}
