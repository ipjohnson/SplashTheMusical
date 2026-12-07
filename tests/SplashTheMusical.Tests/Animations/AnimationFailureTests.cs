using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The failure and recovery actions of docs/animation.md, hang, fail, cut, restore, cascade, retry, scale, recover and
/// ghost: the overlays they lower to, the frames, the manifest and the stylesheet output that draw them, and a recover
/// that leaves the diagram as it was before the failure.
/// </summary>
public class AnimationFailureTests
{
	private const string Flowchart = """
		flowchart LR
		  Client --> Balancer
		  Balancer --> API
		  Balancer --> Cache
		  API --> DB
		""";

	private const string Story = """
		---
		animation:
		  steps:
		    - label: Requests flow
		      badge: { at: Client, text: v1 }
		    - label: API stops answering
		      hang: API
		    - label: The balancer gives up on it
		      fail: { API: timeout }
		    - label: The disk fills
		      cascade: { route: DB -> API -> Balancer, reason: disk full }
		    - label: The client retries
		      retry: { route: Client -> Balancer, times: 3, backoff: true, succeeds: true }
		    - label: The cache link drops
		      cut: Balancer -> Cache
		      ghost: [Cache]
		    - label: API scales out
		      scale: { API: 3 }
		    - label: Everything recovers
		      recover: [API, DB, Balancer]
		      restore: Balancer -> Cache
		      ghost: { Cache: clear }
		      scale: { API: 1 }
		---
		""" + "\n" + Flowchart;

	[Test]
	public void TheFrameAfterRecoverIsTheFrameBeforeTheFailure()
	{
		var animated = Mermaid.Default.Render(Story).Animation!;
		var before = animated.FrameAtStep(0);
		var after = animated.FrameAtStep(animated.Animation!.Steps.Count - 1);

		Verify(() => animated.Animation.Problems.Count == 0, $"{string.Join('\n', animated.Animation.Problems)}");
		SameFrame(after, before);
		Verify(() => ShownKinds(before).SequenceEqual(["badge"]), $"{string.Join(", ", ShownKinds(before))}");
		Verify(() => before != animated.FrameAtStep(2) && before != animated.FrameAtStep(3));
	}

	[Test]
	public void RecoverUndoesAFailAndACascadeAlone()
	{
		var source = "---\nanimation:\n  steps:\n    - badge: { at: Client, text: v1 }\n    - fail: API\n      cascade: DB -> API -> Balancer\n    - recover: [Balancer, DB, API]\n---\n" + Flowchart;
		var animated = Mermaid.Default.Render(source).Animation!;

		SameFrame(animated.FrameAtStep(2), animated.FrameAtStep(0));
		Verify(() => ShownKinds(animated.FrameAtStep(1)).Count(k => k == "mark") == 3, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
	}

	[Test]
	public void EachStepsFrameDrawsItsActionsStill()
	{
		var animated = Mermaid.Default.Render(Story).Animation!;

		Verify(() => ShownKinds(animated.FrameAtStep(1)).SequenceEqual(["badge", "mark", "count"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
		Verify(() => Shown(animated.FrameAtStep(1)).SequenceEqual(["v1", "750 ms"]), $"{string.Join(", ", Shown(animated.FrameAtStep(1)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(2)).SequenceEqual(["cut", "badge", "mark", "badge"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		Verify(() => Shown(animated.FrameAtStep(2)).SequenceEqual(["v1", "timeout"]), $"{string.Join(", ", Shown(animated.FrameAtStep(2)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(3)).Count(k => k == "link") == 2 && ShownKinds(animated.FrameAtStep(3)).Count(k => k == "mark") == 3, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(3)))}");
		Verify(() => Shown(animated.FrameAtStep(3)).Contains("disk full"));
		var retrying = Shown(animated.FrameAt(TimeSpan.FromSeconds(4.5)));
		Verify(() => retrying.Contains("2/3"), $"{string.Join(", ", retrying)}");
		Verify(() => Shown(animated.FrameAtStep(4)).Contains("3/3") && !Shown(animated.FrameAtStep(5)).Contains("3/3"));
		Verify(() => ShownKinds(animated.FrameAtStep(5)).Count(k => k == "cut") == 2 && ShownKinds(animated.FrameAtStep(5)).Count(k => k == "ghost") == 1, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(5)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(6)).Count(k => k == "replica") == 2 && Shown(animated.FrameAtStep(6)).Contains("×3"), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(6)))}");
		Verify(() => Opacity(animated.FrameAtStep(5), "Cache") == "0.4", $"{Opacity(animated.FrameAtStep(5), "Cache")}");
	}

	[Test]
	public void ReplicasStackOutOneByOneAndFoldBack()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Story).Animation!);
		var replicas = states.Of("API").Where(o => o.Kind == StateOverlayKind.Replica).ToList();
		var tags = states.Of("API").Where(o => o.Kind == StateOverlayKind.Replicas).Select(o => o.Text).ToList();

		Verify(() => replicas.Select(r => r.Slot).SequenceEqual([1, 2]));
		Verify(() => replicas[0].Changes[0].At < replicas[1].Changes[0].At && replicas[1].Changes[0].At <= TimeSpan.FromSeconds(6.5));
		Verify(() => replicas.All(r => r.Changes.Count == 2 && !r.ShownAtEnd));
		Verify(() => tags.SequenceEqual(["×2", "×3"]), $"{string.Join(", ", tags)}");
		var many = AnimationStates.Lower(Mermaid.Default.Parse(Story.Replace("API: 3", "API: 12", StringComparison.Ordinal)).Animation!);
		Verify(() => many.Of("API").Count(o => o.Kind == StateOverlayKind.Replica) == AnimationStates.MaxStacked);
		Verify(() => many.Of("API").Any(o => o.Text == "×12"));
	}

	[Test]
	public void TheManifestHasALayerPerOverlayAndOnlyPropertiesBothPlayersDraw()
	{
		var animated = Mermaid.Default.Render(Story).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var properties = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("property").GetString()).Distinct().Order().ToList();

		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0, $"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		Verify(() => properties.SequenceEqual(["opacity", "scale", "travel"]), $"{string.Join(", ", properties)}");
		foreach (var kind in new[] { "~cut-", "~ghost-", "~replica-", "~replicas-", "~mark-", "~badge-", "~count-", "~link-" })
		{
			Verify(() => animated.Layers.Any(l => l.Id.Contains(kind, StringComparison.Ordinal)), kind);
		}

		var names = manifest.RootElement.GetProperty("names");
		Verify(() => names.EnumerateObject().Any(n => n.Name.Contains("~cut-", StringComparison.Ordinal) && n.Value.GetString() == "Balancer → API"));
		Verify(() => animated.Layers.Single(l => l.Id == "API~replica-1").Svg.Contains("<rect", StringComparison.Ordinal));
	}

	[Test]
	public void TheStylesheetOutputDrawsEveryActionAndTheStillOnlyTheFinalState()
	{
		var svg = Mermaid.Default.RenderSvg(Story);
		var still = Mermaid.Default.RenderSvg(Story, new RenderOptions { Output = SvgOutput.Attributes });

		foreach (var kind in new[] { "cut", "ghost", "replica", "replicas", "mark", "badge", "count", "link" })
		{
			Verify(() => svg.Contains($"class=\"stm-state stm-state-{kind}\"", StringComparison.Ordinal), kind);
		}

		Verify(() => svg.IndexOf("class=\"stm-replicas\"", StringComparison.Ordinal) < svg.IndexOf("class=\"nodes\"", StringComparison.Ordinal));
		Verify(() => Regex.Count(still, "class=\"stm-state ") == 1 && still.Contains(">v1<", StringComparison.Ordinal), $"{still}");
		SvgDocuments.Checked(svg);
		SvgDocuments.Checked(still);
	}

	[Test]
	public void ASequenceDiagramHangsFailsCutsAndGhosts()
	{
		const string Sequence = """
			---
			animation:
			  steps:
			    - hang: S
			    - fail: S
			      ghost: [msg:2]
			    - recover: S
			      ghost: { msg:2: clear }
			---
			sequenceDiagram
			  participant C as Client
			  C->>S: Hello
			  S-->>C: Hi
			""";
		var animated = Mermaid.Default.Render(Sequence).Animation!;

		Verify(() => animated.Animation!.Problems.Count == 0, $"{string.Join('\n', animated.Animation!.Problems)}");
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
		Verify(() => ShownKinds(animated.FrameAtStep(1)).Order().SequenceEqual(["badge", "cut", "ghost", "mark"]), $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
		Verify(() => ShownKinds(animated.FrameAtStep(2)).Count == 0, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		var scaled = Mermaid.Default.Parse(Sequence.Replace("- hang: S", "- scale: { S: 2 }", StringComparison.Ordinal)).Animation!;
		Verify(() => scaled.Problems.Any(p => p.Message.Contains("scale does not apply to participant 'S'", StringComparison.Ordinal)), $"{string.Join('\n', scaled.Problems)}");
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(Sequence));
	}

	[Test]
	public void TheAdvancedTracksTakeCutGhostAndReplicas()
	{
		const string Source = """
			---
			animation:
			  duration: 2s
			  tracks:
			    - target: Balancer -> API
			      cut: [{ at: 0s, value: false }, { at: 1s, value: true }]
			    - target: Cache
			      ghost: [{ at: 0s, value: true }, { at: 1s, value: none }]
			    - target: API
			      replicas: [{ at: 0s, value: none }, { at: 1s, value: 4, ease: linear }]
			    - target: Client
			      replicas: [{ at: 0s, value: 1.5 }]
			    - target: Client -> Balancer
			      cut: [{ at: 0s, value: yes }]
			    - target: Cache
			      cut: [{ at: 0s, value: true }]
			---
			""" + "\n" + Flowchart;
		var animation = Mermaid.Default.Parse(Source).Animation!;
		var states = AnimationStates.Lower(animation);

		Verify(() => animation.Problems.Count == 3, $"{string.Join('\n', animation.Problems.Select(p => p.Message))}");
		Verify(() => animation.Problems.Any(p => p.Message.Contains("'1.5' is not a number of replicas", StringComparison.Ordinal)));
		Verify(() => animation.Problems.Any(p => p.Message.Contains("'yes' is not a value of cut", StringComparison.Ordinal)));
		Verify(() => animation.Problems.Any(p => p.Message.Contains("cut does not apply to node 'Cache'", StringComparison.Ordinal)));
		Verify(() => states.Overlays.Count(o => o.Kind == StateOverlayKind.Cut) == 1 && states.Overlays.Single(o => o.Kind == StateOverlayKind.Ghost).Initial);
		Verify(() => states.Of("API").Count(o => o.Kind == StateOverlayKind.Replica) == AnimationStates.MaxStacked);
	}

	// Equal frames, or a failure that names the first element that differs.
	private static void SameFrame(string actual, string expected)
	{
		var actualTags = actual.Split('>');
		var expectedTags = expected.Split('>');
		var first = Enumerable.Range(0, Math.Max(actualTags.Length, expectedTags.Length))
			.FirstOrDefault(i => i >= actualTags.Length || i >= expectedTags.Length || actualTags[i] != expectedTags[i], -1);
		Verify(() => first == -1, $"tag {first} differs\n    expected: {(first >= 0 && first < expectedTags.Length ? expectedTags[first] : "(none)")}\n    actual:   {(first >= 0 && first < actualTags.Length ? actualTags[first] : "(none)")}");
	}

	// The opacity of the layer group of the element with the id, in a frame.
	private static string? Opacity(string frame, string id) => XDocument.Parse(frame).Descendants()
		.FirstOrDefault(e => e.Attribute("data-id")?.Value == id)?
		.Ancestors().Select(a => a.Attribute("opacity")?.Value).FirstOrDefault(o => o is not null);

	// The text of each badge, count and replica tag a frame shows: not in a group of opacity 0.
	private static List<string> Shown(string frame) => [.. Visible(frame)
		.Where(g => g.Attribute("class")!.Value is "stm-state stm-state-badge" or "stm-state stm-state-count" or "stm-state stm-state-replicas")
		.Select(g => g.Descendants().Single(e => e.Name.LocalName == "text").Value)];

	private static List<string> ShownKinds(string frame) => [.. Visible(frame).Select(g => g.Attribute("class")!.Value["stm-state stm-state-".Length..])];

	private static IEnumerable<XElement> Visible(string frame) => XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("stm-state ", StringComparison.Ordinal) == true)
		.Where(e => !e.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"));
}
