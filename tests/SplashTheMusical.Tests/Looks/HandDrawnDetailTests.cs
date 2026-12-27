using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Config;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// <see cref="LookOptions.HandDrawnDetail"/>: the light drawing's size, allocation, paint and outputs against the exact
/// one on handDrawn corpus cases, and the default, which draws what mermaid.js draws.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class HandDrawnDetailTests
{
	private const string ErCase = "er/e2e-er-diagram-visual-check-a-not-so-simple-er-diagram-handdrawn-look";

	// The SHA-256 of ErCase's SVG with each number to 2 decimals, as Mermaid.Default draws it with its default layout
	// and the default HandDrawnDetail, so a platform's last digit does not fail it.
	private const string ErCaseHash = "907de37aac52e0e3ccdbff49fe0ff78b4daa9df172aa01e161ada6a0b857bc3e";

	private static readonly Mermaid Exact = Make(HandDrawnDetail.Exact, SvgOutput.Stylesheet);

	private static readonly Mermaid Light = Make(HandDrawnDetail.Light, SvgOutput.Stylesheet);

	private static readonly Mermaid LightAttributes = Make(HandDrawnDetail.Light, SvgOutput.Attributes);

	// The classic look of the same source, whose config a diagram cannot change the look of.
	private static readonly Mermaid Classic = new(new MermaidOptions
	{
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
	public void TheDefaultIsExact()
	{
		LookOptions.Default.HandDrawnDetail.Should().Be(HandDrawnDetail.Exact);
		new LookOptions().HandDrawnDetail.Should().Be(HandDrawnDetail.Exact);
	}

	[VerifyTest]
	public void TheDefaultDrawsAsBefore()
	{
		var source = Source(ErCase);
		var svg = Mermaid.Default.RenderSvg(source);

		Exact.RenderSvg(source).Should().Be(svg);
		Hash(StmLookSnapshotTests.Normalized(svg)).Should().Be(ErCaseHash);
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheLightSvgIsAtMost15PercentOfTheExact(string name)
	{
		var source = Source(name);
		var exact = Exact.RenderSvg(source);
		var light = Light.RenderSvg(source);

		light.Length.Should().BeLessThanOrEqualTo(exact.Length * 15 / 100, $"{name}: {light.Length} of {exact.Length}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void TheLightRenderAllocatesLessThanTheExact(string name)
	{
		var source = Source(name);
		var exact = Allocations.Measure(() => Exact.RenderSvg(source));
		var light = Allocations.Measure(() => Light.RenderSvg(source));

		light.Should().BeLessThan(exact, name);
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
		Paths(Exact.RenderSvg(source)).Max(Moves).Should().BeGreaterThan(20);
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
		ViewBox(Exact.RenderSvg(source)).Should().NotBe(ViewBox(Classic.RenderSvg(source)));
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
	public void TheConfigAsksForTheLightDrawing()
	{
		var source = Source(ErCase);
		var light = Light.RenderSvg(source);
		var frontMatter = source.Replace("look: handDrawn", "look: handDrawn\n  handDrawnDetail: light", StringComparison.Ordinal);
		var directive = source.Insert(source.IndexOf("\n---", 3, StringComparison.Ordinal) + 5, "%%{init: {\"handDrawnDetail\": \"light\"}}%%\n");
		var site = new Mermaid(new MermaidOptions
		{
			Limits = ResourceLimits.Unlimited,
			SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["handDrawnDetail"] = MermaidValue.FromString("light") }),
		});

		frontMatter.Should().NotBe(source);
		Mermaid.Default.RenderSvg(frontMatter).Should().Be(light);
		Mermaid.Default.RenderSvg(directive).Should().Be(light);
		site.RenderSvg(source).Should().Be(light);
	}

	[VerifyTest]
	public void TheConfigsExactWinsOverALightLookAndAnyOtherValueIsIgnored()
	{
		var source = Source(ErCase);
		var exact = Exact.RenderSvg(source);

		Light.RenderSvg(source.Replace("look: handDrawn", "look: handDrawn\n  handDrawnDetail: exact", StringComparison.Ordinal)).Should().Be(exact);
		Mermaid.Default.RenderSvg(source.Replace("look: handDrawn", "look: handDrawn\n  handDrawnDetail: lighter", StringComparison.Ordinal)).Should().Be(exact);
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
