using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Journey;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddJourney(List<IDiagramModule> modules) => modules.Add(JourneyModule.Instance);
}
