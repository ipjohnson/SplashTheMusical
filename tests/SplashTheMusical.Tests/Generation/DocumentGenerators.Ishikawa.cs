using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddIshikawa(List<DocumentGenerator> all) => all.Add(new("ishikawa", IshikawaGenerator.Document.Select(d => (MermaidDocument)d)));
}
