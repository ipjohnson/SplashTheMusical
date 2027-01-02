using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.State;

/// <summary>
/// The annotations of a state diagram, which <c>docs/enhanced-diagrams.md</c> gives: the words of every type, with a
/// <c>@note</c> above a state, a transition, a composite state and every other statement.
/// </summary>
internal static class StateNotes
{
	/// <summary>The place of an annotation above a statement about a state, a transition, a note or a region.</summary>
	public const int Statement = AnnotationWords.FirstStatement;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new("A state diagram", ["a statement"], []);

	/// <summary>Whether <paramref name="statement"/> sets something of the whole diagram or draws nothing.</summary>
	/// <param name="depth">How many composite states hold it.</param>
	public static bool IsSetting(StateStatement statement, int depth) =>
		statement is StateClassDefinition or StateHideEmptyDescription or StateScale or StateFloatingNote || (depth == 0 && statement is StateDirection);

	/// <summary>The state a statement without a state of its own is about, such as the first of a <c>style</c>, or <c>null</c>.</summary>
	public static string? StateOf(StateStatement statement) => statement switch
	{
		StateStyle style => First(style.Ids),
		StateClassAssignment assignment => First(assignment.Ids),
		StateClick click => click.State.Id,
		StateBlock block => block.Id,
		_ => null,
	};

	/// <summary>Whether a statement has an annotation above it, which most diagrams have none of.</summary>
	public static bool Any(List<StateStatement> statements)
	{
		foreach (var statement in statements)
		{
			if (statement.Annotations.Count > 0 || (statement is StateBlock { Statements: { } inner } && Any(inner)))
			{
				return true;
			}
		}

		return false;
	}

	private static string First(string ids) => ids.IndexOf(',', StringComparison.Ordinal) is >= 0 and var comma ? ids[..comma] : ids;
}
