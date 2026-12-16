using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.EventModeling;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddEventModeling(List<IDiagramModule> modules) => modules.Add(EventModelingModule.Instance);
}
