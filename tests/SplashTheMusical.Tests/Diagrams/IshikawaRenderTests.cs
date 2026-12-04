using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The Ishikawa layout and renderer: the spine's length, the branches and bones, the head, the viewBox, the text
/// helpers of <c>ishikawaRenderer.ts</c>, the styles and both SVG outputs. The expected values are mermaid.js 12.3.0's
/// SVG of the corpus cases named. Values mermaid.js reads from <c>getBBox</c>, which Chromium gives as single-precision
/// numbers, are compared within 0.02.
/// </summary>
public class IshikawaRenderTests
{
	private const string TwoCauses = "ishikawa-beta\n  Blurry Photo\n  Process\n      Out of focus\n  User\n      Shaky hands\n";

	private const string Nested =
		"ishikawa-beta\n  Server Outage\n  Hardware\n      Disk\n          Bad sectors\n          Full capacity\n      Memory\n"
		+ "          Leak detected\n  Software\n      Bug\n          Race condition\n";

	[Test]
	public void TheBranchesLeaveTheSpineAt82DegreesAndTheBonesSplitTheirLength()
	{
		// corpus/ishikawa/e2e-ishikawa-pr-check-9-should-render-with-custom-diagrampadding.
		var drawing = Layout(TwoCauses).Drawing!;
		var upper = drawing.Pairs[0].Branches[0];
		var lower = drawing.Pairs[0].Branches[1];
		Verify(() => upper.Line == new IshikawaLine(-20, 250, -54.79327524001642, 2.432982814607442));
		Verify(() => lower.Line == new IshikawaLine(-20, 250, -54.79327524001642, 497.56701718539256));
		Verify(() => upper.Bones[0].Line == new IshikawaLine(-37.39663762000821, 126.21649140730372, -67.3966376200082, 126.21649140730372));
		Verify(() => lower.Bones[0].Line == new IshikawaLine(-37.396637620008214, 373.7835085926963, -67.39663762000822, 373.7835085926963));
		Verify(() => (upper.Label.X, upper.Label.Y) == (-54.79327524001642, -8.567017185392558));
		Verify(() => Near(upper.LabelBox.X, -103.69171142578125) && Near(upper.LabelBox.Y, -20.3482666015625) && upper.LabelBox.Width == 97.796875);
	}

	[Test]
	public void OddDepthsSlantFromTheirParentsBoneAndEvenDepthsRunAlongTheSpine()
	{
		// corpus/ishikawa/e2e-ishikawa-pr-check-3-should-render-with-deeply-nested-causes.
		var drawing = Layout(Nested).Drawing!;
		var hardware = drawing.Pairs[0].Branches[0].Bones;
		var lines = hardware.Select(b => $"{b.Label.ClassName}: {b.Line.X1} {b.Line.Y1} {b.Line.X2} {b.Line.Y2}");
		Verify(() => string.Join('\n', lines) == string.Join(
			'\n',
			"ishikawa-label align: -28.28411315238486 298.1983292415732 -93.28411315238486 298.1983292415732",
			"ishikawa-label up: -60.78411315238486 298.1983292415732 -69.06822630476972 239.25380134028927",
			"ishikawa-label align: -44.852339457154585 180.30927343900532 -114.85233945715459 180.30927343900532",
			"ishikawa-label up: -91.51900612382124 180.30927343900532 -99.8031192762061 121.36474553772138",
			"ishikawa-label up: -68.18567279048791 180.30927343900532 -84.75389909525764 62.42021763643743"));
		var software = drawing.Pairs[0].Branches[1].Bones;
		Verify(() => software[1].Line == new IshikawaLine(-59.12729052190788, 404.2984794638843, -65.75458104381578, 451.4541017849115));
		Verify(() => software[1].Label.ClassName == "ishikawa-label down" && software[1].Label.Baseline == "hanging");
		Verify(() => hardware[1].Label.Baseline is null);
		var box = Layout(Nested).ViewBox!.Value;
		Verify(() => Near(box.X, -208.72499084472656) && Near(box.Y, -39.30556106567383) && Near(box.Width, 300.7250061035156) && Near(box.Height, 578.149658203125));
	}

	[Test]
	public void TheSpineIsAsLongAsTheUpperSidesShareOfTheDescendants()
	{
		// corpus/ishikawa/docs-ishikawa-001: 11 of the 14 descendants are above the spine.
		var layout = Layout(
			"ishikawa-beta\n    Blurry Photo\n    Process\n        Out of focus\n        Shutter speed too slow\n        Protective film not removed\n"
			+ "        Beautification filter applied\n    User\n        Shaky hands\n    Equipment\n        LENS\n            Inappropriate lens\n"
			+ "            Damaged lens\n            Dirty lens\n        SENSOR\n            Damaged sensor\n            Dirty sensor\n    Environment\n"
			+ "        Subject moved too quickly\n        Too dark\n");
		var drawing = layout.Drawing!;
		Verify(() => drawing.Spine.Y1 == 500 * (11 / 14.0) && drawing.Head.Y == drawing.Spine.Y1);
		Verify(() => drawing.Pairs.Count == 2 && drawing.Pairs.All(p => p.Branches.Count == 2));
		Verify(() => Near(drawing.Head.Box.Y, 340.057) && Near(drawing.Head.Box.Width, 72) && Near(drawing.Head.Box.Height, 105.6));
	}

	[Test]
	public void TheHeadWrapsTheEffectAndGrowsWithItsLines()
	{
		var head = Layout(TwoCauses).Drawing!.Head;
		Verify(() => head.Label.Lines.SequenceEqual(["Blurry", "Photo"]));
		Verify(() => (head.Width, head.Height) == (60, 105.6));
		Verify(() => (head.Label.Y, head.LabelDx) == (-8.4, 33));
	}

	[Test]
	public void ADiagramWithoutCausesHasOnlyTheHead()
	{
		// corpus/ishikawa/e2e-ishikawa-pr-check-5-should-render-with-no-children-root-only: the viewBox is -20 194 114.419 112.
		var layout = Layout("ishikawa-beta\n  Problem\n");
		Verify(() => layout.Drawing!.Spine == new IshikawaLine(0, 250, 0, 250) && layout.Drawing.Pairs.Count == 0);
		var box = layout.ViewBox!.Value;
		Verify(() => (box.X, box.Y, box.Height) == (-20, 194, 112) && Near(box.Width, 114.419));
	}

	[Test]
	public void ADiagramWithoutARootDrawsNothing()
	{
		var layout = Layout("ishikawa-beta\n");
		Verify(() => layout.Drawing is null && layout.ViewBox is null && (layout.Width, layout.Height) == (784, 150));
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("ishikawa-beta\n"));
		Verify(() => !svg.Contains("class=\"ishikawa", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	public void PaddingAndUseMaxWidthSizeTheSvg()
	{
		var padded = Layout("---\nconfig:\n  ishikawa:\n    diagramPadding: 50\n---\n" + TwoCauses);
		Verify(() => Near(padded.ViewBox!.Value.X, -209.91226196289062) && Near(padded.ViewBox.Value.Width, 331.9122619628906) && padded.Height is null);
		var fixedSize = Layout("---\nconfig:\n  ishikawa:\n    useMaxWidth: false\n---\n" + TwoCauses);
		Verify(() => fixedSize.Height == fixedSize.ViewBox!.Value.Height && fixedSize.Width == fixedSize.ViewBox.Value.Width);
	}

	[Test]
	public void ADeepChainOfCausesLaysOutWithoutRecursion()
	{
		var builder = new IshikawaBuilder("Effect");
		for (var i = 0; i < 20_000; i++)
		{
			builder.Cause("c" + i);
		}

		var document = builder.Build();
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		var layout = new IshikawaModule().Layout(document, context);
		Verify(() => layout.Drawing!.Pairs[0].Branches[0].Bones.Count == 19_999);
	}

	[Test]
	[Arguments("Inappropriate lens", 15, "Inappropriate\nlens")]
	[Arguments("Short", 3, "Short")]
	[Arguments("Subject moved too quickly", 15, "Subject moved\ntoo quickly")]
	[Arguments("one  two\tthree", 4, "one\ntwo\nthree")]
	[Arguments(" lead", 3, "\nlead")]
	public void WrapPutsAsManyWordsOnALineAsFit(string text, int maxChars, string wrapped) =>
		Verify(() => IshikawaLayoutStep.Wrap(text, maxChars) == wrapped);

	[Test]
	[Arguments("a<br>b<br/>c<br />d\ne", "a|b|c|d|e")]
	[Arguments("a<BR>b<br/ >c", "a<BR>b<br/ >c")]
	[Arguments("<br>", "|")]
	public void SplitLinesBreaksAtBrAndLineBreaks(string text, string lines) =>
		Verify(() => string.Join('|', IshikawaLayoutStep.SplitLines(text)) == lines);

	[Test]
	public void EntityCodesAreMeasuredAsPlaceholdersAndDrawnAsTheirCharacters()
	{
		var db = IshikawaLayoutStep.DbText("#quot;A#quot; #35; #nope x");
		Verify(() => db == "ﬂ°quot¶ßAﬂ°quot¶ß ﬂ°°35¶ß #nope x");
		Verify(() => IshikawaLayoutStep.Shown(db) == "\"A\" # #nope x");
		Verify(() => IshikawaLayoutStep.DbText("<script>alert(1)</script>Safe") == "Safe");
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("ishikawa\n  E\n  #quot;A#quot; &amp; <b>b</b>\n"));
		Verify(() => svg.Contains(">\"A\" &amp;amp; &lt;b&gt;b&lt;/b&gt;</tspan>", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	public void TheSvgHasMermaidsClassesAndTheArrowheadMarker()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TwoCauses));
		Verify(() => svg.Contains("<g class=\"ishikawa\"><defs><marker id=\"ishikawa-arrow-mermaid\" viewBox=\"0 0 10 10\" refX=\"0\" refY=\"5\" markerWidth=\"6\" markerHeight=\"6\" orient=\"auto\"><path d=\"M 10 0 L 0 5 L 10 10 Z\" class=\"ishikawa-arrow\"/></marker></defs><line class=\"ishikawa-spine\" x1=\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<g class=\"ishikawa-head-group\" transform=\"translate(0,250)\"><path class=\"ishikawa-head\" d=\"M 0 -52.8 L 0 52.8 Q 144 0 0 -52.8 Z\"/><text class=\"ishikawa-head-label\" text-anchor=\"start\" dominant-baseline=\"middle\" x=\"0\" y=\"-8.4\" transform=\"translate(33,", StringComparison.Ordinal));
		Verify(() => svg.Contains("<line class=\"ishikawa-branch\" x1=\"-20\" y1=\"250\" x2=\"-54.79327524001642\" y2=\"2.432982814607442\" marker-start=\"url(#ishikawa-arrow-mermaid)\"/><g class=\"ishikawa-label-group\"><rect class=\"ishikawa-label-box\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("<tspan x=\"0\" dy=\"0\">Blurry</tspan><tspan x=\"0\" dy=\"16.8\">Photo</tspan>", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .ishikawa .ishikawa-head{fill:#ECECFF;stroke:#333333;stroke-width:2;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .ishikawa .ishikawa-head-label{font-weight:600;text-anchor:middle;font-size:14px;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .ishikawa .ishikawa-sub-branch{stroke-width:1;}", StringComparison.Ordinal));
	}

	[Test]
	public void TheDarkThemeColoursTheLinesAndBoxes()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  theme: dark\n---\n" + TwoCauses);
		Verify(() => svg.Contains("#mermaid .ishikawa .ishikawa-arrow{fill:lightgrey;}", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("#mermaid .ishikawa .ishikawa-label-box{fill:#1f2020;stroke:lightgrey;stroke-width:2;}", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputDrawsTheArrowheadsAndPlacesTheTexts()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(TwoCauses, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal) && !svg.Contains("<marker", StringComparison.Ordinal), $"{svg}");
		Verify(() => !svg.Contains("dominant-baseline", StringComparison.Ordinal));
		Verify(() => svg.Contains("<path d=\"M 10 0 L 0 5 L 10 10 Z\" class=\"ishikawa-arrow\" fill=\"#333333\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<line class=\"ishikawa-sub-branch\" x1=\"-37.39663762000821\" y1=\"126.21649140730372\" x2=\"-67.3966376200082\" y2=\"126.21649140730372\" fill=\"none\" stroke=\"#333333\" stroke-width=\"1\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text class=\"ishikawa-head-label\" text-anchor=\"middle\"", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("calm")]
	[Arguments("paper-dark")]
	[Arguments("scheme-zinc-light")]
	public void StmsLooksDrawTheDiagram(string look)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Nested, new RenderOptions { Look = look }));
		Verify(() => svg.Contains("<g class=\"ishikawa-pair\">", StringComparison.Ordinal), $"{svg}");
		var attributes = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Nested, new RenderOptions { Look = look, Output = SvgOutput.Attributes }));
		Verify(() => attributes.Contains("<g class=\"ishikawa-pair\">", StringComparison.Ordinal), $"{attributes}");
	}

	private static bool Near(double actual, double expected) => Math.Abs(actual - expected) < 0.02;

	private static IshikawaLayout Layout(string source)
	{
		var document = (IshikawaDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new IshikawaModule().Layout(document, context);
	}
}
