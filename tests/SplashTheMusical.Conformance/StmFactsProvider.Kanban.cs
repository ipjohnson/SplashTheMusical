using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddKanbanFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is KanbanDocument kanban)
		{
			KanbanFacts.Add(facts, kanban);
		}
	}
}
