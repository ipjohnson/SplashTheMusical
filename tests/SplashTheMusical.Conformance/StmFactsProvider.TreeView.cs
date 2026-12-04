using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.TreeView;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddTreeViewFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is TreeViewDocument treeView)
		{
			TreeViewFacts.Add(facts, treeView, svg);
		}
	}
}
