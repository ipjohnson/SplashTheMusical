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

	[Test]
	public void EachEndingPlaysTheSharedStepsAndThenItsOwn()
	{
		var animation = Animate(Block, Body);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Endings.Select(e => $"{e.Name} {e.Role} {S(e.Begin)}").SequenceEqual(new[] { "Happy path Ok 1", "API 1 times out Fail 1" }));
		Verify(() => Labels(animation.Endings[0].Animation).SequenceEqual(new[] { "A request reaches API 1", "query", "200 OK" }));
		Verify(() => Labels(animation.Endings[1].Animation).SequenceEqual(new[] { "A request reaches API 1", "API 1 hangs", "API 1" }));
		Verify(() => animation.Endings[1].Animation.Tracks.Any(t => t.Property == AnimationProperty.Role)
			&& !animation.Endings[0].Animation.Tracks.Any(t => t.Property == AnimationProperty.Role));
	}

	[Test]
	public void TheBlocksAnimationIsTheFirstEndings()
	{
		var animation = Animate(Block, Body);
		var first = animation.Endings[0].Animation;

		Verify(() => animation.Duration == first.Duration && animation.Intro == first.Intro);
		Verify(() => animation.Steps.SequenceEqual(first.Steps) && animation.Tracks.SequenceEqual(first.Tracks));
		Verify(() => animation.Endings.All(e => e.Animation.Endings.Count == 0 && e.Animation.Problems.Count == 0));
		Verify(() => Mermaid.Default.Parse(Source("steps:\n  - show: [Client]", Body)).Animation!.Endings.Count == 0);
	}

	[Test]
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

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Endings.All(e => e.Animation.Tracks.Any(t => t.Travel?.Token?.Text == "order #42")));
	}

	[Test]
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
			Verify(() => keys.Any(k => k.At == Seconds(1) && k.Value is AnimationCount { Value: 10 }), $"{ending.Name}: {string.Join(", ", keys)}");
			Verify(() => keys[^1].Value is AnimationCount count && count.Value == to, $"{ending.Name}: {string.Join(", ", keys)}");
		}
	}

	[Test]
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

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		var (one, two) = (animation.Endings[0], animation.Endings[1]);
		Verify(() => Spans(one.Animation).SequenceEqual(new[] { "0-1 Shared", "1-2 Own", "2-3 Step 3" }), $"{string.Join('\n', Spans(one.Animation))}");
		Verify(() => Spans(two.Animation).SequenceEqual(new[] { "0-1 Shared", "1-4 Step 2" }), $"{string.Join('\n', Spans(two.Animation))}");
		Verify(() => one.Begin == Seconds(1) && two.Begin == Seconds(1));
		Verify(() => one.Animation.Tracks.Select(t => t.Target).SequenceEqual(new[] { "Client" }));
		Verify(() => two.Animation.Tracks.Select(t => t.Target).SequenceEqual(new[] { "Client", "DB" }));
	}

	[Test]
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
		Verify(() => problems.SequenceEqual(new[]
		{
			"endings[0].steps: the block has marks, so the steps of the ending 'One' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks",
			"endings[1].steps: the block has marks, so the steps of the ending 'Two' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks",
			"endings[2].steps: the block has marks, so the steps of the ending 'Three' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks",
		}), $"{string.Join('\n', problems)}");
		Verify(() => animation.Problems.All(p => p.Line > 0));
		Verify(() => animation.Endings.Select(e => e.Name).SequenceEqual(new[] { "Two", "Three" }));
		var (two, three) = (animation.Endings[0], animation.Endings[1]);
		Verify(() => Spans(two.Animation).SequenceEqual(new[] { "0-2 Client shows", "2-3 Step 2" }), $"{string.Join('\n', Spans(two.Animation))}");
		Verify(() => two.Begin == Seconds(2) && two.Animation.Tracks.Select(t => t.Target).SequenceEqual(new[] { "Client", "DB" }));
		Verify(() => Spans(three.Animation).SequenceEqual(new[] { "0-2 Client shows", "2-3 DB shows" }), $"{string.Join('\n', Spans(three.Animation))}");
		Verify(() => three.Begin == Seconds(2) && three.Animation.Tracks.Select(t => t.Target).SequenceEqual(new[] { "Client" }));
		Verify(() => Desc(Render(Source(
			"tracks:\n  - target: Client\n    opacity: [{ at: 0s, value: 0 }, { at: 2s, value: 1 }]\nmarks:\n  - { at: 2s, label: Client shows }\nendings:\n  - name: Three\n    marks:\n      - { at: 3s, label: DB shows }",
			Body))) == "1. Client shows\nEnding: Three\n2. DB shows");
	}

	[Test]
	public void TheIntroIsOnlyAmongTheSharedSteps()
	{
		var shared = Animate("steps:\n  - show: [Client]\nendings:\n  - name: One\n    steps:\n      - show: [Balancer]\n      - travel: Client -> Balancer", Body);
		var none = Animate("endings:\n  - name: One\n    steps:\n      - show: [Client]\n      - travel: Client -> Balancer", Body);

		Verify(() => shared.Intro == Seconds(1) && shared.Endings[0].Begin == Seconds(1));
		Verify(() => none.Intro == TimeSpan.Zero && none.Endings[0].Begin == TimeSpan.Zero);
	}

	[Test]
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
		Verify(() => problems.Count == 3 && problems.Distinct().Count() == 3, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Problems[0].Path!.StartsWith("steps[0]", StringComparison.Ordinal));
		Verify(() => animation.Problems[1].Path!.StartsWith("endings[0].steps[0]", StringComparison.Ordinal));
		Verify(() => animation.Problems[2].Path!.StartsWith("endings[1].steps[0]", StringComparison.Ordinal));
		Verify(() => animation.Problems.All(p => p.Code == AnimationProblemCode.UnknownTarget && p.Line > 0));
	}

	[Test]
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

		Verify(() => animation.Endings.Select(e => e.Name).SequenceEqual(new[] { "Same" }));
		var messages = animation.Problems.Select(p => $"{p.Path}: {p.Message}{(p.Suggestion is null ? "" : $" ({p.Suggestion})")}").ToList();
		Verify(() => messages.SequenceEqual(new[]
		{
			"endings[1].name: two endings are named 'Same': give each its own name",
			"endings[2]: the ending has no name: write name: and what the ending shows, such as Happy path",
			"endings[3]: the ending 'Empty' has no steps: write steps: and the steps after the shared ones",
			"endings[4]: the ending 'Wrong' has no steps: write steps: and the steps after the shared ones",
			"endings[4].as: 'fial' is not a role of an ending: write ok, fail, warn or info (fail)",
			"endings[4].stpes: 'stpes' is not a key of an ending: write name, as, steps, tracks and marks (steps)",
			"endings[5]: an ending is a map with a name and its steps, such as - name: Happy path, not a string",
		}), $"{string.Join('\n', messages)}");
	}

	[Test]
	public void EndingsTakeNoPresetAndAreAList()
	{
		var preset = Animate("preset: trace\nendings:\n  - name: One\n    steps:\n      - show: [DB]", Body);
		var scalar = Animate("steps:\n  - show: [DB]\nendings: Happy path", Body);

		Verify(() => preset.Endings.Count == 0 && preset.Problems.Single().Message.StartsWith("a block has a preset or endings, not both", StringComparison.Ordinal));
		Verify(() => scalar.Endings.Count == 0 && scalar.Problems.Single().Message.StartsWith("write endings: and a list of endings", StringComparison.Ordinal));
		Verify(() => scalar.Steps.Count == 1);
	}

	[Test]
	public void TheEndingsAreHeldToTheLimitsTogether()
	{
		// Each ending has the shared travel's two hops and one of its own.
		const string block = "steps:\n  - travel: Client -> Balancer -> API 1\nendings:\n  - name: One\n    steps:\n      - travel: API 1 -> DB\n  - name: Two\n    steps:\n      - travel: DB -> API 1";
		var fits = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 6 } });
		var over = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 5 } });

		var animation = Animate(block, Body, fits);
		var still = Animate(block, Body, over);

		Verify(() => animation.Problems.Count == 0 && animation.Endings.Count == 2, $"{string.Join('\n', animation.Problems)}");
		Verify(() => still.Endings.Count == 0 && still.Tracks.Count == 0);
		Verify(() => still.Problems.Single() is { Code: AnimationProblemCode.LimitExceeded } problem
			&& problem.Message.StartsWith("the block's endings expand to 6 tracks", StringComparison.Ordinal), $"{string.Join('\n', still.Problems)}");
	}

	[Test]
	[Arguments(Block)]
	[Arguments("""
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

		Verify(() => !expanded.Contains("steps:", StringComparison.Ordinal) && expanded.Contains("endings:", StringComparison.Ordinal), expanded);
		Verify(() => again.Problems.Count == 0, $"{string.Join('\n', again.Problems)}\n{expanded}");
		Verify(() => Describe(again).SequenceEqual(Describe(original)), $"{string.Join('\n', Describe(again))}\n---\n{string.Join('\n', Describe(original))}");
	}

	[Test]
	public void TheStylesheetOutputPlaysTheFirstEndingAndListsThemAll()
	{
		var metadata = Metadata(Render(Endings));

		Verify(() => metadata["ending"]!.GetValue<int>() == 0);
		Verify(() => metadata["steps"]!.AsArray().Select(s => s!["label"]!.GetValue<string>()).SequenceEqual(new[] { "A request reaches API 1", "query", "200 OK" }));
		Verify(() => metadata["endings"]!.ToJsonString() == """[{"name":"Happy path","as":"ok","begin":1},{"name":"API 1 times out","as":"fail","begin":1}]""");
		Verify(() => Metadata(Render(Source("steps:\n  - show: [DB]", Body)))["endings"] is null);
	}

	[Test]
	public void TheOptionsNameTheEndingThatPlays()
	{
		var first = Render(Endings);
		var svg = Render(Endings, new AnimationOptions { Ending = TimesOut });
		var metadata = Metadata(svg);

		Verify(() => metadata["ending"]!.GetValue<int>() == 1);
		Verify(() => metadata["steps"]!.AsArray().Select(s => s!["label"]!.GetValue<string>()).SequenceEqual(new[] { "A request reaches API 1", "API 1 hangs", "API 1" }));
		Verify(() => svg.Contains(">timeout<", StringComparison.Ordinal) && !first.Contains(">timeout<", StringComparison.Ordinal));
		Verify(() => Desc(svg) == "1. A request reaches API 1\nEnding: API 1 times out\n2. API 1 hangs\n3. API 1");
	}

	[Test]
	public void AScreenReaderHearsTheEndingsNameBeforeItsSteps()
	{
		Verify(() => Desc(Render(Endings)) == "1. A request reaches API 1\nEnding: Happy path\n2. query\n3. 200 OK");
		Verify(() => Desc(Render(Source("endings:\n  - name: Alone\n    steps:\n      - show: [DB]", Body))) == "Ending: Alone\n1. DB");
	}

	[Test]
	public void AnEndingTheAnimationLacksPlaysTheFirstWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = Render(Endings, new AnimationOptions { Ending = "Sad path" }, diagnostics);
		var none = new List<MermaidDiagnostic>();
		Render(Source("steps:\n  - show: [DB]", Body), new AnimationOptions { Ending = "Sad path" }, none);

		Verify(() => Metadata(svg)["ending"]!.GetValue<int>() == 0);
		Verify(() => diagnostics.Single() is { Severity: DiagnosticSeverity.Warning } warning
			&& warning.Message == "The animation has no ending named 'Sad path', so it plays 'Happy path'. Its endings are 'Happy path', 'API 1 times out'.", $"{string.Join('\n', diagnostics)}");
		Verify(() => none.Single().Message == "The animation has no endings, so AnimationOptions.Ending 'Sad path' does not apply.", $"{string.Join('\n', none)}");
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
	public void RenderWarnsOfAnEndingTheAnimationLacksOnce(bool attributes)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var rendered = Mermaid.Default.Render(Endings, new RenderOptions
		{
			Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet,
			Animation = new AnimationOptions { Ending = "Sad path" },
			Diagnostics = diagnostics,
		});

		Verify(() => rendered.IsAnimated && rendered.Animation.Endings.Count == 2);
		Verify(() => diagnostics.Count(d => d.Message.StartsWith("The animation has no ending named 'Sad path'", StringComparison.Ordinal)) == 1, $"{string.Join('\n', diagnostics)}");
	}

	[Test]
	public void TheManifestPlaysOneEndingAndCarriesTheOthers()
	{
		var animated = Mermaid.Default.Render(Endings).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var root = manifest.RootElement;
		var other = animated.Endings[1].Svg!;

		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false) is { Count: 0 }, $"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		Verify(() => ManifestRules.Problems(animated.WriteBundle(), bundle: true) is { Count: 0 }, $"{string.Join('\n', ManifestRules.Problems(animated.WriteBundle(), bundle: true))}");
		Verify(() => ManifestRules.Problems(other.Manifest!, bundle: false) is { Count: 0 }, $"{string.Join('\n', ManifestRules.Problems(other.Manifest!, bundle: false))}");
		Verify(() => root.GetProperty("ending").GetInt32() == 0);
		Verify(() => !root.GetProperty("endings")[0].TryGetProperty("manifest", out _));
		var nested = root.GetProperty("endings")[1].GetProperty("manifest");
		Verify(() => nested.GetProperty("svg").GetString() == "ending-1/base.svg");
		Verify(() => JsonNode.DeepEquals(JsonNode.Parse(nested.GetProperty("tracks").GetRawText()), JsonNode.Parse(other.Manifest!)!["tracks"]));
		Verify(() => JsonNode.DeepEquals(JsonNode.Parse(nested.GetProperty("steps").GetRawText()), JsonNode.Parse(other.Manifest!)!["steps"]));
		Verify(() => animated.Endings.Select(e => $"{e.Name} {e.Role} {S(e.Begin)}").SequenceEqual(new[] { "Happy path Ok 1", "API 1 times out Fail 1" }));
		Verify(() => ReferenceEquals(animated.Endings[0].Svg, animated) && ReferenceEquals(other.Endings, animated.Endings));
		Verify(() => Labels(other.Animation!).SequenceEqual(new[] { "A request reaches API 1", "API 1 hangs", "API 1" }));
	}

	[Test]
	public void AnotherEndingsRenderIsTheRenderThatPlaysIt()
	{
		var first = Mermaid.Default.Render(Endings).Animation!;
		var chosen = Mermaid.Default.Render(Endings, new RenderOptions { Animation = new AnimationOptions { Ending = TimesOut } }).Animation!;
		var other = first.Endings[1].Svg!;

		Verify(() => JsonDocument.Parse(chosen.Manifest!).RootElement.GetProperty("ending").GetInt32() == 1);
		Verify(() => chosen.Base == other.Base && chosen.Layers.SequenceEqual(other.Layers));
		Verify(() => chosen.FrameAtStep(2) == other.FrameAtStep(2));
		Verify(() => ReferenceEquals(chosen.Endings[1].Svg, chosen) && chosen.Endings[0].Svg!.Base == first.Base);
		Verify(() => other.FrameAtStep(2).Contains(">timeout<", StringComparison.Ordinal));
		SvgDocuments.Checked(other.FrameAtStep(2));
	}

	[Test]
	public void ADiagramWithoutEndingsHasNoEndingsMembers()
	{
		var animated = Mermaid.Default.Render(Source("steps:\n  - show: [DB]", Body)).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		Verify(() => animated.Endings.Count == 0);
		Verify(() => !manifest.RootElement.TryGetProperty("ending", out _) && !manifest.RootElement.TryGetProperty("endings", out _));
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
