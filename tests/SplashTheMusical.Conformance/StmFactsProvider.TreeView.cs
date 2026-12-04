using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.TreeView;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddTreeViewFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is TreeViewDocument treeView)
		{
			TreeViewFacts.Add(facts, treeView, svg);
			var context = new DiagramRenderContext(_stm.ResolveStyles(treeView, OracleRender), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
			canvas = TreeViewFacts.Boxes(boxes, treeView, new TreeViewModule().Layout(treeView, context));
		}
	}
}
