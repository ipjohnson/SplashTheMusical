using SplashTheMusical.Animations;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The preset <c>point</c> with named targets, as docs/animation.md's presets give it: <c>only</c> rings nodes and
/// lights links, <c>path</c> lights a route with a sheen, <c>as</c> gives the role, and a type with nothing to pick
/// asks for a target.
/// </summary>
public class AnimationPointTests
{
	private const string Orders = """
		flowchart LR
		  Client --> Balancer
		  Balancer --> API1[API 1]
		  Balancer --> API2[API 2]
		  API1 --> DB[(Orders DB)]
		  API2 --> DB
		""";

	private const string Pets = """
		pie title Pets adopted by volunteers
		  "Dogs" : 386
		  "Cats" : 85
		  "Rats" : 15
		""";

	[VerifyTest]
	public void OnlyRingsTheNodeInTheRolesColourForTheWholeAnimation()
	{
		var animation = Animate("preset: point\nonly: [Orders DB]\nas: fail", Orders);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Hold.Should().Be(TimeSpan.Zero);
		Steps(animation, "0-4 Orders DB");
		Tracks(
			animation,
			"DB role 0s=fail",
			"DB scale 0s=1, 1s=1.05/ease-in-out, 2s=1/ease-in-out, 3s=1.05/ease-in-out, 4s=1/ease-in-out");
	}

	[VerifyTest]
	public void OnlyLightsALinkAsAPathDoes()
	{
		var animation = Animate("preset: point\nonly: [API1-->DB, Client]", Orders);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Tracks(
			animation,
			"API1-->DB role 0s=info",
			"API1-->DB travel 0s+2s until 2s",
			"API1-->DB travel 2s+2s until 4s",
			"Client role 0s=info",
			"Client scale 0s=1, 1s=1.05/ease-in-out, 2s=1/ease-in-out, 3s=1.05/ease-in-out, 4s=1/ease-in-out");
	}

	[VerifyTest]
	public void PathLightsTheRoutesLinksAndRunsASheenAlongThem()
	{
		var animation = Animate("preset: point\npath: Balancer -> API 1 -> Orders DB\nas: warn", Orders);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-4 Balancer → Orders DB");
		Tracks(
			animation,
			"Balancer-->API1 role 0s=warn",
			"API1-->DB role 0s=warn",
			"Balancer-->API1 travel 0s+1s until 2s",
			"API1-->DB travel 1s+1s until 2s",
			"Balancer-->API1 travel 2s+1s until 4s",
			"API1-->DB travel 3s+1s until 4s");
	}

	[VerifyTest]
	public void APathOfNamesLightsTheSameRoute()
	{
		var route = Animate("preset: point\npath: Balancer -> API 1 -> Orders DB", Orders);
		var names = Animate("preset: point\npath: [Balancer, API 1, Orders DB]", Orders);

		names.Problems.Should().BeEmpty($"{string.Join('\n', names.Problems)}");
		Lines(names).Should().Equal(Lines(route));
	}

	[VerifyTest]
	public void ATargetThatNamesNothingIsReportedAtItsPlace()
	{
		var animation = Animate("preset: point\nonly: [Orders DB, Ordrs]", Orders);

		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		problem.Path.Should().Be("only[1]");
		problem.Line.Should().Be(4);
		animation.Tracks.Select(t => t.Target).Distinct().Should().Equal(["DB"]);
	}

	[VerifyTest]
	public void PointWithoutATargetOnAFlowchartAsksForOneAndAnimatesNothing()
	{
		var word = Mermaid.Default.Parse("---\nanimation: point\n---\n" + Orders + "\n").Animation!;
		var map = Animate("preset: point\nas: fail", Orders);

		foreach (var animation in new[] { word, map })
		{
			var problem = animation.Problems.Single();
			problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
			problem.Severity.Should().Be(DiagnosticSeverity.Warning);
			problem.Message.Should().Be("the flowchart has nothing for the preset 'point' to pick, so it animates nothing: name a target with only, such as only: [API], or a route with path, such as path: Client -> API");
			animation.Tracks.Should().BeEmpty();
		}
	}

	[VerifyTest]
	public void OnAPiePointStillPullsTheBiggestSliceOut()
	{
		var animation = Mermaid.Default.Parse("---\nanimation: point\n---\n" + Pets + "\n").Animation!;

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-4 Dogs");
		animation.Tracks.Select(t => (t.Target, t.Property)).Should().Equal([("slice:1", AnimationProperty.Translate)]);
	}

	[VerifyTest]
	public void OnAPieAsDoesNotApplyBecauseTheSliceIsPulledOutAndOnlyReplacesThePick()
	{
		var role = Animate("preset: point\nas: ok", Pets);
		var problem = role.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be("a pie's slice is pulled out rather than ringed, so 'as' shows nothing on it: remove as");
		role.Tracks.Select(t => (t.Target, t.Property)).Should().Equal([("slice:1", AnimationProperty.Translate)]);

		var highlight = Animate("highlights:\n  - node: Rats\n    as: fail", Pets);
		var own = highlight.Problems.Single();
		own.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		own.Message.Should().Be("a pie's slice is pulled out rather than ringed, so 'as' shows nothing on it: remove as");
		highlight.Tracks.Select(t => (t.Target, t.Property)).Should().Equal([("slice:3", AnimationProperty.Translate)]);

		var marked = Animate("steps:\n  - mark: { Rats: fail }", Pets);
		marked.Problems.Should().BeEmpty($"{string.Join('\n', marked.Problems)}");
		marked.Tracks.Single(t => t.Property == AnimationProperty.Role).Keyframes[^1].Value.Should().Be(new AnimationRoleValue(AnimationRole.Fail));

		var named = Animate("preset: point\nonly: Rats", Pets);
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		Steps(named, "0-4 Rats");
		named.Tracks.Select(t => t.Target).Distinct().Should().Equal(["slice:3"]);
	}

	[VerifyTest]
	public void AsAppliesOnlyToAPoint()
	{
		var walk = Animate("preset: walk\nas: fail", Orders);
		var problem = walk.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be("'as' applies only to the preset point: write preset: point, or remove as");
		walk.Steps.Count.Should().BeGreaterThan(1);

		var bare = Animate("as: fail\nhighlights:\n  - node: Client", Orders);
		bare.Problems.Single().Message.Should().Be("'as' applies only to the preset point: write preset: point, or remove as");
		bare.Tracks.Single(t => t.Property == AnimationProperty.Role).Keyframes.Single().Value.Should().Be(new AnimationRoleValue(AnimationRole.Info));

		var wrong = Animate("preset: point\nonly: Client\nas: bad", Orders);
		wrong.Problems.Single().Message.Should().Be("'bad' is not a role of the preset point: write ok, fail, warn or info");
	}

	[VerifyTest]
	public void FromDoesNotApplyToAPoint()
	{
		var animation = Animate("preset: point\nonly: Client\nfrom: Balancer", Orders);

		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be("the preset 'point' has no order, so 'from' does not apply: remove it, or name what point rings with only");
		animation.Tracks.Select(t => t.Target).Distinct().Should().Equal(["Client"]);
	}

	[VerifyTest]
	public void ExpandWritesTheNamedHighlightsAsTracks()
	{
		var expanded = Mermaid.Default.ExpandAnimation(Source("preset: point\nonly: [Orders DB]\nas: fail", Orders));

		expanded.Should().Contain("\n  tracks:\n");
		Mermaid.Default.Parse(expanded).Animation!.Tracks.Select(t => t.Target).Distinct().Should().Equal(["DB"]);
	}
}
