using SplashTheMusical.Animations;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>The problems of docs/animation.md: each code, its place in the source, and what it drops.</summary>
public class AnimationProblemTests
{
	private const string Flowchart = """
		flowchart LR
		  Client e1@--> API
		  API e2@--> DB:::store
		  classDef store fill:#eee
		""";

	private const string Sequence = """
		sequenceDiagram
		  Client->>API: POST
		  API-->>Client: OK
		""";

	[Test]
	public void AnUnknownTargetIsPlacedInTheFrontMatterWithASuggestion()
	{
		var source = """
			---
			animation:
			  tracks:
			    - target: Clinet
			      opacity:
			        - { at: 0s, value: 0 }
			    - target: API
			      opacity:
			        - { at: 0s, value: 0 }
			---
			""" + "\n" + Flowchart;
		var animation = Mermaid.Default.Parse(source).Animation!;

		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.UnknownTarget && problem.Severity == DiagnosticSeverity.Error);
		Verify(() => problem.Line == 4 && problem.Column == 15 && problem.Length == 6);
		Verify(() => problem.Path == "tracks[0].target");
		Verify(() => problem.Suggestion == "Client");
		Verify(() => problem.CodeName == "STM-A001");
		Verify(() => animation.Tracks.Single().Target == "API");
	}

	[Test]
	[Arguments("e7", null)]
	[Arguments("Dbb", "DB")]
	[Arguments("class:stor", "class:store")]
	[Arguments("class:missing", null)]
	[Arguments("msg:1", null)]
	[Arguments("Client-->DB", null)]
	[Arguments("Client -> APi", "API")]
	public void ATargetThatNamesNothingIsUnknown(string target, string? suggestion)
	{
		var animation = Animate($"tracks:\n  - target: \"{target}\"\n    opacity: [{{ at: 0s, value: 1 }}]", Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.UnknownTarget && problem.Suggestion == suggestion);
		Verify(() => animation.Tracks.Count == 0);
	}

	private const string Routes = AnimationBasicTests.Routes + "\n  Billing\n  a[Server]\n  b[Server]";

	private static AnimationProblem TravelProblem(string target, string body = Routes)
	{
		var animation = Animate($"steps:\n  - travel: \"{target}\"", body);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.UnknownTarget && problem.Path == "steps[0].travel", $"{problem}");
		Verify(() => animation.Tracks.Count == 0);
		return problem;
	}

	[Test]
	[Arguments("API -> Billing", "API has no edge to Billing. API has edges to Cache and db, and from Balancer")]
	[Arguments("Billing -> API", "Billing has no edge to API. Billing has no edges")]
	[Arguments("Client -> Balancer -> Cache", "Balancer has no edge to Cache. Balancer has edges to API, and from Client")]
	[Arguments("Orders DB -> Cache", "Orders DB has no edge to Cache. Orders DB has edges from API")]
	public void ARouteWithoutALinkNamesTheLinksOfItsFirstName(string route, string message) =>
		Verify(() => TravelProblem(route).Message == message);

	[Test]
	public void AHopTextThatNoLinkHasListsTheirTexts() =>
		Verify(() => TravelProblem("API -> Cache |hot|").Message == "API has no edge to Cache with the text 'hot'. Its edges with Cache have 'miss' and 'hit'");

	[Test]
	public void ANameInARouteThatNamesNoNodeListsTheNodes()
	{
		var problem = TravelProblem("Client -> Biling");
		Verify(() => problem.Message == "'Biling' names no node of the flowchart: write the id or the label of one of its nodes, Client, Balancer, API, Cache, db, Billing, a and b");
		Verify(() => problem.Suggestion == "Billing");

		var sequence = TravelProblem("Client -> Server", "sequenceDiagram\n  participant C as Client\n  C->>S: Hello");
		Verify(() => sequence.Message == "'Server' names no participant of the sequence diagram: write the id or the label of one of its participants, C and S");
	}

	[Test]
	public void ALabelThatSeveralElementsShareListsTheirIds()
	{
		Verify(() => TravelProblem("Client -> Server").Message == "'Server' is the label of a and b: write one of these instead");

		var animation = Animate("steps:\n  - show: Server", Routes);
		Verify(() => animation.Problems.Single() is { Code: AnimationProblemCode.UnknownTarget, Message: "'Server' is the label of a and b: write one of these instead" });
	}

	[Test]
	public void APlainNameThatNamesNothingListsTheNodes()
	{
		var animation = Animate("steps:\n  - show: Biling", Routes);
		var problem = animation.Problems.Single();
		Verify(() => problem.Suggestion == "Billing");
		Verify(() => problem.Message.EndsWith("Its nodes are Client, Balancer, API, Cache, db, Billing, a and b", StringComparison.Ordinal), problem.Message);
	}

	[Test]
	[Arguments("-> API")]
	[Arguments("Client ->")]
	[Arguments("Client -> -> API")]
	[Arguments("Client -> Balancer |a| |b|")]
	[Arguments("Client -> Balancer | a")]
	[Arguments("Client -> Balancer 'GET /orders\\\"")]
	public void AMalformedRouteIsUnknown(string route) => TravelProblem(route);

	[Test]
	public void ARouteOnATrackThatNamesNoLinkDropsTheTrack()
	{
		var animation = Animate("tracks:\n  - target: Client -> Cache\n    travel: { begin: 0s, dur: 1s, dot: true }", Routes);
		Verify(() => animation.Problems.Single() is { Code: AnimationProblemCode.UnknownTarget, Path: "tracks[0].target", Message: "Client has no edge to Cache. Client has edges to Balancer" });
		Verify(() => animation.Tracks.Count == 0);
	}

	[Test]
	public void ATwoIdsAwaySuggestNothing()
	{
		var animation = Animate("tracks:\n  - target: e3\n    opacity: [{ at: 0s, value: 1 }]", Flowchart);
		Verify(() => animation.Problems.Single().Suggestion == null);
	}

	[Test]
	[Arguments("msg:3")]
	[Arguments("msg:0")]
	[Arguments("msg:01")]
	[Arguments("Server")]
	public void ASequenceTargetThatNamesNothingIsUnknown(string target)
	{
		var animation = Animate($"tracks:\n  - target: \"{target}\"\n    opacity: [{{ at: 0s, value: 1 }}]", Sequence);
		Verify(() => animation.Problems.Single().Code == AnimationProblemCode.UnknownTarget);
	}

	[Test]
	public void ATypeWithoutTargetsReportsEachTrack()
	{
		var animation = Animate("tracks:\n  - target: Dogs\n    opacity: [{ at: 0s, value: 1 }]", "pie\n  \"Dogs\" : 3");
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.UnknownTarget && problem.Message.Contains("pie", StringComparison.Ordinal));
	}

	[Test]
	public void AnUnknownReferenceDropsTheTrackAndSuggestsTheId()
	{
		var animation = Animate(
			"""
			tracks:
			  - id: request
			    target: e1
			    travel: { begin: 0s, dur: 1s, dot: true }
			  - target: API
			    opacity: [{ at: reqest.end, value: 1 }]
			  - target: DB
			    opacity: [{ at: request.end, value: 1 }]
			""",
			Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.UnknownReference && problem.Suggestion == "request");
		Verify(() => problem.Path == "tracks[1].opacity[0].at");
		Verify(() => animation.Tracks.Select(t => t.Target).SequenceEqual(new[] { "e1", "DB" }));
	}

	[Test]
	public void AReferenceToATargetWithTwoTracksIsUnknown()
	{
		var animation = Animate(
			"""
			tracks:
			  - target: API
			    opacity: [{ at: 0s, value: 1 }]
			  - target: API
			    scale: [{ at: 0s, value: 1 }]
			  - target: DB
			    opacity: [{ at: API.end, value: 1 }]
			""",
			Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.UnknownReference && problem.Message.Contains("2 tracks", StringComparison.Ordinal));
		Verify(() => animation.Tracks.Count == 2);
	}

	[Test]
	public void AReferenceByTargetToATrackWithAnIdSuggestsTheId()
	{
		var animation = Animate(
			"tracks:\n  - id: a\n    target: API\n    opacity: [{ at: 0s, value: 1 }]\n  - target: DB\n    opacity: [{ at: API.end, value: 1 }]",
			Flowchart);
		Verify(() => animation.Problems.Single() is { Code: AnimationProblemCode.UnknownReference, Suggestion: "a" });
	}

	[Test]
	public void ACycleDropsEachTrackInItAndWhatDependsOnIt()
	{
		var animation = Animate(
			"""
			tracks:
			  - id: a
			    target: Client
			    opacity: [{ at: b.end, value: 1 }]
			  - id: b
			    target: API
			    opacity: [{ at: a.end + 1s, value: 1 }]
			  - target: DB
			    opacity: [{ at: a.end, value: 1 }]
			  - target: e1
			    opacity: [{ at: 1s, value: 1 }]
			""",
			Flowchart);
		Verify(() => animation.Problems.Count == 2);
		Verify(() => animation.Problems.All(p => p.Code == AnimationProblemCode.ReferenceCycle && p.Message.Contains("a, b", StringComparison.Ordinal)));
		Verify(() => animation.Problems.Select(p => p.Path).SequenceEqual(new[] { "tracks[0].opacity[0].at", "tracks[1].opacity[0].at" }));
		Verify(() => animation.Tracks.Single().Target == "e1");
	}

	[Test]
	public void ATrackThatReferencesItselfIsACycle()
	{
		var animation = Animate("tracks:\n  - id: a\n    target: API\n    opacity: [{ at: 0s, value: 0 }, { at: a.begin + 1s, value: 1 }]", Flowchart);
		Verify(() => animation.Problems.Single().Code == AnimationProblemCode.ReferenceCycle && animation.Tracks.Count == 0);
	}

	[Test]
	[Arguments("Client", "travel: { begin: 0s, dur: 1s, dot: true }", "travel does not apply to node 'Client'")]
	[Arguments("e1", "fill: [{ at: 0s, value: red }]", "fill does not apply to edge 'e1'")]
	[Arguments("nodes", "dash: [{ at: 0s, value: { pattern: [1] } }]", "dash does not apply to node 'Client'")]
	public void APropertyTheTargetCannotTakeIsNotApplicable(string target, string property, string message)
	{
		var animation = Animate($"tracks:\n  - target: {target}\n    {property}", Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.PropertyNotApplicable && problem.Message.StartsWith(message, StringComparison.Ordinal));
		Verify(() => problem.Path == "tracks[0]." + property[..property.IndexOf(':')]);
		Verify(() => animation.Tracks.Count == 0);
	}

	[Test]
	public void AMixedTargetKeepsTheElementsThatTakeTheProperty()
	{
		var animation = Animate("tracks:\n  - target: class:store\n    fill: [{ at: 0s, value: red }]", Flowchart + "\n  class e1 store");
		Verify(() => animation.Problems.Count == 0);
		Verify(() => animation.Tracks.Single().Elements.Select(e => e.Id).SequenceEqual(new[] { "DB" }));
	}

	[Test]
	public void AnInvalidValueDropsOnlyItsKeyframe()
	{
		var animation = Animate(
			"""
			tracks:
			  - target: API
			    fill:
			      - { at: 0s, value: "#zzz" }
			      - { at: 1s, value: "#123456" }
			""",
			Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Path == "tracks[0].fill[0].value");
		Verify(() => problem.Line == 6 && problem.Column == 28 && problem.Length == 6);
		Verify(() => animation.Tracks.Single().Keyframes.Single().Value == new AnimationColor("#123456"));
	}

	[Test]
	[Arguments("opacity: [{ at: 0s, value: 2 }]", "tracks[0].opacity[0].value")]
	[Arguments("opacity: [{ at: 1, value: 1 }]", "tracks[0].opacity[0].at")]
	[Arguments("opacity: [{ at: soon, value: 1 }]", "tracks[0].opacity[0].at")]
	[Arguments("opacity: [{ at: 1sec, value: 1 }]", "tracks[0].opacity[0].at")]
	[Arguments("opacity: [{ at: 0s, value: 1, ease: bounce }]", "tracks[0].opacity[0].ease")]
	[Arguments("opacity: [{ at: 0s, value: 1, ease: \"cubic-bezier(2, 0, 1, 1)\" }]", "tracks[0].opacity[0].ease")]
	[Arguments("opacity: [{ at: 0s }]", "tracks[0].opacity[0]")]
	[Arguments("opacity: [{ value: 1 }]", "tracks[0].opacity[0]")]
	[Arguments("opacity: [1]", "tracks[0].opacity[0]")]
	[Arguments("opacity: []", "tracks[0].opacity")]
	[Arguments("scale: [{ at: 0s, value: -1 }]", "tracks[0].scale[0].value")]
	[Arguments("translate: [{ at: 0s, value: [1] }]", "tracks[0].translate[0].value")]
	[Arguments("stroke-width: [{ at: 0s, value: wide }]", "tracks[0].stroke-width[0].value")]
	[Arguments("stroke: [{ at: 0s, value: [1, 2] }]", "tracks[0].stroke[0].value")]
	[Arguments("opacity: [{ at: 0s, value: 1 }]\n    stroke: [{ at: 0s, value: red }]", "tracks[0].stroke")]
	[Arguments("opacity: [{ at: 0s, value: 1 }]\n    colour: red", "tracks[0].colour")]
	[Arguments("opacity: [{ at: 0s, value: 1 }]\n    id: 9lives", "tracks[0].id")]
	public void AValueOutsideItsGrammarIsInvalid(string property, string path)
	{
		var animation = Animate($"tracks:\n  - target: API\n    {property}", Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Path == path, $"{problem}");
	}

	[Test]
	public void AnUnknownKeySuggestsTheKeyItMeant()
	{
		var animation = Animate("tracks:\n  - target: API\n    opactiy: [{ at: 0s, value: 1 }]", Flowchart);
		var key = animation.Problems.Single(p => p.Path == "tracks[0].opactiy");
		Verify(() => key.Code == AnimationProblemCode.InvalidValue && key.Suggestion == "opacity");
		Verify(() => key.Line == 5 && key.Column == 7 && key.Length == 7);
		var track = animation.Problems.Single(p => p.Path == "tracks[0]");
		Verify(() => track.Message.StartsWith("the track animates nothing", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("travel: { dur: 1s, dot: true }", "the travel has no begin")]
	[Arguments("travel: { begin: 0s, dot: true }", "the travel has no dur")]
	[Arguments("travel: { begin: 0s, dur: 1s }", "the travel draws nothing")]
	[Arguments("travel: { begin: 0s, dur: 1s, dot: { r: 0 } }", "'0' is not a radius")]
	[Arguments("travel: { begin: 0s, dur: 1s, dot: blue }", "'blue' is not a dot")]
	[Arguments("travel: { begin: 0s, dur: 1s, dot: true, ease: fast }", "'fast' is not an ease")]
	[Arguments("travel: { begin: 1s, dur: 1s, highlight: { until: 0.5s } }", "the highlight ends at 0.5s")]
	public void ATravelOutsideItsGrammarIsInvalid(string travel, string message)
	{
		var animation = Animate($"tracks:\n  - target: e1\n    {travel}", Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Message.StartsWith(message, StringComparison.Ordinal), $"{problem}");
	}

	[Test]
	public void ATimeBeforeTheCycleIsInvalid()
	{
		var animation = Animate(
			"tracks:\n  - id: a\n    target: API\n    opacity: [{ at: 1s, value: 1 }]\n  - target: DB\n    opacity: [{ at: a.begin - 2s, value: 0 }, { at: 2s, value: 1 }]",
			Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Message.StartsWith("the time is 1s before the start", StringComparison.Ordinal));
		Verify(() => animation.Tracks[1].Keyframes.Single().At == Seconds(2));
	}

	private const string Far = "900000000000s";

	private static readonly Mermaid Unlimited = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	[Test]
	public void ATimePastTheRangeOfTimeSpanIsInvalidUnderTheDefaultLimits()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: DB\n    opacity: [{{ at: a.end + {Far}, value: 1 }}]",
			Flowchart);
		Verify(() => animation.Problems.Single().Code == AnimationProblemCode.LimitExceeded);
	}

	[Test]
	public void AKeyframePastTheRangeOfTimeSpanIsDropped()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: DB\n    opacity: [{{ at: 1s, value: 0 }}, {{ at: a.end + {Far}, value: 1 }}]",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Path == "tracks[1].opacity[1].at");
		Verify(() => animation.Tracks[1].Keyframes.Single().At == Seconds(1));
	}

	[Test]
	[Arguments($"begin: a.end + {Far}, dur: 1s")]
	[Arguments($"begin: {Far}, dur: {Far}")]
	public void ATravelPastTheRangeOfTimeSpanIsDropped(string span)
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: e1\n    travel: {{ {span}, dot: true }}",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Path == "tracks[1].travel.begin");
		Verify(() => animation.Tracks.Single().Target == "API");
	}

	[Test]
	public void AHighlightPastTheRangeOfTimeSpanLastsUntilTheTravelEnds()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: e1\n    travel:\n      begin: 1s\n      dur: 1s\n      highlight: {{ until: a.end + {Far} }}",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Path == "tracks[1].travel.highlight.until");
		Verify(() => animation.Tracks[1].Travel!.Highlight!.Until == Seconds(2));
	}

	[Test]
	public void AMarkPastTheRangeOfTimeSpanIsDropped()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\nmarks:\n  - {{ at: a.end + {Far}, label: Lost }}\n  - {{ at: 1s, label: Kept }}",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Path == "marks[0].at");
		Verify(() => animation.Steps[0].Label == "Kept");
	}

	[Test]
	[Arguments("duration: long", "duration")]
	[Arguments("loop: yes please", "loop")]
	[Arguments("tracks: none", "tracks")]
	[Arguments("marks: 1s", "marks")]
	[Arguments("speed: 2", "speed")]
	public void ABlockOptionOutsideItsGrammarIsInvalid(string option, string path)
	{
		var animation = Animate(option, Flowchart);
		var problem = animation.Problems.Single();
		Verify(() => problem.Code == AnimationProblemCode.InvalidValue && problem.Path == path);
	}

	[Test]
	public void ABlockThatIsNotAMapOrAPresetIsInvalid()
	{
		var word = Mermaid.Default.Parse("---\nanimation: biuld\n---\n" + Flowchart).Animation!;
		Verify(() => word.Problems.Single() is { Code: AnimationProblemCode.InvalidValue, Suggestion: "build", Path: null });

		var list = Mermaid.Default.Parse("---\nanimation: [1, 2]\n---\n" + Flowchart).Animation!;
		Verify(() => list.Problems.Single().Code == AnimationProblemCode.InvalidValue && list.Tracks.Count == 0);
	}

	[Test]
	public void AMarkWithAProblemIsDroppedAlone()
	{
		var animation = Animate(
			"""
			tracks:
			  - id: a
			    target: API
			    opacity: [{ at: 0s, value: 0 }, { at: 3s, value: 1 }]
			marks:
			  - { at: nope.end, label: Lost }
			  - { at: 1s, label: First, from: Clinet }
			  - { at: 2s, label: Second }
			""",
			Flowchart);
		Verify(() => animation.Problems.Select(p => p.Code).SequenceEqual(new[] { AnimationProblemCode.UnknownReference, AnimationProblemCode.UnknownTarget }));
		Verify(() => animation.Problems[1] is { Path: "marks[1].from", Suggestion: "Client" });
		Verify(() => animation.Steps.Select(s => s.Label).SequenceEqual(new[] { "First", "Second", "Step 3" }));
		Verify(() => animation.Steps[0].From == null);
	}

	[Test]
	public void AReferenceToADroppedPartIsNotReportedAgain()
	{
		var animation = Animate(
			"""
			tracks:
			  - id: broken
			    target: API
			    opacity: [{ at: later, value: 1 }]
			  - id: nowhere
			    target: Nowhere
			    opacity: [{ at: 1s, value: 1 }]
			  - target: DB
			    opacity: [{ at: broken.end, value: 1 }]
			  - target: Client
			    opacity: [{ at: nowhere.end + 1s, value: 1 }]
			marks:
			  - { at: broken.end }
			""",
			Flowchart);
		Verify(() => animation.Problems.Select(p => p.Code).SequenceEqual(new[] { AnimationProblemCode.InvalidValue, AnimationProblemCode.UnknownTarget }));
		var client = animation.Tracks.Single();
		Verify(() => client.Target == "Client" && client.Begin == Seconds(2));
		Verify(() => animation.Steps.Count == 1);
	}

	[Test]
	public void OverlappingTracksDropTheEarlierFromTheOverlapOn()
	{
		var animation = Animate(
			"""
			tracks:
			  - target: API
			    opacity: [{ at: 0s, value: 0 }, { at: 1s, value: 0.5 }, { at: 2s, value: 1 }]
			  - target: API
			    opacity: [{ at: 1.5s, value: 1 }, { at: 3s, value: 0 }]
			  - target: e1
			    travel: { begin: 0s, dur: 2s, dot: true, highlight: true }
			  - target: e1
			    travel: { begin: 1s, dur: 1s, dot: true }
			""",
			Flowchart);
		Verify(() => animation.Problems.Count == 2);
		Verify(() => animation.Problems.All(p => p is { Code: AnimationProblemCode.OverlappingTracks, Severity: DiagnosticSeverity.Warning }));
		Verify(() => animation.Problems[0].Path == "tracks[0].opacity");
		Verify(() => animation.Tracks[0].Keyframes.Select(k => k.At).SequenceEqual(new[] { TimeSpan.Zero, Seconds(1) }));
		Verify(() => animation.Tracks[0].End == Seconds(1));
		Verify(() => animation.Tracks[2].Travel!.Duration == Seconds(1) && animation.Tracks[2].Travel!.Highlight!.Until == Seconds(1));
		Verify(() => animation.Tracks.Count == 4);
	}

	[Test]
	public void TracksThatTouchDoNotOverlap()
	{
		var animation = Animate(
			"tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 0 }, { at: 1s, value: 1 }]\n  - target: API\n    opacity: [{ at: 1s, value: 1 }, { at: 2s, value: 0 }]",
			Flowchart);
		Verify(() => animation.Problems.Count == 0 && animation.Tracks.Count == 2);
	}

	[Test]
	[Arguments("path: [Client, API]", "flowchart LR\n  Client --> API")]
	[Arguments("preset: trace\nfrom: Client", "sequenceDiagram\n  Client->>API: hi")]
	[Arguments("preset: build\nonly: [Dogs]", "pie\n  \"Dogs\" : 3")]
	public void APresetOptionThatDoesNotApplyIsAWarning(string block, string body)
	{
		var animation = Animate(block, body);
		Verify(() => animation.Problems.Single() is { Code: AnimationProblemCode.OptionNotApplicable, Severity: DiagnosticSeverity.Warning });
	}

	[Test]
	public void TooManyTracksMakeTheDiagramStill()
	{
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 1 } });
		var animation = Animate(
			"tracks:\n  - target: Nowhere\n    opacity: [{ at: 0s, value: 1 }]\n  - target: API\n    opacity: [{ at: 0s, value: 1 }]",
			Flowchart,
			mermaid);
		Verify(() => animation.Problems.Single() is { Code: AnimationProblemCode.LimitExceeded, Path: "tracks" });
		Verify(() => animation.Tracks.Count == 0 && animation.Duration == TimeSpan.Zero && animation.Steps.Count == 1);
	}

	[Test]
	public void TooManyKeyframesMakeTheDiagramStill()
	{
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationKeyframes = 2 } });
		var animation = Animate(
			"tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 1 }, { at: 1s, value: 0 }]\nmarks:\n  - { at: 1s }",
			Flowchart,
			mermaid);
		Verify(() => animation.Problems.Single().Code == AnimationProblemCode.LimitExceeded && animation.Tracks.Count == 0);
	}

	[Test]
	public void TooLongACycleMakesTheDiagramStill()
	{
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationDuration = TimeSpan.FromSeconds(10) } });
		var animation = Animate("tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 1 }, { at: 11s, value: 0 }]", Flowchart, mermaid);
		Verify(() => animation.Problems.Single().Code == AnimationProblemCode.LimitExceeded && animation.Tracks.Count == 0);
	}

	[Test]
	public void ProblemsAreInSourceOrder()
	{
		var animation = Animate(
			"tracks:\n  - id: a\n    target: X\n    opacity: [{ at: b.end, value: 1 }]\n  - id: b\n    target: Y\n    opacity: [{ at: a.end, value: 1 }]",
			Flowchart);
		Verify(() => animation.Problems.Select(p => p.Line).SequenceEqual(animation.Problems.Select(p => p.Line).Order()));
	}

	[Test]
	public void AProblemBecomesADiagnosticWithItsCode()
	{
		var problem = new AnimationProblem(AnimationProblemCode.UnknownTarget, DiagnosticSeverity.Error, "unknown target 'e7'", 4, 15, 2, "tracks[0].target", "e2");
		var diagnostic = problem.ToDiagnostic();
		Verify(() => diagnostic.Code == "STM-A001");
		Verify(() => diagnostic.ToString() == "4:15: error STM-A001: unknown target 'e7' (did you mean 'e2'?)");
	}

	[Test]
	public void EachCodeHasItsName()
	{
		var names = Enum.GetValues<AnimationProblemCode>().Select(code => new AnimationProblem(code, DiagnosticSeverity.Error, "", 0, 0, 0, null, null).CodeName);
		Verify(() => names.SequenceEqual(new[] { "STM-A001", "STM-A002", "STM-A003", "STM-A004", "STM-A005", "STM-A006", "STM-A007", "STM-A008" }));
	}
}
