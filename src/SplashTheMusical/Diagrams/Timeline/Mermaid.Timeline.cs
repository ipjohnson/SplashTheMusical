using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddTimeline(List<IDiagramModule> modules) => modules.Add(TimelineModule.Instance);
}
