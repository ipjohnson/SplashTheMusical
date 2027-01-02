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
		sources.Add((FigureModule.Instance, "figure One key\ntime 0 .. 90 min\nstrip The day\n  waits [wait] 0 .. 80: For a key.\n  cut .. 82: From `key 7`.\npanels: Two parts\n  0 .. 9: The start\n  break: an hour\n  79 .. 85\nlane Locksmith\n  cuts 2 .. 82\n  at 82: it fits\n"));
		sources.Add((FigureModule.Instance, "figure Where a key is cut\nmap:\n  The house: Three floors.\n    Desk: The porter sits here.\n  The shop: In town.\n    Bench: The locksmith cuts here.\nroute A new key: From the desk and back\n  Desk -> Bench: The porter brings the old key.\n  Bench -> Desk: The new key comes back.\n"));
		sources.Add((FigureModule.Instance, "figure A key\nnest Who keeps it\n  Porter: At the desk.\n    key\nnest Where it hangs\n  Board: Behind the desk.\n    key\nblocks:\n  key: Opens the front door.\n"));
	}
}
