using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Ishikawa;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddIshikawa(List<IDiagramModule> modules) => modules.Add(IshikawaModule.Instance);
}
