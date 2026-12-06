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

	[Test]
	public void TheBoundariesAreMermaidJssForTheSameSvgId()
	{
		// corpus/cynefin/e2e-cynefin-pr-check-should-render-cynefin-with-accessibility-directives, whose oracle SVG id is this.
		var layout = Layout("cynefin-beta\n  complex\n    \"a\"\n", "mjse2ecynefinprcheckshouldrendercynefinwithaccessibilitydirectives");
		Verify(() => layout.Boundaries[0].ToString() == "M402.99816439300776,0 C411.45944321807474,42.857142857142854 390.63630744162947,42.857142857142854 399.09758626669645,85.71428571428571 C387.97345742955804,128.57142857142856 403.8667238764465,128.57142857142856 392.74259503930807,171.42857142857142 C394.7235494982451,214.28571428571428 392.29064857028425,214.28571428571428 394.2716030292213,257.1428571428571 C387.02599687781185,300 412.1502282926813,300 404.90462214127183,342.85714285714283 C416.0124983591959,385.71428571428567 387.3363388599828,385.71428571428567 398.44421507790685,428.57142857142856 C395.465299397707,471.4285714285714 397.37789538130164,471.4285714285714 394.3989797011018,514.2857142857142 C395.5420575328171,557.1428571428571 397.959998678416,557.1428571428571 399.10307651013136,600");
		Verify(() => layout.Boundaries[1].ToString() == "M0,301.66080820187926 C57.142857142857146,309.31027293018997 57.142857142857146,299.50938175804913 114.28571428571429,307.15884648635983 C171.42857142857144,301.27392615843564 171.42857142857144,303.1054276218638 228.57142857142858,297.2205072939396 C285.7142857142857,300.25552182272077 285.7142857142857,294.49327977746725 342.8571428571429,297.5282943062484 C400,286.4827559730038 400,306.1636125864461 457.14285714285717,295.1180742532015 C514.2857142857143,305.7863374836743 514.2857142857143,295.96047577261925 571.4285714285714,306.62873900309205 C628.5714285714287,296.43783068470657 628.5714285714287,314.6805132869631 685.7142857142858,304.4896049685776 C742.8571428571429,304.6996856313199 742.8571428571429,292.84071775712073 800,293.050798419863");
		Verify(() => layout.Cliff.ToString() == "M400,300 C424,360 364,465 412,525 C376,555 407.2,585 400,600");
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 880, 680));
		Verify(() => layout.Width == 880 && layout.Height is null);
	}

	[Test]
	public void AConfiguredSeedReplacesTheId()
	{
		// corpus/cynefin/e2e-cynefin-pr-check-should-render-cynefin-deterministically-with-an-explicit-seed-override.
		var layout = Layout("---\nconfig:\n  cynefin:\n    seed: 42\n---\ncynefin-beta\n  complex\n  \"Probe\"\n", "mermaid");
		Verify(() => layout.Boundaries[0].ToString().StartsWith("M401.6176600307226,0 C406.1051963418722,42.857142857142854 393.83792743459344,42.857142857142854 398.32546374574304,85.71428571428571 C", StringComparison.Ordinal));
		Verify(() => layout.Boundaries[0].ToString().EndsWith(" 396.6455655619502,600", StringComparison.Ordinal));
	}

	[Test]
	public void TheRandomNumbersAndTheHashAreJavaScripts()
	{
		// Node 22's results of seededRandom and hashString in cynefinBoundaries.ts.
		Verify(() => CynefinBoundaries.HashString("mermaid") == 953822857);
		Verify(() => CynefinBoundaries.HashString("mjse2ecynefinprcheckshouldrendercynefinwithaccessibilitydirectives") == 863008449);
		Verify(() => CynefinBoundaries.SeededRandom(0) == 0.26642920868471265);
		Verify(() => CynefinBoundaries.SeededRandom(-7.5) == 0.7800034740939736);
		Verify(() => CynefinBoundaries.SeededRandom(5e9) == 0.030728988582268357);
		Verify(() => CynefinBoundaries.SeededRandom(42.9) == 0.6011037519201636);
		Verify(() => CynefinBoundaries.ResolveSeed(0, "mermaid") == 953822857);
		Verify(() => CynefinBoundaries.ResolveSeed(double.NaN, "mermaid") == 953822857);
		Verify(() => CynefinBoundaries.ResolveSeed(42, "mermaid") == 42);
	}

	[Test]
	public void ZeroAmplitudeDrawsStraightBoundaries()
	{
		var layout = Layout("---\nconfig:\n  cynefin:\n    boundaryAmplitude: 0\n---\ncynefin-beta\n");
		var fold = layout.Boundaries[0].Values;
		Verify(() => Enumerable.Range(0, fold.Length / 2).All(i => fold[i * 2] == 400));
		var across = layout.Boundaries[1].Values;
		Verify(() => Enumerable.Range(0, across.Length / 2).All(i => across[(i * 2) + 1] == 300));
	}

	[Test]
	public void AnItemIsABadgeAsWideAsItsText()
	{
		// corpus/cynefin/e2e-cynefin-pr-check-should-render-a-cynefin-diagram-with-transitions: translate(146.65377044677734, 175), width 106.69245910644531.
		var item = Layout(Transitions).Items[0];
		Verify(() => item.Domain == CynefinDomain.Complex && item.Text == "Market research" && !item.Overflow);
		Verify(() => Math.Abs(item.X - 146.65377044677734) < 0.01 && item.Y == 175);
		Verify(() => Math.Abs(item.Width - 106.69245910644531) < 0.01);
		Verify(() => item.Fill == "#E8F5E9");
	}

	[Test]
	public void AnEntityCodeIsMeasuredAsItsPlaceholderAndShownAsItsCharacter()
	{
		// corpus/cynefin/stm-cynefin-escaped-labels: the badge of "a #9829; heart<br>and a break" is 204.83155822753906 wide.
		var item = Layout("cynefin-beta\n  complicated\n    \"a #9829; heart<br>and a break\"\n").Items[0];
		Verify(() => item.Text == "a ♥ heart<br>and a break");
		Verify(() => Math.Abs(item.Width - 204.83155822753906) < 0.05, $"{item.Width}");
	}

	[Test]
	public void ConfusionDrawsThreeItemsAndABadgeForTheRest()
	{
		// corpus/cynefin/stm-cynefin-confusion-overflow.
		var layout = Layout("cynefin-beta\n  confusion\n    \"Triage\"\n    \"Gather facts\"\n    \"Assign an owner\"\n    \"Wait\"\n    \"Escalate\"\n");
		var items = layout.Items.Select(i => $"{i.Text} {i.Y} {i.Overflow}").ToList();
		Verify(() => string.Join('|', items) == "Triage 322 False|Gather facts 352 False|Assign an owner 382 False|+2 more 412 True");
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("cynefin-beta\n  confusion\n    \"a\"\n    \"b\"\n    \"c\"\n    \"d\"\n"));
		Verify(() => svg.Contains("class=\"cynefinItemOverflow\"", StringComparison.Ordinal) && svg.Contains("fill-opacity=\"0.6\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains(">+1 more</text>", StringComparison.Ordinal));
	}

	[Test]
	public void ATransitionBendsToItsLeftAndASelfLoopDrawsNothing()
	{
		var layout = Layout("cynefin-beta\n  complex --> complex : \"loop\"\n  complex --> complicated : \"Pattern identified\"\n  complicated --> clear\n");
		Verify(() => layout.Arrows.Count == 2);
		Verify(() => layout.Arrows[0] == new CynefinArrow(CynefinDomain.Complex, CynefinDomain.Complicated, 200, 150, 400, 210, 600, 150, "Pattern identified"));
		Verify(() => layout.Arrows[1].Label is null && layout.Arrows[1].ControlX == 555 && layout.Arrows[1].ControlY == 300);
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Transitions));
		Verify(() => svg.Contains("<path class=\"cynefinArrowLine\" d=\"M200,150 Q400,210 600,150\" fill=\"none\" marker-end=\"url(#cynefin-arrow-mermaid)\"/><text class=\"cynefinArrowLabel\" x=\"400\" y=\"204\" text-anchor=\"middle\" dominant-baseline=\"auto\">Pattern identified</text>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<marker id=\"cynefin-arrow-mermaid\" viewBox=\"0 0 10 10\" refX=\"9\" refY=\"5\" markerWidth=\"6\" markerHeight=\"6\" orient=\"auto-start-reverse\">", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text class=\"cynefinTitle\" x=\"400\" y=\"-20\" text-anchor=\"middle\" dominant-baseline=\"middle\">Strategy Categorization</text>", StringComparison.Ordinal));
	}

	[Test]
	public void WithoutDescriptionsTheLabelsCentreAndTheItemsMoveUp()
	{
		var layout = Layout("---\nconfig:\n  cynefin:\n    showDomainDescriptions: false\n---\ncynefin-beta\n  complex\n    \"a\"\n  confusion\n    \"b\"\n");
		Verify(() => layout.Subtitles.Count == 0);
		Verify(() => layout.DomainLabels[0] == new CynefinText("Complex", 200, 150));
		Verify(() => layout.DomainLabels[4] == new CynefinText("Confusion", 400, 300));
		Verify(() => layout.Items[0].Y == 165 && layout.Items[1].Y == 314);
		var described = Layout("cynefin-beta\n");
		Verify(() => described.Subtitles.Count == 9 && described.Subtitles[0] == new CynefinText("Probe → Sense → Respond", 200, 140));
		Verify(() => described.Subtitles[8] == new CynefinText("Disorder", 400, 308));
	}

	[Test]
	public void TheConfigSizesThePaddingAndUseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  cynefin:\n    width: 1000\n    height: 700\n    padding: 10\n    useMaxWidth: false\n---\ncynefin-beta\n  title T\n");
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 1020, 720));
		Verify(() => layout.Width == 1020 && layout.Height == 720);
		Verify(() => layout.Title == new CynefinText("T", 500, -5));
		Verify(() => layout.Confusion == new CynefinEllipse(500, 350, 150, 105, "#F3E5F5"));
	}

	[Test]
	public void TheFrontMatterTitleDrawsWhenNoTitleStatementDoes()
	{
		// corpus/cynefin/stm-cynefin-confusion-overflow draws its front matter's title.
		Verify(() => Layout("---\ntitle: Front\n---\ncynefin-beta\n").Title == new CynefinText("Front", 400, -20));
		Verify(() => Layout("---\ntitle: Front\n---\ncynefin-beta\n  title Statement\n").Title!.Value.Text == "Statement");
	}

	[Test]
	public void TheStylesheetHasTheCynefinRules()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Transitions));
		Verify(() => svg.Contains("#mermaid .cynefinDomainLabel{font-size:16px;font-weight:bold;fill:#131300;}", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("#mermaid .cynefinSubtitle{font-size:11px;fill:#333;font-style:italic;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .cynefinBoundary{stroke:#333333;stroke-width:2;stroke-dasharray:6 3;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .cynefinCliff{stroke:#8B0000;stroke-width:4;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .cynefinTitle{font-size:18px;font-weight:bold;fill:#131300;}", StringComparison.Ordinal));
	}

	[Test]
	public void ASizeGivenAsTextSubtractsAsANumberAndAddsAsText()
	{
		// corpus/cynefin/stm-cynefin-theme-sizes: mermaid.js's title is 122 pixels high.
		var source = "---\nconfig:\n  themeVariables:\n    cynefin:\n      itemFontSize: \"14\"\n      domainFontSize: \"12\"\n      complexBg: \"red; x\"\n---\ncynefin-beta\n  title T\n  complex\n    \"a\"\n";
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
		Verify(() => svg.Contains("#mermaid .cynefinTitle{font-size:122px;", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("#mermaid .cynefinArrowLabel{font-size:13px;", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .cynefinItemText{font-size:14px;", StringComparison.Ordinal));
		var layout = Layout(source);
		Verify(() => layout.TitleFontSize == 122 && layout.LabelFontSize == 13 && layout.ItemFontSize == 14);
		Verify(() => layout.Quadrants[0].Fill is null && layout.Items[0].Fill is null);
	}

	[Test]
	public void TheAttributeOutputWritesTheCascadeAndDrawsTheArrowheads()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Transitions, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal), $"{svg}");
		Verify(() => !svg.Contains("<marker", StringComparison.Ordinal) && !svg.Contains("dominant-baseline", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"cynefinCliff\" d=\"M400,300 C424,360 364,465 412,525 C376,555 407.2,585 400,600\" fill=\"none\" stroke=\"#8b0000\" stroke-width=\"4\"", StringComparison.Ordinal));
	}

	[Test]
	public void TheAccessibilityTextIsWrittenAgainWithoutIds()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("cynefin-beta\n  accTitle: Map\n  accDescr: Tasks by domain\n"));
		Verify(() => svg.Contains("<g/><title>Map</title><desc>Tasks by domain</desc><g transform=\"translate(40, 40)\">", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	[Arguments("calm")]
	[Arguments("paper-dark")]
	[Arguments("scheme-zinc-light")]
	[Arguments("scheme-one-dark")]
	public void StmsLooksColourTheDomains(string look)
	{
		var svg = Mermaid.Default.RenderSvg("cynefin-beta\n  complex\n    \"a\"\n", new RenderOptions { Look = look });
		foreach (var colour in new[] { "#E8F5E9", "#E3F2FD", "#FBE9E7", "#FFF8E1", "#F3E5F5" })
		{
			Verify(() => !svg.Contains(colour, StringComparison.Ordinal), $"{look} keeps {colour}");
		}
	}

	private static CynefinLayout Layout(string source, string svgId = "mermaid")
	{
		var document = (CynefinDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, svgId, TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new CynefinModule().Layout(document, context);
	}
}
