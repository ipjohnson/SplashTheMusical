using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class StyleCacheTests
{
	private const string Flowchart = "flowchart LR\n  A --> B\n";

	private const string Gantt = "gantt\n  dateFormat YYYY-MM-DD\n  todayMarker off\n  section Garden\n  Dig : crit, 2026-01-05, 3d\n  Plant : 2d\n";

	private const string Dark = "---\ntitle: One\nconfig:\n  theme: dark\n---\nflowchart LR\n  A --> B\n";

	[VerifyTest]
	public void RendersOfOneTypeResolveTheStylesOnce()
	{
		var cache = new CountingCache(new MermaidStyleCache());
		var mermaid = new Mermaid(styleCache: cache);

		var first = mermaid.RenderSvg(Flowchart);
		mermaid.RenderSvg("flowchart TD\n  C --> D\n");
		var again = mermaid.RenderSvg(Flowchart);

		cache.Created.Should().Be(1);
		cache.Asked.Should().Be(3);
		again.Should().Be(first);
		first.Should().Be(new Mermaid(styleCache: MermaidStyleCache.None).RenderSvg(Flowchart));
	}

	[VerifyTest]
	public void FrontMatterThatDiffersOnlyInItsTitleSharesAnEntry()
	{
		var mermaid = new Mermaid();

		var one = mermaid.ResolveStyles(mermaid.Parse(Dark));
		var two = mermaid.ResolveStyles(mermaid.Parse(Dark.Replace("title: One", "title: Two", StringComparison.Ordinal)));

		one.Should().BeSameAs(two);
		one.Key.HasCallConfig.Should().BeTrue();
		one.Config.Theme.Should().Be("dark");
		one.DiagramType.Should().Be("flowchart-v2");
	}

	[VerifyTest]
	public void DocumentConfigGetsAnEntryOfItsOwn()
	{
		var mermaid = new Mermaid();

		var plain = mermaid.ResolveStyles(mermaid.Parse(Flowchart));
		var dark = mermaid.ResolveStyles(mermaid.Parse(Dark));
		var forest = mermaid.ResolveStyles(mermaid.Parse("%%{init: {\"theme\": \"forest\"}}%%\n" + Flowchart));

		plain.Key.HasCallConfig.Should().BeFalse();
		plain.Config.Theme.Should().Be("redux-color");
		dark.Config.Theme.Should().Be("dark");
		forest.Config.Theme.Should().Be("forest");
		forest.Key.HasCallConfig.Should().BeTrue();
		plain.Should().BeSameAs(mermaid.ResolveStyles("flowchart-v2"));
	}

	[VerifyTest]
	public void PassedInStylesThatFitSkipTheCache()
	{
		var cache = new CountingCache(new MermaidStyleCache());
		var mermaid = new Mermaid(styleCache: cache);
		var document = mermaid.Parse(Dark);
		var styles = mermaid.ResolveStyles(document);
		var expected = mermaid.RenderSvg(document);
		var asked = cache.Asked;

		var svg = mermaid.RenderSvg(document, new RenderOptions { Styles = styles });

		cache.Asked.Should().Be(asked);
		svg.Should().Be(expected);
	}

	[VerifyTest]
	public void StylesKeepTheFirstLayoutValueAndRefuseOneOfAnotherClass()
	{
		var styles = new Mermaid(styleCache: new MermaidStyleCache()).ResolveStyles("pie");

		var kept = styles.LayoutValue("first", static s => new StringBuilder(s), static value => value as StringBuilder);

		styles.LayoutValue("second", static s => new StringBuilder(s), static value => value as StringBuilder).Should().BeSameAs(kept);
		kept.ToString().Should().Be("first");
		Throws<InvalidOperationException>(() => styles.LayoutValue(0, static _ => new int[1], static value => value as int[]));
	}

	[VerifyTest]
	public void StylesKeepTheirTones()
	{
		var mermaid = new Mermaid(styleCache: new MermaidStyleCache());
		mermaid.RenderSvg(Gantt);
		var styles = mermaid.ResolveStyles(mermaid.Parse(Gantt));

		var tones = styles.Tones;
		var colors = KeptColors(styles);
		mermaid.RenderSvg(Gantt);

		styles.Tones.Should().BeSameAs(tones);
		KeptColors(styles).Should().BeSameAs(colors);
	}

	[VerifyTest]
	public void EachThemeAndEachLookHasTonesOfItsOwn()
	{
		var mermaid = new Mermaid(styleCache: new MermaidStyleCache());
		RenderOptions[] options =
		[
			new() { SiteConfig = Site("default") },
			new() { SiteConfig = Site("dark") },
			new() { Look = "midnight" },
			new() { Look = "calm" },
		];

		foreach (var option in options)
		{
			mermaid.RenderSvg(Gantt, option).Should().Be(new Mermaid(styleCache: MermaidStyleCache.None).RenderSvg(Gantt, option));
			var styles = mermaid.ResolveStyles("gantt", option);
			var made = DiagramTones.From(styles.Config.ThemeVariables, styles.Key.Site.LookRoles);
			foreach (var tone in Enum.GetValues<DiagramTone>())
			{
				styles.Tones[tone].Fill.Should().Be(made[tone].Fill);
				styles.Tones[tone].Outline.Should().Be(made[tone].Outline);
			}
		}

		options.Select(o => mermaid.ResolveStyles("gantt", o).Tones[DiagramTone.Active].Fill).Distinct().Should().HaveCount(options.Length);
	}

	// Throws when the chart's render kept no colours.
	private static GanttColors KeptColors(MermaidStyles styles) =>
		styles.LayoutValue(0, static _ => throw new InvalidOperationException("The render kept no colours."), static value => value as GanttColors);

	[VerifyTest]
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

		cache.Asked.Should().Be(asked + 3);
		withPie.Should().Be(expected);
		withDark.Should().Be(expected);
		fromOtherThemes.Should().Be(expected);
	}

	[VerifyTest]
	public void ACacheThatKeepsNothingResolvesEachRender()
	{
		var cache = new CountingCache(MermaidStyleCache.None);
		var mermaid = new Mermaid(styleCache: cache);

		var first = mermaid.RenderSvg(Flowchart);
		var second = mermaid.RenderSvg(Flowchart);

		cache.Created.Should().Be(2);
		second.Should().Be(first);
		mermaid.ResolveStyles("pie").Should().NotBeSameAs(mermaid.ResolveStyles("pie"));
	}

	[VerifyTest]
	public void ANewSiteConfigOfEqualValueOnEachCallUsesOneEntry()
	{
		var cache = new MermaidStyleCache();
		var mermaid = new Mermaid(styleCache: cache);

		for (var i = 0; i < 100; i++)
		{
			mermaid.RenderSvg(Flowchart, new RenderOptions { SiteConfig = Site("dark") });
		}

		cache.Count.Should().Be(1);
		mermaid.ResolveStyles("flowchart-v2", new RenderOptions { SiteConfig = Site("dark") }).Config.Theme.Should().Be("dark");
	}

	[VerifyTest]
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

		created.Should().Be(3);
		kept.Should().Be(3);
		cache.Created.Should().Be(4);
		((MermaidStyleCache)cache.Inner).Count.Should().Be(2);
	}

	[VerifyTest]
	public void ADefaultCacheOfNoCapacityKeepsOnlyTheInstanceConfig()
	{
		var cache = new MermaidStyleCache(capacity: 0);
		var mermaid = new Mermaid(styleCache: cache);

		mermaid.RenderSvg(Flowchart);
		mermaid.RenderSvg(Dark);
		mermaid.RenderSvg(Flowchart, new RenderOptions { SiteConfig = Site("dark") });

		cache.Count.Should().Be(1);
	}

	[VerifyTest]
	public void LockedKeysApplyToTheSiteConfigOfACall()
	{
		var mermaid = new Mermaid(new MermaidOptions { LockedKeys = ["theme"] });
		var document = mermaid.Parse("%%{init: {\"theme\": \"forest\"}}%%\npie\n  \"a\": 1\n");

		var styles = mermaid.ResolveStyles(document, new RenderOptions { SiteConfig = Site("dark") });
		var unlocked = new Mermaid().ResolveStyles(document, new RenderOptions { SiteConfig = Site("dark") });

		styles.Config.Theme.Should().Be("dark");
		unlocked.Config.Theme.Should().Be("forest");
		styles.Key.SiteConfig!["secure"]!.Items.Should().HaveCount(1);
	}

	[VerifyTest]
	public void TheThemeProviderIsPartOfTheKey()
	{
		var cache = new MermaidStyleCache();
		var renamed = new Mermaid(themes: new RenamedThemes(), styleCache: cache);
		var mermaid = new Mermaid(styleCache: cache);
		var source = "%%{init: {\"theme\": \"night\"}}%%\npie\n  \"a\": 1\n";

		var night = renamed.ResolveStyles(renamed.Parse(source));
		var unknown = mermaid.ResolveStyles(mermaid.Parse(source));

		night.Config.Theme.Should().Be("night");
		unknown.Config.Theme.Should().Be("default");
		cache.Count.Should().Be(2);
	}

	[VerifyTest]
	public void InstancesWithEqualSiteConfigsShareAnEntry()
	{
		var cache = new MermaidStyleCache();
		var one = new Mermaid(new MermaidOptions { SiteConfig = Site("dark") }, styleCache: cache);
		var two = new Mermaid(new MermaidOptions { SiteConfig = Site("dark"), Output = SvgOutput.Attributes }, styleCache: cache);

		one.ResolveStyles("pie").Should().BeSameAs(two.ResolveStyles("pie"));
		cache.Count.Should().Be(1);
	}

	[VerifyTest]
	public void AResolutionThatThrowsKeepsNothing()
	{
		var cache = new MermaidStyleCache();
		var mermaid = new Mermaid(styleCache: cache);
		var source = "%%{init: {\"theme\": \"base\", \"themeVariables\": {\"primaryColor\": \"411d4e\"}}}%%\n" + Flowchart;

		Throws<MermaidParseException>(() => mermaid.RenderSvg(source));
		Throws<MermaidParseException>(() => mermaid.RenderSvg(source));

		cache.Count.Should().Be(0);
	}

	[VerifyTest]
	public void ResolvingTheStylesOfATypeNoModuleDrawsThrows()
	{
		Throws<NotSupportedException>(() => new Mermaid().ResolveStyles("notADiagram"));
	}

	[VerifyTest]
	public void ACachedResolutionAllocatesOnlyTheKey()
	{
		var mermaid = new Mermaid();
		var document = mermaid.Parse(Flowchart);

		Allocations.ShouldAllocateExactly(56, () => mermaid.ResolveStyles("pie"));
		Allocations.ShouldAllocateExactly(56, () => mermaid.ResolveStyles(document));
	}

	[VerifyTest]
	public void AModuleAHostAddsGetsEntriesOfItsOwn()
	{
		var cache = new MermaidStyleCache();
		var core = new Mermaid(styleCache: cache);
		var hosted = new Mermaid(modules: [new SplashTheMusical.Diagrams.Pie.PieModule()], styleCache: cache);
		var other = new Mermaid(styleCache: cache);

		var coreStyles = core.ResolveStyles("pie");
		var hostedStyles = hosted.ResolveStyles("pie");

		coreStyles.Should().NotBeSameAs(hostedStyles);
		coreStyles.Key.Equals(hostedStyles.Key).Should().BeFalse();
		coreStyles.Should().BeSameAs(other.ResolveStyles("pie"));
		cache.Count.Should().Be(2);
		hosted.RenderSvg("pie\n  \"a\": 1\n", new RenderOptions { Styles = coreStyles }).Should().Be(new Mermaid(modules: [new SplashTheMusical.Diagrams.Pie.PieModule()], styleCache: MermaidStyleCache.None).RenderSvg("pie\n  \"a\": 1\n"));
	}

	[VerifyTest]
	public async Task ManyThreadsGetTheSameSvg()
	{
		var sources = new[] { Flowchart, Dark, "pie\n  \"a\": 1\n", "sequenceDiagram\n  A->>B: hi\n" };
		var expected = sources.Select(source => new Mermaid(styleCache: MermaidStyleCache.None).RenderSvg(source)).ToArray();
		var mermaid = new Mermaid(styleCache: new MermaidStyleCache(capacity: 1));
		var svgs = new string[256];

		await Task.WhenAll(Enumerable.Range(0, svgs.Length).Select(i => Task.Run(() => svgs[i] = mermaid.RenderSvg(sources[i % sources.Length]))));

		var wrong = Enumerable.Range(0, svgs.Length).Where(i => svgs[i] != expected[i % sources.Length]).ToList();
		wrong.Should().BeEmpty($"{string.Join(", ", wrong)}");
	}

	[VerifyTest]
	public void AContextMadeFromAConfigHoldsIt()
	{
		var config = MermaidConfig.Resolve(null, new Mermaid().Parse(Flowchart), "flowchart-v2");

		var context = new DiagramRenderContext(config, "id", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Default);

		context.Config.Should().BeSameAs(config);
		context.Styles.Config.Should().BeSameAs(config);
		context.Styles.Key.Equals(new Mermaid().ResolveStyles("flowchart-v2").Key).Should().BeFalse();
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
