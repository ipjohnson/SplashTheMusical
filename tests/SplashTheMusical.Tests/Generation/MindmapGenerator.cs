using CsCheck;
using SplashTheMusical.Diagrams.Mindmap;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random mindmaps in the form <see cref="MindmapParser"/> gives them: an empty mindmap, or a root and up to 14 more
/// nodes, at most six levels below it, of every shape, with and without an id, an icon and a class, at levels that are two more than the parent's,
/// or more or less than that, and siblings at levels that go down. Labels are <see cref="GenText.Label"/> text, with
/// line breaks, entity codes, brackets and HTML line breaks.
/// </summary>
/// <remarks>
/// No label holds an HTML tag but <c>&lt;br&gt;</c>, because mermaid.js rewrites a tag's attributes before it parses,
/// or <c>%</c> where it holds <c>%%</c>, which would start a comment at the start of a line. A label that needs quotes
/// holds no <c>"</c> and starts with no backtick, because no form could hold them.
/// </remarks>
public static class MindmapGenerator
{
	/// <summary>The most levels below the root, which keeps the tree within the nesting <see cref="DocumentDump"/> reads.</summary>
	private const int MaxDepth = 6;

	private static readonly Gen<string> Label = GenText.Label.Select(Writable);

	private static readonly Gen<string?> Id = Gen.Frequency(
		(4, Gen.Const((string?)null)),
		(1, Gen.OneOf("id", "n1", "x_y", "node-2", "日本", "a]b").Select(id => (string?)id)));

	private static readonly Gen<string?> Icon = Gen.Frequency(
		(3, Gen.Const((string?)null)),
		(2, Gen.OneOf("fa fa-book", "mdi:fire", "fa fa-fw fa-house", "bomb").Select(icon => (string?)icon)),
		(1, GenText.Line.Select(line => (string?)GenText.WithoutTags(GenText.Without(line, ")")))));

	private static readonly Gen<string?> Class = Gen.Frequency(
		(3, Gen.Const((string?)null)),
		(1, Gen.OneOf("hot", "m-4 p-8", "urgent").Select(name => (string?)name)));

	private static readonly Gen<MindmapNode> Node =
		Gen.Select(
			Label,
			Gen.OneOf(Enum.GetValues<MindmapShape>()),
			Id,
			Icon,
			Class,
			(label, shape, id, icon, classes) => new MindmapNode(label, shape, id) { Icon = icon, Class = classes });

	/// <summary>A node, how many levels up from the last node its parent is, and how its level differs from the usual.</summary>
	private static readonly Gen<(MindmapNode Node, int Up, int Step)> Placed =
		Gen.Select(Node, Gen.Frequency((3, Gen.Int[0, 1]), (1, Gen.Int[2, 4])), Gen.Frequency((4, Gen.Const(0)), (1, Gen.Int[-1, 2])));

	public static Gen<MindmapDocument> Document { get; } =
		Gen.Frequency(
			(1, Gen.Const(0).Select(_ => new MindmapDocument())),
			(14, Gen.Select(Node, Placed.List[0, 14], Tree))).WithNestedNotes();

	/// <summary>
	/// The db's tree of <paramref name="root"/> and the nodes after it. A node's level is the parent's and 2, then
	/// <c>Step</c>, for a first child, and its sibling's less 1 when <c>Step</c> is negative for a later one. It stays
	/// more than the parent's.
	/// </summary>
	private static MindmapDocument Tree(MindmapNode root, List<(MindmapNode Node, int Up, int Step)> rest)
	{
		root.Level = 0;
		var path = new List<MindmapNode> { root };
		foreach (var (node, up, step) in rest)
		{
			var at = Math.Min(MaxDepth - 1, Math.Max(0, path.Count - 1 - up));
			var parent = path[at];
			path.RemoveRange(at + 1, path.Count - at - 1);
			var level = parent.Children.Count == 0
				? parent.Level!.Value + Math.Max(1, 2 + step)
				: Math.Max(parent.Level!.Value + 1, parent.Children[^1].Level!.Value + Math.Min(0, step));
			node.Level = level;
			parent.Children.Add(node);
			path.Add(node);
		}

		return new MindmapDocument { Root = root };
	}

	/// <summary>The label without the text the writer refuses. Taking characters out can make another such text, so it repeats.</summary>
	private static string Writable(string label)
	{
		while (true)
		{
			var next = GenText.WithoutTags(label);
			if (next.Contains("%%", StringComparison.Ordinal))
			{
				next = GenText.Without(next, "%");
			}

			var bare = MindmapLexer.IsBareDescription(next) && next[0] != '-';
			if (!bare && (next.Contains('"', StringComparison.Ordinal) || next[0] == '`'))
			{
				next = GenText.Without(next, "\"`");
			}

			if (next == label)
			{
				return label;
			}

			label = next;
		}
	}
}
