using SplashTheMusical.Animations;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// <c>walk</c> on a type with links shows the diagram as the request reaches it, and <c>reveal: false</c> keeps the
/// whole diagram on screen and only travels each link.
/// </summary>
public class AnimationWalkRevealTests
{
	private const string Login = """
		flowchart LR
		  Client[Browser] e1@-->|POST /login| API[API gateway]
		  API e2@-->|check password| Auth[Auth service]
		  Auth e3@-->|SELECT user| DB[(Users DB)]
		  DB e4@-.->|user row| Auth
		  Auth e5@-.->|token| API
		  API e6@-.->|200 OK| Client
		""";

	private const string LoginSteps = """
		steps:
		  - show: [Client]
		  - travel: e1
		    show: [API, e1]
		  - travel: e2
		    show: [Auth, e2]
		  - travel: e3
		    show: [DB, e3]
		  - travel: e4
		    show: [e4]
		  - travel: e5
		    show: [e5]
		  - travel: e6
		    show: [e6]
		""";

	[VerifyTest]
	public void WalkOnTheLoginFlowchartExpandsAsItsSevenWrittenSteps()
	{
		var walk = Animate("walk", Login);
		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Steps.Skip(1).Select(s => s.Label).Should().Equal(["POST /login", "check password", "SELECT user", "user row", "token", "200 OK"]);

		var expanded = Mermaid.Default.ExpandAnimation(Source("walk", Login));
		expanded.Should().Be(Mermaid.Default.ExpandAnimation(Source(LoginSteps, Login)));
		expanded.Should().Contain("  intro: 1s\n");
	}

	[VerifyTest]
	public void ALoopsSecondPassStartsWithTheBrowserOnScreenAndTheRestHidden()
	{
		var walk = Animate("walk", Login);

		walk.Loop.Should().BeTrue();
		walk.Intro.Should().Be(Seconds(1));
		var opacity = walk.Tracks.Where(t => t.Property == AnimationProperty.Opacity).ToDictionary(t => t.Target, t => OpacityAt(t, walk.Intro));
		VerifyEquivalent(opacity.Keys.ToHashSet(), new[] { "Client", "API", "Auth", "DB", "e1", "e2", "e3", "e4", "e5", "e6" }.ToHashSet());
		opacity.Where(p => p.Value > 0).Select(p => p.Key).Should().Equal(["Client"]);
		walk.Tracks.Where(t => t.Travel is not null).Min(t => t.Travel!.Begin).Should().Be(walk.Intro);
	}

	[VerifyTest]
	public void RevealFalseKeepsTheDiagramOnScreenAndOnlyTravelsEachLink()
	{
		var walk = Animate("preset: walk\nreveal: false", Login);

		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Tracks.Select(t => (t.Target, t.Property, t.Travel?.Dot is not null)).Should().Equal(
			Enumerable.Range(1, 6).Select(i => ($"e{i}", AnimationProperty.Travel, true)));
		walk.Intro.Should().Be(TimeSpan.Zero);
		Mermaid.Default.ExpandAnimation(Source("preset: walk\nreveal: false", Login)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("steps:\n" + string.Join('\n', Enumerable.Range(1, 6).Select(i => $"  - travel: e{i}")), Login)));
	}

	[VerifyTest]
	public void AGroupComesWithItsFirstMemberAndANodeNoLinkTouchesIsOnScreenFromTheStart()
	{
		const string body = """
			flowchart LR
			  subgraph S[Backend]
			    B
			    C
			  end
			  subgraph T[Store]
			    E
			    F
			  end
			  A --> B
			  B --> C
			  A --> E
			  D
			""";

		Animate("walk", body).Problems.Should().BeEmpty();
		Mermaid.Default.ExpandAnimation(Source("walk", body)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("steps:\n  - show: [A]\n  - travel: A-->B\n    show: [B, S, A-->B]\n  - travel: B-->C\n    show: [C, B-->C]\n  - travel: A-->E\n    show: [E, A-->E]", body)));
	}

	private const string Release = """
		flowchart LR
		  subgraph ci [Continuous integration]
		    push([Push to main]) --> build[Build and unit tests]
		    build --> scan[Security scan]
		  end
		  subgraph cd [Delivery]
		    stage[Deploy to staging] --> smoke{Smoke tests pass?}
		    smoke -->|yes| prod[Deploy to production]
		    smoke -->|no| rollback[Roll back]
		  end
		  scan -->|image signed| stage
		  prod --> notify([Tell the team])
		""";

	[VerifyTest]
	public void ALinkWaitsUntilItsSourceIsOnScreenSoASubgraphIsReachedByTheLinkIntoIt()
	{
		Animate("auto", Release).Problems.Should().BeEmpty();
		Mermaid.Default.ExpandAnimation(Source("auto", Release)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("""
				steps:
				  - show: [push, ci]
				  - travel: push-->build
				    show: [build, push-->build]
				  - travel: build-->scan
				    show: [scan, build-->scan]
				  - travel: scan-->stage
				    show: [stage, cd, scan-->stage]
				  - travel: stage-->smoke
				    show: [smoke, stage-->smoke]
				  - travel: smoke-->prod
				    show: [prod, smoke-->prod]
				  - travel: smoke-->rollback
				    show: [rollback, smoke-->rollback]
				  - travel: prod-->notify
				    show: [notify, prod-->notify]
				""", Release)));

		var links = new[] { "push-->build", "build-->scan", "scan-->stage", "stage-->smoke", "smoke-->prod", "smoke-->rollback", "prod-->notify" };
		Mermaid.Default.ExpandAnimation(Source("preset: walk\nreveal: false", Release)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("steps:\n" + string.Join('\n', links.Select(l => $"  - travel: {l}")), Release)));
	}

	[VerifyTest]
	public void AWalkStartsAtTheFirstRootWhenTheFirstLinkLeavesANodeAnotherLinkEnters()
	{
		const string body = "flowchart LR\n  B --> C\n  A --> B\n";

		Mermaid.Default.ExpandAnimation(Source("walk", body)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("steps:\n  - show: [A]\n  - travel: A-->B\n    show: [B, A-->B]\n  - travel: B-->C\n    show: [C, B-->C]", body)));
	}

	[VerifyTest]
	public void ParallelLinksWithoutAnIdTravelTogetherAndALaterLinkShowsBothNewEnds()
	{
		const string body = "flowchart LR\n  A --> B\n  A --> B\n  C --> D\n";

		Mermaid.Default.ExpandAnimation(Source("walk", body)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("steps:\n  - show: [A]\n  - travel: A-->B\n    show: [B, A-->B]\n  - travel: C-->D\n    show: [C, D, C-->D]", body)));
	}

	[VerifyTest]
	public void WithAPathTheStepsAreItsHopsAndAReplyRunsBackwards()
	{
		const string body = "flowchart LR\n  A e1@--> B\n  B e2@--> C\n  D --> A\n";

		var walk = Animate("preset: walk\npath: [A, B, A]", body);
		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Tracks.Where(t => t.Travel is not null).Select(t => t.Reversed.Count > 0).Should().Equal([false, true]);
		Mermaid.Default.ExpandAnimation(Source("preset: walk\npath: [A, B, A]", body)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("steps:\n  - show: [A]\n  - travel: e1\n    show: [B, e1]\n  - travel: B-->A\n    show: [e1]", body)));
	}

	[VerifyTest]
	public void OnlyRevealsTheLinksAndNodesItNames()
	{
		Mermaid.Default.ExpandAnimation(Source("preset: walk\nonly: [Client, API, e1, e6]", Login)).Should().Be(
			Mermaid.Default.ExpandAnimation(Source("steps:\n  - show: [Client]\n  - travel: e1\n    show: [API, e1]\n  - travel: e6\n    show: [e6]", Login)));
	}

	[VerifyTest]
	public void RevealFalseOnASequenceDiagramRunsADotAlongEachMessageInPlaceOfDrawingIt()
	{
		const string body = "sequenceDiagram\n  Alice->>Bob: Hello\n  Note right of Bob: Thinks\n  Bob-->>Alice: Hi\n";

		var walk = Animate("preset: walk\nreveal: false", body);
		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Tracks.Select(t => (t.Target, t.Property, t.Travel?.Link)).Should().Equal([("msg:1", AnimationProperty.Travel, null), ("msg:2", AnimationProperty.Travel, (AnimationLinkChange?)null)]);
		Animate("walk", body).Tracks.Where(t => t.Travel is not null).Select(t => t.Travel!.Link).Distinct().Should().Equal([AnimationLinkChange.Draw]);

		var path = Animate("preset: walk\npath: [Alice, Bob]\nreveal: false", body);
		path.Problems.Should().BeEmpty($"{string.Join('\n', path.Problems)}");
		path.Tracks.Where(t => t.Travel is not null).Select(t => t.Travel!.Link).Should().Equal([(AnimationLinkChange?)null]);
	}

	[VerifyTest]
	public void RevealWhereWalkTravelsNoLinksOrOnAnotherPresetIsAProblem()
	{
		const string state = "stateDiagram-v2\n  [*] --> Idle\n  Idle --> Busy\n";
		var walk = Animate("preset: walk\nreveal: false", state);
		var problem = walk.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be("walk on a state diagram travels no links, so 'reveal' does not apply: remove it");
		walk.Tracks.Should().NotBeEmpty();

		var build = Animate("preset: build\nreveal: false", Login).Problems.Single();
		build.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		build.Message.Should().Be("'reveal' applies only to walk: remove it, or write preset: walk");

		var word = Animate("preset: walk\nreveal: yes", Login).Problems.Single();
		word.Code.Should().Be(AnimationProblemCode.InvalidValue);
		word.Message.Should().Be("write reveal: true or reveal: false");

		var alone = Animate("reveal: false\nsteps:\n  - travel: e1", Login).Problems.Single();
		alone.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		alone.Message.Should().Contain("'reveal' applies only to a preset");
	}

	/// <summary>The value of an opacity track at <paramref name="at"/>, the first keyframe's before it.</summary>
	private static double OpacityAt(AnimationTrack track, TimeSpan at)
	{
		var value = track.Keyframes[0].Value;
		foreach (var keyframe in track.Keyframes.Where(k => k.At <= at))
		{
			value = keyframe.Value;
		}

		return ((AnimationNumber)value).Value;
	}
}
