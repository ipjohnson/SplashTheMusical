using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Usecase;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddUsecaseFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is UsecaseDocument usecase)
		{
			UsecaseFacts.Add(facts, usecase, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
			canvas = UsecaseFacts.Boxes(boxes, usecase, UsecaseLayoutStep.Run(usecase, context, _elk));
		}
	}
}
