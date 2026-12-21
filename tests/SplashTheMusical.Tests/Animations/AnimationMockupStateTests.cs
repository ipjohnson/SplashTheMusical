using System.Text.Json.Nodes;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// A mockup's states in its animation: the action <c>state</c>, which crossfades from the state before, the targets a step
/// finds in its state, the tour of the states, and what a render draws with the animation on and off.
/// </summary>
public class AnimationMockupStateTests
{
	private const string Plans = """
		mockup
		states: [List, Dialog, Done]
		body:
		  - h1: Plans
		  - button#delete: Delete
		  - .overlay:
		      in: Dialog
		      children:
		        - p#confirm: Delete the plan?
		        - button#yes: Yes
		  - p: { text: The plan is deleted, in: Done }
		""";

	private const string Story = "steps:\n  - focus: Delete\n  - state: Dialog\n    focus: Yes\n  - label: Back\n    state: List";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static readonly RenderOptions Refusing = Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } };

	private static readonly RenderOptions Off = new() { Animation = AnimationOptions.Default with { Enabled = false } };

	[VerifyTest]
	public void AStepWithAStateCrossfadesFromTheStateBeforeIt()
	{
		var animation = Animate(Story, Plans, Mockup.Default);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1.2 Delete", "1.2-2.7 Dialog", "2.7-3.9 Back");
		Tracks(
			animation,
			"delete Focus 0s=on, 1.2s=none",
			"state:dialog/yes Focus 0s=none, 1.2s=on, 2.7s=none",
			"state:list opacity 1.2s=1, 1.5s=0, 2.7s=0, 3s=1",
			"state:dialog opacity 1.2s=0, 1.5s=1, 2.7s=1, 3s=0");
	}

	[VerifyTest]
	public void AStepWithoutAStateKeepsTheStateBeforeIt()
	{
		var animation = Animate("steps:\n  - state: Dialog\n  - focus: Delete the plan?\n  - focus: Plans", Plans, Mockup.Default);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1.5 Dialog", "1.5-2.7 Delete the plan?", "2.7-3.9 Plans");
		var focused = animation.Tracks.Where(t => t.Property == AnimationProperty.Focus).Select(t => t.Elements[0].Id).ToList();
		focused.Should().Equal(["state:dialog/confirm", "state:dialog/h1@1"]);
		Lines(animation).Should().Contain("state:list opacity 0s=1, 0.3s=0");
	}

	[VerifyTest]
	public void ATargetTheStepsStateDoesNotDrawIsUnknownWithTheStatesThatDrawIt()
	{
		var problem = Animate("steps:\n  - focus: Yes", Plans, Mockup.Default).Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		problem.Message.Should().Be("'Yes' is not drawn in the state List: its in draws it in Dialog. Write state: Dialog on this step or a step before it");

		var done = Animate("steps:\n  - state: Done\n  - focus: confirm", Plans, Mockup.Default).Problems.Single();
		done.Message.Should().Be("'confirm' is not drawn in the state Done: its in draws it in Dialog. Write state: Dialog on this step or a step before it");

		var nowhere = Animate("steps:\n  - state: Dialog\n    focus: Nothing", Plans, Mockup.Default).Problems.Single();
		nowhere.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		nowhere.Message.Should().StartWith("'Nothing' names no element of the mockup");
	}

	[VerifyTest]
	public void AStateThatNamesNoStateIsAProblemThatListsTheStates()
	{
		var unknown = Animate("steps:\n  - state: Dialg", Plans, Mockup.Default);
		var problem = unknown.Problems.Single(p => p.Code == AnimationProblemCode.UnknownTarget);
		problem.Message.Should().Be("'Dialg' is not a state of the mockup: write List, Dialog or Done");
		problem.Suggestion.Should().Be("Dialog");

		var none = Animate("steps:\n  - state: Dialog\n    focus: Save", "mockup\nbody:\n  - button: Save", Mockup.Default).Problems.Single();
		none.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		none.Message.Should().Be("'Dialog' is not a state: the mockup has none. List its states in the key states, as states: [List, Dialog]");

		var other = Animate("steps:\n  - state: Dialog\n    show: A", "flowchart LR\n  A --> B").Problems.Single();
		other.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		other.Message.Should().StartWith("state names one of a mockup's states, and a flowchart has none");
	}

	[VerifyTest]
	public void TourShowsEachStateWithItsNameAsTheCaption()
	{
		var tour = Animate("tour", Plans, Mockup.Default);

		tour.Problems.Should().BeEmpty($"{string.Join('\n', tour.Problems)}");
		tour.Steps.Select(s => s.Label).Should().Equal(["List", "Dialog", "Done"]);
		tour.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["state:list", "state:dialog", "state:done"]);
		Animate("auto", Plans, Mockup.Default).Steps.Select(s => s.Label).Should().Equal(["List", "Dialog", "Done"]);

		// A source with one state tours its boxes.
		Animate("tour", "mockup\nstates: [Main]\nbody:\n  - h1: Plans\n  - button: Delete", Mockup.Default).Steps.Select(s => s.Label).Should().Equal(["Plans", "Delete"]);
	}

	[VerifyTest]
	public void TheExpandedTracksPlayTheSameStates()
	{
		var source = Source(Story, Plans);
		var expanded = Mockup.Default.ExpandAnimation(source);

		expanded.Should().Contain("target: \"state:dialog\"");
		expanded.Should().Contain("target: \"state:dialog/yes\"");
		var again = Mockup.Default.Parse(expanded).Animation!;
		again.Problems.Should().BeEmpty($"{string.Join('\n', again.Problems)}");
		Lines(again).Should().Equal(Lines(Mockup.Default.Parse(source).Animation!));
	}

	[VerifyTest]
	public void BothOutputsCrossfadeTheStates()
	{
		var source = Source(Story, Plans);

		var stylesheet = SvgDocuments.Checked(Mockup.Default.RenderSvg(source));
		stylesheet.Should().Contain("\"state:dialog\":\"Dialog\"");
		stylesheet.Should().Contain("\"state:list\":\"List\"");
		stylesheet.Should().Contain(">Delete the plan?<");
		stylesheet.Should().NotContain(">The plan is deleted<");
		stylesheet.Should().NotContain(">List<");

		var animated = NotNull(Mockup.Default.Render(source, Refusing).Animation);
		var problems = ManifestRules.Problems(animated.Manifest, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var layers = animated.Layers.Select(l => l.Id).ToHashSet();
		foreach (var id in (string[])["state:list", "state:dialog", "delete", "state:dialog/delete", "state:dialog/yes"])
		{
			layers.Should().Contain(id);
		}

		// Each box takes its state's opacity: the list's button is out while the dialog shows, and the dialog's is in.
		Opacity(animated, "delete", 2.7).Should().Be(0);
		Opacity(animated, "delete", 3.9).Should().Be(1);
		Opacity(animated, "state:dialog/delete", 1.2).Should().Be(0);
		Opacity(animated, "state:dialog/delete", 2.7).Should().BeGreaterThan(0);
		Opacity(animated, "state:dialog/confirm", 3.9).Should().Be(0);
		for (var step = 0; step < animated.Animation.Steps.Count; step++)
		{
			SvgDocuments.Checked(animated.FrameAtStep(step));
		}
	}

	[VerifyTest]
	public void TheStillAttributeOutputDrawsTheStateTheAnimationEndsIn()
	{
		var source = Source("steps:\n  - state: Dialog\n  - state: Done", Plans);
		var still = Mockup.Default.RenderSvg(source, Attributes);

		still.Should().Contain(">The plan is deleted<");
		still.Should().NotContain(">Delete the plan?<");
		var animated = NotNull(Mockup.Default.Render(source, Refusing).Animation);
		var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).ToList();
		stacked.Should().Contain(svg => svg.Contains(">Delete the plan?<", StringComparison.Ordinal));
		stacked.Should().Contain(svg => svg.Contains(">The plan is deleted<", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void WithTheAnimationOffARenderDrawsTheNamedStateOrEveryStateInARow()
	{
		var source = Source(Story, Plans);

		var row = Mockup.Default.RenderSvg(source, Off);
		row.Should().Be(Mockup.Default.RenderSvg(Plans));
		row.Should().Contain(">List<");
		row.Should().Contain(">Done<");
		row.Should().Contain("width=\"2448\"");

		var dialog = Mockup.Default.RenderSvg(source, Off with { State = "Dialog" });
		dialog.Should().Be(Mockup.Default.RenderSvg(Plans, new RenderOptions { State = "Dialog" }));
		dialog.Should().Contain(">Delete the plan?<");
		dialog.Should().NotContain(">The plan is deleted<");

		var unknown = Throws<MermaidParseException>(() => Mockup.Default.RenderSvg(source, Off with { State = "Dialg" }));
		unknown.Message.Should().Contain("'Dialg' is not a state. The states are List, Dialog and Done.");
	}

	[VerifyTest]
	public void ATargetARuleHidesInItsStateIsAWarning()
	{
		var source = Source("steps:\n  - state: Dialog\n    focus: Delete", Plans.Replace("states:", "style: |\n  .state-dialog #delete { display: none }\nstates:", StringComparison.Ordinal));
		var diagnostics = new List<MermaidDiagnostic>();

		Mockup.Default.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });

		var hidden = diagnostics.Single(d => d.Code == "HiddenTarget");
		hidden.Severity.Should().Be(DiagnosticSeverity.Warning);
		hidden.Message.Should().Be("The animation names 'delete', which a rule hides in the state Dialog, so its action draws nothing. Show it there, or name a box that is drawn.");

		diagnostics.Clear();
		Mockup.Default.RenderSvg(Source("steps:\n  - focus: Delete", Plans), new RenderOptions { Diagnostics = diagnostics });
		diagnostics.Select(d => d.Code).Should().NotContain("HiddenTarget");
	}

	/// <summary>The opacity the manifest's tracks give the layers of <paramref name="id"/> at <paramref name="seconds"/>.</summary>
	private static double Opacity(AnimatedSvg animated, string id, double seconds)
	{
		var manifest = JsonNode.Parse(animated.Manifest)!;
		var tracks = manifest["tracks"]!.AsArray().Where(t => (string?)t!["layer"] == id && (string?)t["property"] == "opacity").ToList();
		tracks.Should().HaveCount(1, id);
		var keys = tracks[0]!["keys"]!.AsArray();
		var value = (double)keys[0]!["v"]!;
		foreach (var key in keys)
		{
			if ((double)key!["t"]! <= seconds + 1e-9)
			{
				value = (double)key["v"]!;
			}
		}

		return value;
	}
}
