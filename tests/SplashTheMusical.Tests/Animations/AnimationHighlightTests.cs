using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The block's <c>highlights</c> of docs/animation.md: <c>node</c>, <c>path</c> and <c>flow</c> on a flowchart and a
/// sequence diagram, in whole cycles over the loop, left alone by the steps, in both outputs and in <c>FrameAt</c>.
/// </summary>
public class AnimationHighlightTests
{
	private const string Cluster = """
		flowchart LR
		  Client --> Balancer
		  Balancer --> API1[API 1]
		  Balancer --> API2[API 2]
		  API1 --> DB
		  API2 --> DB
		""";

	private const string Highlights = """
		highlights:
		  - flow: Client -> Balancer -> API 1 -> DB
		  - node: API 2
		    as: fail
		  - path: Client -> Balancer -> API 1
		    as: ok
		""";

	private const string Sequence = """
		sequenceDiagram
		  participant C as Client
		  participant S as Server
		  C->>S: Hello
		  S-->>C: Hi
		""";

	[Test]
	public void HighlightsAloneLoopFourSecondsWithoutAHold()
	{
		var animation = Animate(Highlights, Cluster);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Loop.Should().BeTrue();
		animation.Hold.Should().Be(TimeSpan.Zero);
		animation.Intro.Should().Be(TimeSpan.Zero);
		animation.Duration.Should().Be(Seconds(4));
		Steps(animation, "0-4 Step 1");
		Tracks(
			animation,
			"Client-->Balancer dash 0s=[9 5]@0, 4s=[9 5]@-182",
			"Balancer-->API1 dash 0s=[9 5]@0, 4s=[9 5]@-182",
			"API1-->DB dash 0s=[9 5]@0, 4s=[9 5]@-182",
			"API2 role 0s=fail",
			"API2 scale 0s=1, 1s=1.05/ease-in-out, 2s=1/ease-in-out, 3s=1.05/ease-in-out, 4s=1/ease-in-out",
			"Client-->Balancer role 0s=ok",
			"Balancer-->API1 role 0s=ok",
			"Client-->Balancer travel 0s+1s until 2s",
			"Balancer-->API1 travel 1s+1s until 2s",
			"Client-->Balancer travel 2s+1s until 4s",
			"Balancer-->API1 travel 3s+1s until 4s");
	}

	[Test]
	public void ANodeOrPathWithoutARoleTakesTheAccentAndAFlowNone()
	{
		var animation = Animate("highlights:\n  - node: Client\n  - path: API 1 -> DB\n  - flow: API 2 -> DB", Cluster);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		var roles = animation.Tracks.Where(t => t.Property == AnimationProperty.Role).ToList();
		roles.Should().HaveCount(2);
		roles.TrueForAll(t => t.Keyframes.Single().Value == new AnimationRoleValue(AnimationRole.Info)).Should().BeTrue();
		roles.Select(t => t.Target).Should().Equal(new[] { "Client", "API1-->DB" });
	}

	[Test]
	public void HighlightsMoveInWholeCyclesFromTheIntroToTheEnd()
	{
		// The first step only shows, so it is the intro, and the loop is the 2.5 s after it.
		var animation = Animate(
			"stepDuration: 0.5s\nsteps:\n  - show: [Client]\n  - travel: Client -> Balancer\n    label: In\n  - travel: Balancer -> API 1\n  - travel: API 1 -> DB\n  - travel: API 2 -> DB\n  - travel: Balancer -> API 2\nhighlights:\n  - node: DB\n  - flow: Balancer -> API 2",
			Cluster);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Intro.Should().Be(Seconds(0.5));
		animation.Duration.Should().Be(Seconds(3));
		var scale = animation.Tracks.Single(t => t.Property == AnimationProperty.Scale);
		scale.Keyframes[0].At.Should().Be(Seconds(0.5));
		scale.Keyframes[^1].At.Should().Be(Seconds(3));
		(scale.Keyframes[0].Value == scale.Keyframes[^1].Value).Should().BeTrue();

		// 2.5 s rounds to one breath of 2.5 s.
		scale.Keyframes.Should().HaveCount(3);
		scale.Keyframes[1].At.Should().Be(Seconds(1.75));
		var dash = animation.Tracks.Single(t => t.Property == AnimationProperty.Dash);
		var moved = ((AnimationDash)dash.Keyframes[^1].Value).Offset - ((AnimationDash)dash.Keyframes[0].Value).Offset;
		dash.Keyframes[0].At.Should().Be(Seconds(0.5));
		dash.Keyframes[^1].At.Should().Be(Seconds(3));
		(moved % 14 == 0).Should().BeTrue($"{moved}");
		(moved < 0).Should().BeTrue($"{moved}");
	}

	[Test]
	public void TheStepsLeaveAHighlightAlone()
	{
		var animation = Animate(
			"steps:\n  - highlight: API 2\n    flow: Balancer -> API 2\n  - travel: Balancer -> API 1\n    mark: { Balancer -> API 1: warn }\nhighlights:\n  - node: API 2\n  - flow: Balancer -> API 2\n  - path: Balancer -> API 1",
			Cluster);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");

		// The highlight's scale, dash and role replace the steps' on the same elements.
		animation.Tracks.Count(t => t.Target == "API2" && t.Property == AnimationProperty.Scale).Should().Be(1);
		(animation.Tracks.Single(t => t.Target == "API2" && t.Property == AnimationProperty.Scale).Keyframes[1].Value == new AnimationNumber(AnimationReader.HighlightBreath)).Should().BeTrue();
		animation.Tracks.Count(t => t.Property == AnimationProperty.Dash).Should().Be(1);
		var role = animation.Tracks.Single(t => t.Property == AnimationProperty.Role && t.Target == "Balancer-->API1");
		(role.Keyframes.Single().Value == new AnimationRoleValue(AnimationRole.Info)).Should().BeTrue();

		// The story's travel with its dot still runs beside the sheen.
		animation.Tracks.Count(t => t.Travel is { Dot: not null }).Should().Be(1);
		animation.Tracks.Count(t => t.Travel is { Dot: null }).Should().Be(1);
		Steps(animation, "0-1 API 2", "1-2 Balancer → API 1 Balancer>API1");
	}

	[Test]
	public void ASequenceDiagramHighlightsParticipantsAndMessages()
	{
		var animation = Animate("highlights:\n  - node: Server\n    as: warn\n  - path: Client -> Server\n  - flow: Client -> Server -> Client", Sequence);

		// A participant takes the ring without the breath.
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Tracks(
			animation,
			"S role 0s=warn",
			"msg:1 role 0s=info",
			"msg:1 travel 0s+2s until 2s",
			"msg:1 travel 2s+2s until 4s",
			"msg:1 dash 0s=[9 5]@0, 4s=[9 5]@-182",
			"msg:2 dash 0s=[9 5]@0, 4s=[9 5]@-182");
	}

	[Test]
	public void AFlowOfAReplyMarchesBackwards()
	{
		var animation = Animate("highlights:\n  - flow: DB -> API 1", Cluster);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Tracks(animation, "DB-->API1 dash 0s=[9 5]@0, 4s=[9 5]@182");
	}

	[Test]
	public void AHighlightTakesTheBlocksDurationAsItsLoop()
	{
		var animation = Animate("duration: 6s\nhighlights:\n  - node: DB", Cluster);

		animation.Duration.Should().Be(Seconds(6));
		Tracks(animation, "DB role 0s=info", "DB scale 0s=1, 1s=1.05/ease-in-out, 2s=1/ease-in-out, 3s=1.05/ease-in-out, 4s=1/ease-in-out, 5s=1.05/ease-in-out, 6s=1/ease-in-out");
	}

	[Test]
	public void ABlocksOwnTrackReplacesAHighlight()
	{
		var animation = Animate("highlights:\n  - node: DB\ntracks:\n  - target: DB\n    scale:\n      - { at: 0s, value: 1 }\n      - { at: 4s, value: 2 }", Cluster);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		(animation.Tracks.Single(t => t.Property == AnimationProperty.Scale).Keyframes[^1].Value == new AnimationNumber(2)).Should().BeTrue();
	}

	[Test]
	public void EachEndingLoopsTheHighlightsOverItsOwnSteps()
	{
		var animation = Animate(
			"steps:\n  - travel: Client -> Balancer\nendings:\n  - name: short\n    steps:\n      - travel: Balancer -> API 1\n  - name: long\n    steps:\n      - travel: Balancer -> API 2\n      - travel: API 2 -> DB\n      - travel: DB -> API 1\nhighlights:\n  - node: DB",
			Cluster);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		var ends = animation.Endings.Select(e => e.Animation.Tracks.Single(t => t.Property == AnimationProperty.Scale).Keyframes[^1].At).ToList();
		ends.Should().Equal(new[] { Seconds(2), Seconds(4) });
	}

	[Test]
	public void AHighlightThatNamesNothingOrNoNodeIsAProblem()
	{
		var animation = Animate("highlights:\n  - node: Billing\n  - node: Client -> Balancer\n  - biggest: true\n  - flow: Client -> Balancer\n    colour: red\n  - path: DB\n  - flow: Client -> Balancer\n    node: DB\n  - Client", Cluster);

		var codes = animation.Problems.Select(p => p.Code).ToList();
		codes.Should().Equal(
			new[]
			{
				AnimationProblemCode.UnknownTarget,
				AnimationProblemCode.PropertyNotApplicable,
				AnimationProblemCode.PropertyNotApplicable,
				AnimationProblemCode.InvalidValue,
				AnimationProblemCode.PropertyNotApplicable,
				AnimationProblemCode.InvalidValue,
				AnimationProblemCode.InvalidValue,
			},
			$"{string.Join('\n', animation.Problems)}");
		animation.Problems[2].Message.Should().Contain("biggest");
		animation.Problems[3].Suggestion.Should().BeNull();
		animation.Problems[3].Path.Should().Be("highlights[3].colour");

		// The valid parts still play: the dash of the fourth highlight and of the sixth's flow.
		animation.Tracks.Count(t => t.Property == AnimationProperty.Dash).Should().Be(1);
	}

	[Test]
	public void HighlightsThatAreNotAListAreAProblem()
	{
		var animation = Animate("highlights: API 1", Cluster);

		animation.Problems.Should().HaveCount(1);
		animation.Problems[0].Code.Should().Be(AnimationProblemCode.InvalidValue);
	}

	[Test]
	public void TheExpansionWritesTheHighlightsAsTracksThatReadTheSame()
	{
		foreach (var (block, body) in new[] { (Highlights, Cluster), ("steps:\n  - show: [Client]\n  - travel: Client -> Balancer\nhighlights:\n  - path: Client -> Balancer -> API 1", Cluster), ("highlights:\n  - flow: Client -> Server -> Client", Sequence) })
		{
			var source = Source(block, body);
			var expanded = Mermaid.Default.ExpandAnimation(source);
			var animation = Mermaid.Default.Parse(source).Animation!;
			var again = Mermaid.Default.Parse(expanded).Animation!;

			expanded.Should().NotContain("highlights", expanded);
			again.Problems.Should().BeEmpty($"{string.Join('\n', again.Problems)}");
			again.Hold.Should().Be(animation.Hold, expanded);
			again.Intro.Should().Be(animation.Intro, expanded);
			again.Duration.Should().Be(animation.Duration, expanded);
			again.Steps.Should().Equal(animation.Steps, expanded);
			again.Tracks.Select(Line).Should().Equal(animation.Tracks.Select(Line).ToList(), expanded);
		}
	}

	[Test]
	public void TheStylesheetOutputLoopsEachHighlightBackToItsStart()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source(Highlights, Cluster), new RenderOptions { SvgId = "lit" }));
		var style = XDocument.Parse(svg).Root!.Elements().Single(e => e.Name.LocalName == "style").Value;

		// The node's breath and each edge's dashes run the whole cycle of 4 s.
		(style.Contains("scale:1.05", StringComparison.Ordinal) || style.Contains("scale: 1.05", StringComparison.Ordinal)).Should().BeTrue(style);
		(style.Contains("stroke-dashoffset:-182", StringComparison.Ordinal) || style.Contains("stroke-dashoffset: -182", StringComparison.Ordinal)).Should().BeTrue(style);
		(style.Contains("@media (prefers-reduced-motion: reduce)", StringComparison.Ordinal) || style.Contains("@media (prefers-reduced-motion:reduce)", StringComparison.Ordinal)).Should().BeTrue(style);
		svg.Should().Contain("stm-state-mark");
		svg.Should().Contain("stm-state-link");
		var metadata = JsonDocument.Parse(XDocument.Parse(svg).Root!.Elements().Single(e => e.Name.LocalName == "metadata").Value).RootElement;
		metadata.GetProperty("duration").GetDouble().Should().Be(4);
		metadata.GetProperty("hold").GetDouble().Should().Be(0);
		metadata.GetProperty("loop").GetBoolean().Should().BeTrue();
	}

	[Test]
	[Arguments("flowchart")]
	[Arguments("sequence")]
	public void TheLayersRepeatEachCycleAndEndWhereTheLoopStarts(string type)
	{
		var (block, body) = type == "flowchart"
			? ("highlights:\n  - node: API 2\n    as: fail\n  - path: Client -> Balancer -> API 1", Cluster)
			: ("highlights:\n  - node: Server\n  - path: Client -> Server", Sequence);
		var animated = Mermaid.Default.Render(Source(block, body)).Animation!;

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		foreach (var t in new[] { 0.25, 0.5, 1, 1.5, 2 })
		{
			animated.FrameAt(Seconds(t)).Should().Be(animated.FrameAt(Seconds(t + 2)), $"{t}");
		}

		// The breath is at rest where the loop starts and where it ends, with the role's ring drawn in both.
		var still = Mermaid.Default.Parse(Source(block, body)).Animation!;
		still.Tracks.Where(t => t.Property == AnimationProperty.Scale).All(t => t.Keyframes[0].Value == t.Keyframes[^1].Value).Should().BeTrue();
		animated.FrameAt(Seconds(0)).Should().NotContain("stroke-width=\"4\" stroke-opacity=\"0.6\"");
	}

	[Test]
	public void AFlowHighlightsDashesEndOnAWholePattern()
	{
		var animated = Mermaid.Default.Render(Source("highlights:\n  - flow: Client -> Balancer\n  - node: DB", Cluster)).Animation!;
		var manifest = JsonDocument.Parse(animated.Manifest!).RootElement;
		var dash = manifest.GetProperty("tracks").EnumerateArray().Single(t => t.GetProperty("property").GetString() == "dash");
		var keys = dash.GetProperty("keys").EnumerateArray().ToList();

		keys[^1].GetProperty("t").GetDouble().Should().Be(4);
		(keys[^1].GetProperty("v").GetProperty("offset").GetDouble() % 14).Should().Be(0);

		// The node's breath is at rest at 0 and at the end, so those frames differ only in the dashes' offset.
		var start = animated.FrameAt(Seconds(0));
		var end = animated.FrameAt(Seconds(4));
		start.Replace("stroke-dashoffset=\"0\"", "", StringComparison.Ordinal).Should().Be(end.Replace("stroke-dashoffset=\"-182\"", "", StringComparison.Ordinal), $"{start}\n{end}");
	}

	private static string Line(AnimationTrack track) =>
		$"{track.Target} {track.Property} {string.Join(',', track.Elements)} {track.Travel} {string.Join(',', track.Keyframes)}";
}
