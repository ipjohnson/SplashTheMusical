using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// SVG labels (<c>htmlLabels: false</c>) as <c>createText</c> lays them out and mermaid.js measures them. The expected
/// sizes and text are the oracle's for <c>e2e-flowchart-visual-check-5a-…</c> and
/// <c>e2e-flowchart-visual-check-stadium-tall-labels</c>, whose redux-color theme sets 14px text.
/// </summary>
public class FlowchartSvgLabelTests
{
	private static readonly FlowchartFont Trebuchet = new(TextMeasurer.Default, "\"trebuchet ms\", verdana, arial, sans-serif", 14);

	[VerifyTest]
	[Row("first", 26.5625)]
	[Row("second", 49.15625)]
	public void AnEdgeLabelHasABackgroundTwoWiderOnEachSide(string label, double width)
	{
		var box = FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(label, FlowchartLabelType.Text), Trebuchet, 200, 0, background: true);

		Math.Abs(box.Width - width).Should().BeLessThanOrEqualTo(0.001);
		Math.Abs(box.Height - 20).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void AShortNodeLabelIsWidenedToTheMinimumAndStaysCentred()
	{
		var box = FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines("Start", FlowchartLabelType.Text), Trebuchet, 120, 120, background: false);

		Math.Abs(box.Width - 120).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(box.Height - 16).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(box.X - -60).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(box.Y - 1).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void LinesAre11EmApartAndEachLineBoxIsTheRoundedAscentAndDescent()
	{
		var box = FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines("one<br>two", FlowchartLabelType.Text), Trebuchet, 200, 0, background: true);

		box.Lines.Should().HaveCount(2);
		Math.Abs(box.Height - 35.4).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void ALineWiderThanTheWrappingWidthIsSplitBetweenWords()
	{
		const string Label = "A long stadium label that wraps into many lines without losing its circular end caps or letting text cross the border";
		var courier = new FlowchartFont(TextMeasurer.Default, "courier", 14);

		var box = FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines(Label, FlowchartLabelType.Text), courier, 120, 0, background: false);

		var text = string.Concat(box.Lines.SelectMany(line => line.Select(run => run.Text)));

		text.Should().Be("A long stadiumlabel that wrapsinto many lineswithout losing itscircular end capsor letting text crossthe border");
	}

	[VerifyTest]
	public void AWordWiderThanTheWrappingWidthIsSplitBetweenCharacters()
	{
		var box = FlowchartLabelText.MeasureSvg(FlowchartLabels.SvgLines("abcdefghijklmnop", FlowchartLabelType.Text), Trebuchet, 40, 0, background: false);

		box.Lines.Count.Should().BeGreaterThan(1);
		string.Concat(box.Lines.SelectMany(line => line.Select(run => run.Text))).Should().Be("abcdefghijklmnop");
		box.Lines.All(line => FlowchartLabelText.LineWidth(line, Trebuchet) <= 40).Should().BeTrue();
	}

	[VerifyTest]
	public void AMarkdownLabelsStrongTextIsABoldWordOfItsOwn()
	{
		var lines = FlowchartLabels.SvgLines("The **cat** in", FlowchartLabelType.Markdown);

		lines.Should().HaveCount(1);
		SequenceAssert.Equal(lines[0],
			new LabelRun("The", false, false),
			new LabelRun("cat", true, false),
			new LabelRun("in", false, false));
	}

	[VerifyTest]
	public void ANodesTextIsCentredOnTheNode()
	{
		// mermaid.js translates the label's group by (0, y), starts each line at x 0 with text-anchor middle, and puts the
		// first baseline 1em below the group's origin.
		var svg = Rendering.SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  htmlLabels: false\n  themeVariables:\n    fontSize: 14px\n---\nflowchart LR\n  A[Start] --> B[A label that wraps onto more lines]\n"));

		var nodes = svg[svg.IndexOf("class=\"nodes\"", StringComparison.Ordinal)..];
		nodes.Should().Contain("<tspan x=\"0\" y=\"14\">Start</tspan>");
		nodes.Should().NotContain("<tspan x=\"60\"");
	}
}
