using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Text;

public class MermaidTextTests
{
	private static readonly FontSpec Font = new("Arial", 10);

	/// <summary>A host measurer that gives every character 10 pixels and every line 12.</summary>
	private sealed class MonospaceMeasurer : ITextMeasurer
	{
		public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font) => new(10 * text.Length, 9, 3);
	}

	private static readonly MonospaceMeasurer Host = new();

	[VerifyTest]
	[Row("a<br>b")]
	[Row("a<br/>b")]
	[Row("a<BR />b")]
	[Row("a</br>b")]
	[Row("a<br \t>b")]
	public void FindsEachFormOfTheBreakTag(string text)
	{
		MermaidText.HasBreaks(text).Should().BeTrue();
		Lines(text).Should().Equal(["a", "b"]);
	}

	[VerifyTest]
	[Row("a < b")]
	[Row("<b>bold</b>")]
	[Row("a<brx>b")]
	[Row("a<br")]
	public void IgnoresOtherTags(string text)
	{
		MermaidText.HasBreaks(text).Should().BeFalse();
		Lines(text).Should().Equal([text]);
	}

	[VerifyTest]
	public void KeepsEmptyLines() => Lines("<br/>a<br><br>").Should().Equal(["", "a", "", ""]);

	[VerifyTest]
	public void AHostMeasurerReplacesTheDefault()
	{
		MermaidText.CalculateTextDimensions("abc<br/>de", Font, Host).Should().Be(new TextDimensions(30, 24, 12));
		Math.Abs(MermaidText.CalculateTextWidth("abc", Font) - Math.Round(TextMeasurer.Default.Measure("abc", Font).Width)).Should().BeLessThanOrEqualTo(1e-9);
		MermaidText.WrapLabel("aa bb cc", 35, Font, Host).Should().Be("aa<br/>bb<br/>cc");
		MermaidText.WrapLabel("aa bb cc", 45, Font).Should().Be("aa bb cc");
	}

	[VerifyTest]
	public void RoundsEachLineToWholePixels() =>
		Math.Abs(MermaidText.CalculateTextDimensions("Hello John, how are you?", new FontSpec("Arial", 16)).Width - 181).Should().BeLessThanOrEqualTo(1e-9);

	/// <summary>mermaid.js measures a 16 pixel line of Liberation Sans as 17 high: 14.48 up and 3.39 down, each rounded.</summary>
	[VerifyTest]
	public void RoundsTheAscentAndTheDescentApart() =>
		Math.Abs(MermaidText.CalculateTextDimensions("Request", new FontSpec("Arial", 16)).Height - 17).Should().BeLessThanOrEqualTo(1e-9);

	/// <summary>An SVG <c>text</c> shows no space at its ends and one for each run of white space.</summary>
	[VerifyTest]
	public void MeasuresTextWithItsSpacesCollapsed()
	{
		MermaidText.CalculateTextDimensions(" ab \t cd ", Font, Host).Should().Be(new TextDimensions(50, 12, 12));
		MermaidText.CalculateTextDimensions("ab ", Font, Host).Should().Be(new TextDimensions(20, 12, 12));
	}

	[VerifyTest]
	public void MeasuresNothingForEmptyText() => MermaidText.CalculateTextDimensions("", Font, Host).Should().Be(default(TextDimensions));

	[VerifyTest]
	public void WrapsWhenTheLineAndTheNextWordReachTheMaximum()
	{
		// "bb " measures 20, because SVG text drops the trailing space: 20 + 20 is under 51, and "aa bb" (50) + 20 reaches it.
		MermaidText.WrapLabel("aa bb cc", 51, Font, Host).Should().Be("aa bb<br/>cc");
		MermaidText.WrapLabel("aa  bb", 1000, Font, Host).Should().Be("aa bb");
		MermaidText.WrapLabel("aa bb cc", 51, Font, Host, joinWith: "\n").Should().Be("aa bb\ncc");
	}

	[VerifyTest]
	public void ReturnsALabelWithBreaksAsItIs() => MermaidText.WrapLabel("aa bb<br>cc dd", 10, Font, Host).Should().Be("aa bb<br>cc dd");

	[VerifyTest]
	public void HyphenatesAWordWiderThanTheMaximum()
	{
		MermaidText.WrapLabel("x abcdefg", 30, Font, Host).Should().Be("x<br/>abc-<br/>def-<br/>g");
		var (lines, remaining) = MermaidText.BreakString("abcdef", 30, Font, Host);
		lines.Should().Equal(["abc-", "def"]);
		remaining.Any().Should().BeFalse();
	}

	private static List<string> Lines(string text)
	{
		var lines = new List<string>();
		foreach (var line in MermaidText.SplitBreaks(text))
		{
			lines.Add(line.ToString());
		}

		return lines;
	}
}
