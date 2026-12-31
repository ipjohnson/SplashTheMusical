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

	[VerifyTest]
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
		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		problem.Severity.Should().Be(DiagnosticSeverity.Error);
		problem.Line.Should().Be(4);
		problem.Column.Should().Be(15);
		problem.Length.Should().Be(6);
		problem.Path.Should().Be("tracks[0].target");
		problem.Suggestion.Should().Be("Client");
		problem.CodeName.Should().Be("STM-A001");
		animation.Tracks.Single().Target.Should().Be("API");
	}

	[VerifyTest]
	[Row("e7", null)]
	[Row("Dbb", "DB")]
	[Row("class:stor", "class:store")]
	[Row("class:missing", null)]
	[Row("msg:1", null)]
	[Row("Client-->DB", null)]
	[Row("Client -> APi", "API")]
	public void ATargetThatNamesNothingIsUnknown(string target, string? suggestion)
	{
		var animation = Animate($"tracks:\n  - target: \"{target}\"\n    opacity: [{{ at: 0s, value: 1 }}]", Flowchart);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		problem.Suggestion.Should().Be(suggestion);
		animation.Tracks.Should().BeEmpty();
	}

	private const string Routes = AnimationBasicTests.Routes + "\n  Billing\n  a[Server]\n  b[Server]";

	private static AnimationProblem TravelProblem(string target, string body = Routes)
	{
		var animation = Animate($"steps:\n  - travel: \"{target}\"", body);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget, $"{problem}");
		problem.Path.Should().Be("steps[0].travel", $"{problem}");
		animation.Tracks.Should().BeEmpty();
		return problem;
	}

	[VerifyTest]
	[Row("API -> Billing", "API has no edge to Billing. API has edges to Cache and db, and from Balancer")]
	[Row("Billing -> API", "Billing has no edge to API. Billing has no edges")]
	[Row("Client -> Balancer -> Cache", "Balancer has no edge to Cache. Balancer has edges to API, and from Client")]
	[Row("Orders DB -> Cache", "Orders DB has no edge to Cache. Orders DB has edges from API")]
	public void ARouteWithoutALinkNamesTheLinksOfItsFirstName(string route, string message) =>
		TravelProblem(route).Message.Should().Be(message);

	[VerifyTest]
	public void AHopTextThatNoLinkHasListsTheirTexts() =>
		TravelProblem("API -> Cache |hot|").Message.Should().Be("API has no edge to Cache with the text 'hot'. Its edges with Cache have 'miss' and 'hit'");

	[VerifyTest]
	public void ANameInARouteThatNamesNoNodeListsTheNodes()
	{
		var problem = TravelProblem("Client -> Biling");
		problem.Message.Should().Be("'Biling' names no node of the flowchart: write the id or the label of one of its nodes, Client, Balancer, API, Cache, db, Billing, a and b");
		problem.Suggestion.Should().Be("Billing");

		var sequence = TravelProblem("Client -> Server", "sequenceDiagram\n  participant C as Client\n  C->>S: Hello");
		sequence.Message.Should().Be("'Server' names no participant of the sequence diagram: write the id or the label of one of its participants, C and S");
	}

	[VerifyTest]
	public void ALabelThatSeveralElementsShareListsTheirIds()
	{
		TravelProblem("Client -> Server").Message.Should().Be("'Server' is the label of a and b: write one of these instead");

		var animation = Animate("steps:\n  - show: Server", Routes);
		(animation.Problems.Single() is { Code: AnimationProblemCode.UnknownTarget, Message: "'Server' is the label of a and b: write one of these instead" }).Should().BeTrue();
	}

	[VerifyTest]
	public void APlainNameThatNamesNothingListsTheNodes()
	{
		var animation = Animate("steps:\n  - show: Biling", Routes);
		var problem = animation.Problems.Single();
		problem.Suggestion.Should().Be("Billing");
		problem.Message.Should().EndWith("Its nodes are Client, Balancer, API, Cache, db, Billing, a and b", problem.Message);
	}

	[VerifyTest]
	[Row("-> API")]
	[Row("Client ->")]
	[Row("Client -> -> API")]
	[Row("Client -> Balancer |a| |b|")]
	[Row("Client -> Balancer | a")]
	[Row("Client -> Balancer 'GET /orders\\\"")]
	public void AMalformedRouteIsUnknown(string route) => TravelProblem(route);

	[VerifyTest]
	public void ARouteOnATrackThatNamesNoLinkDropsTheTrack()
	{
		var animation = Animate("tracks:\n  - target: Client -> Cache\n    travel: { begin: 0s, dur: 1s, dot: true }", Routes);
		(animation.Problems.Single() is { Code: AnimationProblemCode.UnknownTarget, Path: "tracks[0].target", Message: "Client has no edge to Cache. Client has edges to Balancer" }).Should().BeTrue();
		animation.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
	public void ATwoIdsAwaySuggestNothing()
	{
		var animation = Animate("tracks:\n  - target: e3\n    opacity: [{ at: 0s, value: 1 }]", Flowchart);
		animation.Problems.Single().Suggestion.Should().BeNull();
	}

	[VerifyTest]
	[Row("msg:3")]
	[Row("msg:0")]
	[Row("msg:01")]
	[Row("Server")]
	public void ASequenceTargetThatNamesNothingIsUnknown(string target)
	{
		var animation = Animate($"tracks:\n  - target: \"{target}\"\n    opacity: [{{ at: 0s, value: 1 }}]", Sequence);
		animation.Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);
	}

	[VerifyTest]
	public void ATypeWithoutTargetsReportsEachTrack()
	{
		var animation = Animate("tracks:\n  - target: Process\n    opacity: [{ at: 0s, value: 1 }]", "info");
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		problem.Message.Should().Contain("info");
	}

	[VerifyTest]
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
		problem.Code.Should().Be(AnimationProblemCode.UnknownReference);
		problem.Suggestion.Should().Be("request");
		problem.Path.Should().Be("tracks[1].opacity[0].at");
		animation.Tracks.Select(t => t.Target).Should().Equal(new[] { "e1", "DB" });
	}

	[VerifyTest]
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
		problem.Code.Should().Be(AnimationProblemCode.UnknownReference);
		problem.Message.Should().Contain("2 tracks");
		animation.Tracks.Should().HaveCount(2);
	}

	[VerifyTest]
	public void AReferenceByTargetToATrackWithAnIdSuggestsTheId()
	{
		var animation = Animate(
			"tracks:\n  - id: a\n    target: API\n    opacity: [{ at: 0s, value: 1 }]\n  - target: DB\n    opacity: [{ at: API.end, value: 1 }]",
			Flowchart);
		(animation.Problems.Single() is { Code: AnimationProblemCode.UnknownReference, Suggestion: "a" }).Should().BeTrue();
	}

	[VerifyTest]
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
		animation.Problems.Should().HaveCount(2);
		animation.Problems.All(p => p.Code == AnimationProblemCode.ReferenceCycle && p.Message.Contains("a, b", StringComparison.Ordinal)).Should().BeTrue();
		animation.Problems.Select(p => p.Path).Should().Equal(new[] { "tracks[0].opacity[0].at", "tracks[1].opacity[0].at" });
		animation.Tracks.Single().Target.Should().Be("e1");
	}

	[VerifyTest]
	public void ATrackThatReferencesItselfIsACycle()
	{
		var animation = Animate("tracks:\n  - id: a\n    target: API\n    opacity: [{ at: 0s, value: 0 }, { at: a.begin + 1s, value: 1 }]", Flowchart);
		animation.Problems.Single().Code.Should().Be(AnimationProblemCode.ReferenceCycle);
		animation.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("Client", "travel: { begin: 0s, dur: 1s, dot: true }", "travel does not apply to node 'Client'")]
	[Row("e1", "fill: [{ at: 0s, value: red }]", "fill does not apply to edge 'e1'")]
	[Row("nodes", "dash: [{ at: 0s, value: { pattern: [1] } }]", "dash does not apply to node 'Client'")]
	public void APropertyTheTargetCannotTakeIsNotApplicable(string target, string property, string message)
	{
		var animation = Animate($"tracks:\n  - target: {target}\n    {property}", Flowchart);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		problem.Message.Should().StartWith(message);
		problem.Path.Should().Be("tracks[0]." + property[..property.IndexOf(':')]);
		animation.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
	public void AMixedTargetKeepsTheElementsThatTakeTheProperty()
	{
		var animation = Animate("tracks:\n  - target: class:store\n    fill: [{ at: 0s, value: red }]", Flowchart + "\n  class e1 store");
		animation.Problems.Should().BeEmpty();
		animation.Tracks.Single().Elements.Select(e => e.Id).Should().Equal(new[] { "DB" });
	}

	[VerifyTest]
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
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Path.Should().Be("tracks[0].fill[0].value");
		problem.Line.Should().Be(6);
		problem.Column.Should().Be(28);
		problem.Length.Should().Be(6);
		animation.Tracks.Single().Keyframes.Single().Value.Should().Be(new AnimationColor("#123456"));
	}

	[VerifyTest]
	[Row("opacity: [{ at: 0s, value: 2 }]", "tracks[0].opacity[0].value")]
	[Row("opacity: [{ at: 1, value: 1 }]", "tracks[0].opacity[0].at")]
	[Row("opacity: [{ at: soon, value: 1 }]", "tracks[0].opacity[0].at")]
	[Row("opacity: [{ at: 1sec, value: 1 }]", "tracks[0].opacity[0].at")]
	[Row("opacity: [{ at: 0s, value: 1, ease: bounce }]", "tracks[0].opacity[0].ease")]
	[Row("opacity: [{ at: 0s, value: 1, ease: \"cubic-bezier(2, 0, 1, 1)\" }]", "tracks[0].opacity[0].ease")]
	[Row("opacity: [{ at: 0s }]", "tracks[0].opacity[0]")]
	[Row("opacity: [{ value: 1 }]", "tracks[0].opacity[0]")]
	[Row("opacity: [1]", "tracks[0].opacity[0]")]
	[Row("opacity: []", "tracks[0].opacity")]
	[Row("scale: [{ at: 0s, value: -1 }]", "tracks[0].scale[0].value")]
	[Row("translate: [{ at: 0s, value: [1] }]", "tracks[0].translate[0].value")]
	[Row("stroke-width: [{ at: 0s, value: wide }]", "tracks[0].stroke-width[0].value")]
	[Row("stroke: [{ at: 0s, value: [1, 2] }]", "tracks[0].stroke[0].value")]
	[Row("opacity: [{ at: 0s, value: 1 }]\n    stroke: [{ at: 0s, value: red }]", "tracks[0].stroke")]
	[Row("opacity: [{ at: 0s, value: 1 }]\n    colour: red", "tracks[0].colour")]
	[Row("opacity: [{ at: 0s, value: 1 }]\n    id: 9lives", "tracks[0].id")]
	public void AValueOutsideItsGrammarIsInvalid(string property, string path)
	{
		var animation = Animate($"tracks:\n  - target: API\n    {property}", Flowchart);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue, $"{problem}");
		problem.Path.Should().Be(path, $"{problem}");
	}

	[VerifyTest]
	public void AnUnknownKeySuggestsTheKeyItMeant()
	{
		var animation = Animate("tracks:\n  - target: API\n    opactiy: [{ at: 0s, value: 1 }]", Flowchart);
		var key = animation.Problems.Single(p => p.Path == "tracks[0].opactiy");
		key.Code.Should().Be(AnimationProblemCode.InvalidValue);
		key.Suggestion.Should().Be("opacity");
		key.Line.Should().Be(5);
		key.Column.Should().Be(7);
		key.Length.Should().Be(7);
		var track = animation.Problems.Single(p => p.Path == "tracks[0]");
		track.Message.Should().StartWith("the track animates nothing");
	}

	[VerifyTest]
	[Row("travel: { dur: 1s, dot: true }", "the travel has no begin")]
	[Row("travel: { begin: 0s, dot: true }", "the travel has no dur")]
	[Row("travel: { begin: 0s, dur: 1s }", "the travel draws nothing")]
	[Row("travel: { begin: 0s, dur: 1s, dot: { r: 0 } }", "'0' is not a radius")]
	[Row("travel: { begin: 0s, dur: 1s, dot: blue }", "'blue' is not a dot")]
	[Row("travel: { begin: 0s, dur: 1s, dot: true, ease: fast }", "'fast' is not an ease")]
	[Row("travel: { begin: 1s, dur: 1s, highlight: { until: 0.5s } }", "the highlight ends at 0.5s")]
	public void ATravelOutsideItsGrammarIsInvalid(string travel, string message)
	{
		var animation = Animate($"tracks:\n  - target: e1\n    {travel}", Flowchart);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue, $"{problem}");
		problem.Message.Should().StartWith(message, $"{problem}");
	}

	[VerifyTest]
	public void ATimeBeforeTheCycleIsInvalid()
	{
		var animation = Animate(
			"tracks:\n  - id: a\n    target: API\n    opacity: [{ at: 1s, value: 1 }]\n  - target: DB\n    opacity: [{ at: a.begin - 2s, value: 0 }, { at: 2s, value: 1 }]",
			Flowchart);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Message.Should().StartWith("the time is 1s before the start");
		animation.Tracks[1].Keyframes.Single().At.Should().Be(Seconds(2));
	}

	private const string Far = "900000000000s";

	private static readonly Mermaid Unlimited = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	[VerifyTest]
	public void ATimePastTheRangeOfTimeSpanIsInvalidUnderTheDefaultLimits()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: DB\n    opacity: [{{ at: a.end + {Far}, value: 1 }}]",
			Flowchart);
		animation.Problems.Single().Code.Should().Be(AnimationProblemCode.LimitExceeded);
	}

	[VerifyTest]
	public void AKeyframePastTheRangeOfTimeSpanIsDropped()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: DB\n    opacity: [{{ at: 1s, value: 0 }}, {{ at: a.end + {Far}, value: 1 }}]",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Path.Should().Be("tracks[1].opacity[1].at");
		animation.Tracks[1].Keyframes.Single().At.Should().Be(Seconds(1));
	}

	[VerifyTest]
	[Row($"begin: a.end + {Far}, dur: 1s")]
	[Row($"begin: {Far}, dur: {Far}")]
	public void ATravelPastTheRangeOfTimeSpanIsDropped(string span)
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: e1\n    travel: {{ {span}, dot: true }}",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Path.Should().Be("tracks[1].travel.begin");
		animation.Tracks.Single().Target.Should().Be("API");
	}

	[VerifyTest]
	public void AHighlightPastTheRangeOfTimeSpanLastsUntilTheTravelEnds()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\n  - target: e1\n    travel:\n      begin: 1s\n      dur: 1s\n      highlight: {{ until: a.end + {Far} }}",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Path.Should().Be("tracks[1].travel.highlight.until");
		animation.Tracks[1].Travel!.Highlight!.Until.Should().Be(Seconds(2));
	}

	[VerifyTest]
	public void AMarkPastTheRangeOfTimeSpanIsDropped()
	{
		var animation = Animate(
			$"tracks:\n  - id: a\n    target: API\n    opacity: [{{ at: {Far}, value: 1 }}]\nmarks:\n  - {{ at: a.end + {Far}, label: Lost }}\n  - {{ at: 1s, label: Kept }}",
			Flowchart,
			Unlimited);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Path.Should().Be("marks[0].at");
		animation.Steps[0].Label.Should().Be("Kept");
	}

	[VerifyTest]
	[Row("duration: long", "duration")]
	[Row("loop: yes please", "loop")]
	[Row("tracks: none", "tracks")]
	[Row("marks: 1s", "marks")]
	[Row("speed: 2", "speed")]
	public void ABlockOptionOutsideItsGrammarIsInvalid(string option, string path)
	{
		var animation = Animate(option, Flowchart);
		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Path.Should().Be(path);
	}

	[VerifyTest]
	public void ABlockThatIsNotAMapOrAPresetIsInvalid()
	{
		var word = Mermaid.Default.Parse("---\nanimation: biuld\n---\n" + Flowchart).Animation!;
		(word.Problems.Single() is { Code: AnimationProblemCode.InvalidValue, Suggestion: "build", Path: null }).Should().BeTrue();

		var list = Mermaid.Default.Parse("---\nanimation: [1, 2]\n---\n" + Flowchart).Animation!;
		list.Problems.Single().Code.Should().Be(AnimationProblemCode.InvalidValue);
		list.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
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
		animation.Problems.Select(p => p.Code).Should().Equal(new[] { AnimationProblemCode.UnknownReference, AnimationProblemCode.UnknownTarget });
		(animation.Problems[1] is { Path: "marks[1].from", Suggestion: "Client" }).Should().BeTrue();
		animation.Steps.Select(s => s.Label).Should().Equal(new[] { "First", "Second", "Step 3" });
		animation.Steps[0].From.Should().BeNull();
	}

	[VerifyTest]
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
		animation.Problems.Select(p => p.Code).Should().Equal(new[] { AnimationProblemCode.InvalidValue, AnimationProblemCode.UnknownTarget });
		var client = animation.Tracks.Single();
		client.Target.Should().Be("Client");
		client.Begin.Should().Be(Seconds(2));
		animation.Steps.Should().HaveCount(1);
	}

	[VerifyTest]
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
		animation.Problems.Should().HaveCount(2);
		animation.Problems.All(p => p is { Code: AnimationProblemCode.OverlappingTracks, Severity: DiagnosticSeverity.Warning }).Should().BeTrue();
		animation.Problems[0].Path.Should().Be("tracks[0].opacity");
		animation.Tracks[0].Keyframes.Select(k => k.At).Should().Equal(new[] { TimeSpan.Zero, Seconds(1) });
		animation.Tracks[0].End.Should().Be(Seconds(1));
		animation.Tracks[2].Travel!.Duration.Should().Be(Seconds(1));
		animation.Tracks[2].Travel!.Highlight!.Until.Should().Be(Seconds(1));
		animation.Tracks.Should().HaveCount(4);
	}

	[VerifyTest]
	public void ATravelCutByALaterOneKeepsWhatItCarries()
	{
		var animation = Animate(
			"""
			tracks:
			  - target: e1
			    travel: { begin: 0s, dur: 2s, ease: ease-in, dot: true, token: order, becomes: { text: rejected, as: fail }, ends: lost, stream: busy, draw: true }
			  - target: e1
			    travel: { begin: 1s, dur: 1s, stream: steady }
			""",
			Flowchart);
		var travel = animation.Tracks[0].Travel!;

		travel.Should().Be(new AnimationTravel(TimeSpan.Zero, Seconds(1), AnimationEase.EaseIn, AnimationDot.Default, null)
		{
			Token = new AnimationToken("order", null),
			Becomes = new AnimationToken("rejected", AnimationRole.Fail),
			Ends = AnimationTravelEnd.Lost,
			Stream = AnimationStreamRate.Busy,
			Link = AnimationLinkChange.Draw,
		});
	}

	[VerifyTest]
	public void TracksThatTouchDoNotOverlap()
	{
		var animation = Animate(
			"tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 0 }, { at: 1s, value: 1 }]\n  - target: API\n    opacity: [{ at: 1s, value: 1 }, { at: 2s, value: 0 }]",
			Flowchart);
		animation.Problems.Should().BeEmpty();
		animation.Tracks.Should().HaveCount(2);
	}

	[VerifyTest]
	[Row("path: [Client, API]", "flowchart LR\n  Client --> API")]
	[Row("preset: walk\nfrom: Client", "sequenceDiagram\n  Client->>API: hi")]
	[Row("preset: build\nonly: [Process]", "info")]
	public void APresetOptionThatDoesNotApplyIsAWarning(string block, string body)
	{
		var animation = Animate(block, body);
		(animation.Problems.Single() is { Code: AnimationProblemCode.OptionNotApplicable, Severity: DiagnosticSeverity.Warning }).Should().BeTrue();
	}

	[VerifyTest]
	public void TooManyTracksMakeTheDiagramStill()
	{
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 1 } });
		var animation = Animate(
			"tracks:\n  - target: Nowhere\n    opacity: [{ at: 0s, value: 1 }]\n  - target: API\n    opacity: [{ at: 0s, value: 1 }]",
			Flowchart,
			mermaid);
		(animation.Problems.Single() is { Code: AnimationProblemCode.LimitExceeded, Path: "tracks" }).Should().BeTrue();
		animation.Tracks.Should().BeEmpty();
		animation.Duration.Should().Be(TimeSpan.Zero);
		animation.Steps.Should().HaveCount(1);
	}

	[VerifyTest]
	public void TooManyKeyframesMakeTheDiagramStill()
	{
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationKeyframes = 2 } });
		var animation = Animate(
			"tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 1 }, { at: 1s, value: 0 }]\nmarks:\n  - { at: 1s }",
			Flowchart,
			mermaid);
		animation.Problems.Single().Code.Should().Be(AnimationProblemCode.LimitExceeded);
		animation.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
	public void TooLongACycleMakesTheDiagramStill()
	{
		var mermaid = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationDuration = TimeSpan.FromSeconds(10) } });
		var animation = Animate("tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 1 }, { at: 11s, value: 0 }]", Flowchart, mermaid);
		animation.Problems.Single().Code.Should().Be(AnimationProblemCode.LimitExceeded);
		animation.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
	public void ProblemsAreInSourceOrder()
	{
		var animation = Animate(
			"tracks:\n  - id: a\n    target: X\n    opacity: [{ at: b.end, value: 1 }]\n  - id: b\n    target: Y\n    opacity: [{ at: a.end, value: 1 }]",
			Flowchart);
		animation.Problems.Select(p => p.Line).Should().Equal(animation.Problems.Select(p => p.Line).Order());
	}

	[VerifyTest]
	public void AProblemBecomesADiagnosticWithItsCode()
	{
		var problem = new AnimationProblem(AnimationProblemCode.UnknownTarget, DiagnosticSeverity.Error, "unknown target 'e7'", 4, 15, 2, "tracks[0].target", "e2");
		var diagnostic = problem.ToDiagnostic();
		diagnostic.Code.Should().Be("STM-A001");
		diagnostic.ToString().Should().Be("4:15: error STM-A001: unknown target 'e7' (did you mean 'e2'?)");
	}

	[VerifyTest]
	public void EachCodeHasItsName()
	{
		var names = Enum.GetValues<AnimationProblemCode>().Select(code => new AnimationProblem(code, DiagnosticSeverity.Error, "", 0, 0, 0, null, null).CodeName);
		names.Should().Equal(new[] { "STM-A001", "STM-A002", "STM-A003", "STM-A004", "STM-A005", "STM-A006", "STM-A007", "STM-A008" });
	}
}
