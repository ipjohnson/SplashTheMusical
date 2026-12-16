using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddRailroad(List<IDiagramModule> modules)
	{
		modules.Add(RailroadModule.RailroadInstance);
		modules.Add(RailroadModule.EbnfInstance);
		modules.Add(RailroadModule.AbnfInstance);
		modules.Add(RailroadModule.PegInstance);
	}
}
