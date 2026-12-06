using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests;

public class StyleCacheTests
{
	private const string Flowchart = "flowchart LR\n  A --> B\n";

	private const string Dark = "---\ntitle: One\nconfig:\n  theme: dark\n---\nflowchart LR\n  A --> B\n";

	[Test]
	public void RendersOfOneTypeResolveTheStylesOnce()
	{
		var cache = new CountingCache(new MermaidStyleCache());
		var mermaid = new Mermaid(styleCache: cache);

		var first = mermaid.RenderSvg(Flowchart);
		mermaid.RenderSvg("flowchart TD\n  C --> D\n");
		var again = mermaid.RenderSvg(Flowchart);

		Verify(() => cache.Created == 1);
		Verify(() => cache.Asked == 3);
		Verify(() => again == first);
		Verify(() => first == new Mermaid(styleCache: MermaidStyleCache.None).RenderSvg(Flowchart));
	}

	[Test]
	public void FrontMatterThatDiffersOnlyInItsTitleSharesAnEntry()
	{
		var mermaid = new Mermaid();

		var one = mermaid.ResolveStyles(mermaid.Parse(Dark));
		var two = mermaid.ResolveStyles(mermaid.Parse(Dark.Replace("title: One", "title: Two", StringComparison.Ordinal)));

		Verify(() => ReferenceEquals(one, two));
		Verify(() => one.Key.HasCallConfig);
		Verify(() => one.Config.Theme == "dark");
		Verify(() => one.DiagramType == "flowchart-v2");
	}

	[Test]
	public void DocumentConfigGetsAnEntryOfItsOwn()
	{
		var mermaid = new Mermaid();

		var plain = mermaid.ResolveStyles(mermaid.Parse(Flowchart));
		var dark = mermaid.ResolveStyles(mermaid.Parse(Dark));
		var forest = mermaid.ResolveStyles(mermaid.Parse("%%{init: {\"theme\": \"forest\"}}%%\n" + Flowchart));

		Verify(() => !plain.Key.HasCallConfig);
		Verify(() => plain.Config.Theme == "redux-color");
		Verify(() => dark.Config.Theme == "dark");
		Verify(() => forest.Config.Theme == "forest");
		Verify(() => forest.Key.HasCallConfig);
		Verify(() => ReferenceEquals(plain, mermaid.ResolveStyles("flowchart-v2")));
	}

	[Test]
	public void PassedInStylesThatFitSkipTheCache()
	{
		var cache = new CountingCache(new MermaidStyleCache());
		var mermaid = new Mermaid(styleCache: cache);
		var document = mermaid.Parse(Dark);
		var styles = mermaid.ResolveStyles(document);
		var expected = mermaid.RenderSvg(document);
		var asked = cache.Asked;

		var svg = mermaid.RenderSvg(document, new RenderOptions { Styles = styles });

		Verify(() => cache.Asked == asked);
		Verify(() => svg == expected);
	}

	[Test]
	public void PassedInStylesThatDoNotFitAreLeftForTheCache()
	{
		var cache = new CountingCache(new MermaidStyleCache());
		var mermaid = new Mermaid(styleCache: cache);
		var pie = mermaid.ResolveStyles("pie");
		var dark = mermaid.ResolveStyles(mermaid.Parse(Dark));
		var document = mermaid.Parse(Flowchart);
		var expected = new Mermaid().RenderSvg(document);
		var asked = cache.Asked;

		var withPie = mermaid.RenderSvg(document, new RenderOptions { Styles = pie });
		var withDark = mermaid.RenderSvg(document, new RenderOptions { Styles = dark });
		var fromOtherThemes = mermaid.RenderSvg(document, new RenderOptions { Styles = new Mermaid(themes: new RenamedThemes()).ResolveStyles("flowchart-v2") });

		Verify(() => cache.Asked == asked + 3);
		Verify(() => withPie == expected);
		Verify(() => withDark == expected);
		Verify(() => fromOtherThemes == expected);
	}

	[Test]
	public void ACacheThatKeepsNothingResolvesEachRender()
	{
		var cache = new CountingCache(MermaidStyleCache.None);
		var mermaid = new Mermaid(styleCache: cache);

		var first = mermaid.RenderSvg(Flowchart);
		var second = mermaid.RenderSvg(Flowchart);

		Verify(() => cache.Created == 2);
		Verify(() => second == first);
		Verify(() => !ReferenceEquals(mermaid.ResolveStyles("pie"), mermaid.ResolveStyles("pie")));
	}

	[Test]
	public void ANewSiteConfigOfEqualValueOnEachCallUsesOneEntry()
	{
		var cache = new MermaidStyleCache();
		var mermaid = new Mermaid(styleCache: cache);

		for (var i = 0; i < 100; i++)
		{
			mermaid.RenderSvg(Flowchart, new RenderOptions { SiteConfig = Site("dark") });
		}

		Verify(() => cache.Count == 1);
		Verify(() => mermaid.ResolveStyles("flowchart-v2", new RenderOptions { SiteConfig = Site("dark") }).Config.Theme == "dark");
	}

	[Test]
	public void SiteConfigsBeyondTheCapacityEvictTheLeastRecentlyUsed()
	{
		var cache = new CountingCache(new MermaidStyleCache(capacity: 2));
		var mermaid = new Mermaid(styleCache: cache);
		MermaidStyles Resolve(string theme) => mermaid.ResolveStyles("pie", new RenderOptions { SiteConfig = Site(theme) });

		Resolve("dark");
		Resolve("forest");
		Resolve("dark");
		Resolve("neutral");
		var created = cache.Created;
		Resolve("dark");
		Resolve("neutral");
		var kept = cache.Created;
		Resolve("forest");

		Verify(() => created == 3);
		Verify(() => kept == 3);
		Verify(() => cache.Created == 4);
		Verify(() => ((MermaidStyleCache)cache.Inner).Count == 2);
	}

	[Test]
	public void ADefaultCacheOfNoCapacityKeepsOnlyTheInstanceConfig()
	{
		var cache = new MermaidStyleCache(capacity: 0);
		var mermaid = new Mermaid(styleCache: cache);

		mermaid.RenderSvg(Flowchart);
		mermaid.RenderSvg(Dark);
		mermaid.RenderSvg(Flowchart, new RenderOptions { SiteConfig = Site("dark") });

		Verify(() => cache.Count == 1);
	}

	[Test]
	public void LockedKeysApplyToTheSiteConfigOfACall()
	{
		var mermaid = new Mermaid(new MermaidOptions { LockedKeys = ["theme"] });
		var document = mermaid.Parse("%%{init: {\"theme\": \"forest\"}}%%\npie\n  \"a\": 1\n");

		var styles = mermaid.ResolveStyles(document, new RenderOptions { SiteConfig = Site("dark") });
		var unlocked = new Mermaid().ResolveStyles(document, new RenderOptions { SiteConfig = Site("dark") });

		Verify(() => styles.Config.Theme == "dark");
		Verify(() => unlocked.Config.Theme == "forest");
		Verify(() => styles.Key.SiteConfig!["secure"]!.Items.Count == 1);
	}

	[Test]
	public void TheThemeProviderIsPartOfTheKey()
	{
		var cache = new MermaidStyleCache();
		var renamed = new Mermaid(themes: new RenamedThemes(), styleCache: cache);
		var mermaid = new Mermaid(styleCache: cache);
		var source = "%%{init: {\"theme\": \"night\"}}%%\npie\n  \"a\": 1\n";

		var night = renamed.ResolveStyles(renamed.Parse(source));
		var unknown = mermaid.ResolveStyles(mermaid.Parse(source));

		Verify(() => night.Config.Theme == "night");
		Verify(() => unknown.Config.Theme == "default");
		Verify(() => cache.Count == 2);
	}

	[Test]
	public void InstancesWithEqualSiteConfigsShareAnEntry()
	{
		var cache = new MermaidStyleCache();
		var one = new Mermaid(new MermaidOptions { SiteConfig = Site("dark") }, styleCache: cache);
		var two = new Mermaid(new MermaidOptions { SiteConfig = Site("dark"), Output = SvgOutput.Attributes }, styleCache: cache);

		Verify(() => ReferenceEquals(one.ResolveStyles("pie"), two.ResolveStyles("pie")));
		Verify(() => cache.Count == 1);
	}

	[Test]
	public void AResolutionThatThrowsKeepsNothing()
	{
		var cache = new MermaidStyleCache();
		var mermaid = new Mermaid(styleCache: cache);
		var source = "%%{init: {\"theme\": \"base\", \"themeVariables\": {\"primaryColor\": \"411d4e\"}}}%%\n" + Flowchart;

		Throws<MermaidParseException>(() => mermaid.RenderSvg(source));
		Throws<MermaidParseException>(() => mermaid.RenderSvg(source));

		Verify(() => cache.Count == 0);
	}

	[Test]
	public void ResolvingTheStylesOfATypeNoModuleDrawsThrows()
	{
		Throws<NotSupportedException>(() => new Mermaid().ResolveStyles("eventmodeling"));
	}

	[Test]
	public void ACachedResolutionAllocatesOnlyTheKey()
	{
		var mermaid = new Mermaid();
		var document = mermaid.Parse(Flowchart);

		Allocations.ShouldAllocateExactly(56, () => mermaid.ResolveStyles("pie"));
		Allocations.ShouldAllocateExactly(56, () => mermaid.ResolveStyles(document));
	}

	[Test]
	public void AModuleAHostAddsGetsEntriesOfItsOwn()
	{
		var cache = new MermaidStyleCache();
		var core = new Mermaid(styleCache: cache);
		var hosted = new Mermaid(modules: [new SplashTheMusical.Diagrams.Pie.PieModule()], styleCache: cache);
		var other = new Mermaid(styleCache: cache);

		var coreStyles = core.ResolveStyles("pie");
		var hostedStyles = hosted.ResolveStyles("pie");

		Verify(() => !ReferenceEquals(coreStyles, hostedStyles));
		Verify(() => !coreStyles.Key.Equals(hostedStyles.Key));
		Verify(() => ReferenceEquals(coreStyles, other.ResolveStyles("pie")));
		Verify(() => cache.Count == 2);
		Verify(() => hosted.RenderSvg("pie\n  \"a\": 1\n", new RenderOptions { Styles = coreStyles }) == new Mermaid(modules: [new SplashTheMusical.Diagrams.Pie.PieModule()], styleCache: MermaidStyleCache.None).RenderSvg("pie\n  \"a\": 1\n"));
	}

	[Test]
	public async Task ManyThreadsGetTheSameSvg()
	{
		var sources = new[] { Flowchart, Dark, "pie\n  \"a\": 1\n", "sequenceDiagram\n  A->>B: hi\n" };
		var expected = sources.Select(source => new Mermaid(styleCache: MermaidStyleCache.None).RenderSvg(source)).ToArray();
		var mermaid = new Mermaid(styleCache: new MermaidStyleCache(capacity: 1));
		var svgs = new string[256];

		await Task.WhenAll(Enumerable.Range(0, svgs.Length).Select(i => Task.Run(() => svgs[i] = mermaid.RenderSvg(sources[i % sources.Length]))));

		var wrong = Enumerable.Range(0, svgs.Length).Where(i => svgs[i] != expected[i % sources.Length]).ToList();
		Verify(!wrong.Any(), $"{string.Join(", ", wrong)}");
	}

	[Test]
	public void AContextMadeFromAConfigHoldsIt()
	{
		var config = MermaidConfig.Resolve(null, new Mermaid().Parse(Flowchart), "flowchart-v2");

		var context = new DiagramRenderContext(config, "id", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Default);

		Verify(() => ReferenceEquals(context.Config, config));
		Verify(() => ReferenceEquals(context.Styles.Config, config));
		Verify(() => !context.Styles.Key.Equals(new Mermaid().ResolveStyles("flowchart-v2").Key));
	}

	private static MermaidValue Site(string theme) => MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["theme"] = MermaidValue.FromString(theme),
	});

	/// <summary>Counts the lookups of the cache it wraps and the resolutions they make.</summary>
	private sealed class CountingCache(IMermaidStyleCache inner) : IMermaidStyleCache
	{
		private int _asked;
		private int _created;

		public IMermaidStyleCache Inner => inner;

		public int Asked => _asked;

		public int Created => _created;

		public MermaidStyles GetOrAdd(MermaidStyleKey key, Func<MermaidStyleKey, MermaidStyles> create)
		{
			Interlocked.Increment(ref _asked);
			return inner.GetOrAdd(key, k =>
			{
				Interlocked.Increment(ref _created);
				return create(k);
			});
		}
	}

	/// <summary>mermaid's themes, with <c>night</c> for <c>dark</c>.</summary>
	private sealed class RenamedThemes : IThemeProvider
	{
		public bool HasTheme(string name) => name == "night" || (name != "dark" && MermaidThemes.Default.HasTheme(name));

		public MermaidValue GetThemeVariables(string name, MermaidValue? overrides) =>
			MermaidThemes.Default.GetThemeVariables(name == "night" ? "dark" : name, overrides);
	}
}
