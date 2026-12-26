using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Benchmarks;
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
	[RowSource(nameof(Cases))]
	public void TheLightPathsHaveTheExactPaint(string name)
	{
		var source = Source(name);

		VerifyEquivalent(Paints(Light.RenderSvg(source)), Paints(Exact.RenderSvg(source)));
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

	/// <summary>The stroke, stroke width and fill of each path, in document order.</summary>
	private static List<string> Paints(string svg) =>
		[.. XDocument.Parse(svg).Descendants().Where(e => e.Name.LocalName == "path")
			.Select(e => $"{(string?)e.Attribute("stroke")} {(string?)e.Attribute("stroke-width")} {(string?)e.Attribute("fill")}")];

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
