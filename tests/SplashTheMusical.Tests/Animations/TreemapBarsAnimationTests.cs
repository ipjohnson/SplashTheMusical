using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>The animations of a treemap with <c>%% @view bars</c>, where a tile and a section are each a bar with its texts.</summary>
public class TreemapBarsAnimationTests
{
	private const string Budget = """
		%% @view bars
		treemap-beta
		"Products"
		    "Electronics"
		        "Phones": 50
		        "Computers": 30
		    "Toys": 0.1
		"Services": 35
		""";

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	[VerifyTest]
	[Row("auto")]
	[Row("build")]
	[Row("tour")]
	[Row("point")]
	public void EachPresetPlaysInBothOutputs(string preset)
	{
		var source = $"---\nanimation: {preset}\n---\n{Budget}";
		var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

		SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration / 2));
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source)).Should().Contain("@keyframes");
		Shown(XDocument.Parse(animated.FrameAt(animated.Animation!.Duration))).Should().Equal(Shown(XDocument.Parse(Mermaid.Default.RenderSvg(Budget, Attributes))));
	}

	[VerifyTest]
	public void ABarShowsWithItsTexts()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [Phones]\n    - show: [Electronics, Services]");

		Shown(Frame(animated, 0)).Should().Equal(["Products", "80.1", "69.6%", "Phones", "50", "43.4%", "Computers", "30", "26.1%", "Toys", "0.1", "0.1%"]);
		Shown(Frame(animated, 1)).Should().HaveCount(18);
	}

	[VerifyTest]
	[Row("Phones", "tile:1")]
	[Row("Toys", "tile:3")]
	public void AMarkRingsTheBarWithItsNumbersAndABadgeStandsAfterThem(string name, string id)
	{
		var picture = new TreemapBarsPicture(Mermaid.Default.RenderSvg(Budget));
		var animated = Animate($"animation:\n  steps:\n    - highlight: section:1\n    - mark: {{ {id}: fail }}\n      badge: {{ at: {id}, text: late, as: warn }}");

		var ring = new TreemapBarsPicture.Box(XDocument.Parse(Layer(animated, id + "~mark-0").Svg).Descendants().First(e => e.Name.LocalName == "rect"));
		ring.Holds(picture[name].Bar).Should().BeTrue();
		picture[name].Texts.Skip(1).Where(t => !ring.Holds(t)).Should().BeEmpty();
		ring.Meets(picture[name].Texts[0]).Should().BeFalse();
		picture.Rows.Where(r => r.Name != name && ring.Meets(r.Bar)).Should().BeEmpty();

		var badge = Layer(animated, id + "~badge-0").Svg;
		var moved = XDocument.Parse(badge).Descendants().Select(e => (string?)e.Attribute("transform")).OfType<string>().First(t => t.StartsWith("translate(", StringComparison.Ordinal));
		double.Parse(moved["translate(".Length..].Split(',')[0], CultureInfo.InvariantCulture).Should().BeGreaterThan(ring.Right);
	}

	[VerifyTest]
	[Row("tile:1")]
	[Row("section:2")]
	public void APaintTrackPaintsTheBarAlone(string target)
	{
		var animated = Animate($"animation:\n  duration: 1s\n  tracks:\n    - target: {target}\n      fill:\n        - {{ at: 0s, value: \"#00ff00\" }}\n        - {{ at: 1s, value: \"#00ff00\" }}");

		Frame(animated, 0).Descendants().Where(e => (string?)e.Attribute("fill") == "#00ff00").Select(e => (string?)e.Attribute("data-id")).Should().Equal([target]);
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesTheTreemap()
	{
		const string Block = "---\nanimation: build\n---\n";
		var plain = Budget[(Budget.IndexOf('\n', StringComparison.Ordinal) + 1)..];

		Mermaid.Default.RenderSvg(Block + Budget, Attributes with { Look = "mermaid" }).Should().Be(Mermaid.Default.RenderSvg(Block + plain, Attributes with { Look = "mermaid" }));
	}

	private static AnimatedSvg Animate(string block) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{Budget}", Attributes).Animation);

	private static AnimatedLayer Layer(AnimatedSvg animated, string id) =>
		animated.Layers.FirstOrDefault(l => l.Id == id) ?? throw new InvalidOperationException($"No layer {id} in {string.Join(", ", animated.Layers.Select(l => l.Id))}");

	private static XDocument Frame(AnimatedSvg animated, int step) => XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(step)));

	private static List<string> Shown(XDocument frame) =>
		[.. frame.Descendants().Where(e => TreemapBarsPicture.IsText(e) && e.AncestorsAndSelf().All(a => (string?)a.Attribute("opacity") != "0")).Select(e => e.Value)];
}
