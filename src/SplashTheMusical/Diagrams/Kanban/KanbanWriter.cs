using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// Writes a <see cref="KanbanDocument"/> as <c>kanban.jison</c> reads it: <c>kanban</c>, then one line per node with
/// as many spaces before it as its <see cref="KanbanNode.Indent"/>, and its <c>::icon()</c> and <c>:::</c> lines after
/// it with the same indentation. A node's text is written as it is between its delimiters when the lexer reads it back
/// as one <c>NODE_DESCR</c>, and in double quotes otherwise. A <c>@{ }</c> block is one line of the keys that are set,
/// each value a YAML double-quoted string. The annotations of a node stand above it, with its indentation.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: an id that is not one <c>NODE_ID</c>, empty text, text that
/// needs quotes and holds a <c>"</c> or starts with <c>`</c>, a shape without text, an empty value in a <c>@{ }</c>
/// block, an empty icon or one with <c>)</c>, empty classes or classes with a line end, a node after one whose
/// indentation is below the first node's, and text that mermaid.js changes before the lexer reads it.
/// </remarks>
internal static class KanbanWriter
{
	public static void Write(KanbanDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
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
	private static bool Write(KanbanDocument document, StringBuilder body, bool annotations)
	{
		var annotated = false;
		body.Append("kanban\n");
		var nodes = document.Nodes;
		for (var i = 0; i < nodes.Count; i++)
		{
			var node = nodes[i];
			if (i > 1 && nodes[i - 1].Indent < nodes[0].Indent)
			{
				throw new ArgumentException($"The node {node.Id ?? node.Description} follows a node indented less than the first, which mermaid.js refuses.", nameof(document));
			}

			annotated |= node.Annotations.Count > 0;
			if (annotations)
			{
				AnnotationWriter.WriteAbove(body, node.Annotations, KanbanParser.Words, new string(' ', node.Indent));
			}

			body.Append(' ', node.Indent);
			WriteNode(node, body);
			body.Append('\n');
			if (node.Icon is { } icon)
			{
				if (icon.Length == 0 || icon.Contains(')', StringComparison.Ordinal))
				{
					throw new ArgumentException($"The icon {icon} cannot be written so that it reads back as itself.", nameof(document));
				}

				body.Append(' ', node.Indent).Append("::icon(").Append(icon).Append(")\n");
			}

			if (node.CssClasses is { } classes)
			{
				if (classes.Length == 0 || HasLineTerminator(classes))
				{
					throw new ArgumentException($"The classes {classes} cannot be written so that they read back as themselves.", nameof(document));
				}

				body.Append(' ', node.Indent).Append(":::").Append(classes).Append('\n');
			}
		}

		return annotated;
	}

	private static void WriteNode(KanbanNode node, StringBuilder output)
	{
		if (node.Id is { } id)
		{
			if (!IsId(id))
			{
				throw new ArgumentException($"The id {id} cannot be written so that it reads back as itself.", nameof(node));
			}

			output.Append(id);
		}

		if (node.Description is { } description)
		{
			var (start, end) = Delimiters(node.Shape);
			output.Append(start).Append(Text(description, start, end)).Append(end);
		}
		else if (node.Shape != KanbanNodeShape.Default)
		{
			throw new ArgumentException($"The node {node.Id} has a shape and no text, which mermaid.js cannot read.", nameof(node));
		}

		if (node.Metadata is { } metadata)
		{
			output.Append("@{");
			var first = true;
			foreach (var (key, value) in new[] { ("label", metadata.Label), ("icon", metadata.Icon), ("assigned", metadata.Assigned), ("ticket", metadata.Ticket), ("priority", metadata.Priority) })
			{
				if (value is null)
				{
					continue;
				}

				if (value.Length == 0)
				{
					throw new ArgumentException($"The {key} of the node {node.Id ?? node.Description} is empty, which mermaid.js reads as none.", nameof(node));
				}

				output.Append(first ? " " : ", ").Append(key).Append(": ");
				FlowchartWriter.AppendYamlString(output, value);
				first = false;
			}

			output.Append(" }");
		}
	}

	/// <summary>The delimiters <c>getType</c> reads as the shape. A start of <c>(-</c> gives the default shape.</summary>
	private static (string Start, string End) Delimiters(KanbanNodeShape shape) => shape switch
	{
		KanbanNodeShape.RoundedRect => ("(", ")"),
		KanbanNodeShape.Rect => ("[", "]"),
		KanbanNodeShape.Circle => ("((", "))"),
		KanbanNodeShape.Cloud => (")", "("),
		KanbanNodeShape.Bang => ("))", "(("),
		KanbanNodeShape.Hexagon => ("{{", "}}"),
		_ => ("(-", ")"),
	};

	/// <summary>
	/// A node's text as the <c>NODE</c> condition reads it back: as it is when it holds no delimiter character and does
	/// not start with <c>"</c>, with <c>-</c> after <c>(</c>, which would read as <c>(-</c>, or is <c>-</c> before
	/// <c>)</c>, which would read as the end <c>-)</c>. Otherwise in quotes, which hold anything but <c>"</c> and
	/// cannot start with <c>`</c>, which would start a markdown string.
	/// </summary>
	private static string Text(string text, string start, string end)
	{
		if (text.Length == 0)
		{
			throw new ArgumentException("A node's text cannot be empty.", nameof(text));
		}

		if (text.AsSpan().IndexOfAny(")](}") < 0
			&& text[0] != '"'
			&& !(start == "(" && text[0] == '-')
			&& !(text == "-" && end[0] == ')'))
		{
			return text;
		}

		if (text.Contains('"', StringComparison.Ordinal) || text[0] == '`')
		{
			throw new ArgumentException($"The text {text} cannot be written so that it reads back as itself.", nameof(text));
		}

		return "\"" + text + "\"";
	}

	/// <summary>
	/// Whether the initial condition reads <paramref name="id"/> back as one <c>NODE_ID</c>: it holds none of
	/// <c>([\n){}@</c>, and does not start with space, a comment, <c>:::</c> or the word <c>kanban</c>.
	/// </summary>
	private static bool IsId(string id) =>
		id.Length > 0
		&& id.AsSpan().IndexOfAny("([\n){}@") < 0
		&& !PreambleParser.IsSpace(id[0])
		&& !id.StartsWith("%%", StringComparison.Ordinal)
		&& !id.StartsWith(":::", StringComparison.Ordinal)
		&& !(id.StartsWith("kanban", StringComparison.OrdinalIgnoreCase) && (id.Length == 6 || !FlowchartText.IsWordChar(id[6])));

	private static bool HasLineTerminator(string text)
	{
		foreach (var c in text)
		{
			if (KanbanLexer.IsLineTerminator(c))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Fails when mermaid.js's preparation of the text, <see cref="FlowchartText.Prepare"/>, changes it.</summary>
	private static void CheckPrepared(string text)
	{
		var prepared = new PooledChars(text.Length + 16);
		var restored = new PooledChars(text.Length + 16);
		try
		{
			FlowchartText.Prepare(text, ref prepared, foldSpaceAfterBraces: false);
			FlowchartText.Restore(prepared.AsSpan(), ref restored);
			var same = restored.AsSpan();
			if (same.Length != text.Length + 1 || !same[..text.Length].SequenceEqual(text) || same[^1] != '\n')
			{
				throw new ArgumentException($"The text {text} has a value that mermaid.js changes before it parses it.", nameof(text));
			}
		}
		finally
		{
			prepared.Dispose();
			restored.Dispose();
		}
	}
}
