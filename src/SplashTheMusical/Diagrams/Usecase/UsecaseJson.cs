using System.Buffers;
using System.Globalization;
using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The JSON object of a <c>json</c> statement, as <c>usecaseJson.ts</c> reads it with <c>JSON.parse</c> and as
/// <c>flattenJsonRows</c> of <c>usecaseDb.ts</c> turns it into table rows. A key that repeats keeps the place it first
/// had and the value it last had, which is what <c>PropertyOrderCollector</c> and <c>JSON.parse</c> give together.
/// </summary>
internal static class UsecaseJson
{
	private static readonly SearchValues<char> HexDigits = SearchValues.Create("0123456789ABCDEFabcdef");

	/// <summary>A row of the table: the key's path, and the value as JavaScript's <c>String</c> writes it.</summary>
	public readonly record struct Row(string Key, string Value);

	/// <summary>
	/// The problem <c>JSON.parse</c> has with <paramref name="json"/>, or <c>null</c>. A value nested deeper than
	/// <see cref="ResourceLimits.MaxRecursionDepth"/> throws <see cref="MermaidResourceLimitException"/>.
	/// </summary>
	public static string? Check(ReadOnlySpan<char> json, in ResourceGuard guard)
	{
		var reader = new Reader(json, guard, build: false);
		return reader.ReadDocument(out _) ? null : $"Invalid JSON at position {reader.At}";
	}

	/// <summary>The rows of <paramref name="json"/>, which <see cref="Check"/> accepts.</summary>
	public static List<Row> Rows(string json)
	{
		var reader = new Reader(json, ResourceGuard.Start(json, ResourceLimits.Unlimited), build: true);
		if (!reader.ReadDocument(out var value))
		{
			throw new InvalidOperationException("The JSON of a usecase json statement is invalid.");
		}

		var rows = new List<Row>();
		Visit(value!, "", rows);
		return rows;
	}

	private static void Visit(object? value, string path, List<Row> rows)
	{
		switch (value)
		{
			case JsonArray array when array.Items.Count == 0:
				rows.Add(new Row(path, "[]"));
				return;
			case JsonArray array when array.Items.TrueForAll(item => item is not JsonArray and not JsonObject):
				for (var i = 0; i < array.Items.Count; i++)
				{
					rows.Add(new Row(i == 0 ? path : "", Display(array.Items[i])));
				}

				return;
			case JsonArray array:
				for (var i = 0; i < array.Items.Count; i++)
				{
					Visit(array.Items[i], string.Create(CultureInfo.InvariantCulture, $"{path}[{i}]"), rows);
				}

				return;
			case JsonObject json when json.Members.Count == 0:
				rows.Add(new Row(path, "{}"));
				return;
			case JsonObject json:
				// A key that repeats keeps its first place and takes its last value.
				var members = json.Members;
				var visited = new HashSet<string>(StringComparer.Ordinal);
				foreach (var pair in members)
				{
					var key = pair.Key;
					if (visited.Add(key))
					{
						var last = members.FindLastIndex(m => m.Key == key);
						Visit(last == -1 ? null : members[last].Value, path.Length > 0 ? $"{path}.{key}" : key, rows);
					}
				}

				return;
			default:
				rows.Add(new Row(path, Display(value)));
				return;
		}
	}

	/// <summary><c>displayJsonScalar</c>.</summary>
	private static string Display(object? value) => value switch
	{
		null => "null",
		bool flag => flag ? "true" : "false",
		double number => JsNumber.ToString(number),
		_ => (string)value,
	};

	/// <summary>A JSON array, its values in order.</summary>
	private sealed class JsonArray
	{
		public List<object?> Items { get; } = [];
	}

	/// <summary>A JSON object, its members in the order the text gives them, a key that repeats included.</summary>
	private sealed class JsonObject
	{
		public List<KeyValuePair<string, object?>> Members { get; } = [];
	}

	/// <summary>
	/// ECMAScript's JSON grammar, as <c>PropertyOrderCollector</c> walks it: an object is a <see cref="JsonObject"/>
	/// and an array a <see cref="JsonArray"/>.
	/// </summary>
	private ref struct Reader(ReadOnlySpan<char> text, ResourceGuard guard, bool build)
	{
		private readonly ReadOnlySpan<char> _text = text;
		private readonly ResourceGuard _guard = guard;
		private readonly bool _build = build;
		private int _depth;

		public int At { get; private set; }

		public bool ReadDocument(out object? value)
		{
			SkipSpace();
			if (!ReadValue(out value))
			{
				return false;
			}

			SkipSpace();
			return At == _text.Length;
		}

		private bool ReadValue(out object? value)
		{
			value = null;
			SkipSpace();
			if (At >= _text.Length)
			{
				return false;
			}

			switch (_text[At])
			{
				case '{' or '[':
					{
						_depth++;
						var cursor = new SourceCursor(_text);
						cursor.Advance(At);
						_guard.Depth(_depth, cursor);
						var ok = _text[At] == '{' ? ReadObject(out value) : ReadArray(out value);
						_depth--;
						return ok;
					}

				case '"':
					{
						var ok = ReadString(out var text);
						value = text;
						return ok;
					}

				case 't':
					value = true;
					return Literal("true");
				case 'f':
					value = false;
					return Literal("false");
				case 'n':
					return Literal("null");
				case '-' or (>= '0' and <= '9'):
					return ReadNumber(out value);
				default:
					return false;
			}
		}

		private bool ReadObject(out object? value)
		{
			At++;
			var json = _build ? new JsonObject() : null;
			var members = json?.Members;
			value = json;
			SkipSpace();
			if (At < _text.Length && _text[At] == '}')
			{
				At++;
				return true;
			}

			while (At < _text.Length)
			{
				if (_text[At] != '"' || !ReadString(out var key))
				{
					return false;
				}

				SkipSpace();
				if (At >= _text.Length || _text[At] != ':')
				{
					return false;
				}

				At++;
				if (!ReadValue(out var member))
				{
					return false;
				}

				members?.Add(new(key!, member));

				SkipSpace();
				if (At < _text.Length && _text[At] == '}')
				{
					At++;
					return true;
				}

				if (At >= _text.Length || _text[At] != ',')
				{
					return false;
				}

				At++;
				SkipSpace();
			}

			return false;
		}

		private bool ReadArray(out object? value)
		{
			At++;
			var array = _build ? new JsonArray() : null;
			var items = array?.Items;
			value = array;
			SkipSpace();
			if (At < _text.Length && _text[At] == ']')
			{
				At++;
				return true;
			}

			while (At < _text.Length)
			{
				if (!ReadValue(out var item))
				{
					return false;
				}

				items?.Add(item);
				SkipSpace();
				if (At < _text.Length && _text[At] == ']')
				{
					At++;
					return true;
				}

				if (At >= _text.Length || _text[At] != ',')
				{
					return false;
				}

				At++;
				SkipSpace();
			}

			return false;
		}

		private bool ReadString(out string? value)
		{
			value = null;
			At++;
			var builder = _build ? new StringBuilder() : null;
			while (At < _text.Length)
			{
				var c = _text[At++];
				if (c == '"')
				{
					value = builder?.ToString();
					return true;
				}

				if (c < ' ')
				{
					At--;
					return false;
				}

				if (c != '\\')
				{
					builder?.Append(c);
					continue;
				}

				if (At >= _text.Length)
				{
					return false;
				}

				var escape = _text[At++];
				switch (escape)
				{
					case '"' or '\\' or '/':
						builder?.Append(escape);
						break;
					case 'b':
						builder?.Append('\b');
						break;
					case 'f':
						builder?.Append('\f');
						break;
					case 'n':
						builder?.Append('\n');
						break;
					case 'r':
						builder?.Append('\r');
						break;
					case 't':
						builder?.Append('\t');
						break;
					case 'u':
						{
							if (At + 4 > _text.Length || _text.Slice(At, 4).ContainsAnyExcept(HexDigits))
							{
								return false;
							}

							builder?.Append((char)ushort.Parse(_text.Slice(At, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture));
							At += 4;
							break;
						}

					default:
						At--;
						return false;
				}
			}

			return false;
		}

		private bool Literal(string literal)
		{
			if (!_text[At..].StartsWith(literal, StringComparison.Ordinal))
			{
				return false;
			}

			At += literal.Length;
			return true;
		}

		private bool ReadNumber(out object? value)
		{
			value = null;
			var start = At;
			if (_text[At] == '-')
			{
				At++;
			}

			if (At < _text.Length && _text[At] == '0')
			{
				At++;
			}
			else if (At < _text.Length && _text[At] is >= '1' and <= '9')
			{
				Digits();
			}
			else
			{
				return false;
			}

			if (At < _text.Length && _text[At] == '.')
			{
				At++;
				if (!Digits())
				{
					return false;
				}
			}

			if (At < _text.Length && _text[At] is 'e' or 'E')
			{
				At++;
				if (At < _text.Length && _text[At] is '+' or '-')
				{
					At++;
				}

				if (!Digits())
				{
					return false;
				}
			}

			if (_build)
			{
				value = double.Parse(_text[start..At], NumberStyles.Float, CultureInfo.InvariantCulture);
			}

			return true;
		}

		private bool Digits()
		{
			var start = At;
			while (At < _text.Length && char.IsAsciiDigit(_text[At]))
			{
				At++;
			}

			return At > start;
		}

		private void SkipSpace()
		{
			while (At < _text.Length && _text[At] is ' ' or '\t' or '\n' or '\r')
			{
				At++;
			}
		}
	}
}
