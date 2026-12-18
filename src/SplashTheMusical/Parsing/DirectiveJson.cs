using System.Globalization;
using System.Text;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads the JSON of a directive's arguments with every <c>'</c> read as <c>"</c>, as mermaid.js replaces them before
/// <c>JSON.parse</c>. It takes what <c>System.Text.Json</c>'s <c>Utf8JsonReader</c> takes with its default options, over
/// the UTF-8 of the text, and gives the same values: one value with JSON's white space around it, no comments and no
/// trailing commas. A lone surrogate in a string becomes U+FFFD, as the UTF-8 of the text has it, and a later entry of a
/// key replaces the value of the first in its place.
/// </summary>
internal ref struct DirectiveJson
{
	private readonly ReadOnlySpan<char> _json;
	private readonly int _maxDepth;
	private readonly int _line;
	private readonly int _column;
	private int _at;
	private string? _error;

	private DirectiveJson(ReadOnlySpan<char> json, int maxDepth, int line, int column)
	{
		_json = json;
		_maxDepth = maxDepth;
		_line = line;
		_column = column;
	}

	/// <summary>
	/// Reads <paramref name="json"/> into <paramref name="value"/>, or gives <c>false</c> and what is wrong with it in
	/// <paramref name="error"/>. An object or an array deeper than <paramref name="maxDepth"/> throws.
	/// </summary>
	/// <param name="line">The line of the directive, which the exception names.</param>
	/// <param name="column">The column of the directive.</param>
	/// <exception cref="MermaidResourceLimitException">The JSON nests deeper than <paramref name="maxDepth"/>.</exception>
	public static bool TryRead(ReadOnlySpan<char> json, int maxDepth, int line, int column, out MermaidValue? value, out string? error)
	{
		var reader = new DirectiveJson(json, maxDepth, line, column);
		value = reader.ReadDocument();
		error = reader._error;
		return value is not null;
	}

	private MermaidValue? ReadDocument()
	{
		SkipSpace();
		if (_at == _json.Length)
		{
			return Fail("a value");
		}

		var value = ReadValue(0);
		if (value is null)
		{
			return null;
		}

		SkipSpace();
		return _at < _json.Length ? Fail("the end after the value") : value;
	}

	private MermaidValue? ReadValue(int depth)
	{
		switch (Quote(_json[_at]))
		{
			case '{':
				Enter(depth + 1);
				return ReadObject(depth + 1);
			case '[':
				Enter(depth + 1);
				return ReadArray(depth + 1);
			case '"':
				var text = ReadString();
				return text is null ? null : MermaidValue.FromString(text);
			case 't':
				return ReadLiteral("true") ? MermaidValue.True : null;
			case 'f':
				return ReadLiteral("false") ? MermaidValue.False : null;
			case 'n':
				return ReadLiteral("null") ? MermaidValue.Null : null;
			case '-':
			case >= '0' and <= '9':
				return ReadNumber();
			default:
				return Fail("a value");
		}
	}

	private MermaidValue? ReadObject(int depth)
	{
		var entries = new OrderedDictionary<string, MermaidValue>();
		_at++;
		SkipSpace();
		if (_at < _json.Length && _json[_at] == '}')
		{
			_at++;
			return MermaidValue.FromEntries(entries);
		}

		while (true)
		{
			if (_at == _json.Length || Quote(_json[_at]) != '"')
			{
				return Fail("'\"' to start a property name");
			}

			var key = ReadString();
			if (key is null)
			{
				return null;
			}

			SkipSpace();
			if (_at == _json.Length || _json[_at] != ':')
			{
				return Fail("':' after a property name");
			}

			_at++;
			SkipSpace();
			if (_at == _json.Length)
			{
				return Fail("a value");
			}

			var entry = ReadValue(depth);
			if (entry is null)
			{
				return null;
			}

			entries[key] = entry;
			SkipSpace();
			if (_at < _json.Length && _json[_at] == '}')
			{
				_at++;
				return MermaidValue.FromEntries(entries);
			}

			if (_at == _json.Length || _json[_at] != ',')
			{
				return Fail("',' or '}' after a property's value");
			}

			_at++;
			SkipSpace();
		}
	}

	private MermaidValue? ReadArray(int depth)
	{
		var items = new List<MermaidValue>();
		_at++;
		SkipSpace();
		if (_at < _json.Length && _json[_at] == ']')
		{
			_at++;
			return MermaidValue.FromItems(items);
		}

		while (true)
		{
			if (_at == _json.Length || _json[_at] == ']')
			{
				return Fail("a value");
			}

			var item = ReadValue(depth);
			if (item is null)
			{
				return null;
			}

			items.Add(item);
			SkipSpace();
			if (_at < _json.Length && _json[_at] == ']')
			{
				_at++;
				return MermaidValue.FromItems(items);
			}

			if (_at == _json.Length || _json[_at] != ',')
			{
				return Fail("',' or ']' after an item");
			}

			_at++;
			SkipSpace();
		}
	}

	// The string whose opening quote is at _at. Without an escape or a surrogate it is the text between the quotes.
	private string? ReadString()
	{
		var start = _at + 1;
		for (var i = start; i < _json.Length; i++)
		{
			var c = _json[i];
			if (c is '"' or '\'')
			{
				_at = i + 1;
				return _json[start..i].ToString();
			}

			if (c is '\\' or (>= '\uD800' and <= '\uDFFF'))
			{
				return ReadEscapedString(start, i);
			}

			if (c < ' ')
			{
				return ControlCharacter(i);
			}
		}

		return Unclosed();
	}

	private string? ReadEscapedString(int start, int from)
	{
		var text = new StringBuilder();
		for (var j = start; j < from; j++)
		{
			text.Append(_json[j]);
		}

		var i = from;
		while (i < _json.Length)
		{
			var c = _json[i];
			if (c is '"' or '\'')
			{
				_at = i + 1;
				return text.ToString();
			}

			if (c < ' ')
			{
				return ControlCharacter(i);
			}

			if (c is >= '\uD800' and <= '\uDBFF' && i + 1 < _json.Length && _json[i + 1] is >= '\uDC00' and <= '\uDFFF')
			{
				text.Append(c).Append(_json[i + 1]);
				i += 2;
				continue;
			}

			if (c is >= '\uD800' and <= '\uDFFF')
			{
				text.Append('�');
				i++;
				continue;
			}

			if (c != '\\')
			{
				text.Append(c);
				i++;
				continue;
			}

			if (i + 1 == _json.Length)
			{
				break;
			}

			var escape = Quote(_json[i + 1]);
			if (escape == 'u')
			{
				var unit = Hex(i + 2);
				if (unit < 0)
				{
					return FailString($"The escape at character {i + 1} is not '\\u' and four hexadecimal digits.");
				}

				if (unit is >= 0xDC00 and <= 0xDFFF)
				{
					return FailString($"The escape at character {i + 1} is a low surrogate without a high surrogate before it.");
				}

				if (unit is >= 0xD800 and <= 0xDBFF)
				{
					var low = i + 7 < _json.Length && _json[i + 6] == '\\' && _json[i + 7] == 'u' ? Hex(i + 8) : -1;
					if (low is < 0xDC00 or > 0xDFFF)
					{
						return FailString($"The escape at character {i + 1} is a high surrogate without a low surrogate escaped after it.");
					}

					text.Append((char)unit).Append((char)low);
					i += 12;
					continue;
				}

				text.Append((char)unit);
				i += 6;
				continue;
			}

			var unescaped = escape switch
			{
				'"' or '\\' or '/' => escape,
				'b' => '\b',
				'f' => '\f',
				'n' => '\n',
				'r' => '\r',
				't' => '\t',
				_ => '\0',
			};
			if (unescaped == '\0')
			{
				return FailString($"'\\{_json[i + 1]}' at character {i + 1} is not an escape of JSON.");
			}

			text.Append(unescaped);
			i += 2;
		}

		return Unclosed();
	}

	// The UTF-16 unit of the four hexadecimal digits at at, or -1.
	private readonly int Hex(int at)
	{
		if (at + 4 > _json.Length)
		{
			return -1;
		}

		var unit = 0;
		for (var i = at; i < at + 4; i++)
		{
			var c = _json[i];
			var digit = c switch
			{
				>= '0' and <= '9' => c - '0',
				>= 'a' and <= 'f' => c - 'a' + 10,
				>= 'A' and <= 'F' => c - 'A' + 10,
				_ => -1,
			};
			if (digit < 0)
			{
				return -1;
			}

			unit = (unit * 16) + digit;
		}

		return unit;
	}

	private bool ReadLiteral(string literal)
	{
		if (!_json[_at..].StartsWith(literal, StringComparison.Ordinal))
		{
			_error = $"Expected '{literal}' at character {_at + 1}.";
			return false;
		}

		_at += literal.Length;
		return true;
	}

	// JSON's number: -?(0|[1-9][0-9]*)(\.[0-9]+)?([eE][+-]?[0-9]+)?, whose double is the closest to it.
	private MermaidValue? ReadNumber()
	{
		var start = _at;
		var i = _at;
		if (_json[i] == '-')
		{
			i++;
		}

		var valid = i < _json.Length && char.IsAsciiDigit(_json[i]);
		if (valid && _json[i] == '0')
		{
			i++;
		}
		else
		{
			i = Digits(i);
		}

		if (valid && i < _json.Length && _json[i] == '.')
		{
			var fraction = Digits(i + 1);
			valid = fraction > i + 1;
			i = fraction;
		}

		if (valid && i < _json.Length && _json[i] is 'e' or 'E')
		{
			i++;
			if (i < _json.Length && _json[i] is '+' or '-')
			{
				i++;
			}

			var exponent = Digits(i);
			valid = exponent > i;
			i = exponent;
		}

		if (!valid)
		{
			_error = $"The number at character {start + 1} is not one of JSON.";
			return null;
		}

		_at = i;
		return MermaidValue.FromNumber(double.Parse(_json[start..i], NumberStyles.Float, CultureInfo.InvariantCulture));
	}

	private readonly int Digits(int at)
	{
		while (at < _json.Length && char.IsAsciiDigit(_json[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary>JSON's white space, which is narrower than JavaScript's <c>\s</c>.</summary>
	private void SkipSpace()
	{
		while (_at < _json.Length && _json[_at] is ' ' or '\t' or '\n' or '\r')
		{
			_at++;
		}
	}

	private static char Quote(char c) => c == '\'' ? '"' : c;

	private readonly void Enter(int depth)
	{
		if (depth > _maxDepth)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), depth, _maxDepth, _line, _column);
		}
	}

	private MermaidValue? Fail(string expected)
	{
		_error = _at == _json.Length
			? $"Expected {expected}, but the arguments end."
			: $"Expected {expected} at character {_at + 1}, not '{_json[_at]}'.";
		return null;
	}

	private string? FailString(string error)
	{
		_error = error;
		return null;
	}

	private string? ControlCharacter(int at) =>
		FailString($"The string has the control character {(int)_json[at]} at character {at + 1}, which JSON escapes.");

	private string? Unclosed() => FailString($"The string at character {_at + 1} has no closing quote.");
}
