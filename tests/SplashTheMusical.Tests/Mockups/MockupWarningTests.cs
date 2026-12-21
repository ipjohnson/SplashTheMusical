using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// The warnings that come with a mockup's picture in <see cref="RenderOptions.Diagnostics"/>: a text cut by its box, a
/// box outside the canvas, a rule that matches no element, and text under a contrast of 4.5 to 1.
/// </summary>
public class MockupWarningTests
{
	private static readonly MermaidOptions NoDeadline = new() { Limits = ResourceLimits.Default with { RenderDeadline = null } };

	/// <summary>Measures each character as 9.25 px, so 'Delete version 1' is 148 px wide.</summary>
	private static readonly Mermaid Fixed = new(NoDeadline, [Mockup.Module], textMeasurer: new FixedWidth());

	private static readonly Mermaid Stm = new(NoDeadline, [Mockup.Module]);

	private static (string Svg, List<MermaidDiagnostic> Diagnostics) Render(Mermaid mermaid, string source, string? state = null)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var svg = mermaid.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics, State = state });
		return (svg, diagnostics);
	}

	[VerifyTest]
	[Row("", "runs past it")]
	[Row("; overflow: hidden", "is cut")]
	public void ATextWiderThanItsBoxIsAWarningThatNamesBothWidthsAndIsStillDrawn(string clip, string how)
	{
		var (svg, diagnostics) = Render(Fixed, $"mockup\npreset: none\nstyle: |\n  .narrow {{ width: 96px; white-space: nowrap{clip} }}\nbody:\n  - .narrow: Delete version 1\n");

		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.Line, warning.Column).Should().Be((DiagnosticSeverity.Warning, "TextCut", 6, 5));
		warning.Message.Should().Be($"The text 'Delete version 1' is 148 px wide in a box of 96 px, and {how}. Give its box more room, or the text fewer words.");
		svg.Should().Contain(">Delete version 1</text>");
	}

	[VerifyTest]
	public void ATextAnEllipsisCutsIsAWarningAndIsDrawnWithTheEllipsis()
	{
		var (svg, diagnostics) = Render(Fixed, "mockup\npreset: none\nstyle: |\n  .narrow { width: 96px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis }\nbody:\n  - .narrow: Delete version 1\n");

		Single(diagnostics).Message.Should().Be("The text 'Delete version 1' is 148 px wide in a box of 96 px, and is cut with an ellipsis. Give its box more room, or the text fewer words.");
		svg.Should().Contain("…</text>");
	}

	[VerifyTest]
	public void ATextTallerThanABoxOfAFixedHeightIsAWarning()
	{
		var (_, diagnostics) = Render(Fixed, "mockup\npreset: none\nstyle: |\n  .short { width: 96px; height: 20px; overflow: hidden; line-height: 20px }\nbody:\n  - .short: one two three four\n");

		Single(diagnostics).Message.Should().Be("The text 'one two three four' is 2 lines, 40 px tall, in a box 20 px tall, and is cut. Give its box more room, or the text fewer words.");
	}

	[VerifyTest]
	public void AFieldsValueWiderThanTheFieldIsAWarning()
	{
		var (svg, diagnostics) = Render(Fixed, "mockup\npreset: none\nbody:\n  - input: { value: Delete version 1, style: \"width: 96px; padding: 0; border-width: 0\" }\n");

		var warning = Single(diagnostics);
		(warning.Code, warning.Line, warning.Column).Should().Be(("TextCut", 4, 5));
		warning.Message.Should().Be("The text 'Delete version 1' is 148 px wide in a box of 96 px, and is cut with an ellipsis. Give its box more room, or the text fewer words.");
		svg.Should().Contain("…</text>");
	}

	[VerifyTest]
	public void ATextThatFitsAndTheDefaultPresetsScreenGiveNoWarning()
	{
		Render(Fixed, "mockup\npreset: none\nstyle: |\n  .wide { width: 160px; white-space: nowrap }\nbody:\n  - .wide: Delete version 1\n").Diagnostics.Should().BeEmpty();
		var screen = "mockup\nbody:\n  - .toolbar:\n      - h3: Plans\n      - .spacer:\n      - button.primary: New plan\n  - .card:\n      - h4: Ship the editor\n      - p.muted: Twelve of fourteen steps are done.\n";
		var diagnostics = Render(Stm, screen).Diagnostics;
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
	}

	[VerifyTest]
	public void AWarningOfAnElementDrawnInEveryStateIsGivenOnce()
	{
		var (_, diagnostics) = Render(Fixed, "mockup\npreset: none\nstates: [A, B]\nstyle: |\n  .narrow { width: 96px; white-space: nowrap }\nbody:\n  - .narrow: Delete version 1\n");

		Single(diagnostics).Code.Should().Be("TextCut");
	}

	[VerifyTest]
	public void ABoxPastTheCanvasIsAWarningAndWhatIsInsideItIsNot()
	{
		const string source = """
			mockup
			preset: none
			canvas: { width: 200 }
			style: |
			  .wide { width: 300px; height: 40px; background: #dddddd }
			  .inner { width: 280px; height: 20px }
			  .clip { width: 100px; height: 40px; overflow: hidden }
			body:
			  - .wide:
			      - .inner:
			  - .clip:
			      - .inner:
			""";

		var (svg, diagnostics) = Render(Stm, source);

		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.Line, warning.Column).Should().Be((DiagnosticSeverity.Warning, "OffCanvas", 9, 5));
		warning.Message.Should().Be("'.wide' is drawn outside the canvas of 200 by 80 px: it ends 100 px right of it. Make it smaller or move it, or give the canvas room for it, such as 'canvas: { width: 300 }'.");
		svg.Should().Contain("width=\"300\"");
	}

	[VerifyTest]
	public void APositionedBoxAboveAndLeftOfTheCanvasIsAWarning()
	{
		var (_, diagnostics) = Render(Stm, "mockup\npreset: none\ncanvas: { width: 200, height: 100 }\nstyle: |\n  .badge { position: absolute; top: -10px; left: -4px; width: 20px; height: 20px }\nbody:\n  - .badge:\n");

		Single(diagnostics).Message.Should().Be("'.badge' is drawn outside the canvas of 200 by 100 px: it starts 4 px left of it and starts 10 px above it. Make it smaller or move it.");
	}

	[VerifyTest]
	public void APositionedBoxIsReportedUnlessABoxThatClipsItHoldsIt()
	{
		const string source = """
			mockup
			preset: none
			canvas: { width: 200, height: 100 }
			style: |
			  .clip { overflow: hidden; height: 40px }
			  .held { position: relative; overflow: hidden; height: 40px }
			  .escapes, .clipped, .moved { position: absolute; left: 180px; width: 40px; height: 10px }
			  .moved { position: relative; left: 190px }
			body:
			  - .clip:
			      - .escapes:
			      - .moved:
			  - .held:
			      - .clipped:
			""";

		var (_, diagnostics) = Render(Stm, source);

		var warning = Single(diagnostics);
		(warning.Code, warning.Line, warning.Column).Should().Be(("OffCanvas", 11, 9));
		warning.Message.Should().StartWith("'.escapes' is drawn outside the canvas");
	}

	[VerifyTest]
	public void ASelectorThatMatchesNoElementIsAWarningAtTheSelector()
	{
		const string source = """
			mockup
			preset: none
			style: |
			  .card, .crad { padding: 4px }
			  :root.dark .card { color: #ffffff }
			body:
			  - .card: Draft the plan
			""";

		var (_, diagnostics) = Render(Stm, source);

		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.Line, warning.Column).Should().Be((DiagnosticSeverity.Warning, "UnmatchedRule", 4, 10));
		warning.Message.Should().Be("The selector '.crad' matches no element, so its rule draws nothing. Check its tags, classes and ids against the elements of body.");
	}

	[VerifyTest]
	public void ASelectorThatMatchesInAStateTheRenderDoesNotDrawIsNotAWarning()
	{
		const string source = """
			mockup
			preset: none
			states: [Empty, List]
			style: |
			  .state-list .row { padding: 4px }
			body:
			  - .row: { in: [List] }
			""";

		Render(Stm, source, state: "Empty").Diagnostics.Should().BeEmpty();
	}

	[VerifyTest]
	public void TextUnderAContrastOfFourAndAHalfToOneIsAWarning()
	{
		const string source = """
			mockup
			preset: none
			style: |
			  .faint { color: #aaaaaa }
			  .grey { color: #767676 }
			  .night { background: #222222; color: #444444 }
			body:
			  - p.faint: Draft the plan
			  - p.grey: Readable grey
			  - .night:
			      - p: Dark on dark
			  - input: { placeholder: Search }
			""";

		var (svg, diagnostics) = Render(Stm, source);

		VerifyEquivalent(diagnostics.Select(d => (d.Code, d.Line, d.Column)).ToList(), new List<(string?, int, int)> { ("LowContrast", 8, 5), ("LowContrast", 11, 9) });
		diagnostics[0].Message.Should().Be("The text 'Draft the plan' is rgb(170, 170, 170) on rgb(255, 255, 255), a contrast of 2.3 to 1, under 4.5 to 1. Give it a darker or a lighter color, or its box another background.");
		diagnostics[1].Message.Should().StartWith("The text 'Dark on dark' is rgb(68, 68, 68) on rgb(34, 34, 34), a contrast of 1.6 to 1");
		svg.Should().Contain(">Draft the plan</text>");
	}

	[VerifyTest]
	public void ATextOnAHalfTransparentBackgroundIsMeasuredOnWhatShowsThrough()
	{
		var (_, diagnostics) = Render(Stm, "mockup\npreset: none\nstyle: |\n  .veil { background: rgba(0, 0, 0, 0.35); color: #ffffff }\nbody:\n  - .veil: Hidden in the veil\n");

		Single(diagnostics).Message.Should().StartWith("The text 'Hidden in the veil' is rgb(255, 255, 255) on rgb(166, 166, 166), a contrast of 2.4 to 1");
	}

	private sealed class FixedWidth : ITextMeasurer
	{
		public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font) => new(9.25 * text.Length, 12, 4);
	}
}
