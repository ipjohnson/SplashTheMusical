using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// HTML labels as Chromium lays out <c>addHtmlSpan</c>'s <c>div</c>. The expected sizes are the oracle's, from the
/// <c>mermaider-rfc-*</c> and icon cases, whose redux-color theme sets 14px Recursive text and 120px wrapping.
/// </summary>
public class FlowchartHtmlLabelTests
{
	private static readonly FlowchartFont Recursive = new(TextMeasurer.Default, "\"Recursive Variable\", arial, sans-serif", 14);

	private static FlowchartLabelBox Measure(string label, FlowchartLabelType type = FlowchartLabelType.String, bool autoWrap = true) =>
		FlowchartLabelText.Measure(FlowchartLabelText.Lines(label, type, true, autoWrap), Recursive, 120, 120, true);

	private static List<string> Texts(FlowchartLabelBox box) => [.. box.Lines.Select(line => string.Concat(line.Select(run => run.Text)))];

	[Test]
	public void ALineBreaksAfterAHyphen()
	{
		var box = Measure("V2 build\\npath_prefix: elasticsearch-fundamentals");

		SequenceAssert.Equal(Texts(box), "V2 build", "path_prefix:", "elasticsearch-", "fundamentals");
		Math.Abs(box.Width - 120).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(box.Height - 84).Should().BeLessThanOrEqualTo(1e-9);
	}

	[Test]
	public void AWordWiderThanTheWrappingWidthWidensTheLabelAndTheOtherLinesWrapAtThatWidth()
	{
		var box = Measure("V1 TableOfContentNodes");

		SequenceAssert.Equal(Texts(box), "V1", "TableOfContentNodes");
		Math.Abs(box.Width - 137.75).Should().BeLessThanOrEqualTo(1e-9);
	}

	[Test]
	public void AnUnderscoreBetweenLettersIsText()
	{
		SequenceAssert.Equal(FlowchartLabelText.MarkdownRuns("officer_of_firm"), ("officer_of_firm", false, false));
		SequenceAssert.Equal(FlowchartLabelText.MarkdownRuns("a _b_ c"), ("a ", false, false), ("b", false, true), (" c", false, false));
	}

	[Test]
	public void StrongInsideEmphasisIsBoldAndItalic()
	{
		SequenceAssert.Equal(FlowchartLabelText.MarkdownRuns("_**last**Name_"), ("last", true, true), ("Name", false, true));
	}

	[Test]
	public void AMarkdownBlankLineTakesNoLine()
	{
		var lines = FlowchartLabelText.Lines("one\n\n  two", FlowchartLabelType.Markdown, true);

		SequenceAssert.Equal(lines.Select(line => string.Concat(line.Select(run => run.Text))), "one", "two");
	}

	[Test]
	public void AMarkdownLabelStartsAtItsFirstLineWithText()
	{
		var lines = FlowchartLabelText.Lines("\n  \n      The root\n    ", FlowchartLabelType.Markdown, true);

		SequenceAssert.Equal(lines.Select(line => string.Concat(line.Select(run => run.Text))), "The root");
	}

	[Test]
	public void WithoutMarkdownAutoWrapAMarkdownLabelKeepsItsSpacesAndDoesNotWrap()
	{
		const string Label = "This is a long markdown label that would wrap";

		Measure(Label, FlowchartLabelType.Markdown).Lines.Count.Should().BeGreaterThan(1);
		Measure(Label, FlowchartLabelType.Markdown, autoWrap: false).Lines.Should().HaveCount(1);
	}

	[Test]
	public void TheSpaceAfterALeadingIconTakesALineOfItsOwnWhenTheLabelWraps()
	{
		var box = Measure("fa:fa-circle [DBServer\\SharedDbInstance].[SupportDb]");

		box.Lines.Should().HaveCount(3);
		Texts(box)[1].Should().Be("[DBServer\\SharedDbInstance].");
		Math.Abs(box.Width - 192.219).Should().BeLessThanOrEqualTo(0.001);
	}

	[Test]
	public void ALabelOfAnIconAloneHasTheMinimumWidthAndNoHeight()
	{
		var box = Measure("fa:fa-spinner");

		Math.Abs(box.Width - 120).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(box.Height - 0).Should().BeLessThanOrEqualTo(1e-9);
	}

	[Test]
	public void AnImageAloneIsFiveFontSizesSquareAndAnImageWithTextIsAsWideAsTheLabel()
	{
		var measure = new FlowchartMeasure(new MermaidConfig(), "m", "flowchart-v2", TextMeasurer.Default);
		var alone = new FlowNode { Id = "B", Label = "<img src='logo.svg'>", Padding = 15 };
		var withText = new FlowNode { Id = "D", Label = "<img src='logo.svg'> some text", Padding = 15 };
		var broken = new FlowNode { Id = "C", Label = "<img>", Padding = 15 };

		measure.Node(alone, "TB");
		measure.Node(withText, "TB");
		measure.Node(broken, "TB");

		Math.Abs(alone.LabelBox!.Width - 120).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(alone.LabelBox.Height - 80).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(withText.LabelBox!.Height - (withText.LabelBox.Width + withText.LabelBox.LineHeight)).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(broken.LabelBox!.Height - 0).Should().BeLessThanOrEqualTo(1e-9);
	}

	[Test]
	public void AnIconNodeStacksItsLabelAndIcon()
	{
		var label = new FixedLabel(44, 25);

		var icon = ShapeDrawings.Icon(new ShapeNode { Label = label, HasLabel = true, WrappingWidth = 120 });
		var square = ShapeDrawings.IconSquare(new ShapeNode { Label = label, HasLabel = true, AssetHeight = 60, Padding = 15, LabelPosition = "t", WrappingWidth = 120 });
		var bare = ShapeDrawings.Icon(new ShapeNode { Label = new FixedLabel(0, 0), WrappingWidth = 120 });

		(icon.Width, icon.Height).Should().Be((48, 81));
		Math.Abs(square.Width - 75).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(square.Height - 108).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(bare.Width - 48).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(bare.Height - 48).Should().BeLessThanOrEqualTo(1e-9);
		label.Widths.All(width => Math.Abs((width ?? 0) - 120) <= 1e-9).Should().BeTrue();
	}

	private sealed class FixedLabel(double width, double height) : IShapeLabelMeasurer
	{
		public List<double?> Widths { get; } = [];

		public ShapeLabel Measure(double? nodeWidth, bool ignoreMinWidth)
		{
			Widths.Add(nodeWidth);
			return new ShapeLabel(width, height, true);
		}
	}
}
