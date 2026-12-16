using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Wardley;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddWardley(List<IDiagramModule> modules) => modules.Add(WardleyModule.Instance);
}
