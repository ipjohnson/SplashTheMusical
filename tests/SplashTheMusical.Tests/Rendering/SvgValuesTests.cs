using SplashTheMusical.Rendering;

namespace SplashTheMusical.Tests.Rendering;

public class SvgValuesTests
{
	[VerifyTest]
	public void TheAttributeOutputElementsAreWriterElements()
	{
		var outside = SvgValues.AttributeOutputElements.Where(e => !SvgValues.WriterElements.Contains(e)).ToList();
		outside.Should().BeEmpty($"{string.Join(", ", outside)}");
	}

	[VerifyTest]
	public void TheAttributeOutputAttributesAreWriterAttributes()
	{
		var outside = SvgValues.AttributeOutputAttributes.Where(a => !SvgValues.WriterAttributes.Contains(a)).ToList();
		outside.Should().BeEmpty($"{string.Join(", ", outside)}");
	}

	[VerifyTest]
	[Row("style")]
	[Row("marker")]
	[Row("filter")]
	[Row("feDropShadow")]
	[Row("image")]
	public void TheAttributeOutputLeavesOutWhatFlutterSvgDiscards(string element) =>
		SvgValues.AttributeOutputElements.Contains(element).Should().BeFalse();

	[VerifyTest]
	[Row("dominant-baseline")]
	[Row("alignment-baseline")]
	[Row("marker-start")]
	[Row("marker-mid")]
	[Row("marker-end")]
	[Row("filter")]
	[Row("font-style")]
	[Row("color")]
	public void TheAttributeOutputLeavesOutWhatFlutterSvgIgnores(string attribute) =>
		SvgValues.AttributeOutputAttributes.Contains(attribute).Should().BeFalse();
}
