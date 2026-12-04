using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// Writes an <see cref="IshikawaDocument"/> as <c>ishikawa.jison</c> reads it: <c>ishikawa-beta</c>, the root indented
/// two spaces, and each cause on a line of its own after its parent, indented two spaces per level below the root. A
/// document without a root is the keyword line alone: <c>Diagram.fromText</c> adds a line break, and the two line
/// breaks lex as a <c>SPACELINE</c>, a statement without text.
/// </summary>
/// <remarks>
/// A document is refused when no text reads back as it: accessibility text, which the grammar has no statement for, a
/// text that is empty, has space at its start or its end or a line break, starts with <c>%%</c> or with the word
/// <c>ishikawa</c>, which lex as a comment and the keyword, and text that mermaid.js changes before the lexer reads it,
/// such as an HTML tag with a quoted attribute.
/// </remarks>
internal static class IshikawaWriter
{
	private const int Indent = 2;

	public static void Write(IshikawaDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (document.AccessibilityTitle is not null || document.AccessibilityDescription is not null)
		{
			throw new ArgumentException("An Ishikawa diagram has no accTitle or accDescr.", nameof(document));
		}

		var start = output.Length;
		output.Append("ishikawa-beta\n");
		if (document.Root is not { } root)
		{
			return;
		}

		var seen = new HashSet<IshikawaNode>(ReferenceEqualityComparer.Instance);
		var stack = new Stack<(IshikawaNode Node, int Depth)>();
		stack.Push((root, 0));
		while (stack.TryPop(out var item))
		{
			var (node, depth) = item;
			if (node is null)
			{
				throw new ArgumentException("A node of the tree is null.", nameof(document));
			}

			if (!seen.Add(node))
			{
				throw new ArgumentException($"The node {node.Text} is in the tree twice.", nameof(document));
			}

			CheckText(node.Text);
			output.Append(' ', Indent * Math.Max(depth, 1)).Append(node.Text).Append('\n');
			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((node.Children[i], depth + 1));
			}
		}

		CheckPrepared(output.ToString(start, output.Length - start));
	}

	private static void CheckText(string? text)
	{
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException("A node's text is null or empty.", nameof(text));
		}

		if (PreambleParser.IsSpace(text[0]) || PreambleParser.IsSpace(text[^1]) || text.AsSpan().IndexOfAny('\n', '\r') >= 0)
		{
			throw new ArgumentException($"The text {text} has space at its start or its end, or a line break.", nameof(text));
		}

		if (IshikawaLexer.CommentLength(text) > 0 || IshikawaLexer.KeywordLength(text) > 0)
		{
			throw new ArgumentException($"The text {text} starts with %% or the word ishikawa, which do not lex as text.", nameof(text));
		}
	}

	/// <summary>
	/// Refuses text that mermaid.js changes before the lexer reads it, as <see cref="FlowchartText.Prepare"/> does, in a
	/// way the parser does not turn back.
	/// </summary>
	private static void CheckPrepared(string text)
	{
		var prepared = new PooledList<char>(text.Length + 16);
		var restored = new PooledList<char>(text.Length + 16);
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
