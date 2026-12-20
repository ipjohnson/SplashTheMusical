using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// A mockup's animation: its boxes named by id, text or class, the actions it takes, the presets <c>build</c>,
/// <c>tour</c> and <c>point</c>, the time a step takes to read, and both outputs.
/// </summary>
public class AnimationMockupTests
{
	private const string Settings = """
		mockup
		body:
		  - header:
		      - h1: Profile settings
		  - form#profile.card:
		      - label: Display name
		      - input: { value: Alex Morgan }
		      - label: Email address
		      - input: { type: email, value: alex@example.com }
		      - .row:
		          - button: Cancel
		          - button.primary: Save changes
		""";

	private const string Story = "steps:\n  - show: profile\n  - label: The name\n    focus: Display name\n    callout: { at: Save changes, text: saves the profile }\n  - mark: { Save changes: ok }\n    badge: { at: Cancel, text: esc }\n  - highlight: class:primary";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static readonly RenderOptions Refusing = Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } };

	[VerifyTest]
	public void ABoxIsNamedByItsIdItsTextOrItsClassAndAControlByItsLabel()
	{
		var animation = Animate("steps:\n  - show: profile\n  - show: Profile settings\n  - show: Email address\n  - show: class:primary", Settings, Mockup.Default);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Select(s => s.Label).Should().Equal(["Display name", "Profile settings", "Email address", "Save changes"]);
		var named = animation.Tracks.Select(t => t.Elements.Single().Id).ToHashSet();
		foreach (var id in (string[])["profile", "h1@1.1", "input@2.4", "button@2.5.2"])
		{
			named.Should().Contain(id);
		}
	}

	[VerifyTest]
	public void ALabelThatHoldsAControlNamesIt()
	{
		const string Held = """
			mockup
			body:
			  - label:
			      - span: Remember me
			      - input: { type: checkbox, checked: true }
			""";
		var animation = Animate("steps:\n  - focus: Remember me", Held, Mockup.Default);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Single().Elements.Should().Contain(new AnimationElement("input@1.2", AnimationElementKind.Node));
		animation.Steps.Single().Label.Should().Be("Remember me");
	}

	[VerifyTest]
	public void ATargetThatNamesNothingOrSeveralBoxesIsUnknownWithWhatTheMockupHas()
	{
		const string Twice = """
			mockup
			body:
			  - p: Saved
			  - button: Save
			  - button#again: Save
			  - button: Save
			""";

		var nothing = Animate("steps:\n  - show: Sve", Twice, Mockup.Default).Problems.Single();
		nothing.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		nothing.Message.Should().Be("'Sve' names no element of the mockup: write an element's id, its text or class:<name>. Its ids and texts are Saved, Save and again");
		nothing.Suggestion.Should().Be("Save");

		var several = Animate("steps:\n  - show: Save", Twice, Mockup.Default).Problems.Single();
		several.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		several.Message.Should().Be("'Save' is the text of the button at line 9, 'again' and the button at line 11: give the one you mean an id, such as button#save, and write the id");

		var noClass = Animate("steps:\n  - show: class:primry", Settings, Mockup.Default).Problems.Single();
		noClass.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		noClass.Suggestion.Should().Be("class:primary");

		Animate("steps:\n  - show: again", Twice, Mockup.Default).Problems.Should().BeEmpty();
	}

	[VerifyTest]
	public void ABoxThatTheDefaultStateDoesNotDrawIsNoTarget()
	{
		const string Stated = """
			mockup
			states: [List, Dialog]
			body:
			  - p: Plans
			  - .overlay:
			      in: Dialog
			      children:
			        - .dialog: Delete the plan?
			  - dialog: Closed
			""";

		Animate("steps:\n  - focus: Plans", Stated, Mockup.Default).Problems.Should().BeEmpty();
		foreach (var hidden in (string[])["Delete the plan?", "Closed"])
		{
			Animate($"steps:\n  - focus: {hidden}", Stated, Mockup.Default).Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget, hidden);
		}
	}

	[VerifyTest]
	public void AnActionThatNeedsALinkOrThatAMockupDoesNotTakeIsNotApplicable()
	{
		foreach (var (step, message) in (ReadOnlySpan<(string, string)>)[
			("travel: Cancel", "travel runs along links, and a mockup has none: write show, hide, highlight, focus, callout, badge, mark or clear"),
			("flow: Cancel", "flow runs along links, and a mockup has none: write show, hide, highlight, focus, callout, badge, mark or clear"),
			("count: { at: Cancel, from: 0, to: 3 }", "a mockup does not take count: write show, hide, highlight, focus, callout, badge, mark or clear"),
			("expand: profile", "a mockup does not take expand: write show, hide, highlight, focus, callout, badge, mark or clear")])
		{
			var problem = Animate($"steps:\n  - {step}", Settings, Mockup.Default).Problems.Single();
			problem.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable, step);
			problem.Message.Should().Be(message, step);
		}

		var taken = Animate("steps:\n  - show: Cancel\n  - hide: Cancel\n  - highlight: Cancel\n  - focus: Cancel\n  - callout: { at: Cancel, text: a }\n  - badge: { at: Cancel, text: b }\n  - mark: { Cancel: ok }\n  - clear: Cancel", Settings, Mockup.Default);
		taken.Problems.Should().BeEmpty($"{string.Join('\n', taken.Problems)}");
	}

	[VerifyTest]
	public void AShowOrAHideTakesWhatItsBoxHoldsUnlessAStepNamesIt()
	{
		var whole = Animate("steps:\n  - show: profile", Settings, Mockup.Default);
		whole.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["profile", "label@2.1", "input@2.2", "label@2.3", "input@2.4", "div@2.5", "button@2.5.1", "button@2.5.2"]);

		var built = Animate("steps:\n  - show: profile\n  - show: Save changes\n  - hide: Cancel", Settings, Mockup.Default);
		built.Problems.Should().BeEmpty($"{string.Join('\n', built.Problems)}");
		Tracks(
			built,
			"profile opacity 0s=0, 0.6s=1/ease-out",
			"label@2.1 opacity 0s=0, 0.6s=1/ease-out",
			"input@2.2 opacity 0s=0, 0.6s=1/ease-out",
			"label@2.3 opacity 0s=0, 0.6s=1/ease-out",
			"input@2.4 opacity 0s=0, 0.6s=1/ease-out",
			"div@2.5 opacity 0s=0, 0.6s=1/ease-out",
			"button@2.5.2 opacity 1.2s=0, 1.8s=1/ease-out",
			"button@2.5.1 opacity 2.4s=1, 3s=0/ease-out");
	}

	[VerifyTest]
	public void BuildShowsEachBoxOfTheCanvasAndThenEachBoxInsideThem()
	{
		var build = Animate("build", Settings, Mockup.Default);

		build.Problems.Should().BeEmpty($"{string.Join('\n', build.Problems)}");
		Steps(build, "0-1.2 Profile settings", "1.2-2.4 Display name", "2.4-3.6 Profile settings", "3.6-4.8 Display name", "4.8-6 Display name", "6-7.2 Email address", "7.2-8.4 Email address", "8.4-9.6 Cancel");
		build.Tracks.Select(t => (t.Elements.Single().Id, t.Keyframes[0].At.TotalSeconds)).Should().Equal([
			("header@1", 0d), ("profile", 1.2), ("h1@1.1", 2.4), ("label@2.1", 3.6), ("input@2.2", 4.8), ("label@2.3", 6), ("input@2.4", 7.2),
			("div@2.5", 8.4), ("button@2.5.1", 8.4), ("button@2.5.2", 8.4)]);
	}

	[VerifyTest]
	public void TourFocusesEachBoxOfTheCanvasWithWhatItHolds()
	{
		var tour = Animate("tour", Settings, Mockup.Default);

		tour.Problems.Should().BeEmpty($"{string.Join('\n', tour.Problems)}");
		Steps(tour, "0-1.2 Profile settings", "1.2-2.95 Display name");
		tour.Tracks.Select(t => t.Property).Should().Equal([AnimationProperty.Focus, AnimationProperty.Focus]);
		tour.Tracks[1].Elements.Select(e => e.Id).Should().Equal(["profile", "label@2.1", "input@2.2", "label@2.3", "input@2.4", "div@2.5", "button@2.5.1", "button@2.5.2"]);
		Animate("auto", Settings, Mockup.Default).Steps.Select(s => s.Label).Should().Equal(tour.Steps.Select(s => s.Label));

		var only = Animate("preset: tour\nonly: [Cancel, Save changes]", Settings, Mockup.Default);
		Steps(only, "0-1.2 Cancel", "1.2-2.4 Save changes");
	}

	[VerifyTest]
	public void PointLightsWhatOnlyNames()
	{
		var point = Animate("preset: point\nonly: [Save changes]", Settings, Mockup.Default);
		point.Problems.Should().BeEmpty($"{string.Join('\n', point.Problems)}");
		point.Steps.Single().Label.Should().Be("Save changes");
		point.Tracks.Should().NotBeEmpty();
		point.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Distinct().Should().Equal(["button@2.5.2"]);

		var bare = Animate("point", Settings, Mockup.Default).Problems.Single();
		bare.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		bare.Message.Should().Be("the mockup has nothing for the preset 'point' to pick, so it animates nothing: name the boxes to light with only, such as only: [Save changes]");
	}

	[VerifyTest]
	[Row("walk", "walk on a mockup fills its form in, which is not built yet: write tour, build or point")]
	[Row("flow", "flow runs along links, and a mockup has none: write tour, build or point")]
	public void WalkAndFlowAreNotApplicable(string preset, string message)
	{
		var animation = Animate(preset, Settings, Mockup.Default);

		var problem = animation.Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be(message);
		animation.Steps.Should().BeEmpty();
	}

	[VerifyTest]
	public void AStepTakesTheTimeToReadWhatItLightsUnlessTheBlockOrTheStepGivesOne()
	{
		const string Long = """
			mockup
			body:
			  - p: One
			  - p: One two three four five six seven
			  - p: One two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty twenty-one
			""";
		var read = Animate("steps:\n  - focus: One\n  - focus: One two three four five six seven\n  - show: [One, One two three four five six seven]", Long, Mockup.Default);
		Steps(read, "0-1.2 One", "1.2-2.95 One two three four five six seven", "2.95-4.95 One");

		var tour = Animate("tour", Long, Mockup.Default);
		(tour.Steps[^1].End - tour.Steps[^1].Begin).Should().Be(TimeSpan.FromSeconds(5));

		Steps(Animate("stepDuration: 2s\nsteps:\n  - focus: One\n  - focus: One two three four five six seven", Long, Mockup.Default), "0-2 One", "2-4 One two three four five six seven");
		Steps(Animate("steps:\n  - focus: One\n    duration: 3s", Long, Mockup.Default), "0-3 One");
	}

	[VerifyTest]
	public void BothOutputsPlayAStoryOfShowsFocusesAndCallouts()
	{
		var source = Source(Story, Settings);

		var stylesheet = SvgDocuments.Checked(Mockup.Default.RenderSvg(source));
		stylesheet.Should().Contain("<metadata class=\"stm-animation\">");
		stylesheet.Should().Contain("class=\"stm-anim stm-anim-0\"");
		stylesheet.Should().Contain("-stm-anim-0");
		stylesheet.Should().Contain(">saves the profile<");
		stylesheet.Should().Contain("\"label\":\"The name\"");

		var animated = NotNull(Mockup.Default.Render(source, Refusing).Animation);
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var layers = animated.Layers.Select(l => l.Id).ToHashSet();
		foreach (var id in (string[])["profile", "input@2.2", "button@2.5.1", "button@2.5.2", "button@2.5.2~callout-0"])
		{
			layers.Should().Contain(id);
		}

		for (var step = 0; step < animated.Animation!.Steps.Count; step++)
		{
			SvgDocuments.Checked(animated.FrameAtStep(step));
		}
	}

	[VerifyTest]
	[Row("animation: build")]
	[Row("animation: tour")]
	[Row("animation:\n  steps:\n    - show: profile\n    - focus: Display name")]
	public void TheLayersStackToTheStill(string block)
	{
		var source = $"---\n{block}\n---\n{Settings}";
		var animated = NotNull(Mockup.Default.Render(source, Refusing).Animation);
		var still = Mockup.Default.RenderSvg(source, Attributes);

		var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(AnimatedSvgTests.ElementsInOrder).ToList();
		stacked.Should().Equal(AnimatedSvgTests.ElementsInOrder(still), block);
		animated.Layers.Where(l => l.Id.Contains('@', StringComparison.Ordinal) || l.Id == "profile").Should().NotBeEmpty(block);
		if (!block.Contains("focus:", StringComparison.Ordinal))
		{
			// A story's last focus holds at its end, and the still draws no dim.
			animated.FrameAt(animated.Animation!.Duration).Should().Be(still, block);
		}
	}

	[VerifyTest]
	public void AStillMockupDrawsNoMark()
	{
		var still = Mockup.Default.RenderSvg(Settings);
		still.Should().NotContain("stm-anim");
		var off = Mockup.Default.RenderSvg(Source(Story, Settings), new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } });
		off.Should().Be(still);
	}
}
