using System.Text.Json;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The state diagram's animation of docs/animation.md: run, which moves the ring from state to state and carries each
/// transition's event, try, which refuses a transition, auto, which runs every transition, the natural order of
/// composite states, the start and end states a route names [*], and the problems of each.
/// </summary>
public class AnimationStateMachineTests
{
	private const string Machine = """
		stateDiagram-v2
		  [*] --> Idle
		  Idle --> Loading : fetch
		  Loading --> Ready : ok
		  Loading --> Error : timeout
		  Error --> Idle : retry
		""";

	private const string Composite = """
		stateDiagram-v2
		  [*] --> Idle
		  Idle --> Active : start
		  state Active {
		    [*] --> Working
		    Working --> Paused : pause
		    Paused --> Working : resume
		    Working --> [*] : finish
		  }
		  Active --> Done : close
		  Done --> [*]
		""";

	private const string Story = """
		---
		animation:
		  steps:
		    - label: A fetch that times out
		      run: "[*] -> Idle -> Loading -> Error"
		    - label: Retry, and this time it loads
		      run: Error -> Idle -> Loading -> Ready
		    - label: Ready cannot go straight to Error
		      try: { route: Ready -> Error, reason: no transition }
		---
		""" + "\n" + Machine;

	[VerifyTest]
	public void RunMovesTheRingFromStateToStateAndCarriesEachEvent()
	{
		var animation = Parse(Story);
		var states = AnimationStates.Lower(animation);

		animation.Steps.Select(s => (s.Begin.TotalSeconds, s.End.TotalSeconds, s.Label, s.From, s.To)).Should().Equal(
		[
			(0, 3.5, "A fetch that times out", "root_start", "Error"),
			(3.5, 7, "Retry, and this time it loads", "Error", "Ready"),
			(7, 8, "Ready cannot go straight to Error", "Ready", "Error"),
		]);
		Ringed(states, 0.5).Should().Equal(["root_start"]);
		Ringed(states, 1.5).Should().Equal(["Idle"]);
		Ringed(states, 3).Should().Equal(["Loading"]);
		Ringed(states, 3.5).Should().Equal(["Error"]);
		Ringed(states, 6).Should().Equal(["Loading"]);
		Ringed(states, 7).Should().Equal(["Ready"]);
		Ringed(states, 8).Should().Equal(["Ready"]);
		var events = animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => t.Travel!.Token?.Text ?? "dot").ToList();
		events.Should().Equal(["dot", "fetch", "timeout", "retry", "fetch", "ok"], $"{string.Join(", ", events)}");
		var hops = animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => (t.Travel!.Begin.TotalSeconds, t.Travel.Duration.TotalSeconds)).ToList();
		hops.Should().Equal([(0, 1), (1, 1), (2, 1), (3.5, 1), (4.5, 1), (5.5, 1)], $"{string.Join(", ", hops)}");
	}

	[VerifyTest]
	public void TryOfATransitionTheMachineLacksDrawsTheReasonAndKeepsTheRing()
	{
		var states = AnimationStates.Lower(Parse(Story));
		var reason = states.Overlays.Single(o => o.Kind == StateOverlayKind.Because);

		reason.Members.Select(m => m.Id).Should().Equal(["Ready", "Error"]);
		reason.Text.Should().Be("no transition");
		reason.Role.Should().Be(AnimationRole.Fail);
		ShownAt(reason, 8).Should().BeTrue();
		ShownAt(reason, 7).Should().BeFalse();
		Ringed(states, 7.5).Should().Equal(["Ready"]);
	}

	[VerifyTest]
	public void TryOfATransitionTheMachineHasStopsTheTokenShortWithTheReason()
	{
		var source = "---\nanimation:\n  steps:\n    - run: \"[*] -> Idle\"\n    - try: { route: Idle -> Loading, reason: offline }\n    - try: Idle -> Loading |fetch|\n---\n" + Machine;
		var animation = Parse(source);
		var states = AnimationStates.Lower(animation);
		var refused = animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).Skip(1).Select(t => t.Travel!).ToList();

		refused.Select(t => (t.Ends, t.Token)).Should().Equal(
		[
			(AnimationTravelEnd.Stall, new AnimationToken("fetch", AnimationRole.Fail)),
			(AnimationTravelEnd.Stall, new AnimationToken("fetch", AnimationRole.Fail)),
		]);
		var callout = states.Overlays.Single(o => o.Kind == StateOverlayKind.Callout);
		callout.Owner.Id.Should().Be("edge1");
		callout.Text.Should().Be("offline");
		ShownAt(callout, 2.5).Should().BeTrue();
		ShownAt(callout, 3).Should().BeFalse();
		Ringed(states, 2.5).Should().Equal(["Idle"]);
		Ringed(states, 3.5).Should().Equal(["Idle"]);
		animation.Steps.Select(s => s.Label).Should().Equal(["[*] → Idle", "offline", "Idle → Loading"]);
	}

	[VerifyTest]
	public void ARunThroughATransitionTheMachineLacksNamesTheTransitionsTheStateHas()
	{
		var source = "---\nanimation:\n  steps:\n    - run: Ready -> Error\n    - run: Loading -> Idle\n    - run: Idel -> Loading\n    - run: Idle -> Loading |ok|\n    - show: Idle\n---\n" + Machine;
		var problems = Parse(source).Problems;

		problems.Select(p => (p.Code, p.Message)).Should().Equal(
		[
			(AnimationProblemCode.UnknownTarget, "Ready has no transition to Error. Ready has transitions from Loading"),
			(AnimationProblemCode.UnknownTarget, "Loading has no transition to Idle. Loading has transitions to Ready and Error, and from Idle"),
			(AnimationProblemCode.UnknownTarget, "'Idel' names no state of the state diagram: write the id or the label of one of its states, [*], Idle, Loading, Ready and Error"),
			(AnimationProblemCode.UnknownTarget, "Idle has no transition to Loading with the text 'ok'. Its transitions with Loading have 'fetch'"),
		], $"{string.Join('\n', problems.Select(p => p.Message))}");
		problems[2].Suggestion.Should().Be("Idle");
	}

	[VerifyTest]
	public void StartAndEndStatesAreNamedByTheTransitionTheyTake()
	{
		var source = "---\nanimation:\n  steps:\n    - run: \"[*] -> Idle -> Active -> Working -> Paused\"\n    - run: Paused -> Working -> [*] -> Done -> [*]\n    - show: \"[*]\"\n---\n" + Composite;
		var animation = Parse(source);
		var states = AnimationStates.Lower(animation);

		animation.Steps.Take(2).Select(s => (s.From, s.To)).Should().Equal([("root_start", "Paused"), ("Paused", "root_end")]);
		Ringed(states, 1.5).Should().Equal(["Idle"]);
		Ringed(states, 2.5).Should().BeEmpty("a composite state takes no ring");
		Ringed(states, 3.5).Should().Equal(["Working"]);
		Ringed(states, 7).Should().Equal(["Active_end"]);
		Ringed(states, 9).Should().Equal(["root_end"]);
		var travelled = animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => t.Elements.Single().Id).ToList();
		travelled.Should().Equal(["edge0", "edge1", "edge2", "edge3", "edge4", "edge5", "edge6", "edge7"], $"{string.Join(", ", travelled)}");
		animation.Problems.Select(p => p.Message).Should().Equal(
			["[*] names a start or end state only in a route, by the transition it takes, such as \"[*] -> Idle\": write a route, quoted because it starts with ["]);
	}

	[VerifyTest]
	public void AnUnquotedStartStateIsAYamlErrorThatSaysToQuoteIt()
	{
		var source = "---\nanimation:\n  steps:\n    - run: [*] -> Idle\n---\n" + Machine;

		var error = Throws<MermaidParseException>(() => Mermaid.Default.Parse(source));
		error.Message.Should().Contain("A value that starts with [*], such as a state diagram's route, is quoted: write \"[*] -> Idle\".");
	}

	[VerifyTest]
	public void AutoRunsEveryTransitionInOrder()
	{
		var animation = Parse("---\nanimation: auto\n---\n" + Machine + "\n  Ready --> [*]\n");
		var states = AnimationStates.Lower(animation);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Select(s => s.Label).Should().Equal(["[*] → Idle", "fetch", "ok", "timeout", "retry", "Ready → [*]"]);
		animation.Steps[2].End.Should().Be(TimeSpan.FromSeconds(4.5));
		Ringed(states, 4.5).Should().Equal(["Ready"]);
		Ringed(states, 5).Should().Equal(["Loading"], "the next run starts at its transition's first state");
	}

	[VerifyTest]
	public void BuildShowsACompositeStateWhenATransitionEntersIt()
	{
		var animation = Parse("---\nanimation: build\n---\n" + Composite);
		var shown = animation.Tracks.Where(t => t.Property == AnimationProperty.Opacity)
			.GroupBy(t => (int)t.Keyframes[0].At.TotalSeconds)
			.Select(g => string.Join(" ", g.SelectMany(t => t.Elements).Select(e => e.Id)))
			.ToList();

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		shown.Should().Equal(
		[
			"root_start",
			"Idle edge0",
			"Active edge1",
			"Done Active_start edge6",
			"root_end Working edge2 edge7",
			"Paused Active_end edge3 edge5",
			"edge4",
		], $"{string.Join('\n', shown)}");
	}

	[VerifyTest]
	public void BothOutputsPlayTheMachine()
	{
		var rendered = Mermaid.Default.Render(Story);
		var animated = rendered.Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var still = Mermaid.Default.RenderSvg(Story, new RenderOptions { Output = SvgOutput.Attributes });

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		foreach (var layer in new[] { "Idle~mark-0", "Ready~because-0", "edge1~token-0", "root_start~mark-0", "edge1~trail-0" })
		{
			animated.Layers.Any(l => l.Id == layer).Should().BeTrue(layer);
		}

		manifest.RootElement.GetProperty("names").GetProperty("root_start").GetString().Should().Be("[*]");
		rendered.Svg.Should().Contain("class=\"stm-animation\"");
		rendered.Svg.Should().Contain("class=\"stm-state stm-state-mark\"");
		rendered.Svg.Should().Contain("stm-anim-");
		still.Should().NotContain("stm-anim-");
		Ringed(AnimationStates.Lower(animated.Animation), 8).Should().Equal(["Ready"]);
		animated.FrameAtStep(0).Should().NotBe(animated.FrameAtStep(1));
		SvgDocuments.Checked(rendered.Svg);
		SvgDocuments.Checked(still);
	}

	[VerifyTest]
	public void RunAndTryApplyOnlyToAStateDiagram()
	{
		var problems = Parse("---\nanimation:\n  steps:\n    - run: A -> B\n    - try: A -> B\n---\nflowchart LR\n  A --> B\n").Problems;

		problems.Select(p => (p.Code, p.Message)).Should().Equal(
		[
			(AnimationProblemCode.PropertyNotApplicable, "run follows the transitions of a state diagram: on a flowchart write travel and a route, such as A -> B"),
			(AnimationProblemCode.PropertyNotApplicable, "try follows the transitions of a state diagram: on a flowchart write travel and a route, such as A -> B"),
		], $"{string.Join('\n', problems.Select(p => p.Message))}");
	}

	[VerifyTest]
	public void TryRefusesOneTransitionInItsOwnWords()
	{
		var source = "---\nanimation:\n  steps:\n    - try: Ready -> Error -> Idle\n    - try: { route: Ready -> Error, why: no }\n    - try: { reason: no }\n    - try: Ready\n    - try: Ready -> Ready\n    - show: Idle\n---\n" + Machine;
		var problems = Parse(source).Problems.Select(p => p.Message).ToList();

		problems.Should().Equal(
		[
			"a try refuses one transition, so 'Ready -> Error -> Idle' has one hop too many: write two states, such as Ready -> Error",
			"'why' is not a key of try: write a map such as { route: Ready -> Error, reason: no transition }",
			"the try has no route: write a map such as { route: Ready -> Error, reason: no transition }",
			"'Ready' is not a route: write the states it runs through, such as { route: Ready -> Error, reason: no transition }, and quote a route that starts with [*]",
			"'Ready -> Ready' runs from Ready to itself, which has no transition: name a state it has a transition to, or none",
		], $"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheExpansionReadsBackToTheSameAnimation()
	{
		var expanded = Mermaid.Default.ExpandAnimation(Story);
		var again = Parse(expanded);
		var original = Parse(Story);

		again.Problems.Should().BeEmpty($"{string.Join('\n', again.Problems)}");
		again.Steps.Should().Equal(original.Steps);
		again.Tracks.Count.Should().Be(original.Tracks.Count);
		expanded.Should().Contain("target: \"Ready -> Error\"");
	}

	private static DiagramAnimation Parse(string source) => Mermaid.Default.Parse(source).Animation!;

	// The states whose ring shows just before the time, in seconds: the frame at a step's end shows the step's ring.
	private static List<string> Ringed(AnimationStates states, double seconds) =>
		[.. states.Overlays.Where(o => o.Kind == StateOverlayKind.Ring && ShownAt(o, seconds)).Select(o => o.Owner.Id)];

	private static bool ShownAt(StateOverlay overlay, double seconds)
	{
		var at = TimeSpan.FromSeconds(seconds);
		var shown = overlay.Initial;
		foreach (var (time, on) in overlay.Changes)
		{
			if (time < at)
			{
				shown = on;
			}
		}

		return shown;
	}
}
