using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Usecase;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddUsecase(List<IDiagramModule> modules) => modules.Add(UsecaseModule.Instance);
}
