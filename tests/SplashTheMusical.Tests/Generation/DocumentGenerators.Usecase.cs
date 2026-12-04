using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddUsecase(List<DocumentGenerator> all) => all.Add(new("usecase", UsecaseGenerator.Document.Select(d => (MermaidDocument)d)));
}
