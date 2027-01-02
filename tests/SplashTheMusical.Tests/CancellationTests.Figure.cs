using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddFigure(List<(IDiagramModule Module, string Source)> sources)
	{
		sources.Add((FigureModule.Instance, "figure A lost key\npath:\n  reported: The tenant says which key is gone.\n  ordered [end]: The locksmith cuts a key.\n"));
		sources.Add((FigureModule.Instance, "figure Two keys\nstages:\n  ordered\n  cut\ntrack New: The locksmith has no pattern.\n  ordered\n  cut\ntrack Copy: The old key is there.\n  cut\n"));
		sources.Add((FigureModule.Instance, "figure One key\ntime 0 .. 9 min\nlane Tenant\n  waits [wait] 0 .. 6\nlane Locksmith\n  cuts 1 .. 6: From `key 7`.\n  at 6 -> Tenant: it fits\n"));
	}
}
