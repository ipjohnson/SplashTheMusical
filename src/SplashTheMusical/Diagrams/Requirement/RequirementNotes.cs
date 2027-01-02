using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Requirement;

/// <summary>
/// The annotations of a requirement diagram, which <c>docs/enhanced-diagrams.md</c> gives: the words of every type, with a
/// <c>@note</c> above a requirement, an element, a relationship and every other statement.
/// </summary>
internal static class RequirementNotes
{
	/// <summary>The place of an annotation above a statement about a requirement, an element or a relationship.</summary>
	public const int Statement = AnnotationWords.FirstStatement;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new("A requirement diagram", ["a statement"], []);

	/// <summary>The notes above the statements of <paramref name="document"/>, each with the box or the line it is about.</summary>
	public static List<PartNote> Of(RequirementDocument document)
	{
		var notes = new List<PartNote>();
		var relationships = 0;
		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case RequirementRelationship relationship:
					var index = relationships++;
					FlowchartNotes.Add(
						notes,
						statement.Annotations,
						new AnimationElement(RequirementData.EdgeId(relationship, index), AnimationElementKind.Edge),
						$"{Plain(relationship.Source)} and {Plain(relationship.Target)}: {RequirementData.RelationshipName(relationship.Type)}",
						relationship.Source == relationship.Target ? index : PartNote.Whole);
					break;
				default:
					if (NameOf(statement) is { } name)
					{
						FlowchartNotes.Add(notes, statement.Annotations, new AnimationElement(name, AnimationElementKind.Node), Plain(name));
					}

					break;
			}
		}

		return notes;
	}

	/// <summary>Whether a statement has an annotation above it, which most diagrams have none of.</summary>
	public static bool Any(List<RequirementStatement> statements)
	{
		foreach (var statement in statements)
		{
			if (statement.Annotations.Count > 0)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The requirement or the element a statement is about, the first that it names, or <c>null</c>.</summary>
	public static string? NameOf(RequirementStatement statement) => statement switch
	{
		RequirementDefinition definition => definition.Name,
		RequirementElement element => element.Name,
		RequirementStyle style when style.Ids.Count > 0 => style.Ids[0],
		RequirementClassAssignment assignment when assignment.Ids.Count > 0 => assignment.Ids[0],
		_ => null,
	};

	private static string Plain(string name) => FlowchartLabels.Text(FlowchartLabels.Sanitized(name), FlowchartLabelType.Markdown).Trim();
}
