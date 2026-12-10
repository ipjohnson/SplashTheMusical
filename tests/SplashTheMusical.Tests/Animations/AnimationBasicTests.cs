using System.Globalization;
using System.Text.Json.Nodes;
using SplashTheMusical.Animations;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The basic syntax of docs/animation.md: each preset on a flowchart and a sequence diagram, the actions of steps, their
/// labels, the mixing with tracks and marks, and the fixtures' expansions.
/// </summary>
public class AnimationBasicTests
{
	private const string Flowchart = """
		flowchart LR
		  A[Start] e1@--> B[Check]
		  A e2@--> C
		  B e3@-->|ok| D[Done]
		  C --> D
		""";

	private const string Sequence = """
		sequenceDiagram
		  participant C as Client
		  C->>S: Hello
		  S-->>C: Hi
		""";

	/// <summary>A flowchart whose edges have no ids, two of them parallel.</summary>
	internal const string Routes = """
		flowchart LR
		  Client --> Balancer --> API
		  API -->|miss| Cache
		  API -->|hit| Cache
		  API --> db[(Orders DB)]
		""";

	private const string Orders = """
		sequenceDiagram
		  participant C as Client
		  participant A as API
		  participant D as DB
		  C->>A: GET /orders
		  A->>D: query
		  D-->>A: rows
		  A-->>C: 200 OK
		""";

	[Test]
	public void BuildShowsAFlowchartBreadthFirstFromItsRoots()
	{
		var animation = Animate("build", Flowchart);

		Steps(animation, "0-1 Start", "1-2 Check", "2-3 Done");
		Tracks(
			animation,
			"A opacity 0s=0, 0.5s=1/ease-out",
			"B opacity 1s=0, 1.5s=1/ease-out",
			"C opacity 1s=0, 1.5s=1/ease-out",
			"e1 opacity 1s=0, 1.5s=1/ease-out",
			"e2 opacity 1s=0, 1.5s=1/ease-out",
			"D opacity 2s=0, 2.5s=1/ease-out",
			"e3 opacity 2s=0, 2.5s=1/ease-out",
			"C-->D opacity 2s=0, 2.5s=1/ease-out");
	}

	[Test]
	public void BuildShowsEachMessageOfASequenceDiagramAndNoParticipant()
	{
		var animation = Animate("build", Sequence);

		Steps(animation, "0-1 Hello", "1-2 Hi");
		Tracks(animation, "msg:1 opacity 0s=0, 0.5s=1/ease-out", "msg:2 opacity 1s=0, 1.5s=1/ease-out");
	}

	[Test]
	public void TraceRunsADotAlongEachEdgeInSourceOrder()
	{
		var animation = Animate("trace", Flowchart);

		Steps(animation, "0-1 Start → Check A>B", "1-2 Start → C A>C", "2-3 ok B>D", "3-4 C → Done C>D");
		Tracks(
			animation,
			"e1 travel 0s+1s dot until 1s",
			"e2 travel 1s+1s dot until 2s",
			"e3 travel 2s+1s dot until 3s",
			"C-->D travel 3s+1s dot until 4s");
	}

	[Test]
	public void TraceRunsADotAlongEachMessage()
	{
		var animation = Animate("trace", Sequence);

		Steps(animation, "0-1 Hello C>S", "1-2 Hi S>C");
		Tracks(animation, "msg:1 travel 0s+1s dot until 1s", "msg:2 travel 1s+1s dot until 2s");
	}

	[Test]
	public void FlowMarchesDashesAlongEveryEdgeInOneStep()
	{
		var flowchart = Animate("flow", Flowchart);
		Steps(flowchart, "0-1 Step 1");
		Tracks(
			flowchart,
			"e1 dash 0s=[9 5]@0, 1s=[9 5]@-42",
			"e2 dash 0s=[9 5]@0, 1s=[9 5]@-42",
			"e3 dash 0s=[9 5]@0, 1s=[9 5]@-42",
			"C-->D dash 0s=[9 5]@0, 1s=[9 5]@-42");

		var sequence = Animate("flow", Sequence);
		Steps(sequence, "0-1 Step 1");
		Tracks(sequence, "msg:1 dash 0s=[9 5]@0, 1s=[9 5]@-42", "msg:2 dash 0s=[9 5]@0, 1s=[9 5]@-42");
	}

	[Test]
	public void PulseHighlightsEachNodeInNaturalOrderUntilTheNextStepBegins()
	{
		var animation = Animate("pulse", Flowchart);

		Steps(animation, "0-1 Start", "1-2 Check", "2-3 Done");
		Tracks(
			animation,
			"A scale 0s=1, 0.25s=1.12/ease-out, 0.5s=1.06/ease-in-out, 1s=1.06, 1.25s=1/ease-in-out",
			"B scale 1s=1, 1.25s=1.12/ease-out, 1.5s=1.06/ease-in-out, 2s=1.06, 2.25s=1/ease-in-out",
			"C scale 1s=1, 1.25s=1.12/ease-out, 1.5s=1.06/ease-in-out, 2s=1.06, 2.25s=1/ease-in-out",
			"D scale 2s=1, 2.25s=1.12/ease-out, 2.5s=1.06/ease-in-out");
	}

	[Test]
	public void PulseHighlightsEachMessageOfASequenceDiagramWithoutADot()
	{
		var animation = Animate("pulse", Sequence);

		Steps(animation, "0-1 Hello", "1-2 Hi");
		Tracks(animation, "msg:1 travel 0s+1s until 1s", "msg:2 travel 1s+1s until 2s");
	}

	[Test]
	public void AutoFlowsAlongTheLongestPathOfAFlowchartFromItsRoot()
	{
		var auto = Animate("auto", Flowchart);

		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		Tracks(auto, "e1 dash 0s=[9 5]@0, 1s=[9 5]@-42", "e3 dash 0s=[9 5]@0, 1s=[9 5]@-42");
		var flow = Animate("preset: flow\npath: [A, B, D]", Flowchart);
		Lines(auto).Should().Equal(Lines(flow));
		auto.Steps.Should().Equal(flow.Steps);
	}

	[Test]
	[Arguments("flowchart LR\n  A --> B\n  A --> C\n  C --> D\n  D --> B", "A-->C, C-->D, D-->B")]
	[Arguments("flowchart LR\n  A --> B\n  B --> C\n  C --> A\n  C --> D", "A-->B, B-->C, C-->D")]
	[Arguments("flowchart LR\n  X --> Y\n  R --> S\n  S --> T", "R-->S, S-->T")]
	[Arguments("flowchart LR\n  A --> B\n  B --> B\n  B --> A", "A-->B")]
	[Arguments("flowchart LR\n  A -->|one| B\n  A -->|two| B", "A-->B")]
	public void AutoTakesTheLongestPathThatVisitsEachNodeOnce(string flowchart, string targets)
	{
		var animation = Animate("auto", flowchart);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		string.Join(", ", animation.Tracks.Select(t => t.Target)).Should().Be(targets);
	}

	[Test]
	public void AutoStartsAtFromOrRunsAlongAPathOrFlowsNothingWithoutEdges()
	{
		Tracks(Animate("preset: auto\nfrom: C", Flowchart), "C-->D dash 0s=[9 5]@0, 1s=[9 5]@-42");
		Tracks(Animate("preset: auto\npath: [A, C, D]", Flowchart), "e2 dash 0s=[9 5]@0, 1s=[9 5]@-42", "C-->D dash 0s=[9 5]@0, 1s=[9 5]@-42");
		Tracks(Animate("preset: auto\nonly: [e1]", Flowchart), "e1 dash 0s=[9 5]@0, 1s=[9 5]@-42");

		var still = Animate("auto", "flowchart LR\n  A\n  B");
		still.Problems.Should().BeEmpty($"{string.Join('\n', still.Problems)}");
		still.Tracks.Should().BeEmpty();
	}

	[Test]
	public void AutoPlaysEachMessageOfASequenceDiagram()
	{
		var auto = Animate("auto", Orders);
		var play = Animate("play", Orders);

		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		Steps(auto, "0-1 GET /orders C>A", "1-2 query A>D", "2-3 rows D>A", "3-4 200 OK A>C");
		Tracks(auto, "msg:1 travel 0s+1s until none", "msg:2 travel 1s+1s until none", "msg:3 travel 2s+1s until none", "msg:4 travel 3s+1s until none");
		auto.Tracks.Select(t => t.Travel!.Link).Distinct().Should().Equal([AnimationLinkChange.Draw]);
		Lines(auto).Should().Equal(Lines(play));
		auto.Steps.Should().Equal(play.Steps);

		var path = Animate("preset: auto\npath: C -> A -> D", Orders);
		Steps(path, "0-1 GET /orders C>A", "1-2 query A>D");
	}

	[Test]
	public void AutoOnATypeWithoutOneIsAProblemThatNamesThePresets()
	{
		var document = Mermaid.Default.Parse("flowchart LR\n  A --> B\n");
		var scope = AnimationScope.Of((SplashTheMusical.Diagrams.Flowchart.FlowchartDocument)document);
		var order = new DiagramOrder(new NoAuto(), document, scope);

		var animation = AnimationReader.Read(MermaidValue.FromString("auto"), default, null, scope, order, ResourceLimits.Default);

		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be("the flowchart has no auto yet, so the preset 'auto' animates nothing: write build, trace, flow, pulse or play");
		animation.Tracks.Should().BeEmpty();

		var eventModel = Mermaid.Default.Parse("---\nanimation: auto\n---\neventmodeling\ntf 01 ui CartUI\ntf 02 cmd AddItem").Animation!;
		eventModel.Problems.Single().Message.Should().Be("the eventmodeling diagram has no natural order yet, so the preset 'auto' animates nothing: remove it, or write tracks");
	}

	private sealed class NoAuto : IAnimationOrder
	{
		public AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Graph(scope, new Dictionary<string, IReadOnlyList<string>>(), from);

		public AnimationAuto? Auto(MermaidDocument document, AnimationScope scope, string? from) => null;
	}

	[Test]
	public void NodesNoEdgeReachesStartAPassAfterTheRoots()
	{
		var animation = Animate("build", "flowchart LR\n  R --> S\n  X --> Y\n  Y --> X\n  subgraph G\n    Y\n  end");

		Steps(animation, "0-1 R", "1-2 S", "2-3 X", "3-4 Y", "4-5 Y → X");
		animation.Tracks.Single(t => t.Target == "G").Begin.Should().Be(Seconds(3));
		animation.Tracks.Single(t => t.Target == "Y-->X").Begin.Should().Be(Seconds(4));
	}

	[Test]
	public void FromStartsTheOrderAtANode()
	{
		var animation = Animate("preset: pulse\nfrom: B", Flowchart);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Check", "1-2 Done", "2-3 Start", "3-4 C");
	}

	[Test]
	public void PathRunsAPresetAlongARoute()
	{
		var trace = Animate("preset: trace\npath: [A, B, D]\nstepDuration: 0.5s", Flowchart);
		Steps(trace, "0-0.5 Start → Check A>B", "0.5-1 ok B>D");
		Tracks(trace, "e1 travel 0s+0.5s dot until 0.5s", "e3 travel 0.5s+0.5s dot until 1s");

		var build = Animate("preset: build\npath: [A, B, D]", Flowchart);
		Steps(build, "0-1 Start", "1-2 Check", "2-3 Done");
		Tracks(
			build,
			"A opacity 0s=0, 0.5s=1/ease-out",
			"B opacity 1s=0, 1.5s=1/ease-out",
			"e1 opacity 1s=0, 1.5s=1/ease-out",
			"D opacity 2s=0, 2.5s=1/ease-out",
			"e3 opacity 2s=0, 2.5s=1/ease-out");

		var sequence = Animate("preset: build\npath: [S, C]", Sequence);
		Steps(sequence, "0-1 Hi");
	}

	[Test]
	public void ARouteTravelsEachHopInOrderAndKeepsTakenHopsLit()
	{
		var animation = Animate("steps:\n  - travel: Client -> Balancer -> API\n    duration: 2s\n  - travel: API -> Cache", Routes);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-2 Client → API Client>API", "2-3 miss API>Cache");
		Tracks(
			animation,
			"Client-->Balancer travel 0s+1s dot until 2s",
			"Balancer-->API travel 1s+1s dot until 2s",
			"API-->Cache travel 2s+1s dot until 3s");
		animation.Tracks[2].Elements.Should().HaveCount(2);
	}

	[Test]
	public void ATextAtTheEndOfARouteLabelsItsStep()
	{
		var animation = Animate("steps:\n  - travel: Client -> Balancer -> API \"GET /orders\"\n  - travel: Client -> Balancer \"no\"\n    label: Mine", Routes);

		Steps(animation, "0-1 GET /orders Client>API", "1-2 Mine Client>Balancer");
	}

	[Test]
	[Arguments("API -> Cache |miss|", "API-->Cache |miss|", "miss")]
	[Arguments("API ->|hit| Cache", "API-->Cache |hit|", "hit")]
	[Arguments("API --> Cache | miss |", "API-->Cache |miss|", "miss")]
	[Arguments("Balancer->API->Cache|hit|", "Balancer-->API", "Balancer → Cache")]
	public void ATextPicksTheLinkWithThatLabel(string route, string target, string label)
	{
		var animation = Animate($"steps:\n  - travel: \"{route}\"", Routes);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks[0].Target.Should().Be(target);
		animation.Tracks[^1].Elements.Should().HaveCount(1);
		animation.Steps[0].Label.Should().Be(label);
	}

	[Test]
	public void ABackwardHopIsTheReplyAlongTheSameLink()
	{
		var animation = Animate("steps:\n  - travel: Orders DB -> API -> Balancer -> Client\n    duration: 1.5s\n  - flow: Balancer -> Client", Routes);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1.5 Orders DB → Client db>Client", "1.5-2.5 Step 2");
		Tracks(
			animation,
			"db-->API travel 0s+0.5s dot until 1.5s reverse",
			"API-->Balancer travel 0.5s+0.5s dot until 1.5s reverse",
			"Balancer-->Client travel 1s+0.5s dot until 1.5s reverse",
			"Balancer-->Client dash 1.5s=[9 5]@0, 2.5s=[9 5]@42");
		animation.Tracks.Take(3).All(t => t.Reversed.SequenceEqual(t.Elements)).Should().BeTrue();
		animation.Tracks[3].Reversed.Should().BeEmpty();
	}

	[Test]
	public void AHopWithLinksBothWaysTakesTheForwardOne()
	{
		var animation = Animate("steps:\n  - travel: S -> C\n  - travel: C -> S", Sequence);

		Tracks(animation, "msg:2 travel 0s+1s dot until 1s", "msg:1 travel 1s+1s dot until 2s");
		Steps(animation, "0-1 Hi S>C", "1-2 Hello C>S");

		var reply = Animate("steps:\n  - travel: S -> C", "sequenceDiagram\n  C->>S: Hello");
		Tracks(reply, "S-->C travel 0s+1s dot until 1s reverse");
		Steps(reply, "0-1 Hello S>C");
	}

	[Test]
	public void APlainNameIsAnIdElseTheOneElementWithThatLabel()
	{
		var animation = Animate("steps:\n  - show: [Orders DB, miss, API]\n  - highlight: Hi", Routes + "\n  Hi");

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Select(t => t.Target).Should().Equal(new[] { "db", "API-->Cache |miss|", "API", "Hi" }, $"{string.Join(", ", animation.Tracks.Select(t => t.Target))}");
		animation.Tracks[1].Elements.Single().Kind.Should().Be(AnimationElementKind.Edge);

		var sequence = Animate("steps:\n  - highlight: Client\n  - travel: Hi", Sequence);
		sequence.Tracks.Select(t => t.Target).Should().Equal(new[] { "C", "msg:2" });
	}

	[Test]
	public void ARouteNamesTheMessagesOfASequenceDiagram()
	{
		var animation = Animate("steps:\n  - travel: Client -> API -> DB\n  - travel: DB -> API |rows| -> Client", Orders);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Tracks(
			animation,
			"msg:1 travel 0s+0.5s dot until 1s",
			"msg:2 travel 0.5s+0.5s dot until 1s",
			"msg:3 travel 1s+0.5s dot until 2s",
			"msg:4 travel 1.5s+0.5s dot until 2s");
		Steps(animation, "0-1 GET /orders C>D", "1-2 rows D>C");
	}

	[Test]
	public void APathTakesARouteLabelsAndReplies()
	{
		var trace = Animate("preset: trace\npath: Client -> Balancer -> API -> Cache |hit|", Routes);
		trace.Problems.Should().BeEmpty($"{string.Join('\n', trace.Problems)}");
		Tracks(
			trace,
			"Client-->Balancer travel 0s+1s dot until 1s",
			"Balancer-->API travel 1s+1s dot until 2s",
			"API-->Cache |hit| travel 2s+1s dot until 3s");

		var back = Animate("preset: pulse\npath: [Orders DB, API]", Routes);
		back.Problems.Should().BeEmpty($"{string.Join('\n', back.Problems)}");
		Steps(back, "0-1 Orders DB", "1-2 API");

		var reply = Animate("preset: trace\npath: [Orders DB, API]", Routes);
		Tracks(reply, "db-->API travel 0s+1s dot until 1s reverse");
	}

	[Test]
	public void ATrackTargetTakesARoute()
	{
		var animation = Animate(
			"tracks:\n  - target: Orders DB -> API -> Balancer\n    travel: { begin: 0s, dur: 1s, dot: true }\n  - target: Client -> Balancer -> Client\n    opacity: [{ at: 0s, value: 0 }]",
			Routes);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks[0].Elements.Should().HaveCount(2);
		animation.Tracks[0].Reversed.Should().Equal(animation.Tracks[0].Elements);
		animation.Tracks[1].Elements.Should().HaveCount(1);
		animation.Tracks[1].Reversed.Should().BeEmpty();
	}

	[Test]
	public void AMarkEndIsAnIdOrALabel()
	{
		var animation = Animate("tracks:\n  - target: API\n    opacity: [{ at: 1s, value: 1 }]\nmarks:\n  - { at: 1s, label: Read, from: Orders DB, to: API }", Routes);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Read db>API");
	}

	[Test]
	public void OnlyLimitsAPresetToItsTargets()
	{
		var animation = Animate("preset: trace\nonly: [e3, C-->D]", Flowchart);

		Steps(animation, "0-1 ok B>D", "1-2 C → Done C>D");
	}

	[Test]
	public void LoopAndHoldPassThroughAPreset()
	{
		var animation = Animate("preset: build\nloop: true\nhold: 3s\nstepDuration: 0.5s", Sequence);

		animation.Loop.Should().BeTrue();
		animation.Hold.Should().Be(Seconds(3));
		animation.Duration.Should().Be(Seconds(1));
		Steps(animation, "0-0.5 Hello", "0.5-1 Hi");
	}

	[Test]
	public void ABlockLoopsUnlessItSaysLoopFalse()
	{
		Animate("trace", Flowchart).Loop.Should().BeTrue();
		Animate("preset: trace\nloop: false", Flowchart).Loop.Should().BeFalse();
		Mermaid.Default.ExpandAnimation(Source("preset: trace\nloop: false", Flowchart)).Should().Contain("  loop: false\n");
		Mermaid.Default.ExpandAnimation(Source("trace", Flowchart)).Should().NotContain("loop:");
	}

	[Test]
	public void LeadingStepsThatOnlyShowWithoutALabelAreTheIntro()
	{
		var animation = Animate("steps:\n  - show: [A]\n  - show: [B, e1]\n    duration: 0.5s\n  - travel: e1\n  - show: [C]", Flowchart);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Intro.Should().Be(Seconds(1.5));
		Mermaid.Default.ExpandAnimation(Source("steps:\n  - show: [A]\n  - travel: e1", Flowchart)).Should().Contain("  intro: 1s\n");
	}

	[Test]
	[Arguments("steps:\n  - show: [A]\n    label: Start\n  - travel: e1")]
	[Arguments("steps:\n  - show: [A]\n    travel: e1\n  - travel: e2")]
	[Arguments("steps:\n  - travel: e1\n  - show: [B]\n  - travel: e3")]
	[Arguments("build")]
	[Arguments("trace")]
	[Arguments("intro: 0s\nsteps:\n  - show: [A]\n  - travel: e1")]
	public void ABlockWithoutLeadingShowStepsOrWithOnlyThemHasNoIntro(string block)
	{
		var animation = Animate(block, Flowchart);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Intro.Should().Be(TimeSpan.Zero, $"{animation.Intro}");
	}

	[Test]
	public void AnIntroEndsAStepBeforeTheLast()
	{
		var marked = Animate("intro: 1s\ntracks:\n  - target: A\n    opacity: [{ at: 0s, value: 0 }, { at: 2s, value: 1 }]\nmarks:\n  - { at: 1s }\n  - { at: 2s }", Flowchart);
		marked.Problems.Should().BeEmpty();
		marked.Intro.Should().Be(Seconds(1));

		var own = Animate("steps:\n  - show: [A]\n  - travel: e1\nmarks:\n  - { at: 0.5s }\n  - { at: 2s }", Flowchart);
		own.Intro.Should().Be(TimeSpan.Zero, "the block's own marks replace the steps the intro ended");

		foreach (var intro in new[] { "1.5s", "2s" })
		{
			var animation = Animate($"intro: {intro}\npreset: trace\npath: [A, B, D]", Flowchart);
			var problem = animation.Problems.Single();
			animation.Intro.Should().Be(TimeSpan.Zero);
			problem.Code.Should().Be(AnimationProblemCode.InvalidValue, $"{problem}");
			problem.Path.Should().Be("intro", $"{problem}");
			problem.Message.Should().Contain("write one of 1s, or 0s for no intro", problem.Message);
		}
	}

	[Test]
	public void EachActionOfAStepExpandsAsTheDesignSays()
	{
		var animation = Animate(
			"""
			stepDuration: 2s
			steps:
			  - show: [A, e1]
			  - highlight: [B, e1]
			    travel: e2
			    duration: 1s
			  - hide: A
			    flow: e3
			  - highlight: B
			""",
			Flowchart);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-2 Start", "2-3 Check A>C", "3-5 Step 3", "5-7 Check");
		Tracks(
			animation,
			"A opacity 0s=0, 1s=1/ease-out, 3s=1, 4s=0/ease-out",
			"e1 opacity 0s=0, 1s=1/ease-out",
			"B scale 2s=1, 2.25s=1.12/ease-out, 2.5s=1.06/ease-in-out, 3s=1.06, 3.5s=1/ease-in-out, 5s=1, 5.5s=1.12/ease-out, 6s=1.06/ease-in-out",
			"e1 travel 2s+1s until 3s",
			"e2 travel 2s+1s dot until 3s",
			"e3 dash 3s=[9 5]@0, 7s=[9 5]@-182");
	}

	[Test]
	public void AHighlightInConsecutiveStepsStaysRaisedBetweenThem()
	{
		var animation = Animate("steps:\n  - highlight: A\n  - highlight: A\n  - show: B", Flowchart);

		Tracks(
			animation,
			"A scale 0s=1, 0.25s=1.12/ease-out, 0.5s=1.06/ease-in-out, 1s=1.06, 1.25s=1.12/ease-out, 1.5s=1.06/ease-in-out, 2s=1.06, 2.25s=1/ease-in-out",
			"B opacity 2s=0, 2.5s=1/ease-out");
	}

	[Test]
	public void ATravelAndAHighlightOfOneEdgeInOneStepAreOneTrack()
	{
		var animation = Animate("steps:\n  - highlight: e1\n    travel: e1", Flowchart);

		Tracks(animation, "e1 travel 0s+1s dot until 1s");
		Steps(animation, "0-1 Start → Check A>B");
	}

	[Test]
	public void ShowingAVisibleTargetOrHidingAHiddenOneAddsNoKeyframes()
	{
		var animation = Animate("steps:\n  - show: A\n  - show: A\n  - hide: A\n  - hide: A\n  - show: A", Flowchart);

		Tracks(animation, "A opacity 0s=0, 0.5s=1/ease-out, 2s=1, 2.5s=0/ease-out, 4s=0, 4.5s=1/ease-out");
	}

	[Test]
	[Arguments("travel: e2", "Start → C")]
	[Arguments("travel: e3", "ok")]
	[Arguments("show: [D, A]", "Done")]
	[Arguments("highlight: class:hot", "Check")]
	[Arguments("hide: A", "Step 1")]
	[Arguments("flow: e1", "Step 1")]
	[Arguments("show: A\n    label: Ready", "Ready")]
	public void AStepWithoutALabelTakesTheDefaultLabelOfItsFirstAction(string step, string label)
	{
		var animation = Animate("steps:\n  - " + step, Flowchart + "\n  class B hot");

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Single().Label.Should().Be(label);
	}

	[Test]
	public void ATravelOnAMessageIsLabelledWithItsText()
	{
		var animation = Animate("steps:\n  - travel: msg:2\n  - travel: C-->S", Sequence);

		Steps(animation, "0-1 Hi S>C", "1-2 Hello C>S");
	}

	[Test]
	public void TheRequestFlowFixtureExpandsToItsStepsAndTracks()
	{
		var animation = Mermaid.Default.Parse(Fixture("request-flow.mmd")).Animation!;

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		FixtureSteps(animation, "request-flow");
		FixtureTracks(animation, "request-flow");
		animation.Duration.Should().Be(Seconds(6));
		animation.Hold.Should().Be(Seconds(0.8));
		animation.Loop.Should().BeTrue();
		animation.Intro.Should().Be(Seconds(0.8));
	}

	[Test]
	public void TheRequestSequenceFixtureExpandsToItsStepsAndTracks()
	{
		var animation = Mermaid.Default.Parse(Fixture("request-sequence.mmd")).Animation!;

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		FixtureSteps(animation, "request-sequence");
		FixtureTracks(animation, "request-sequence");
		animation.Duration.Should().Be(Seconds(6));
		animation.Hold.Should().Be(Seconds(1));
		animation.Loop.Should().BeTrue();
		animation.Intro.Should().Be(TimeSpan.Zero);
	}

	[Test]
	public void ATrackReplacesWhatThePresetGaveOnItsTargetAndProperty()
	{
		var animation = Animate(
			"preset: trace\ntracks:\n  - target: edges\n    travel: { begin: 0s, dur: 4s, highlight: true }\n  - target: e1\n    stroke: [{ at: 0s, value: red }]",
			Flowchart);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Tracks(animation, "edges travel 0s+4s until 4s", "e1 stroke 0s=#ff0000");
		Steps(animation, "0-1 Start → Check A>B", "1-2 Start → C A>C", "2-3 ok B>D", "3-4 C → Done C>D");
	}

	[Test]
	public void ATrackOnAnotherPropertyOrTargetFollowsThePresetsTracks()
	{
		var flowchart = Animate("preset: trace\ntracks:\n  - target: e2\n    stroke: [{ at: e1.end, value: red }]", Flowchart);
		flowchart.Problems.Should().BeEmpty($"{string.Join('\n', flowchart.Problems)}");
		flowchart.Tracks.Should().HaveCount(5);
		flowchart.Tracks[^1].Target.Should().Be("e2");
		flowchart.Tracks[^1].Begin.Should().Be(Seconds(1));
	}

	[Test]
	public void MarksReplaceTheStepsOfTheBasicForm()
	{
		var animation = Animate("preset: trace\nmarks:\n  - { at: 2s, label: Half }\n  - { at: 4s, label: Done, from: C, to: D }", Flowchart);

		Steps(animation, "0-2 Half", "2-4 Done C>D");
		animation.Tracks.Should().HaveCount(4);
	}

	[Test]
	public void ProblemsOfStepsDropOnlyTheirPart()
	{
		var animation = Animate(
			"""
			steps:
			  - show: [A, Bx]
			    travel: A
			  - flow: e9
			    hide: e2
			  - label: nothing
			  - 3
			  - show: B
			    lable: oops
			""",
			Flowchart);

		var problems = animation.Problems.Select(p => (p.Code, p.Path, p.Suggestion)).ToList();
		problems.Should().Equal(new (AnimationProblemCode, string?, string?)[]
		{
			(AnimationProblemCode.UnknownTarget, "steps[0].show[1]", "B"),
			(AnimationProblemCode.PropertyNotApplicable, "steps[0].travel", null),
			(AnimationProblemCode.UnknownTarget, "steps[1].flow", null),
			(AnimationProblemCode.InvalidValue, "steps[2]", null),
			(AnimationProblemCode.InvalidValue, "steps[3]", null),
			(AnimationProblemCode.InvalidValue, "steps[4].lable", "label"),
		}, $"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Start", "1-2 Step 2", "2-3 Check");
		Tracks(animation, "A opacity 0s=0, 0.5s=1/ease-out", "e2 opacity 1s=1, 1.5s=0/ease-out", "B opacity 2s=0, 2.5s=1/ease-out");
	}

	[Test]
	public void ProblemsOfPresetOptionsAreReported()
	{
		(Animate("preset: build\nsteps:\n  - show: A", Flowchart).Problems.Single() is { Code: AnimationProblemCode.InvalidValue, Path: "steps" }).Should().BeTrue();
		(Animate("preset: biuld", Flowchart).Problems.Single() is { Code: AnimationProblemCode.InvalidValue, Suggestion: "build" }).Should().BeTrue();
		(Animate("preset: trace\nfrom: A", Flowchart).Problems.Single() is { Code: AnimationProblemCode.OptionNotApplicable, Path: "from" }).Should().BeTrue();
		(Animate("preset: build\nfrom: Bx", Flowchart).Problems.Single() is { Code: AnimationProblemCode.UnknownTarget, Suggestion: "B" }).Should().BeTrue();
		(Animate("preset: build\npath: [A]", Flowchart).Problems.Single() is { Code: AnimationProblemCode.InvalidValue, Path: "path" }).Should().BeTrue();
		(Animate("preset: build\npath: [A, Dx]", Flowchart).Problems.Single() is { Code: AnimationProblemCode.UnknownTarget, Path: "path[1]", Suggestion: "D" }).Should().BeTrue();
		(Animate("preset: build\nonly: [nope]", Flowchart).Problems.Single() is { Code: AnimationProblemCode.UnknownTarget, Path: "only[0]" }).Should().BeTrue();

		var gap = Animate("preset: trace\npath: [A, D, B]", Flowchart);
		(gap.Problems.Single() is { Path: "path[1]", Code: AnimationProblemCode.UnknownTarget }).Should().BeTrue($"{string.Join('\n', gap.Problems)}");
		gap.Problems[0].Message.Should().Be("A has no edge to D. A has edges to B and C");
		Tracks(gap, "D-->B travel 0s+1s dot until 1s reverse");
		gap.Tracks[0].Reversed.Single().Id.Should().Be("e3");

		var eventModel = Mermaid.Default.Parse("---\nanimation: pulse\n---\neventmodeling\ntf 01 ui CartUI\ntf 02 cmd AddItem").Animation!;
		(eventModel.Problems.Single() is { Code: AnimationProblemCode.OptionNotApplicable, Severity: DiagnosticSeverity.Warning }).Should().BeTrue();
	}

	[Test]
	public void AnExpansionPastTheTrackLimitMakesTheDiagramStill()
	{
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 3 } });
		var animation = Animate("build", Flowchart, mermaid);

		(animation.Problems.Single() is { Code: AnimationProblemCode.LimitExceeded, Path: null }).Should().BeTrue();
		animation.Tracks.Should().BeEmpty();
		animation.Steps.Should().HaveCount(1);
	}

	[Test]
	public void TheExpansionParsesToTheSameAnimation()
	{
		foreach (var (block, body) in new[]
		{
			("auto", Flowchart),
			("auto", Orders),
			("preset: auto\nfrom: C", Flowchart),
			("build", Flowchart),
			("trace", Flowchart),
			("flow", Sequence),
			("pulse", Flowchart),
			("pulse", Sequence),
			("preset: trace\nloop: true\nstepDuration: 0.3s\ntracks:\n  - target: e2\n    stroke: [{ at: e1.end, value: red }]", Flowchart),
			("steps:\n  - show: [A, e1]\n    label: \"Step: one, two\"\n  - highlight: [B, e1]\n    travel: e2\n    duration: 1.5s\n  - hide: A\n    flow: e3", Flowchart),
			("loop: false\nsteps:\n  - show: [A]\n  - show: [B]\n    duration: 0.5s\n  - travel: e1", Flowchart),
			("intro: 0s\nsteps:\n  - show: [A]\n  - travel: e1", Flowchart),
			("intro: 1s\npreset: trace", Flowchart),
			("steps:\n  - travel: Client -> Balancer -> API \"GET /orders\"\n  - travel: API -> Cache |miss|\n    show: [Orders DB, hit]\n  - travel: Orders DB -> API -> Balancer\n    flow: API -> Balancer\n  - highlight: Balancer -> Client", Routes),
			("preset: trace\npath: Orders DB -> API -> Cache |hit|", Routes),
			("steps:\n  - travel: Client -> API -> DB\n  - travel: DB -> API |rows| -> Client\n  - highlight: query", Orders),
		})
		{
			var source = Source(block, body);
			var expanded = Mermaid.Default.ExpandAnimation(source);
			var before = Mermaid.Default.Parse(source).Animation!;
			var after = Mermaid.Default.Parse(expanded).Animation!;

			after.Problems.Should().BeEmpty($"{expanded}\n{string.Join('\n', after.Problems)}");
			before.Steps.Should().Equal(after.Steps, $"{expanded}");
			Lines(before).Should().Equal(Lines(after), $"{expanded}");
			before.Duration.Should().Be(after.Duration, $"{expanded}");
			before.Hold.Should().Be(after.Hold, $"{expanded}");
			before.Loop.Should().Be(after.Loop, $"{expanded}");
			before.Intro.Should().Be(after.Intro, $"{expanded}");
			Mermaid.Default.ExpandAnimation(source).Should().Be(expanded);
			Mermaid.Default.ExpandAnimation(expanded).Should().Be(expanded, $"{expanded}");
		}
	}

	[Test]
	public void TheExpansionWritesTheResolvedTargets()
	{
		var expanded = Mermaid.Default.ExpandAnimation(Source("steps:\n  - travel: Orders DB -> API -> Cache |miss|\n  - show: [Orders DB, hit]", Routes));
		var targets = expanded.Split('\n').Where(l => l.TrimStart().StartsWith("- target:", StringComparison.Ordinal)).Select(l => l.Trim()).ToList();

		targets.Should().Equal(new[] { "- target: \"db-->API\"", "- target: \"API-->Cache |miss|\"", "- target: db", "- target: \"API-->Cache |hit|\"" }, $"{expanded}");
	}

	[Test]
	public void TheExpansionReplacesOnlyTheAnimationEntry()
	{
		const string Source = "---\ntitle: Login\nanimation:\n  preset: trace\n  stepDuration: 2s\n\n# kept\nconfig:\n  layout: dagre\n---\nsequenceDiagram\n  C->>S: Hello\n";

		var expanded = Mermaid.Default.ExpandAnimation(Source);

		expanded.Should().Be("---\ntitle: Login\nanimation:\n  hold: 2s\n  tracks:\n    - target: \"msg:1\"\n      travel: { begin: 0s, dur: 2s, ease: linear, dot: true, highlight: true }\n  marks:\n    - { at: 2s, label: Hello, from: C, to: S }\n\n# kept\nconfig:\n  layout: dagre\n---\nsequenceDiagram\n  C->>S: Hello\n", $"{expanded}");
	}

	[Test]
	public void AFlowFrontMatterIsWrittenAgainWithTheExpansion()
	{
		var expanded = Mermaid.Default.ExpandAnimation("---\n{ title: Hi, animation: trace }\n---\nsequenceDiagram\n  C->>S: Hello\n");

		expanded.Should().StartWith("---\ntitle: Hi\nanimation:\n  tracks:\n    - target: \"msg:1\"\n", $"{expanded}");
		Mermaid.Default.Parse(expanded).Animation!.Steps.Single().Label.Should().Be("Hello");
	}

	[Test]
	public void ASourceWithoutABasicFormIsNotChanged()
	{
		const string Tracks = "---\nanimation:\n  tracks:\n    - target: A\n      opacity: [{ at: 0s, value: 0 }]\n---\nflowchart LR\n  A --> B\n";
		Mermaid.Default.ExpandAnimation(Tracks).Should().Be(Tracks);
		Mermaid.Default.ExpandAnimation("flowchart LR\n  A --> B\n").Should().Be("flowchart LR\n  A --> B\n");
		const string EventModel = "---\nanimation: build\n---\neventmodeling\ntf 01 ui CartUI\ntf 02 cmd AddItem\n";
		Mermaid.Default.ExpandAnimation(EventModel).Should().Be(EventModel);
		Throws<MermaidParseException>(() => Mermaid.Default.ExpandAnimation("flowchart LR\n  A -->"));
	}

	[Test]
	public void APresetDoesNotDependOnTheLayout()
	{
		var dagre = Animate("build", "%%{init: {\"layout\": \"dagre\"}}%%\n" + Flowchart);
		var elk = Animate("build", "%%{init: {\"layout\": \"elk\"}}%%\n" + Flowchart);

		Lines(dagre).Should().Equal(Lines(elk));
		dagre.Steps.Should().Equal(elk.Steps);
	}

	[Test]
	public void StateActionsHoldFromTheirStepAndCountsAndFillsRollToTheMiddle()
	{
		var animation = Animate(
			"""
			steps:
			  - count: { at: Check, from: 38, to: 1200, unit: ms, as: warn }
			    fill: { at: Done, value: 6/8 }
			  - mark: { Check: fail, e1: fail }
			    badge: { at: Check, text: timeout, as: fail }
			    count: { at: Check, to: 5000 }
			  - clear: [Check]
			    mark: { Check: ok }
			    fill: { at: Done, value: 2 }
			""",
			Flowchart);

		Steps(animation, "0-1 Check", "1-2 Check", "2-3 Step 3");
		Tracks(
			animation,
			"B Count 0s=38ms:warn, 0.5s=1200ms:warn/ease-out, 1s=1200ms, 1.5s=5000ms/ease-out, 2s=none",
			"D Meter 0s=0/8, 0.5s=6/8/ease-out, 2s=6/8, 2.5s=2/8/ease-out",
			"B role 0s=none, 1s=fail, 2s=ok",
			"e1 role 0s=none, 1s=fail",
			"B Badge 0s=none, 1s=timeout:fail, 2s=none");
		animation.Problems.Should().BeEmpty();
	}

	[Test]
	public void AFillOfSlotsAloneKeepsTheMetersSlotsOrTakesEight()
	{
		var animation = Animate("steps:\n  - fill: { at: Done, value: 3 }\n  - fill: { at: Done, value: 2/4 }\n  - fill: { at: Done, value: 9 }", Flowchart);

		Tracks(animation, "D Meter 0s=0/8, 0.5s=3/8/ease-out, 1s=0/4, 1.5s=2/4/ease-out, 2s=2/4, 2.5s=4/4/ease-out");
	}

	[Test]
	public void StateActionsExpandToTracksThatReadBackTheSame()
	{
		var source = Source("steps:\n  - mark: { Start -> Check: ok }\n    badge: [{ at: Start, text: hi }, { at: C, text: \"#2\", as: info }]\n  - count: { at: S, to: 2.5, unit: \"%\" }", Flowchart.Replace("C --> D", "C --> D\n  S", StringComparison.Ordinal));
		var expanded = Mermaid.Default.ExpandAnimation(source);
		var parsed = Mermaid.Default.Parse(source).Animation!;
		var reread = Mermaid.Default.Parse(expanded).Animation!;

		parsed.Problems.Should().BeEmpty($"{string.Join('\n', parsed.Problems.Concat(reread.Problems))}");
		reread.Problems.Should().BeEmpty($"{string.Join('\n', parsed.Problems.Concat(reread.Problems))}");
		Lines(reread).Should().Equal(Lines(parsed), $"{expanded}");
		Mermaid.Default.ExpandAnimation(expanded).Should().Be(expanded);
	}

	[Test]
	[Arguments("mark: { A: bad }", "'bad' is not a role of mark: write ok, fail, warn or info")]
	[Arguments("mark: { one: ok }", "mark does not apply to subgraph 'one'")]
	[Arguments("badge: { at: e1, text: x }", "badge does not apply to edge 'e1'")]
	[Arguments("badge: { at: A }", "the badge has no text")]
	[Arguments("count: { at: A, from: 1 }", "the count has no to")]
	[Arguments("fill: { at: A, value: 9/8 }", "'9/8' is not a fill")]
	[Arguments("fill: { value: 1/8 }", "the fill has no at")]
	[Arguments("count: { at: A, to: 1, size: 2 }", "'size' is not a key of count")]
	public void AStateActionWithAMistakeIsAProblemAndLeftOut(string action, string message)
	{
		var animation = Animate($"steps:\n  - {action}\n  - show: [A]", "flowchart LR\n  subgraph one\n    A e1@--> B\n  end");

		animation.Problems.Any(p => p.Message.Contains(message, StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Count.Should().BeGreaterThanOrEqualTo(1);
	}

	[Test]
	public void HangFailAndRecoverExpandToAWaitAFailureWithItsCutsAndAPulse()
	{
		var animation = Animate("steps:\n  - hang: Check\n  - fail: Check\n  - recover: Check", Flowchart);

		Steps(animation, "0-1 Check", "1-2 Check", "2-3 Check");
		Tracks(
			animation,
			"B role 0s=warn, 1s=fail, 2s=none",
			"B Count 0s=0ms:warn, 0.75s=750ms:warn, 1s=none",
			"B Badge 0s=none, 1s=timeout:fail, 2s=none",
			"e1 opacity 1s=1, 1.5s=0.35/ease-out, 2s=0.35, 2.5s=1/ease-out",
			"e1 Cut 0s=none, 1s=on, 2s=none",
			"B scale 2s=1, 2.25s=1.12/ease-out, 2.5s=1/ease-in-out");
		animation.Problems.Should().BeEmpty();
	}

	[Test]
	public void AFailGivesItsReasonAndCutsWhatLeavesANodeNothingEnters()
	{
		var animation = Animate("steps:\n  - fail: { Start: no power, Done: }", Flowchart);

		Tracks(
			animation,
			"A role 0s=fail",
			"A Badge 0s=no power:fail",
			"e1 opacity 0s=1, 0.5s=0.35/ease-out",
			"e1 Cut 0s=on",
			"e2 opacity 0s=1, 0.5s=0.35/ease-out",
			"e2 Cut 0s=on",
			"D role 0s=fail",
			"e3 opacity 0s=1, 0.5s=0.35/ease-out",
			"e3 Cut 0s=on",
			"C-->D opacity 0s=1, 0.5s=0.35/ease-out",
			"C-->D Cut 0s=on");
	}

	[Test]
	public void ACascadeFailsItsCauseThenEachHopAndNodeAsItArrives()
	{
		var animation = Animate("steps:\n  - cascade: { route: Done -> Check -> Start, reason: disk full }\n  - recover: [Done, Check, Start]", Flowchart);

		Steps(animation, "0-1 Done → Start", "1-2 Done");
		Tracks(
			animation,
			"D role 0s=fail, 1s=none",
			"D Badge 0s=disk full:fail, 1s=none",
			"D-->B travel 0s+0.3333333s dot until 0.3333333s reverse",
			"e3 role 0.3333333s=fail, 1s=none",
			"B role 0.3333333s=fail, 1s=none",
			"B-->A travel 0.3333333s+0.3333333s dot until 0.6666666s reverse",
			"e1 role 0.6666666s=fail, 1s=none",
			"A role 0.6666666s=fail, 1s=none",
			"D scale 1s=1, 1.25s=1.12/ease-out, 1.5s=1/ease-in-out",
			"B scale 1s=1, 1.25s=1.12/ease-out, 1.5s=1/ease-in-out",
			"A scale 1s=1, 1.25s=1.12/ease-out, 1.5s=1/ease-in-out");
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
	}

	[Test]
	public void ARetryNumbersItsAttemptsLosesEachButTheLastAndDoublesItsWaitWithBackoff()
	{
		var animation = Animate("steps:\n  - mark: { e1: info }\n  - retry: { route: Start -> Check, times: 3, backoff: true, succeeds: true }", Flowchart);

		Steps(animation, "0-1 Start → Check", "1-2 Start → Check");
		Tracks(
			animation,
			"e1 role 0s=info, 1.1428571s=fail, 1.2857142s=none, 1.4285714s=fail, 1.7142857s=none, 1.8571428s=ok, 2s=info",
			"A Badge 0s=none, 1s=1/3:warn, 1.2857142s=2/3:warn, 1.7142857s=3/3:warn, 1.8571428s=3/3:ok, 2s=none",
			"e1 travel 1s+0.1428571s dot until 1.1428571s",
			"e1 travel 1.2857142s+0.1428572s dot until 1.4285714s",
			"e1 travel 1.7142857s+0.1428571s dot until 1.8571428s");
		var lost = Animate("steps:\n  - retry: Start -> Check", Flowchart);
		Lines(lost)[0].Should().Be("A Badge 0s=1/3:warn, 0.3333333s=2/3:warn, 0.6666666s=3/3:warn, 0.8333333s=3/3:fail, 1s=none");
		Lines(lost)[1].Should().Be("e1 role 0.1666666s=fail, 0.3333333s=none, 0.5s=fail, 0.6666666s=none, 0.8333333s=fail, 1s=none");
	}

	[Test]
	public void ScaleGhostCutAndRestoreHoldUntilTheyAreUndone()
	{
		var animation = Animate("steps:\n  - scale: { Check: 3 }\n    ghost: [C]\n    cut: Start -> Check\n  - scale: { Check: 1 }\n    ghost: { C: clear }\n    restore: e1", Flowchart);

		Steps(animation, "0-1 Check", "1-2 Check");
		Tracks(
			animation,
			"B Replicas 0s=1, 0.5s=3/ease-out, 1s=3, 1.5s=1/ease-out",
			"C opacity 0s=1, 0.5s=0.4/ease-out, 1s=0.4, 1.5s=1/ease-out",
			"C Ghost 0s=on, 1s=none",
			"e1 opacity 0s=1, 0.5s=0.35/ease-out, 1s=0.35, 1.5s=1/ease-out",
			"e1 Cut 0s=on, 1s=none");
	}

	[Test]
	public void FailureActionsExpandToTracksThatReadBackTheSame()
	{
		var source = Source(
			"steps:\n  - hang: Check\n  - fail: { Check: timeout }\n  - cascade: Done -> Check\n  - retry: { route: Start -> C, times: 2, backoff: true }\n  - scale: { C: 2 }\n    ghost: [D, e3]\n    cut: e2\n  - recover: [Check, Done]\n    restore: e2\n    ghost: { D: clear }",
			Flowchart);
		var expanded = Mermaid.Default.ExpandAnimation(source);
		var parsed = Mermaid.Default.Parse(source).Animation!;
		var reread = Mermaid.Default.Parse(expanded).Animation!;

		parsed.Problems.Should().BeEmpty($"{string.Join('\n', parsed.Problems.Concat(reread.Problems))}");
		reread.Problems.Should().BeEmpty($"{string.Join('\n', parsed.Problems.Concat(reread.Problems))}");
		Lines(reread).Should().Equal(Lines(parsed), $"{expanded}");
		Mermaid.Default.ExpandAnimation(expanded).Should().Be(expanded);
	}

	[Test]
	[Arguments("hang: e1", "hang does not apply to edge 'e1'")]
	[Arguments("fail: { A: [x] }", "is not a reason")]
	[Arguments("cut: A", "cut does not apply to node 'A'")]
	[Arguments("restore: one", "restore does not apply to subgraph 'one'")]
	[Arguments("scale: [A]", "write scale: and a map of nodes to replicas")]
	[Arguments("scale: { A: 0 }", "'0' is not a number of replicas")]
	[Arguments("scale: { e1: 2 }", "scale does not apply to edge 'e1'")]
	[Arguments("ghost: { A: maybe }", "'maybe' is not a value of ghost")]
	[Arguments("cascade: A", "'A' is not a route")]
	[Arguments("cascade: { route: A -> B, why: x }", "'why' is not a key of cascade")]
	[Arguments("retry: { route: A -> B, times: 11 }", "'11' is not a number of attempts")]
	[Arguments("retry: { times: 2 }", "the retry has no route")]
	[Arguments("retry: { route: A -> B, backoff: 2 }", "'2' is not true or false")]
	[Arguments("recover: B -> A", "recover does not apply to edge 'e1'")]
	public void AFailureActionWithAMistakeIsAProblemAndLeftOut(string action, string message)
	{
		var animation = Animate($"steps:\n  - {action}\n  - show: [A]", "flowchart LR\n  subgraph one\n    A e1@--> B\n  end");

		animation.Problems.Any(p => p.Message.Contains(message, StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Count.Should().BeGreaterThanOrEqualTo(1);
	}

	internal static string Fixture(string name) =>
		File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Animation", name));

	/// <summary>The steps as the manifest writes them, equal as JSON values to the fixture's <c>steps.json</c>.</summary>
	private static void FixtureSteps(DiagramAnimation animation, string name)
	{
		var expected = JsonNode.Parse(Fixture(name + ".steps.json"));
		var actual = new JsonArray([.. animation.Steps.Select(s => (JsonNode)new JsonObject
		{
			["begin"] = s.Begin.TotalSeconds,
			["end"] = s.End.TotalSeconds,
			["label"] = s.Label,
			["from"] = s.From,
			["to"] = s.To,
		})]);
		JsonNode.DeepEquals(expected, actual).Should().BeTrue($"{actual.ToJsonString()}");
	}

	/// <summary>
	/// The tracks as the manifest writes them, equal as JSON values to the fixture's tracks without the dot's fill, which
	/// the render gives the path's stroke colour.
	/// </summary>
	private static void FixtureTracks(DiagramAnimation animation, string name)
	{
		var expected = JsonNode.Parse(Fixture(name + ".manifest.json"))!["tracks"]!.AsArray();
		foreach (var track in expected)
		{
			track!["dot"]?.AsObject().Remove("fill");
		}

		var actual = new JsonArray([.. animation.Tracks.Select(ManifestTrack)]);
		JsonNode.DeepEquals(expected, actual).Should().BeTrue($"{actual.ToJsonString()}");
	}

	private static JsonNode ManifestTrack(AnimationTrack track)
	{
		var json = new JsonObject
		{
			["layer"] = track.Elements.Single().Id,
			["property"] = track.Property == AnimationProperty.Travel ? "travel" : "opacity",
		};
		if (track.Travel is { } travel)
		{
			json["begin"] = travel.Begin.TotalSeconds;
			json["dur"] = travel.Duration.TotalSeconds;
			json["ease"] = Ease(travel.Ease);
			json["dot"] = new JsonObject { ["r"] = travel.Dot!.Radius };
			json["highlight"] = new JsonObject
			{
				["width"] = travel.Highlight!.Width,
				["opacity"] = travel.Highlight.Opacity,
				["until"] = travel.Highlight.Until.TotalSeconds,
			};
			return json;
		}

		json["keys"] = new JsonArray([.. track.Keyframes.Select((k, i) =>
		{
			var key = new JsonObject { ["t"] = k.At.TotalSeconds, ["v"] = ((AnimationNumber)k.Value).Value };
			if (i > 0)
			{
				key["ease"] = Ease(k.Ease);
			}

			return (JsonNode)key;
		})]);
		return json;
	}

	private static JsonArray Ease(AnimationEase ease) => [ease.X1, ease.Y1, ease.X2, ease.Y2];

	/// <summary>Each step as <c>begin-end label from&gt;to</c>, in seconds.</summary>
	internal static void Steps(DiagramAnimation animation, params string[] expected)
	{
		var actual = animation.Steps
			.Select(s => $"{S(s.Begin)}-{S(s.End)} {s.Label}" + (s.From is null ? "" : $" {s.From}>{s.To}"))
			.ToList();
		actual.Should().Equal(expected, $"{string.Join('\n', actual)}\n{string.Join('\n', animation.Problems)}");
	}

	internal static void Tracks(DiagramAnimation animation, params string[] expected)
	{
		var actual = Lines(animation);
		actual.Should().Equal(expected, $"{string.Join('\n', actual)}\n{string.Join('\n', animation.Problems)}");
	}

	/// <summary>
	/// Each track as its target, property and keyframes, such as <c>A opacity 0s=0, 0.5s=1/ease-out</c>, or its travel,
	/// such as <c>e1 travel 0s+1s dot until 1s</c>.
	/// </summary>
	private static List<string> Lines(DiagramAnimation animation) => [.. animation.Tracks.Select(track => track.Travel is { } travel
		? $"{track.Target} travel {S(travel.Begin)}s+{S(travel.Duration)}s{(travel.Dot is null ? "" : " dot")} until {(travel.Highlight is { } h ? S(h.Until) + "s" : "none")}{(track.Reversed.Count > 0 ? " reverse" : "")}"
		: $"{track.Target} {Property(track.Property)} " + string.Join(", ", track.Keyframes.Select(k => $"{S(k.At)}s={Value(k.Value)}{EaseName(k.Ease)}")))];

	private static string Property(AnimationProperty property) => property switch
	{
		AnimationProperty.Opacity => "opacity",
		AnimationProperty.Scale => "scale",
		AnimationProperty.Dash => "dash",
		AnimationProperty.Stroke => "stroke",
		AnimationProperty.Role => "role",
		_ => property.ToString(),
	};

	private static string Value(AnimationValue value) => value switch
	{
		AnimationNumber number => S(number.Value),
		AnimationColor color => color.Value,
		AnimationDash dash => $"[{string.Join(' ', dash.Pattern.Select(S))}]@{S(dash.Offset)}",
		AnimationNone => "none",
		AnimationRoleValue role => role.Role.ToString().ToLowerInvariant(),
		AnimationBadge badge => badge.Text + (badge.Role is { } r ? ":" + r.ToString().ToLowerInvariant() : ""),
		AnimationCount count => S(count.Value) + count.Unit + (count.Role is { } r ? ":" + r.ToString().ToLowerInvariant() : ""),
		AnimationMeter meter => $"{meter.Value}/{meter.Slots}",
		AnimationOn => "on",
		_ => value.ToString(),
	};

	private static string EaseName(AnimationEase ease) =>
		ease == AnimationEase.EaseOut ? "/ease-out"
		: ease == AnimationEase.EaseInOut ? "/ease-in-out"
		: ease == AnimationEase.Linear ? ""
		: "/" + ease;

	private static string S(TimeSpan time) => S(time.TotalSeconds);

	private static string S(double value) => value.ToString(CultureInfo.InvariantCulture);
}
