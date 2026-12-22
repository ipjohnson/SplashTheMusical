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

	[VerifyTest]
	public void TheFrameAfterRecoverIsTheFrameBeforeTheFailure()
	{
		var animated = Mermaid.Default.Render(Story).Animation!;
		var before = animated.FrameAtStep(0);
		var after = animated.FrameAtStep(animated.Animation!.Steps.Count - 1);

		animated.Animation.Problems.Should().BeEmpty($"{string.Join('\n', animated.Animation.Problems)}");
		SameFrame(after, before);
		ShownKinds(before).Should().Equal(["badge"], $"{string.Join(", ", ShownKinds(before))}");
		before.Should().NotBe(animated.FrameAtStep(2));
		before.Should().NotBe(animated.FrameAtStep(3));
	}

	[VerifyTest]
	public void RecoverUndoesAFailAndACascadeAlone()
	{
		var source = "---\nanimation:\n  steps:\n    - badge: { at: Client, text: v1 }\n    - fail: API\n      cascade: DB -> API -> Balancer\n    - recover: [Balancer, DB, API]\n---\n" + Flowchart;
		var animated = Mermaid.Default.Render(source).Animation!;

		SameFrame(animated.FrameAtStep(2), animated.FrameAtStep(0));
		ShownKinds(animated.FrameAtStep(1)).Count(k => k == "mark").Should().Be(3, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
	}

	[VerifyTest]
	public void EachStepsFrameDrawsItsActionsStill()
	{
		var animated = Mermaid.Default.Render(Story).Animation!;

		ShownKinds(animated.FrameAtStep(1)).Should().Equal(["badge", "mark", "count"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
		Shown(animated.FrameAtStep(1)).Should().Equal(["v1", "750 ms"], $"{string.Join(", ", Shown(animated.FrameAtStep(1)))}");
		ShownKinds(animated.FrameAtStep(2)).Should().Equal(["cut", "badge", "mark", "badge"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		Shown(animated.FrameAtStep(2)).Should().Equal(["v1", "timeout"], $"{string.Join(", ", Shown(animated.FrameAtStep(2)))}");
		ShownKinds(animated.FrameAtStep(3)).Count(k => k == "link").Should().Be(2, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(3)))}");
		ShownKinds(animated.FrameAtStep(3)).Count(k => k == "mark").Should().Be(3, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(3)))}");
		Shown(animated.FrameAtStep(3)).Should().Contain("disk full");
		var retrying = Shown(animated.FrameAt(TimeSpan.FromSeconds(4.5)));
		retrying.Should().Contain("2/3", $"{string.Join(", ", retrying)}");
		Shown(animated.FrameAtStep(4)).Should().Contain("3/3");
		Shown(animated.FrameAtStep(5)).Should().NotContain("3/3");
		ShownKinds(animated.FrameAtStep(5)).Count(k => k == "cut").Should().Be(2, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(5)))}");
		ShownKinds(animated.FrameAtStep(5)).Count(k => k == "ghost").Should().Be(1, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(5)))}");
		ShownKinds(animated.FrameAtStep(6)).Count(k => k == "replica").Should().Be(2, $"{string.Join(", ", ShownKinds(animated.FrameAtStep(6)))}");
		Shown(animated.FrameAtStep(6)).Should().Contain("×3", $"{string.Join(", ", ShownKinds(animated.FrameAtStep(6)))}");
		Opacity(animated.FrameAtStep(5), "Cache").Should().Be("0.4", $"{Opacity(animated.FrameAtStep(5), "Cache")}");
	}

	[VerifyTest]
	public void ReplicasStackOutOneByOneAndFoldBack()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Story).Animation!);
		var replicas = states.Of("API").Where(o => o.Kind == StateOverlayKind.Replica).ToList();
		var tags = states.Of("API").Where(o => o.Kind == StateOverlayKind.Replicas).Select(o => o.Text).ToList();

		replicas.Select(r => r.Slot).Should().Equal([1, 2]);
		(replicas[0].Changes[0].At < replicas[1].Changes[0].At).Should().BeTrue();
		(replicas[1].Changes[0].At <= TimeSpan.FromSeconds(6.5)).Should().BeTrue();
		replicas.All(r => r.Changes.Count == 2 && !r.ShownAtEnd).Should().BeTrue();
		tags.Should().Equal(["×2", "×3"], $"{string.Join(", ", tags)}");
		var many = AnimationStates.Lower(Mermaid.Default.Parse(Story.Replace("API: 3", "API: 12", StringComparison.Ordinal)).Animation!);
		many.Of("API").Count(o => o.Kind == StateOverlayKind.Replica).Should().Be(AnimationStates.MaxStacked);
		many.Of("API").Any(o => o.Text == "×12").Should().BeTrue();
	}

	[VerifyTest]
	public void TheManifestHasALayerPerOverlayAndOnlyPropertiesBothPlayersDraw()
	{
		var animated = Mermaid.Default.Render(Story).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var properties = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("property").GetString()).Distinct().Order().ToList();

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		properties.Should().Equal(["opacity", "scale", "travel"], $"{string.Join(", ", properties)}");
		foreach (var kind in new[] { "~cut-", "~ghost-", "~replica-", "~replicas-", "~mark-", "~badge-", "~count-", "~link-" })
		{
			animated.Layers.Any(l => l.Id.Contains(kind, StringComparison.Ordinal)).Should().BeTrue(kind);
		}

		var names = manifest.RootElement.GetProperty("names");
		names.EnumerateObject().Any(n => n.Name.Contains("~cut-", StringComparison.Ordinal) && n.Value.GetString() == "Balancer → API").Should().BeTrue();
		animated.Layers.Single(l => l.Id == "API~replica-1").Svg.Should().Contain("<rect");
	}

	[VerifyTest]
	public void TheStylesheetOutputDrawsEveryActionAndTheStillOnlyTheFinalState()
	{
		var svg = Mermaid.Default.RenderSvg(Story);
		var still = Mermaid.Default.RenderSvg(Story, new RenderOptions { Output = SvgOutput.Attributes });

		foreach (var kind in new[] { "cut", "ghost", "replica", "replicas", "mark", "badge", "count", "link" })
		{
			svg.Should().Contain($"class=\"stm-state stm-state-{kind}\"", kind);
		}

		svg.IndexOf("class=\"stm-replicas\"", StringComparison.Ordinal).Should().BeLessThan(svg.IndexOf("class=\"nodes\"", StringComparison.Ordinal));
		Regex.Count(still, "class=\"stm-state ").Should().Be(1, $"{still}");
		still.Should().Contain(">v1<", $"{still}");
		SvgDocuments.Checked(svg);
		SvgDocuments.Checked(still);
	}

	[VerifyTest]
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

		animated.Animation!.Problems.Should().BeEmpty($"{string.Join('\n', animated.Animation!.Problems)}");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		ShownKinds(animated.FrameAtStep(1)).Order().ToList().Should().Equal(["badge", "cut", "ghost", "mark"], $"{string.Join(", ", ShownKinds(animated.FrameAtStep(1)))}");
		ShownKinds(animated.FrameAtStep(2)).Should().BeEmpty($"{string.Join(", ", ShownKinds(animated.FrameAtStep(2)))}");
		var scaled = Mermaid.Default.Parse(Sequence.Replace("- hang: S", "- scale: { S: 2 }", StringComparison.Ordinal)).Animation!;
		scaled.Problems.Any(p => p.Message.Contains("scale does not apply to participant 'S'", StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', scaled.Problems)}");
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(Sequence));
	}

	[VerifyTest]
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

		animation.Problems.Should().HaveCount(3, $"{string.Join('\n', animation.Problems.Select(p => p.Message))}");
		animation.Problems.Any(p => p.Message.Contains("'1.5' is not a number of replicas", StringComparison.Ordinal)).Should().BeTrue();
		animation.Problems.Any(p => p.Message.Contains("'yes' is not a value of cut", StringComparison.Ordinal)).Should().BeTrue();
		animation.Problems.Any(p => p.Message.Contains("cut does not apply to node 'Cache'", StringComparison.Ordinal)).Should().BeTrue();
		states.Overlays.Count(o => o.Kind == StateOverlayKind.Cut).Should().Be(1);
		states.Overlays.Single(o => o.Kind == StateOverlayKind.Ghost).Initial.Should().BeTrue();
		states.Of("API").Count(o => o.Kind == StateOverlayKind.Replica).Should().Be(AnimationStates.MaxStacked);
	}

	// Equal frames, or a failure that names the first element that differs.
	private static void SameFrame(string actual, string expected)
	{
		var actualTags = actual.Split('>');
		var expectedTags = expected.Split('>');
		var first = Enumerable.Range(0, Math.Max(actualTags.Length, expectedTags.Length))
			.FirstOrDefault(i => i >= actualTags.Length || i >= expectedTags.Length || actualTags[i] != expectedTags[i], -1);
		first.Should().Be(-1, $"tag {first} differs\n    expected: {(first >= 0 && first < expectedTags.Length ? expectedTags[first] : "(none)")}\n    actual:   {(first >= 0 && first < actualTags.Length ? actualTags[first] : "(none)")}");
	}

	// The opacity of the layer group of the element with the id, in a frame.
	private static string? Opacity(string frame, string id) => XDocument.Parse(frame).Descendants()
		.FirstOrDefault(e => e.Attribute("data-id")?.Value == id)?
		.Ancestors().Select(a => a.Attribute("opacity")?.Value).FirstOrDefault(o => o is not null);

	// The text of each badge, count and replica tag a frame shows: not in a group of opacity 0.
	private static List<string> Shown(string frame) => [.. Visible(frame)
		.Where(g => g.Attribute("class")!.Value is "stm-state stm-state-badge" or "stm-state stm-state-count" or "stm-state stm-state-replicas")
		.Select(g => g.Descendants().Single(e => e.Name.LocalName == "text" && e.Nodes().Any()).Value)];

	private static List<string> ShownKinds(string frame) => [.. Visible(frame).Select(g => g.Attribute("class")!.Value["stm-state stm-state-".Length..])];

	private static IEnumerable<XElement> Visible(string frame) => XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("stm-state ", StringComparison.Ordinal) == true)
		.Where(e => !e.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"));
}
