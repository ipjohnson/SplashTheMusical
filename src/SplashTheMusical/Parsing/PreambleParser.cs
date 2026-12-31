using System.Runtime.CompilerServices;
using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads the parts of a diagram that come before its body, the way mermaid.js's <c>preprocessDiagram</c> in
/// <c>packages/mermaid/src/preprocess.ts</c> does: the front matter (<c>matchFrontMatter</c> in
/// <c>diagram-api/regexes.ts</c> and <c>extractFrontMatter</c> in <c>diagram-api/frontmatter.ts</c>), and the
/// <c>%%{ }%%</c> directives, which mermaid.js reads anywhere in the text after the front matter.
/// </summary>
internal static class PreambleParser
{
	private const string Fence = "---";

	/// <summary>
	/// Reads the front matter and every directive of <paramref name="source"/> into <paramref name="document"/>. Returns
	/// <c>false</c> when the front matter is not valid YAML, which mermaid.js refuses, with the error in
	/// <paramref name="diagnostics"/>. <paramref name="bodyStart"/> is the offset of the first character after the front
	/// matter and the blank lines, comments and directives that follow it. <paramref name="checkpoint"/> is checked at
	/// the start, in the front matter and before each directive.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The front matter or a directive nests deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static bool TryParse(
		ReadOnlySpan<char> source,
		MermaidDocument document,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits limits,
		out int bodyStart,
		Checkpoint checkpoint = default)
	{
		bodyStart = 0;
		checkpoint.Check();
		var cursor = new SourceCursor(source);
		if (MatchFrontMatter(source, out var indentLength, out var yamlStart, out var yamlEnd, out var length))
		{
			cursor.Advance(yamlStart);
			if (!ReadFrontMatter(source[yamlStart..yamlEnd], source[..indentLength], document, diagnostics, limits, cursor.Line, checkpoint))
			{
				return false;
			}

			cursor.Advance(length - yamlStart);
		}

		bodyStart = SkipToBody(ref cursor, document, diagnostics, limits, checkpoint);
		ReadDirectives(ref cursor, document, diagnostics, limits, checkpoint);
		return true;
	}

	/// <summary>The length of the front matter at the start of <paramref name="source"/>, with its fences, or 0.</summary>
	internal static int FrontMatterLength(ReadOnlySpan<char> source) => MatchFrontMatter(source, out _, out _, out _, out var length) ? length : 0;

	/// <summary>
	/// mermaid.js's <c>matchFrontMatter</c>. The opening <c>---</c> may follow spaces on the first line, and that indent
	/// is taken off every line of the body. A closing fence is the indent and <c>---</c> after a line break, followed by
	/// space that holds a line break. The opening line break is the last one before the last closing fence, and the
	/// first closing fence after it ends the front matter.
	/// </summary>
	private static bool MatchFrontMatter(
		ReadOnlySpan<char> text,
		out int indentLength,
		out int bodyStart,
		out int bodyEnd,
		out int length)
	{
		bodyStart = bodyEnd = length = 0;
		indentLength = 0;
		while (indentLength < text.Length && IsSpace(text[indentLength]) && !IsLineBreak(text[indentLength]))
		{
			indentLength++;
		}

		if (!text[indentLength..].StartsWith(Fence))
		{
			return false;
		}

		var firstOpening = -1;
		var openingRunEnd = indentLength + Fence.Length;
		for (; openingRunEnd < text.Length && IsSpace(text[openingRunEnd]); openingRunEnd++)
		{
			if (firstOpening < 0 && IsLineBreak(text[openingRunEnd]))
			{
				firstOpening = openingRunEnd;
			}
		}

		if (firstOpening < 0)
		{
			return false;
		}

		var indent = text[..indentLength];
		var lastClosing = -1;
		for (var i = NextLineBreak(text, firstOpening + 1); i >= 0; i = NextLineBreak(text, i + 1))
		{
			if (ClosingEnd(text, i, indent) >= 0)
			{
				lastClosing = i;
			}
		}

		if (lastClosing < 0)
		{
			return false;
		}

		var opening = firstOpening;
		for (var i = firstOpening; i < openingRunEnd && i < lastClosing; i++)
		{
			if (IsLineBreak(text[i]))
			{
				opening = i;
			}
		}

		bodyStart = opening + 1;
		for (var i = NextLineBreak(text, bodyStart); i >= 0 && i <= lastClosing; i = NextLineBreak(text, i + 1))
		{
			var end = ClosingEnd(text, i, indent);
			if (end >= 0)
			{
				bodyEnd = i;
				length = end + 1;
				return true;
			}
		}

		return false;
	}

	/// <summary>The offset of the first line break at or after <paramref name="from"/>, or -1.</summary>
	private static int NextLineBreak(ReadOnlySpan<char> text, int from)
	{
		var found = from < text.Length ? text[from..].IndexOfAny('\r', '\n') : -1;
		return found < 0 ? -1 : from + found;
	}

	/// <summary>The offset of the last line break in the space after a closing fence that starts after the line break at <paramref name="at"/>, or -1.</summary>
	private static int ClosingEnd(ReadOnlySpan<char> text, int at, ReadOnlySpan<char> indent)
	{
		if (!IsLineBreak(text[at])
			|| !text[(at + 1)..].StartsWith(indent)
			|| !text[(at + 1 + indent.Length)..].StartsWith(Fence))
		{
			return -1;
		}

		var last = -1;
		for (var i = at + 1 + indent.Length + Fence.Length; i < text.Length && IsSpace(text[i]); i++)
		{
			if (IsLineBreak(text[i]))
			{
				last = i;
			}
		}

		return last;
	}

	private static bool ReadFrontMatter(
		ReadOnlySpan<char> yaml,
		ReadOnlySpan<char> indent,
		MermaidDocument document,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits limits,
		int firstLine,
		Checkpoint checkpoint)
	{
		var value = indent.IsEmpty
			? YamlReader.Read(yaml, diagnostics, limits, firstLine, checkpoint: checkpoint)
			: YamlReader.Read(Unindent(yaml, indent), diagnostics, limits, firstLine, checkpoint: checkpoint);
		if (value is null)
		{
			return false;
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			return true;
		}

		document.DisplayMode = StringIfTruthy(value["displayMode"]);
		document.Title = StringIfTruthy(value["title"]);
		if (value["animation"] is { Kind: not MermaidValueKind.Null } animation)
		{
			document.FrontMatterAnimation = animation;
		}

		var config = value["config"];
		if (config is not null && IsTruthy(config))
		{
			if (config.Kind == MermaidValueKind.Mapping)
			{
				document.FrontMatterConfig = config;
			}
			else
			{
				var place = ConfigPlace(yaml, indent, limits, firstLine, checkpoint);
				diagnostics.Add(new MermaidDiagnostic(
					DiagnosticSeverity.Warning,
					$"The front matter config is ignored because it is a {config.Kind}, not a mapping.",
					place.Line,
					place.Column)
				{ Length = place.Length });
			}
		}

		return true;
	}

	/// <summary>
	/// The place of the front matter's <c>config</c> value, from a second read with places, because only a config that
	/// is refused needs it. The start of the front matter when it has no place.
	/// </summary>
	private static YamlSpan ConfigPlace(
		ReadOnlySpan<char> yaml,
		ReadOnlySpan<char> indent,
		ResourceLimits limits,
		int firstLine,
		Checkpoint checkpoint)
	{
		var spans = new YamlSpans(indent.Length);
		var root = indent.IsEmpty
			? YamlReader.Read(yaml, [], limits, firstLine, checkpoint: checkpoint, spans: spans)
			: YamlReader.Read(Unindent(yaml, indent), [], limits, firstLine, checkpoint: checkpoint, spans: spans);
		var index = root is { Kind: MermaidValueKind.Mapping } ? root.IndexOfKey("config") : -1;
		var place = index < 0 ? default : spans.Value(root!, index);
		return place.Line > 0 ? place : new YamlSpan(firstLine, 1, 0);
	}

	/// <summary>
	/// The <c>animation</c> value of the front matter of <paramref name="source"/>, read again with the place of each of
	/// its nodes, or <c>null</c> when the front matter has none. <see cref="TryParse"/> reads the front matter without
	/// places, so only a document with an animation pays for them.
	/// </summary>
	internal static (MermaidValue Value, YamlSpan Span, YamlSpans Spans)? ReadAnimation(
		ReadOnlySpan<char> source,
		ResourceLimits limits,
		Checkpoint checkpoint = default)
	{
		if (ReadWithSpans(source, limits, checkpoint) is not { } front)
		{
			return null;
		}

		var index = front.Root.IndexOfKey("animation");
		return index < 0 ? null : (front.Root.EntryAt(index).Value, front.Spans.Value(front.Root, index), front.Spans);
	}

	/// <summary>
	/// <paramref name="source"/> with the <c>animation</c> entry of its front matter replaced by <c>animation:</c> and
	/// <paramref name="block"/>. The entry's lines are replaced and every other line is kept, the blank and comment lines
	/// after the entry too. When an entry of the front matter does not start a line of its own, the front matter is
	/// written again from its values. A source without the entry is returned as it is.
	/// </summary>
	internal static string ReplaceAnimation(ReadOnlySpan<char> source, MermaidValue block, ResourceLimits limits, Checkpoint checkpoint = default)
	{
		if (ReadWithSpans(source, limits, checkpoint) is not { } front)
		{
			return source.ToString();
		}

		var root = front.Root;
		var spans = front.Spans;
		var indentLength = front.IndentLength;
		var yamlStart = front.YamlStart;
		var yamlEnd = front.YamlEnd;
		var index = root.IndexOfKey("animation");
		if (index < 0)
		{
			return source.ToString();
		}

		var indent = source[..indentLength].ToString();
		var entry = new StringBuilder();
		PreambleWriter.WriteAnimation(entry, block);
		var key = spans.Key(root, index);
		var last = index + 1 == root.Entries.Count;
		var next = last ? default : spans.Key(root, index + 1);
		if (key.Column == indentLength + 1 && (last || (next.Line > key.Line && next.Column == indentLength + 1)))
		{
			var start = LineStart(source, key.Line);
			var end = last ? yamlEnd + 1 : LineStart(source, next.Line);
			end = KeepTrailingLines(source, start, end);
			return string.Concat(source[..start], Indented(entry, indent), source[end..]);
		}

		var yaml = new StringBuilder();
		for (var i = 0; i < root.Entries.Count; i++)
		{
			var pair = root.EntryAt(i);
			var name = pair.Key;
			var value = pair.Value;
			if (i == index)
			{
				yaml.Append(entry);
			}
			else
			{
				PreambleWriter.WriteEntry(yaml, name, value);
			}
		}

		return string.Concat(source[..yamlStart], Indented(yaml, indent), source[(yamlEnd + 1)..]);
	}

	/// <summary>The front matter's root mapping read with the place of each node, and where its YAML is, or <c>null</c>.</summary>
	private static FrontMatterSpans? ReadWithSpans(ReadOnlySpan<char> source, ResourceLimits limits, Checkpoint checkpoint)
	{
		if (!MatchFrontMatter(source, out var indentLength, out var yamlStart, out var yamlEnd, out _))
		{
			return null;
		}

		var cursor = new SourceCursor(source);
		cursor.Advance(yamlStart);
		var spans = new YamlSpans(indentLength);
		var yaml = source[yamlStart..yamlEnd];
		var root = indentLength == 0
			? YamlReader.Read(yaml, [], limits, cursor.Line, checkpoint: checkpoint, spans: spans)
			: YamlReader.Read(Unindent(yaml, source[..indentLength]), [], limits, cursor.Line, checkpoint: checkpoint, spans: spans);
		return root is { Kind: MermaidValueKind.Mapping } ? new FrontMatterSpans(root, spans, indentLength, yamlStart, yamlEnd) : null;
	}

	/// <summary>The offset of 1-based line <paramref name="line"/>, with line breaks counted as <see cref="SourceCursor"/> counts them.</summary>
	private static int LineStart(ReadOnlySpan<char> source, int line)
	{
		var offset = 0;
		for (var current = 1; current < line && offset < source.Length; offset++)
		{
			if (source[offset] == '\n' || (source[offset] == '\r' && (offset + 1 >= source.Length || source[offset + 1] != '\n')))
			{
				current++;
			}
		}

		return offset;
	}

	/// <summary>
	/// The end of the lines from <paramref name="start"/> to <paramref name="end"/> without the blank and comment lines
	/// they end with.
	/// </summary>
	private static int KeepTrailingLines(ReadOnlySpan<char> source, int start, int end)
	{
		var kept = end;
		var lineStart = start;
		while (lineStart < end)
		{
			var lineEnd = lineStart;
			while (lineEnd < end && source[lineEnd] != '\n')
			{
				lineEnd++;
			}

			var text = source[lineStart..lineEnd].Trim(" \t\r");
			if (!text.IsEmpty && text[0] != '#')
			{
				kept = Math.Min(end, lineEnd + 1);
			}

			lineStart = lineEnd + 1;
		}

		return kept;
	}

	/// <summary>Each line of <paramref name="text"/> with <paramref name="indent"/> before it.</summary>
	private static string Indented(StringBuilder text, string indent)
	{
		if (indent.Length == 0)
		{
			return text.ToString();
		}

		var lines = text.ToString().Split('\n');
		for (var i = 0; i < lines.Length; i++)
		{
			if (i != lines.Length - 1 || lines[i].Length != 0)
			{
				lines[i] = indent + lines[i];
			}
		}

		return string.Join('\n', lines);
	}

	private sealed class FrontMatterSpans(MermaidValue root, YamlSpans spans, int indentLength, int yamlStart, int yamlEnd)
	{
		public MermaidValue Root { get; } = root;

		public YamlSpans Spans { get; } = spans;

		public int IndentLength { get; } = indentLength;

		public int YamlStart { get; } = yamlStart;

		public int YamlEnd { get; } = yamlEnd;
	}

	/// <summary>The body with <paramref name="indent"/> taken off each line that starts with it, as mermaid.js does.</summary>
	private static string Unindent(ReadOnlySpan<char> yaml, ReadOnlySpan<char> indent)
	{
		var builder = new StringBuilder(yaml.Length);
		while (true)
		{
			var lineEnd = yaml.IndexOf('\n');
			var line = lineEnd < 0 ? yaml : yaml[..(lineEnd + 1)];
			builder.Append(line.StartsWith(indent) ? line[indent.Length..] : line);
			if (lineEnd < 0)
			{
				return builder.ToString();
			}

			yaml = yaml[(lineEnd + 1)..];
		}
	}

	/// <summary>Skips the space, <c>%%</c> comments and directives before the body, reading the directives.</summary>
	private static int SkipToBody(
		ref SourceCursor cursor,
		MermaidDocument document,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits limits,
		Checkpoint checkpoint)
	{
		while (true)
		{
			var remaining = cursor.Remaining;
			var space = 0;
			while (space < remaining.Length && IsSpace(remaining[space]))
			{
				space++;
			}

			cursor.Advance(space);
			if (cursor.Current != '%' || cursor.Peek(1) != '%')
			{
				return cursor.Position;
			}

			checkpoint.Check(cursor.Line, cursor.Column);
			if (cursor.Peek(2) == '{')
			{
				var start = cursor.Position;
				if (!DirectiveReader.TryRead(ref cursor, diagnostics, limits, out var directive))
				{
					return start;
				}

				document.Directives.Add(directive!);
				continue;
			}

			var lineEnd = cursor.Remaining.IndexOfAny('\r', '\n');
			cursor.Advance(lineEnd < 0 ? cursor.Remaining.Length : lineEnd);
		}
	}

	/// <summary>Reads the directives in the rest of the text, as mermaid.js's directive pattern finds them anywhere.</summary>
	private static void ReadDirectives(
		ref SourceCursor cursor,
		MermaidDocument document,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits limits,
		Checkpoint checkpoint)
	{
		while (true)
		{
			var next = cursor.Remaining.IndexOf("%%{");
			if (next < 0)
			{
				return;
			}

			cursor.Advance(next);
			checkpoint.Check(cursor.Line, cursor.Column);
			if (DirectiveReader.TryRead(ref cursor, diagnostics, limits, out var directive))
			{
				document.Directives.Add(directive!);
			}
			else
			{
				cursor.Advance(1);
			}
		}
	}

	/// <summary>The value's JavaScript string form when the value is truthy, as <c>extractFrontMatter</c> reads title and displayMode.</summary>
	private static string? StringIfTruthy(MermaidValue? value) =>
		value is not null && IsTruthy(value) ? ToJsString(value) : null;

	internal static bool IsTruthy(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.Null => false,
		MermaidValueKind.Boolean => value.Boolean,
		MermaidValueKind.Number => value.Number != 0 && !double.IsNaN(value.Number),
		MermaidValueKind.String => value.String.Length > 0,
		_ => true,
	};

	/// <summary>JavaScript's <c>String(value)</c>. An array joins its items with commas, and an object is <c>[object Object]</c>.</summary>
	internal static string ToJsString(MermaidValue value)
	{
		switch (value.Kind)
		{
			case MermaidValueKind.Null:
				return "null";
			case MermaidValueKind.Boolean:
				return value.Boolean ? "true" : "false";
			case MermaidValueKind.Number:
				return JsNumber.ToString(value.Number);
			case MermaidValueKind.String:
				return value.String;
			case MermaidValueKind.Sequence:
				var builder = new StringBuilder();
				for (var i = 0; i < value.Items.Count; i++)
				{
					if (i > 0)
					{
						builder.Append(',');
					}

					var item = value.Items[i];
					if (item.Kind != MermaidValueKind.Null)
					{
						builder.Append(ToJsString(item));
					}
				}

				return builder.ToString();
			default:
				return "[object Object]";
		}
	}

	/// <summary>JavaScript's <c>\s</c>.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static bool IsSpace(char c) =>
		c < '\u0080'
			? c == ' ' || (uint)(c - '\t') <= '\r' - '\t'
			: c == (char)0xFEFF || (char.IsWhiteSpace(c) && c != (char)0x85);

	private static bool IsLineBreak(char c) => c is '\n' or '\r';
}
