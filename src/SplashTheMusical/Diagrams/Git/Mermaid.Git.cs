using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddGit(List<IDiagramModule> modules) => modules.Add(GitModule.Instance);
}
