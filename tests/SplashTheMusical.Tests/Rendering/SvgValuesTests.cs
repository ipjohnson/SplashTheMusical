using System.Collections.Frozen;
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

	[VerifyTest]
	[Row("rgb(1, 2, 3)", true)]
	[Row("RGB(1, 2, 3)", true)]
	[Row("OkLch(50% 0.1 120)", true)]
	[Row("Color(srgb 1 0 0)", true)]
	[Row("rgbx(1, 2, 3)", false)]
	[Row("rg(1, 2, 3)", false)]
	[Row("url(1)", false)]
	public void APaintCallsAColorFunctionInAnyCase(string value, bool allowed) =>
		SvgValues.IsAllowedPaint(value).Should().Be(allowed);

	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	public void TheCaseInsensitiveLookupsAllocateNothing()
	{
		Allocations.Measure(() => Found = SvgValues.IsAllowedPaint("OkLch(50% 0.1 120)")).Should().Be(0);
		Allocations.Measure(() => Found = CssText.IsOneOfIgnoreCase("Drop-Shadow".AsSpan(), Names)).Should().Be(0);
	}

	private static readonly string[] Names = ["rgb", "drop-shadow"];

	private static bool Found { get; set; }

	[VerifyTest]
	[Row("rgb(1, 2, 3)", true)]
	[Row("HSLA(1, 2%, 3%, 0.5)", true)]
	[Row("Drop-Shadow(1px 1px 2px #000)", true)]
	[Row("BLUR(2px)", true)]
	[Row("blurry(2px)", false)]
	[Row("url(x)", false)]
	public void AThemeValueCallsAFunctionInAnyCase(string value, bool allowed) =>
		(CssDeclaration.FromTheme("fill", value) is not null).Should().Be(allowed);

	[VerifyTest]
	[Row("hsl")]
	[Row("HsL")]
	[Row("hs")]
	[Row("hsla")]
	[Row("h\u017Fl")]
	[Row("\u0130")]
	[Row("")]
	[Row("RGBA")]
	public void OneOfIgnoreCaseFindsWhatAFrozenSetOfOrdinalIgnoreCaseFinds(string text)
	{
		string[] names = ["rgb", "rgba", "hsl", "i"];
		var set = FrozenSet.Create(StringComparer.OrdinalIgnoreCase, names);
		CssText.IsOneOfIgnoreCase(text, names).Should().Be(set.GetAlternateLookup<ReadOnlySpan<char>>().Contains(text));
	}
}
