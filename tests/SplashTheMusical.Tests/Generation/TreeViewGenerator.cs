using CsCheck;
using SplashTheMusical.Diagrams.TreeView;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random tree views in the form <see cref="TreeViewParser"/> gives them: a title, the accessibility statements, and up
/// to five nodes at the top with files and directories nested up to four levels, some empty, with and without a class,
/// an icon and a description. Names are <see cref="GenText.Label"/> text, with quotes, line breaks, entity codes and
/// HTML line breaks, empty names, and names that look like a title or an annotation. One document in six has names
/// with box-drawing characters, which the writer writes as box-drawn rows.
/// </summary>
/// <remarks>
/// No name holds an HTML tag but <c>&lt;br&gt;</c>, because mermaid.js rewrites a tag's attributes before it parses,
/// or <c>%</c> where it holds <c>%%</c>, which would start a comment or a directive. A name with both quotes that is not
/// a bare name before an icon loses its single quotes, and a file's name loses the <c>/</c> at its end, because no form could hold
/// them. A box-drawn document has no tab or line break in a name or description, which the box-drawing step rewrites,
/// and no branch character, which it reads as a row's prefix.
/// </remarks>
public static class TreeViewGenerator
{
	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Name = Gen.Frequency(
		(8, GenText.Label),
		(1, Gen.Const("")),
		(2, Gen.OneOf("src", "index.ts", "README.md", "my file.js", "But  _  _ton💓.tsx", ".env", "title.md", "a :::1b", "x##y", "it's \"x\"")));

	private static readonly Gen<string> BoxName = Gen.OneOf("Section ─ A.txt", "a━b", "│ x", "┃", "──");

	private static readonly Gen<string?> CssClass = Gen.OneOf("highlight", "my-class", "_x").OrNull();

	private static readonly Gen<string?> Icon = Gen.Frequency(
		(3, Gen.Const((string?)null)),
		(1, Gen.OneOf("none", "logos:react", "fa:bell", "folder", "a-b:c_d").Select(icon => (string?)icon)));

	private static readonly Gen<string?> Description = Gen.Frequency(
		(3, Gen.Const((string?)null)),
		(2, GenText.Line.Select(line => (string?)line)));

	public static Gen<TreeViewDocument> Document { get; } =
		Gen.Select(
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Node(3, Name).List[0, 5],
			Gen.Frequency((5, Gen.Const(false)), (1, Gen.Const(true))),
			Node(2, BoxName),
			(title, accTitle, accDescr, nodes, boxed, boxNode) =>
			{
				var document = new TreeViewDocument
				{
					DiagramTitle = title,
					AccessibilityTitle = accTitle,
					AccessibilityDescription = accDescr,
					Nodes = nodes,
				};
				if (boxed)
				{
					document.Nodes.Add(boxNode);
					foreach (var node in document.Nodes)
					{
						ForBoxes(node);
					}
				}

				return document;
			}).WithNestedNotes();

	/// <summary>A file, or a directory with up to <paramref name="depth"/> levels below it.</summary>
	private static Gen<TreeViewNode> Node(int depth, Gen<string> name)
	{
		var file = Gen.Select(name, CssClass, Icon, Description, (n, cssClass, icon, description) =>
			new TreeViewNode(Writable(n, TreeViewNodeType.File)) { CssClass = cssClass, Icon = icon, Description = description });
		return depth == 0
			? file
			: Gen.Frequency(
				(2, file),
				(1, Gen.Select(name, CssClass, Icon, Description, Node(depth - 1, name).List[0, 4], (n, cssClass, icon, description, children) =>
					new TreeViewNode(Writable(n, TreeViewNodeType.Directory), TreeViewNodeType.Directory)
					{
						CssClass = cssClass,
						Icon = icon,
						Description = description,
						Children = children,
					})));
	}

	/// <summary>The node and the nodes below it without tabs and line breaks, which box-drawn rows cannot hold.</summary>
	private static void ForBoxes(TreeViewNode node)
	{
		if (node.Name.AsSpan().IndexOfAny('\t', '\n') >= 0)
		{
			node.Name = Writable(GenText.Without(node.Name, "\t\n"), node.NodeType);
		}

		if (node.Description is { } description && description.Contains('\t', StringComparison.Ordinal))
		{
			node.Description = GenText.Without(description, "\t");
		}

		foreach (var child in node.Children)
		{
			ForBoxes(child);
		}
	}

	/// <summary>
	/// The name of a file, or of a directory, without the text the writer refuses. Taking characters out can make another
	/// such text, so it repeats.
	/// </summary>
	private static string Writable(string name, TreeViewNodeType nodeType)
	{
		if (name.Length == 0)
		{
			return name;
		}

		while (true)
		{
			var next = GenText.WithoutTags(name);
			if (next.Contains("%%", StringComparison.Ordinal))
			{
				next = GenText.Without(next, "%");
			}

			if (nodeType == TreeViewNodeType.File)
			{
				next = next.TrimEnd('/');
			}

			var token = nodeType == TreeViewNodeType.Directory ? next + "/" : next;
			if (next.Contains('"', StringComparison.Ordinal) && next.Contains('\'', StringComparison.Ordinal) && !TreeViewWriter.IsBare(token, " icon(none)"))
			{
				next = GenText.Without(next, "'");
			}

			if (next == name)
			{
				return name;
			}

			name = next;
		}
	}
}
