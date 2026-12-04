using SplashTheMusical.Animations;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary><see cref="AnimationOptions"/> on <see cref="MermaidOptions"/> and <see cref="RenderOptions"/>: drop, refuse and disable.</summary>
public class AnimationOptionsTests
{
	private const string Body = "flowchart LR\n  Client e1@--> API";

	private static readonly string Broken = Source(
		"tracks:\n  - target: Clinet\n    opacity: [{ at: 0s, value: 0 }]\n  - target: API\n    opacity: [{ at: 0s, value: 0 }]",
		Body);

	private static readonly string Overlapping = Source(
		"tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 0 }, { at: 2s, value: 1 }]\n  - target: API\n    opacity: [{ at: 1s, value: 1 }]",
		Body);

	private static readonly AnimationOptions Refuse = new() { OnProblem = AnimationProblemMode.Refuse };

	[Test]
	public void TheDefaultsDropProblemsAndStartPaused()
	{
		var options = AnimationOptions.Default;
		Verify(() => options.Enabled && !options.Autoplay && options.OnProblem == AnimationProblemMode.Drop);
		Verify(() => MermaidOptions.Default.Animation == AnimationOptions.Default);
		Verify(() => new RenderOptions().Animation == null);
	}

	[Test]
	public void DropAddsEachProblemToTheDiagnosticsWithItsCode()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = Mermaid.Default.RenderSvg(Broken, new RenderOptions { Diagnostics = diagnostics });

		Verify(() => svg.StartsWith("<svg", StringComparison.Ordinal));
		var diagnostic = diagnostics.Single();
		Verify(() => diagnostic.Code == "STM-A001" && diagnostic.Severity == DiagnosticSeverity.Error);
		Verify(() => diagnostic.Line == 4 && diagnostic.Column == 15);
		Verify(() => diagnostic.Message.EndsWith("(did you mean 'Client'?)", StringComparison.Ordinal));
	}

	[Test]
	public void RefuseOnTheRenderThrowsOnTheFirstError()
	{
		var document = Mermaid.Default.Parse(Broken);
		var exception = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(document, new RenderOptions { Animation = Refuse }));
		Verify(() => exception.Diagnostics.Single().Code == "STM-A001");

		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(Broken, new RenderOptions { Animation = Refuse }));
	}

	[Test]
	public void RefuseOnTheInstanceRefusesTheParse()
	{
		var mermaid = new Mermaid(new MermaidOptions { Animation = Refuse });
		Verify(() => !mermaid.TryParse(Broken, out _, out var diagnostics) && diagnostics.Single().Code == "STM-A001");
		Throws<MermaidParseException>(() => mermaid.Parse(Broken));

		var dropped = mermaid.RenderSvg(Broken, new RenderOptions { Animation = AnimationOptions.Default });
		Verify(() => dropped.StartsWith("<svg", StringComparison.Ordinal));
	}

	[Test]
	public void RefuseKeepsWarnings()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(new MermaidOptions { Animation = Refuse });
		mermaid.RenderSvg(Overlapping, new RenderOptions { Diagnostics = diagnostics });
		Verify(() => diagnostics.Single() is { Code: "STM-A007", Severity: DiagnosticSeverity.Warning });
	}

	[Test]
	public void ADisabledAnimationReportsAndRefusesNothing()
	{
		var disabled = new AnimationOptions { Enabled = false, OnProblem = AnimationProblemMode.Refuse };
		var diagnostics = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(new MermaidOptions { Animation = disabled });
		var document = mermaid.Parse(Broken);
		mermaid.RenderSvg(document, new RenderOptions { Diagnostics = diagnostics });

		Verify(() => diagnostics.Count == 0);
		Verify(() => document.Animation!.Problems.Count == 1);
	}

	[Test]
	public void ADocumentWithoutProblemsDrawsInTheAttributeOutputAsWithoutTheBlock()
	{
		var animated = Source("tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 0 }]", Body);
		var diagnostics = new List<MermaidDiagnostic>();
		var withBlock = Mermaid.Default.RenderSvg(animated, new RenderOptions { Diagnostics = diagnostics, Animation = Refuse, Output = SvgOutput.Attributes });
		var without = Mermaid.Default.RenderSvg(Body, new RenderOptions { Output = SvgOutput.Attributes });

		Verify(() => diagnostics.Count == 0);
		Verify(() => withBlock == without);
	}
}
