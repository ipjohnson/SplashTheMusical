using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddFigure(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((FigureModule.Instance, "figure A lost key\npath:\n  reported: The tenant says which key is gone.\n  ordered [end]: The locksmith cuts a key.\n"));
}
