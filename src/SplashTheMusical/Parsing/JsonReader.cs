using System.Buffers;
using System.Globalization;
using System.Text;

namespace SplashTheMusical.Parsing;

/// <summary>The kinds of <see cref="JsonNode"/>.</summary>
internal enum JsonKind
{
	Null,
	Boolean,
	Number,
	String,
	Array,
	Object,
}

/// <summary>What a <see cref="JsonProblem"/> is about.</summary>
internal enum JsonProblemKind
{
	/// <summary>The text is not JSON. The reader stops at the first one.</summary>
	Syntax,

	/// <summary>An object gives a key a second time. The reader keeps both members.</summary>
	DuplicateKey,
}

/// <summary>
/// A problem <see cref="JsonReader"/> found, at the 1-based <see cref="Line"/> and <see cref="Column"/> and at
/// <see cref="Offset"/> in the text it was given.
/// </summary>
internal readonly struct JsonProblem(JsonProblemKind kind, string message, int offset, int line, int column)
{
	public JsonProblemKind Kind { get; } = kind;

	public string Message { get; } = message;

	public int Offset { get; } = offset;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>
/// A member of a JSON object: its key, the offset, line and column of the key's opening quote, and its value.
/// </summary>
internal readonly struct JsonMember(string key, int offset, int line, int column, JsonNode value)
{
	public string Key { get; } = key;

	public int Offset { get; } = offset;

	public int Line { get; } = line;

	public int Column { get; } = column;

	public JsonNode Value { get; } = value;
}

/// <summary>
/// A value <see cref="JsonReader"/> read. <see cref="Line"/> and <see cref="Column"/> are the 1-based place of its first
/// character. <see cref="Offset"/> and <see cref="Length"/> are its text in the source the reader was given.
/// </summary>
internal sealed class JsonNode
{
	private JsonNode(JsonKind kind, int line, int column, int offset, int length)
	{
		Kind = kind;
		Line = line;
		Column = column;
		Offset = offset;
		Length = length;
	}

	public JsonKind Kind { get; }

	public int Line { get; }

	public int Column { get; }

	public int Offset { get; }

	public int Length { get; }

	/// <summary>The value of a string, the source text of a number, or <c>null</c> for any other kind.</summary>
	public string? Text { get; private init; }

	/// <summary>The value of a number, the nearest double to its text, as <c>JSON.parse</c> gives it.</summary>
	public double Number { get; private init; }

	/// <summary>The value of a boolean.</summary>
	public bool Boolean { get; private init; }

	/// <summary>The items of an array, and empty for any other kind.</summary>
	public IReadOnlyList<JsonNode> Items { get; private init; } = [];

	/// <summary>The members of an object in the order of the source, a key that repeats included, and empty for any other kind.</summary>
	public IReadOnlyList<JsonMember> Members { get; private init; } = [];

	/// <summary>The value of the last member with <paramref name="key"/>, as <c>JSON.parse</c> keeps it, or <c>null</c>.</summary>
	public JsonNode? Get(string key)
	{
		for (var i = Members.Count - 1; i >= 0; i--)
		{
			if (Members[i].Key == key)
			{
				return Members[i].Value;
			}
		}

		return null;
	}

	internal static JsonNode NewNull(int line, int column, int offset) => new(JsonKind.Null, line, column, offset, 4);

	internal static JsonNode NewBoolean(bool value, int line, int column, int offset) =>
		new(JsonKind.Boolean, line, column, offset, value ? 4 : 5) { Boolean = value };

	internal static JsonNode NewNumber(double value, string text, int line, int column, int offset) =>
		new(JsonKind.Number, line, column, offset, text.Length) { Number = value, Text = text };

	internal static JsonNode NewString(string value, int line, int column, int offset, int length) =>
		new(JsonKind.String, line, column, offset, length) { Text = value };

	internal static JsonNode NewArray(List<JsonNode> items, int line, int column, int offset, int length) =>
		new(JsonKind.Array, line, column, offset, length) { Items = items };

	internal static JsonNode NewObject(List<JsonMember> members, int line, int column, int offset, int length) =>
		new(JsonKind.Object, line, column, offset, length) { Members = members };
}

/// <summary>
/// Reads RFC 8259 JSON in one pass over the text into a tree of <see cref="JsonNode"/>: one value with JSON's white space
/// around it, no comments and no trailing commas. It takes what <c>JSON.parse</c> takes. A string keeps a lone surrogate
/// as <c>JSON.parse</c> does. An object keeps every member in the order of the source, and a key that repeats is a
/// <see cref="JsonProblemKind.DuplicateKey"/> problem.
/// </summary>
/// <remarks>
/// <c>\n</c>, <c>\r\n</c> and a lone <c>\r</c> each end a line, as in <see cref="SourceCursor"/>. The reader stops at the
/// first syntax problem, and its <see cref="JsonProblem.Offset"/> is where the text stops being JSON.
/// </remarks>
internal ref struct JsonReader
{
	private static readonly SearchValues<char> HexDigits = SearchValues.Create("0123456789ABCDEFabcdef");

	/// <summary>The characters that end a run of a string's text: a quote, a backslash, and the control characters it may not hold.</summary>
	private static readonly SearchValues<char> StringStops = SearchValues.Create(
		"\"\\\u0000\u0001\u0002\u0003\u0004\u0005\u0006\u0007\u0008\u0009\u000A\u000B\u000C\u000D\u000E\u000F" +
		"\u0010\u0011\u0012\u0013\u0014\u0015\u0016\u0017\u0018\u0019\u001A\u001B\u001C\u001D\u001E\u001F");

	/// <summary>The members an object checks for a repeated key one by one, before it keeps its keys in a set.</summary>
	private const int SetFrom = 8;

	private readonly ReadOnlySpan<char> _text;
	private readonly int _maxDepth;
	private readonly Checkpoint _checkpoint;
	private readonly int _firstLine;
	private readonly int _firstColumn;
	private readonly List<JsonProblem>? _problems;
	private readonly bool _build;
	private int _at;
	private int _line;
	private int _lineStart;
	private int _depth;
	private JsonProblem _error;

	private JsonReader(ReadOnlySpan<char> text, in ResourceGuard guard, int firstLine, int firstColumn, List<JsonProblem>? problems, bool build)
	{
		_text = text;
		_maxDepth = guard.Limits.MaxRecursionDepth;
		_checkpoint = guard.Checkpoint;
		_firstLine = firstLine;
		_firstColumn = firstColumn;
		_problems = problems;
		_build = build;
		_line = 1;
	}

	/// <summary>
	/// Reads <paramref name="source"/>, or gives <c>null</c> when it is not JSON. <paramref name="problems"/> gets every
	/// problem, and a syntax problem is the last. <paramref name="firstLine"/> and <paramref name="firstColumn"/> are the
	/// place of <paramref name="source"/> in a larger text, for the lines and columns of nodes and problems.
	/// <paramref name="checkpoint"/> is checked before each entry of an array or an object.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">
	/// The source is longer than <see cref="ResourceLimits.MaxInputLength"/>, or nests deeper than
	/// <see cref="ResourceLimits.MaxRecursionDepth"/>.
	/// </exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static JsonNode? Read(
		ReadOnlySpan<char> source,
		List<JsonProblem> problems,
		ResourceLimits? limits = null,
		Checkpoint checkpoint = default,
		int firstLine = 1,
		int firstColumn = 1)
	{
		var guard = ResourceGuard.Start(source, limits ?? ResourceLimits.Default, checkpoint);
		return Read(source, problems, guard, firstLine, firstColumn);
	}

	/// <summary>
	/// Reads <paramref name="source"/> as <see cref="Read(ReadOnlySpan{char}, List{JsonProblem}, ResourceLimits?, Checkpoint, int, int)"/>
	/// does, under the limits and checkpoint of a parser's <paramref name="guard"/>, which has checked the length of the
	/// text it reads.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The source nests deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static JsonNode? Read(ReadOnlySpan<char> source, List<JsonProblem> problems, in ResourceGuard guard, int firstLine = 1, int firstColumn = 1)
	{
		var reader = new JsonReader(source, guard, firstLine, firstColumn, problems, build: true);
		if (reader.ReadDocument(out var root))
		{
			return root;
		}

		problems.Add(reader._error);
		return null;
	}

	/// <summary>
	/// Whether <paramref name="source"/> is JSON, with the syntax problem in <paramref name="problem"/> when it is not. It
	/// builds no tree, looks for no repeated key and allocates nothing.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The source nests deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static bool Validate(ReadOnlySpan<char> source, in ResourceGuard guard, out JsonProblem problem)
	{
		var reader = new JsonReader(source, guard, 1, 1, null, build: false);
		var ok = reader.ReadDocument(out _);
		problem = reader._error;
		return ok;
	}

	private readonly int Line => _firstLine + _line - 1;

	private readonly int Column => _at - _lineStart + (_line == 1 ? _firstColumn : 1);

	private bool ReadDocument(out JsonNode? root)
	{
		if (!ReadValue(out root))
		{
			return false;
		}

		SkipSpace();
		return _at == _text.Length || Fail("Unexpected text after the value.");
	}

	private bool ReadValue(out JsonNode? node)
	{
		node = null;
		SkipSpace();
		if (_at >= _text.Length)
		{
			return Fail("Expected a value, but the text ends.");
		}

		var start = _at;
		var line = Line;
		var column = Column;
		switch (_text[_at])
		{
			case '{' or '[':
				{
					_depth++;
					if (_depth > _maxDepth)
					{
						throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), _depth, _maxDepth, line, column);
					}

					var ok = _text[_at] == '{' ? ReadObject(start, line, column, out node) : ReadArray(start, line, column, out node);
					_depth--;
					return ok;
				}

			case '"':
				{
					if (!ReadString(out var text))
					{
						return false;
					}

					node = _build ? JsonNode.NewString(text!, line, column, start, _at - start) : null;
					return true;
				}

			case 't':
				node = _build ? JsonNode.NewBoolean(true, line, column, start) : null;
				return Literal("true");
			case 'f':
				node = _build ? JsonNode.NewBoolean(false, line, column, start) : null;
				return Literal("false");
			case 'n':
				node = _build ? JsonNode.NewNull(line, column, start) : null;
				return Literal("null");
			case '-' or (>= '0' and <= '9'):
				return ReadNumber(line, column, out node);
			default:
				return Fail("Expected a value.");
		}
	}

	private bool ReadObject(int start, int line, int column, out JsonNode? node)
	{
		node = null;
		_at++;
		var members = _build ? new List<JsonMember>() : null;
		HashSet<string>? keys = null;
		SkipSpace();
		if (_at < _text.Length && _text[_at] == '}')
		{
			_at++;
			node = members is null ? null : JsonNode.NewObject(members, line, column, start, _at - start);
			return true;
		}

		while (_at < _text.Length)
		{
			var keyOffset = _at;
			var keyLine = Line;
			var keyColumn = Column;
			_checkpoint.Check(keyLine, keyColumn);
			if (_text[_at] != '"')
			{
				return Fail("Expected a string key.");
			}

			if (!ReadString(out var key))
			{
				return false;
			}

			SkipSpace();
			if (_at >= _text.Length || _text[_at] != ':')
			{
				return Fail("Expected ':' after the key.");
			}

			_at++;
			if (!ReadValue(out var value))
			{
				return false;
			}

			if (members is not null)
			{
				keys = Add(members, keys, new JsonMember(key!, keyOffset, keyLine, keyColumn, value!));
			}

			SkipSpace();
			if (_at < _text.Length && _text[_at] == '}')
			{
				_at++;
				node = members is null ? null : JsonNode.NewObject(members, line, column, start, _at - start);
				return true;
			}

			if (_at >= _text.Length || _text[_at] != ',')
			{
				return Fail("Expected ',' or '}'.");
			}

			_at++;
			SkipSpace();
		}

		return Fail("The object is not closed.");
	}

	/// <summary>Adds <paramref name="member"/> and gives the set of keys, which a large object starts.</summary>
	private readonly HashSet<string>? Add(List<JsonMember> members, HashSet<string>? keys, JsonMember member)
	{
		var repeats = false;
		if (keys is not null)
		{
			repeats = !keys.Add(member.Key);
		}
		else
		{
			for (var i = 0; i < members.Count && !repeats; i++)
			{
				repeats = members[i].Key == member.Key;
			}
		}

		if (repeats)
		{
			var first = 0;
			while (members[first].Key != member.Key)
			{
				first++;
			}

			var message = string.Create(
				CultureInfo.InvariantCulture,
				$"The key \"{member.Key}\" repeats the key at line {members[first].Line}, column {members[first].Column}.");
			_problems?.Add(new JsonProblem(JsonProblemKind.DuplicateKey, message, member.Offset, member.Line, member.Column));
		}

		members.Add(member);
		if (keys is null && members.Count == SetFrom)
		{
			keys = new HashSet<string>(StringComparer.Ordinal);
			foreach (var each in members)
			{
				keys.Add(each.Key);
			}
		}

		return keys;
	}

	private bool ReadArray(int start, int line, int column, out JsonNode? node)
	{
		node = null;
		_at++;
		var items = _build ? new List<JsonNode>() : null;
		SkipSpace();
		if (_at < _text.Length && _text[_at] == ']')
		{
			_at++;
			node = items is null ? null : JsonNode.NewArray(items, line, column, start, _at - start);
			return true;
		}

		while (_at < _text.Length)
		{
			_checkpoint.Check(Line, Column);
			if (!ReadValue(out var item))
			{
				return false;
			}

			items?.Add(item!);
			SkipSpace();
			if (_at < _text.Length && _text[_at] == ']')
			{
				_at++;
				node = items is null ? null : JsonNode.NewArray(items, line, column, start, _at - start);
				return true;
			}

			if (_at >= _text.Length || _text[_at] != ',')
			{
				return Fail("Expected ',' or ']'.");
			}

			_at++;
			SkipSpace();
		}

		return Fail("The array is not closed.");
	}

	/// <summary>Reads the string at the opening quote. Its value is <c>null</c> when the reader builds no tree.</summary>
	private bool ReadString(out string? value)
	{
		value = null;
		_at++;
		StringBuilder? builder = null;
		var runStart = _at;
		while (_at < _text.Length)
		{
			var run = _text[_at..].IndexOfAny(StringStops);
			if (run < 0)
			{
				_at = _text.Length;
				break;
			}

			_at += run;
			var c = _text[_at];
			if (c == '"')
			{
				if (_build)
				{
					value = builder is null ? _text[runStart.._at].ToString() : builder.Append(_text[runStart.._at]).ToString();
				}

				_at++;
				return true;
			}

			if (c < ' ')
			{
				return Fail("A control character in a string must be escaped.");
			}

			if (_build)
			{
				builder ??= new StringBuilder();
				builder.Append(_text[runStart.._at]);
			}

			_at++;
			if (_at >= _text.Length)
			{
				return Fail("The string is not closed.");
			}

			var escape = _text[_at];
			char unescaped;
			switch (escape)
			{
				case '"' or '\\' or '/':
					unescaped = escape;
					break;
				case 'b':
					unescaped = '\b';
					break;
				case 'f':
					unescaped = '\f';
					break;
				case 'n':
					unescaped = '\n';
					break;
				case 'r':
					unescaped = '\r';
					break;
				case 't':
					unescaped = '\t';
					break;
				case 'u':
					_at++;
					if (_at + 4 > _text.Length || _text.Slice(_at, 4).ContainsAnyExcept(HexDigits))
					{
						return Fail("\\u must be followed by four hex digits.");
					}

					unescaped = (char)ushort.Parse(_text.Slice(_at, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
					_at += 3;
					break;
				default:
					return Fail("Invalid escape.");
			}

			builder?.Append(unescaped);
			_at++;
			runStart = _at;
		}

		return Fail("The string is not closed.");
	}

	private bool Literal(string literal)
	{
		if (!_text[_at..].StartsWith(literal, StringComparison.Ordinal))
		{
			return Fail("Expected a value.");
		}

		_at += literal.Length;
		return true;
	}

	private bool ReadNumber(int line, int column, out JsonNode? node)
	{
		node = null;
		var start = _at;
		if (_text[_at] == '-')
		{
			_at++;
		}

		if (_at < _text.Length && _text[_at] == '0')
		{
			_at++;
		}
		else if (!Digits())
		{
			return Fail("Expected a digit.");
		}

		if (_at < _text.Length && _text[_at] == '.')
		{
			_at++;
			if (!Digits())
			{
				return Fail("Expected a digit.");
			}
		}

		if (_at < _text.Length && _text[_at] is 'e' or 'E')
		{
			_at++;
			if (_at < _text.Length && _text[_at] is '+' or '-')
			{
				_at++;
			}

			if (!Digits())
			{
				return Fail("Expected a digit.");
			}
		}

		if (_build)
		{
			var text = _text[start.._at];
			node = JsonNode.NewNumber(double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture), text.ToString(), line, column, start);
		}

		return true;
	}

	private bool Digits()
	{
		var start = _at;
		while (_at < _text.Length && char.IsAsciiDigit(_text[_at]))
		{
			_at++;
		}

		return _at > start;
	}

	private void SkipSpace()
	{
		while (_at < _text.Length)
		{
			switch (_text[_at])
			{
				case ' ' or '\t':
					_at++;
					break;
				case '\n':
					NewLine(_at + 1);
					break;
				case '\r':
					NewLine(_at + 1 < _text.Length && _text[_at + 1] == '\n' ? _at + 2 : _at + 1);
					break;
				default:
					return;
			}
		}
	}

	private void NewLine(int next)
	{
		_at = next;
		_line++;
		_lineStart = next;
	}

	/// <summary>Records the syntax problem at the position and gives <c>false</c>.</summary>
	private bool Fail(string message)
	{
		_error = new JsonProblem(JsonProblemKind.Syntax, message, _at, Line, Column);
		return false;
	}
}
