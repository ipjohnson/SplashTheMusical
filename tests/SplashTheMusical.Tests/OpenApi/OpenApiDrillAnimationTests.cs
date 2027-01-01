using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.OpenApi;

/// <summary>
/// The step action <c>drill</c> on an OpenAPI spec: each level a step names is a layer that slides in from the level
/// before it, the tour of the Paths level, the problems of a drill, and what each output draws.
/// </summary>
public class OpenApiDrillAnimationTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	private static readonly string Spec = OpenApiCorpus.Source("plans.yaml");

	private const string Walk = "steps:\n  - drill: /plans\n  - drill: '/plans/{id}/steps > POST'\n  - label: Up\n    drill: /plans";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static readonly RenderOptions Refusing = Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } };

	private static readonly RenderOptions Off = new() { Animation = AnimationOptions.Default with { Enabled = false } };

	[VerifyTest]
	public void AStepWithADrillSlidesInFromTheLevelBeforeIt()
	{
		var animation = Animate(Walk, Spec);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 /plans", "1-2 POST /plans/{id}/steps", "2-3 Up");
		Tracks(
			animation,
			"level: opacity 0s=1, 0.3s=0",
			"level: Translate 0s=[0 0], 0.3s=[-32 0]/ease-out",
			"level:/plans opacity 0s=0, 0.3s=1, 1s=1, 1.3s=0, 2s=0, 2.3s=1",
			"level:/plans Translate 0s=[32 0], 0.3s=[0 0]/ease-out, 1s=[0 0], 1.3s=[-32 0]/ease-out, 2s=[-32 0], 2.3s=[0 0]/ease-out",
			"level:/plans/{id}/steps > POST opacity 1s=0, 1.3s=1, 2s=1, 2.3s=0",
			"level:/plans/{id}/steps > POST Translate 1s=[32 0], 1.3s=[0 0]/ease-out, 2s=[0 0], 2.3s=[32 0]/ease-out");
	}

	[VerifyTest]
	public void ADrillToTheLevelShownMovesNothing()
	{
		var animation = Animate("steps:\n  - drill: ''\n  - label: Again\n    drill: ''", Spec);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Paths", "1-2 Again");
		animation.Tracks.Should().BeEmpty();
	}

	[VerifyTest]
	public void TwoTrailsOfOneLevelAreOneLayer()
	{
		var animation = Animate("steps:\n  - drill: '/plans/{id}/steps > POST > 201 > Step'\n  - drill: ''\n  - drill: '/plans/{id}/steps>POST>201>application/json'", Spec);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Select(t => t.Target).Distinct().Should().Equal(["level:", "level:/plans/{id}/steps > POST > 201 > application/json"]);
	}

	[VerifyTest]
	public void ADrillThatNamesNoLevelIsAnUnknownTarget()
	{
		var problem = Animate("steps:\n  - drill: /plans > PUT", Spec).Problems.Single();

		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		problem.Message.Should().Be("'/plans > PUT' names no level of the openapi: /plans has no row 'PUT'.");
	}

	[VerifyTest]
	public void ADrillThatIsNotATextIsAnInvalidValue()
	{
		var problem = Animate("steps:\n  - drill: [a, b]", Spec).Problems.Single();

		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Message.Should().Be("a list is not a trail: write the trail of a level, its rows' keys with > between them, such as drill: '/plans > GET'");
	}

	[VerifyTest]
	public void ADrillOnAnotherTypeDoesNotApply()
	{
		var flowchart = Animate("steps:\n  - drill: /plans", "flowchart LR\n  A --> B").Problems.Single();
		flowchart.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		flowchart.Message.Should().StartWith("drill walks the levels of a diagram drawn one level at a time, such as an OpenAPI spec, and a flowchart has none: write show, hide,");

		var mockup = Animate("steps:\n  - drill: /plans", "mockup\nbody:\n  - h1: Plans", Mockup.Default).Problems.Single();
		mockup.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		mockup.Message.Should().Be("drill walks the levels of a diagram drawn one level at a time, such as an OpenAPI spec, and a mockup has none: write show, hide, highlight, focus, callout, badge, mark, clear, type or press");
	}

	[VerifyTest]
	public void AStepThatDoesNothingOnASpecIsToldToDrill()
	{
		var problem = Animate("steps:\n  - label: Nothing", Spec).Problems.Single();

		problem.Code.Should().Be(AnimationProblemCode.InvalidValue);
		problem.Message.Should().Be("the step does nothing: write drill and the trail of a level, such as drill: '/plans > GET'");
	}

	[VerifyTest]
	public void ATrackNamesALevelByItsTrail()
	{
		var animation = Animate("tracks:\n  - target: 'level:/plans > GET'\n    opacity:\n      - { at: 0s, value: 0 }\n      - { at: 1s, value: 1 }", Spec);
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Single().Elements.Should().Equal([new AnimationElement("level:/plans > GET", AnimationElementKind.Group)]);

		var unknown = Animate("tracks:\n  - target: 'level:/nowhere'\n    opacity:\n      - { at: 0s, value: 0 }\n      - { at: 1s, value: 1 }", Spec).Problems.Single();
		unknown.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		unknown.Message.Should().Be("'level:/nowhere' names no level of the openapi: Paths has no row '/nowhere'.");
	}

	[VerifyTest]
	public void TheExpandedTracksPlayTheSameLevels()
	{
		var source = Source(Walk, Spec);
		var expanded = Mermaid.Default.ExpandAnimation(source);

		expanded.Should().Contain("target: \"level:/plans/{id}/steps > POST\"");
		var again = Mermaid.Default.Parse(expanded).Animation!;
		again.Problems.Should().BeEmpty($"{string.Join('\n', again.Problems)}");
		Lines(again).Should().Equal(Lines(Mermaid.Default.Parse(source).Animation!));
		Mermaid.Default.ExpandAnimation(expanded).Should().Be(expanded);
	}

	[VerifyTest]
	public void TourShowsThePathsThenDrillsIntoEachOfItsRows()
	{
		var tour = Animate("tour", Spec);

		tour.Problems.Should().BeEmpty($"{string.Join('\n', tour.Problems)}");
		tour.Steps.Select(s => s.Label).Should().Equal(["Paths", "/plans", "/teams/{id}/members"]);
		Mermaid.Default.ExpandAnimation(Source("auto", Spec)).Should().Be(Mermaid.Default.ExpandAnimation(Source("tour", Spec)));

		var build = Animate("build", Spec).Problems.Single();
		build.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		build.Message.Should().Be("build has nothing to play on this openapi, which has nothing to show: write tour");
	}

	[VerifyTest]
	public void TheStylesheetOutputDrawsEachLevelAsAnAnimatedGroup()
	{
		var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source(Walk, Spec))));

		var levels = svg.Descendants(Ns + "g").Where(g => (string?)g.Attribute("class") == "stm-level").ToList();
		levels.Should().HaveCount(3);
		levels.Select(level => Classes(level.Parent!)).Should().OnlyContain(classes => classes.Contains("stm-anim"));
		Titles(svg).Should().Equal(["Paths", "/plans", "POST /plans/{id}/steps"]);
		svg.Root!.Value.Should().Contain("\"names\":{\"level:\":\"Paths\",\"level:/plans\":\"/plans\",\"level:/plans/{id}/steps > POST\":\"POST /plans/{id}/steps\"}");

		// The level the animation ends in keeps the ids a viewer's hit index reads, and the others are set apart.
		var ids = svg.Descendants().Select(e => (string?)e.Attribute("id")).OfType<string>().ToList();
		ids.ToHashSet().Should().HaveCount(ids.Count);
		ids.Should().Contain("mermaid-row-0");
		ids.Should().Contain("mermaid-level-0-row-0");
		ids.Should().Contain("mermaid-level-2-row-0");
	}

	[VerifyTest]
	public void TheLayersSlideEachLevelInAndOut()
	{
		var animated = NotNull(Mermaid.Default.Render(Source(Walk, Spec), Refusing).Animation);

		var problems = ManifestRules.Problems(animated.Manifest, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var ids = animated.Layers.Select(l => l.Id).ToList();
		ids.Should().Equal(["level:", "level:/plans", "level:/plans/{id}/steps > POST"]);
		animated.Manifest.Should().Contain("\"level:/plans/{id}/steps > POST\": \"POST /plans/{id}/steps\"");

		// At the end of each step its level shows alone, in its place.
		string[] shown = ["level:/plans", "level:/plans/{id}/steps > POST", "level:/plans"];
		for (var step = 0; step < shown.Length; step++)
		{
			var frame = animated.StateAt(animated.Animation.Steps[step].End);
			for (var i = 0; i < ids.Count; i++)
			{
				frame.Layers[i].Opacity.Should().Be(ids[i] == shown[step] ? 1 : 0, $"{ids[i]} at the end of step {step}");
			}

			(frame.Layers[ids.IndexOf(shown[step])].Transform?.E ?? 0).Should().Be(0);
			SvgDocuments.Checked(animated.FrameAtStep(step));
		}

		// Halfway through a drill down the level before moves left and the next comes from the right, and a step up
		// slides the other way.
		var down = animated.StateAt(TimeSpan.FromSeconds(1.15));
		NotNull(down.Layers[1].Transform).E.Should().BeLessThan(0);
		NotNull(down.Layers[2].Transform).E.Should().BeGreaterThan(0);
		down.Layers[1].Opacity.Should().BeInRange(0.01, 0.99);
		var up = animated.StateAt(TimeSpan.FromSeconds(2.15));
		NotNull(up.Layers[2].Transform).E.Should().BeGreaterThan(0);
		NotNull(up.Layers[1].Transform).E.Should().BeLessThan(0);
	}

	[VerifyTest]
	public void TheStillAttributeOutputDrawsTheLevelTheAnimationEndsIn()
	{
		var still = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source("steps:\n  - drill: /plans\n  - drill: '/plans > GET'", Spec), Attributes)));

		Titles(still).Should().Equal(["GET /plans"]);
		still.Descendants().Select(e => (string?)e.Attribute("id")).Should().Contain("mermaid-row-0");
	}

	[VerifyTest]
	public void WithTheAnimationOffARenderDrawsTheFocus()
	{
		var source = Source(Walk, Spec);

		Mermaid.Default.RenderSvg(source, Off).Should().Be(Mermaid.Default.RenderSvg(Spec, Off));
		Mermaid.Default.RenderSvg(source, Off with { Focus = "/plans > GET" }).Should().Be(Mermaid.Default.RenderSvg(Spec, Off with { Focus = "/plans > GET" }));
	}

	[VerifyTest]
	public void AFocusOfTheRenderDrawsThatLevelAlone()
	{
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(Source(Walk, Spec), new RenderOptions { Focus = "/plans > GET" }));

		Titles(svg).Should().Equal(["GET /plans"]);
	}

	private static List<string> Titles(XDocument svg) =>
		[.. svg.Descendants().Where(e => Classes(e).Contains("stm-level-title")).Select(e => e.Value)];

	private static string[] Classes(XElement element) => ((string?)element.Attribute("class") ?? "").Split(' ');
}
