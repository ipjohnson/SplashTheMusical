using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using CsCheck;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>
/// <see cref="DirectiveJson"/> held to what <see cref="DirectiveReader"/> read with <see cref="Utf8JsonReader"/> before:
/// the same texts taken, the same values, and the same depth that throws.
/// </summary>
public class DirectiveJsonTests
{
	private static readonly string[] Tokens =
	[
		"{", "}", "[", "]", ":", ",", "\"", "'", "\\", "\\u", "\\n", "\\'", "\\x", "D800", "DC00", "00e9", "0", "1", "9", "-",
		".", "e", "E", "+", "true", "false", "null", "tru", "nul", " ", "\t", "\n", "\r", "a", "é", "\uD83D", "\uDE00",
		"\u0001", " ", "/", "x", "\"a\"", "'b'", "\"\\uD83D\\uDE00\"",
	];

	[VerifyTest]
	[Row("""{"theme": "dark", "flowchart": {"curve": "basis", "padding": 8.5}}""")]
	[Row("{ 'theme': 'forest', 'list': [1, true, null] }")]
	[Row("""{"a": 1, "b": 2, "a": 3}""")]
	[Row("[1e400, -1e400, -0, 0.1, 1E+2, 2e-3, 123456789012345678901234567890]")]
	[Row("""["é\n\t\/\\\"", "😀", "é😀"]""")]
	[Row("\"\uD83D\"")]
	[Row("\"\uDE00x\uD83D\"")]
	[Row("-5")]
	[Row(" \t\n\r[ ]\r\n")]
	[Row("{}")]
	[Row("""{"a": 1,}""")]
	[Row("[1,]")]
	[Row("[01]")]
	[Row("[1.]")]
	[Row("[.5]")]
	[Row("[+1]")]
	[Row("[1e]")]
	[Row("[-]")]
	[Row("[1x]")]
	[Row("[truex]")]
	[Row("[tru]")]
	[Row("""{"a" 1}""")]
	[Row("""{a: 1}""")]
	[Row("""{"a": }""")]
	[Row("""{"a": 1""")]
	[Row("[1 2]")]
	[Row("""{"a": 1} extra""")]
	[Row("""{"title": "it's"}""")]
	[Row("\"a\u0001\"")]
	[Row("""["\x"]""")]
	[Row("""["\u12"]""")]
	[Row("""["\ud800"]""")]
	[Row("""["\udc00"]""")]
	[Row("""["\ud800A"]""")]
	[Row("""["\ud800x"]""")]
	[Row("[1] // comment")]
	[Row("[1 /* c */]")]
	[Row("\"open")]
	[Row(" [1]")]
	public void ReadsAsUtf8JsonReaderDid(string json) => AssertSame(json, 64);

	[VerifyTest]
	public void ReadsTextsOfJsonTokensAsUtf8JsonReaderDid() =>
		Gen.Int[0, Tokens.Length - 1].Array[1, 24].Sample(picks =>
		{
			var json = new StringBuilder();
			foreach (var pick in picks)
			{
				json.Append(Tokens[pick]);
			}

			AssertSame(json.ToString(), 64);
		}, iter: 100_000);

	[VerifyTest]
	public void ReadsJsonValuesAndTheirChangesAsUtf8JsonReaderDid() =>
		Gen.Select(Value(3), Gen.Int[0, 1_000], Gen.Char['\0', '\u007f']).Sample((json, at, change) =>
		{
			AssertSame(json, 64);
			AssertSame(json, 2);
			var changed = new StringBuilder(json);
			changed[at % json.Length] = change;
			AssertSame(changed.ToString(), 64);
		}, iter: 50_000);

	[VerifyTest]
	public void AnErrorSaysWhereTheTextGoesWrong()
	{
		DirectiveJson.TryRead("""{"a": 1,}""", 64, 1, 1, out var value, out var error).Should().BeFalse();
		value.Should().BeNull();
		error.Should().Be("Expected '\"' to start a property name at character 9, not '}'.");

		DirectiveJson.TryRead("[1", 64, 1, 1, out _, out error).Should().BeFalse();
		error.Should().Be("Expected ',' or ']' after an item, but the arguments end.");
	}

	// The reader as DirectiveReader had it, over the UTF-8 of the text with every ' replaced.
	private static (string? Value, string? Throws) Reference(string json, int maxDepth)
	{
		var rented = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(json.Length));
		try
		{
			var utf8 = rented.AsSpan(0, Encoding.UTF8.GetBytes(json, rented));
			utf8.Replace((byte)'\'', (byte)'"');
			var reader = new Utf8JsonReader(utf8, new JsonReaderOptions { MaxDepth = maxDepth + 1 });
			reader.Read();
			var value = ReadValue(ref reader, 0, maxDepth);
			reader.Read();
			return (ValueJson.Write(value), null);
		}
		catch (Exception exception) when (exception is JsonException or InvalidOperationException)
		{
			return (null, null);
		}
		catch (MermaidResourceLimitException exception)
		{
			return (null, exception.LimitName);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(rented);
		}
	}

	private static MermaidValue ReadValue(ref Utf8JsonReader reader, int depth, int maxDepth)
	{
		switch (reader.TokenType)
		{
			case JsonTokenType.StartObject:
				Enter(depth + 1, maxDepth);
				var entries = new OrderedDictionary<string, MermaidValue>();
				while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
				{
					var key = reader.GetString()!;
					reader.Read();
					entries[key] = ReadValue(ref reader, depth + 1, maxDepth);
				}

				return MermaidValue.FromEntries(entries);
			case JsonTokenType.StartArray:
				Enter(depth + 1, maxDepth);
				var items = new List<MermaidValue>();
				while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
				{
					items.Add(ReadValue(ref reader, depth + 1, maxDepth));
				}

				return MermaidValue.FromItems(items);
			case JsonTokenType.String:
				return MermaidValue.FromString(reader.GetString()!);
			case JsonTokenType.Number:
				return MermaidValue.FromNumber(
					reader.TryGetDouble(out var number)
						? number
						: double.Parse(reader.ValueSpan, NumberStyles.Float, CultureInfo.InvariantCulture));
			case JsonTokenType.True:
				return MermaidValue.True;
			case JsonTokenType.False:
				return MermaidValue.False;
			default:
				return MermaidValue.Null;
		}
	}

	private static void Enter(int depth, int maxDepth)
	{
		if (depth > maxDepth)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), depth, maxDepth, 1, 1);
		}
	}

	private static void AssertSame(string json, int maxDepth)
	{
		var expected = Reference(json, maxDepth);
		(string? Value, string? Throws) actual;
		try
		{
			actual = DirectiveJson.TryRead(json, maxDepth, 1, 1, out var value, out var error)
				? (ValueJson.Write(value!), null)
				: (null, null);
			if (actual.Value is null)
			{
				error.Should().NotBeNullOrEmpty(json);
			}
		}
		catch (MermaidResourceLimitException exception)
		{
			actual = (null, exception.LimitName);
		}

		actual.Should().Be(expected, $"the text {Escaped(json)}");
	}

	private static string Escaped(string text)
	{
		var builder = new StringBuilder();
		foreach (var c in text)
		{
			builder.Append(c is >= ' ' and < '\u007f' ? c.ToString() : $"\\u{(int)c:x4}");
		}

		return builder.ToString();
	}

	// JSON of nested values, with white space and either quote, whose numbers and strings take the forms JSON has.
	private static Gen<string> Value(int depth)
	{
		var space = Gen.OneOf("", " ", "\n", "\t ", "\r\n");
		var quote = Gen.OneOf("\"", "'");
		var number = Gen.OneOf(
			Gen.Double.Where(double.IsFinite).Select(d => d.ToString("R", CultureInfo.InvariantCulture)),
			Gen.Int.Select(i => i.ToString(CultureInfo.InvariantCulture)),
			Gen.Select(Gen.Int[-999, 999], Gen.Int[0, 999], Gen.Int[-400, 400]).Select((a, b, e) => $"{a}.{b}e{e}"));
		var text = Gen.OneOf("", "a", "é", "\\n", "\\\"", "\\u00e9", "\\uD83D\\uDE00", "😀", "x y", "\\/", "\\\\").Array[0, 4]
			.Select(parts => string.Concat(parts));
		var scalar = Gen.OneOf(
			number,
			Gen.Select(quote, text).Select((q, t) => q + t + q),
			Gen.OneOf("true", "false", "null"));
		if (depth == 0)
		{
			return scalar;
		}

		var inner = Value(depth - 1);
		var array = Gen.Select(space, inner.Array[0, 4]).Select((s, items) => "[" + s + string.Join("," + s, items) + s + "]");
		var entry = Gen.Select(quote, text, space, inner).Select((q, k, s, v) => q + k + q + s + ":" + s + v);
		var obj = Gen.Select(space, entry.Array[0, 4]).Select((s, entries) => "{" + s + string.Join("," + s, entries) + s + "}");
		return Gen.Frequency<string>((3, scalar), (2, array), (2, obj));
	}
}
