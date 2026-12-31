using System.Globalization;
using System.Text;
using System.Text.Json;
using CsCheck;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>
/// <see cref="JsonReader"/>: the tree and the places it gives, the problems it finds, the texts it takes as
/// <see cref="JsonDocument"/> takes them, and the limits it keeps.
/// </summary>
public class JsonReaderTests
{
	private static readonly string[] Tokens =
	[
		"{", "}", "[", "]", ":", ",", "\"", "\\", "\\u", "\\n", "\\x", "00e9", "0", "1", "9", "-", ".", "e", "E", "+",
		"true", "false", "null", "tru", "nul", " ", "\t", "\n", "\r", "a", "é", "\u0001", "/", "\"a\"", "\"b\"",
		"\"\\uD83D\\uDE00\"",
	];

	[VerifyTest]
	public void GivesEveryKindWithItsPlace()
	{
		var json = "{\"s\": \"a\\tb\",\r\n \"n\": [2.50, -0, 1e400],\r \"b\": [true, false, null],\n \"o\": {}}";
		var root = Read(json);

		(root.Kind, root.Line, root.Column, root.Offset, root.Length).Should().Be((JsonKind.Object, 1, 1, 0, json.Length));
		root.Members.Select(m => (m.Key, m.Line, m.Column)).Should().Equal([("s", 1, 2), ("n", 2, 2), ("b", 3, 2), ("o", 4, 2)]);
		root.Members[1].Offset.Should().Be(json.IndexOf("\"n\"", StringComparison.Ordinal));

		var s = NotNull(root.Get("s"));
		(s.Kind, s.Text, s.Line, s.Column, s.Length).Should().Be((JsonKind.String, "a\tb", 1, 7, 6));

		var numbers = NotNull(root.Get("n")).Items;
		numbers.Select(n => (n.Kind, n.Text, n.Column)).Should().Equal([(JsonKind.Number, "2.50", 8), (JsonKind.Number, "-0", 14), (JsonKind.Number, "1e400", 18)]);
		numbers[0].Number.Should().Be(2.5);
		double.IsNegative(numbers[1].Number).Should().BeTrue();
		numbers[2].Number.Should().Be(double.PositiveInfinity);

		NotNull(root.Get("b")).Items.Select(n => (n.Kind, n.Boolean, n.Text, n.Line, n.Column, n.Length))
			.Should().Equal([(JsonKind.Boolean, true, null, 3, 8, 4), (JsonKind.Boolean, false, null, 3, 14, 5), (JsonKind.Null, false, null, 3, 21, 4)]);

		var empty = NotNull(root.Get("o"));
		(empty.Kind, empty.Members.Count, empty.Items.Count, empty.Line, empty.Column).Should().Be((JsonKind.Object, 0, 0, 4, 7));
	}

	[VerifyTest]
	public void StringsKeepEscapesAndLoneSurrogates()
	{
		Read("\"\\\"\\\\\\/\\b\\f\\n\\r\\t\\u00e9\\uD83D\\uDE00\"").Text.Should().Be("\"\\/\b\f\n\r\té😀");
		Read("\"\\ud800x\"").Text.Should().Be("\ud800x");
		Read("\"\udc00\"").Text.Should().Be("\udc00");
		Read("\"plain\"").Text.Should().Be("plain");
	}

	[VerifyTest]
	public void PlacesShiftByTheFirstLineAndColumn()
	{
		var problems = new List<JsonProblem>();
		var root = NotNull(JsonReader.Read("{\"a\": 1,\n \"a\": 2}", problems, firstLine: 5, firstColumn: 10));

		root.Members.Select(m => (m.Line, m.Column)).Should().Equal([(5, 11), (6, 2)]);
		NotNull(root.Get("a")).Text.Should().Be("2");
		problems.Select(problem => problem.Fields()).Should().Equal([(JsonProblemKind.DuplicateKey, "The key \"a\" repeats the key at line 5, column 11.", 10, 6, 2)]);

		JsonReader.Read("[1,\n 2", problems, firstLine: 5, firstColumn: 10).Should().BeNull();
		problems[^1].Fields().Should().Be((JsonProblemKind.Syntax, "Expected ',' or ']'.", 6, 6, 3));
	}

	[VerifyTest]
	[Row(3)]
	[Row(20)]
	public void KeepsEveryMemberInOrderAndFindsRepeatedKeys(int count)
	{
		var json = new StringBuilder("{");
		for (var i = 0; i < count; i++)
		{
			json.Append(CultureInfo.InvariantCulture, $"\"k{i}\": {i}, ");
		}

		json.Append("\"k1\": \"again\", \"k0\": [], \"k1\": null}");
		var problems = new List<JsonProblem>();
		var root = NotNull(JsonReader.Read(json.ToString(), problems));

		root.Members.Count.Should().Be(count + 3);
		root.Members[^3].Key.Should().Be("k1");
		root.Members[^2].Key.Should().Be("k0");
		NotNull(root.Get("k1")).Kind.Should().Be(JsonKind.Null);
		NotNull(root.Get("k0")).Kind.Should().Be(JsonKind.Array);
		root.Get("missing").Should().BeNull();
		problems.Select(p => (p.Kind, p.Message, p.Offset)).Should().Equal([
			(JsonProblemKind.DuplicateKey, "The key \"k1\" repeats the key at line 1, column 11.", root.Members[^3].Offset),
			(JsonProblemKind.DuplicateKey, "The key \"k0\" repeats the key at line 1, column 2.", root.Members[^2].Offset),
			(JsonProblemKind.DuplicateKey, "The key \"k1\" repeats the key at line 1, column 11.", root.Members[^1].Offset),
		]);
	}

	[VerifyTest]
	[Row("", "Expected a value, but the text ends.", 0)]
	[Row("  \n ", "Expected a value, but the text ends.", 4)]
	[Row("x", "Expected a value.", 0)]
	[Row("[tru]", "Expected a value.", 1)]
	[Row("[1,]", "Expected a value.", 3)]
	[Row("""{"a": 1,}""", "Expected a string key.", 8)]
	[Row("{a: 1}", "Expected a string key.", 1)]
	[Row("""{"a" 1}""", "Expected ':' after the key.", 5)]
	[Row("""{"a": }""", "Expected a value.", 6)]
	[Row("""{"a": 1 "b": 2}""", "Expected ',' or '}'.", 8)]
	[Row("""{"a": 1""", "Expected ',' or '}'.", 7)]
	[Row("""{"a": 1,""", "The object is not closed.", 8)]
	[Row("{", "The object is not closed.", 1)]
	[Row("[1 2]", "Expected ',' or ']'.", 3)]
	[Row("[1,", "The array is not closed.", 3)]
	[Row("[", "The array is not closed.", 1)]
	[Row("\"open", "The string is not closed.", 5)]
	[Row("\"open\\", "The string is not closed.", 6)]
	[Row("\"a\u0001\"", "A control character in a string must be escaped.", 2)]
	[Row("\"a\nb\"", "A control character in a string must be escaped.", 2)]
	[Row("""["\x"]""", "Invalid escape.", 3)]
	[Row("""["\u12"]""", "\\u must be followed by four hex digits.", 4)]
	[Row("""["\u12G4"]""", "\\u must be followed by four hex digits.", 4)]
	[Row("[-]", "Expected a digit.", 2)]
	[Row("[1.]", "Expected a digit.", 3)]
	[Row("[1e+]", "Expected a digit.", 4)]
	[Row("[.5]", "Expected a value.", 1)]
	[Row("[+1]", "Expected a value.", 1)]
	[Row("[01]", "Expected ',' or ']'.", 2)]
	[Row("""{"a": 1} extra""", "Unexpected text after the value.", 9)]
	[Row("[1] // c", "Unexpected text after the value.", 4)]
	[Row("\uFEFF[1]", "Expected a value.", 0)]
	public void ProblemsSayWhereTheTextStopsBeingJson(string json, string message, int offset)
	{
		var problems = new List<JsonProblem>();
		JsonReader.Read(json, problems).Should().BeNull();
		var (line, column) = TextPosition.Of(json, offset);
		problems.Select(problem => problem.Fields()).Should().Equal([(JsonProblemKind.Syntax, message, offset, line, column)]);

		var guard = ResourceGuard.Start(json, ResourceLimits.Default);
		JsonReader.Validate(json, guard, out var problem).Should().BeFalse();
		problem.Fields().Should().Be(problems[0].Fields());
	}

	[VerifyTest]
	public void TakesTextsOfJsonTokensAsJsonDocumentDoes() =>
		Gen.Int[0, Tokens.Length - 1].Array[1, 24].Sample(picks =>
		{
			var json = new StringBuilder();
			foreach (var pick in picks)
			{
				json.Append(Tokens[pick]);
			}

			AssertSame(json.ToString());
		}, iter: 100_000);

	[VerifyTest]
	public void ReadsJsonValuesAndTheirChangesAsJsonDocumentDoes() =>
		Gen.Select(Value(3), Gen.Int[0, 1_000], Gen.Char['\0', '\u007f']).Sample((json, at, change) =>
		{
			AssertSame(json);
			var changed = new StringBuilder(json);
			changed[at % json.Length] = change;
			AssertSame(changed.ToString());
		}, iter: 50_000);

	[VerifyTest]
	public void NestingDeeperThanTheLimitThrowsAtTheOpeningBracket()
	{
		var limits = new ResourceLimits { MaxRecursionDepth = 3 };
		Read("[[{\"a\": 1}]]", limits).Kind.Should().Be(JsonKind.Array);

		var exception = Throws<MermaidResourceLimitException>(() => JsonReader.Read("[[\n  {\"a\": [1]}]]", [], limits));
		(exception.LimitName, exception.ObservedValue).Should().Be((nameof(ResourceLimits.MaxRecursionDepth), 4L));
		(exception.Diagnostics[0].Line, exception.Diagnostics[0].Column).Should().Be((2, 9));

		var guard = ResourceGuard.Start("", limits);
		Throws<MermaidResourceLimitException>(() => JsonReader.Validate("[[[[]]]]", guard, out _));
	}

	[VerifyTest]
	public void DeepNestingThrowsBeforeTheStackOverflows()
	{
		var deep = new string('[', 100_000) + new string(']', 100_000);
		Throws<MermaidResourceLimitException>(() => JsonReader.Read(deep, []))
			.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
	}

	[VerifyTest]
	public void TextLongerThanTheLimitThrows() =>
		Throws<MermaidResourceLimitException>(() => JsonReader.Read("[1, 2, 3]", [], new ResourceLimits { MaxInputLength = 8 }))
			.LimitName.Should().Be(nameof(ResourceLimits.MaxInputLength));

	[VerifyTest]
	public void ACancelledCheckpointStopsTheRead()
	{
		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		var checkpoint = Checkpoint.Start(ResourceLimits.Default, cancelled.Token);

		Throws<OperationCanceledException>(() => JsonReader.Read("[1]", [], checkpoint: checkpoint));
		Throws<OperationCanceledException>(() => JsonReader.Read("{\"a\": 1}", [], checkpoint: checkpoint));
	}

	[VerifyTest]
	public void ReadsAnOpenApiSpecOfTenThousandLinesUnderTheDefaultLimits()
	{
		var spec = OpenApiJson.Spec(10_000);
		var root = Read(spec);

		spec.Length.Should().BeLessThan(ResourceLimits.Default.MaxInputLength);
		NotNull(root.Get("openapi")).Text.Should().Be("3.1.0");
		var schemas = NotNull(NotNull(root.Get("components")).Get("schemas")).Members;
		var last = schemas[^1].Value;
		last.Line.Should().BeGreaterThan(9_900);
		spec.AsSpan(last.Offset, last.Length).ToString().Should().Be(JsonDocument.Parse(spec).RootElement
			.GetProperty("components").GetProperty("schemas").GetProperty(schemas[^1].Key).GetRawText());
	}

	private static JsonNode Read(string json, ResourceLimits? limits = null)
	{
		var problems = new List<JsonProblem>();
		var root = JsonReader.Read(json, problems, limits);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Select(problem => problem.Fields()))}");
		return NotNull(root);
	}

	/// <summary>Holds the reader to <see cref="JsonDocument"/>: the same texts taken and the same values.</summary>
	private static void AssertSame(string json)
	{
		// JsonDocument refuses a text with a lone surrogate, which JSON.parse and the reader take in a string, so the text
		// with each one replaced by a letter stands in for it.
		var replaced = WithoutLoneSurrogates(json);
		if (replaced != json)
		{
			var originalProblems = new List<JsonProblem>();
			var replacedProblems = new List<JsonProblem>();
			(JsonReader.Read(json, originalProblems) is null).Should().Be(JsonReader.Read(replaced, replacedProblems) is null, json);
			originalProblems.Select(problem => problem.Fields()).Should().Equal(replacedProblems.Select(problem => problem.Fields()), json);
			json = replaced;
		}

		// GetString refuses an escaped lone surrogate, which both readers take, so such a text compares only as taken.
		const string Taken = "taken";
		string? expected;
		try
		{
			using var document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 64 });
			try
			{
				expected = Dump(document.RootElement);
			}
			catch (InvalidOperationException)
			{
				expected = Taken;
			}
		}
		catch (JsonException)
		{
			expected = null;
		}

		var problems = new List<JsonProblem>();
		var root = JsonReader.Read(json, problems);
		var actual = root is null ? null : expected == Taken ? Taken : Dump(root);
		actual.Should().Be(expected, json);

		var guard = ResourceGuard.Start(json, ResourceLimits.Default);
		JsonReader.Validate(json, guard, out var problem).Should().Be(root is not null, json);
		if (root is null)
		{
			problem.Fields().Should().Be(problems[^1].Fields(), json);
		}
	}

	private static string WithoutLoneSurrogates(string text)
	{
		var chars = text.ToCharArray();
		for (var i = 0; i < chars.Length; i++)
		{
			if (char.IsHighSurrogate(chars[i]) && i + 1 < chars.Length && char.IsLowSurrogate(chars[i + 1]))
			{
				i++;
			}
			else if (char.IsSurrogate(chars[i]))
			{
				chars[i] = 'a';
			}
		}

		return new string(chars);
	}

	private static string Dump(JsonElement element) => element.ValueKind switch
	{
		JsonValueKind.Object => "{" + string.Concat(element.EnumerateObject().Select(p => Quote(p.Name) + ":" + Dump(p.Value) + ",")) + "}",
		JsonValueKind.Array => "[" + string.Concat(element.EnumerateArray().Select(i => Dump(i) + ",")) + "]",
		JsonValueKind.String => Quote(element.GetString()!),
		_ => element.GetRawText(),
	};

	private static string Dump(JsonNode node) => node.Kind switch
	{
		JsonKind.Object => "{" + string.Concat(node.Members.Select(m => Quote(m.Key) + ":" + Dump(m.Value) + ",")) + "}",
		JsonKind.Array => "[" + string.Concat(node.Items.Select(i => Dump(i) + ",")) + "]",
		JsonKind.String => Quote(node.Text!),
		JsonKind.Number => node.Text!,
		JsonKind.Boolean => node.Boolean ? "true" : "false",
		_ => "null",
	};

	private static string Quote(string text)
	{
		var quoted = new StringBuilder("\"");
		foreach (var c in text)
		{
			quoted.Append(c is >= ' ' and <= '~' ? c.ToString() : $"\\u{(int)c:x4}");
		}

		return quoted.Append('"').ToString();
	}

	private static Gen<string> Value(int depth)
	{
		var space = Gen.OneOf("", " ", "\n", "\t ", "\r\n", "\r");
		var number = Gen.OneOf(
			Gen.Double.Where(double.IsFinite).Select(d => d.ToString("R", CultureInfo.InvariantCulture)),
			Gen.Int.Select(i => i.ToString(CultureInfo.InvariantCulture)),
			Gen.Select(Gen.Int[-999, 999], Gen.Int[0, 999], Gen.Int[-400, 400]).Select((a, b, e) => $"{a}.{b}e{e}"));
		var text = Gen.OneOf("", "a", "é", "\\n", "\\\"", "\\u00e9", "\\uD83D\\uDE00", "😀", "x y", "\\/", "\\\\").Array[0, 4]
			.Select(parts => "\"" + string.Concat(parts) + "\"");
		var scalar = Gen.OneOf(number, text, Gen.OneOf("true", "false", "null"));
		if (depth == 0)
		{
			return scalar;
		}

		var inner = Value(depth - 1);
		var array = Gen.Select(space, inner.Array[0, 4]).Select((s, items) => "[" + s + string.Join("," + s, items) + s + "]");
		var entry = Gen.Select(text, space, inner).Select((k, s, v) => k + s + ":" + s + v);
		var obj = Gen.Select(space, entry.Array[0, 4]).Select((s, entries) => "{" + s + string.Join("," + s, entries) + s + "}");
		return Gen.Frequency<string>((3, scalar), (2, array), (2, obj));
	}
}

/// <summary>An OpenAPI 3.1 spec in JSON, written with two spaces of indent as a spec file usually is.</summary>
internal static class OpenApiJson
{
	/// <summary>A spec of at least <paramref name="lines"/> lines, with a path and a schema for each resource.</summary>
	public static string Spec(int lines)
	{
		var resources = 1;
		while (true)
		{
			var spec = Spec(resources, out var count);
			if (count >= lines)
			{
				return spec;
			}

			resources = Math.Max(resources + 1, resources * lines / count);
		}
	}

	private static string Spec(int resources, out int lines)
	{
		var buffer = new MemoryStream();
		using (var json = new Utf8JsonWriter(buffer, new JsonWriterOptions { Indented = true }))
		{
			json.WriteStartObject();
			json.WriteString("openapi", "3.1.0");
			json.WriteStartObject("info");
			json.WriteString("title", "Plans");
			json.WriteString("version", "1.0.0");
			json.WriteEndObject();
			json.WriteStartObject("paths");
			for (var i = 0; i < resources; i++)
			{
				json.WriteStartObject($"/resources{i}/{{id}}");
				Operation(json, i, "get", "Read");
				Operation(json, i, "put", "Replace");
				json.WriteEndObject();
			}

			json.WriteEndObject();
			json.WriteStartObject("components");
			json.WriteStartObject("schemas");
			for (var i = 0; i < resources; i++)
			{
				json.WriteStartObject($"Resource{i}");
				json.WriteString("type", "object");
				json.WriteStartArray("required");
				json.WriteStringValue("id");
				json.WriteStringValue("name");
				json.WriteEndArray();
				json.WriteStartObject("properties");
				Property(json, "id", "string", "uuid");
				Property(json, "name", "string", null);
				Property(json, "count", "integer", "int32");
				Property(json, "ratio", "number", "double");
				json.WriteStartObject("tags");
				json.WriteString("type", "array");
				json.WriteStartObject("items");
				json.WriteString("type", "string");
				json.WriteEndObject();
				json.WriteEndObject();
				json.WriteEndObject();
				json.WriteEndObject();
			}

			json.WriteEndObject();
			json.WriteEndObject();
			json.WriteEndObject();
		}

		var text = Encoding.UTF8.GetString(buffer.ToArray());
		lines = text.Count(c => c == '\n') + 1;
		return text;
	}

	private static void Operation(Utf8JsonWriter json, int resource, string method, string verb)
	{
		json.WriteStartObject(method);
		json.WriteString("summary", $"{verb} resource {resource}");
		json.WriteString("operationId", $"{method}Resource{resource}");
		json.WriteStartArray("parameters");
		json.WriteStartObject();
		json.WriteString("name", "id");
		json.WriteString("in", "path");
		json.WriteBoolean("required", true);
		json.WriteStartObject("schema");
		json.WriteString("type", "string");
		json.WriteEndObject();
		json.WriteEndObject();
		json.WriteEndArray();
		json.WriteStartObject("responses");
		json.WriteStartObject("200");
		json.WriteString("description", "The resource, with \"quotes\" and a tab\tin it.");
		json.WriteStartObject("content");
		json.WriteStartObject("application/json");
		json.WriteStartObject("schema");
		json.WriteString("$ref", $"#/components/schemas/Resource{resource}");
		json.WriteEndObject();
		json.WriteEndObject();
		json.WriteEndObject();
		json.WriteEndObject();
		json.WriteStartObject("404");
		json.WriteString("description", "No resource has the id.");
		json.WriteEndObject();
		json.WriteEndObject();
		json.WriteEndObject();
	}

	private static void Property(Utf8JsonWriter json, string name, string type, string? format)
	{
		json.WriteStartObject(name);
		json.WriteString("type", type);
		if (format is not null)
		{
			json.WriteString("format", format);
		}

		json.WriteEndObject();
	}
}
