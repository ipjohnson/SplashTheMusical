using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Cynefin;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The Cynefin layout and renderer: the seeded boundaries, the item badges, confusion's overflow, the arrows, the
/// title, the styles and both SVG outputs. The expected values are mermaid.js 12.3.0's SVG of the corpus cases named.
/// </summary>
public class CynefinRenderTests
{
	private const string Transitions =
		"cynefin-beta\n  title Strategy Categorization\n  complex\n  \"Market research\"\n  complicated\n  \"Competitive analysis\"\n"
		+ "  clear\n  \"Standard pricing\"\n  chaotic\n  \"Crisis management\"\n"
		+ "  complex --> complicated : \"Pattern identified\"\n  complicated --> clear : \"Best practice codified\"\n"
		+ "  clear --> chaotic : \"Complacency\"\n  chaotic --> complex : \"Stabilized\"\n";

	[VerifyTest]
	public void TheBoundariesAreMermaidJssForTheSameSvgId()
	{
		// corpus/cynefin/e2e-cynefin-pr-check-should-render-cynefin-with-accessibility-directives, whose oracle SVG id is this.
		var layout = Layout("cynefin-beta\n  complex\n    \"a\"\n", "mjse2ecynefinprcheckshouldrendercynefinwithaccessibilitydirectives");
		SvgText.Format(layout.Boundaries[0]).Should().Be("M402.99816439300776,0 C411.45944321807474,42.857142857142854 390.63630744162947,42.857142857142854 399.09758626669645,85.71428571428571 C387.97345742955804,128.57142857142856 403.8667238764465,128.57142857142856 392.74259503930807,171.42857142857142 C394.7235494982451,214.28571428571428 392.29064857028425,214.28571428571428 394.2716030292213,257.1428571428571 C387.02599687781185,300 412.1502282926813,300 404.90462214127183,342.85714285714283 C416.0124983591959,385.71428571428567 387.3363388599828,385.71428571428567 398.44421507790685,428.57142857142856 C395.465299397707,471.4285714285714 397.37789538130164,471.4285714285714 394.3989797011018,514.2857142857142 C395.5420575328171,557.1428571428571 397.959998678416,557.1428571428571 399.10307651013136,600");
		SvgText.Format(layout.Boundaries[1]).Should().Be("M0,301.66080820187926 C57.142857142857146,309.31027293018997 57.142857142857146,299.50938175804913 114.28571428571429,307.15884648635983 C171.42857142857144,301.27392615843564 171.42857142857144,303.1054276218638 228.57142857142858,297.2205072939396 C285.7142857142857,300.25552182272077 285.7142857142857,294.49327977746725 342.8571428571429,297.5282943062484 C400,286.4827559730038 400,306.1636125864461 457.14285714285717,295.1180742532015 C514.2857142857143,305.7863374836743 514.2857142857143,295.96047577261925 571.4285714285714,306.62873900309205 C628.5714285714287,296.43783068470657 628.5714285714287,314.6805132869631 685.7142857142858,304.4896049685776 C742.8571428571429,304.6996856313199 742.8571428571429,292.84071775712073 800,293.050798419863");
		SvgText.Format(layout.Cliff).Should().Be("M400,300 C424,360 364,465 412,525 C376,555 407.2,585 400,600");
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 880, 680));
		layout.Width.Should().Be(880);
		layout.Height.Should().NotHaveValue();
	}

	[VerifyTest]
	public void AConfiguredSeedReplacesTheId()
	{
		// corpus/cynefin/e2e-cynefin-pr-check-should-render-cynefin-deterministically-with-an-explicit-seed-override.
		var layout = Layout("---\nconfig:\n  cynefin:\n    seed: 42\n---\ncynefin-beta\n  complex\n  \"Probe\"\n", "mermaid");
		SvgText.Format(layout.Boundaries[0]).Should().StartWith("M401.6176600307226,0 C406.1051963418722,42.857142857142854 393.83792743459344,42.857142857142854 398.32546374574304,85.71428571428571 C");
		SvgText.Format(layout.Boundaries[0]).Should().EndWith(" 396.6455655619502,600");
	}

	[VerifyTest]
	public void TheRandomNumbersAndTheHashAreJavaScripts()
	{
		// Node 22's results of seededRandom and hashString in cynefinBoundaries.ts.
		CynefinBoundaries.HashString("mermaid").Should().Be(953822857);
		CynefinBoundaries.HashString("mjse2ecynefinprcheckshouldrendercynefinwithaccessibilitydirectives").Should().Be(863008449);
		CynefinBoundaries.SeededRandom(0).Should().Be(0.26642920868471265);
		CynefinBoundaries.SeededRandom(-7.5).Should().Be(0.7800034740939736);
		CynefinBoundaries.SeededRandom(5e9).Should().Be(0.030728988582268357);
		CynefinBoundaries.SeededRandom(42.9).Should().Be(0.6011037519201636);
		CynefinBoundaries.ResolveSeed(0, "mermaid").Should().Be(953822857);
		CynefinBoundaries.ResolveSeed(double.NaN, "mermaid").Should().Be(953822857);
		CynefinBoundaries.ResolveSeed(42, "mermaid").Should().Be(42);
	}

	[VerifyTest]
	public void ZeroAmplitudeDrawsStraightBoundaries()
	{
		var layout = Layout("---\nconfig:\n  cynefin:\n    boundaryAmplitude: 0\n---\ncynefin-beta\n");
		var fold = layout.Boundaries[0].Values;
		Enumerable.Range(0, fold.Length / 2).All(i => fold[i * 2] == 400).Should().BeTrue();
		var across = layout.Boundaries[1].Values;
		Enumerable.Range(0, across.Length / 2).All(i => across[(i * 2) + 1] == 300).Should().BeTrue();
	}

	[VerifyTest]
	public void AnItemIsABadgeAsWideAsItsText()
	{
		// corpus/cynefin/e2e-cynefin-pr-check-should-render-a-cynefin-diagram-with-transitions: translate(146.65377044677734, 175), width 106.69245910644531.
		var item = Layout(Transitions).Items[0];
		item.Domain.Should().Be(CynefinDomain.Complex);
		item.Text.Should().Be("Market research");
		item.Overflow.Should().BeFalse();
		Math.Abs(item.X - 146.65377044677734).Should().BeLessThan(0.01);
		item.Y.Should().Be(175);
		Math.Abs(item.Width - 106.69245910644531).Should().BeLessThan(0.01);
		item.Fill.Should().Be("#E8F5E9");
	}

	[VerifyTest]
	public void AnEntityCodeIsMeasuredAsItsPlaceholderAndShownAsItsCharacter()
	{
		// corpus/cynefin/stm-cynefin-escaped-labels: the badge of "a #9829; heart<br>and a break" is 204.83155822753906 wide.
		var item = Layout("cynefin-beta\n  complicated\n    \"a #9829; heart<br>and a break\"\n").Items[0];
		item.Text.Should().Be("a ♥ heart<br>and a break");
		Math.Abs(item.Width - 204.83155822753906).Should().BeLessThan(0.05, $"{item.Width}");
	}

	[VerifyTest]
	public void ConfusionDrawsThreeItemsAndABadgeForTheRest()
	{
		// corpus/cynefin/stm-cynefin-confusion-overflow.
		var layout = Layout("cynefin-beta\n  confusion\n    \"Triage\"\n    \"Gather facts\"\n    \"Assign an owner\"\n    \"Wait\"\n    \"Escalate\"\n");
		var items = layout.Items.Select(i => $"{i.Text} {i.Y} {i.Overflow}").ToList();
		string.Join('|', items).Should().Be("Triage 322 False|Gather facts 352 False|Assign an owner 382 False|+2 more 412 True");
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("cynefin-beta\n  confusion\n    \"a\"\n    \"b\"\n    \"c\"\n    \"d\"\n"));
		svg.Should().Contain("class=\"cynefinItemOverflow\"", $"{svg}");
		svg.Should().Contain("fill-opacity=\"0.6\"", $"{svg}");
		svg.Should().Contain(">+1 more</text>");
	}

	[VerifyTest]
	public void ATransitionBendsToItsLeftAndASelfLoopDrawsNothing()
	{
		var layout = Layout("cynefin-beta\n  complex --> complex : \"loop\"\n  complex --> complicated : \"Pattern identified\"\n  complicated --> clear\n");
		layout.Arrows.Should().HaveCount(2);
		var arrow = layout.Arrows[0];
		(arrow.From, arrow.To).Should().Be((CynefinDomain.Complex, CynefinDomain.Complicated));
		(arrow.X1, arrow.Y1, arrow.ControlX, arrow.ControlY, arrow.X2, arrow.Y2).Should().Be((200, 150, 400, 210, 600, 150));
		(arrow.Label, arrow.Owner).Should().Be(("Pattern identified", "transition-1"));
		layout.Arrows[1].Label.Should().BeNull();
		layout.Arrows[1].ControlX.Should().Be(555);
		layout.Arrows[1].ControlY.Should().Be(300);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Transitions));
		svg.Should().Contain("<path class=\"cynefinArrowLine\" d=\"M200,150 Q400,210 600,150\" fill=\"none\" marker-end=\"url(#cynefin-arrow-mermaid)\"/><text class=\"cynefinArrowLabel\" x=\"400\" y=\"204\" text-anchor=\"middle\" dominant-baseline=\"auto\">Pattern identified</text>", $"{svg}");
		svg.Should().Contain("<marker id=\"cynefin-arrow-mermaid\" viewBox=\"0 0 10 10\" refX=\"9\" refY=\"5\" markerWidth=\"6\" markerHeight=\"6\" orient=\"auto-start-reverse\">");
		svg.Should().Contain("<text class=\"cynefinTitle\" x=\"400\" y=\"-20\" text-anchor=\"middle\" dominant-baseline=\"middle\">Strategy Categorization</text>");
	}

	[VerifyTest]
	public void WithoutDescriptionsTheLabelsCentreAndTheItemsMoveUp()
	{
		var layout = Layout("---\nconfig:\n  cynefin:\n    showDomainDescriptions: false\n---\ncynefin-beta\n  complex\n    \"a\"\n  confusion\n    \"b\"\n");
		layout.Subtitles.Should().BeEmpty();
		Fields(layout.DomainLabels[0]).Should().Be(("Complex", 200, 150, "complex"));
		Fields(layout.DomainLabels[4]).Should().Be(("Confusion", 400, 300, "confusion"));
		layout.Items[0].Y.Should().Be(165);
		layout.Items[1].Y.Should().Be(314);
		var described = Layout("cynefin-beta\n");
		described.Subtitles.Should().HaveCount(9);
		Fields(described.Subtitles[0]).Should().Be(("Probe → Sense → Respond", 200, 140, "complex"));
		Fields(described.Subtitles[8]).Should().Be(("Disorder", 400, 308, "confusion"));
	}

	[VerifyTest]
	public void TheConfigSizesThePaddingAndUseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  cynefin:\n    width: 1000\n    height: 700\n    padding: 10\n    useMaxWidth: false\n---\ncynefin-beta\n  title T\n");
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 1020, 720));
		layout.Width.Should().Be(1020);
		layout.Height.Should().Be(720);
		Fields(layout.Title).Should().Be(("T", 500, -5, null));
		var confusion = layout.Confusion;
		(confusion.X, confusion.Y, confusion.RadiusX, confusion.RadiusY, confusion.Fill).Should().Be((500, 350, 150, 105, "#F3E5F5"));
	}

	[VerifyTest]
	public void TheFrontMatterTitleDrawsWhenNoTitleStatementDoes()
	{
		// corpus/cynefin/stm-cynefin-confusion-overflow draws its front matter's title.
		Fields(Layout("---\ntitle: Front\n---\ncynefin-beta\n").Title).Should().Be(("Front", 400, -20, null));
		Layout("---\ntitle: Front\n---\ncynefin-beta\n  title Statement\n").Title!.Value.Text.Should().Be("Statement");
	}

	[VerifyTest]
	public void TheStylesheetHasTheCynefinRules()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Transitions));
		svg.Should().Contain("#mermaid .cynefinDomainLabel{font-size:16px;font-weight:bold;fill:#131300;}", $"{svg}");
		svg.Should().Contain("#mermaid .cynefinSubtitle{font-size:11px;fill:#333;font-style:italic;}");
		svg.Should().Contain("#mermaid .cynefinBoundary{stroke:#333333;stroke-width:2;stroke-dasharray:6 3;}");
		svg.Should().Contain("#mermaid .cynefinCliff{stroke:#8B0000;stroke-width:4;}");
		svg.Should().Contain("#mermaid .cynefinTitle{font-size:18px;font-weight:bold;fill:#131300;}");
	}

	[VerifyTest]
	public void ASizeGivenAsTextSubtractsAsANumberAndAddsAsText()
	{
		// corpus/cynefin/stm-cynefin-theme-sizes: mermaid.js's title is 122 pixels high.
		var source = "---\nconfig:\n  themeVariables:\n    cynefin:\n      itemFontSize: \"14\"\n      domainFontSize: \"12\"\n      complexBg: \"red; x\"\n---\ncynefin-beta\n  title T\n  complex\n    \"a\"\n";
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
		svg.Should().Contain("#mermaid .cynefinTitle{font-size:122px;", $"{svg}");
		svg.Should().Contain("#mermaid .cynefinArrowLabel{font-size:13px;");
		svg.Should().Contain("#mermaid .cynefinItemText{font-size:14px;");
		var layout = Layout(source);
		layout.TitleFontSize.Should().Be(122);
		layout.LabelFontSize.Should().Be(13);
		layout.ItemFontSize.Should().Be(14);
		layout.Quadrants[0].Fill.Should().BeNull();
		layout.Items[0].Fill.Should().BeNull();
	}

	[VerifyTest]
	public void TheAttributeOutputWritesTheCascadeAndDrawsTheArrowheads()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Transitions, new RenderOptions { Output = SvgOutput.Attributes }));
		svg.Should().NotContain("<style", $"{svg}");
		svg.Should().NotContain("<marker");
		svg.Should().NotContain("dominant-baseline");
		svg.Should().Contain("class=\"cynefinCliff\" d=\"M400,300 C424,360 364,465 412,525 C376,555 407.2,585 400,600\" fill=\"none\" stroke=\"#8b0000\" stroke-width=\"4\"");
	}

	[VerifyTest]
	public void TheAccessibilityTextIsWrittenAgainWithoutIds()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("cynefin-beta\n  accTitle: Map\n  accDescr: Tasks by domain\n"));
		svg.Should().Contain("<g/><title>Map</title><desc>Tasks by domain</desc><g transform=\"translate(40, 40)\">", $"{svg}");
	}

	[VerifyTest]
	[Row("calm")]
	[Row("paper-dark")]
	[Row("scheme-zinc-light")]
	[Row("scheme-one-dark")]
	public void StmsLooksColourTheDomains(string look)
	{
		var svg = Mermaid.Default.RenderSvg("cynefin-beta\n  complex\n    \"a\"\n", new RenderOptions { Look = look });
		foreach (var colour in new[] { "#E8F5E9", "#E3F2FD", "#FBE9E7", "#FFF8E1", "#F3E5F5" })
		{
			svg.Should().NotContain(colour, $"{look} keeps {colour}");
		}
	}

	private static (string Text, double X, double Y, string? Owner)? Fields(CynefinText? text) =>
		text is { } drawn ? (drawn.Text, drawn.X, drawn.Y, drawn.Owner) : null;

	private static CynefinLayout Layout(string source, string svgId = "mermaid")
	{
		var document = (CynefinDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, svgId, TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new CynefinModule().Layout(document, context);
	}
}
