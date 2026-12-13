using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The endings of docs/animation.md: several outcomes after shared steps, each a whole animation, their problems, their
/// expansion, the ending the stylesheet output plays and the manifest that carries them all.
/// </summary>
public class AnimationEndingTests
{
	internal const string Body = """
		flowchart LR
		  Client --> Balancer --> a1[API 1]
		  a1 --> DB
		  DB --> a1
		  a1 --> Balancer
		  Balancer --> Client
		""";

	internal const string Block = """
		steps:
		  - label: A request reaches API 1
		    travel: Client -> Balancer -> API 1 "GET /orders"
		endings:
		  - name: Happy path
		    as: ok
		    steps:
		      - travel: API 1 -> DB "query"
		      - travel: DB -> API 1 -> Balancer -> Client "200 OK"
		  - name: API 1 times out
		    as: fail
		    steps:
		      - highlight: API 1
		        label: API 1 hangs
		      - mark: { API 1: fail }
		        badge: { at: API 1, text: timeout, as: fail }
		""";

	private const string TimesOut = "API 1 times out";

	private static readonly string Endings = Source(Block, Body);

	[VerifyTest]
	public void EachEndingPlaysTheSharedStepsAndThenItsOwn()
	{
		var animation = Animate(Block, Body);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Endings.Select(e => $"{e.Name} {e.Role} {S(e.Begin)}").Should().Equal(new[] { "Happy path Ok 1", "API 1 times out Fail 1" });
		Labels(animation.Endings[0].Animation).Should().Equal(new[] { "A request reaches API 1", "query", "200 OK" });
		Labels(animation.Endings[1].Animation).Should().Equal(new[] { "A request reaches API 1", "API 1 hangs", "API 1" });
		animation.Endings[1].Animation.Tracks.Any(t => t.Property == AnimationProperty.Role).Should().BeTrue();
		animation.Endings[0].Animation.Tracks.Any(t => t.Property == AnimationProperty.Role).Should().BeFalse();
	}

	[VerifyTest]
	public void TheBlocksAnimationIsTheFirstEndings()
	{
		var animation = Animate(Block, Body);
		var first = animation.Endings[0].Animation;

		animation.Duration.Should().Be(first.Duration);
		animation.Intro.Should().Be(first.Intro);
		animation.Steps.Should().Equal(first.Steps);
		animation.Tracks.Should().Equal(first.Tracks);
		animation.Endings.All(e => e.Animation.Endings.Count == 0 && e.Animation.Problems.Count == 0).Should().BeTrue();
		Mermaid.Default.Parse(Source("steps:\n  - show: [Client]", Body)).Animation!.Endings.Should().BeEmpty();
	}

	[VerifyTest]
	public void EveryEndingNamesTheBlocksTokens()
	{
		var animation = Animate(
			"""
			tokens:
			  request: "order #42"
			steps:
			  - travel: Client -> Balancer
			endings:
			  - name: One
			    steps:
			      - travel: { route: Balancer -> API 1, token: request }
			  - name: Two
			    steps:
			      - travel: { route: Balancer -> API 1, token: request }
			""",
			Body);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Endings.All(e => e.Animation.Tracks.Any(t => t.Travel?.Token?.Text == "order #42")).Should().BeTrue();
	}

	[VerifyTest]
	public void AnEndingsStatesGoOnFromTheSharedSteps()
	{
		var animation = Animate(
			"""
			steps:
			  - count: { at: API 1, to: 10 }
			endings:
			  - name: More
			    steps:
			      - count: { at: API 1, to: 20 }
			  - name: Fewer
			    steps:
			      - count: { at: API 1, to: 5 }
			""",
			Body);

		foreach (var (ending, to) in animation.Endings.Zip(new[] { 20.0, 5.0 }))
		{
			var keys = ending.Animation.Tracks.Single(t => t.Property == AnimationProperty.Count).Keyframes;
			keys.Any(k => k.At == Seconds(1) && k.Value is AnimationCount { Value: 10 }).Should().BeTrue($"{ending.Name}: {string.Join(", ", keys)}");
			(keys[^1].Value is AnimationCount count && count.Value == to).Should().BeTrue($"{ending.Name}: {string.Join(", ", keys)}");
		}
	}

	[VerifyTest]
	public void TheBlocksTracksAndMarksAreSharedAndAnEndingsAreItsOwn()
	{
		var animation = Animate(
			"""
			tracks:
			  - target: Client
			    opacity: [{ at: 0s, value: 0 }, { at: 3s, value: 1 }]
			marks:
			  - { at: 1s, label: Shared }
			endings:
			  - name: One
			    marks:
			      - { at: 2s, label: Own }
			  - name: Two
			    tracks:
			      - target: DB
			        opacity: [{ at: 0s, value: 0 }, { at: 4s, value: 1 }]
			""",
			Body);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		var (one, two) = (animation.Endings[0], animation.Endings[1]);
		Spans(one.Animation).Should().Equal(new[] { "0-1 Shared", "1-2 Own", "2-3 Step 3" }, $"{string.Join('\n', Spans(one.Animation))}");
		Spans(two.Animation).Should().Equal(new[] { "0-1 Shared", "1-4 Step 2" }, $"{string.Join('\n', Spans(two.Animation))}");
		one.Begin.Should().Be(Seconds(1));
		two.Begin.Should().Be(Seconds(1));
		one.Animation.Tracks.Select(t => t.Target).Should().Equal(new[] { "Client" });
		two.Animation.Tracks.Select(t => t.Target).Should().Equal(new[] { "Client", "DB" });
	}

	[VerifyTest]
	public void AnEndingsStepsHaveNoPlaceAfterTheBlocksMarks()
	{
		var animation = Animate(
			"""
			tracks:
			  - target: Client
			    opacity: [{ at: 0s, value: 0 }, { at: 2s, value: 1 }]
			marks:
			  - { at: 2s, label: Client shows }
			endings:
			  - name: One
			    steps:
			      - label: Balancer shows
			        show: [Balancer]
			  - name: Two
			    steps:
			      - show: [DB]
			    tracks:
			      - target: DB
			        opacity: [{ at: 2s, value: 0 }, { at: 3s, value: 1 }]
			  - name: Three
			    steps:
			      - show: [DB]
			    marks:
			      - { at: 3s, label: DB shows }
			""",
			Body);

		var problems = animation.Problems.Select(p => $"{p.Path}: {p.Message}").ToList();
		problems.Should().Equal(new[]
		{
			"endings[0].steps: the block has marks, so the steps of the ending 'One' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks",
			"endings[1].steps: the block has marks, so the steps of the ending 'Two' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks",
			"endings[2].steps: the block has marks, so the steps of the ending 'Three' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks",
		}, $"{string.Join('\n', problems)}");
		animation.Problems.All(p => p.Line > 0).Should().BeTrue();
		animation.Endings.Select(e => e.Name).Should().Equal(new[] { "Two", "Three" });
		var (two, three) = (animation.Endings[0], animation.Endings[1]);
		Spans(two.Animation).Should().Equal(new[] { "0-2 Client shows", "2-3 Step 2" }, $"{string.Join('\n', Spans(two.Animation))}");
		two.Begin.Should().Be(Seconds(2));
		two.Animation.Tracks.Select(t => t.Target).Should().Equal(new[] { "Client", "DB" });
		Spans(three.Animation).Should().Equal(new[] { "0-2 Client shows", "2-3 DB shows" }, $"{string.Join('\n', Spans(three.Animation))}");
		three.Begin.Should().Be(Seconds(2));
		three.Animation.Tracks.Select(t => t.Target).Should().Equal(new[] { "Client" });
		Desc(Render(Source(
			"tracks:\n  - target: Client\n    opacity: [{ at: 0s, value: 0 }, { at: 2s, value: 1 }]\nmarks:\n  - { at: 2s, label: Client shows }\nendings:\n  - name: Three\n    marks:\n      - { at: 3s, label: DB shows }",
			Body))).Should().Be("1. Client shows\nEnding: Three\n2. DB shows");
	}

	[VerifyTest]
	public void TheIntroIsOnlyAmongTheSharedSteps()
	{
		var shared = Animate("steps:\n  - show: [Client]\nendings:\n  - name: One\n    steps:\n      - show: [Balancer]\n      - travel: Client -> Balancer", Body);
		var none = Animate("endings:\n  - name: One\n    steps:\n      - show: [Client]\n      - travel: Client -> Balancer", Body);

		shared.Intro.Should().Be(Seconds(1));
		shared.Endings[0].Begin.Should().Be(Seconds(1));
		none.Intro.Should().Be(TimeSpan.Zero);
		none.Endings[0].Begin.Should().Be(TimeSpan.Zero);
	}

	[VerifyTest]
	public void AProblemTheEndingsShareIsReportedOnce()
	{
		var animation = Animate(
			"""
			steps:
			  - travel: Client -> Nowhere
			endings:
			  - name: One
			    steps:
			      - show: [Missing]
			  - name: Two
			    steps:
			      - show: [Lost]
			""",
			Body);

		var problems = animation.Problems.Select(p => $"{p.Code} {p.Path}").ToList();
		problems.Should().HaveCount(3, $"{string.Join('\n', animation.Problems)}");
		problems.Distinct().Count().Should().Be(3, $"{string.Join('\n', animation.Problems)}");
		animation.Problems[0].Path!.Should().StartWith("steps[0]");
		animation.Problems[1].Path!.Should().StartWith("endings[0].steps[0]");
		animation.Problems[2].Path!.Should().StartWith("endings[1].steps[0]");
		animation.Problems.All(p => p.Code == AnimationProblemCode.UnknownTarget && p.Line > 0).Should().BeTrue();
	}

	[VerifyTest]
	public void AnEndingWithAProblemIsLeftOut()
	{
		var animation = Animate(
			"""
			steps:
			  - show: [Client]
			endings:
			  - name: Same
			    steps:
			      - show: [DB]
			  - name: Same
			    steps:
			      - show: [DB]
			  - steps:
			      - show: [DB]
			  - name: Empty
			  - name: Wrong
			    as: fial
			    stpes: []
			  - just a line
			""",
			Body);

		animation.Endings.Select(e => e.Name).Should().Equal(new[] { "Same" });
		var messages = animation.Problems.Select(p => $"{p.Path}: {p.Message}{(p.Suggestion is null ? "" : $" ({p.Suggestion})")}").ToList();
		messages.Should().Equal(new[]
		{
			"endings[1].name: two endings are named 'Same': give each its own name",
			"endings[2]: the ending has no name: write name: and what the ending shows, such as Happy path",
			"endings[3]: the ending 'Empty' has no steps: write steps: and the steps after the shared ones",
			"endings[4]: the ending 'Wrong' has no steps: write steps: and the steps after the shared ones",
			"endings[4].as: 'fial' is not a role of an ending: write ok, fail, warn or info (fail)",
			"endings[4].stpes: 'stpes' is not a key of an ending: write name, as, steps, tracks and marks (steps)",
			"endings[5]: an ending is a map with a name and its steps, such as - name: Happy path, not a string",
		}, $"{string.Join('\n', messages)}");
	}

	[VerifyTest]
	public void EndingsTakeNoPresetAndAreAList()
	{
		var preset = Animate("preset: walk\nendings:\n  - name: One\n    steps:\n      - show: [DB]", Body);
		var scalar = Animate("steps:\n  - show: [DB]\nendings: Happy path", Body);

		preset.Endings.Should().BeEmpty();
		preset.Problems.Single().Message.Should().StartWith("a block has a preset or endings, not both");
		scalar.Endings.Should().BeEmpty();
		scalar.Problems.Single().Message.Should().StartWith("write endings: and a list of endings");
		scalar.Steps.Should().HaveCount(1);
	}

	[VerifyTest]
	public void TheEndingsAreHeldToTheLimitsTogether()
	{
		// Each ending has the shared travel's two hops and one of its own.
		const string block = "steps:\n  - travel: Client -> Balancer -> API 1\nendings:\n  - name: One\n    steps:\n      - travel: API 1 -> DB\n  - name: Two\n    steps:\n      - travel: DB -> API 1";
		var fits = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 6 } });
		var over = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 5 } });

		var animation = Animate(block, Body, fits);
		var still = Animate(block, Body, over);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Endings.Should().HaveCount(2, $"{string.Join('\n', animation.Problems)}");
		still.Endings.Should().BeEmpty();
		still.Tracks.Should().BeEmpty();
		(still.Problems.Single() is { Code: AnimationProblemCode.LimitExceeded } problem
			&& problem.Message.StartsWith("the block's endings expand to 6 tracks", StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', still.Problems)}");
	}

	[VerifyTest]
	[Row(Block)]
	[Row("""
		tracks:
		  - target: Client
		    opacity: [{ at: 0s, value: 0 }, { at: 3s, value: 1 }]
		steps:
		  - show: [Balancer]
		endings:
		  - name: One
		    steps:
		      - travel: Client -> Balancer
		  - name: Two
		    tracks:
		      - target: DB
		        opacity: [{ at: 0s, value: 0 }, { at: 4s, value: 1 }]
		  - name: Three
		    marks:
		      - { at: 1.5s, label: Own }
		""")]
	public void TheExpansionGivesTheSameEndings(string block)
	{
		var source = Source(block, Body);
		var expanded = Mermaid.Default.ExpandAnimation(source);
		var original = Mermaid.Default.Parse(source).Animation!;
		var again = Mermaid.Default.Parse(expanded).Animation!;

		expanded.Should().NotContain("steps:", expanded);
		expanded.Should().Contain("endings:", expanded);
		again.Problems.Should().BeEmpty($"{string.Join('\n', again.Problems)}\n{expanded}");
		Describe(again).Should().Equal(Describe(original), $"{string.Join('\n', Describe(again))}\n---\n{string.Join('\n', Describe(original))}");
	}

	[VerifyTest]
	public void TheStylesheetOutputPlaysTheFirstEndingAndListsThemAll()
	{
		var metadata = Metadata(Render(Endings));

		metadata["ending"]!.GetValue<int>().Should().Be(0);
		metadata["steps"]!.AsArray().Select(s => s!["label"]!.GetValue<string>()).Should().Equal(new[] { "A request reaches API 1", "query", "200 OK" });
		metadata["endings"]!.ToJsonString().Should().Be("""[{"name":"Happy path","as":"ok","begin":1},{"name":"API 1 times out","as":"fail","begin":1}]""");
		Metadata(Render(Source("steps:\n  - show: [DB]", Body)))["endings"].Should().BeNull();
	}

	[VerifyTest]
	public void TheOptionsNameTheEndingThatPlays()
	{
		var first = Render(Endings);
		var svg = Render(Endings, new AnimationOptions { Ending = TimesOut });
		var metadata = Metadata(svg);

		metadata["ending"]!.GetValue<int>().Should().Be(1);
		metadata["steps"]!.AsArray().Select(s => s!["label"]!.GetValue<string>()).Should().Equal(new[] { "A request reaches API 1", "API 1 hangs", "API 1" });
		svg.Should().Contain(">timeout<");
		first.Should().NotContain(">timeout<");
		Desc(svg).Should().Be("1. A request reaches API 1\nEnding: API 1 times out\n2. API 1 hangs\n3. API 1");
	}

	[VerifyTest]
	public void AScreenReaderHearsTheEndingsNameBeforeItsSteps()
	{
		Desc(Render(Endings)).Should().Be("1. A request reaches API 1\nEnding: Happy path\n2. query\n3. 200 OK");
		Desc(Render(Source("endings:\n  - name: Alone\n    steps:\n      - show: [DB]", Body))).Should().Be("Ending: Alone\n1. DB");
	}

	[VerifyTest]
	public void AnEndingTheAnimationLacksPlaysTheFirstWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = Render(Endings, new AnimationOptions { Ending = "Sad path" }, diagnostics);
		var none = new List<MermaidDiagnostic>();
		Render(Source("steps:\n  - show: [DB]", Body), new AnimationOptions { Ending = "Sad path" }, none);

		Metadata(svg)["ending"]!.GetValue<int>().Should().Be(0);
		(diagnostics.Single() is { Severity: DiagnosticSeverity.Warning } warning
			&& warning.Message == "The animation has no ending named 'Sad path', so it plays 'Happy path'. Its endings are 'Happy path', 'API 1 times out'.").Should().BeTrue($"{string.Join('\n', diagnostics)}");
		none.Single().Message.Should().Be("The animation has no endings, so AnimationOptions.Ending 'Sad path' does not apply.", $"{string.Join('\n', none)}");
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void RenderWarnsOfAnEndingTheAnimationLacksOnce(bool attributes)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var rendered = Mermaid.Default.Render(Endings, new RenderOptions
		{
			Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet,
			Animation = new AnimationOptions { Ending = "Sad path" },
			Diagnostics = diagnostics,
		});

		rendered.IsAnimated.Should().BeTrue();
		NotNull(rendered.Animation).Endings.Should().HaveCount(2);
		diagnostics.Count(d => d.Message.StartsWith("The animation has no ending named 'Sad path'", StringComparison.Ordinal)).Should().Be(1, $"{string.Join('\n', diagnostics)}");
	}

	[VerifyTest]
	public void TheManifestPlaysOneEndingAndCarriesTheOthers()
	{
		var animated = Mermaid.Default.Render(Endings).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var root = manifest.RootElement;
		var other = animated.Endings[1].Svg!;

		(ManifestRules.Problems(animated.Manifest!, bundle: false) is { Count: 0 }).Should().BeTrue($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		(ManifestRules.Problems(animated.WriteBundle(), bundle: true) is { Count: 0 }).Should().BeTrue($"{string.Join('\n', ManifestRules.Problems(animated.WriteBundle(), bundle: true))}");
		(ManifestRules.Problems(other.Manifest!, bundle: false) is { Count: 0 }).Should().BeTrue($"{string.Join('\n', ManifestRules.Problems(other.Manifest!, bundle: false))}");
		root.GetProperty("ending").GetInt32().Should().Be(0);
		root.GetProperty("endings")[0].TryGetProperty("manifest", out _).Should().BeFalse();
		var nested = root.GetProperty("endings")[1].GetProperty("manifest");
		nested.GetProperty("svg").GetString().Should().Be("ending-1/base.svg");
		JsonNode.DeepEquals(JsonNode.Parse(nested.GetProperty("tracks").GetRawText()), JsonNode.Parse(other.Manifest!)!["tracks"]).Should().BeTrue();
		JsonNode.DeepEquals(JsonNode.Parse(nested.GetProperty("steps").GetRawText()), JsonNode.Parse(other.Manifest!)!["steps"]).Should().BeTrue();
		animated.Endings.Select(e => $"{e.Name} {e.Role} {S(e.Begin)}").Should().Equal(new[] { "Happy path Ok 1", "API 1 times out Fail 1" });
		animated.Endings[0].Svg.Should().BeSameAs(animated);
		ReferenceEquals(other.Endings, animated.Endings).Should().BeTrue();
		Labels(other.Animation!).Should().Equal(new[] { "A request reaches API 1", "API 1 hangs", "API 1" });
	}

	[VerifyTest]
	public void AnotherEndingsRenderIsTheRenderThatPlaysIt()
	{
		var first = Mermaid.Default.Render(Endings).Animation!;
		var chosen = Mermaid.Default.Render(Endings, new RenderOptions { Animation = new AnimationOptions { Ending = TimesOut } }).Animation!;
		var other = first.Endings[1].Svg!;

		JsonDocument.Parse(chosen.Manifest!).RootElement.GetProperty("ending").GetInt32().Should().Be(1);
		chosen.Base.Should().Be(other.Base);
		chosen.Layers.Should().Equal(other.Layers);
		chosen.FrameAtStep(2).Should().Be(other.FrameAtStep(2));
		chosen.Endings[1].Svg.Should().BeSameAs(chosen);
		chosen.Endings[0].Svg!.Base.Should().Be(first.Base);
		other.FrameAtStep(2).Should().Contain(">timeout<");
		SvgDocuments.Checked(other.FrameAtStep(2));
	}

	[VerifyTest]
	public void ADiagramWithoutEndingsHasNoEndingsMembers()
	{
		var animated = Mermaid.Default.Render(Source("steps:\n  - show: [DB]", Body)).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		animated.Endings.Should().BeEmpty();
		manifest.RootElement.TryGetProperty("ending", out _).Should().BeFalse();
		manifest.RootElement.TryGetProperty("endings", out _).Should().BeFalse();
	}

	private static string Render(string source, AnimationOptions? animation = null, List<MermaidDiagnostic>? diagnostics = null) =>
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Animation = animation, Diagnostics = diagnostics }));

	private static JsonNode Metadata(string svg) =>
		JsonNode.Parse(XDocument.Parse(svg).Root!.Elements().Single(e => e.Name.LocalName == "metadata").Value)!;

	private static string Desc(string svg) => XDocument.Parse(svg).Root!.Elements().Single(e => e.Name.LocalName == "desc").Value;

	private static List<string> Labels(DiagramAnimation animation) => [.. animation.Steps.Select(s => s.Label)];

	private static List<string> Spans(DiagramAnimation animation) => [.. animation.Steps.Select(s => $"{S(s.Begin)}-{S(s.End)} {s.Label}")];

	// Each ending's name, role, begin, steps and tracks, and the block's own.
	private static List<string> Describe(DiagramAnimation animation)
	{
		var lines = new List<string> { $"{S(animation.Duration)} {S(animation.Intro)} {animation.Loop} {S(animation.Hold)}" };
		foreach (var ending in animation.Endings)
		{
			lines.Add($"ending {ending.Name} {ending.Role} {S(ending.Begin)} {S(ending.Animation.Duration)} {S(ending.Animation.Intro)}");
			lines.AddRange(ending.Animation.Steps.Select(s => $"  {S(s.Begin)}-{S(s.End)} {s.Label} {s.From}>{s.To}"));
			lines.AddRange(ending.Animation.Tracks.Select(t =>
				$"  {string.Join(",", t.Elements.Select(e => e.Id))} {t.Property} {S(t.Begin)}-{S(t.End)} {string.Join(" ", t.Keyframes.Select(k => $"{S(k.At)}={k.Value}"))}"));
		}

		return lines;
	}

	private static string S(TimeSpan time) => time.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture);
}
