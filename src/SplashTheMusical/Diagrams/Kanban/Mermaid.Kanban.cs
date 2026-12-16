using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddKanban(List<IDiagramModule> modules) => modules.Add(KanbanModule.Instance);
}
