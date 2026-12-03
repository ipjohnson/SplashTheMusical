using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

public class FlowchartAnimationTests
{
	private const string Steps = """
		---
		config:
		  layout: dagre
		  flowchart:
		    stepNumbers: true
		    stepDuration: 0.5
		---
		flowchart LR
		  A e1@--> B
		  B e2@--> C
		  linkStyle 1 stroke:#e33
		  e1@{ step: 1 }
		  e2@{ step: 2 }
		""";

	private static string Render(string source, SvgOutput? output = null) =>
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { SvgId = "s", Output = output ?? SvgOutput.Stylesheet }));

	[Test]
	[Arguments("e1@{ animate: true }", "edge-animation-fast")]
	[Arguments("e1@{ animation: slow }", "edge-animation-slow")]
	[Arguments("e1@{ animation: fast }", "edge-animation-fast")]
	[Arguments("e1@{ animate: true, animation: slow }", "edge-animation-slow")]
	public void AnAnimatedEdgeCarriesItsClass(string data, string animation)
	{
		var svg = Render($"flowchart LR\n  A e1@--> B\n  {data}\n");

		Verify(svg.Contains($"flowchart-link {animation}\"", StringComparison.Ordinal));
		Verify(svg.Contains($"#s .{animation}{{stroke-dasharray:9,5!important;", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("e1@{ animation: false }")]
	[Arguments("e1@{ animation: fast }\n  e1@{ animation: false }")]
	[Arguments("e1@{ animate: false }")]
	public void AFalsyAnimationGivesNoClass(string data) =>
		Verify(!Render($"flowchart LR\n  A e1@--> B\n  {data}\n").Contains("flowchart-link edge-animation", StringComparison.Ordinal));

	[Test]
	public void AClassDefAnimationReachesTheClassRuleAndTheEdge()
	{
		var svg = Render("flowchart LR\n  A e1@--> B\n  classDef flow animation: dash 3s ease-in-out infinite\n  class e1 flow\n");

		Verify(svg.Contains("#s .flow&gt;*{animation:3s ease-in-out 0s infinite normal none running dash!important;}", StringComparison.Ordinal));
		Verify(svg.Contains("{animation:3s ease-in-out 0s infinite normal none running dash;}", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("animation: dash 2s", "2s ease 0s 1 normal none running dash")]
	[Arguments("animation: 500ms LINEAR dash 3", "500ms linear 0s 3 normal none running dash")]
	[Arguments("animation: edge-animation-frame infinite 1.50s", "1.5s ease 0s infinite normal none running edge-animation-frame")]
	[Arguments("animation: inherit", "inherit")]
	public void AnAnimationOfTheStylesheetsOwnKeyframesIsKept(string declaration, string value) =>
		Verify(CssDeclaration.FromSource(declaration, important: false)?.Value == value);

	[Test]
	[Arguments("animation: spin 1s linear")]
	[Arguments("animation: Dash 1s")]
	[Arguments("animation: 1s linear")]
	[Arguments("animation: dash dash 1s")]
	[Arguments("animation: dash 1s 2s")]
	[Arguments("animation: dash 1s reverse")]
	[Arguments("animation: dash -1s")]
	[Arguments("animation: dash 1s steps(4)")]
	[Arguments("animation: dash 1s cubic-bezier(0,0,1,1)")]
	[Arguments("animation: dash 1s url(x)")]
	[Arguments("animation: dash 1s}#x{fill:red")]
	[Arguments("animation: dash 1px")]
	public void AnyOtherAnimationIsRefused(string declaration) =>
		Verify(() => CssDeclaration.FromSource(declaration, important: false) is null);

	[Test]
	public void AStepEdgeDrawsADotAndAHighlightThatPlayInTurn()
	{
		var svg = Render(Steps);

		Verify(svg.Contains("<path class=\"edge-step-highlight\" aria-hidden=\"true\" d=\"M", StringComparison.Ordinal));
		Verify(svg.Contains("<animateMotion id=\"step_s_2d_e1_2d_step\" path=\"M", StringComparison.Ordinal));
		Verify(svg.Contains("dur=\"0.5s\" begin=\"0s;step_s_2d_e1_2d_step.end+0.5s\" fill=\"remove\"/>", StringComparison.Ordinal));
		Verify(svg.Contains("dur=\"0.5s\" begin=\"0.5s;step_s_2d_e2_2d_step.end+0.5s\" fill=\"remove\"/>", StringComparison.Ordinal));
		Verify(svg.Contains("<animateTransform attributeName=\"transform\" type=\"scale\" values=\"1;1\" dur=\"0.5s\" begin=\"step_s_2d_e2_2d_step.begin\" fill=\"remove\"/>", StringComparison.Ordinal));
		Verify(svg.Contains("data-step=\"2\" fill=\"#e33\" stroke=\"none\">", StringComparison.Ordinal));
		Verify(svg.Contains("@media (prefers-reduced-motion: reduce){#s .edge-step-dot,#s .edge-step-highlight{display:none;}}", StringComparison.Ordinal));
		Verify(svg.Contains("<g class=\"edge-step-badges\"><g class=\"edge-step-badge\" transform=\"translate(", StringComparison.Ordinal));
		Verify(svg.Contains("<circle r=\"9\" fill=\"#e33\"/><text text-anchor=\"middle\" dominant-baseline=\"central\" font-size=\"11\"", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputDrawsTheStillDiagramWithItsBadges()
	{
		var svg = Render(Steps, SvgOutput.Attributes);

		Verify(!svg.Contains("<animate", StringComparison.Ordinal));
		Verify(!svg.Contains("edge-step-dot", StringComparison.Ordinal));
		Verify(!svg.Contains("edge-step-highlight", StringComparison.Ordinal));
		Verify(svg.Contains("class=\"edge-step-badge\"", StringComparison.Ordinal));
		Verify(!svg.Contains("pointer-events", StringComparison.Ordinal));
	}

	[Test]
	public void TheCompactOutputKeepsTheStepMarksAndTheirIds()
	{
		var compact = new Mermaid(new MermaidOptions { Look = Looks.CompactLook.LookName }, looks: [Looks.CompactLook.Instance]);
		var svg = SvgDocuments.Checked(compact.RenderSvg(Steps, new RenderOptions { SvgId = "s" }));

		Verify(svg.Contains("<animateMotion id=\"step_s_2d_e1_2d_step\"", StringComparison.Ordinal));
		Verify(svg.Contains("begin=\"step_s_2d_e1_2d_step.begin\"", StringComparison.Ordinal));
		Verify(svg.Contains("class=\"edge-step-badge\"", StringComparison.Ordinal));
		Verify(svg.Contains("prefers-reduced-motion", StringComparison.Ordinal));
	}

	[Test]
	public void WithoutStepNumbersAStepEdgeHasNoBadge()
	{
		var svg = Render("flowchart LR\n  A e1@--> B\n  e1@{ step: 1 }\n");

		Verify(svg.Contains("edge-step-dot", StringComparison.Ordinal));
		Verify(!svg.Contains("edge-step-badge", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("e1@{ step: 0 }")]
	[Arguments("e1@{ step: 1.5 }")]
	[Arguments("e1@{ step: -2 }")]
	public void AStepThatIsNotAPositiveIntegerDrawsNothing(string data)
	{
		var svg = Render($"flowchart LR\n  A e1@--> B\n  {data}\n");

		Verify(!svg.Contains("edge-step", StringComparison.Ordinal));
		Verify(!svg.Contains("prefers-reduced-motion", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("s-e1-step", "step_s_2d_e1_2d_step")]
	[Arguments("a b", "step_a_20_b")]
	[Arguments("é", "step__e9_")]
	[Arguments("😀", "step__1f600_")]
	public void AnAnimationIdKeepsLettersAndDigits(string value, string id) =>
		Verify(FlowchartRenderer.AnimationId(value) == id);

	[Test]
	[Arguments("M164,30.333333333333336L200,30", "translate(164,30.333333333333336) scale(0)")]
	[Arguments("  m -1.5e2 4 l1,1", "translate(-1.5e2,4) scale(0)")]
	[Arguments("L1,2", "scale(0)")]
	[Arguments("M1", "scale(0)")]
	public void AStepMarkIsParkedAtThePathsStart(string path, string transform) =>
		Verify(FlowchartRenderer.ParkedTransform(path) == transform);

	[Test]
	[Arguments("#333333", "white", "#131300", "white")]
	[Arguments("#e33", "white", "#131300", "#131300")]
	[Arguments("#ffffff", "#ffffff", "#eeeeee", "#000000")]
	[Arguments("#777777", "#808080", "#888888", "#000000")]
	public void TheBadgeNumberIsReadableOnItsCircle(string fill, string background, string text, string expected) =>
		Verify(FlowchartStepBadges.TextColor(fill, [background, text]) == expected);

	[Test]
	public void AnUnreadableColourHasNoContrast() =>
		Verify(() => FlowchartStepBadges.ContrastRatio("not a colour", "#ffffff") == 0);
}
