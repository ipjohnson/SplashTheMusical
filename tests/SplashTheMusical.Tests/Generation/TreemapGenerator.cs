using CsCheck;
using SplashTheMusical.Diagrams.Treemap;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random treemaps: either keyword, a title, the accessibility statements, sections nested up to four levels, some
/// empty, leaves with and without a class, and <c>classDef</c> statements with and without styles. Names have quotes of
/// one kind, line breaks and entity codes, which <c>STRING2</c> holds as they are, and no HTML tag but
/// <c>&lt;br&gt;</c>, because mermaid.js rewrites a tag's attributes before it parses. A name has no escapes, so one
/// with both quotes loses its single quotes, and one with <c>%%</c> loses every <c>%</c>, because
/// <c>removeDirectives</c> takes <c>%%{</c> and the text after it out, and <c>cleanupComments</c> takes out a line that
/// starts with <c>%%</c>. The <c>%</c> go last, because taking out a quote can join two of them. Values are whole,
/// decimal, zero, and large and small enough that JavaScript writes them with an exponent.
/// </summary>
public static class TreemapGenerator
{
	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Name = Gen.Frequency(
		(8, GenText.Label.Select(NameFrom)),
		(1, Gen.Const("")),
		(1, Gen.OneOf(Gen.Const("Products"), Gen.Const("Phones"))));

	private static readonly Gen<double> Value = Gen.Frequency(
		(4, Gen.Int[0, 1000].Select(i => (double)i)),
		(4, Gen.Select(Gen.Int[0, 1000], Gen.Int[1, 99], (whole, hundredths) => whole + (hundredths / 100.0))),
		(1, Gen.Const(0.0)),
		(1, Gen.OneOf(Gen.Const(1.5e25), Gen.Const(2.5e-7))));

	private static readonly Gen<string?> ClassName = Gen.OneOf(Gen.Const("important"), Gen.Const("x"), Gen.Const("_leaf1")).OrNull();

	private static readonly Gen<TreemapNode> Leaf =
		Gen.Select(Name, Value, ClassName, (name, value, className) => new TreemapNode(name, value) { ClassName = className });

	private static readonly Gen<TreemapClassDef> ClassDef = Gen.Select(
		Gen.OneOf(Gen.Const("important"), Gen.Const("x1"), Gen.Const("_leaf1")),
		Gen.OneOf(Gen.Const(""), Gen.Const("fill:#f96"), Gen.Const("fill:red,stroke:#333,stroke-width:2px"), Gen.Const("color:blue  ")),
		(name, styles) => new TreemapClassDef(name, styles));

	public static Gen<TreemapDocument> Document { get; } =
		Gen.Select(
			Gen.Bool,
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Node(3).List[0, 5],
			ClassDef.List[0, 3],
			(beta, title, accTitle, accDescr, nodes, classDefs) => new TreemapDocument
			{
				Beta = beta,
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = accDescr,
				Nodes = nodes,
				ClassDefs = classDefs,
			});

	/// <summary>A leaf, or a section with up to <paramref name="depth"/> levels below it.</summary>
	private static Gen<TreemapNode> Node(int depth) =>
		depth == 0
			? Leaf
			: Gen.Frequency(
				(2, Leaf),
				(1, Gen.Select(Name, ClassName, Node(depth - 1).List[0, 4], (name, className, children) => new TreemapNode(name) { ClassName = className, Children = children })));

	/// <summary>The name the generator makes of <paramref name="label"/>.</summary>
	public static string NameFrom(string label) => WithoutDirectives(OneQuoteKind(GenText.WithoutTags(label)));

	private static string WithoutDirectives(string name) =>
		name.Contains("%%", StringComparison.Ordinal) ? GenText.Without(name, "%") : name;

	private static string OneQuoteKind(string name) =>
		name.Contains('"', StringComparison.Ordinal) && name.Contains('\'', StringComparison.Ordinal) ? GenText.Without(name, "'") : name;
}
