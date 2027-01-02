using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// Writes a <see cref="MindmapDocument"/> as <c>mindmap.jison</c> reads it: one node per line, indented two spaces
/// more than its <see cref="MindmapNode.Level"/>, and its <c>::icon(…)</c> and <c>:::</c> lines after it. A node is
/// its bare label when it has the default shape, its id is its label and the label lexes as one <c>NODE_ID</c>.
/// Otherwise it is its id, left out when it is the label, and its label between the shape's brackets: <c>(-</c> and
/// <c>(-</c> for the default shape, <c>(</c> and <c>)</c>, <c>[</c> and <c>]</c>, <c>((</c> and <c>))</c>, <c>)</c>
/// and <c>(</c>, <c>))</c> and <c>((</c>, and <c>{{</c> and <c>}}</c>. A label there is bare when it lexes as one
/// <c>NODE_DESCR</c>, and between double quotes otherwise. The annotations of a node stand above it, with its
/// indentation.
/// </summary>
/// <remarks>
/// A document is refused when no text reads back as it: a label with a <c>"</c> that cannot be bare, or that starts
/// with a backtick, an id that does not lex as one <c>NODE_ID</c>, an icon with a <c>)</c>, a class with a line break,
/// levels that put a node under another parent, and text that mermaid.js changes before the lexer reads it, such as a
/// line that starts with <c>%%</c> or an HTML tag with a quoted attribute.
/// </remarks>
internal static class MindmapWriter
{
	public static void Write(MindmapDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (document.AccessibilityTitle is not null || document.AccessibilityDescription is not null)
		{
			throw new ArgumentException("A mindmap has no accTitle or accDescr.", nameof(document));
		}

		var body = new StringBuilder();
		var annotated = Write(document, body, annotations: false);
		var written = body.ToString();
		CheckPrepared(written);
		if (annotated)
		{
			_ = Write(document, output, annotations: true);
		}
		else
		{
			output.Append(written);
		}
	}

	/// <summary>Writes the body with the annotations or without them, and returns whether it has any.</summary>
	private static bool Write(MindmapDocument document, StringBuilder output, bool annotations)
	{
		var annotated = false;
		output.Append("mindmap\n");
		if (document.Root is { } root)
		{
			if (root.Level is not (null or 0))
			{
				throw new ArgumentException($"The root's level is {root.Level}, and a root's level is 0.", nameof(document));
			}

			annotated = WriteTree(root, output, annotations);
		}

		return annotated;
	}

	/// <summary>
	/// Each node after its parent, in order. A child's level is more than its parent's and no more than an earlier
	/// sibling's, because the db makes a node the child of the last node before it with a smaller level.
	/// </summary>
	private static bool WriteTree(MindmapNode root, StringBuilder output, bool annotations)
	{
		var annotated = root.Annotations.Count > 0;
		var seen = new HashSet<MindmapNode>(ReferenceEqualityComparer.Instance);
		var stack = new Stack<(MindmapNode Node, int Level, int Child, int Previous)>();
		WriteNode(root, 0, output, annotations, seen);
		stack.Push((root, 0, 0, int.MaxValue));
		while (stack.TryPop(out var frame))
		{
			var (node, level, child, previous) = frame;
			if (child == node.Children.Count)
			{
				continue;
			}

			var next = node.Children[child] ?? throw new ArgumentException($"The node {node.Label} has a null child.", nameof(root));
			var nextLevel = next.Level ?? level + 2;
			if (nextLevel <= level)
			{
				throw new ArgumentException($"The node {next.Label} has level {nextLevel}, which is not more than its parent's {level}.", nameof(root));
			}

			if (nextLevel > previous)
			{
				throw new ArgumentException($"The node {next.Label} has level {nextLevel}, more than the {previous} of the sibling before it, so it would read back as that sibling's child.", nameof(root));
			}

			stack.Push((node, level, child + 1, nextLevel));
			annotated |= next.Annotations.Count > 0;
			WriteNode(next, nextLevel, output, annotations, seen);
			stack.Push((next, nextLevel, 0, int.MaxValue));
		}

		return annotated;
	}

	private static void WriteNode(MindmapNode node, int level, StringBuilder output, bool annotations, HashSet<MindmapNode> seen)
	{
		if (!seen.Add(node))
		{
			throw new ArgumentException($"The node {node.Label} is in the tree twice.", nameof(node));
		}

		var indent = level + 2;
		if (annotations)
		{
			AnnotationWriter.WriteAbove(output, node.Annotations, MindmapParser.Words, new string(' ', indent));
		}

		output.Append(' ', indent);
		WriteShape(node, output);
		output.Append('\n');
		if (node.Icon is { } icon)
		{
			if (icon.Length == 0 || icon.Contains(')', StringComparison.Ordinal))
			{
				throw new ArgumentException($"The icon {icon} is empty or has a ')'.", nameof(node));
			}

			output.Append(' ', indent).Append("::icon(").Append(icon).Append(")\n");
		}

		if (node.Class is { } classes)
		{
			if (classes.Length == 0 || classes.AsSpan().IndexOfAny(['\n', '\r', (char)0x2028, (char)0x2029]) >= 0)
			{
				throw new ArgumentException($"The class {classes} is empty or has a line break.", nameof(node));
			}

			output.Append(' ', indent).Append(":::").Append(classes).Append('\n');
		}
	}

	private static void WriteShape(MindmapNode node, StringBuilder output)
	{
		var withoutId = node.Id == node.Label;
		if (node.Shape == MindmapShape.Default && withoutId && IsBareId(node.Label))
		{
			output.Append(node.Label);
			return;
		}

		if (!withoutId)
		{
			if (!IsBareId(node.Id))
			{
				throw new ArgumentException($"The id {node.Id} does not lex as one NODE_ID.", nameof(node));
			}

			output.Append(node.Id);
		}

		var (open, close) = node.Shape switch
		{
			MindmapShape.Default => ("(-", "(-"),
			MindmapShape.RoundedRect => ("(", ")"),
			MindmapShape.Rect => ("[", "]"),
			MindmapShape.Circle => ("((", "))"),
			MindmapShape.Cloud => (")", "("),
			MindmapShape.Bang => ("))", "(("),
			MindmapShape.Hexagon => ("{{", "}}"),
			_ => throw new ArgumentOutOfRangeException(nameof(node), node.Shape, null),
		};
		output.Append(open);
		var label = node.Label;

		// A '-' first makes a lone '(' before it '(-', and the label '-' with a ')' after it '-)', a closing bracket.
		if (MindmapLexer.IsBareDescription(label) && !(label[0] == '-' && (open == "(" || (label.Length == 1 && close[0] == ')'))))
		{
			output.Append(label);
		}
		else if (!label.Contains('"', StringComparison.Ordinal) && label[0] != '`')
		{
			output.Append('"').Append(label).Append('"');
		}
		else
		{
			throw new ArgumentException($"The label {label} cannot be written so that it reads back as itself.", nameof(node));
		}

		output.Append(close);
	}

	/// <summary>Whether <paramref name="text"/> lexes at the start of a statement as one <c>NODE_ID</c> that is all of it.</summary>
	private static bool IsBareId(string text) =>
		MindmapLexer.IdLength(text) == text.Length && MindmapLexer.RuleBeforeId(text) == MindmapTokenKind.End;

	/// <summary>
	/// Refuses text that mermaid.js changes before the lexer reads it, as <see cref="FlowchartText.Prepare"/> does, in a
	/// way the parser does not turn back.
	/// </summary>
	private static void CheckPrepared(string text)
	{
		var prepared = new PooledChars(text.Length + 16);
		var restored = new PooledChars(text.Length + 16);
		try
		{
			FlowchartText.Prepare(text, ref prepared, foldSpaceAfterBraces: false);
			FlowchartText.Restore(prepared.AsSpan(), ref restored);
			var read = restored.AsSpan();
			if (read.Length != text.Length + 1 || !read[..^1].SequenceEqual(text))
			{
				throw new ArgumentException($"mermaid.js changes the text before it reads it:\n{text}", nameof(text));
			}
		}
		finally
		{
			prepared.Dispose();
			restored.Dispose();
		}
	}
}
