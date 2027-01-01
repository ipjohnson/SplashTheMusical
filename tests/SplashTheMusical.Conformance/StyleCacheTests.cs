using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Every corpus case draws the same SVG whether its styles come from a cache that every case before it filled, from no
/// cache, from styles passed in, or with the site config passed in each call instead of the instance's options.
/// </summary>
public class StyleCacheTests
{
	private static readonly RenderOptions OracleRender = new() { Now = GanttFacts.OracleDay };

	[VerifyTest]
	public void EveryCaseDrawsTheSameSvgWithAndWithoutTheCache()
	{
		var options = new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, SiteConfig = StmFactsProvider.OracleSite, Limits = ResourceLimits.Unlimited };
		var uncached = new Mermaid(options, styleCache: MermaidStyleCache.None);
		var cache = new MermaidStyleCache(capacity: 8);
		var cached = new Mermaid(options, styleCache: cache);
		var attributes = options with { Output = SvgOutput.Attributes };
		var uncachedAttributes = new Mermaid(attributes, styleCache: MermaidStyleCache.None);
		var cachedAttributes = new Mermaid(attributes, styleCache: cache);
		var callSite = new Mermaid(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, Limits = ResourceLimits.Unlimited }, styleCache: new MermaidStyleCache(capacity: 4));
		var problems = new List<string>();
		var drawn = 0;
		MermaidStyles? previous = null;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot))
		{
			if (!uncached.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out var document, out _))
			{
				continue;
			}

			string expected;
			try
			{
				expected = uncached.RenderSvg(document!, OracleRender);
			}
			catch (MermaidParseException)
			{
				Throws<MermaidParseException>(() => cached.RenderSvg(document!, OracleRender));
				continue;
			}
			catch (DiagramNotDrawnException)
			{
				Throws<DiagramNotDrawnException>(() => cached.RenderSvg(document!, OracleRender));
				continue;
			}

			drawn++;
			var styles = cached.ResolveStyles(document!);
			var renders = new (string Way, string Svg)[]
			{
				("cached", cached.RenderSvg(document!, OracleRender)),
				("passed in", cached.RenderSvg(document!, OracleRender with { Styles = styles })),
				("another case's passed in", cached.RenderSvg(document!, OracleRender with { Styles = previous })),
				("call site config", callSite.RenderSvg(document!, OracleRender with { SiteConfig = Copy(StmFactsProvider.OracleSite) })),
			};
			foreach (var (way, svg) in renders)
			{
				if (svg != expected)
				{
					problems.Add($"{name}: {way}");
				}
			}

			if (cachedAttributes.RenderSvg(document!, OracleRender) != uncachedAttributes.RenderSvg(document!, OracleRender))
			{
				problems.Add($"{name}: attribute output");
			}

			previous = styles;
		}

		drawn.Should().BeGreaterThan(1000);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cache.Count.Should().BeLessThanOrEqualTo(Mermaid.CoreModules.Count * 2 + cache.Capacity);
	}

	/// <summary>A copy of a mapping as a new object, as a host that builds its site config for each call passes it.</summary>
	private static MermaidValue Copy(MermaidValue value) =>
		MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(value.Entries, StringComparer.Ordinal));
}
