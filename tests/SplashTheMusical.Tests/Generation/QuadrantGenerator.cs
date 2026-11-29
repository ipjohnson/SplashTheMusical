using CsCheck;
using SplashTheMusical.Diagrams.Quadrant;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random quadrant charts in the form <see cref="QuadrantParser"/> gives them: both axes with one end, with an arrow
/// and with two ends, the four quadrants, points with and without a class and styles, <c>classDef</c> statements, the
/// title, empty or not, and the accessibility title and description in both forms. Texts are
/// <see cref="GenText.Label"/> text, with line breaks, entity codes and HTML line breaks.
/// </summary>
/// <remarks>
/// No text holds <c>"</c>, which no form of a <c>text</c> can hold, <c>%</c>, which starts a comment at the start of
/// a line and a directive inside quotes, or <c>`</c>, which after <c>"</c> starts a markdown string. Styles are ones
/// <c>parseStyles</c> accepts, because it refuses every other.
/// </remarks>
public static class QuadrantGenerator
{
	private static readonly string[] Positions = ["0", "1", "0.5", "0.25", "0.30", "0.123", "0.9", "0.05"];

	/// <summary>Point classes, which are <c>\w+</c>. A <c>classDef</c> name has no <c>_</c>, which <c>idString</c> has no token for.</summary>
	private static readonly string[] Classes = ["class1", "c_2", "A", "9"];

	private static readonly string[] DefinedClasses = ["class1", "A", "9"];

	private static readonly string[] Styles =
	[
		"radius: 10", "radius:3", "color: #ff0000", "color: 0f0", "stroke-color: #10f0f0", "stroke-width: 5px",
		"radius  :  25", "stroke-width:10px", "color : #ABCDEF",
	];

	private static readonly Gen<string> Text = GenText.Label.Select(t => GenText.WithoutTags(GenText.Without(t, "\"%`")));

	private static readonly Gen<List<string>> StyleList = Gen.OneOf(Styles).List[1, 3];

	private static readonly Gen<QuadrantStatement> Axis =
		Gen.Select(
			Gen.OneOf(QuadrantAxisKind.X, QuadrantAxisKind.Y),
			Text,
			Gen.Int[0, 2],
			Text,
			(axis, start, form, end) => (QuadrantStatement)(form switch
			{
				0 => new QuadrantAxis(axis, start),
				1 => new QuadrantAxis(axis, start) { Arrow = true },
				_ => new QuadrantAxis(axis, start) { Arrow = true, End = end },
			}));

	private static readonly Gen<QuadrantStatement> Label =
		Gen.Select(Gen.Int[1, 4], Text, (quadrant, text) => (QuadrantStatement)new QuadrantLabel(quadrant, text));

	private static readonly Gen<QuadrantStatement> Point =
		Gen.Select(
			Text,
			Gen.OneOf(Classes).OrNull(),
			Gen.OneOf(Positions),
			Gen.OneOf(Positions),
			Gen.Frequency((2, Gen.Const(new List<string>())), (1, StyleList)),
			(text, className, x, y, styles) => (QuadrantStatement)new QuadrantPoint(text, x, y) { ClassName = className, Styles = styles });

	private static readonly Gen<QuadrantStatement> ClassDef =
		Gen.Select(Gen.OneOf(DefinedClasses), StyleList, (name, styles) => (QuadrantStatement)new QuadrantClassDef(name, styles));

	private static readonly Gen<QuadrantStatement> Statement = Gen.Frequency((2, Axis), (2, Label), (4, Point), (1, ClassDef));

	public static Gen<QuadrantDocument> Document { get; } =
		Gen.Select(
			Gen.Frequency((4, GenText.Line.OrNull()), (1, Gen.Const((string?)""))),
			GenText.Line.OrNull(),
			GenText.Lines.OrNull(),
			Statement.List[0, 8],
			(title, accTitle, description, statements) => new QuadrantDocument
			{
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = description,
				Statements = statements,
			});
}
