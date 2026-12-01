using SplashTheMusical.Config;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The site config <c>layout: dagre</c>, for tests that read the graphs a diagram gives the dagre port.</summary>
internal static class DagreSite
{
	public static readonly MermaidValue Config = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["layout"] = MermaidValue.FromString("dagre"),
	});
}
