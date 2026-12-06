using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddIshikawaFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is IshikawaDocument ishikawa)
		{
			IshikawaFacts.Add(facts, ishikawa, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
			canvas = IshikawaFacts.Boxes(boxes, ishikawa, new IshikawaModule().Layout(ishikawa, context));
		}
	}
}
