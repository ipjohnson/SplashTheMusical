using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// Writes a <see cref="TreeViewDocument"/> as <c>treeView.langium</c> reads it: the keyword, then the title and the
/// accessibility statements, then one row per node, indented four spaces per level below the top. A row is the name,
/// with <c>/</c> after a directory's, then <c>:::class</c>, <c>icon(…)</c> and <c>## description</c>. A name is written
/// bare where <c>BARE_NAME</c> reads it back as itself before the row's annotations, and otherwise in double quotes, or in single quotes when it has a
/// double quote. When a name holds a box-drawing character, which would make <c>boxDrawingPreprocessor.ts</c> read the
/// rows as box-drawn, the rows below the top are written after <c>├── </c>, with each name quoted. The annotations of a
/// row stand above it, with its indentation.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: a file whose name ends with <c>/</c>, a name with both quotes
/// that is not a bare name, a class that is not <c>[A-Za-z_][\w-]*</c>, an empty icon or one that is not an Iconify
/// reference, a description that is empty, has a line break or space at its ends, a title or an accessibility text that
/// the value converter changes, text with the placeholders of <c>encodeEntities</c>, text that mermaid.js rewrites
/// before the lexer reads it, and box-drawn rows that the preprocessor does not read back as the indented ones.
/// </remarks>
internal static class TreeViewWriter
{
	private const string Indent = "    ";

	public static void Write(TreeViewDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var header = new StringBuilder("treeView-beta\n");
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, TreeViewTokenKind.Title);
			header.Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, TreeViewTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			CheckLine(
				accDescr.AsSpan().IndexOfAny('\r', '\n') < 0 ? "accDescr: " + accDescr : "accDescr {\n" + accDescr + "\n}",
				accDescr,
				TreeViewTokenKind.AccDescr);
		}

		PreambleWriter.WriteAccessibility(header, document, "");
		var written = Indented(header, document, preferQuotes: false);
		var boxed = !ReadsAsIndented(written, null);
		if (boxed)
		{
			var box = Boxed(header, document);
			if (!ReadsAsIndented(box, Indented(header, document, preferQuotes: true)))
			{
				throw new ArgumentException($"The text {written} cannot be written so that the box-drawing step reads it back as itself.", nameof(document));
			}

			written = box;
		}

		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		if (Annotated(document.Nodes))
		{
			// mermaid.js takes the lines of the annotations out first, so the text without them is the one to check.
			written = boxed ? Boxed(header, document, annotations: true) : Indented(header, document, preferQuotes: false, annotations: true);
		}

		output.Append(written);
	}

	private static bool Annotated(List<TreeViewNode> nodes) => nodes.Exists(static node => node.Annotations.Count > 0 || Annotated(node.Children));

	/// <summary>
	/// Whether <paramref name="token"/>, a name with the <c>/</c> of a directory, is one <c>BARE_NAME</c> that reads back
	/// as itself before <paramref name="annotations"/>. A name that ends with space and <c>:::</c> is not one before
	/// <c> icon(</c>, which <c>CLASS_ANNOTATION</c> would read as the class <c>icon</c>.
	/// </summary>
	internal static bool IsBare(string token, string annotations = "") =>
		token.Length > 0
		&& TreeViewLexer.BareName(token + annotations) == token.Length
		&& token[^1] is not (' ' or '\t')
		&& !token.StartsWith("treeView-beta", StringComparison.Ordinal)
		&& !token.StartsWith("%%", StringComparison.Ordinal)
		&& CommonTerminals.Title(token) == 0
		&& CommonTerminals.AccTitle(token) == 0
		&& CommonTerminals.AccDescr(token) == 0;

	private static string Boxed(StringBuilder header, TreeViewDocument document, bool annotations = false)
	{
		var output = new StringBuilder().Append(header);
		foreach (var node in document.Nodes)
		{
			WriteBoxed(output, node, 0, annotations);
		}

		return output.ToString();
	}

	private static string Indented(StringBuilder header, TreeViewDocument document, bool preferQuotes, bool annotations = false)
	{
		var output = new StringBuilder().Append(header);
		foreach (var node in document.Nodes)
		{
			WriteIndented(output, node, 0, preferQuotes, annotations);
		}

		return output.ToString();
	}

	private static void WriteIndented(StringBuilder output, TreeViewNode node, int depth, bool preferQuotes, bool annotations)
	{
		ArgumentNullException.ThrowIfNull(node);
		if (annotations)
		{
			WriteAnnotations(output, node, depth);
		}

		for (var level = 0; level < depth; level++)
		{
			output.Append(Indent);
		}

		WriteRow(output, node, preferQuotes);
		foreach (var child in node.Children)
		{
			WriteIndented(output, child, depth + 1, preferQuotes, annotations);
		}
	}

	private static void WriteAnnotations(StringBuilder output, TreeViewNode node, int depth) =>
		AnnotationWriter.WriteAbove(output, node.Annotations, TreeViewParser.Words, new string(' ', depth * Indent.Length));

	private static void WriteBoxed(StringBuilder output, TreeViewNode node, int depth, bool annotations)
	{
		if (annotations)
		{
			WriteAnnotations(output, node, Math.Max(depth - 1, 0));
		}

		if (depth > 0)
		{
			for (var level = 1; level < depth; level++)
			{
				output.Append(Indent);
			}

			output.Append("├── ");
		}

		WriteRow(output, node, preferQuotes: true);
		foreach (var child in node.Children)
		{
			WriteBoxed(output, child, depth + 1, annotations);
		}
	}

	private static void WriteRow(StringBuilder output, TreeViewNode node, bool preferQuotes)
	{
		ArgumentNullException.ThrowIfNull(node.Name);
		var name = node.Name;
		if (node.NodeType == TreeViewNodeType.File && name.EndsWith('/'))
		{
			throw new ArgumentException($"The tree view file {name} ends with /, which makes it a directory.", nameof(node));
		}

		var token = node.NodeType == TreeViewNodeType.Directory ? name + "/" : name;
		var annotations = Annotations(node);
		if (!preferQuotes && IsBare(token, annotations))
		{
			output.Append(token);
		}
		else if (!token.Contains('"', StringComparison.Ordinal))
		{
			output.Append('"').Append(token).Append('"');
		}
		else if (!token.Contains('\'', StringComparison.Ordinal))
		{
			output.Append('\'').Append(token).Append('\'');
		}
		else if (IsBare(token, annotations))
		{
			output.Append(token);
		}
		else
		{
			throw new ArgumentException($"The tree view name {name} has both quotes and is not a bare name before {annotations}, so no form holds it.", nameof(node));
		}

		output.Append(annotations).Append('\n');
	}

	/// <summary>The <c>:::class</c>, <c>icon(…)</c> and <c>## description</c> of <paramref name="node"/>'s row, each after a space.</summary>
	private static string Annotations(TreeViewNode node)
	{
		var name = node.Name;
		var annotations = new StringBuilder();
		if (node.CssClass is { } cssClass)
		{
			if (cssClass.Length == 0 || TreeViewLexer.ClassAnnotation(":::" + cssClass) != cssClass.Length + 3)
			{
				throw new ArgumentException($"The class {cssClass} of tree view node {name} is not [A-Za-z_][\\w-]*.", nameof(node));
			}

			annotations.Append(" :::").Append(cssClass);
		}

		if (node.Icon is { } icon)
		{
			if (icon.Length == 0 || TreeViewLexer.IconAnnotation("icon(" + icon + ")") != icon.Length + 6)
			{
				throw new ArgumentException($"The icon {icon} of tree view node {name} is not an Iconify reference that icon(…) holds.", nameof(node));
			}

			annotations.Append(" icon(").Append(icon).Append(')');
		}

		if (node.Description is { } description)
		{
			if (description.Length == 0 || description.AsSpan().IndexOfAny('\r', '\n') >= 0
				|| PreambleParser.IsSpace(description[0]) || PreambleParser.IsSpace(description[^1]))
			{
				throw new ArgumentException($"The description {description} of tree view node {name} does not read back as itself.", nameof(description));
			}

			annotations.Append(" ## ").Append(description);
		}

		return annotations.ToString();
	}

	/// <summary>
	/// Whether the box-drawing step leaves <paramref name="text"/> as it is, when <paramref name="indented"/> is
	/// <c>null</c>, or turns it into <paramref name="indented"/>, each as mermaid.js prepares it.
	/// </summary>
	private static bool ReadsAsIndented(string text, string? indented)
	{
		var prepared = new PooledChars(text.Length + 1);
		var expected = new PooledChars(text.Length + 1);
		var converted = new PooledChars(text.Length + 1);
		var lines = new PooledInts(16);
		try
		{
			FlowchartText.Prepare(text, ref prepared, foldSpaceAfterBraces: false);
			if (!TreeViewBoxDrawing.Convert(prepared.AsSpan(), ref converted, ref lines, out var error))
			{
				return indented is null;
			}

			if (indented is null || error is not null)
			{
				return false;
			}

			FlowchartText.Prepare(indented, ref expected, foldSpaceAfterBraces: false);
			return converted.AsSpan().SequenceEqual(expected.AsSpan());
		}
		finally
		{
			prepared.Dispose();
			expected.Dispose();
			converted.Dispose();
			lines.Dispose();
		}
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, TreeViewTokenKind kind)
	{
		var read = new PooledChars(statement.Length);
		try
		{
			var length = kind switch
			{
				TreeViewTokenKind.Title => CommonTerminals.Title(statement),
				TreeViewTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case TreeViewTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case TreeViewTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a tree view's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}

	/// <summary>Whether mermaid.js's rewrites of <paramref name="text"/> give it back.</summary>
	private static bool Survives(string text)
	{
		var prepared = new PooledChars(text.Length + 1);
		var restored = new PooledChars(text.Length + 1);
		try
		{
			FlowchartText.Prepare(text, ref prepared, foldSpaceAfterBraces: false);
			FlowchartText.Restore(prepared.AsSpan(), ref restored);
			return restored.AsSpan().SequenceEqual(text + "\n");
		}
		finally
		{
			prepared.Dispose();
			restored.Dispose();
		}
	}
}
