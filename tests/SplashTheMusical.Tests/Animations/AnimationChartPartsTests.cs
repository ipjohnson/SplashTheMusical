using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// Treemaps, Venn diagrams, packet diagrams and sankey diagrams: what a name, a number and a route name on each, their
/// natural order, their auto and the highlights their data picks, a focus on a Venn overlap, a sankey <c>trace</c>, and
/// both outputs and the frames that draw each.
/// </summary>
public class AnimationChartPartsTests
{
	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Treemap = """
		treemap-beta
		"Products"
		    "Electronics"
		        "Phones": 50
		        "Computers": 30
		    "Clothing"
		        "Men's": 40
		        "Women's": 20
		"Services": 35
		""";

	private const string Venn = """
		venn-beta
		  title What makes a good feature
		  set Desirable
		  set Feasible
		  set Viable
		  union Desirable,Feasible["Buildable"]
		  union Feasible,Viable["Sustainable"]
		  union Desirable,Viable
		""";

	private const string Sankey = """
		sankey
		Coal,Electricity,40
		Gas,Electricity,30
		Electricity,Homes,50
		Electricity,Industry,20
		Gas,Industry,10
		""";

	// corpus/packet/docs-packet-001.mmd without its front matter
	private const string Packet = """
		packet
		0-15: "Source Port"
		16-31: "Destination Port"
		32-63: "Sequence Number"
		64-95: "Acknowledgment Number"
		96-99: "Data Offset"
		100-105: "Reserved"
		106: "URG"
		107: "ACK"
		108: "PSH"
		109: "RST"
		110: "SYN"
		111: "FIN"
		112-127: "Window"
		128-143: "Checksum"
		144-159: "Urgent Pointer"
		160-191: "(Options and Padding)"
		192-255: "Data (variable length)"
		""";

	private const string TreemapStory = """
		steps:
		  - show: Electronics
		    highlight: Phones
		  - mark: { tile:3: ok }
		    focus: Clothing
		  - badge: { at: Services, text: flat, as: info }
		""";

	private const string VennStory = """
		steps:
		  - focus: Buildable
		    label: Where the feasible meets the desirable
		  - mark: { Viable: warn }
		    focus: Desirable&Viable
		  - callout: { at: Sustainable, text: keeps going }
		""";

	private const string PacketStory = """
		steps:
		  - highlight: Source Port
		  - mark: { field:2: fail }
		    focus: Data (variable length)
		  - badge: { at: Window, text: 16 bits }
		""";

	private const string SankeyStory = """
		steps:
		  - travel: Coal -> Electricity -> Homes
		  - trace: Gas -> Industry
		  - mark: { Industry: warn }
		    focus: Homes
		""";

	[Test]
	public void ATreemapNamesTilesAndSectionsByNameAndNumber()
	{
		var animation = Animate("steps:\n  - show: [Phones, tile:3, section:2]\n  - highlight: Services", Treemap);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Select(t => t.Target).Should().Equal(["tile:1", "tile:3", "section:2", "tile:5"]);
		Animate("steps:\n  - show: Toys", Treemap).Problems.Single().Message.Should().StartWith(
			"'Toys' names no tile of the treemap: write a tile's or a section's name, tile:<n>, section:<n>");

		// A section is a group, which comes with its first tile.
		Shown(Animate("build", Treemap)).Should().Equal(["tile:1 section:1 section:2", "tile:2", "tile:3 section:3", "tile:4", "tile:5"]);
	}

	[Test]
	public void ATreemapAutoRingsItsBiggestTile()
	{
		Tracks(Animate("auto", Treemap),
			"tile:1 role 0s=info",
			"tile:1 scale 0s=1, 1s=1.05/ease-in-out, 2s=1/ease-in-out, 3s=1.05/ease-in-out, 4s=1/ease-in-out");
		Animate("highlights: [lowest]", Treemap).Tracks.Select(t => t.Target).Distinct().Should().Equal(["tile:4"]);
	}

	[Test]
	public void AVennDiagramNamesSetsAndOverlaps()
	{
		var animation = Animate("steps:\n  - show: [Desirable, Buildable, Desirable&Viable, set:3, overlap:2]", Venn);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Select(t => (t.Target, t.Elements.Single().Id)).Should().Equal(
		[
			("Desirable", "Desirable"),
			("Desirable&Feasible", "Desirable&Feasible"),
			("Desirable&Viable", "Desirable&Viable"),
			("set:3", "Viable"),
			("overlap:2", "Feasible&Viable"),
		]);

		// Each statement is a position, in source order.
		Shown(Animate("build", Venn)).Should().Equal(["Desirable", "Feasible", "Viable", "Desirable&Feasible", "Feasible&Viable", "Desirable&Viable"]);
	}

	[Test]
	public void AVennAutoRingsTheLabelledOverlapsElseTheBiggestSet()
	{
		Animate("auto", Venn).Tracks.Where(t => t.Property == AnimationProperty.Role).Select(t => t.Target).Should().Equal(["Desirable&Feasible", "Feasible&Viable"]);

		var sized = Animate("auto", "venn-beta\n  set A: 10\n  set B: 30\n  union A,B: 2\n");
		sized.Tracks.Where(t => t.Property == AnimationProperty.Role).Select(t => t.Target).Should().Equal(["B"]);
		Animate("highlights: [lowest]", "venn-beta\n  set A: 10\n  set B: 30\n  union A,B: 2\n").Tracks.Select(t => t.Target).Distinct().Should().Equal(["A"]);
	}

	[Test]
	public void AFocusOnAVennOverlapLightsItsRegionInBothOutputs()
	{
		var source = Source("steps:\n  - highlight: Desirable\n  - focus: Buildable\n  - focus: Viable", Venn);
		var rendered = Mermaid.Default.Render(source);
		var animated = rendered.Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		animated.Animation!.Problems.Should().BeEmpty($"{string.Join('\n', animated.Animation.Problems)}");
		manifest.RootElement.GetProperty("layers").EnumerateArray().Select(l => l.GetProperty("id").GetString()).Should().Contain("Desirable&Feasible~region");
		rendered.Svg.Should().Contain("stm-state-region");

		// The region is the overlap's outline in each of its two sets' fills, shown while the focus lights the overlap.
		Region(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)))).Should().BeEmpty();
		Region(XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)))).Should().BeEmpty();
		Region(XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(1)))).Should().HaveCount(2);
		Region(XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(2)))).Should().BeEmpty();

		// It fades in over the first quarter second of its focus, as a dim does.
		var fading = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromMilliseconds(1125))));
		fading.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Contains("stm-state-region", StringComparison.Ordinal))
			.SelectMany(e => e.AncestorsAndSelf()).Select(e => (string?)e.Attribute("opacity")).OfType<string>().Should().Equal(["0.5"]);
		Mermaid.Default.RenderSvg(source, Attributes).Should().NotContain("stm-state-region");

		// A focus alone draws no other state, so the drawing has no group of states.
		rendered.Svg.Should().NotContain("stm-states");

		static List<XElement> Region(XDocument frame) =>
			[.. frame.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Contains("stm-state-region", StringComparison.Ordinal)
				&& !e.Ancestors().Any(a => (string?)a.Attribute("opacity") == "0")).SelectMany(e => e.Elements().Where(p => p.Name.LocalName == "path"))];
	}

	[Test]
	public void APacketFieldIsEveryPieceOfItsBlock()
	{
		var animation = Animate("steps:\n  - show: [Source Port, field:17]\n  - highlight: field:3..field:4", Packet);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Select(t => (t.Target, string.Join(' ', t.Elements.Select(e => e.Id)))).Should().Equal(
		[
			("field:1", "field:1"),
			("field:17", "field:17"),
			("field:3..field:4", "field:3 field:4"),
		]);

		// The 64 bits of the last field run onto a second row, a piece on each in a group of the field's class, one layer
		// of the manifest, and auto rings the widest.
		var output = Mermaid.Default.Render(Source("auto", Packet));
		var rendered = output.Animation!;
		using var manifest = JsonDocument.Parse(rendered.Manifest!);
		manifest.RootElement.GetProperty("layers").EnumerateArray().Count(l => l.GetProperty("id").GetString() == "field:17").Should().Be(1);
		var pieces = XDocument.Parse(output.Svg).Descendants()
			.Where(e => e.Elements().Any(c => c.Name.LocalName == "text" && c.Value == "Data (variable length)"))
			.Select(e => (string?)e.Attribute("class"))
			.ToList();
		pieces.Should().HaveCount(2);
		pieces.Distinct().Single().Should().StartWith("stm-anim stm-anim-");
		rendered.Animation!.Tracks.Where(t => t.Property == AnimationProperty.Role).Select(t => t.Target).Should().Equal(["field:17"]);
		Animate("highlights: [lowest]", Packet).Tracks.Select(t => t.Target).Distinct().Should().Equal(["field:7", "field:8", "field:9", "field:10", "field:11", "field:12"]);
	}

	[Test]
	public void ASankeyRouteNamesFlowsByTheirEndsAndValue()
	{
		var animation = Animate("steps:\n  - travel: Coal -> Electricity -> Homes\n  - highlight: Electricity -> Industry |20|", Sankey);

		Steps(animation, "0-1 40 Coal>Homes", "1-2 20");
		animation.Tracks.Select(t => (t.Target, string.Join(' ', t.Elements.Select(e => e.Id)))).Should().Equal(
		[
			("Coal-->Electricity", "link:1"),
			("Electricity-->Homes", "link:3"),
			("Electricity-->Industry |20|", "link:4"),
		]);
		Animate("steps:\n  - travel: Electricity -> Homes |5|", Sankey).Problems.Single().Message.Should().Be("Electricity has no flow to Homes with the text '5'. Its flows with Homes have '50'");

		// Breadth first from the nodes no flow enters, a flow in the step after its source.
		Shown(Animate("build", Sankey)).Should().Equal(["Coal Gas", "Electricity Industry link:1 link:2 link:5", "Homes link:3 link:4"]);
	}

	[Test]
	public void ASankeyAutoFlowsEveryFlowAndPointLightsItsBiggest()
	{
		var auto = Animate("auto", Sankey);
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => t.Property).Distinct().Should().Equal([AnimationProperty.Dash]);
		auto.Tracks.Select(t => t.Target).Should().Equal(Animate("flow", Sankey).Tracks.Select(t => t.Target));

		Tracks(Animate("point", Sankey),
			"Electricity-->Homes role 0s=info",
			"Electricity-->Homes travel 0s+2s until 2s",
			"Electricity-->Homes travel 2s+2s until 4s");
	}

	[Test]
	public void TraceLightsEveryFlowOnAWayBetweenTwoNodes()
	{
		var animation = Animate("steps:\n  - trace: Gas -> Industry\n  - trace: Coal -> Homes", Sankey);

		Steps(animation, "0-1 Gas → Industry", "1-2 Coal → Homes");
		animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => (S(t.Travel!.Begin), t.Elements.Single().Id)).Should().Equal(
		[
			("0", "link:2"),
			("0", "link:4"),
			("0", "link:5"),
			("1", "link:1"),
			("1", "link:3"),
		]);
		animation.Tracks.Where(t => t.Property == AnimationProperty.Focus).Select(t => t.Elements.Single().Id).Should().Equal(["link:2", "link:4", "link:5", "link:1", "link:3"]);

		Animate("steps:\n  - trace: Homes -> Coal", Sankey).Problems.Single().Message.Should().Be(
			"Homes has no way to Coal: trace follows links in their direction, so name a node the first one reaches");
		var problem = Animate("steps:\n  - trace: Phones -> Services", Treemap).Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		problem.Message.Should().Be("the treemap has no links for trace to follow: write focus or highlight");
	}

	[Test]
	[Arguments("treemap")]
	[Arguments("venn")]
	[Arguments("packet")]
	[Arguments("sankey")]
	public void EachTypeBuildsToItsStill(string type)
	{
		var source = Source("build", Diagram(type));
		var animated = Mermaid.Default.Render(source).Animation!;
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		animated.Animation!.Problems.Should().BeEmpty($"{string.Join('\n', animated.Animation.Problems)}");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		// A packet piece's layer also draws an unpainted rect, which a still without layers leaves out.
		Unpainted(animated.FrameAt(animated.Animation.Duration)).Should().Be(still);

		// Each step's end shows more of the elements, and the last the still.
		var hidden = Enumerable.Range(0, animated.Animation.Steps.Count).Select(n => HiddenLayers(XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(n))))).ToList();
		HiddenLayers(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)))).Should().BeGreaterThan(hidden[0]);
		hidden.Should().Equal(hidden.Distinct().OrderDescending().ToList());
		hidden[^1].Should().Be(HiddenLayers(XDocument.Parse(still)));
	}

	[Test]
	[Arguments("treemap", "tile:3~mark-0")]
	[Arguments("venn", "Viable~mark-0")]
	[Arguments("packet", "field:2~mark-0")]
	[Arguments("sankey", "Industry~mark-0")]
	public void BothOutputsPlayTheStory(string type, string mark)
	{
		var source = Source(Story(type), Diagram(type));
		var rendered = Mermaid.Default.Render(source);
		var animated = rendered.Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		animated.Animation!.Problems.Should().BeEmpty($"{string.Join('\n', animated.Animation.Problems)}");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		manifest.RootElement.GetProperty("layers").EnumerateArray().Select(l => l.GetProperty("id").GetString()).Should().Contain(mark);
		rendered.Svg.Should().Contain("class=\"stm-animation\"");
		still.Should().NotContain("stm-anim-");
		SvgDocuments.Checked(rendered.Svg);

		// Each step's still differs from the others, and is the frame at its end.
		var frames = new List<string>();
		for (var n = 0; n < animated.Animation.Steps.Count; n++)
		{
			var frame = SvgDocuments.Checked(animated.FrameAtStep(n));
			frame.Should().Be(animated.FrameAt(animated.Animation.Steps[n].End));
			frames.Should().NotContain(frame);
			frames.Add(frame);
		}

		// The focus of the second step dims what it does not light.
		XDocument.Parse(frames[1]).Descendants().Count(e => (string?)e.Attribute("opacity") == "0.25").Should().BeGreaterThan(0);
	}

	[Test]
	[Arguments("treemap")]
	[Arguments("venn")]
	[Arguments("packet")]
	[Arguments("sankey")]
	public void EachTypeTakesAutoAndHighlights(string type)
	{
		foreach (var block in (string[])["auto", "highlights:\n  - biggest\n  - { lowest: true, as: fail }"])
		{
			var rendered = Mermaid.Default.Render(Source(block, Diagram(type)));

			rendered.Animation!.Animation!.Problems.Should().BeEmpty($"{string.Join('\n', rendered.Animation.Animation.Problems)}");
			rendered.Svg.Should().Contain("stm-anim-");
			ManifestRules.Problems(rendered.Animation.Manifest!, bundle: false).Should().BeEmpty();
			SvgDocuments.Checked(rendered.Animation.FrameAtStep(0));
		}
	}

	private static string Diagram(string type) => type switch
	{
		"treemap" => Treemap,
		"venn" => Venn,
		"packet" => Packet,
		_ => Sankey,
	};

	private static string Story(string type) => type switch
	{
		"treemap" => TreemapStory,
		"venn" => VennStory,
		"packet" => PacketStory,
		_ => SankeyStory,
	};

	/// <summary>The elements each step of a build shows, by the time each is fully shown.</summary>
	private static List<string> Shown(DiagramAnimation animation) =>
		[.. animation.Steps.Select(step => string.Join(' ', animation.Tracks
			.Where(t => t.Property == AnimationProperty.Opacity && t.Keyframes[^1].At > step.Begin && t.Keyframes[^1].At <= step.End)
			.SelectMany(t => t.Elements.Select(e => e.Id))))];

	/// <summary>The frame without the unpainted rects that give a scaled layer its centre.</summary>
	private static string Unpainted(string frame)
	{
		const string Tail = " fill=\"none\" stroke=\"none\"/>";
		var text = new System.Text.StringBuilder(frame.Length);
		var at = 0;
		for (var end = frame.IndexOf(Tail, StringComparison.Ordinal); end >= 0; end = frame.IndexOf(Tail, at, StringComparison.Ordinal))
		{
			var start = frame.LastIndexOf("<rect ", end, StringComparison.Ordinal);
			text.Append(frame, at, start - at);
			at = end + Tail.Length;
		}

		return text.Append(frame, at, frame.Length - at).ToString();
	}

	/// <summary>The groups a frame draws at an opacity of 0.</summary>
	private static int HiddenLayers(XDocument frame) => frame.Descendants().Count(e => (string?)e.Attribute("opacity") == "0");

	private static string S(TimeSpan time) => time.TotalSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
