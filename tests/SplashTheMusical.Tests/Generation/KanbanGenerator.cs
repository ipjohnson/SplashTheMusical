using CsCheck;
using SplashTheMusical.Diagrams.Kanban;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random kanban diagrams in the form <see cref="KanbanParser"/> gives them: columns at the first node's indentation,
/// cards indented deeper, now and then a last node indented less than the first, nodes with an id, text or both in
/// every shape, ids that repeat, <c>@{ }</c> blocks with any of their keys, and <c>::icon()</c> and <c>:::</c> lines.
/// Texts are <see cref="GenText.Label"/> text, with line breaks, entity codes and HTML line breaks.
/// </summary>
/// <remarks>
/// No text holds <c>%</c>, which starts a comment at the start of a line and a directive anywhere, or a <c>&lt;</c>
/// that opens a tag, whose attributes mermaid.js rewrites across lines. A node's text holds no <c>"</c>, which no
/// quoted text can hold, and does not start with <c>`</c>, which after <c>"</c> starts a markdown string. Ids come from
/// a list of what one <c>NODE_ID</c> holds, and icons hold no <c>)</c>.
/// </remarks>
public static class KanbanGenerator
{
	private static readonly string[] Ids =
	[
		"todo", "a", "b1", "x.y", "Ünï", "日本", "a,b", "a/b", "~~~", "a\"b", "n#35;1", "In progress", "id 2  ", "-x", "a:::b", "]",
	];

	private static readonly Gen<string> Text = GenText.Label.Select(t =>
	{
		var text = GenText.WithoutTags(GenText.Without(t, "\"%"));
		return text[0] == '`' ? "x" + text : text;
	});

	private static readonly Gen<string> Value = GenText.Label.Select(t => GenText.WithoutTags(GenText.Without(t, "%")));

	private static readonly Gen<string> Icon = GenText.Line.Select(t => GenText.Without(t, ")"));

	private static readonly Gen<string> Classes = GenText.Line.Select(t => GenText.Without(t, "\n"));

	private static readonly Gen<KanbanMetadata> Metadata =
		Gen.Select(
			Value.OrNull(),
			Value.OrNull(),
			Value.OrNull(),
			Value.OrNull(),
			Gen.Frequency((2, Gen.OneOf("Very High", "High", "Low", "Very Low")), (1, Value)).OrNull(),
			(label, icon, assigned, ticket, priority) => new KanbanMetadata
			{
				Label = label,
				Icon = icon,
				Assigned = assigned,
				Ticket = ticket,
				Priority = priority,
			});

	/// <summary>A node at an indentation, with an id, text or both, and the parts after it.</summary>
	private static Gen<KanbanNode> Node(Gen<int> indent) =>
		Gen.Select(
			indent,
			Gen.Int[0, 2],
			Gen.OneOf(Ids),
			Text,
			Gen.Enum<KanbanNodeShape>(),
			Gen.Frequency((3, Gen.Const((KanbanMetadata?)null)), (2, Metadata.Select(m => (KanbanMetadata?)m))),
			Gen.Frequency((3, Gen.Const((string?)null)), (1, Icon.Select(i => (string?)i))),
			Gen.Frequency((3, Gen.Const((string?)null)), (1, Classes.Select(c => (string?)c))),
			(level, form, id, text, shape, metadata, icon, classes) => new KanbanNode(level, form == 1 ? null : id, form == 0 ? null : text)
			{
				Shape = form == 0 ? KanbanNodeShape.Default : shape,
				Metadata = metadata,
				Icon = icon,
				CssClasses = classes,
			});

	public static Gen<KanbanDocument> Document { get; } =
		(from column in Gen.OneOf(0, 1, 2, 4)
		 from nodes in Gen.Frequency((1, Node(Gen.Const(column))), (2, Node(Gen.OneOf(column + 1, column + 2, column + 4)))).List[0, 7]
		 from lower in Gen.Frequency((5, Gen.Const(false)), (1, Gen.Const(column > 0)))
		 from last in Node(Gen.Int[0, Math.Max(column - 1, 0)])
		 from first in Node(Gen.Const(column))
		 select new KanbanDocument { Nodes = [first, .. nodes, .. lower ? new[] { last } : []] }).WithNestedNotes();
}
