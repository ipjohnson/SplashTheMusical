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

	[Test]
	[Arguments("e1@{ animate: true }", 20)]
	[Arguments("e1@{ animation: fast }", 20)]
	[Arguments("e1@{ animation: slow }", 50)]
	public void AnimateAndAnimationAreAFlowForTheCycleAtMermaidsSpeed(string data, int seconds)
	{
		var animation = Animated($"flowchart LR\n  A e1@--> B\n  {data}\n")!.Animation;

		Verify(() => animation.Duration == TimeSpan.FromSeconds(seconds));
		Verify(() => animation.Loop && animation.Hold == TimeSpan.Zero && animation.Intro == TimeSpan.Zero);
		Verify(() => animation.Steps.Count == 1 && animation.Steps[0].Label == "Step 1" && animation.Steps[0].End == animation.Duration);
		var track = animation.Tracks.Single();
		Verify(() => track.Property == AnimationProperty.Dash && track.Target == "e1" && track.Elements.Single().Id == "e1");

		// 900 units in the stylesheet's 20 s or 50 s, rounded to whole patterns of 14 so a loop does not jump.
		Verify(() => track.Keyframes.Count == 2 && track.Keyframes[0].At == TimeSpan.Zero && track.Keyframes[1].At == animation.Duration);
		Verify(() => track.Keyframes[0].Value == new AnimationDash([9, 5], 900));
		Verify(() => track.Keyframes[1].Value == new AnimationDash([9, 5], 900 - (Math.Round(900 / 14.0) * 14)));
		Verify(() => track.Keyframes[1].Ease == AnimationEase.Linear);
	}

	[Test]
	public void FlowsOfTwoSpeedsShareTheLongerCycle()
	{
		var animation = Animated("flowchart LR\n  A e1@--> B\n  B e2@--> C\n  e1@{ animation: fast }\n  e2@{ animation: slow }\n")!.Animation;

		Verify(() => animation.Duration == TimeSpan.FromSeconds(50));
		Verify(() => animation.Tracks.Select(t => t.Target).SequenceEqual(["e1", "e2"]));

		// 45 units a second for 50 s is 160.7 patterns, and 18 for 50 s is 64.3.
		Verify(() => animation.Tracks[0].Keyframes[1].Value == new AnimationDash([9, 5], 900 - (161 * 14)));
		Verify(() => animation.Tracks[1].Keyframes[1].Value == new AnimationDash([9, 5], 900 - (64 * 14)));
	}

	[Test]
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

		Verify(() => classDef.Duration == TimeSpan.FromSeconds(25));
		Verify(() => classDef.Tracks.Single().Keyframes[0].Value == new AnimationDash([9, 9], 900));
		Verify(() => classDef.Tracks.Single().Keyframes[1].Value == new AnimationDash([9, 9], 0));

		// A negative offset runs the dashes backwards: 500 units in 10 s is 50 patterns of 10.
		Verify(() => linkStyle.Duration == TimeSpan.FromSeconds(10));
		Verify(() => linkStyle.Tracks.Single().Target == "A-->B");
		Verify(() => linkStyle.Tracks.Single().Keyframes[1].Value == new AnimationDash([6, 4], 0));
	}

	[Test]
	public void AStyleReplacesTheAnimationClassesOffsetAndAnimationButNotItsPattern()
	{
		var animation = Animated("""
			flowchart LR
			  A e1@--> B
			  e1@{ animate: true }
			  linkStyle 0 stroke-dasharray: 3,stroke-dashoffset: 140,animation: dash 2s linear infinite
			""")!.Animation;

		// The class's 9,5 is important, and 140 units in 2 s is 70 a second.
		Verify(() => animation.Duration == TimeSpan.FromSeconds(2));
		Verify(() => animation.Tracks.Single().Keyframes[0].Value == new AnimationDash([9, 5], 140));
		Verify(() => animation.Tracks.Single().Keyframes[1].Value == new AnimationDash([9, 5], 0));
	}

	[Test]
	[Arguments("classDef flow stroke-dasharray: 5 5,animation: dash 3s ease-in-out infinite\n  class e1 flow")]
	[Arguments("classDef once animation: 2s dash,stroke-dashoffset: 100\n  class e1 once")]
	[Arguments("classDef foreign stroke-dasharray: 5 5,stroke-dashoffset: 100,animation: spin 1s linear infinite\n  class e1 foreign")]
	[Arguments("classDef frame stroke-dasharray: 5 5,stroke-dashoffset: 100,animation: edge-animation-frame 1s linear infinite\n  class e1 frame")]
	[Arguments("e1@{ animate: true }\n  linkStyle 0 animation: dash 0s linear infinite")]
	public void DashesABrowserDoesNotMoveAreNoFlow(string styles)
	{
		var source = $"flowchart LR\n  A e1@--> B\n  {styles}\n";
		var rendered = Mermaid.Default.Render(source, Attributes);

		Verify(() => !rendered.IsAnimated && rendered.Animation is null);
		Verify(() => rendered.Svg == Mermaid.Default.RenderSvg(source, Attributes));
	}

	[Test]
	public void StepEdgesAreTravelsInTheirStepsAtTheStepDuration()
	{
		var animation = Animated(Steps)!.Animation;

		Verify(() => animation.Duration == TimeSpan.FromSeconds(1.5) && animation.Hold == TimeSpan.Zero && animation.Loop);
		Verify(() => animation.Steps.Select(s => (s.Begin.TotalSeconds, s.End.TotalSeconds)).SequenceEqual([(0, 0.5), (0.5, 1), (1, 1.5)]));
		Verify(() => animation.Steps[0] is { Label: "Client → API", From: "Client", To: "API" });
		Verify(() => animation.Steps[1] is { Label: "Step 2", From: null, To: null });
		Verify(() => animation.Steps[2] is { Label: "lookup", From: "API", To: "Cache" });

		Verify(() => animation.Tracks.Select(t => t.Target).SequenceEqual(["e1", "e2", "e3"]));
		foreach (var track in animation.Tracks)
		{
			Verify(() => track.Property == AnimationProperty.Travel && track.Travel!.Dot == AnimationDot.Default && track.Travel.Ease == AnimationEase.Linear);
			Verify(() => track.Travel!.Highlight == new AnimationHighlight(4, 0.6, track.End));
			Verify(() => track.Travel!.Duration == TimeSpan.FromSeconds(0.5));
		}

		Verify(() => animation.Tracks[0].Begin == TimeSpan.Zero && animation.Tracks[1].Begin == TimeSpan.FromSeconds(1) && animation.Tracks[2].Begin == TimeSpan.FromSeconds(1));
	}

	[Test]
	public void StepNumbersKeepTheirBadgesInTheLayers()
	{
		var source = Steps.Replace("stepDuration: 0.5", "stepDuration: 0.5\n    stepNumbers: true", StringComparison.Ordinal);
		var animated = Animated(source)!;
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		Verify(() => Count(still, "edge-step-badge") > 0);
		Verify(() => Count(animated.Base, "edge-step-badge") + animated.Layers.Sum(l => Count(l.Svg, "edge-step-badge")) == Count(still, "edge-step-badge"));
		Verify(() => Count(animated.FrameAt(TimeSpan.FromSeconds(0.25)), "edge-step-badge") == Count(still, "edge-step-badge"));
	}

	[Test]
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
		Verify(() => animation.Duration == TimeSpan.FromSeconds(2) && animation.Hold == TimeSpan.FromSeconds(1));
		Verify(() => animation.Steps.Count == 2);
		Verify(() => animation.Tracks.Count(t => t.Target == "e1") == 1 && animation.Tracks.Single(t => t.Target == "e1").Begin == TimeSpan.FromSeconds(1));
		Verify(() => animation.Tracks.Count(t => t.Target == "e2") == 1 && animation.Tracks.Single(t => t.Target == "e2").Begin == TimeSpan.FromSeconds(1));
		var e3 = animation.Tracks[^1];
		Verify(() => e3.Target == "e3" && e3.Property == AnimationProperty.Dash && e3.End == animation.Duration);
		Verify(() => e3.Keyframes[1].Value == new AnimationDash([9, 5], 900 - (3 * 14)));
	}

	[Test]
	public void StepsPastTheBlockAddALastStep()
	{
		var animation = Animated("---\nanimation: build\n---\nflowchart LR\n  A e1@--> B\n  e1@{ step: 4 }\n")!.Animation;

		Verify(() => animation.Duration == TimeSpan.FromSeconds(4));
		Verify(() => animation.Steps.Count == 3 && animation.Steps[2] is { Label: "Step 3", From: null, To: null });
		Verify(() => animation.Steps[2].Begin == animation.Steps[1].End && animation.Steps[2].End == animation.Duration);
		var travel = animation.Tracks.Single(t => t.Property == AnimationProperty.Travel);
		Verify(() => travel.Begin == TimeSpan.FromSeconds(3) && travel.End == TimeSpan.FromSeconds(4));
	}

	[Test]
	public void TheManifestKeepsTheSchemasRulesInBothForms()
	{
		foreach (var source in new[] { Fast, Steps, Steps.Replace("---\nconfig:", "---\nanimation: trace\nconfig:", StringComparison.Ordinal) })
		{
			var animated = Animated(source)!;

			var file = ManifestRules.Problems(animated.Manifest, bundle: false);
			var bundle = ManifestRules.Problems(animated.WriteBundle(), bundle: true);
			Verify(() => file.Count == 0, $"{string.Join('\n', file)}");
			Verify(() => bundle.Count == 0, $"{string.Join('\n', bundle)}");
		}
	}

	[Test]
	public void AFlowsFramesMoveTheDashesFromTheStill()
	{
		var animated = Animated(Fast)!;
		var still = Mermaid.Default.RenderSvg(Fast, Attributes);

		Verify(() => animated.FrameAt(TimeSpan.Zero) == still);
		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(10)));
		var dashes = AttributeStyles.FoldDashes([9, 5], 900 - (64 * 14 / 2.0));
		Verify(() => frame.Contains($"stroke-dasharray=\"{dashes}\"", StringComparison.Ordinal), frame);
		Verify(() => frame != still);
	}

	[Test]
	public void AStepsFramesRunItsDotAndShowItsHighlight()
	{
		var animated = Animated(Steps)!;
		var still = Mermaid.Default.RenderSvg(Steps, Attributes);

		var moving = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(0.25)));
		Verify(() => Regex.IsMatch(moving, "<circle cx=\"[-0-9.]+\" cy=\"[-0-9.]+\" r=\"4\""), moving);
		Verify(() => Count(moving, "stroke-width=\"4\" stroke-opacity=\"0.6\"") == 1);

		// Step 3 travels e2 and e3, and its end shows their highlights and no dot.
		var last = SvgDocuments.Checked(animated.FrameAtStep(2));
		Verify(() => !last.Contains("<circle", StringComparison.Ordinal));
		Verify(() => Count(last, "stroke-width=\"4\" stroke-opacity=\"0.6\"") == 2);
		var empty = SvgDocuments.Checked(animated.FrameAtStep(1));
		Verify(() => empty == still);
	}

	[Test]
	public void TheStylesheetOutputKeepsMermaidsAnimation()
	{
		foreach (var source in new[] { Fast, Steps })
		{
			var svg = Mermaid.Default.RenderSvg(source);

			Verify(() => !svg.Contains("stm-anim", StringComparison.Ordinal) && !svg.Contains("<metadata", StringComparison.Ordinal));
			Verify(() => Mermaid.Default.Render(source).Svg == svg);
			Verify(() => Mermaid.Default.Render(source, Attributes).Svg == Mermaid.Default.RenderSvg(source, Attributes));
		}

		Verify(() => Mermaid.Default.RenderSvg(Fast).Contains("edge-animation-fast", StringComparison.Ordinal));
		Verify(() => Mermaid.Default.RenderSvg(Steps).Contains("<animateMotion", StringComparison.Ordinal));
	}

	[Test]
	public void EdgeAnimationsPastTheLimitsAreLeftOutWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var options = new RenderOptions { Limits = ResourceLimits.Default with { MaxAnimationDuration = TimeSpan.FromSeconds(10) }, Diagnostics = diagnostics };

		var alone = Animated(Fast, options);
		// With a block a flow takes the block's cycle, and a step past it makes the cycle longer.
		var withBlock = Animated("---\nanimation: build\n---\nflowchart LR\n  A e1@--> B\n  e1@{ step: 20 }\n", options);

		Verify(() => alone is null);
		Verify(() => withBlock is not null && withBlock.Animation.Tracks.All(t => t.Property == AnimationProperty.Opacity));
		Verify(() => diagnostics.Count == 2 && diagnostics.TrueForAll(d => d.Severity == DiagnosticSeverity.Warning && d.Message.Contains("MaxAnimationDuration", StringComparison.Ordinal)));

		var few = Animated(Steps, new RenderOptions { Limits = ResourceLimits.Default with { MaxAnimationTracks = 2 } });
		Verify(() => few is null);
	}

	[Test]
	public void ADisabledAnimationDrawsTheStill()
	{
		var rendered = Mermaid.Default.Render(Fast, Attributes with { Animation = AnimationOptions.Default with { Enabled = false } });

		Verify(() => !rendered.IsAnimated && rendered.Svg == Mermaid.Default.RenderSvg(Fast, Attributes));
	}

	[Test]
	public void AFlowchartWithoutEdgeAnimationsMayNotAnimateItsEdges()
	{
		var plain = (FlowchartDocument)Mermaid.Default.Parse("flowchart LR\n  A e1@--> B\n  classDef hot fill:#f00\n  class A hot\n");
		var animated = (FlowchartDocument)Mermaid.Default.Parse(Fast);
		var styled = (FlowchartDocument)Mermaid.Default.Parse("flowchart LR\n  A --> B\n  linkStyle default animation: dash 2s\n");

		Verify(() => !FlowchartEdgeAnimations.MayAnimate(plain));
		Verify(() => FlowchartEdgeAnimations.MayAnimate(animated) && FlowchartEdgeAnimations.MayAnimate(styled));
	}

	[Test]
	public void TheParsedDocumentHasNoAnimationWithoutABlock()
	{
		var document = Mermaid.Default.Parse(Fast);

		Verify(() => document.Animation is null);
	}

	private static AnimatedSvg? Animated(string source, RenderOptions? options = null) => Mermaid.Default.Render(source, options).Animation;

	private static int Count(string text, string part) => (text.Length - text.Replace(part, "", StringComparison.Ordinal).Length) / part.Length;
}
