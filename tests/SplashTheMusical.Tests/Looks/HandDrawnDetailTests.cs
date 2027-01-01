using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Config;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// <see cref="LookOptions.HandDrawnDetail"/> and the config's <c>handDrawn</c>: the light drawing's size, allocation,
/// edges and outputs against the heavy one and the classic look on handDrawn corpus cases, the default, which is light,
/// and the heavy drawing, which draws what mermaid.js draws.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class HandDrawnDetailTests
{
	private const string ErCase = "er/e2e-er-diagram-visual-check-a-not-so-simple-er-diagram-handdrawn-look";

	// The SHA-256 of ErCase's SVG with each number to 2 decimals, as HandDrawnDetail.Heavy draws it with the default
	// layout, so a platform's last digit does not fail it.
	private const string ErCaseHash = "2c7982f92393c791b4ec87de2d98f6a25ebe9e7d1859cdc334525185ca1f62a6";

	private static readonly Mermaid Heavy = Make(HandDrawnDetail.Heavy, SvgOutput.Stylesheet);

	private static readonly Mermaid Light = Make(HandDrawnDetail.Light, SvgOutput.Stylesheet);

	private static readonly Mermaid LightAttributes = Make(HandDrawnDetail.Light, SvgOutput.Attributes);

	// The classic look of the same source, whose config a diagram cannot change the look of.
	private static readonly Mermaid Classic = new(new MermaidOptions
	{
		// An ER diagram in the handDrawn look keeps mermaid.js's layout, which the classic look has only here.
		Look = "mermaid",
		Limits = ResourceLimits.Unlimited,
		SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["look"] = MermaidValue.FromString("classic") }),
		LockedKeys = [.. new MermaidConfig().Secure ?? [], "look"],
	});

	/// <summary>A large class, ER and venn case in the handDrawn look, by corpus path.</summary>
	public static IEnumerable<string> Cases() =>
	[
		BenchmarkSet.Find("class-large").CorpusCase,
		"er/e2e-er-diagram-visual-check-entities-with-keys-and-comments-handdrawn-look",
		BenchmarkSet.Find("venn-large").CorpusCase,
	];

	[VerifyTest]
	public void TheDefaultIsLight()
	{
		LookOptions.Default.HandDrawnDetail.Should().Be(HandDrawnDetail.Light);
		new LookOptions().HandDrawnDetail.Should().Be(HandDrawnDetail.Light);
		Mermaid.Default.RenderSvg(Source(ErCase)).Should().Be(Light.RenderSvg(Source(ErCase)));
	}

	[VerifyTest]
	public void HeavyDrawsWhatTheLookDrewBeforeTheOption()
	{
		Hash(StmLookSnapshotTests.Normalized(Heavy.RenderSvg(Source(ErCase)))).Should().Be(ErCaseHash);
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheLightSvgIsAtMost15PercentOfTheHeavy(string name)
	{
		var source = Source(name);
		var heavy = Heavy.RenderSvg(source);
		var light = Light.RenderSvg(source);

		light.Length.Should().BeLessThanOrEqualTo(heavy.Length * 15 / 100, $"{name}: {light.Length} of {heavy.Length}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheLightRenderAllocatesLessThanTheHeavy(string name)
	{
		var source = Source(name);
		var heavy = Allocations.Measure(() => Heavy.RenderSvg(source));
		var light = Allocations.Measure(() => Light.RenderSvg(source));

		light.Should().BeLessThan(heavy, name);
	}

	[VerifyTest]
	[Row("class-large")]
	[Row("requirement-small")]
	public void ALightSvgWhoseFillsCoverIsNoMoreThanAThirdLargerThanTheClassic(string benchmark)
	{
		var source = Source(BenchmarkSet.Find(benchmark).CorpusCase);
		var light = Light.RenderSvg(source);
		var classic = Classic.RenderSvg(source);

		light.Length.Should().BeLessThanOrEqualTo(classic.Length * 4 / 3, $"{benchmark}: {light.Length} to {classic.Length}");
	}

	[VerifyTest]
	[Row("class-large")]
	[Row("requirement-small")]
	public void ALightRenderWhoseFillsCoverAllocatesNoMoreThanTwiceTheClassic(string benchmark)
	{
		var source = Source(BenchmarkSet.Find(benchmark).CorpusCase);
		var classic = Allocations.Measure(() => Classic.RenderSvg(source));
		var light = Allocations.Measure(() => Light.RenderSvg(source));

		light.Should().BeLessThanOrEqualTo(classic * 2, benchmark);
	}

	[VerifyTest]
	[Row("class-large")]
	[Row("requirement-small")]
	public void ALightFillThatCoversItsShapeIsNotDrawnAsLines(string benchmark)
	{
		var source = Source(BenchmarkSet.Find(benchmark).CorpusCase);

		Paths(Light.RenderSvg(source)).Max(Moves).Should().BeLessThanOrEqualTo(20);
		Paths(Heavy.RenderSvg(source)).Max(Moves).Should().BeGreaterThan(20);
	}

	[VerifyTest]
	public void ALightVennKeepsItsHachureLines()
	{
		var source = Source(BenchmarkSet.Find("venn-large").CorpusCase);

		Paths(Light.RenderSvg(source)).Max(Moves).Should().BeGreaterThan(20);
	}

	[VerifyTest]
	[Row(ErCase)]
	[Row("class/e2e-class-diagram-nightly-check-handdrawn-hd-should-render-nested-namespaces-with-dot-notation")]
	[Row("swimlanes/e2e-swimlanes-pr-check-16-intake-cycle-lr")]
	public void ALightEdgeHasTheClassicPathSoItsMarkersHaveTheClassicAngles(string name)
	{
		var source = Source(name);
		var light = EdgePaths(Light.RenderSvg(source));

		light.Should().NotBeEmpty();
		VerifyEquivalent(light, EdgePaths(Classic.RenderSvg(source)));
	}

	[VerifyTest]
	public void ALightNodeHasTheClassicSizeSoTheDiagramHasTheClassicCanvas()
	{
		var source = Source(ErCase);

		ViewBox(Light.RenderSvg(source)).Should().Be(ViewBox(Classic.RenderSvg(source)));
		ViewBox(Heavy.RenderSvg(source)).Should().NotBe(ViewBox(Classic.RenderSvg(source)));
	}

	[VerifyTest]
	public void ALightSwimlaneKeepsItsTintAsOneLineTheStylesheetColours()
	{
		var svg = XDocument.Parse(Light.RenderSvg(Source(BenchmarkSet.Find("swimlanes-medium").CorpusCase)));
		var bodies = svg.Descendants().Where(e => (string?)e.Attribute("class") == "swimlane-body").ToList();

		bodies.Should().NotBeEmpty();
		foreach (var body in bodies)
		{
			var fill = body.Elements().First(e => e.Name.LocalName == "path");
			Moves((string)fill.Attribute("d")!).Should().Be(1);
			double.Parse((string)fill.Attribute("stroke-width")!, CultureInfo.InvariantCulture).Should().BeGreaterThan(50);
		}
	}

	[VerifyTest]
	public void TheConfigAsksForTheHeavyDrawing()
	{
		var source = Source(ErCase);
		var heavy = Heavy.RenderSvg(source);
		var frontMatter = source.Replace("look: handDrawn", "look: handDrawn\n  handDrawn: heavy", StringComparison.Ordinal);
		var directive = source.Insert(source.IndexOf("\n---", 3, StringComparison.Ordinal) + 5, "%%{init: {\"handDrawn\": \"heavy\"}}%%\n");
		var site = new Mermaid(new MermaidOptions
		{
			Limits = ResourceLimits.Unlimited,
			SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["handDrawn"] = MermaidValue.FromString("heavy") }),
		});

		frontMatter.Should().NotBe(source);
		Mermaid.Default.RenderSvg(frontMatter).Should().Be(heavy);
		Mermaid.Default.RenderSvg(directive).Should().Be(heavy);
		site.RenderSvg(source).Should().Be(heavy);
	}

	[VerifyTest]
	public void TheConfigsLightWinsOverAHeavyLookAndAnyOtherValueIsIgnored()
	{
		var source = Source(ErCase);
		var light = Light.RenderSvg(source);

		Heavy.RenderSvg(source.Replace("look: handDrawn", "look: handDrawn\n  handDrawn: light", StringComparison.Ordinal)).Should().Be(light);
		Mermaid.Default.RenderSvg(source.Replace("look: handDrawn", "look: handDrawn\n  handDrawn: exact", StringComparison.Ordinal)).Should().Be(light);
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void BothOutputsOfALightCaseHaveTheSameElementsAndPaths(string name)
	{
		var source = Source(name);

		VerifyEquivalent(Drawn(LightAttributes.RenderSvg(source)), Drawn(Light.RenderSvg(source)));
	}

	[VerifyTest]
	public void TheLightSvgIsTheSameOnEachRender()
	{
		var source = Source(ErCase);

		Light.RenderSvg(source).Should().Be(Light.RenderSvg(source));
	}

	private static Mermaid Make(HandDrawnDetail detail, SvgOutput output) =>
		new(new MermaidOptions { Look = "detail", Output = output, Limits = ResourceLimits.Unlimited }, looks: [new DetailLook(detail)]);

	private static string Source(string name) => BenchmarkSet.Read(Repository.Resolve("corpus"), name);

	private static string Hash(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

	/// <summary>The <c>d</c> of each path, in document order.</summary>
	private static List<string> Paths(string svg) =>
		[.. XDocument.Parse(svg).Descendants().Where(e => e.Name.LocalName == "path").Select(e => (string?)e.Attribute("d") ?? "")];

	/// <summary>The <c>d</c> of each path with a marker, which is an edge, in document order.</summary>
	private static List<string> EdgePaths(string svg) =>
		[.. XDocument.Parse(svg).Descendants()
			.Where(e => e.Name.LocalName == "path" && (e.Attribute("marker-start") is not null || e.Attribute("marker-end") is not null))
			.Select(e => (string?)e.Attribute("d") ?? "")];

	/// <summary>The strokes of a path: its moves, absolute and relative.</summary>
	private static int Moves(string d) => d.Count(c => c is 'M' or 'm');

	private static string ViewBox(string svg) => (string)XDocument.Parse(svg).Root!.Attribute("viewBox")!;

	/// <summary>
	/// Each element with its <c>d</c> when it has one, in document order, but the stylesheet and the arrowheads: a
	/// <c>marker</c> in a <c>defs</c> in the stylesheet output, and a clip and a clipped group in the attribute output,
	/// which <c>AttributeOutputTests</c> holds.
	/// </summary>
	private static List<string> Drawn(string svg)
	{
		var drawn = new List<string>();
		Walk(XDocument.Parse(svg).Root!);
		return drawn;

		void Walk(XElement element)
		{
			var name = element.Name.LocalName;
			if (name is "style" or "defs" or "marker" or "clipPath"
				|| ((string?)element.Attribute("clip-path"))?.Contains("marker-clip", StringComparison.Ordinal) == true
				|| (name == "text" && !element.Nodes().Any()))
			{
				return;
			}

			drawn.Add($"{name} {(string?)element.Attribute("d")}");
			foreach (var child in element.Elements())
			{
				Walk(child);
			}
		}
	}

	private sealed class DetailLook(HandDrawnDetail detail) : IDiagramLook
	{
		public string Name => "detail";

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options { get; } = new() { HandDrawnDetail = detail };
	}
}
