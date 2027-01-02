using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddFigure(List<DocumentGenerator> all) =>
		all.Add(new("figure", Gen.OneOf(FigureGenerator.Document, FigureGenerator.Questions, FigureGenerator.Tracks, FigureGenerator.Lanes, FigureGenerator.Map, FigureGenerator.Nests).Select(d => (MermaidDocument)d)) { MermaidJsReads = false });
}
