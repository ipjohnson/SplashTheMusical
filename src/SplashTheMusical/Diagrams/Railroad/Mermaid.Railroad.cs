using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddRailroad(List<IDiagramModule> modules)
	{
		modules.Add(new RailroadModule(RailroadNotation.Railroad));
		modules.Add(new RailroadModule(RailroadNotation.Ebnf));
		modules.Add(new RailroadModule(RailroadNotation.Abnf));
		modules.Add(new RailroadModule(RailroadNotation.Peg));
	}
}
