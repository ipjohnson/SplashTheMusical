using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animation of git graphs in docs/animation.md: commits that land in order with the arrows into each, play of a
/// range of commits, notes over a span of them, their targets and problems, and both outputs.
/// </summary>
public class AnimationGitTests
{
	private const string Git = """
		gitGraph
		  commit id: "init"
		  commit id: "api" msg: "Add the API"
		  branch feature
		  checkout feature
		  commit id: "ui"
		  commit id: "fix"
		  checkout main
		  merge feature id: "release" tag: "v1.0"
		""";

	private const string Vertical = """
		gitGraph TB:
		  commit id: "init"
		  commit id: "api"
		  branch feature
		  commit id: "ui"
		  checkout main
		  merge feature id: "release"
		""";

	[VerifyTest]
	public void AutoLandsEachCommitInOrderWithTheArrowsIntoIt()
	{
		var auto = Animate("auto", Git);

		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		Steps(auto, "0-1 init", "1-2 Add the API", "2-3 ui", "3-4 fix", "4-5 release");
		Tracks(
			auto,
			"init opacity 0s=0, 0.5s=1/ease-out",
			"init-->api travel 1s+0.5s until none",
			"api opacity 1.5s=0, 2s=1/ease-out",
			"api-->ui travel 2s+0.5s until none",
			"ui opacity 2.5s=0, 3s=1/ease-out",
			"ui-->fix travel 3s+0.5s until none",
			"fix opacity 3.5s=0, 4s=1/ease-out",
			"api-->release travel 4s+0.5s until none",
			"fix-->release travel 4s+0.5s until none",
			"release opacity 4.5s=0, 5s=1/ease-out");
		auto.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => t.Travel!.Link).Distinct().Should().Equal([AnimationLinkChange.Draw]);
		Animate("walk", Git).Tracks.Select(t => t.Target).Should().Equal(auto.Tracks.Select(t => t.Target));
	}

	[VerifyTest]
	public void BuildShowsEachCommitWithTheArrowsIntoItAndTheBranchesItStarts()
	{
		var build = Animate("build", Git);

		var shown = build.Tracks.Select(t => $"{t.Target}@{t.Begin.TotalSeconds.ToString(CultureInfo.InvariantCulture)}").ToList();
		shown.Should().Equal(
			["init@0", "main@0", "api@1", "init-->api@1", "ui@2", "api-->ui@2", "feature@2", "fix@3", "ui-->fix@3", "release@4", "api-->release@4", "fix-->release@4"],
			$"{string.Join(", ", shown)}");
		build.Tracks.Single(t => t.Target == "feature").Elements.Should().Equal([new AnimationElement("branch:feature", AnimationElementKind.Group)]);
	}

	[VerifyTest]
	public void PlayTakesARangeOfCommitsByNumberIdOrMessage()
	{
		var played = Animate("steps:\n  - play: commit:2..commit:4\n    mark: { fix: warn }\n  - play: release\n    note: { span: ui..fix, text: 2 days, as: info }", Git);

		played.Problems.Should().BeEmpty($"{string.Join('\n', played.Problems)}");
		played.Tracks.Where(t => t.Property == AnimationProperty.Opacity).Select(t => t.Target).Should().Equal(["api", "ui", "fix", "release"]);
		played.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => t.Elements.Single().Id).Should().Equal(["init->api", "api->ui", "ui->fix", "api->release", "fix->release"]);
		played.Tracks.Single(t => t.Property == AnimationProperty.Note).Elements.Select(e => e.Id).Should().Equal(["ui", "fix"]);
		Steps(played, "0-1 Add the API", "1-2 release");

		static List<string> Spans(DiagramAnimation animation) => [.. animation.Tracks.Select(t => $"{t.Target} {t.Property} {t.Begin}-{t.End}")];
		Spans(Animate("steps:\n  - play: api..fix", Git)).Should().Equal(Spans(Animate("steps:\n  - play: commit:2..commit:4", Git)));
		Animate("steps:\n  - play: Add the API..commit:3", Git).Tracks.Where(t => t.Property == AnimationProperty.Opacity).Select(t => t.Target).Should().Equal(["api", "ui"]);
		Animate("steps:\n  - show: commit:3", Git).Tracks.Single().Target.Should().Be("ui");
		Animate("steps:\n  - travel: ui -> fix -> release", Git).Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["ui->fix", "fix->release"]);
	}

	[VerifyTest]
	public void ACommitShownAlreadyLandsNoMore()
	{
		var played = Animate("steps:\n  - show: ui\n  - play: commit:2..commit:3", Git);

		played.Problems.Should().BeEmpty($"{string.Join('\n', played.Problems)}");
		played.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => t.Target).Should().Equal(["init-->api"]);
		played.Tracks.Single(t => t.Target == "ui").Keyframes.Should().HaveCount(2);
	}

	[VerifyTest]
	public void AutoFromACommitLandsTheCommitsFromIt()
	{
		var auto = Animate("preset: auto\nfrom: ui", Git);

		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		Steps(auto, "0-1 ui", "1-2 fix", "2-3 release");
	}

	[VerifyTest]
	public void ACommitWithoutAnIdIsNamedByItsMessageOrItsNumber()
	{
		const string Anonymous = "gitGraph\n  commit msg: \"Start\"\n  commit msg: \"Add login\"\n  commit";
		var auto = Animate("auto", Anonymous);

		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Steps.Select(s => s.Label).Take(2).Should().Equal(["Start", "Add login"]);
		var byMessage = Animate("steps:\n  - mark: { Add login: ok }", Anonymous).Tracks.Single();
		Animate("steps:\n  - mark: { \"commit:2\": ok }", Anonymous).Tracks.Single().Elements.Should().Equal(byMessage.Elements);
	}

	[VerifyTest]
	public void GitProblemsNameWhatTheGraphHas()
	{
		var unknown = Animate("steps:\n  - show: fixx", Git).Problems.Single();
		unknown.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		unknown.Message.Should().StartWith("'fixx' names no commit, branch or arrow of the git graph: write an id or a label the source gives, commit:<n>, a range such as commit:1..commit:5");
		unknown.Suggestion.Should().Be("fix");

		Animate("steps:\n  - play: commit:9", Git).Problems.Single().Message.Should().Be("'commit:9' names no commit: write commit:<n> with n from 1 to 5");
		Animate("steps:\n  - play: fix..api", Git).Problems.Single().Message
			.Should().Be("'fix..api' names no range of commits: write <first>..<last>, each an id, a label or commit:<n> from 1 to 5, with the first landing before the last");
		var branch = Animate("steps:\n  - play: feature", Git).Problems.Single();
		branch.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		branch.Message.Should().EndWith("play lands commits and draws arrows: target a commit, a range such as commit:1..commit:3, or an arrow such as A-->B");
		Animate("steps:\n  - travel: init -> fix", Git).Problems.Single().Message.Should().Be("init has no arrow to fix. init has arrows to api");
		Animate("steps:\n  - note: { span: feature, text: two }", Git).Problems.Single().Message
			.Should().EndWith("note brackets a span of commits: write a range such as commit:2..commit:4");
	}

	[VerifyTest]
	[Row("stm")]
	[Row("mermaid")]
	public void GitStepsPlayInBothOutputs(string look)
	{
		var source = Source(
			"steps:\n  - play: commit:1..commit:3\n    mark: { ui: warn, api -> ui: warn }\n    badge: { at: api, text: v2 }\n  - play: fix..release\n    note: { span: ui..fix, text: 2 days }\n    callout: { at: release, text: shipped }\n    focus: [release]\n  - travel: fix -> release\n    highlight: feature",
			Git);
		var animation = Mermaid.Default.Parse(source).Animation!;
		var options = new RenderOptions { Look = look };
		var svg = Mermaid.Default.RenderSvg(source, options);
		var animated = Mermaid.Default.Render(source, options).Animation!;

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		var ids = animated.Layers.Select(l => l.Id).ToList();
		foreach (var id in (string[])["init", "api", "ui", "fix", "release", "init->api", "fix->release", "branch:feature", "ui~mark-0", "api->ui~link-0", "release~callout-0", "init->api~draw-0"])
		{
			ids.Should().Contain(id, $"{string.Join(", ", ids)}");
		}

		ids.Exists(i => i.Contains("~note-", StringComparison.Ordinal)).Should().BeTrue($"{string.Join(", ", ids)}");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		svg.Should().Contain("class=\"stm-anim stm-anim-");
		svg.Should().Contain("data-edge=\"true\"");
		svg.Should().Contain("class=\"stm-states\"");
		svg.Should().Contain("stm-attention-note");
		SvgDocuments.Checked(svg);
		SvgDocuments.Checked(animated.FrameAtStep(1));
	}

	[VerifyTest]
	[Row("stm")]
	[Row("mermaid")]
	public void AFocusInALaterStepShowsNoArrowBeforeItIsDrawn(string look)
	{
		const string Steps = "steps:\n  - play: commit:1..commit:3\n  - play: fix..release";
		var options = new RenderOptions { Look = look };
		var plain = Mermaid.Default.Render(Source(Steps, Git), options).Animation!;
		var focused = Mermaid.Default.Render(Source(Steps + "\n  - focus: ui\n  - focus: all", Git), options).Animation!;
		foreach (var at in new[] { 0, 0.3, 0.9, 1.1, 1.6 })
		{
			Opacities(focused, at).Should().Equal(Opacities(plain, at), $"at {at} s");
		}

		// The focus dims the arrow once it is drawn.
		Opacities(focused, 2.9).Should().Contain("fix->release 0.25");

		static List<string> Opacities(AnimatedSvg animated, double seconds)
		{
			var time = TimeSpan.FromSeconds(seconds);
			var frame = animated.StateAt(time);
			return [.. animated.Layers.Zip(frame.Layers).Where(l => l.First.Id.EndsWith("->release", StringComparison.Ordinal) || l.First.Id.EndsWith("->fix", StringComparison.Ordinal)).Select(l => $"{l.First.Id} {N(l.Second.Opacity)}")];
		}

		static string N(double value) => Math.Round(value, 3).ToString(CultureInfo.InvariantCulture);
	}

	[VerifyTest]
	[Row("stm")]
	[Row("mermaid")]
	public void ANoteGoesBelowALeftToRightGraphAndRightOfAVerticalOne(string look)
	{
		var (wide, wideStill) = Grown(Source("steps:\n  - note: { span: commit:2..commit:3, text: two commits }", Git), Git);
		wide.Height.Should().BeGreaterThan(wideStill.Height);
		wide.Width.Should().Be(wideStill.Width);

		var (tall, tallStill) = Grown(Source("steps:\n  - note: { span: commit:2..commit:3, text: two commits }", Vertical), Vertical);
		tall.Width.Should().BeGreaterThan(tallStill.Width);
		tall.Height.Should().Be(tallStill.Height);

		((double Width, double Height), (double Width, double Height)) Grown(string source, string still) =>
			(ViewBox(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look })), ViewBox(Mermaid.Default.RenderSvg(still, new RenderOptions { Look = look })));
	}

	[VerifyTest]
	[Row("stm")]
	[Row("mermaid")]
	public void AStillGitGraphDrawsNoAnimationMarkup(string look)
	{
		var svg = Mermaid.Default.RenderSvg(Git, new RenderOptions { Look = look });

		svg.Should().NotContain("stm-anim");
		svg.Should().NotContain("data-edge");
		svg.Should().NotContain("class=\"label\"");
	}

	private static (double Width, double Height) ViewBox(string svg)
	{
		var at = svg.IndexOf("viewBox=\"", StringComparison.Ordinal) + "viewBox=\"".Length;
		var parts = svg[at..svg.IndexOf('"', at)].Split(' ');
		return (double.Parse(parts[2], CultureInfo.InvariantCulture), double.Parse(parts[3], CultureInfo.InvariantCulture));
	}
}
