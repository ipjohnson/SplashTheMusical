using System.Buffers;
using System.Globalization;
using System.Text;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads a TOML 1.0 document into a tree of <see cref="TomlValue"/>, in one pass over the source. The root is a table
/// whose keys keep the source's order, and every value keeps the line and column where it starts.
/// </summary>
/// <remarks>
/// <para>
/// Supported: key/value lines with bare, quoted and dotted keys, basic and literal strings with their multi-line forms
/// and escapes, decimal, hexadecimal, octal and binary integers with underscores, floats with <c>inf</c> and
/// <c>nan</c>, booleans, offset date-times, local date-times, local dates and local times, arrays, inline tables and
/// comments.
/// </para>
/// <para>
/// <c>[table]</c> and <c>[[array of tables]]</c> headers are read with TOML's rules against defining a key or a table
/// twice: a header may define a table that an earlier header only named, a dotted key may add only to a table that
/// dotted keys made, and nothing may add to an inline table or to an array that is not an array of tables.
/// </para>
/// <para>
/// A newline is LF or CRLF, as TOML says, and a lone CR is an error. A multi-line string's newlines are LF in its
/// text. The reader stops at the first error, so a document has one problem or none.
/// </para>
/// </remarks>
internal ref struct TomlReader
{
	private static readonly SearchValues<char> BareKeyChars =
		SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_-");

	/// <summary>The characters of a value that is not a string, an array or an inline table: numbers, booleans, dates and times.</summary>
	private static readonly SearchValues<char> BareValueChars =
		SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_+-.:");

	private const string HexDigits = "0123456789ABCDEF";

	private readonly ReadOnlySpan<char> _source;
	private readonly List<MermaidDiagnostic> _diagnostics;
	private readonly int _maxDepth;
	private readonly int _firstLine;
	private readonly int _firstColumn;
	private readonly Checkpoint _checkpoint;
	private int _position;
	private int _line;
	private int _lineStart;

	private TomlReader(
		ReadOnlySpan<char> source,
		List<MermaidDiagnostic> diagnostics,
		int maxDepth,
		int firstLine,
		int firstColumn,
		Checkpoint checkpoint)
	{
		_source = source;
		_diagnostics = diagnostics;
		_maxDepth = maxDepth;
		_firstLine = firstLine;
		_firstColumn = firstColumn;
		_checkpoint = checkpoint;
		_line = 1;
	}

	/// <summary>
	/// Reads one TOML document into its root table. On an error the result is <c>null</c> and
	/// <paramref name="diagnostics"/> holds the error. <paramref name="firstLine"/> and <paramref name="firstColumn"/> are
	/// the position of <paramref name="source"/> in the diagram, for the diagnostics and the values' places.
	/// <paramref name="checkpoint"/> is checked before each header, each key/value pair and each item of an array.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">Arrays, inline tables, headers and dotted keys nest deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static TomlValue? Read(
		ReadOnlySpan<char> source,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits? limits = null,
		int firstLine = 1,
		int firstColumn = 1,
		Checkpoint checkpoint = default)
	{
		var reader = new TomlReader(source, diagnostics, (limits ?? ResourceLimits.Default).MaxRecursionDepth, firstLine, firstColumn, checkpoint);
		return reader.ReadDocument();
	}

	private readonly bool IsAtEnd => _position >= _source.Length;

	/// <summary>The character at the position, or <c>'\0'</c> at the end. A caller that refuses a NUL checks <see cref="IsAtEnd"/> first.</summary>
	private readonly char Current => Peek(0);

	private readonly bool AtNewline => _position < _source.Length && _source[_position] is '\r' or '\n';

	private readonly char Peek(int offset)
	{
		var index = _position + offset;
		return (uint)index < (uint)_source.Length ? _source[index] : '\0';
	}

	private TomlValue? ReadDocument()
	{
		if (Current == '﻿')
		{
			_position = 1;
			_lineStart = 1;
		}

		var root = TomlValue.NewTable(TomlTableOrigin.Root, _firstLine, _firstColumn);
		var table = root;
		var depth = 0;
		while (true)
		{
			SkipWhitespace();
			if (IsAtEnd)
			{
				return root;
			}

			var c = Current;
			if (c == '[')
			{
				CheckEntry();
				var header = ReadHeader(root, out depth);
				if (header is null || !EndLine("Only a comment may follow a table header on its line."))
				{
					return null;
				}

				table = header;
				continue;
			}

			if (c is not ('#' or '\r' or '\n'))
			{
				CheckEntry();
				if (!ReadKeyValue(table, depth))
				{
					return null;
				}
			}

			if (!EndLine("Only a comment may follow a value on its line."))
			{
				return null;
			}
		}
	}

	/// <summary>
	/// Reads a <c>[table]</c> or <c>[[array of tables]]</c> header from its first <c>[</c>, and returns the table the
	/// key/value lines after it go to. <paramref name="depth"/> is that table's depth below the root.
	/// </summary>
	private TomlValue? ReadHeader(TomlValue root, out int depth)
	{
		var (line, column) = Position();
		var isArray = Peek(1) == '[';
		_position += isArray ? 2 : 1;
		SkipWhitespace();
		var nameStart = _position;
		var parent = root;
		depth = 0;
		while (true)
		{
			var (keyLine, keyColumn) = Position();
			var keyStart = _position;
			var key = ReadKey();
			if (key is null)
			{
				return null;
			}

			var keyLength = _position - keyStart;
			var nameEnd = _position;
			depth++;
			Enter(depth);
			SkipWhitespace();
			if (Current == '.')
			{
				_position++;
				SkipWhitespace();
				var next = HeaderParent(parent, key, keyLine, keyColumn, keyLength, ref depth);
				if (next is null)
				{
					return null;
				}

				parent = next;
				continue;
			}

			if (Current != ']' || (isArray && Peek(1) != ']'))
			{
				if (isArray && Current == ']')
				{
					_position++;
				}

				Fail(
					isArray
						? $"Expected ']]' to close the header of the array of tables, but found {Describe()}."
						: $"Expected ']' to close the table header, but found {Describe()}.",
					AtNewline || IsAtEnd ? 0 : 1);
				return null;
			}

			_position += isArray ? 2 : 1;
			var name = _source[nameStart..nameEnd].ToString();
			return isArray
				? AddArrayTable(parent, key, name, line, column, keyLine, keyColumn, keyLength, ref depth)
				: DefineTable(parent, key, name, line, column, keyLine, keyColumn, keyLength);
		}
	}

	/// <summary>
	/// The table that a header's key part <paramref name="key"/>, before its last part, names in <paramref name="parent"/>.
	/// It makes an <see cref="TomlTableOrigin.Implicit"/> table when the key is missing, and goes into the last table of
	/// an array of tables.
	/// </summary>
	private TomlValue? HeaderParent(TomlValue parent, string key, int line, int column, int keyLength, ref int depth)
	{
		var existing = parent[key];
		if (existing is null)
		{
			var table = TomlValue.NewTable(TomlTableOrigin.Implicit, line, column);
			parent.TryAdd(key, table, line, column);
			return table;
		}

		if (existing.Kind == TomlValueKind.Table && existing.Origin != TomlTableOrigin.Inline)
		{
			return existing;
		}

		if (existing.Kind == TomlValueKind.Array && existing.IsArrayOfTables)
		{
			depth++;
			Enter(depth);
			return existing.Items[^1];
		}

		var message = existing.Kind == TomlValueKind.Table
			? $"The inline table '{key}' on line {existing.KeyLine} cannot be extended."
			: existing.Kind == TomlValueKind.Array
				? $"The array '{key}' on line {existing.KeyLine} is not an array of tables, so a header cannot add a table to it."
				: $"The value of '{key}' on line {existing.KeyLine} is not a table, so a header cannot add a table to it.";
		FailAt(line, column, message, keyLength);
		return null;
	}

	/// <summary>
	/// The table a <c>[name]</c> header defines as <paramref name="key"/> in <paramref name="parent"/>. A table that an
	/// earlier header only named becomes this header's.
	/// </summary>
	private TomlValue? DefineTable(TomlValue parent, string key, string name, int line, int column, int keyLine, int keyColumn, int keyLength)
	{
		var existing = parent[key];
		if (existing is null)
		{
			var table = TomlValue.NewTable(TomlTableOrigin.Header, line, column);
			parent.TryAdd(key, table, keyLine, keyColumn);
			return table;
		}

		if (existing.Kind == TomlValueKind.Table && existing.Origin == TomlTableOrigin.Implicit)
		{
			existing.DefineByHeader(line, column, keyLine, keyColumn);
			return existing;
		}

		var message = existing.Kind == TomlValueKind.Table && existing.Origin == TomlTableOrigin.Header
			? $"The table '{name}' is already defined on line {existing.Line}."
			: existing.Kind == TomlValueKind.Table && existing.Origin == TomlTableOrigin.Dotted
				? $"The table '{name}' was made by dotted keys on line {existing.KeyLine}, so a header cannot define it again."
				: existing.IsArrayOfTables
					? $"'{name}' is an array of tables from line {existing.KeyLine}, so '[{name}]' cannot define it as a table."
					: $"The key '{key}' is already defined on line {existing.KeyLine}.";
		FailAt(keyLine, keyColumn, message, keyLength);
		return null;
	}

	/// <summary>
	/// The new table a <c>[[name]]</c> header adds to the array of tables <paramref name="key"/> in
	/// <paramref name="parent"/>, which it makes when the key is missing.
	/// </summary>
	private TomlValue? AddArrayTable(TomlValue parent, string key, string name, int line, int column, int keyLine, int keyColumn, int keyLength, ref int depth)
	{
		var array = parent[key];
		if (array is null)
		{
			array = TomlValue.NewArray(line, column);
			array.IsArrayOfTables = true;
			parent.TryAdd(key, array, keyLine, keyColumn);
		}
		else if (!array.IsArrayOfTables)
		{
			var message = array.Kind == TomlValueKind.Array
				? $"The array '{name}' on line {array.KeyLine} is not an array of tables, so '[[{name}]]' cannot add to it."
				: array.Kind == TomlValueKind.Table && array.Origin != TomlTableOrigin.Inline
					? $"'{name}' is a table from line {array.KeyLine}, so '[[{name}]]' cannot make it an array of tables."
					: $"The key '{key}' is already defined on line {array.KeyLine}.";
			FailAt(keyLine, keyColumn, message, keyLength);
			return null;
		}

		depth++;
		Enter(depth);
		var table = TomlValue.NewTable(TomlTableOrigin.Header, line, column);
		array.Add(table);
		return table;
	}

	/// <summary>
	/// Reads <c>key = value</c> into <paramref name="table"/>. A dotted key adds a table for each part before its last,
	/// or adds to a table that an earlier dotted key made.
	/// </summary>
	private bool ReadKeyValue(TomlValue table, int depth)
	{
		var target = table;
		var parts = 0;
		while (true)
		{
			var (line, column) = Position();
			var keyStart = _position;
			var key = ReadKey();
			if (key is null)
			{
				return false;
			}

			var keyLength = _position - keyStart;
			SkipWhitespace();
			if (Current == '.')
			{
				_position++;
				SkipWhitespace();
				parts++;
				Enter(depth + parts);
				var next = DottedTable(target, key, line, column, keyLength);
				if (next is null)
				{
					return false;
				}

				target = next;
				continue;
			}

			if (Current != '=')
			{
				Fail($"Expected '=' after the key, but found {Describe()}.", AtNewline || IsAtEnd ? 0 : 1);
				return false;
			}

			_position++;
			SkipWhitespace();
			var value = ReadValue(depth + parts);
			if (value is null)
			{
				return false;
			}

			if (!target.TryAdd(key, value, line, column))
			{
				FailAt(line, column, $"The key '{key}' is already defined on line {target[key]!.KeyLine}.", keyLength);
				return false;
			}

			return true;
		}
	}

	/// <summary>The table that a dotted key's part <paramref name="key"/> names in <paramref name="parent"/>, which it makes when it is missing.</summary>
	private TomlValue? DottedTable(TomlValue parent, string key, int line, int column, int keyLength)
	{
		var existing = parent[key];
		if (existing is null)
		{
			var table = TomlValue.NewTable(TomlTableOrigin.Dotted, line, column);
			parent.TryAdd(key, table, line, column);
			return table;
		}

		if (existing.Kind == TomlValueKind.Table && existing.Origin == TomlTableOrigin.Dotted)
		{
			return existing;
		}

		var message = existing.Kind != TomlValueKind.Table
			? $"The value of '{key}' on line {existing.KeyLine} is not a table, so a dotted key cannot add to it."
			: existing.Origin == TomlTableOrigin.Inline
				? $"The inline table '{key}' on line {existing.KeyLine} cannot be extended."
				: $"The table '{key}' was made by a header on line {existing.KeyLine}, so a dotted key cannot add to it.";
		FailAt(line, column, message, keyLength);
		return null;
	}

	/// <summary>One part of a key: bare, or a basic or literal string on one line.</summary>
	private string? ReadKey()
	{
		var c = Current;
		if (c is '"' or '\'')
		{
			if (Peek(1) == c && Peek(2) == c)
			{
				Fail("A multi-line string cannot be a key.", 3);
				return null;
			}

			return c == '"' ? ReadBasicString() : ReadLiteralString();
		}

		var length = _source[_position..].IndexOfAnyExcept(BareKeyChars);
		if (length < 0)
		{
			length = _source.Length - _position;
		}

		if (length == 0)
		{
			Fail($"Expected a key, but found {Describe()}.", AtNewline || IsAtEnd ? 0 : 1);
			return null;
		}

		var key = _source.Slice(_position, length).ToString();
		_position += length;
		return key;
	}

	private TomlValue? ReadValue(int depth)
	{
		var (line, column) = Position();
		string? text;
		switch (Current)
		{
			case '"':
				text = Peek(1) == '"' && Peek(2) == '"' ? ReadMultilineString('"') : ReadBasicString();
				return text is null ? null : TomlValue.FromString(text, line, column);
			case '\'':
				text = Peek(1) == '\'' && Peek(2) == '\'' ? ReadMultilineString('\'') : ReadLiteralString();
				return text is null ? null : TomlValue.FromString(text, line, column);
			case '[':
				return ReadArray(line, column, depth);
			case '{':
				return ReadInlineTable(line, column, depth);
			default:
				return ReadBareValue(line, column);
		}
	}

	private TomlValue? ReadArray(int line, int column, int depth)
	{
		Enter(depth + 1);
		var array = TomlValue.NewArray(line, column);
		_position++;
		while (true)
		{
			if (!SkipArraySpace())
			{
				return null;
			}

			if (Current == ']')
			{
				_position++;
				return array;
			}

			if (IsAtEnd)
			{
				FailAt(line, column, "The array has no closing ']'.", 1);
				return null;
			}

			CheckEntry();
			var item = ReadValue(depth + 1);
			if (item is null)
			{
				return null;
			}

			array.Add(item);
			if (!SkipArraySpace())
			{
				return null;
			}

			if (Current == ',')
			{
				_position++;
				continue;
			}

			if (Current == ']')
			{
				_position++;
				return array;
			}

			if (IsAtEnd)
			{
				FailAt(line, column, "The array has no closing ']'.", 1);
				return null;
			}

			Fail($"Expected ',' or ']' after an item of the array, but found {Describe()}.", 1);
			return null;
		}
	}

	/// <summary>Skips the spaces, tabs, newlines and comments that may come between the items of an array.</summary>
	private bool SkipArraySpace()
	{
		while (true)
		{
			SkipWhitespace();
			if (Current == '#')
			{
				if (!SkipComment())
				{
					return false;
				}
			}
			else if (AtNewline)
			{
				if (!SkipNewline())
				{
					return false;
				}
			}
			else
			{
				return true;
			}
		}
	}

	/// <summary>An inline table, which TOML 1.0 keeps on one line apart from the values inside it, with no trailing comma.</summary>
	private TomlValue? ReadInlineTable(int line, int column, int depth)
	{
		Enter(depth + 1);
		var table = TomlValue.NewTable(TomlTableOrigin.Inline, line, column);
		_position++;
		SkipWhitespace();
		if (Current == '}')
		{
			_position++;
			return table;
		}

		while (true)
		{
			if (IsAtEnd || AtNewline || Current == '#')
			{
				FailAt(line, column, "An inline table must close on the line where its last value ends.", 1);
				return null;
			}

			CheckEntry();
			if (!ReadKeyValue(table, depth + 1))
			{
				return null;
			}

			SkipWhitespace();
			if (Current == ',')
			{
				_position++;
				SkipWhitespace();
				if (Current == '}')
				{
					Fail("An inline table cannot have a trailing comma.", 1);
					return null;
				}

				continue;
			}

			if (Current == '}')
			{
				_position++;
				return table;
			}

			if (IsAtEnd || AtNewline || Current == '#')
			{
				FailAt(line, column, "An inline table must close on the line where its last value ends.", 1);
				return null;
			}

			Fail($"Expected ',' or '}}' after a value of the inline table, but found {Describe()}.", 1);
			return null;
		}
	}

	/// <summary>A basic string on one line, from the <c>"</c> at the position.</summary>
	private string? ReadBasicString()
	{
		var start = _position;
		_position++;
		var runStart = _position;
		StringBuilder? builder = null;
		while (true)
		{
			if (IsAtEnd || AtNewline)
			{
				FailUnclosed(start, "The string has no closing '\"' on its line.");
				return null;
			}

			var c = _source[_position];
			if (c == '"')
			{
				var run = _source[runStart.._position];
				_position++;
				return builder is null ? run.ToString() : builder.Append(run).ToString();
			}

			if (c == '\\')
			{
				builder ??= new StringBuilder();
				builder.Append(_source[runStart.._position]);
				if (!ReadEscape(builder))
				{
					return null;
				}

				runStart = _position;
				continue;
			}

			if (IsControl(c))
			{
				FailControl(c, "A basic string", escapes: true);
				return null;
			}

			_position++;
		}
	}

	/// <summary>A literal string on one line, from the <c>'</c> at the position. It has no escapes.</summary>
	private string? ReadLiteralString()
	{
		var start = _position;
		_position++;
		while (true)
		{
			if (IsAtEnd || AtNewline)
			{
				FailUnclosed(start, "The literal string has no closing \"'\" on its line.");
				return null;
			}

			var c = _source[_position];
			if (c == '\'')
			{
				var text = _source[(start + 1).._position].ToString();
				_position++;
				return text;
			}

			if (IsControl(c))
			{
				FailControl(c, "A literal string", escapes: false);
				return null;
			}

			_position++;
		}
	}

	/// <summary>
	/// A multi-line basic string, when <paramref name="quote"/> is <c>"</c>, or a multi-line literal string, from the
	/// three quotes at the position. A newline right after the opening quotes is not part of the text. Up to two quotes
	/// may come right before the closing three.
	/// </summary>
	private string? ReadMultilineString(char quote)
	{
		var (line, column) = Position();
		var basic = quote == '"';
		_position += 3;
		if (AtNewline && !SkipNewline())
		{
			return null;
		}

		var builder = new StringBuilder();
		var runStart = _position;
		while (true)
		{
			if (IsAtEnd)
			{
				FailAt(line, column, basic ? "The multi-line string has no closing '\"\"\"'." : "The multi-line literal string has no closing \"'''\".", 3);
				return null;
			}

			var c = _source[_position];
			if (c == quote)
			{
				var quotes = 1;
				while (Peek(quotes) == quote)
				{
					quotes++;
				}

				if (quotes < 3)
				{
					_position += quotes;
				}
				else if (quotes > 5)
				{
					Fail("A multi-line string cannot hold three quotes in a row, and at most two may come before its closing quotes.", quotes);
					return null;
				}
				else
				{
					builder.Append(_source[runStart..(_position + quotes - 3)]);
					_position += quotes;
					return builder.ToString();
				}
			}
			else if (c is '\r' or '\n')
			{
				builder.Append(_source[runStart.._position]);
				if (!SkipNewline())
				{
					return null;
				}

				builder.Append('\n');
				runStart = _position;
			}
			else if (c == '\\' && basic)
			{
				builder.Append(_source[runStart.._position]);
				if (IsLineEndingBackslash())
				{
					if (!SkipLineEndingBackslash())
					{
						return null;
					}
				}
				else if (!ReadEscape(builder))
				{
					return null;
				}

				runStart = _position;
			}
			else if (IsControl(c))
			{
				FailControl(c, basic ? "A multi-line string" : "A multi-line literal string", basic);
				return null;
			}
			else
			{
				_position++;
			}
		}
	}

	/// <summary>Whether the <c>\</c> at the position is the last character on its line but spaces and tabs.</summary>
	private readonly bool IsLineEndingBackslash()
	{
		var offset = 1;
		while (Peek(offset) is ' ' or '\t')
		{
			offset++;
		}

		return Peek(offset) is '\r' or '\n';
	}

	/// <summary>Skips a line-ending backslash and every space, tab and newline after it.</summary>
	private bool SkipLineEndingBackslash()
	{
		_position++;
		while (true)
		{
			if (Current is ' ' or '\t')
			{
				_position++;
			}
			else if (AtNewline)
			{
				if (!SkipNewline())
				{
					return false;
				}
			}
			else
			{
				return true;
			}
		}
	}

	/// <summary>Appends the escape at the position, a <c>\</c> and what follows it, to <paramref name="builder"/>.</summary>
	private bool ReadEscape(StringBuilder builder)
	{
		var c = Peek(1);
		var simple = c switch
		{
			'b' => '\b',
			't' => '\t',
			'n' => '\n',
			'f' => '\f',
			'r' => '\r',
			'"' => '"',
			'\\' => '\\',
			_ => '\0',
		};

		if (simple != '\0')
		{
			builder.Append(simple);
			_position += 2;
			return true;
		}

		if (c is 'u' or 'U')
		{
			return ReadCodePoint(builder, c == 'u' ? 4 : 8);
		}

		if (_position + 1 >= _source.Length || c is '\r' or '\n')
		{
			Fail("A backslash must start an escape, such as \\n, \\\" or \\u00E9.", 1);
		}
		else
		{
			Fail($"'\\{c}' is not an escape of TOML. The escapes are \\b, \\t, \\n, \\f, \\r, \\\", \\\\, \\uXXXX and \\UXXXXXXXX.", 2);
		}

		return false;
	}

	/// <summary>Appends the code point of a <c>\u</c> escape with 4 hexadecimal digits or a <c>\U</c> escape with 8.</summary>
	private bool ReadCodePoint(StringBuilder builder, int digits)
	{
		long code = 0;
		for (var i = 0; i < digits; i++)
		{
			var digit = DigitValue(Peek(2 + i));
			if (digit >= 16)
			{
				Fail($"'\\{Peek(1)}' needs {digits} hexadecimal digits.", 2 + i);
				return false;
			}

			code = (code * 16) + digit;
		}

		if (code > 0x10FFFF || (code >= 0xD800 && code <= 0xDFFF))
		{
			Fail($"'{_source.Slice(_position, 2 + digits).ToString()}' is not a Unicode scalar value.", 2 + digits);
			return false;
		}

		if (code < 0x10000)
		{
			builder.Append((char)code);
		}
		else
		{
			var offset = (int)code - 0x10000;
			builder.Append((char)(0xD800 + (offset >> 10)));
			builder.Append((char)(0xDC00 + (offset & 0x3FF)));
		}

		_position += 2 + digits;
		return true;
	}

	/// <summary>A boolean, a number, a date or a time: the run of letters, digits and <c>_+-.:</c> at the position.</summary>
	private TomlValue? ReadBareValue(int line, int column)
	{
		var start = _position;
		var length = BareValueLength(start);
		if (length == 0)
		{
			Fail($"Expected a value, but found {Describe()}.", AtNewline || IsAtEnd ? 0 : 1);
			return null;
		}

		var text = _source.Slice(start, length);
		switch (text)
		{
			case "true":
				_position += length;
				return TomlValue.FromBoolean(true, line, column);
			case "false":
				_position += length;
				return TomlValue.FromBoolean(false, line, column);
		}

		if (IsDateStart(text))
		{
			if (length == 10 && Peek(10) == ' ' && IsTimeStart(_source[Math.Min(start + 11, _source.Length)..]))
			{
				length = 11 + BareValueLength(start + 11);
			}

			return ReadDateTime(start, length, line, column);
		}

		if (IsTimeStart(text))
		{
			return ReadDateTime(start, length, line, column);
		}

		if (!TryParseNumber(text, out var isFloat, out var integer, out var number, out var problem))
		{
			Fail(problem, length);
			return null;
		}

		_position += length;
		return isFloat ? TomlValue.FromFloat(number, line, column) : TomlValue.FromInteger(integer, line, column);
	}

	private TomlValue? ReadDateTime(int start, int length, int line, int column)
	{
		var text = _source.Slice(start, length);
		if (!TryParseDateTime(text, out var kind, out var value, out var problem))
		{
			Fail(problem ?? $"'{text.ToString()}' is not a date or a time. TOML writes them as 1979-05-27, 07:32:00 or 1979-05-27T07:32:00Z.", length);
			return null;
		}

		_position += length;
		return TomlValue.FromDateTime(kind, value, text.ToString(), line, column);
	}

	private readonly int BareValueLength(int start)
	{
		var length = _source[start..].IndexOfAnyExcept(BareValueChars);
		return length < 0 ? _source.Length - start : length;
	}

	/// <summary>Skips spaces, a comment and the newline that end a line, or fails with <paramref name="message"/> on anything else.</summary>
	private bool EndLine(string message)
	{
		SkipWhitespace();
		if (Current == '#' && !SkipComment())
		{
			return false;
		}

		if (IsAtEnd)
		{
			return true;
		}

		if (AtNewline)
		{
			return SkipNewline();
		}

		Fail(message, RestOfLine());
		return false;
	}

	/// <summary>Skips the comment at the position up to its newline, which it leaves.</summary>
	private bool SkipComment()
	{
		_position++;
		while (!IsAtEnd && !AtNewline)
		{
			var c = _source[_position];
			if (IsControl(c))
			{
				FailControl(c, "A comment", escapes: false);
				return false;
			}

			_position++;
		}

		return true;
	}

	/// <summary>Skips the LF or CRLF at the position. A CR without an LF is an error.</summary>
	private bool SkipNewline()
	{
		if (Current == '\r')
		{
			if (Peek(1) != '\n')
			{
				Fail("A carriage return must be followed by a line feed.", 1);
				return false;
			}

			_position++;
		}

		_position++;
		_line++;
		_lineStart = _position;
		return true;
	}

	private void SkipWhitespace()
	{
		while (Current is ' ' or '\t')
		{
			_position++;
		}
	}

	/// <summary>The line and column of the position, in the diagram.</summary>
	private readonly (int Line, int Column) Position() => PositionOf(_position);

	/// <summary>The line and column of <paramref name="offset"/>, which is on the position's line.</summary>
	private readonly (int Line, int Column) PositionOf(int offset)
	{
		var column = offset - _lineStart + 1;
		return (_line + _firstLine - 1, _line == 1 ? column + _firstColumn - 1 : column);
	}

	/// <summary>The length of the rest of the position's line, without the spaces and tabs that end it.</summary>
	private readonly int RestOfLine()
	{
		var rest = _source[_position..];
		var end = rest.IndexOfAny('\r', '\n');
		return (end < 0 ? rest : rest[..end]).TrimEnd(" \t").Length;
	}

	/// <summary>What is at the position, for a message.</summary>
	private readonly string Describe() =>
		IsAtEnd ? "the end of the document" : AtNewline ? "the end of the line" : $"'{Current}'";

	private readonly void CheckEntry()
	{
		var (line, column) = Position();
		_checkpoint.Check(line, column);
	}

	private readonly void Enter(int depth)
	{
		if (depth > _maxDepth)
		{
			var (line, column) = Position();
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), depth, _maxDepth, line, column);
		}
	}

	/// <summary>Fails on a string that opens at <paramref name="start"/> and reaches the end of its line.</summary>
	private readonly void FailUnclosed(int start, string message)
	{
		var (line, column) = PositionOf(start);
		FailAt(line, column, message, _position - start);
	}

	/// <summary>Fails on the control character <paramref name="c"/> in <paramref name="what"/>, and names the escape when <paramref name="escapes"/>.</summary>
	private readonly void FailControl(char c, string what, bool escapes)
	{
		var digits = new StringBuilder()
			.Append(HexDigits[(c >> 12) & 15])
			.Append(HexDigits[(c >> 8) & 15])
			.Append(HexDigits[(c >> 4) & 15])
			.Append(HexDigits[c & 15])
			.ToString();
		Fail(escapes
			? $"{what} cannot hold the control character U+{digits}. Write it as \\u{digits}."
			: $"{what} cannot hold the control character U+{digits}.", 1);
	}

	/// <summary>Fails at the position on <paramref name="length"/> characters, or on its point when 0.</summary>
	private readonly void Fail(string message, int length)
	{
		var (line, column) = Position();
		FailAt(line, column, message, length);
	}

	private readonly void FailAt(int line, int column, string message, int length) =>
		_diagnostics.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, message, line, column) { Length = length });

	/// <summary>A character TOML refuses in strings and comments: a C0 control other than tab, or DEL. Newlines are checked before.</summary>
	private static bool IsControl(char c) => (c < ' ' && c != '\t') || c == '\u007F';

	/// <summary>The value of a hexadecimal digit, or 99 for any other character.</summary>
	private static int DigitValue(char c) =>
		c is >= '0' and <= '9' ? c - '0'
		: c is >= 'a' and <= 'f' ? c - 'a' + 10
		: c is >= 'A' and <= 'F' ? c - 'A' + 10
		: 99;

	private static bool IsDigits(ReadOnlySpan<char> text, int start, int count)
	{
		if (start + count > text.Length)
		{
			return false;
		}

		for (var i = start; i < start + count; i++)
		{
			if (!char.IsAsciiDigit(text[i]))
			{
				return false;
			}
		}

		return true;
	}

	private static int Number(ReadOnlySpan<char> text, int start, int count)
	{
		var value = 0;
		for (var i = start; i < start + count; i++)
		{
			value = (value * 10) + (text[i] - '0');
		}

		return value;
	}

	/// <summary>Whether <paramref name="text"/> starts as a date does, with four digits and a <c>-</c>.</summary>
	private static bool IsDateStart(ReadOnlySpan<char> text) => text.Length > 4 && IsDigits(text, 0, 4) && text[4] == '-';

	/// <summary>Whether <paramref name="text"/> starts as a time does, with two digits and a <c>:</c>.</summary>
	private static bool IsTimeStart(ReadOnlySpan<char> text) => text.Length > 2 && IsDigits(text, 0, 2) && text[2] == ':';

	/// <summary>
	/// Reads RFC 3339's <c>YYYY-MM-DD</c>, <c>HH:MM:SS</c> with an optional fraction, or a date and a time joined by
	/// <c>T</c>, <c>t</c> or a space, with an optional offset of <c>Z</c>, <c>z</c> or <c>±HH:MM</c>.
	/// </summary>
	private static bool TryParseDateTime(ReadOnlySpan<char> text, out TomlValueKind kind, out TomlDateTime value, out string? problem)
	{
		kind = TomlValueKind.LocalDate;
		value = default;
		problem = null;
		int year = 0, month = 0, day = 0;
		var hasDate = IsDateStart(text);
		var i = 0;
		if (hasDate)
		{
			if (text.Length < 10 || !IsDigits(text, 5, 2) || text[7] != '-' || !IsDigits(text, 8, 2))
			{
				return false;
			}

			year = Number(text, 0, 4);
			month = Number(text, 5, 2);
			day = Number(text, 8, 2);
			if (month < 1 || month > 12)
			{
				problem = $"The month of '{text.ToString()}' is not from 01 to 12.";
				return false;
			}

			if (day < 1 || day > DaysInMonth(year, month))
			{
				problem = $"The day of '{text.ToString()}' is not in its month.";
				return false;
			}

			if (text.Length == 10)
			{
				value = new TomlDateTime(year, month, day, 0, 0, 0, 0, 0);
				return true;
			}

			if (text[10] is not ('T' or 't' or ' '))
			{
				return false;
			}

			i = 11;
		}

		if (!IsDigits(text, i, 2) || i + 2 >= text.Length || text[i + 2] != ':' || !IsDigits(text, i + 3, 2)
			|| i + 5 >= text.Length || text[i + 5] != ':' || !IsDigits(text, i + 6, 2))
		{
			return false;
		}

		var hour = Number(text, i, 2);
		var minute = Number(text, i + 3, 2);
		var second = Number(text, i + 6, 2);
		if (hour > 23 || minute > 59 || second > 60)
		{
			problem = $"The time of '{text.ToString()}' is out of range.";
			return false;
		}

		i += 8;
		var nanosecond = 0;
		if (i < text.Length && text[i] == '.')
		{
			var digitsStart = ++i;
			while (i < text.Length && char.IsAsciiDigit(text[i]))
			{
				if (i - digitsStart < 9)
				{
					nanosecond = (nanosecond * 10) + (text[i] - '0');
				}

				i++;
			}

			if (i == digitsStart)
			{
				return false;
			}

			for (var d = Math.Min(i - digitsStart, 9); d < 9; d++)
			{
				nanosecond *= 10;
			}
		}

		if (i == text.Length)
		{
			kind = hasDate ? TomlValueKind.LocalDateTime : TomlValueKind.LocalTime;
			value = new TomlDateTime(year, month, day, hour, minute, second, nanosecond, 0);
			return true;
		}

		if (!hasDate)
		{
			problem = $"The local time '{text.ToString()}' cannot have an offset or anything else after it.";
			return false;
		}

		var offset = 0;
		if (text[i] is 'Z' or 'z')
		{
			i++;
		}
		else if (text[i] is '+' or '-')
		{
			if (!IsDigits(text, i + 1, 2) || i + 3 >= text.Length || text[i + 3] != ':' || !IsDigits(text, i + 4, 2))
			{
				return false;
			}

			var hours = Number(text, i + 1, 2);
			var minutes = Number(text, i + 4, 2);
			if (hours > 23 || minutes > 59)
			{
				problem = $"The offset of '{text.ToString()}' is out of range.";
				return false;
			}

			offset = (text[i] == '-' ? -1 : 1) * ((hours * 60) + minutes);
			i += 6;
		}

		if (i != text.Length)
		{
			return false;
		}

		kind = TomlValueKind.OffsetDateTime;
		value = new TomlDateTime(year, month, day, hour, minute, second, nanosecond, offset);
		return true;
	}

	private static int DaysInMonth(int year, int month) => month switch
	{
		2 => year % 4 == 0 && (year % 100 != 0 || year % 400 == 0) ? 29 : 28,
		4 or 6 or 9 or 11 => 30,
		_ => 31,
	};

	/// <summary>
	/// Reads a decimal, <c>0x</c>, <c>0o</c> or <c>0b</c> integer into <paramref name="integer"/>, or a float, <c>inf</c>
	/// or <c>nan</c> into <paramref name="number"/>. An underscore must have a digit on each side.
	/// </summary>
	private static bool TryParseNumber(ReadOnlySpan<char> text, out bool isFloat, out long integer, out double number, out string problem)
	{
		isFloat = false;
		integer = 0;
		number = 0;
		problem = "";
		switch (text)
		{
			case "inf" or "+inf":
				isFloat = true;
				number = double.PositiveInfinity;
				return true;
			case "-inf":
				isFloat = true;
				number = double.NegativeInfinity;
				return true;
			case "nan" or "+nan" or "-nan":
				isFloat = true;
				number = double.NaN;
				return true;
		}

		var i = 0;
		var negative = false;
		if (text[0] is '+' or '-')
		{
			negative = text[0] == '-';
			i = 1;
		}

		if (i < text.Length && !char.IsAsciiDigit(text[i]))
		{
			problem = text[i] == '.'
				? $"The float '{text.ToString()}' needs a digit before its '.'."
				: char.IsAsciiLetter(text[0])
					? $"'{text.ToString()}' is not a value. A string needs quotes, and the booleans are true and false."
					: $"'{text.ToString()}' is not a number.";
			return false;
		}

		if (i == text.Length)
		{
			problem = $"'{text.ToString()}' is not a number.";
			return false;
		}

		if (text[i] == '0' && i + 1 < text.Length && text[i + 1] is 'x' or 'o' or 'b')
		{
			if (i > 0)
			{
				problem = $"The integer '{text.ToString()}' cannot have a sign, because it is hexadecimal, octal or binary.";
				return false;
			}

			var radix = text[1] switch
			{
				'x' => 16,
				'o' => 8,
				_ => 2,
			};
			return TryParseRadix(text, radix, out integer, out problem);
		}

		var end = ScanDigits(text, i, 10, out var badUnderscore);
		if (badUnderscore)
		{
			problem = UnderscoreProblem(text);
			return false;
		}

		if (text[i] == '0' && end - i > 1)
		{
			problem = $"The number '{text.ToString()}' cannot have leading zeros.";
			return false;
		}

		if (end == text.Length)
		{
			return TryParseDecimal(text, i, negative, out integer, out problem);
		}

		if (text[end] == '.')
		{
			var fraction = end + 1;
			end = ScanDigits(text, fraction, 10, out badUnderscore);
			if (end == fraction)
			{
				problem = $"The float '{text.ToString()}' needs a digit after its '.'.";
				return false;
			}
		}

		if (!badUnderscore && end < text.Length && text[end] is 'e' or 'E')
		{
			var exponent = end + 1;
			if (exponent < text.Length && text[exponent] is '+' or '-')
			{
				exponent++;
			}

			end = ScanDigits(text, exponent, 10, out badUnderscore);
			if (end == exponent && !badUnderscore)
			{
				problem = $"The exponent of '{text.ToString()}' has no digits.";
				return false;
			}
		}

		if (badUnderscore)
		{
			problem = UnderscoreProblem(text);
			return false;
		}

		if (end != text.Length)
		{
			problem = $"'{text.ToString()}' is not a number.";
			return false;
		}

		isFloat = true;
		number = ParseDouble(text);
		return true;
	}

	private static string UnderscoreProblem(ReadOnlySpan<char> text) =>
		$"An underscore in the number '{text.ToString()}' must have a digit on each side.";

	/// <summary>
	/// The end of the digits of <paramref name="radix"/> from <paramref name="start"/>, with single underscores between
	/// them. <paramref name="badUnderscore"/> is set on an underscore that has no digit after it.
	/// </summary>
	private static int ScanDigits(ReadOnlySpan<char> text, int start, int radix, out bool badUnderscore)
	{
		badUnderscore = false;
		if (start >= text.Length || DigitValue(text[start]) >= radix)
		{
			badUnderscore = start < text.Length && text[start] == '_';
			return start;
		}

		var i = start + 1;
		while (i < text.Length)
		{
			if (text[i] == '_')
			{
				if (i + 1 >= text.Length || DigitValue(text[i + 1]) >= radix)
				{
					badUnderscore = true;
					return i;
				}

				i += 2;
			}
			else if (DigitValue(text[i]) < radix)
			{
				i++;
			}
			else
			{
				break;
			}
		}

		return i;
	}

	/// <summary>A decimal integer whose digits start at <paramref name="start"/>, gathered as a negative number so <c>long.MinValue</c> fits.</summary>
	private static bool TryParseDecimal(ReadOnlySpan<char> text, int start, bool negative, out long integer, out string problem)
	{
		integer = 0;
		problem = "";
		long value = 0;
		for (var i = start; i < text.Length; i++)
		{
			if (text[i] == '_')
			{
				continue;
			}

			var digit = text[i] - '0';
			if (value < (long.MinValue + digit) / 10)
			{
				problem = OutOfRange(text);
				return false;
			}

			value = (value * 10) - digit;
		}

		if (!negative)
		{
			if (value == long.MinValue)
			{
				problem = OutOfRange(text);
				return false;
			}

			value = -value;
		}

		integer = value;
		return true;
	}

	/// <summary>A hexadecimal, octal or binary integer, whose digits follow its two-character prefix.</summary>
	private static bool TryParseRadix(ReadOnlySpan<char> text, int radix, out long integer, out string problem)
	{
		integer = 0;
		problem = "";
		var end = ScanDigits(text, 2, radix, out var badUnderscore);
		if (badUnderscore)
		{
			problem = UnderscoreProblem(text);
			return false;
		}

		if (end == 2 || end != text.Length)
		{
			var name = radix switch
			{
				16 => "a hexadecimal",
				8 => "an octal",
				_ => "a binary",
			};
			problem = $"'{text.ToString()}' is not {name} integer.";
			return false;
		}

		long value = 0;
		for (var i = 2; i < text.Length; i++)
		{
			if (text[i] == '_')
			{
				continue;
			}

			var digit = DigitValue(text[i]);
			if (value > (long.MaxValue - digit) / radix)
			{
				problem = OutOfRange(text);
				return false;
			}

			value = (value * radix) + digit;
		}

		integer = value;
		return true;
	}

	private static string OutOfRange(ReadOnlySpan<char> text) => $"The integer '{text.ToString()}' is outside the range of a 64-bit signed integer.";

	/// <summary>Parses a float that <see cref="TryParseNumber"/> checked, without its underscores.</summary>
	private static double ParseDouble(ReadOnlySpan<char> text)
	{
		var buffer = text.Length <= 128 ? stackalloc char[text.Length] : new char[text.Length];
		var length = 0;
		foreach (var c in text)
		{
			if (c != '_')
			{
				buffer[length++] = c;
			}
		}

		return double.Parse(buffer[..length], NumberStyles.Float, CultureInfo.InvariantCulture);
	}
}
