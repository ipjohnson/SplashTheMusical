using System.Buffers;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads the HTML a person or an agent writes by hand into a tree of <see cref="HtmlNode"/>s, in one pass, with the place
/// of each element, attribute and text.
/// </summary>
/// <remarks>
/// <para>
/// It reads void elements, quoted, unquoted and valueless attributes, the end tags HTML lets an author leave out, such as
/// those of <c>p</c>, <c>li</c>, <c>td</c>, <c>th</c>, <c>tr</c> and <c>option</c>, the raw text of <c>script</c> and
/// <c>style</c>, the text of <c>textarea</c> and <c>title</c>, comments, the doctype and character references.
/// </para>
/// <para>
/// It is not HTML5's tree construction. It adds no <c>html</c>, <c>head</c>, <c>body</c> or <c>tbody</c>, moves no
/// element out of a table, and closes an element written as <c>&lt;x /&gt;</c>, so a component can be written that way.
/// Tag names match in any case, and each element keeps its name as written.
/// </para>
/// <para>
/// It recovers from every problem and reports it with its place: a missing end tag, an end tag that closes nothing, and a
/// tag, comment or quoted value cut off by the end of the source, each an error, and a repeated attribute, a warning.
/// </para>
/// </remarks>
internal ref struct HtmlReader
{
	private static readonly SearchValues<char> Space = SearchValues.Create(" \t\n\r\f");
	private static readonly SearchValues<char> TagNameStops = SearchValues.Create(" \t\n\r\f/>");
	private static readonly SearchValues<char> AttributeNameStops = SearchValues.Create(" \t\n\r\f/>=");
	private static readonly SearchValues<char> UnquotedValueStops = SearchValues.Create(" \t\n\r\f>");

	/// <summary>The longest tag name whose rules the reader knows, <c>blockquote</c> and <c>figcaption</c>.</summary>
	private const int KnownNameLimit = 10;

	private readonly List<MermaidDiagnostic> _diagnostics;
	private readonly int _maxDepth;
	private readonly int _firstLine;
	private readonly int _firstColumn;
	private readonly int _indent;
	private readonly Checkpoint _checkpoint;
	private SourceCursor _cursor;

	/// <summary>The open elements, the root first. The root holds the top-level nodes and has no name.</summary>
	private PooledList<HtmlElement> _open;

	/// <summary>The text read since the last tag, as written. A comment does not end it.</summary>
	private PooledChars _text;

	private PooledChars _decoded;
	private int _textStart;
	private int _textEnd;
	private int _textLine;
	private int _textColumn;

	private HtmlReader(ReadOnlySpan<char> source, List<MermaidDiagnostic> diagnostics, int maxDepth, int firstLine, int firstColumn, int indent, Checkpoint checkpoint)
	{
		_cursor = new SourceCursor(source);
		_diagnostics = diagnostics;
		_maxDepth = maxDepth;
		_firstLine = firstLine;
		_firstColumn = firstColumn;
		_indent = indent;
		_checkpoint = checkpoint;
		_open = new PooledList<HtmlElement>(16);
		_text = new PooledChars(0);
		_decoded = new PooledChars(0);
		_textStart = -1;
	}

	/// <summary>
	/// Reads <paramref name="source"/> and returns its top-level nodes. <paramref name="diagnostics"/> gets each problem.
	/// <paramref name="firstLine"/> and <paramref name="firstColumn"/> are the place of the source's first character, and
	/// <paramref name="indent"/> the number of columns in front of each later line, as in a YAML block scalar whose
	/// indentation was taken off. <paramref name="checkpoint"/> is checked before each tag.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The elements nest deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static List<HtmlNode> Read(
		ReadOnlySpan<char> source,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits? limits = null,
		int firstLine = 1,
		int firstColumn = 1,
		int indent = 0,
		Checkpoint checkpoint = default)
	{
		var reader = new HtmlReader(source, diagnostics, (limits ?? ResourceLimits.Default).MaxRecursionDepth, firstLine, firstColumn, indent, checkpoint);
		try
		{
			return reader.ReadAll();
		}
		finally
		{
			reader._open.Dispose();
			reader._text.Dispose();
			reader._decoded.Dispose();
		}
	}

	private List<HtmlNode> ReadAll()
	{
		var root = new HtmlElement("", _firstLine, _firstColumn, 0);
		_open.Add(root);
		while (!_cursor.IsAtEnd)
		{
			var lt = _cursor.Remaining.IndexOf('<');
			if (lt != 0)
			{
				AddText(lt < 0 ? _cursor.Remaining.Length : lt);
				continue;
			}

			ReadMarkup();
		}

		FlushText();
		for (var i = _open.Count - 1; i > 0; i--)
		{
			ReportUnclosed(_open[i]);
		}

		return root.Children;
	}

	/// <summary>Reads what starts at the <c>&lt;</c> at the cursor: a tag, a comment, the doctype, or a <c>&lt;</c> of text.</summary>
	private void ReadMarkup()
	{
		var next = _cursor.Peek(1);
		if (IsAsciiLetter(next))
		{
			ReadStartTag();
		}
		else if (next == '/' && IsAsciiLetter(_cursor.Peek(2)))
		{
			ReadEndTag();
		}
		else if (next == '!' && _cursor.Remaining.StartsWith("<!--"))
		{
			ReadComment();
		}
		else if (next is '!' or '?' or '/')
		{
			SkipToClosingBracket();
		}
		else
		{
			AddText(1);
		}
	}

	private void ReadStartTag()
	{
		var (line, column) = Here();
		_checkpoint.Check(line, column);
		var start = _cursor.Position;
		_cursor.Advance(1);
		var name = ReadName(TagNameStops);
		var element = new HtmlElement(name.ToString(), line, column, 0);
		var selfClosing = false;
		while (true)
		{
			SkipSpace();
			if (_cursor.IsAtEnd)
			{
				Report(DiagnosticSeverity.Error, $"The tag '<{element.Name}' has no closing '>'.", line, column, name.Length + 1);
				return;
			}

			var c = _cursor.Current;
			if (c == '>')
			{
				_cursor.Advance(1);
				break;
			}

			if (c == '/')
			{
				_cursor.Advance(1);
				if (_cursor.Current == '>')
				{
					_cursor.Advance(1);
					selfClosing = true;
					break;
				}

				continue;
			}

			if (!ReadAttribute(element))
			{
				return;
			}
		}

		element.Length = _cursor.Position - start;
		FlushText();
		Span<char> buffer = stackalloc char[KnownNameLimit];
		var lower = Lower(name, buffer);
		CloseImplied(lower);
		_open[_open.Count - 1].Children.Add(element);
		if (selfClosing || IsVoid(lower))
		{
			return;
		}

		if (_open.Count > _maxDepth)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), _open.Count, _maxDepth, line, column);
		}

		_open.Add(element);
		if (SkipsLeadingNewline(lower))
		{
			_cursor.SkipLineBreak();
		}

		var kind = TextKind(lower);
		if (kind != RawKind.None)
		{
			ReadRawText(element, name, kind == RawKind.Escapable);
		}
	}

	/// <summary>
	/// Reads one attribute at the cursor into <paramref name="element"/>. It returns false, with the problem reported, when
	/// the source ends inside a quoted value.
	/// </summary>
	private bool ReadAttribute(HtmlElement element)
	{
		var (line, column) = Here();
		// A name may start with '=', which HTML reads as part of it.
		_cursor.Advance(1);
		var rest = _cursor.Remaining;
		var nameEnd = rest.IndexOfAny(AttributeNameStops);
		_cursor.Advance(nameEnd < 0 ? rest.Length : nameEnd);
		var nameLength = 1 + (nameEnd < 0 ? rest.Length : nameEnd);
		var name = _cursor.Source.Slice(_cursor.Position - nameLength, nameLength).ToString();
		var (valueLine, valueColumn) = Here();
		SkipSpace();
		string value;
		var valueLength = 0;
		var hasValue = _cursor.Current == '=';
		if (hasValue)
		{
			_cursor.Advance(1);
			SkipSpace();
			var quote = _cursor.Current;
			if (quote is '"' or '\'')
			{
				var (quoteLine, quoteColumn) = Here();
				_cursor.Advance(1);
				(valueLine, valueColumn) = Here();
				valueLength = _cursor.Remaining.IndexOf(quote);
				if (valueLength < 0)
				{
					Report(DiagnosticSeverity.Error, $"The value of '{name}' has no closing quote.", quoteLine, quoteColumn, 1);
					_cursor.Advance(_cursor.Remaining.Length);
					return false;
				}

				value = EntityCodes.DecodeHtml(_cursor.Remaining[..valueLength]);
				_cursor.Advance(valueLength + 1);
			}
			else
			{
				(valueLine, valueColumn) = Here();
				valueLength = _cursor.Remaining.IndexOfAny(UnquotedValueStops);
				if (valueLength < 0)
				{
					valueLength = _cursor.Remaining.Length;
				}

				value = EntityCodes.DecodeHtml(_cursor.Remaining[..valueLength]);
				_cursor.Advance(valueLength);
			}
		}
		else
		{
			value = "";
		}

		if (element.Attribute(name) is not null)
		{
			Report(DiagnosticSeverity.Warning, $"The attribute '{name}' is repeated on '<{element.Name}>'. The first one is kept.", line, column, name.Length);
			return true;
		}

		element.Attributes.Add(new HtmlAttribute(name, value, line, column, valueLine, valueColumn) { HasValue = hasValue, ValueLength = valueLength });
		return true;
	}

	private void ReadEndTag()
	{
		var (line, column) = Here();
		_checkpoint.Check(line, column);
		var start = _cursor.Position;
		_cursor.Advance(2);
		var name = ReadName(TagNameStops);
		var close = _cursor.Remaining.IndexOf('>');
		if (close < 0)
		{
			Report(DiagnosticSeverity.Error, $"The end tag '</{name}' has no closing '>'.", line, column, _cursor.Position - start);
			_cursor.Advance(_cursor.Remaining.Length);
			return;
		}

		_cursor.Advance(close + 1);
		Span<char> buffer = stackalloc char[KnownNameLimit];
		var lower = Lower(name, buffer);
		var match = _open.Count - 1;
		while (match > 0 && !name.Equals(_open[match].Name, StringComparison.OrdinalIgnoreCase))
		{
			match--;
		}

		if (match == 0)
		{
			// HTML ignores the end tag of a void element without a word, and an author who writes XHTML writes one.
			if (!IsVoid(lower))
			{
				Report(DiagnosticSeverity.Error, $"The end tag '</{name}>' closes no open element.", line, column, _cursor.Position - start);
			}

			return;
		}

		FlushText();
		for (var i = _open.Count - 1; i > match; i--)
		{
			ReportUnclosed(_open[i]);
		}

		_open.Truncate(match);
	}

	private void ReadComment()
	{
		var (line, column) = Here();
		var rest = _cursor.Remaining;
		// HTML ends '<!-->' and '<!--->' at once.
		int end;
		if (rest.Length > 4 && rest[4] == '>')
		{
			end = 5;
		}
		else if (rest.Length > 5 && rest[4] == '-' && rest[5] == '>')
		{
			end = 6;
		}
		else
		{
			var found = rest[4..].IndexOf("-->");
			end = found < 0 ? -1 : found + 7;
		}

		if (end < 0)
		{
			Report(DiagnosticSeverity.Error, "The comment has no closing '-->'.", line, column, 4);
			end = rest.Length;
		}

		_cursor.Advance(end);
	}

	/// <summary>Skips the doctype, a processing instruction, <c>&lt;/&gt;</c> and the other markup HTML reads as a comment.</summary>
	private void SkipToClosingBracket()
	{
		var (line, column) = Here();
		var close = _cursor.Remaining.IndexOf('>');
		if (close < 0)
		{
			Report(DiagnosticSeverity.Error, $"'{_cursor.Remaining[..2]}' has no closing '>'.", line, column, 2);
			close = _cursor.Remaining.Length - 1;
		}

		_cursor.Advance(close + 1);
	}

	/// <summary>Reads the text of <paramref name="element"/> up to its end tag, which the main loop then reads.</summary>
	private void ReadRawText(HtmlElement element, ReadOnlySpan<char> name, bool decode)
	{
		var rest = _cursor.Remaining;
		var end = rest.Length;
		var from = 0;
		int lt;
		while ((lt = rest[from..].IndexOf("</")) >= 0)
		{
			var at = from + lt;
			var after = rest[(at + 2)..];
			if (after.Length >= name.Length
				&& after[..name.Length].Equals(name, StringComparison.OrdinalIgnoreCase)
				&& (after.Length == name.Length || TagNameStops.Contains(after[name.Length])))
			{
				end = at;
				break;
			}

			from = at + 2;
		}

		if (end == 0)
		{
			return;
		}

		var (line, column) = Here();
		var text = rest[..end];
		element.Children.Add(new HtmlText(decode ? EntityCodes.DecodeHtml(text) : text.ToString(), line, column, end));
		_cursor.Advance(end);
	}

	/// <summary>Adds <paramref name="length"/> characters at the cursor to the text being read.</summary>
	private void AddText(int length)
	{
		if (_textStart < 0)
		{
			(_textLine, _textColumn) = Here();
			_textStart = _cursor.Position;
		}

		_text.AddRange(_cursor.Remaining[..length]);
		_cursor.Advance(length);
		_textEnd = _cursor.Position;
	}

	/// <summary>Adds the text read since the last tag to the open element.</summary>
	private void FlushText()
	{
		if (_textStart < 0)
		{
			return;
		}

		var raw = _text.AsSpan();
		string text;
		if (raw.Contains('&'))
		{
			_decoded.Truncate(0);
			_decoded.AddRange(raw);
			text = _decoded.AsSpan()[..EntityCodes.DecodeHtml(raw, _decoded.AsSpan())].ToString();
		}
		else
		{
			text = raw.ToString();
		}

		_open[_open.Count - 1].Children.Add(new HtmlText(text, _textLine, _textColumn, _textEnd - _textStart));
		_text.Truncate(0);
		_textStart = -1;
	}

	/// <summary>Closes the open elements whose end tag the start tag <paramref name="start"/> implies, as <c>&lt;li&gt;</c> closes an open <c>li</c>.</summary>
	private void CloseImplied(scoped ReadOnlySpan<char> start)
	{
		Span<char> buffer = stackalloc char[KnownNameLimit];
		while (_open.Count > 1)
		{
			var open = Lower(_open[_open.Count - 1].Name, buffer);
			if (!EndsBefore(open, start))
			{
				return;
			}

			_open.Truncate(_open.Count - 1);
		}
	}

	private readonly void ReportUnclosed(HtmlElement element)
	{
		Span<char> buffer = stackalloc char[KnownNameLimit];
		var name = Lower(element.Name, buffer);
		if (!HasOptionalEnd(name))
		{
			Report(DiagnosticSeverity.Error, $"'<{element.Name}>' has no end tag '</{element.Name}>'.", element.Line, element.Column, element.Length);
		}
	}

	private ReadOnlySpan<char> ReadName(SearchValues<char> stops)
	{
		var rest = _cursor.Remaining;
		var length = rest.IndexOfAny(stops);
		if (length < 0)
		{
			length = rest.Length;
		}

		_cursor.Advance(length);
		return rest[..length];
	}

	private void SkipSpace()
	{
		var found = _cursor.Remaining.IndexOfAnyExcept(Space);
		_cursor.Advance(found < 0 ? _cursor.Remaining.Length : found);
	}

	/// <summary>The cursor's place in the source the reader was given its place in.</summary>
	private readonly (int Line, int Column) Here() =>
		_cursor.Line == 1 ? (_firstLine, _firstColumn + _cursor.Column - 1) : (_firstLine + _cursor.Line - 1, _indent + _cursor.Column);

	private readonly void Report(DiagnosticSeverity severity, string message, int line, int column, int length) =>
		_diagnostics.Add(new MermaidDiagnostic(severity, message, line, column) { Length = length });

	private static bool IsAsciiLetter(char c) => c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z');

	/// <summary>
	/// <paramref name="name"/> in ASCII lower case in <paramref name="buffer"/>, or empty when it is longer than any name
	/// the reader has a rule for.
	/// </summary>
	private static ReadOnlySpan<char> Lower(ReadOnlySpan<char> name, Span<char> buffer)
	{
		if (name.Length > buffer.Length)
		{
			return [];
		}

		for (var i = 0; i < name.Length; i++)
		{
			var c = name[i];
			buffer[i] = c is >= 'A' and <= 'Z' ? (char)(c + ('a' - 'A')) : c;
		}

		return buffer[..name.Length];
	}

	private static bool IsVoid(ReadOnlySpan<char> name) => name switch
	{
		"area" or "base" or "br" or "col" or "embed" or "hr" or "img" or "input" or "link" or "meta" or "param" or "source" or "track" or "wbr" => true,
		_ => false,
	};

	private static RawKind TextKind(ReadOnlySpan<char> name) => name switch
	{
		"script" or "style" => RawKind.Raw,
		"textarea" or "title" => RawKind.Escapable,
		_ => RawKind.None,
	};

	private static bool SkipsLeadingNewline(ReadOnlySpan<char> name) => name switch
	{
		"pre" or "textarea" or "listing" => true,
		_ => false,
	};

	/// <summary>Whether an element may be closed by its parent's end tag or the end of the source without a word.</summary>
	private static bool HasOptionalEnd(ReadOnlySpan<char> name) => name switch
	{
		"html" or "head" or "body" or "p" or "li" or "dt" or "dd" or "option" or "optgroup" or "td" or "th" or "tr" or "thead"
			or "tbody" or "tfoot" or "colgroup" or "caption" or "rt" or "rp" => true,
		_ => false,
	};

	/// <summary>Whether the start tag <paramref name="start"/> ends the open element <paramref name="open"/>.</summary>
	private static bool EndsBefore(ReadOnlySpan<char> open, ReadOnlySpan<char> start) => open switch
	{
		"p" => ClosesP(start),
		"li" => start switch { "li" => true, _ => false },
		"dt" or "dd" => start switch { "dt" or "dd" => true, _ => false },
		"option" => start switch { "option" or "optgroup" => true, _ => false },
		"optgroup" => start switch { "optgroup" => true, _ => false },
		"td" or "th" => start switch { "td" or "th" or "tr" or "thead" or "tbody" or "tfoot" => true, _ => false },
		"tr" => start switch { "tr" or "thead" or "tbody" or "tfoot" => true, _ => false },
		"thead" or "tbody" or "tfoot" => start switch { "thead" or "tbody" or "tfoot" => true, _ => false },
		"head" => start switch { "body" => true, _ => false },
		"rt" or "rp" => start switch { "rt" or "rp" => true, _ => false },
		_ => false,
	};

	private static bool ClosesP(ReadOnlySpan<char> start) => start switch
	{
		"address" or "article" or "aside" or "blockquote" or "details" or "dialog" or "div" or "dl" or "fieldset"
			or "figcaption" or "figure" or "footer" or "form" or "h1" or "h2" or "h3" or "h4" or "h5" or "h6" or "header"
			or "hgroup" or "hr" or "main" or "menu" or "nav" or "ol" or "p" or "pre" or "section" or "table" or "ul"
			or "li" or "dt" or "dd" or "td" or "th" or "tr" => true,
		_ => false,
	};

	private enum RawKind
	{
		None,
		Raw,
		Escapable,
	}
}
