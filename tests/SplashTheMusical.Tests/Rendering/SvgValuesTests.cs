using SplashTheMusical.Rendering;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests.Rendering;

public class SvgValuesTests
{
	[Test]
	public void TheAttributeOutputElementsAreWriterElements()
	{
		var outside = SvgValues.AttributeOutputElements.Where(e => !SvgValues.WriterElements.Contains(e)).ToList();
		outside.Should().BeEmpty($"{string.Join(", ", outside)}");
	}

	[Test]
	public void TheAttributeOutputAttributesAreWriterAttributes()
	{
		var outside = SvgValues.AttributeOutputAttributes.Where(a => !SvgValues.WriterAttributes.Contains(a)).ToList();
		outside.Should().BeEmpty($"{string.Join(", ", outside)}");
	}

	[Test]
	[Arguments("style")]
	[Arguments("marker")]
	[Arguments("filter")]
	[Arguments("feDropShadow")]
	[Arguments("image")]
	public void TheAttributeOutputLeavesOutWhatFlutterSvgDiscards(string element) =>
		SvgValues.AttributeOutputElements.Contains(element).Should().BeFalse();

	[Test]
	[Arguments("dominant-baseline")]
	[Arguments("alignment-baseline")]
	[Arguments("marker-start")]
	[Arguments("marker-mid")]
	[Arguments("marker-end")]
	[Arguments("filter")]
	[Arguments("font-style")]
	[Arguments("color")]
	public void TheAttributeOutputLeavesOutWhatFlutterSvgIgnores(string attribute) =>
		SvgValues.AttributeOutputAttributes.Contains(attribute).Should().BeFalse();
}
