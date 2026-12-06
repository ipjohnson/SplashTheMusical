using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddGit(List<DocumentGenerator> all) => all.Add(new("git", GitGenerator.Document.Select(d => (MermaidDocument)d)));
}
