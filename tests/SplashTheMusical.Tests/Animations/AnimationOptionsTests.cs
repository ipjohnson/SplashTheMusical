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

	[VerifyTest]
	public void TheDefaultsDropProblemsAndPlayOnLoad()
	{
		var options = AnimationOptions.Default;
		options.Enabled.Should().BeTrue();
		options.Autoplay.Should().BeTrue();
		options.OnProblem.Should().Be(AnimationProblemMode.Drop);
		MermaidOptions.Default.Animation.Should().Be(AnimationOptions.Default);
		new RenderOptions().Animation.Should().BeNull();
	}

	[VerifyTest]
	public void DropAddsEachProblemToTheDiagnosticsWithItsCode()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = Mermaid.Default.RenderSvg(Broken, new RenderOptions { Diagnostics = diagnostics });

		svg.Should().StartWith("<svg");
		var diagnostic = diagnostics.Single();
		diagnostic.Code.Should().Be("STM-A001");
		diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
		diagnostic.Line.Should().Be(4);
		diagnostic.Column.Should().Be(15);
		diagnostic.Message.Should().EndWith("(did you mean 'Client'?)");
	}

	[VerifyTest]
	public void RefuseOnTheRenderThrowsOnTheFirstError()
	{
		var document = Mermaid.Default.Parse(Broken);
		var exception = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(document, new RenderOptions { Animation = Refuse }));
		exception.Diagnostics.Single().Code.Should().Be("STM-A001");

		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(Broken, new RenderOptions { Animation = Refuse }));
	}

	[VerifyTest]
	public void RefuseOnTheInstanceRefusesTheParse()
	{
		var mermaid = new Mermaid(new MermaidOptions { Animation = Refuse });
		(!mermaid.TryParse(Broken, out _, out var diagnostics) && diagnostics.Single().Code == "STM-A001").Should().BeTrue();
		Throws<MermaidParseException>(() => mermaid.Parse(Broken));

		var dropped = mermaid.RenderSvg(Broken, new RenderOptions { Animation = AnimationOptions.Default });
		dropped.Should().StartWith("<svg");
	}

	[VerifyTest]
	public void RefuseKeepsWarnings()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(new MermaidOptions { Animation = Refuse });
		mermaid.RenderSvg(Overlapping, new RenderOptions { Diagnostics = diagnostics });
		(diagnostics.Single() is { Code: "STM-A007", Severity: DiagnosticSeverity.Warning }).Should().BeTrue();
	}

	[VerifyTest]
	public void ADisabledAnimationReportsAndRefusesNothing()
	{
		var disabled = new AnimationOptions { Enabled = false, OnProblem = AnimationProblemMode.Refuse };
		var diagnostics = new List<MermaidDiagnostic>();
		var mermaid = new Mermaid(new MermaidOptions { Animation = disabled });
		var document = mermaid.Parse(Broken);
		mermaid.RenderSvg(document, new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().BeEmpty();
		document.Animation!.Problems.Should().HaveCount(1);
	}

	[VerifyTest]
	public void ADocumentWithoutProblemsDrawsInTheAttributeOutputAsWithoutTheBlock()
	{
		var animated = Source("tracks:\n  - target: API\n    opacity: [{ at: 0s, value: 0 }]", Body);
		var diagnostics = new List<MermaidDiagnostic>();
		var withBlock = Mermaid.Default.RenderSvg(animated, new RenderOptions { Diagnostics = diagnostics, Animation = Refuse, Output = SvgOutput.Attributes });
		var without = Mermaid.Default.RenderSvg(Body, new RenderOptions { Output = SvgOutput.Attributes });

		diagnostics.Should().BeEmpty();
		withBlock.Should().Be(without);
	}
}
