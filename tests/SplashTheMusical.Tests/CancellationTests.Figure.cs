using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddFigure(List<(IDiagramModule Module, string Source)> sources)
	{
		sources.Add((FigureModule.Instance, "figure A lost key\npath:\n  reported: The tenant says which key is gone.\n  ordered [end]: The locksmith cuts a key.\n"));
		sources.Add((FigureModule.Instance, "figure Two keys\nstages:\n  ordered\n  cut\ntrack New: The locksmith has no pattern.\n  ordered\n  cut\ntrack Copy: The old key is there.\n  cut\n"));
		sources.Add((FigureModule.Instance, "figure A key\nnest Who keeps it\n  Porter: At the desk.\n    key\nnest Where it hangs\n  Board: Behind the desk.\n    key\nblocks:\n  key: Opens the front door.\n"));
	}
}
