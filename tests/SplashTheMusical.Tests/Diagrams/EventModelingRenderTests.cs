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

	[VerifyTest]
	public void TheBoxesFollowEachOtherAcrossTheLanes()
	{
		var layout = Layout(Cart);
		var boxes = layout.Boxes.Select(b => $"{b.X:0.###} {b.Y} {b.Width:0.###} {b.Height}").ToList();
		string.Join('|', boxes).Should().Be("250 15 149 100|329 155 413 108|672 303 405.667 108|1007.667 155 411.333 108|1349 303 405.667 108", $"{string.Join('|', boxes)}");
		var lanes = layout.Lanes.Select(l => $"{l.Index} {l.Label} {l.Y} {l.Height}").ToList();
		string.Join('|', lanes).Should().Be("0 UI/Automation 0 130|100 Command/Read Model 140 138|200 Events 288 138", $"{string.Join('|', lanes)}");
		Math.Abs(layout.LaneWidth - 1779.6666666666667).Should().BeLessThan(1e-9);
		var viewBox = layout.ViewBox!.Value;
		viewBox.X.Should().Be(-30);
		viewBox.Y.Should().Be(-30);
		viewBox.Height.Should().Be(486);
		Math.Abs(viewBox.Width - 1839.6666666666667).Should().BeLessThan(1e-9);
		layout.Height.Should().NotHaveValue();
	}

	[VerifyTest]
	public void ARelationRunsFromTwoThirdsOfItsSourceToAThirdOfItsTarget()
	{
		var relations = Layout(Cart).Relations;
		relations.Should().HaveCount(4);
		relations[0].Source.Should().Be(0);
		relations[0].Target.Should().Be(1);
		Math.Abs(relations[0].X1 - 349.3333333333333).Should().BeLessThan(1e-9);
		relations[0].Y1.Should().Be(115);
		Math.Abs(relations[0].X2 - 466.66666666666663).Should().BeLessThan(1e-9);
		relations[0].Y2.Should().Be(155);
		var upwards = Layout("eventmodeling\ntf 01 evt A\ntf 02 cmd B\n").Relations[0];
		upwards.Y1.Should().Be(155, $"{upwards}");
		upwards.Y2.Should().Be(115, $"{upwards}");
	}

	[VerifyTest]
	public void TheTextSitsWhereChromiumLaysOutTheHtml()
	{
		// Chromium's line boxes of the HTML: CartUI's at 56, AddItem's at 182 and its data's at 218, each 17 high with the baseline 14 below.
		var boxes = Layout(Cart).Boxes;
		boxes[0].Lines.Single().Should().Be(new EventModelingTextLine("CartUI", 324.5, 70, true), $"{boxes[0].Lines.Single()}");
		var lines = boxes[1].Lines;
		lines.Should().HaveCount(2);
		lines[0].Should().Be(new EventModelingTextLine("AddItem", 535.5, 196, true), $"{lines[0]}");
		lines[1].Should().Be(new EventModelingTextLine("description: 'john'  image: 'avatar_john'  price: 20.4", 339, 232, false), $"{lines[1]}");
	}

	[VerifyTest]
	public void DataWiderThanTheBlockBreaksAtItsLineBreaks()
	{
		// wrapLabel breaks the data before "second", and the code block, narrower than the rest, breaks it again where
		// the source broke the line, before the &nbsp; of "third". Chromium's lines start at 68.5, 86.5 and 104.5.
		var layout = Layout("eventmodeling\ntf 01 cmd A [[D]]\n\ndata D {\n  first_field_with_a_long_name: 'a value'\n  second_field_with_a_long_name: 'b value'\n  third: 3\n}\n");
		var lines = layout.Boxes[0].Lines.Select(l => l.Text).ToList();
		lines.Should().HaveCount(4, $"{string.Join('|', lines)}");
		lines[0].Should().Be("A", $"{string.Join('|', lines)}");
		lines[1].Should().StartWith("first", $"{string.Join('|', lines)}");
		lines[2].Should().StartWith("second", $"{string.Join('|', lines)}");
		lines[3].Should().Be(" third: 3", $"{string.Join('|', lines)}");
		layout.Boxes[0].Lines[1].Y.Should().Be(82.5);
		var steps = layout.Boxes[0].Lines.Skip(1).Select(l => l.Y).ToList();
		(steps[1] - steps[0]).Should().Be(18);
		(steps[2] - steps[1]).Should().Be(18);
	}

	[VerifyTest]
	public void ANameWiderThanTheBoxIsHyphenated()
	{
		var name = new string('W', 40);
		var box = Layout("eventmodeling\ntf 01 evt " + name + "\n").Boxes[0];
		box.Width.Should().Be(470, $"{box.Width}");
		box.Lines.Count.Should().BeGreaterThan(1, $"{string.Join('|', box.Lines)}");
		box.Lines[0].Text.EndsWith('-').Should().BeTrue($"{string.Join('|', box.Lines)}");
		box.Lines.All(l => l.Bold).Should().BeTrue($"{string.Join('|', box.Lines)}");
	}

	[VerifyTest]
	public void ANamespaceTakesALaneOfItsOwn()
	{
		var layout = Layout("eventmodeling\ntf 01 evt Cart.Added\ntf 02 evt Stock.Moved\ntf 03 ui Shop.Page\n");
		var lanes = layout.Lanes.Select(l => $"{l.Index} {l.Label}").ToList();
		string.Join('|', lanes).Should().Be("1 UI/A: Shop|201 Stream: Cart|202 Stream: Stock", $"{string.Join('|', lanes)}");
		layout.Boxes[0].Lines.Single().Text.Should().Be("Added");
	}

	[VerifyTest]
	public void AnEntityCodeIsShownAsItsCharacter()
	{
		var line = Layout("eventmodeling\ntf 01 cmd A { \"a\": \"#9829;\" }\n").Boxes[0].Lines[^1];
		line.Text.Should().Be("\"a\": \"♥\"", $"{line}");
	}

	[VerifyTest]
	public void TheThemeColoursTheBoxesAndARuleBlackensTheirText()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Cart));
		svg.Should().Contain("#mermaid .em-box-text{fill:#000000;}", $"{svg}");
		svg.Should().Contain("<marker id=\"em-arrowhead-mermaid\" markerWidth=\"10\" markerHeight=\"7\" refX=\"10\" refY=\"3.5\" orient=\"auto\"><polygon points=\"0 0, 10 3.5, 0 7\" fill=\"#333333\"/></marker>");
		svg.Should().Contain("<rect x=\"250\" y=\"15\" rx=\"3\" width=\"149\" height=\"100\" stroke=\"#dbdada\" fill=\"white\"/>");
		svg.Should().Contain("<path class=\"em-relation\" fill=\"none\" stroke=\"#333333\" stroke-width=\"1\" marker-end=\"url(#em-arrowhead-mermaid)\" d=\"M349.3333333333333 115 L466.66666666666663 155\"/>");
		svg.Should().Contain("<text font-weight=\"bold\" x=\"30\" y=\"170\">Command/Read Model</text>");
		var dark = Layout("---\nconfig:\n  theme: dark\n---\n" + Cart);
		dark.Boxes[0].Fill.Should().Be("#2d2d2d", $"{dark.Boxes[0].Fill} {dark.LaneFill}");
		dark.LaneFill.Should().NotBe("rgb(250,250,250)", $"{dark.Boxes[0].Fill} {dark.LaneFill}");
	}

	[VerifyTest]
	public void TheAttributeOutputDrawsTheArrowheadsWithoutAStylesheet()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Cart, new RenderOptions { Output = SvgOutput.Attributes }));
		svg.Should().NotContain("<style", $"{svg}");
		svg.Should().NotContain("<marker", $"{svg}");
		svg.Should().Contain("<polygon points=\"0 0, 10 3.5, 0 7\" fill=\"#333333\"");
		svg.Should().Contain("class=\"em-box-text\"");
		svg.Should().Contain("fill=\"#000000\"");
	}

	[VerifyTest]
	public void TheConfigSetsThePaddingAndUseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  eventmodeling:\n    padding: 10\n    useMaxWidth: false\n---\neventmodeling\ntf 01 ui A\n");
		// mermaid.js's viewBox is "-10 -10 408 150".
		layout.ViewBox.Should().Be(new SvgViewBox(-10, -10, 408, 150));
		layout.Width.Should().Be(408);
		layout.Height.Should().Be(150);
	}

	[VerifyTest]
	public void DataThatMermaidJsCannotMeasureIsRefused()
	{
		// corpus/eventmodeling/stm-eventmodeling-tab-word-inline, which mermaid.js refuses.
		var document = (EventModelingDocument)Mermaid.Default.Parse("eventmodeling\n  tf 01 ui A { a \t b }\n");
		var thrown = Throws<MermaidParseException>(() => Layout(document));
		thrown.Message.Should().Contain(EventModelingText.Refusal, $"{thrown.Message}");
	}

	private static EventModelingLayout Layout(string source) => Layout((EventModelingDocument)Mermaid.Default.Parse(source));

	private static EventModelingLayout Layout(EventModelingDocument document)
	{
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new EventModelingModule().Layout(document, context);
	}
}
