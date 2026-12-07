using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The message actions of docs/animation.md: tokens, fan-out, lost and stalled messages, speed, streams, pings, draws
/// and erases. Their expansion into travels, their lowering to overlays that only opacity, translate and dash move, and
/// the three outputs that draw them on a flowchart and a sequence diagram.
/// </summary>
public class AnimationMessageTests
{
	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Flowchart = """
		flowchart LR
		  P[Producers] e0@--> T[Topic]
		  T e1@--> B[Billing]
		  T e2@--> S[Shipping]
		  B e3@--> D[Dead letters]
		  S e4@--> D
		""";

	private const string Sequence = """
		sequenceDiagram
		  participant C as Client
		  C->>S: Hello
		  S-->>C: Hi
		  C->>C: Think
		""";

	private const string Orders = """
		tokens:
		  order: "order #42"
		steps:
		  - label: Orders stream into the topic
		    stream: { route: Producers -> Topic, rate: busy }
		  - label: One order fans out
		    travel: { from: Topic, to: [Billing, Shipping], token: order, each: true }
		  - label: Billing rejects it
		    travel: { route: Billing -> Dead letters, token: order, becomes: rejected, as: fail }
		  - travel: { route: Topic -> Shipping, token: order }
		  - ping: { route: Topic -> Billing, request: charge, reply: "no" }
		  - travel: { route: Topic -> Shipping, ends: lost, speed: fast }
		  - travel: { route: Topic -> Billing -> Dead letters, ends: stall, as: warn }
		  - draw: Shipping -> Dead letters
		  - erase: Shipping -> Dead letters
		    stream: { route: Billing -> Dead letters, always: true }
		""";

	[Test]
	public void EachMessageActionExpandsToTravels()
	{
		var animation = Animate(Orders, Flowchart);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Steps(
			animation,
			"0-1 Orders stream into the topic P>T",
			"1-2 One order fans out T>B",
			"2-3 Billing rejects it B>D",
			"3-4 Topic → Shipping T>S",
			"4-5 Topic → Billing T>B",
			"5-5.5 Topic → Shipping T>S",
			"5.5-6.5 Topic → Dead letters T>D",
			"6.5-7.5 Shipping → Dead letters S>D",
			"7.5-8.5 Shipping → Dead letters S>D");
		Travels(
			animation,
			"e0 0+1 stream busy",
			"e1 1+0.5 until 2 token 'order #42'",
			"e2 1.5+0.5 until 2 token 'order #42'",
			"e3 2+1 until 3 token 'order #42' becomes 'rejected':fail",
			"e2 3+1 until 4 token 'rejected':fail",
			"e1 4+0.5 until 5 token 'charge'",
			"B-->T 4.5+0.5 until 5 token 'no' reverse",
			"e2 5+0.5 until 5.5 dot ends lost",
			"e1 5.5+0.5 until 6.5 token '':warn",
			"e3 6+0.5 until 6.5 token '':warn ends stall",
			"e4 6.5+1 draw",
			"e4 7.5+1 erase",
			"e3 0+8.5 stream steady");
	}

	[Test]
	public void ARouteTextRunsAsTheTokenAndABecomesChangesHalfwayAlongTheRoute()
	{
		var animation = Animate("steps:\n  - travel: { route: Producers -> Topic -> Billing \"GET\", becomes: done }\n  - travel: Topic -> Shipping \"ship\"", Flowchart);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Travels(animation, "e0 0+0.5 until 1 token 'GET'", "e1 0.5+0.5 until 1 token 'done'", "e2 1+1 until 2 token 'ship'");
		var odd = Animate("steps:\n  - travel: { route: Producers -> Topic -> Billing -> Dead letters, token: a, becomes: b }", Flowchart);
		Verify(() => Line(odd.Tracks[1]) == "e1 0.333+0.333 until 1 token 'a' becomes 'b'", $"{string.Join('\n', odd.Tracks.Select(Line))}");
	}

	[Test]
	public void ASequenceDiagramTakesEachMessageAction()
	{
		var animation = Animate(
			"steps:\n  - stream: Client -> S\n  - travel: { from: Client, to: [S, Client], token: hi, each: true, ends: lost }\n  - ping: Client -> S\n  - draw: S -> Client\n  - erase: Client -> Client",
			Sequence);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Travels(
			animation,
			"msg:1 0+1 stream steady",
			"msg:1 1+0.5 until 2 token 'hi' ends lost",
			"msg:3 1.5+0.5 until 2 token 'hi' ends lost",
			"msg:1 2+0.5 until 3 dot",
			"msg:2 2.5+0.5 until 3 dot",
			"msg:2 3+1 draw",
			"msg:3 4+1 erase");
	}

	[Test]
	public void TheExpansionParsesToTheSameAnimation()
	{
		foreach (var (block, body) in new[] { (Orders, Flowchart), ("steps:\n  - ping: { route: Client -> S, request: a, reply: b, as: ok }\n  - stream: { route: S -> Client, rate: trickle }", Sequence) })
		{
			var source = Source(block, body);
			var expanded = Mermaid.Default.ExpandAnimation(source);
			var before = Mermaid.Default.Parse(source).Animation!;
			var after = Mermaid.Default.Parse(expanded).Animation!;

			Verify(() => after.Problems.Count == 0, $"{expanded}\n{string.Join('\n', after.Problems)}");
			Verify(() => before.Steps.SequenceEqual(after.Steps), $"{expanded}");
			Verify(() => before.Tracks.Select(Line).SequenceEqual(after.Tracks.Select(Line)), $"{expanded}");
			Verify(() => Mermaid.Default.ExpandAnimation(expanded) == expanded, $"{expanded}");
		}
	}

	[Test]
	[Arguments("travel: { route: Topic -> Billing, ends: gone }", "'gone' is not an end of a travel")]
	[Arguments("travel: { route: Topic -> Billing, speed: quick }", "'quick' is not a speed")]
	[Arguments("travel: { route: Topic -> Billing, colour: red }", "'colour' is not a key of travel")]
	[Arguments("travel: { token: x }", "the travel has no links")]
	[Arguments("travel: { route: Topic -> Billing, from: Topic, to: Billing }", "has a route and from and to")]
	[Arguments("travel: { from: Topic, to: Producers -> Topic }", "names no node")]
	[Arguments("travel: { from: Billing, to: Shipping }", "Billing has no edge to Shipping")]
	[Arguments("stream: { route: Topic -> Billing, rate: flood }", "'flood' is not a rate of a stream")]
	[Arguments("ping: { route: Topic -> Billing, answer: x }", "'answer' is not a key of ping")]
	[Arguments("draw: Topic", "draw does not apply to node 'T'")]
	public void AMessageActionWithAMistakeIsAProblemAndLeftOut(string action, string message)
	{
		var animation = Animate($"steps:\n  - {action}\n  - show: [Topic]", Flowchart);

		Verify(() => animation.Problems.Any(p => p.Message.Contains(message, StringComparison.Ordinal)), $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Steps.Count >= 1);
	}

	[Test]
	[Arguments("{ begin: 0s, dur: 1s, ends: far }", "'far' is not an end of a travel")]
	[Arguments("{ begin: 0s, dur: 1s, stream: lots }", "'lots' is not a rate of a stream")]
	[Arguments("{ begin: 0s, dur: 1s, draw: true, erase: true }", "draws its link or erases it, not both")]
	[Arguments("{ begin: 0s, dur: 1s, token: { text: a, as: bad } }", "'bad' is not a role of the token")]
	[Arguments("{ begin: 0s, dur: 1s, token: [a] }", "is not a token")]
	[Arguments("{ begin: 0s, dur: 1s }", "the travel draws nothing")]
	public void ATravelSpanWithAMistakeIsAProblem(string span, string message)
	{
		var animation = Animate($"tracks:\n  - target: e1\n    travel: {span}", Flowchart);

		Verify(() => animation.Problems.Any(p => p.Message.Contains(message, StringComparison.Ordinal)), $"{string.Join('\n', animation.Problems)}");
	}

	[Test]
	public void ALoweredTravelLeavesOnlyOpacityTranslateAndDash()
	{
		var animation = Mermaid.Default.Parse(Source(Orders, Flowchart)).Animation!;
		var messages = AnimationMessages.Lower(animation, Target);

		Verify(() => !messages.Lowered.Tracks.Any(t => t.Property == AnimationProperty.Travel && AnimationMessages.Lowers(t.Travel!)));
		var overlays = messages.Lowered.Tracks.Where(t => t.Elements[0].Kind == AnimationElementKind.Overlay).ToList();
		Verify(() => overlays.All(t => t.Property is AnimationProperty.Opacity or AnimationProperty.Translate or AnimationProperty.Dash));
		Verify(() => messages.Of("e3").Select(o => o.Id).SequenceEqual(["e3~trail-0", "e3~token-0", "e3~token-1", "e3~trail-1", "e3~token-2", "e3~stream-0"]), $"{string.Join(", ", messages.Of("e3").Select(o => o.Id))}");
		var rejected = messages.Of("e3")[2];
		Verify(() => rejected.Token == new AnimationToken("rejected", AnimationRole.Fail));

		// A token starts at the path's start and its last translate key is the path's end, and a reply runs from the end.
		var token = messages.Of("e1")[1];
		var moves = Keys(messages, token.Id, AnimationProperty.Translate);
		Verify(() => token.Start == (0, 0) && moves[0] == new AnimationPoint(0, 0) && moves[^1] == new AnimationPoint(100, 0), $"{token.Start} {string.Join(", ", moves)}");
		var reply = messages.Overlays.Single(o => o.Kind == MessageOverlayKind.Token && o.Token.Text == "no");
		Verify(() => reply.Start == (100, 0) && Keys(messages, reply.Id, AnimationProperty.Translate)[^1] == new AnimationPoint(-100, 0));

		// The draw hides the link until it arrives, and the erase hides it from its begin.
		var link = messages.Lowered.Tracks.Where(t => t.Elements[0].Id == "e4" && t.Property == AnimationProperty.Opacity).ToList();
		Verify(() => link.Count == 2 && link[0].End == Seconds(7.5) && link[1].Begin == Seconds(7.5));
		var drawn = Keys(messages, "e4~draw-0", AnimationProperty.Dash).Cast<AnimationDash>().ToList();
		Verify(() => drawn[0].Offset == 101 && drawn[^1].Offset == 0 && drawn[0].Pattern.SequenceEqual([101.0, 101.0]));

		// A lost token falls and fades at the middle, and a stalled one stays at seven tenths.
		var lost = messages.Overlays.Single(o => o.Owner.Id == "e2" && o.Kind == MessageOverlayKind.Token && Keys(messages, o.Id, AnimationProperty.Translate).Count > 0 && messages.Lowered.Tracks.Any(t => t.Target == o.Id && t.Begin == Seconds(5)));
		Verify(() => Keys(messages, lost.Id, AnimationProperty.Translate)[^1] == new AnimationPoint(50, AnimationMessages.Fall));
		Verify(() => ((AnimationNumber)Keys(messages, lost.Id, AnimationProperty.Opacity)[^1]).Value == 0);
		var stalled = messages.Of("e3")[4];
		Verify(() => Keys(messages, stalled.Id, AnimationProperty.Translate)[^1] == new AnimationPoint(70, 0));

		// An always stream shows from the start and never hides.
		var always = messages.Of("e3")[^1];
		Verify(() => !messages.Lowered.Tracks.Any(t => t.Target == always.Id && t.Property == AnimationProperty.Opacity));

		static AnimationTarget Target(AnimationElement element) => new(null, "#333333", "M0,0L100,0", 1);
	}

	[Test]
	public void EachStepsFrameShowsItsMessages()
	{
		var animated = Mermaid.Default.Render(Source(Orders, Flowchart)).Animation!;

		// A token shows while it runs, with its text, and not at its step's end.
		Verify(() => Shown(animated.FrameAt(TimeSpan.FromSeconds(1.25))).SequenceEqual(["trail", "stream", "token:order #42"]), $"{string.Join(", ", Shown(animated.FrameAt(TimeSpan.FromSeconds(1.25))))}");
		Verify(() => Shown(animated.FrameAt(TimeSpan.FromSeconds(2.25))).Contains("token:order #42") && Shown(animated.FrameAt(TimeSpan.FromSeconds(2.75))).Contains("token:rejected"));
		Verify(() => Shown(animated.FrameAtStep(1)).SequenceEqual(["trail", "trail", "stream"]), $"{string.Join(", ", Shown(animated.FrameAtStep(1)))}");

		// A ping's reply runs in the second half, a lost token is gone at its step's end, a stalled one stays.
		Verify(() => Shown(animated.FrameAt(TimeSpan.FromSeconds(4.75))).Contains("token:no"));
		Verify(() => !Shown(animated.FrameAtStep(5)).Any(s => s.StartsWith("token", StringComparison.Ordinal)), $"{string.Join(", ", Shown(animated.FrameAtStep(5)))}");
		Verify(() => Shown(animated.FrameAtStep(6)).Contains("token:"), $"{string.Join(", ", Shown(animated.FrameAtStep(6)))}");

		// The link shows when its drawing arrives and hides when its erasing begins.
		Verify(() => LinkHidden(animated.FrameAt(TimeSpan.FromSeconds(7))) && Shown(animated.FrameAt(TimeSpan.FromSeconds(7))).Contains("draw"));
		Verify(() => !LinkHidden(animated.FrameAtStep(7)));
		Verify(() => LinkHidden(animated.FrameAtStep(8)) && LinkHidden(animated.FrameAt(TimeSpan.FromSeconds(1))));
	}

	[Test]
	public void TheManifestAndTheStylesheetOutputCarryTheOverlays()
	{
		var source = Source(Orders, Flowchart);
		var animated = Mermaid.Default.Render(source).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0, $"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		var properties = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("property").GetString()).Distinct().Order().ToList();
		Verify(() => properties.SequenceEqual(["dash", "opacity", "translate"]), $"{string.Join(", ", properties)}");
		Verify(() => animated.Layers.Any(l => l.Id == "e3~token-1" && l.Svg.Contains(">rejected<", StringComparison.Ordinal)));
		Verify(() => manifest.RootElement.GetProperty("names").GetProperty("e3~token-1").GetString() == "Billing → Dead letters");
		var painted = manifest.RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "e4~draw-0");
		Verify(() => painted.TryGetProperty("path", out _) && painted.GetProperty("strokeWidth").GetDouble() == 1);

		var svg = Mermaid.Default.RenderSvg(source);
		var metadata = Regex.Match(svg, "<metadata class=\"stm-animation\">(.*?)</metadata>").Groups[1].Value.Replace("&quot;", "\"", StringComparison.Ordinal);
		using var json = JsonDocument.Parse(metadata);
		Verify(() => JsonElement.DeepEquals(json.RootElement.GetProperty("names"), manifest.RootElement.GetProperty("names")));
		Verify(() => Regex.Count(svg, "class=\"stm-message stm-message-token\" aria-hidden=\"true\"") == animated.Layers.Count(l => l.Id.Contains("~token-", StringComparison.Ordinal)));
		Verify(() => svg.Contains("class=\"stm-tokens\"", StringComparison.Ordinal) && svg.Contains("translate:", StringComparison.Ordinal));
		SvgDocuments.Checked(svg);
	}

	[Test]
	public void RenderGivesTheSvgOfEachOutputBesideTheOverlays()
	{
		var source = Source(Orders, Flowchart);
		foreach (var options in new[] { new RenderOptions(), Attributes })
		{
			var rendered = Mermaid.Default.Render(source, options);

			Verify(() => rendered.IsAnimated);
			Verify(() => rendered.Svg == Mermaid.Default.RenderSvg(source, options));
			Verify(() => rendered.Animation!.Layers.Any(l => l.Id == "e3~token-1"));
		}
	}

	[Test]
	public void ASequenceDiagramDrawsEachMessageActionInBothOutputs()
	{
		var source = Source("steps:\n  - stream: Client -> S\n  - travel: { route: Client -> S, token: hello, becomes: hi, as: ok }\n  - ping: Client -> S\n  - travel: { route: S -> Client, ends: stall }\n  - draw: S -> Client\n  - erase: Client -> Client", Sequence);
		var animated = Mermaid.Default.Render(source).Animation!;

		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0, $"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		Verify(() => Shown(animated.FrameAt(TimeSpan.FromSeconds(0.5))).SequenceEqual(["stream"]));
		Verify(() => Shown(animated.FrameAt(TimeSpan.FromSeconds(1.75))).Contains("token:hi"), $"{string.Join(", ", Shown(animated.FrameAt(TimeSpan.FromSeconds(1.75))))}");
		Verify(() => Shown(animated.FrameAtStep(3)).Contains("token:"));
		Verify(() => Shown(animated.FrameAt(TimeSpan.FromSeconds(4.5))).Contains("draw"));
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
	}

	[Test]
	public void AStillOutputAndAPlainTravelDrawNoOverlays()
	{
		var source = Source(Orders, Flowchart);
		Verify(() => !Mermaid.Default.RenderSvg(source, Attributes).Contains("stm-message", StringComparison.Ordinal));
		var off = new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } };
		Verify(() => !Mermaid.Default.RenderSvg(source, off).Contains("stm-message", StringComparison.Ordinal));
		var plain = Mermaid.Default.RenderSvg(Source("steps:\n  - travel: Topic -> Billing", Flowchart));
		Verify(() => !plain.Contains("stm-message", StringComparison.Ordinal) && plain.Contains("stm-anim-dot", StringComparison.Ordinal));
	}

	[Test]
	public void ATokenOfTheBlockKeepsWhatItBecame()
	{
		var animation = Animate("tokens:\n  order: { text: new, as: info }\nsteps:\n  - travel: { route: Topic -> Billing, token: order, becomes: paid }\n  - travel: { route: Billing -> Dead letters, token: order }\n  - travel: { route: Topic -> Shipping, token: other }", Flowchart);

		Travels(animation, "e1 0+1 until 1 token 'new':info becomes 'paid':info", "e3 1+1 until 2 token 'paid':info", "e2 2+1 until 3 token 'other'");
	}

	private static List<AnimationValue> Keys(AnimationMessages messages, string id, AnimationProperty property) =>
		[.. messages.Lowered.Tracks.Where(t => t.Target == id && t.Property == property).SelectMany(t => t.Keyframes).Select(k => k.Value)];

	// The kinds of message overlays a frame shows, a token with its text: not in a group of opacity 0.
	private static List<string> Shown(string frame) => [.. XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("stm-message ", StringComparison.Ordinal) == true)
		.Where(e => !e.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"))
		.Select(e => e.Attribute("class")!.Value["stm-message stm-message-".Length..] is var kind && kind == "token"
			? "token:" + string.Concat(e.Descendants().Where(d => d.Name.LocalName == "text").Select(d => d.Value))
			: kind)];

	// Whether the edge e4's path is in a group of opacity 0.
	private static bool LinkHidden(string frame) => XDocument.Parse(frame).Descendants()
		.Single(e => e.Attribute("id")?.Value.EndsWith("-e4", StringComparison.Ordinal) == true)
		.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0");

	private static void Steps(DiagramAnimation animation, params string[] expected)
	{
		var actual = animation.Steps.Select(s => $"{S(s.Begin.TotalSeconds)}-{S(s.End.TotalSeconds)} {s.Label}" + (s.From is null ? "" : $" {s.From}>{s.To}")).ToList();
		Verify(() => actual.SequenceEqual(expected), $"{string.Join('\n', actual)}\n{string.Join('\n', animation.Problems)}");
	}

	private static void Travels(DiagramAnimation animation, params string[] expected)
	{
		var actual = animation.Tracks.Where(t => t.Travel is not null).Select(Line).ToList();
		Verify(() => actual.SequenceEqual(expected), $"{string.Join('\n', actual)}\n{string.Join('\n', animation.Problems)}");
	}

	/// <summary>A travel as <c>target begin+dur until</c> and its message members.</summary>
	private static string Line(AnimationTrack track)
	{
		if (track.Travel is not { } travel)
		{
			return $"{track.Target} {track.Property} " + string.Join(", ", track.Keyframes.Select(k => $"{S(k.At.TotalSeconds)}={k.Value}"));
		}

		var line = $"{track.Target} {S(travel.Begin.TotalSeconds)}+{S(travel.Duration.TotalSeconds)}";
		line += travel.Highlight is { } highlight ? $" until {S(highlight.Until.TotalSeconds)}" : "";
		line += travel.Dot is null ? "" : " dot";
		line += travel.Token is { } token ? " token " + Token(token) : "";
		line += travel.Becomes is { } becomes ? " becomes " + Token(becomes) : "";
		line += travel.Ends == AnimationTravelEnd.Arrives ? "" : " ends " + travel.Ends.ToString().ToLowerInvariant();
		line += travel.Stream is { } rate ? " stream " + rate.ToString().ToLowerInvariant() : "";
		line += travel.Link is { } link ? " " + link.ToString().ToLowerInvariant() : "";
		return line + (track.Reversed.Count > 0 ? " reverse" : "");

		static string Token(AnimationToken token) => $"'{token.Text}'" + (token.Role is { } role ? ":" + role.ToString().ToLowerInvariant() : "");
	}

	private static string S(double value) => Math.Round(value, 3).ToString(CultureInfo.InvariantCulture);
}
