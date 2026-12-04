using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddWardley(List<DocumentGenerator> all) => all.Add(new("wardley", WardleyGenerator.Document.Select(d => (MermaidDocument)d)));
}
