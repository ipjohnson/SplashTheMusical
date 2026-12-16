using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.TreeView;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddTreeView(List<IDiagramModule> modules) => modules.Add(TreeViewModule.Instance);
}
