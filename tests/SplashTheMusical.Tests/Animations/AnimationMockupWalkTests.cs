using System.Text.Json.Nodes;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// A mockup's walk and its actions <c>type</c> and <c>press</c>: the controls it visits and the one button it presses,
/// the times of docs/mockup.md's Pace table, the options <c>then</c>, <c>pointer</c> and <c>pace</c>, the layers of the
/// typed text, the caret, the focus ring and the pointer in both outputs, and the contract's fixture.
/// </summary>
public class AnimationMockupWalkTests
{
	/// <summary>The settings form of docs/mockup.md's decision 27.</summary>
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

	/// <summary>The settings form with a state the press leads to.</summary>
	private const string Saving = """
		mockup
		states: [Editing, Saved]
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
		  - p: { text: Your profile is saved, in: Saved }
		""";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static readonly RenderOptions Refusing = Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } };

	private const string Name = "input@2.2";
	private const string Email = "input@2.4";
	private const string Cancel = "button@2.5.1";
	private const string Save = "button@2.5.2";

	[VerifyTest]
	public void TheSettingsFormTypesTheNameAndTheEmailAndPressesSaveNotCancel()
	{
		var walk = Animate("walk", Settings, Mockup.Default);

		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Steps.Select(s => s.Label).Should().Equal(["Type Alex Morgan in Display name", "Type alex@example.com in Email address", "Press Save changes"]);
		Final(walk, Name, AnimationProperty.Text).Should().Be(new AnimationText("Alex Morgan"));
		Final(walk, Email, AnimationProperty.Text).Should().Be(new AnimationText("alex@example.com"));
		walk.Tracks.Single(t => t.Property == AnimationProperty.Scale).Target.Should().Be(Save);
		walk.Tracks.Where(t => t.Target.StartsWith(Cancel, StringComparison.Ordinal)).Should().BeEmpty();

		// The pointer moves to each control in turn, the one it types in or presses.
		var stops = Keys(walk, "pointer", AnimationProperty.Translate).Select(k => (AnimationPoint)k.Value).Distinct().ToList();
		stops.Should().HaveCount(4);
		var arrivals = walk.Tracks.Single(t => t.Target == "pointer" && t.Property == AnimationProperty.Translate).Keyframes
			.Where(k => k.Ease == AnimationEase.EaseInOut).Select(k => k.At).ToList();
		arrivals.Should().HaveCount(3);
		for (var i = 0; i < 3; i++)
		{
			arrivals[i].Should().BeGreaterThan(walk.Steps[i].Begin);
			arrivals[i].Should().BeLessThan(walk.Steps[i].End);
		}
	}

	[VerifyTest]
	public void EachCharacterAppearsOnItsOwnAtAPersonsPace()
	{
		var walk = Animate("walk", Settings, Mockup.Default);

		foreach (var (control, text) in (ReadOnlySpan<(string, string)>)[(Name, "Alex Morgan"), (Email, "alex@example.com")])
		{
			var typed = Keys(walk, control, AnimationProperty.Text).Skip(1).ToList();
			typed.Select(k => ((AnimationText)k.Value).Text).Should().Equal(Enumerable.Range(1, text.Length).Select(n => text[..n]));
			var gaps = new List<double>();
			for (var k = 1; k < typed.Count; k++)
			{
				var pause = char.IsWhiteSpace(text[k - 1]) || char.IsPunctuation(text[k - 1]) || char.IsSymbol(text[k - 1]) ? 0.12 : 0;
				gaps.Add((typed[k].At - typed[k - 1].At).TotalSeconds - pause);
			}

			gaps.Average().Should().BeApproximately(0.18, 1e-9, control);
			gaps.Should().OnlyContain(g => g >= 0.1 - 1e-9 && g <= 0.3 + 1e-9, $"{string.Join(", ", gaps)}");
			gaps.Distinct().Count().Should().BeGreaterThan(2, "the seed varies the gaps");
		}

		// The pointer takes between 0.3 s and 1.2 s to each control, by Fitts's law, after the time to read the heading and the label.
		var moves = Keys(walk, "pointer", AnimationProperty.Translate);
		moves[1].At.Should().Be(Seconds(1));
		for (var k = 1; k + 1 < moves.Count; k += 2)
		{
			(moves[k + 1].At - moves[k].At).TotalSeconds.Should().BeInRange(0.3, 1.2);
		}

		// The same source plays the same way.
		Lines(Animate("walk", Settings, Mockup.Default)).Should().Equal(Lines(walk));
	}

	[VerifyTest]
	public void EachStepIsTheSumOfItsParts()
	{
		var walk = Animate("walk", Settings, Mockup.Default);
		var typed = Keys(walk, Name, AnimationProperty.Text);
		var moves = Keys(walk, "pointer", AnimationProperty.Translate);
		var ring = Keys(walk, Name + "~ring-0", AnimationProperty.Opacity);

		// Reading, the move, 0.15 s settling, the 0.12 s ring, 0.3 s before typing, the typing and 0.3 s after it.
		var arrive = moves[2].At;
		ring[0].At.Should().Be(arrive + Seconds(0.15));
		ring[1].At.Should().Be(arrive + Seconds(0.27));
		typed[1].At.Should().Be(arrive + Seconds(0.57));
		walk.Steps[0].End.Should().Be(typed[^1].At + Seconds(0.3));

		// The press: the move, settling, the pressed look and 0.3 s after it, while the pointer fades out.
		var press = Keys(walk, Save, AnimationProperty.Scale);
		press[0].At.Should().Be(moves[^1].At + Seconds(0.15));
		walk.Steps[2].End.Should().Be(press[0].At + Seconds(0.42));
		Keys(walk, "pointer", AnimationProperty.Opacity)[^1].At.Should().Be(walk.Steps[2].End);

		// A viewer can follow it: several seconds, and no step of the walk under one.
		walk.Duration.TotalSeconds.Should().BeGreaterThan(5);
		walk.Steps.Should().OnlyContain(s => s.End - s.Begin >= Seconds(0.8));
	}

	[VerifyTest]
	public void PaceMultipliesEveryTime()
	{
		var walk = Animate("preset: walk\nthen: Saved", Saving, Mockup.Default);
		var slow = Animate("preset: walk\nthen: Saved\npace: 2", Saving, Mockup.Default);

		slow.Problems.Should().BeEmpty($"{string.Join('\n', slow.Problems)}");
		slow.Duration.Should().Be(walk.Duration * 2);
		slow.Steps.Select(s => (s.Begin, s.End)).Should().Equal(walk.Steps.Select(s => (s.Begin * 2, s.End * 2)));
		slow.Tracks.Should().HaveCount(walk.Tracks.Count);
		for (var i = 0; i < walk.Tracks.Count; i++)
		{
			slow.Tracks[i].Keyframes.Select(k => (k.At, k.Value)).Should().Equal(walk.Tracks[i].Keyframes.Select(k => (k.At * 2, k.Value)), walk.Tracks[i].Target);
		}
	}

	[VerifyTest]
	public void ThenCrossfadesIntoTheStateAfterThePress()
	{
		var walk = Animate("preset: walk\nthen: Saved", Saving, Mockup.Default);

		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Steps.Select(s => s.Label).Should().Equal(["Type Alex Morgan in Display name", "Type alex@example.com in Email address", "Press Save changes", "Saved"]);
		var pressed = walk.Steps[2].End;
		Lines(walk).Should().Contain($"state:saved opacity {S(pressed)}s=0, {S(pressed + Seconds(0.3))}s=1");
		Lines(walk).Should().Contain($"state:editing opacity {S(pressed)}s=1, {S(pressed + Seconds(0.3))}s=0");
	}

	[VerifyTest]
	public void WithoutThePointerTheFocusMovesByTabAndNoPointerIsDrawn()
	{
		var walk = Animate("preset: walk\npointer: false", Settings, Mockup.Default);

		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Tracks.Where(t => t.Target == "pointer").Should().BeEmpty();
		walk.Steps.Select(s => s.Label).Should().Equal(["Type Alex Morgan in Display name", "Type alex@example.com in Email address", "Press Save changes"]);

		// One Tab of 0.35 s to each field after reading, and two to Save changes, through Cancel, whose ring shows on the way.
		Keys(walk, Name + "~ring-0", AnimationProperty.Opacity)[0].At.Should().Be(Seconds(1.35));
		Keys(walk, Email + "~ring-0", AnimationProperty.Opacity)[0].At.Should().Be(walk.Steps[1].Begin + Seconds(0.35));
		Keys(walk, Cancel + "~ring-0", AnimationProperty.Opacity)[0].At.Should().Be(walk.Steps[2].Begin + Seconds(0.35));
		Keys(walk, Save, AnimationProperty.Scale)[0].At.Should().Be(walk.Steps[2].Begin + Seconds(0.7));

		var animated = NotNull(Mockup.Default.Render(Source("preset: walk\npointer: false", Settings), Refusing).Animation);
		animated.Layers.Where(l => l.Id == "pointer").Should().BeEmpty();
		animated.Layers.Should().Contain(l => l.Id == Name + "~ring-0");
		Mockup.Default.RenderSvg(Source("preset: walk\npointer: false", Settings)).Should().NotContain("M0 0 L0 17");
	}

	[VerifyTest]
	public void TheCaretFollowsTheTextAndBlinksOnceTheTypingStops()
	{
		var walk = Animate("walk", Settings, Mockup.Default);
		var caret = Keys(walk, Name, AnimationProperty.Caret);
		var typed = Keys(walk, Name, AnimationProperty.Text);

		caret[0].Value.Should().Be(AnimationNone.Instance);
		caret[1].Value.Should().Be(new AnimationNumber(0));
		for (var n = 1; n <= 11; n++)
		{
			caret[n + 1].At.Should().Be(typed[n].At);
			caret[n + 1].Value.Should().Be(new AnimationNumber(n));
		}

		caret[13].At.Should().Be(typed[^1].At + Seconds(0.5));
		caret[13].Value.Should().Be(AnimationNone.Instance);
		caret[^1].Value.Should().Be(AnimationNone.Instance);
	}

	[VerifyTest]
	public void APasswordTypesDots()
	{
		const string Login = "mockup\nbody:\n  - label: Password\n  - input: { type: password, value: hunter22 }\n  - button.primary: Sign in";
		var walk = Animate("walk", Login, Mockup.Default);

		walk.Steps.Select(s => s.Label).Should().Equal(["Type •••••••• in Password", "Press Sign in"]);
		var svg = Mockup.Default.RenderSvg(Source("walk", Login));
		svg.Should().Contain(">••••<");
		svg.Should().NotContain(">hunt<");
	}

	[VerifyTest]
	public void AutoWalksAFormWithAValueAndToursAnyOther()
	{
		Animate("auto", Settings, Mockup.Default).Steps.Select(s => s.Label).Should().Equal(["Type Alex Morgan in Display name", "Type alex@example.com in Email address", "Press Save changes"]);
		Animate("auto", "mockup\nbody:\n  - h1: Plans\n  - input: { placeholder: Search }\n  - button: Delete", Mockup.Default).Steps.Select(s => s.Label).Should().Equal(["Plans", "Step 2", "Delete"]);
		Animate("preset: auto\npace: 2", Settings, Mockup.Default).Problems.Should().BeEmpty();
	}

	[VerifyTest]
	public void PathOnlyAndFromNameTheControlsToVisit()
	{
		var path = Animate("preset: walk\npath: [Email address, Cancel]", Settings, Mockup.Default);
		path.Steps.Select(s => s.Label).Should().Equal(["Type alex@example.com in Email address", "Press Cancel"]);

		var only = Animate("preset: walk\nonly: [Display name, Save changes]", Settings, Mockup.Default);
		only.Steps.Select(s => s.Label).Should().Equal(["Type Alex Morgan in Display name", "Press Save changes"]);

		var from = Animate("preset: walk\nfrom: Email address", Settings, Mockup.Default);
		from.Steps.Select(s => s.Label).Should().Equal(["Type alex@example.com in Email address", "Press Save changes"]);

		var heading = Animate("preset: walk\npath: [Profile settings]", Settings, Mockup.Default).Problems;
		heading.Should().Contain(p => p.Code == AnimationProblemCode.InvalidValue && p.Message.Contains("is not a control of the default state", StringComparison.Ordinal));
	}

	[VerifyTest]
	[Row("preset: walk\nreveal: true", "reveal shows a diagram as a request reaches it, and a walk on a mockup fills its form in: remove reveal")]
	[Row("preset: tour\nthen: Saved", "'then' applies only to the preset walk: write preset: walk, or remove then")]
	[Row("preset: build\npointer: false", "'pointer' applies only to the preset walk: write preset: walk, or remove pointer")]
	[Row("preset: tour\npace: 2", "'pace' applies only to the preset walk: write preset: walk, or remove pace")]
	public void AnOptionOfAnotherPresetIsNotApplicable(string block, string message)
	{
		var problem = Animate(block, Saving, Mockup.Default).Problems.Single();

		problem.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		problem.Message.Should().Be(message);
	}

	[VerifyTest]
	public void TheWalksOptionsAreNotApplicableOnAnotherTypeAndTakeTheirValues()
	{
		var flowchart = Animate("preset: walk\npace: 2", "flowchart LR\n  A --> B").Problems.Single();
		flowchart.Code.Should().Be(AnimationProblemCode.OptionNotApplicable);
		flowchart.Message.Should().Be("'pace' applies only to the preset walk on a mockup: remove pace");

		Animate("preset: walk\npace: 0", Settings, Mockup.Default).Problems.Single().Message.Should().StartWith("'0' is not a pace");
		Animate("preset: walk\npointer: maybe", Settings, Mockup.Default).Problems.Single().Message.Should().Be("write pointer: true, or pointer: false to move the focus with the Tab key");
		Animate("preset: walk\nthen: Saveed", Saving, Mockup.Default).Problems.Single().Suggestion.Should().Be("Saved");
	}

	[VerifyTest]
	public void StepsTypeAndPressWithTheirOwnTexts()
	{
		var steps = Animate("steps:\n  - type: { at: Display name, text: Sam Lee }\n  - type: Email address\n  - press: Save changes\n    label: Save", Settings, Mockup.Default);

		steps.Problems.Should().BeEmpty($"{string.Join('\n', steps.Problems)}");
		steps.Steps.Select(s => s.Label).Should().Equal(["Type Sam Lee in Display name", "Type alex@example.com in Email address", "Save"]);
		Final(steps, Name, AnimationProperty.Text).Should().Be(new AnimationText("Sam Lee"));

		// A step's duration scales its parts to it, and stepDuration does not apply.
		var stretched = Animate("stepDuration: 9s\nsteps:\n  - type: Display name\n    duration: 8s\n  - press: Save changes", Settings, Mockup.Default);
		stretched.Steps[0].End.Should().Be(Seconds(8));
		(stretched.Steps[1].End - stretched.Steps[1].Begin).Should().BeLessThan(Seconds(2));
		Keys(stretched, Name, AnimationProperty.Text)[^1].At.Should().BeLessThan(Seconds(8));

		var svg = Mockup.Default.RenderSvg(Source("steps:\n  - type: { at: Display name, text: Sam Lee }", Settings), Attributes);
		svg.Should().Contain(">Sam Lee<");
		svg.Should().NotContain(">Alex Morgan<");
	}

	[VerifyTest]
	[Row("type: Save changes", AnimationProblemCode.PropertyNotApplicable, "type writes in an input or a textarea, and the button at line 17 is not one: write press")]
	[Row("type: Profile settings", AnimationProblemCode.PropertyNotApplicable, "type writes in an input or a textarea, and the h1 at line 9 is not one: name a field")]
	[Row("press: Display name", AnimationProblemCode.PropertyNotApplicable, "press clicks a button, a link, a checkbox, a radio or a select, and the input at line 12 is not one: write type")]
	[Row("type: search", AnimationProblemCode.InvalidValue, "'search' has no value to type: write text, as type: { at: search, text: Alex Morgan }")]
	[Row("type: { at: Display name, text: auto }", AnimationProblemCode.InvalidValue, "text: auto makes a value up, which is not built yet: write the text the control types")]
	public void ATypeOrAPressOfTheWrongControlIsAProblem(string step, AnimationProblemCode code, string message)
	{
		var problem = Animate($"steps:\n  - {step}", Settings + "\n  - input#search: { placeholder: Search }", Mockup.Default).Problems.First();

		problem.Code.Should().Be(code);
		problem.Message.Should().Be(message);
	}

	[VerifyTest]
	public void TypeAndPressAreAMockupsAndTextAndCaretAMockupsControls()
	{
		var problem = Animate("steps:\n  - type: A", "flowchart LR\n  A --> B").Problems.Single();
		problem.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		problem.Message.Should().StartWith("type fills a mockup's form in, and a flowchart has none");

		var text = Animate("tracks:\n  - target: A\n    text:\n      - { at: 0s, value: Alex }", "flowchart LR\n  A --> B").Problems.Single();
		text.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		text.Message.Should().EndWith("text is drawn in a mockup's control: target an input, a textarea, a select, a checkbox or a radio");
	}

	[VerifyTest]
	public void ACheckedBoxAndASelectArePressedAndShowTheirValueAfterTheClick()
	{
		const string Form = """
			mockup
			body:
			  - label: Plan
			  - select: { children: [ { option: Free }, { option: { text: Pro, selected: true } } ] }
			  - label: { children: [ { input: { type: checkbox, checked: true } }, { span: Send me news } ] }
			  - button.primary: Subscribe
			""";
		var walk = Animate("walk", Form, Mockup.Default);

		walk.Problems.Should().BeEmpty($"{string.Join('\n', walk.Problems)}");
		walk.Steps.Select(s => s.Label).Should().Equal(["Press Plan", "Press Send me news", "Press Subscribe"]);
		var select = walk.Tracks.Single(t => t.Property == AnimationProperty.Text && t.Keyframes[^1].Value is AnimationText { Text: "Pro" });
		var ring = Keys(walk, select.Target + "~ring-0", AnimationProperty.Opacity);
		(select.Keyframes[^1].At - ring[0].At).Should().Be(Seconds(0.4));
		walk.Tracks.Should().Contain(t => t.Property == AnimationProperty.Text && t.Keyframes[^1].Value is AnimationText { Text: "on" });

		SvgDocuments.Checked(Mockup.Default.RenderSvg(Source("walk", Form)));
	}

	[VerifyTest]
	public void TheExpandedTracksPlayTheSameWalk()
	{
		var source = Source("preset: walk\nthen: Saved", Saving);
		var expanded = Mockup.Default.ExpandAnimation(source);

		expanded.Should().Contain("target: pointer");
		expanded.Should().Contain("text:");
		expanded.Should().Contain("caret:");
		var again = Mockup.Default.Parse(expanded).Animation!;
		again.Problems.Should().BeEmpty($"{string.Join('\n', again.Problems)}");
		Lines(again).Should().Equal(Lines(Mockup.Default.Parse(source).Animation!));
		again.Steps.Should().Equal(Mockup.Default.Parse(source).Animation!.Steps);
	}

	[VerifyTest]
	public void BothOutputsPlayTheSameWalkWithTheManifestsTrackKinds()
	{
		var source = Source("preset: walk\nthen: Saved", Saving);
		var stylesheet = SvgDocuments.Checked(Mockup.Default.RenderSvg(source));
		var animated = NotNull(Mockup.Default.Render(source, Refusing).Animation);

		var problems = ManifestRules.Problems(animated.Manifest, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var manifest = JsonNode.Parse(animated.Manifest)!;
		var kinds = manifest["tracks"]!.AsArray().Select(t => (string)t!["property"]!).ToHashSet();
		kinds.Except(["opacity", "translate", "scale"]).Should().BeEmpty();

		// The stylesheet carries the manifest's steps and names, and animates the same layers.
		var metadata = JsonNode.Parse(XDocument.Parse(stylesheet).Root!.Elements().Single(e => e.Name.LocalName == "metadata").Value)!;
		JsonNode.DeepEquals(metadata["steps"], manifest["steps"]).Should().BeTrue();
		var layers = manifest["layers"]!.AsArray().Select(l => (string)l!["id"]!).ToHashSet();
		foreach (var id in (string[])["pointer", Name + "~text-0", Name + "~text-10", Name + "~caret-11", Name + "~ring-0", Email + "~text-15", Save])
		{
			layers.Should().Contain(id);
			metadata["names"]![id].Should().NotBeNull(id);
		}

		// Each layer a track of the manifest plays, the stylesheet animates by name too. A box that draws nothing has no layer.
		var animatedLayers = manifest["tracks"]!.AsArray().Select(t => (string)t!["layer"]!).ToHashSet();
		animatedLayers.Except(metadata["names"]!.AsObject().Select(n => n.Key)).Should().BeEmpty();

		// Each step's frame shows what the walk has typed by then, and the end draws no pointer, caret or ring.
		var typing = animated.FrameAt(Keys(Mockup.Default.Parse(source).Animation!, Name, AnimationProperty.Text)[4].At + Seconds(0.01));
		Shown(typing).Should().Contain("Alex");
		Shown(typing).Should().NotContain("Alex Morgan");
		Shown(animated.FrameAtStep(0)).Should().Contain("Alex Morgan");
		Shown(animated.FrameAtStep(0)).Should().NotContain("alex@example.com");
		Shown(animated.FrameAtStep(1)).Should().Contain("alex@example.com");
		Shown(animated.FrameAtStep(3)).Should().Contain("Your profile is saved");

		var still = Mockup.Default.RenderSvg(source, Attributes);
		still.Should().Contain(">Alex Morgan<");
		still.Should().Contain(">alex@example.com<");
		still.Should().NotContain(">Alex Morga<");
		still.Should().NotContain("M0 0 L0 17");
	}

	[VerifyTest]
	public void WithTheAnimationOffTheFormIsDrawnAsWritten()
	{
		var off = Mockup.Default.RenderSvg(Source("walk", Settings), new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } });

		off.Should().Be(Mockup.Default.RenderSvg(Settings));
	}

	[VerifyTest]
	public void TheManifestIsTheFixtures()
	{
		var source = Fixture("settings-walk.mockup");
		var animated = NotNull(Mockup.Default.Render(source).Animation);

		var differences = ManifestRules.Differences(Fixture("settings-walk.manifest.json"), animated.Manifest);
		differences.Should().BeEmpty($"{string.Join('\n', differences)}");
		ManifestRules.Problems(Fixture("settings-walk.manifest.json"), bundle: false).Should().BeEmpty();

		var expected = JsonNode.Parse(Fixture("settings-walk.steps.json"));
		var actual = new JsonArray([.. Mockup.Default.Parse(source).Animation!.Steps.Select(s => (JsonNode)new JsonObject
		{
			["begin"] = s.Begin.TotalSeconds,
			["end"] = s.End.TotalSeconds,
			["label"] = s.Label,
			["from"] = s.From,
			["to"] = s.To,
		})]);
		JsonNode.DeepEquals(expected, actual).Should().BeTrue($"{actual.ToJsonString()}");
	}

	/// <summary>The keys of the one track of <paramref name="target"/> and <paramref name="property"/>.</summary>
	private static IReadOnlyList<AnimationKeyframe> Keys(DiagramAnimation animation, string target, AnimationProperty property) =>
		animation.Tracks.Single(t => t.Target == target && t.Property == property).Keyframes;

	private static AnimationValue Final(DiagramAnimation animation, string target, AnimationProperty property) => Keys(animation, target, property)[^1].Value;

	/// <summary>The texts a frame draws at full opacity, each layer's group of opacity 0 left out.</summary>
	private static List<string> Shown(string frame)
	{
		var root = XDocument.Parse(frame).Root!;
		return [.. root.Descendants().Where(e => e.Name.LocalName == "text"
			&& !e.AncestorsAndSelf().Any(a => (string?)a.Attribute("opacity") is "0"))
			.Select(e => e.Value)];
	}

	private static string S(TimeSpan time) => time.TotalSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
