using CsCheck;
using SplashTheMusical.Diagrams.Pie;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random pie charts: <c>showData</c>, a title, the accessibility statements and sections, some of them with the same
/// label. Labels have quotes, backslashes, line breaks and entity codes, which the writer escapes or keeps, and no
/// HTML tag but <c>&lt;br&gt;</c>, because mermaid.js rewrites a tag's attributes before it parses. A label with
/// <c>%%</c> loses every <c>%</c>, because <c>removeDirectives</c> takes <c>%%{</c> and the text after it out. Values
/// are whole, decimal, zero, and large and small enough that JavaScript writes them with an exponent.
/// </summary>
public static class PieGenerator
{
	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Label = Gen.Frequency(
		(8, GenText.Label.Select(GenText.WithoutTags).Select(WithoutDirectives)),
		(1, Gen.Const("")),
		(1, Gen.OneOf(Gen.Const("Dogs"), Gen.Const("Cats"))));

	private static readonly Gen<double> Value = Gen.Frequency(
		(4, Gen.Int[0, 1000].Select(i => (double)i)),
		(4, Gen.Select(Gen.Int[0, 1000], Gen.Int[1, 99], (whole, hundredths) => whole + (hundredths / 100.0))),
		(1, Gen.Const(0.0)),
		(1, Gen.OneOf(Gen.Const(1.5e25), Gen.Const(2.5e-7))));

	public static Gen<PieDocument> Document { get; } =
		Gen.Select(
			Gen.Bool,
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Gen.Select(Label, Value, (label, value) => new PieSection(label, value)).List[0, 8],
			(showData, title, accTitle, accDescr, sections) => new PieDocument
			{
				ShowData = showData,
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = accDescr,
				Sections = sections,
			});

	private static string WithoutDirectives(string label) =>
		label.Contains("%%", StringComparison.Ordinal) ? GenText.Without(label, "%") : label;
}
