using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddTimelineFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is TimelineDocument timeline)
		{
			TimelineFacts.Add(facts, timeline, svg);
		}
	}
}
