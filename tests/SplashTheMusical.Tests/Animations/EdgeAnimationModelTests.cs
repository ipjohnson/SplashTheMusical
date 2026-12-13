using System.Text.RegularExpressions;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// mermaid.js's own edge animations in the animation of <see cref="Mermaid.Render(MermaidDocument, RenderOptions?, CancellationToken)"/>:
/// <c>animate</c>, <c>animation</c> and a <c>classDef</c> or <c>style</c> animation of the <c>dash</c> keyframes are
/// <c>flow</c> tracks, and <c>step</c> edges are <c>travel</c> tracks in their steps, merged with the animation block's.
/// </summary>
public class EdgeAnimationModelTests
{
	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Fast = "flowchart LR\n  A e1@--> B\n  e1@{ animate: true }\n";

	private const string Steps = """
		---
		config:
		  flowchart:
		    stepDuration: 0.5
		---
		flowchart LR
		  Client e1@--> API
		  API e2@-->|lookup| Cache
		  Cache e3@--> Client
		  e1@{ step: 1 }
		  e2@{ step: 3 }
		  e3@{ step: 3 }
		""";

	[VerifyTest]
	[Row("e1@{ animate: true }", 20)]
	[Row("e1@{ animation: fast }", 20)]
	[Row("e1@{ animation: slow }", 50)]
	public void AnimateAndAnimationAreAFlowForTheCycleAtMermaidsSpeed(string data, int seconds)
	{
		var animation = Animated($"flowchart LR\n  A e1@--> B\n  {data}\n")!.Animation;

		animation.Duration.Should().Be(TimeSpan.FromSeconds(seconds));
		animation.Loop.Should().BeTrue();
		animation.Hold.Should().Be(TimeSpan.Zero);
		animation.Intro.Should().Be(TimeSpan.Zero);
		animation.Steps.Should().HaveCount(1);
		animation.Steps[0].Label.Should().Be("Step 1");
		animation.Steps[0].End.Should().Be(animation.Duration);
		var track = animation.Tracks.Single();
		track.Property.Should().Be(AnimationProperty.Dash);
		track.Target.Should().Be("e1");
		track.Elements.Single().Id.Should().Be("e1");

		// 900 units in the stylesheet's 20 s or 50 s, rounded to whole patterns of 14 so a loop does not jump.
		track.Keyframes.Should().HaveCount(2);
		track.Keyframes[0].At.Should().Be(TimeSpan.Zero);
		track.Keyframes[1].At.Should().Be(animation.Duration);
		track.Keyframes[0].Value.Should().Be(new AnimationDash([9, 5], 900));
		track.Keyframes[1].Value.Should().Be(new AnimationDash([9, 5], 900 - (Math.Round(900 / 14.0) * 14)));
		track.Keyframes[1].Ease.Should().Be(AnimationEase.Linear);
	}

	[VerifyTest]
	public void FlowsOfTwoSpeedsShareTheLongerCycle()
	{
		var animation = Animated("flowchart LR\n  A e1@--> B\n  B e2@--> C\n  e1@{ animation: fast }\n  e2@{ animation: slow }\n")!.Animation;

		animation.Duration.Should().Be(TimeSpan.FromSeconds(50));
		animation.Tracks.Select(t => t.Target).Should().Equal(["e1", "e2"]);

		// 45 units a second for 50 s is 160.7 patterns, and 18 for 50 s is 64.3.
		animation.Tracks[0].Keyframes[1].Value.Should().Be(new AnimationDash([9, 5], 900 - (161 * 14)));
		animation.Tracks[1].Keyframes[1].Value.Should().Be(new AnimationDash([9, 5], 900 - (64 * 14)));
	}

	[VerifyTest]
	public void AClassDefOrStyleAnimationOfTheDashKeyframesIsAFlowAtItsDuration()
	{
		// mermaid splits a classDef at its commas, so the dash array is 9, which SVG repeats.
		var classDef = Animated("""
			flowchart LR
			  A e1@--> B
			  classDef animate stroke-dasharray: 9,5,stroke-dashoffset: 900,animation: dash 25s linear infinite;
			  class e1 animate
			""")!.Animation;
		var linkStyle = Animated("""
			flowchart LR
			  A --> B
			  linkStyle 0 stroke-dasharray: 6 4,stroke-dashoffset: -500,animation: dash 10s linear infinite
			""")!.Animation;

		classDef.Duration.Should().Be(TimeSpan.FromSeconds(25));
		classDef.Tracks.Single().Keyframes[0].Value.Should().Be(new AnimationDash([9, 9], 900));
		classDef.Tracks.Single().Keyframes[1].Value.Should().Be(new AnimationDash([9, 9], 0));

		// A negative offset runs the dashes backwards: 500 units in 10 s is 50 patterns of 10.
		linkStyle.Duration.Should().Be(TimeSpan.FromSeconds(10));
		linkStyle.Tracks.Single().Target.Should().Be("A-->B");
		linkStyle.Tracks.Single().Keyframes[1].Value.Should().Be(new AnimationDash([6, 4], 0));
	}

	[VerifyTest]
	public void AStyleReplacesTheAnimationClassesOffsetAndAnimationButNotItsPattern()
	{
		var animation = Animated("""
			flowchart LR
			  A e1@--> B
			  e1@{ animate: true }
			  linkStyle 0 stroke-dasharray: 3,stroke-dashoffset: 140,animation: dash 2s linear infinite
			""")!.Animation;

		// The class's 9,5 is important, and 140 units in 2 s is 70 a second.
		animation.Duration.Should().Be(TimeSpan.FromSeconds(2));
		animation.Tracks.Single().Keyframes[0].Value.Should().Be(new AnimationDash([9, 5], 140));
		animation.Tracks.Single().Keyframes[1].Value.Should().Be(new AnimationDash([9, 5], 0));
	}

	[VerifyTest]
	[Row("classDef flow stroke-dasharray: 5 5,animation: dash 3s ease-in-out infinite\n  class e1 flow")]
	[Row("classDef once animation: 2s dash,stroke-dashoffset: 100\n  class e1 once")]
	[Row("classDef foreign stroke-dasharray: 5 5,stroke-dashoffset: 100,animation: spin 1s linear infinite\n  class e1 foreign")]
	[Row("classDef frame stroke-dasharray: 5 5,stroke-dashoffset: 100,animation: edge-animation-frame 1s linear infinite\n  class e1 frame")]
	[Row("e1@{ animate: true }\n  linkStyle 0 animation: dash 0s linear infinite")]
	public void DashesABrowserDoesNotMoveAreNoFlow(string styles)
	{
		var source = $"flowchart LR\n  A e1@--> B\n  {styles}\n";
		var rendered = Mermaid.Default.Render(source, Attributes);

		rendered.IsAnimated.Should().BeFalse();
		rendered.Animation.Should().BeNull();
		rendered.Svg.Should().Be(Mermaid.Default.RenderSvg(source, Attributes));
	}

	[VerifyTest]
	public void StepEdgesAreTravelsInTheirStepsAtTheStepDuration()
	{
		var animation = Animated(Steps)!.Animation;

		animation.Duration.Should().Be(TimeSpan.FromSeconds(1.5));
		animation.Hold.Should().Be(TimeSpan.Zero);
		animation.Loop.Should().BeTrue();
		animation.Steps.Select(s => (s.Begin.TotalSeconds, s.End.TotalSeconds)).Should().Equal([(0, 0.5), (0.5, 1), (1, 1.5)]);
		(animation.Steps[0] is { Label: "Client → API", From: "Client", To: "API" }).Should().BeTrue();
		(animation.Steps[1] is { Label: "Step 2", From: null, To: null }).Should().BeTrue();
		(animation.Steps[2] is { Label: "lookup", From: "API", To: "Cache" }).Should().BeTrue();

		animation.Tracks.Select(t => t.Target).Should().Equal(["e1", "e2", "e3"]);
		foreach (var track in animation.Tracks)
		{
			track.Property.Should().Be(AnimationProperty.Travel);
			track.Travel!.Dot.Should().Be(AnimationDot.Default);
			track.Travel.Ease.Should().Be(AnimationEase.Linear);
			track.Travel!.Highlight.Should().Be(new AnimationHighlight(4, 0.6, track.End));
			track.Travel!.Duration.Should().Be(TimeSpan.FromSeconds(0.5));
		}

		animation.Tracks[0].Begin.Should().Be(TimeSpan.Zero);
		animation.Tracks[1].Begin.Should().Be(TimeSpan.FromSeconds(1));
		animation.Tracks[2].Begin.Should().Be(TimeSpan.FromSeconds(1));
	}

	[VerifyTest]
	public void StepNumbersKeepTheirBadgesInTheLayers()
	{
		var source = Steps.Replace("stepDuration: 0.5", "stepDuration: 0.5\n    stepNumbers: true", StringComparison.Ordinal);
		var animated = Animated(source)!;
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		Count(still, "edge-step-badge").Should().BeGreaterThan(0);
		(Count(animated.Base, "edge-step-badge") + animated.Layers.Sum(l => Count(l.Svg, "edge-step-badge"))).Should().Be(Count(still, "edge-step-badge"));
		Count(animated.FrameAt(TimeSpan.FromSeconds(0.25)), "edge-step-badge").Should().Be(Count(still, "edge-step-badge"));
	}

	[VerifyTest]
	public void TheBlocksTracksWinOnTheSameTargetAndProperty()
	{
		var animation = Animated("""
			---
			animation:
			  steps:
			    - show: [B]
			    - flow: [e1]
			      travel: e2
			---
			flowchart LR
			  A e1@--> B
			  B e2@--> C
			  e1@{ animate: true }
			  C e3@--> D
			  e2@{ step: 1 }
			  e3@{ animation: slow }
			""")!.Animation;

		// The block's two steps of 1 s, its hold and its tracks, then e3's flow over its cycle. e1's dash and e2's travel
		// are the block's.
		animation.Duration.Should().Be(TimeSpan.FromSeconds(2));
		animation.Hold.Should().Be(TimeSpan.FromSeconds(1));
		animation.Steps.Should().HaveCount(2);
		animation.Tracks.Count(t => t.Target == "e1").Should().Be(1);
		animation.Tracks.Single(t => t.Target == "e1").Begin.Should().Be(TimeSpan.FromSeconds(1));
		animation.Tracks.Count(t => t.Target == "e2").Should().Be(1);
		animation.Tracks.Single(t => t.Target == "e2").Begin.Should().Be(TimeSpan.FromSeconds(1));
		var e3 = animation.Tracks[^1];
		e3.Target.Should().Be("e3");
		e3.Property.Should().Be(AnimationProperty.Dash);
		e3.End.Should().Be(animation.Duration);
		e3.Keyframes[1].Value.Should().Be(new AnimationDash([9, 5], 900 - (3 * 14)));
	}

	[VerifyTest]
	public void StepsPastTheBlockAddALastStep()
	{
		var animation = Animated("---\nanimation: build\n---\nflowchart LR\n  A e1@--> B\n  e1@{ step: 4 }\n")!.Animation;

		animation.Duration.Should().Be(TimeSpan.FromSeconds(4));
		animation.Steps.Should().HaveCount(3);
		(animation.Steps[2] is { Label: "Step 3", From: null, To: null }).Should().BeTrue();
		animation.Steps[2].Begin.Should().Be(animation.Steps[1].End);
		animation.Steps[2].End.Should().Be(animation.Duration);
		var travel = animation.Tracks.Single(t => t.Property == AnimationProperty.Travel);
		travel.Begin.Should().Be(TimeSpan.FromSeconds(3));
		travel.End.Should().Be(TimeSpan.FromSeconds(4));
	}

	[VerifyTest]
	public void TheManifestKeepsTheSchemasRulesInBothForms()
	{
		foreach (var source in new[] { Fast, Steps, Steps.Replace("---\nconfig:", "---\nanimation: walk\nconfig:", StringComparison.Ordinal) })
		{
			var animated = Animated(source)!;

			var file = ManifestRules.Problems(animated.Manifest, bundle: false);
			var bundle = ManifestRules.Problems(animated.WriteBundle(), bundle: true);
			file.Should().BeEmpty($"{string.Join('\n', file)}");
			bundle.Should().BeEmpty($"{string.Join('\n', bundle)}");
		}
	}

	[VerifyTest]
	public void AFlowsFramesMoveTheDashesFromTheStill()
	{
		var animated = Animated(Fast)!;
		var still = Mermaid.Default.RenderSvg(Fast, Attributes);

		animated.FrameAt(TimeSpan.Zero).Should().Be(still);
		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(10)));
		var dashes = AttributeStyles.FoldDashes([9, 5], 900 - (64 * 14 / 2.0));
		frame.Should().Contain($"stroke-dasharray=\"{dashes}\"", frame);
		frame.Should().NotBe(still);
	}

	[VerifyTest]
	public void AStepsFramesRunItsDotAndShowItsHighlight()
	{
		var animated = Animated(Steps)!;
		var still = Mermaid.Default.RenderSvg(Steps, Attributes);

		var moving = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(0.25)));
		Regex.IsMatch(moving, "<circle cx=\"[-0-9.]+\" cy=\"[-0-9.]+\" r=\"4\"").Should().BeTrue(moving);
		Count(moving, "stroke-width=\"4\" stroke-opacity=\"0.6\"").Should().Be(1);

		// Step 3 travels e2 and e3, and its end shows their highlights and no dot.
		var last = SvgDocuments.Checked(animated.FrameAtStep(2));
		last.Should().NotContain("<circle");
		Count(last, "stroke-width=\"4\" stroke-opacity=\"0.6\"").Should().Be(2);
		var empty = SvgDocuments.Checked(animated.FrameAtStep(1));
		empty.Should().Be(still);
	}

	[VerifyTest]
	public void TheStylesheetOutputKeepsMermaidsAnimation()
	{
		foreach (var source in new[] { Fast, Steps })
		{
			var svg = Mermaid.Default.RenderSvg(source);

			svg.Should().NotContain("stm-anim");
			svg.Should().NotContain("<metadata");
			Mermaid.Default.Render(source).Svg.Should().Be(svg);
			Mermaid.Default.Render(source, Attributes).Svg.Should().Be(Mermaid.Default.RenderSvg(source, Attributes));
		}

		Mermaid.Default.RenderSvg(Fast).Should().Contain("edge-animation-fast");
		Mermaid.Default.RenderSvg(Steps).Should().Contain("<animateMotion");
	}

	[VerifyTest]
	public void EdgeAnimationsPastTheLimitsAreLeftOutWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var options = new RenderOptions { Limits = ResourceLimits.Default with { MaxAnimationDuration = TimeSpan.FromSeconds(10) }, Diagnostics = diagnostics };

		var alone = Animated(Fast, options);
		// With a block a flow takes the block's cycle, and a step past it makes the cycle longer.
		var withBlock = Animated("---\nanimation: build\n---\nflowchart LR\n  A e1@--> B\n  e1@{ step: 20 }\n", options);

		alone.Should().BeNull();
		NotNull(withBlock);
		withBlock.Animation.Tracks.All(t => t.Property == AnimationProperty.Opacity).Should().BeTrue();
		diagnostics.Should().HaveCount(2);
		diagnostics.TrueForAll(d => d.Severity == DiagnosticSeverity.Warning && d.Message.Contains("MaxAnimationDuration", StringComparison.Ordinal)).Should().BeTrue();

		var few = Animated(Steps, new RenderOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 2 } });
		few.Should().BeNull();
	}

	[VerifyTest]
	public void ADisabledAnimationDrawsTheStill()
	{
		var rendered = Mermaid.Default.Render(Fast, Attributes with { Animation = AnimationOptions.Default with { Enabled = false } });

		rendered.IsAnimated.Should().BeFalse();
		rendered.Svg.Should().Be(Mermaid.Default.RenderSvg(Fast, Attributes));
	}

	[VerifyTest]
	public void AFlowchartWithoutEdgeAnimationsMayNotAnimateItsEdges()
	{
		var plain = (FlowchartDocument)Mermaid.Default.Parse("flowchart LR\n  A e1@--> B\n  classDef hot fill:#f00\n  class A hot\n");
		var animated = (FlowchartDocument)Mermaid.Default.Parse(Fast);
		var styled = (FlowchartDocument)Mermaid.Default.Parse("flowchart LR\n  A --> B\n  linkStyle default animation: dash 2s\n");

		FlowchartEdgeAnimations.MayAnimate(plain).Should().BeFalse();
		FlowchartEdgeAnimations.MayAnimate(animated).Should().BeTrue();
		FlowchartEdgeAnimations.MayAnimate(styled).Should().BeTrue();
	}

	[VerifyTest]
	public void TheParsedDocumentHasNoAnimationWithoutABlock()
	{
		var document = Mermaid.Default.Parse(Fast);

		document.Animation.Should().BeNull();
	}

	private static AnimatedSvg? Animated(string source, RenderOptions? options = null) => Mermaid.Default.Render(source, options).Animation;

	private static int Count(string text, string part) => (text.Length - text.Replace(part, "", StringComparison.Ordinal).Length) / part.Length;
}
