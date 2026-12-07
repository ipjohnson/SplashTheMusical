using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The event modeling layout and renderer: the boxes and lanes of <c>getState</c>, the relations, the box text as
/// Chromium lays out the HTML, the styles and both SVG outputs. The expected values are mermaid.js 12.3.0's SVG of the
/// corpus cases named, and Chromium's line boxes of their HTML.
/// </summary>
public class EventModelingRenderTests
{
	/// <summary>corpus/eventmodeling/docs-eventmodeling-004.</summary>
	private const string Cart =
		"eventmodeling\n\ntf 01 ui CartUI\ntf 02 cmd AddItem [[AddItem01]]\ntf 03 evt ItemAdded [[ItemAdded]]\ntf 04 cmd AddItem [[AddItem02]]\n"
		+ "tf 05 evt ItemAdded [[ItemAdded]]\n\ndata AddItem01 {\n  description: 'john'\n  image: 'avatar_john'\n  price: 20.4\n}\n\n"
		+ "data AddItem02 {\n  description: 'jack'\n  image: 'avatar_jack'\n  price: 12.5\n}\n\n"
		+ "data ItemAdded {\n  description: string\n  image: string\n  price: number\n}\n";

	[Test]
	public void TheBoxesFollowEachOtherAcrossTheLanes()
	{
		var layout = Layout(Cart);
		var boxes = layout.Boxes.Select(b => $"{b.X:0.###} {b.Y} {b.Width:0.###} {b.Height}").ToList();
		Verify(() => string.Join('|', boxes) == "250 15 149 100|329 155 413 108|672 303 405.667 108|1007.667 155 411.333 108|1349 303 405.667 108", $"{string.Join('|', boxes)}");
		var lanes = layout.Lanes.Select(l => $"{l.Index} {l.Label} {l.Y} {l.Height}").ToList();
		Verify(() => string.Join('|', lanes) == "0 UI/Automation 0 130|100 Command/Read Model 140 138|200 Events 288 138", $"{string.Join('|', lanes)}");
		Verify(() => Math.Abs(layout.LaneWidth - 1779.6666666666667) < 1e-9);
		var viewBox = layout.ViewBox!.Value;
		Verify(() => viewBox.X == -30 && viewBox.Y == -30 && viewBox.Height == 486 && Math.Abs(viewBox.Width - 1839.6666666666667) < 1e-9);
		Verify(() => layout.Height is null);
	}

	[Test]
	public void ARelationRunsFromTwoThirdsOfItsSourceToAThirdOfItsTarget()
	{
		var relations = Layout(Cart).Relations;
		Verify(() => relations.Count == 4);
		Verify(() => relations[0].Source == 0 && relations[0].Target == 1);
		Verify(() => Math.Abs(relations[0].X1 - 349.3333333333333) < 1e-9 && relations[0].Y1 == 115);
		Verify(() => Math.Abs(relations[0].X2 - 466.66666666666663) < 1e-9 && relations[0].Y2 == 155);
		var upwards = Layout("eventmodeling\ntf 01 evt A\ntf 02 cmd B\n").Relations[0];
		Verify(() => upwards.Y1 == 155 && upwards.Y2 == 115, $"{upwards}");
	}

	[Test]
	public void TheTextSitsWhereChromiumLaysOutTheHtml()
	{
		// Chromium's line boxes of the HTML: CartUI's at 56, AddItem's at 182 and its data's at 218, each 17 high with the baseline 14 below.
		var boxes = Layout(Cart).Boxes;
		Verify(() => boxes[0].Lines.Single() == new EventModelingTextLine("CartUI", 324.5, 70, true), $"{boxes[0].Lines.Single()}");
		var lines = boxes[1].Lines;
		Verify(() => lines.Count == 2);
		Verify(() => lines[0] == new EventModelingTextLine("AddItem", 535.5, 196, true), $"{lines[0]}");
		Verify(() => lines[1] == new EventModelingTextLine("description: 'john'  image: 'avatar_john'  price: 20.4", 339, 232, false), $"{lines[1]}");
	}

	[Test]
	public void DataWiderThanTheBlockBreaksAtItsLineBreaks()
	{
		// wrapLabel breaks the data before "second", and the code block, narrower than the rest, breaks it again where
		// the source broke the line, before the &nbsp; of "third". Chromium's lines start at 68.5, 86.5 and 104.5.
		var layout = Layout("eventmodeling\ntf 01 cmd A [[D]]\n\ndata D {\n  first_field_with_a_long_name: 'a value'\n  second_field_with_a_long_name: 'b value'\n  third: 3\n}\n");
		var lines = layout.Boxes[0].Lines.Select(l => l.Text).ToList();
		Verify(() => lines.Count == 4 && lines[0] == "A" && lines[1].StartsWith("first", StringComparison.Ordinal), $"{string.Join('|', lines)}");
		Verify(() => lines[2].StartsWith("second", StringComparison.Ordinal) && lines[3] == " third: 3", $"{string.Join('|', lines)}");
		Verify(() => layout.Boxes[0].Lines[1].Y == 82.5);
		var steps = layout.Boxes[0].Lines.Skip(1).Select(l => l.Y).ToList();
		Verify(() => steps[1] - steps[0] == 18 && steps[2] - steps[1] == 18);
	}

	[Test]
	public void ANameWiderThanTheBoxIsHyphenated()
	{
		var name = new string('W', 40);
		var box = Layout("eventmodeling\ntf 01 evt " + name + "\n").Boxes[0];
		Verify(() => box.Width == 470, $"{box.Width}");
		Verify(() => box.Lines.Count > 1 && box.Lines[0].Text.EndsWith('-') && box.Lines.All(l => l.Bold), $"{string.Join('|', box.Lines)}");
	}

	[Test]
	public void ANamespaceTakesALaneOfItsOwn()
	{
		var layout = Layout("eventmodeling\ntf 01 evt Cart.Added\ntf 02 evt Stock.Moved\ntf 03 ui Shop.Page\n");
		var lanes = layout.Lanes.Select(l => $"{l.Index} {l.Label}").ToList();
		Verify(() => string.Join('|', lanes) == "1 UI/A: Shop|201 Stream: Cart|202 Stream: Stock", $"{string.Join('|', lanes)}");
		Verify(() => layout.Boxes[0].Lines.Single().Text == "Added");
	}

	[Test]
	public void AnEntityCodeIsShownAsItsCharacter()
	{
		var line = Layout("eventmodeling\ntf 01 cmd A { \"a\": \"#9829;\" }\n").Boxes[0].Lines[^1];
		Verify(() => line.Text == "\"a\": \"♥\"", $"{line}");
	}

	[Test]
	public void TheThemeColoursTheBoxesAndARuleBlackensTheirText()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Cart));
		Verify(() => svg.Contains("#mermaid .em-box-text{fill:#000000;}", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<marker id=\"em-arrowhead-mermaid\" markerWidth=\"10\" markerHeight=\"7\" refX=\"10\" refY=\"3.5\" orient=\"auto\"><polygon points=\"0 0, 10 3.5, 0 7\" fill=\"#333333\"/></marker>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<rect x=\"250\" y=\"15\" rx=\"3\" width=\"149\" height=\"100\" stroke=\"#dbdada\" fill=\"white\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<path class=\"em-relation\" fill=\"none\" stroke=\"#333333\" stroke-width=\"1\" marker-end=\"url(#em-arrowhead-mermaid)\" d=\"M349.3333333333333 115 L466.66666666666663 155\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text font-weight=\"bold\" x=\"30\" y=\"170\">Command/Read Model</text>", StringComparison.Ordinal));
		var dark = Layout("---\nconfig:\n  theme: dark\n---\n" + Cart);
		Verify(() => dark.Boxes[0].Fill == "#2d2d2d" && dark.LaneFill != "rgb(250,250,250)", $"{dark.Boxes[0].Fill} {dark.LaneFill}");
	}

	[Test]
	public void TheAttributeOutputDrawsTheArrowheadsWithoutAStylesheet()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Cart, new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal) && !svg.Contains("<marker", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<polygon points=\"0 0, 10 3.5, 0 7\" fill=\"#333333\"", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"em-box-text\"", StringComparison.Ordinal) && svg.Contains("fill=\"#000000\"", StringComparison.Ordinal));
	}

	[Test]
	public void TheConfigSetsThePaddingAndUseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  eventmodeling:\n    padding: 10\n    useMaxWidth: false\n---\neventmodeling\ntf 01 ui A\n");
		// mermaid.js's viewBox is "-10 -10 408 150".
		Verify(() => layout.ViewBox == new SvgViewBox(-10, -10, 408, 150));
		Verify(() => layout.Width == 408 && layout.Height == 150);
	}

	[Test]
	public void DataThatMermaidJsCannotMeasureIsRefused()
	{
		// corpus/eventmodeling/stm-eventmodeling-tab-word-inline, which mermaid.js refuses.
		var document = (EventModelingDocument)Mermaid.Default.Parse("eventmodeling\n  tf 01 ui A { a \t b }\n");
		var thrown = Throws<MermaidParseException>(() => Layout(document));
		Verify(() => thrown.Message.Contains(EventModelingText.Refusal, StringComparison.Ordinal), $"{thrown.Message}");
	}

	private static EventModelingLayout Layout(string source) => Layout((EventModelingDocument)Mermaid.Default.Parse(source));

	private static EventModelingLayout Layout(EventModelingDocument document)
	{
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new EventModelingModule().Layout(document, context);
	}
}
