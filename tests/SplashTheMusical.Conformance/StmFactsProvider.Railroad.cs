using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddRailroadFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is RailroadDocument railroad)
		{
			RailroadFacts.Add(facts, railroad, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
			canvas = RailroadFacts.Boxes(boxes, railroad, new RailroadModule(railroad.Notation).Layout(railroad, context), TextMeasurer.Default);
		}
	}
}
