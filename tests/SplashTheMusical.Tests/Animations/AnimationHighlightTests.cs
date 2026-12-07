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

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Loop && animation.Hold == TimeSpan.Zero && animation.Intro == TimeSpan.Zero && animation.Duration == Seconds(4));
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

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		var roles = animation.Tracks.Where(t => t.Property == AnimationProperty.Role).ToList();
		Verify(() => roles.Count == 2);
		Verify(() => roles.TrueForAll(t => t.Keyframes.Single().Value == new AnimationRoleValue(AnimationRole.Info)));
		Verify(() => roles.Select(t => t.Target).SequenceEqual(["Client", "API1-->DB"]));
	}

	[Test]
	public void HighlightsMoveInWholeCyclesFromTheIntroToTheEnd()
	{
		// The first step only shows, so it is the intro, and the loop is the 2.5 s after it.
		var animation = Animate(
			"stepDuration: 0.5s\nsteps:\n  - show: [Client]\n  - travel: Client -> Balancer\n    label: In\n  - travel: Balancer -> API 1\n  - travel: API 1 -> DB\n  - travel: API 2 -> DB\n  - travel: Balancer -> API 2\nhighlights:\n  - node: DB\n  - flow: Balancer -> API 2",
			Cluster);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Intro == Seconds(0.5) && animation.Duration == Seconds(3));
		var scale = animation.Tracks.Single(t => t.Property == AnimationProperty.Scale);
		Verify(() => scale.Keyframes[0].At == Seconds(0.5) && scale.Keyframes[^1].At == Seconds(3));
		Verify(() => scale.Keyframes[0].Value == scale.Keyframes[^1].Value);

		// 2.5 s rounds to one breath of 2.5 s.
		Verify(() => scale.Keyframes.Count == 3 && scale.Keyframes[1].At == Seconds(1.75));
		var dash = animation.Tracks.Single(t => t.Property == AnimationProperty.Dash);
		var moved = ((AnimationDash)dash.Keyframes[^1].Value).Offset - ((AnimationDash)dash.Keyframes[0].Value).Offset;
		Verify(() => dash.Keyframes[0].At == Seconds(0.5) && dash.Keyframes[^1].At == Seconds(3));
		Verify(() => moved % 14 == 0 && moved < 0);
	}

	[Test]
	public void TheStepsLeaveAHighlightAlone()
	{
		var animation = Animate(
			"steps:\n  - highlight: API 2\n    flow: Balancer -> API 2\n  - travel: Balancer -> API 1\n    mark: { Balancer -> API 1: warn }\nhighlights:\n  - node: API 2\n  - flow: Balancer -> API 2\n  - path: Balancer -> API 1",
			Cluster);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");

		// The highlight's scale, dash and role replace the steps' on the same elements.
		Verify(() => animation.Tracks.Count(t => t.Target == "API2" && t.Property == AnimationProperty.Scale) == 1);
		Verify(() => animation.Tracks.Single(t => t.Target == "API2" && t.Property == AnimationProperty.Scale).Keyframes[1].Value == new AnimationNumber(AnimationReader.HighlightBreath));
		Verify(() => animation.Tracks.Count(t => t.Property == AnimationProperty.Dash) == 1);
		var role = animation.Tracks.Single(t => t.Property == AnimationProperty.Role && t.Target == "Balancer-->API1");
		Verify(() => role.Keyframes.Single().Value == new AnimationRoleValue(AnimationRole.Info));

		// The story's travel with its dot still runs beside the sheen.
		Verify(() => animation.Tracks.Count(t => t.Travel is { Dot: not null }) == 1);
		Verify(() => animation.Tracks.Count(t => t.Travel is { Dot: null }) == 1);
		Steps(animation, "0-1 API 2", "1-2 Balancer → API 1 Balancer>API1");
	}

	[Test]
	public void ASequenceDiagramHighlightsParticipantsAndMessages()
	{
		var animation = Animate("highlights:\n  - node: Server\n    as: warn\n  - path: Client -> Server\n  - flow: Client -> Server -> Client", Sequence);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Tracks(
			animation,
			"S role 0s=warn",
			"S scale 0s=1, 1s=1.05/ease-in-out, 2s=1/ease-in-out, 3s=1.05/ease-in-out, 4s=1/ease-in-out",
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

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Tracks(animation, "DB-->API1 dash 0s=[9 5]@0, 4s=[9 5]@182");
	}

	[Test]
	public void AHighlightTakesTheBlocksDurationAsItsLoop()
	{
		var animation = Animate("duration: 6s\nhighlights:\n  - node: DB", Cluster);

		Verify(() => animation.Duration == Seconds(6));
		Tracks(animation, "DB role 0s=info", "DB scale 0s=1, 1s=1.05/ease-in-out, 2s=1/ease-in-out, 3s=1.05/ease-in-out, 4s=1/ease-in-out, 5s=1.05/ease-in-out, 6s=1/ease-in-out");
	}

	[Test]
	public void ABlocksOwnTrackReplacesAHighlight()
	{
		var animation = Animate("highlights:\n  - node: DB\ntracks:\n  - target: DB\n    scale:\n      - { at: 0s, value: 1 }\n      - { at: 4s, value: 2 }", Cluster);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Tracks.Single(t => t.Property == AnimationProperty.Scale).Keyframes[^1].Value == new AnimationNumber(2));
	}

	[Test]
	public void EachEndingLoopsTheHighlightsOverItsOwnSteps()
	{
		var animation = Animate(
			"steps:\n  - travel: Client -> Balancer\nendings:\n  - name: short\n    steps:\n      - travel: Balancer -> API 1\n  - name: long\n    steps:\n      - travel: Balancer -> API 2\n      - travel: API 2 -> DB\n      - travel: DB -> API 1\nhighlights:\n  - node: DB",
			Cluster);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		var ends = animation.Endings.Select(e => e.Animation.Tracks.Single(t => t.Property == AnimationProperty.Scale).Keyframes[^1].At).ToList();
		Verify(() => ends.SequenceEqual([Seconds(2), Seconds(4)]));
	}

	[Test]
	public void AHighlightThatNamesNothingOrNoNodeIsAProblem()
	{
		var animation = Animate("highlights:\n  - node: Billing\n  - node: Client -> Balancer\n  - biggest: true\n  - flow: Client -> Balancer\n    colour: red\n  - path: DB\n  - flow: Client -> Balancer\n    node: DB\n  - Client", Cluster);

		var codes = animation.Problems.Select(p => p.Code).ToList();
		Verify(
			() => codes.SequenceEqual([
				AnimationProblemCode.UnknownTarget,
				AnimationProblemCode.PropertyNotApplicable,
				AnimationProblemCode.PropertyNotApplicable,
				AnimationProblemCode.InvalidValue,
				AnimationProblemCode.PropertyNotApplicable,
				AnimationProblemCode.InvalidValue,
				AnimationProblemCode.InvalidValue,
			]),
			$"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Problems[2].Message.Contains("biggest", StringComparison.Ordinal));
		Verify(() => animation.Problems[3].Suggestion is null && animation.Problems[3].Path == "highlights[3].colour");

		// The valid parts still play: the dash of the fourth highlight and of the sixth's flow.
		Verify(() => animation.Tracks.Count(t => t.Property == AnimationProperty.Dash) == 1);
	}

	[Test]
	public void HighlightsThatAreNotAListAreAProblem()
	{
		var animation = Animate("highlights: API 1", Cluster);

		Verify(() => animation.Problems.Single().Code == AnimationProblemCode.InvalidValue);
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

			Verify(() => !expanded.Contains("highlights", StringComparison.Ordinal), expanded);
			Verify(() => again.Problems.Count == 0, $"{string.Join('\n', again.Problems)}");
			Verify(() => again.Hold == animation.Hold && again.Intro == animation.Intro && again.Duration == animation.Duration, expanded);
			Verify(() => again.Steps.SequenceEqual(animation.Steps), expanded);
			Verify(() => again.Tracks.Select(Line).SequenceEqual(animation.Tracks.Select(Line)), expanded);
		}
	}

	[Test]
	public void TheStylesheetOutputLoopsEachHighlightBackToItsStart()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source(Highlights, Cluster), new RenderOptions { SvgId = "lit" }));
		var style = XDocument.Parse(svg).Root!.Elements().Single(e => e.Name.LocalName == "style").Value;

		// The node's breath and each edge's dashes run the whole cycle of 4 s.
		Verify(() => style.Contains("scale:1.05", StringComparison.Ordinal) || style.Contains("scale: 1.05", StringComparison.Ordinal), style);
		Verify(() => style.Contains("stroke-dashoffset:-182", StringComparison.Ordinal) || style.Contains("stroke-dashoffset: -182", StringComparison.Ordinal), style);
		Verify(() => style.Contains("@media (prefers-reduced-motion: reduce)", StringComparison.Ordinal) || style.Contains("@media (prefers-reduced-motion:reduce)", StringComparison.Ordinal), style);
		Verify(() => svg.Contains("stm-state-mark", StringComparison.Ordinal) && svg.Contains("stm-state-link", StringComparison.Ordinal));
		var metadata = JsonDocument.Parse(XDocument.Parse(svg).Root!.Elements().Single(e => e.Name.LocalName == "metadata").Value).RootElement;
		Verify(() => metadata.GetProperty("duration").GetDouble() == 4 && metadata.GetProperty("hold").GetDouble() == 0 && metadata.GetProperty("loop").GetBoolean());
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

		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
		foreach (var t in new[] { 0.25, 0.5, 1, 1.5, 2 })
		{
			Verify(() => animated.FrameAt(Seconds(t)) == animated.FrameAt(Seconds(t + 2)), $"{t}");
		}

		// The breath is at rest where the loop starts and where it ends, with the role's ring drawn in both.
		var still = Mermaid.Default.Parse(Source(block, body)).Animation!;
		Verify(() => still.Tracks.Where(t => t.Property == AnimationProperty.Scale).All(t => t.Keyframes[0].Value == t.Keyframes[^1].Value));
		Verify(() => animated.FrameAt(Seconds(0)).Contains("stroke-width=\"4\" stroke-opacity=\"0.6\"", StringComparison.Ordinal) == false);
	}

	[Test]
	public void AFlowHighlightsDashesEndOnAWholePattern()
	{
		var animated = Mermaid.Default.Render(Source("highlights:\n  - flow: Client -> Balancer\n  - node: DB", Cluster)).Animation!;
		var manifest = JsonDocument.Parse(animated.Manifest!).RootElement;
		var dash = manifest.GetProperty("tracks").EnumerateArray().Single(t => t.GetProperty("property").GetString() == "dash");
		var keys = dash.GetProperty("keys").EnumerateArray().ToList();

		Verify(() => keys[^1].GetProperty("t").GetDouble() == 4);
		Verify(() => keys[^1].GetProperty("v").GetProperty("offset").GetDouble() % 14 == 0);

		// The node's breath is at rest at 0 and at the end, so those frames differ only in the dashes' offset.
		var start = animated.FrameAt(Seconds(0));
		var end = animated.FrameAt(Seconds(4));
		Verify(() => start.Replace("stroke-dashoffset=\"0\"", "", StringComparison.Ordinal) == end.Replace("stroke-dashoffset=\"-182\"", "", StringComparison.Ordinal), $"{start}\n{end}");
	}

	private static string Line(AnimationTrack track) =>
		$"{track.Target} {track.Property} {string.Join(',', track.Elements)} {track.Travel} {string.Join(',', track.Keyframes)}";
}
