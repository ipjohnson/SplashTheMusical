using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Class;

/// <summary>
/// The annotations of a class diagram, which <c>docs/enhanced-diagrams.md</c> gives: the words of every type, with a
/// <c>@note</c> above a class, a member, a relation, a namespace and every other statement.
/// </summary>
internal static class ClassNotes
{
	/// <summary>The place of an annotation above a statement or a member.</summary>
	public const int Statement = AnnotationWords.FirstStatement;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new("A class diagram", ["a statement"], []);

	/// <summary>The place of an annotation above the statement that starts with a token of <paramref name="kind"/>.</summary>
	public static int PlaceOf(ClassTokenKind kind) =>
		kind is ClassTokenKind.ClassDef or ClassTokenKind.Direction or ClassTokenKind.AccTitle or ClassTokenKind.AccDescr or ClassTokenKind.AccDescrMultilineValue
			? AnnotationWords.Setting
			: Statement;

	/// <summary>The first of the names of classes that commas separate in a statement, such as a <c>cssClass</c>.</summary>
	public static string First(string names) => names.IndexOf(',', StringComparison.Ordinal) is >= 0 and var comma ? names[..comma] : names;

	/// <summary>The text of a label as the picture shows it, on one line.</summary>
	public static string Plain(string label) => FlowchartLabels.Text(FlowchartLabels.Sanitized(label), FlowchartLabelType.Markdown).Trim();

	/// <summary>Whether a statement or a member has an annotation above it, which most diagrams have none of.</summary>
	public static bool Any(List<ClassStatement> statements)
	{
		foreach (var statement in statements)
		{
			if (statement.Annotations.Count > 0 || statement is ClassDefinition { MemberAnnotations: { Count: > 0 } } || (statement is ClassNamespace space && Any(space.Statements)))
			{
				return true;
			}
		}

		return false;
	}
}
