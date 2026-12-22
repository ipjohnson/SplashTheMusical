using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The state actions of docs/animation.md, mark, badge, count and fill: their overlays and opacity steps, the three
/// outputs that draw them, and the contrast of the roles' colours in every look.
/// </summary>
public class AnimationStateTests
{
	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Source = """
		---
		animation:
		  steps:
		    - label: The API slows down
		      count: { at: API, from: 38, to: 1200, unit: ms, as: warn }
		      fill: { at: Queue, value: 6/8 }
		    - label: It stops answering
		      mark: { API: fail, Client -> API: fail }
		      badge: { at: API, text: timeout, as: fail }
		    - label: It recovers
		      clear: [API, Client -> API]
		      mark: { API: ok }
		      fill: { at: Queue, value: 1 }
		---
		flowchart LR
		  Client --> API --> Queue
		""";

	private const string Sequence = """
		---
		animation:
		  steps:
		    - mark: { Client: info, msg:1: ok }
		      count: { at: S, to: 3, unit: requests }
		    - badge: { at: Client, text: waiting }
		      fill: { at: S, value: 3/4 }
		    - clear: Client
		---
		sequenceDiagram
		  participant C as Client
		  C->>S: Hello
		  S-->>C: Hi
		""";

	[VerifyTest]
	public void ACountRollsFromItsFirstValueAndAStateShowsFromJustAfterItsKey()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Source).Animation!);
		var counts = states.Of("API").Where(o => o.Kind == StateOverlayKind.Count).Select(o => o.Text).ToList();

		counts.Should().HaveCount(AnimationStates.MaxRolls + 1, $"{string.Join(", ", counts)}");
		counts[0].Should().Be("38 ms", $"{string.Join(", ", counts)}");
		counts[^1].Should().Be("1200 ms", $"{string.Join(", ", counts)}");
		var badge = states.Of("API").Single(o => o.Kind == StateOverlayKind.Badge);
		badge.Text.Should().Be("timeout");
		badge.Role.Should().Be(AnimationRole.Fail);
		badge.Initial.Should().BeFalse();
		badge.Changes.Should().Equal([(TimeSpan.FromSeconds(1), true), (TimeSpan.FromSeconds(2), false)]);
		var opacity = states.Lowered.Tracks.Single(t => t.Target == badge.Id);
		opacity.Property.Should().Be(AnimationProperty.Opacity);
		opacity.Keyframes.Select(k => (k.At.TotalMilliseconds, ((AnimationNumber)k.Value).Value)).Should().Equal([(1000.0, 0.0), (1001.0, 1.0), (2000.0, 1.0), (2001.0, 0.0)]);
		states.Lowered.Tracks.Any(t => AnimationStates.IsState(t.Property)).Should().BeFalse();
	}

	[VerifyTest]
	public void AMeterFillsOneSlotAtATimeAndItsLastQuarterWarns()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Source).Animation!);
		var slots = states.Of("Queue").Where(o => o.Kind == StateOverlayKind.Slot).ToList();

		slots.Select(s => s.Slot).Should().Equal([1, 2, 3, 4, 5, 6]);
		slots.All(s => s.Role == AnimationRole.Info).Should().BeTrue();
		var rolled = slots.Select(s => s.Changes[0].At.TotalMilliseconds).ToList();
		rolled.Should().Equal(rolled.Order(), $"{string.Join(", ", rolled)}");
		rolled[0].Should().BeLessThan(rolled[^1], $"{string.Join(", ", rolled)}");
		rolled[^1].Should().BeLessThan(500, $"{string.Join(", ", rolled)}");
		var full = AnimationStates.Lower(Mermaid.Default.Parse(Source.Replace("6/8", "8/8", StringComparison.Ordinal)).Animation!);
		full.Of("Queue").Where(o => o.Kind == StateOverlayKind.Slot).Select(o => o.Role).Should().Equal([AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Warn, AnimationRole.Warn]);
	}

	[VerifyTest]
	public void EachStepsFrameShowsTheStatesOfThatStep()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;

		Shown(animated.FrameAtStep(0)).Should().Equal(["1200 ms"], $"{string.Join(", ", Shown(animated.FrameAtStep(0)))}");
		Shown(animated.FrameAtStep(1)).Should().Equal(["timeout", "1200 ms"], $"{string.Join(", ", Shown(animated.FrameAtStep(1)))}");
		Shown(animated.FrameAtStep(2)).Should().BeEmpty($"{string.Join(", ", Shown(animated.FrameAtStep(2)))}");
		ShownKinds(animated.FrameAtStep(0)).Should().Equal(["count", "meter", "slot", "slot", "slot", "slot", "slot", "slot"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(0)))}");
		ShownKinds(animated.FrameAtStep(1)).Should().Equal(["link", "mark", "badge", "count", "meter", "slot", "slot", "slot", "slot", "slot", "slot"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
		ShownKinds(animated.FrameAtStep(2)).Should().Equal(["mark", "meter", "slot"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		var rolling = Shown(animated.FrameAt(TimeSpan.FromMilliseconds(220)));
		rolling.Should().HaveCount(1, $"{string.Join(", ", rolling)}");
		(rolling[0] is not ("38 ms" or "1200 ms")).Should().BeTrue($"{string.Join(", ", rolling)}");
	}

	[VerifyTest]
	public void TheManifestHasALayerPerStateNamedByItsElement()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var names = manifest.RootElement.GetProperty("names");

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		animated.Layers.Any(l => l.Id == "API~badge-0" && l.Svg.Contains(">timeout<", StringComparison.Ordinal)).Should().BeTrue();
		names.GetProperty("API~badge-0").GetString().Should().Be("API");
		names.EnumerateObject().Any(n => n.Name.EndsWith("~link-0", StringComparison.Ordinal) && n.Value.GetString() == "Client → API").Should().BeTrue();
		var properties = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("property").GetString()).Distinct().ToList();
		properties.Should().Equal(["opacity"], $"{string.Join(", ", properties)}");
		animated.Animation!.Tracks.Any(t => t.Property == AnimationProperty.Badge).Should().BeTrue();
	}

	[VerifyTest]
	public void TheStylesheetOutputDrawsEveryStateAndNamesItInTheMetadata()
	{
		var svg = Mermaid.Default.RenderSvg(Source);
		var animated = Mermaid.Default.Render(Source).Animation!;
		var metadata = Regex.Match(svg, "<metadata class=\"stm-animation\">(.*?)</metadata>").Groups[1].Value.Replace("&quot;", "\"", StringComparison.Ordinal);
		using var json = JsonDocument.Parse(metadata);
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		Regex.Count(svg, "class=\"stm-state stm-state-count\"").Should().Be(AnimationStates.MaxRolls + 1);
		svg.Should().Contain("class=\"stm-anim stm-anim-");
		JsonElement.DeepEquals(json.RootElement.GetProperty("names"), manifest.RootElement.GetProperty("names")).Should().BeTrue();
		SvgDocuments.Checked(svg);
	}

	[VerifyTest]
	public void AStillAttributeOutputDrawsOnlyTheFinalStates()
	{
		var still = Mermaid.Default.RenderSvg(Source, Attributes);

		still.Should().NotContain("timeout");
		still.Should().NotContain(" ms<");
		Regex.Count(still, "stm-state-mark").Should().Be(1);
		Regex.Count(still, "stm-state-slot").Should().Be(1);
		SvgDocuments.Checked(still);
	}

	[VerifyTest]
	public void RenderGivesTheStillOfTheFinalStatesBesideTheAnimation()
	{
		var attributes = new RenderOptions { Output = SvgOutput.Attributes };
		var rendered = Mermaid.Default.Render(Source, attributes);

		rendered.IsAnimated.Should().BeTrue();
		rendered.Svg.Should().Be(Mermaid.Default.RenderSvg(Source, attributes));
	}

	[VerifyTest]
	public void TheStatesOffDrawNothing()
	{
		var off = new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } };
		var plain = Mermaid.Default.RenderSvg("flowchart LR\n  Client --> API --> Queue");

		Mermaid.Default.RenderSvg(Source, off).Should().NotContain("stm-state");
		Mermaid.Default.Render(Source, off).IsAnimated.Should().BeFalse();
		plain.Should().NotContain("stm-state");
	}

	[VerifyTest]
	public void ASequenceDiagramDrawsStatesOnItsParticipantsAndMessages()
	{
		var animated = Mermaid.Default.Render(Sequence).Animation!;

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		ShownKinds(animated.FrameAtStep(0)).Should().Equal(["link", "mark", "count"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(0)))}");
		Shown(animated.FrameAtStep(1)).Should().Equal(["waiting", "3 requests"], $"{string.Join(", ", Shown(animated.FrameAtStep(1)))}");
		ShownKinds(animated.FrameAtStep(2)).Should().Equal(["link", "meter", "slot", "slot", "slot", "count"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(Sequence));
	}

	[VerifyTest]
	public void TheRolesHoldContrastInEveryLook()
	{
		var problems = new List<string>();
		var document = Mermaid.Default.Parse("flowchart LR\n  A --> B");
		foreach (var look in Mermaid.CoreLooks.Concat(ColorSchemeLook.BuiltIn))
		{
			var themes = look is MermaidJsLook ? ["default", "dark", "forest", "neutral", "base"] : new[] { (string?)null };
			foreach (var theme in themes)
			{
				var config = theme is null ? null : MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["theme"] = MermaidValue.FromString(theme) });
				var mermaid = new Mermaid(new MermaidOptions { Look = look.Name, SiteConfig = config });
				var roles = AnimationRoles.From(mermaid.ResolveStyles(document).Config.ThemeVariables, look);
				var name = theme is null ? look.Name : $"{look.Name} {theme}";
				Check(name, "background", roles.Background, roles.Border, AnimationRoles.GraphicContrast);
				Check(name, "neutral text", roles.Neutral.Color, roles.Neutral.On, AnimationRoles.TextContrast);
				foreach (var role in Enum.GetValues<AnimationRole>())
				{
					Check(name, role + " on the background", roles.Background, roles[role].Color, AnimationRoles.GraphicContrast);
					Check(name, role + " text", roles[role].Color, roles[role].On, AnimationRoles.TextContrast);
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		void Check(string look, string what, string under, string over, double ratio)
		{
			var contrast = Contrast(under, over);
			if (contrast < ratio)
			{
				problems.Add($"{look}: {what} {over} on {under} is {contrast:0.00}, under {ratio}");
			}
		}
	}

	[VerifyTest]
	public void ALooksRolesComeFromItsStatusColours()
	{
		var roles = AnimationRoles.From(null, StmLook.Calm);
		var done = StmLook.Calm.Design.Palette.Done.Stroke;

		(Contrast(done, "#ffffff") < AnimationRoles.GraphicContrast || roles[AnimationRole.Ok].Color.Equals(done, StringComparison.OrdinalIgnoreCase)).Should().BeTrue();
		(AnimationRoles.From(null, MermaidJsLook.Default)[AnimationRole.Fail].Color != roles[AnimationRole.Fail].Color || StmLook.Calm.Design.Palette.Blocked.Stroke == "#e15759").Should().BeTrue();
	}

	// The text of each badge and count a frame shows: not in a group of opacity 0.
	private static List<string> Shown(string frame) => [.. Visible(frame)
		.Where(g => g.Attribute("class")!.Value is "stm-state stm-state-badge" or "stm-state stm-state-count")
		.Select(g => g.Descendants().Single(e => e.Name.LocalName == "text" && e.Nodes().Any()).Value)];

	private static List<string> ShownKinds(string frame) => [.. Visible(frame).Select(g => g.Attribute("class")!.Value["stm-state stm-state-".Length..])];

	private static IEnumerable<XElement> Visible(string frame) => XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("stm-state ", StringComparison.Ordinal) == true)
		.Where(e => !e.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"));

	private static double Contrast(string a, string b) =>
		SchemeColor.Contrast(SchemeColor.FromKhroma(a), SchemeColor.FromKhroma(b));
}
