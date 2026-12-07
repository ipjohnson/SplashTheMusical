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

	[Test]
	public void ACountRollsFromItsFirstValueAndAStateShowsFromJustAfterItsKey()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Source).Animation!);
		var counts = states.Of("API").Where(o => o.Kind == StateOverlayKind.Count).Select(o => o.Text).ToList();

		Verify(() => counts.Count == AnimationStates.MaxRolls + 1 && counts[0] == "38 ms" && counts[^1] == "1200 ms", $"{string.Join(", ", counts)}");
		var badge = states.Of("API").Single(o => o.Kind == StateOverlayKind.Badge);
		Verify(() => badge.Text == "timeout" && badge.Role == AnimationRole.Fail && !badge.Initial);
		Verify(() => badge.Changes.SequenceEqual([(TimeSpan.FromSeconds(1), true), (TimeSpan.FromSeconds(2), false)]));
		var opacity = states.Lowered.Tracks.Single(t => t.Target == badge.Id);
		Verify(() => opacity.Property == AnimationProperty.Opacity && opacity.Keyframes.Select(k => (k.At.TotalMilliseconds, ((AnimationNumber)k.Value).Value)).SequenceEqual([(1000.0, 0.0), (1001.0, 1.0), (2000.0, 1.0), (2001.0, 0.0)]));
		Verify(() => !states.Lowered.Tracks.Any(t => AnimationStates.IsState(t.Property)));
	}

	[Test]
	public void AMeterFillsOneSlotAtATimeAndItsLastQuarterWarns()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Source).Animation!);
		var slots = states.Of("Queue").Where(o => o.Kind == StateOverlayKind.Slot).ToList();

		Verify(() => slots.Select(s => s.Slot).SequenceEqual([1, 2, 3, 4, 5, 6]));
		Verify(() => slots.All(s => s.Role == AnimationRole.Info));
		var rolled = slots.Select(s => s.Changes[0].At.TotalMilliseconds).ToList();
		Verify(() => rolled.SequenceEqual(rolled.Order()) && rolled[0] < rolled[^1] && rolled[^1] < 500, $"{string.Join(", ", rolled)}");
		var full = AnimationStates.Lower(Mermaid.Default.Parse(Source.Replace("6/8", "8/8", StringComparison.Ordinal)).Animation!);
		Verify(() => full.Of("Queue").Where(o => o.Kind == StateOverlayKind.Slot).Select(o => o.Role).SequenceEqual([AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Info, AnimationRole.Warn, AnimationRole.Warn]));
	}

	[Test]
	public void EachStepsFrameShowsTheStatesOfThatStep()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;

		Verify(() => Shown(animated.FrameAtStep(0)).SequenceEqual(["1200 ms"]), $"{string.Join(", ", Shown(animated.FrameAtStep(0)))}");
		Verify(() => Shown(animated.FrameAtStep(1)).SequenceEqual(["timeout", "1200 ms"]), $"{string.Join(", ", Shown(animated.FrameAtStep(1)))}");
		Verify(() => Shown(animated.FrameAtStep(2)).Count == 0, $"{string.Join(", ", Shown(animated.FrameAtStep(2)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(0)).SequenceEqual(["count", "meter", "slot", "slot", "slot", "slot", "slot", "slot"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(0)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(1)).SequenceEqual(["link", "mark", "badge", "count", "meter", "slot", "slot", "slot", "slot", "slot", "slot"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(2)).SequenceEqual(["mark", "meter", "slot"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		var rolling = Shown(animated.FrameAt(TimeSpan.FromMilliseconds(220)));
		Verify(() => rolling.Count == 1 && rolling[0] is not ("38 ms" or "1200 ms"), $"{string.Join(", ", rolling)}");
	}

	[Test]
	public void TheManifestHasALayerPerStateNamedByItsElement()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var names = manifest.RootElement.GetProperty("names");

		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0, $"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		Verify(() => animated.Layers.Any(l => l.Id == "API~badge-0" && l.Svg.Contains(">timeout<", StringComparison.Ordinal)));
		Verify(() => names.GetProperty("API~badge-0").GetString() == "API");
		Verify(() => names.EnumerateObject().Any(n => n.Name.EndsWith("~link-0", StringComparison.Ordinal) && n.Value.GetString() == "Client → API"));
		var properties = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("property").GetString()).Distinct().ToList();
		Verify(() => properties.SequenceEqual(["opacity"]), $"{string.Join(", ", properties)}");
		Verify(() => animated.Animation!.Tracks.Any(t => t.Property == AnimationProperty.Badge));
	}

	[Test]
	public void TheStylesheetOutputDrawsEveryStateAndNamesItInTheMetadata()
	{
		var svg = Mermaid.Default.RenderSvg(Source);
		var animated = Mermaid.Default.Render(Source).Animation!;
		var metadata = Regex.Match(svg, "<metadata class=\"stm-animation\">(.*?)</metadata>").Groups[1].Value.Replace("&quot;", "\"", StringComparison.Ordinal);
		using var json = JsonDocument.Parse(metadata);
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		Verify(() => Regex.Count(svg, "class=\"stm-state stm-state-count\"") == AnimationStates.MaxRolls + 1);
		Verify(() => svg.Contains("class=\"stm-anim stm-anim-", StringComparison.Ordinal));
		Verify(() => JsonElement.DeepEquals(json.RootElement.GetProperty("names"), manifest.RootElement.GetProperty("names")));
		SvgDocuments.Checked(svg);
	}

	[Test]
	public void AStillAttributeOutputDrawsOnlyTheFinalStates()
	{
		var still = Mermaid.Default.RenderSvg(Source, Attributes);

		Verify(() => !still.Contains("timeout", StringComparison.Ordinal) && !still.Contains(" ms<", StringComparison.Ordinal));
		Verify(() => Regex.Count(still, "stm-state-mark") == 1 && Regex.Count(still, "stm-state-slot") == 1);
		SvgDocuments.Checked(still);
	}

	[Test]
	public void RenderGivesTheStillOfTheFinalStatesBesideTheAnimation()
	{
		var attributes = new RenderOptions { Output = SvgOutput.Attributes };
		var rendered = Mermaid.Default.Render(Source, attributes);

		Verify(() => rendered.IsAnimated);
		Verify(() => rendered.Svg == Mermaid.Default.RenderSvg(Source, attributes));
	}

	[Test]
	public void TheStatesOffDrawNothing()
	{
		var off = new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } };
		var plain = Mermaid.Default.RenderSvg("flowchart LR\n  Client --> API --> Queue");

		Verify(() => !Mermaid.Default.RenderSvg(Source, off).Contains("stm-state", StringComparison.Ordinal));
		Verify(() => !Mermaid.Default.Render(Source, off).IsAnimated);
		Verify(() => !plain.Contains("stm-state", StringComparison.Ordinal));
	}

	[Test]
	public void ASequenceDiagramDrawsStatesOnItsParticipantsAndMessages()
	{
		var animated = Mermaid.Default.Render(Sequence).Animation!;

		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
		Verify(() => ShownKinds(animated.FrameAtStep(0)).SequenceEqual(["link", "mark", "count"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(0)))}");
		Verify(() => Shown(animated.FrameAtStep(1)).SequenceEqual(["waiting", "3 requests"]), $"{string.Join(", ", Shown(animated.FrameAtStep(1)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(2)).SequenceEqual(["link", "meter", "slot", "slot", "slot", "count"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(Sequence));
	}

	[Test]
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

		Verify(() => problems.Count == 0, $"{string.Join('\n', problems)}");

		void Check(string look, string what, string under, string over, double ratio)
		{
			var contrast = Contrast(under, over);
			if (contrast < ratio)
			{
				problems.Add($"{look}: {what} {over} on {under} is {contrast:0.00}, under {ratio}");
			}
		}
	}

	[Test]
	public void ALooksRolesComeFromItsStatusColours()
	{
		var roles = AnimationRoles.From(null, StmLook.Calm);
		var done = StmLook.Calm.Design.Palette.Done.Stroke;

		Verify(() => Contrast(done, "#ffffff") < AnimationRoles.GraphicContrast || roles[AnimationRole.Ok].Color.Equals(done, StringComparison.OrdinalIgnoreCase));
		Verify(() => AnimationRoles.From(null, MermaidJsLook.Default)[AnimationRole.Fail].Color != roles[AnimationRole.Fail].Color || StmLook.Calm.Design.Palette.Blocked.Stroke == "#e15759");
	}

	// The text of each badge and count a frame shows: not in a group of opacity 0.
	private static List<string> Shown(string frame) => [.. Visible(frame)
		.Where(g => g.Attribute("class")!.Value is "stm-state stm-state-badge" or "stm-state stm-state-count")
		.Select(g => g.Descendants().Single(e => e.Name.LocalName == "text").Value)];

	private static List<string> ShownKinds(string frame) => [.. Visible(frame).Select(g => g.Attribute("class")!.Value["stm-state stm-state-".Length..])];

	private static IEnumerable<XElement> Visible(string frame) => XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("stm-state ", StringComparison.Ordinal) == true)
		.Where(e => !e.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"));

	private static double Contrast(string a, string b) =>
		SchemeColor.Contrast(SchemeColor.FromKhroma(a), SchemeColor.FromKhroma(b));
}
