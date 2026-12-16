using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Cynefin;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddCynefin(List<IDiagramModule> modules) => modules.Add(CynefinModule.Instance);
}
