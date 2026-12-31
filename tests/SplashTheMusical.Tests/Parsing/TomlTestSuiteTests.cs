using System.Globalization;
using System.Text;
using System.Text.Json;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

/// <summary>
/// Runs the TOML 1.0 cases of toml-test, which <c>mise run toml-test-fixture</c> writes to Fixtures/TomlTest. A valid
/// case must read to the tree of its JSON file, compared as toml-test's runner compares them. An invalid case must give
/// a problem. The cases are bytes, and <see cref="TomlReader"/> reads text, so a case is decoded as UTF-8 that refuses
/// bytes outside UTF-8, and the decoder's refusal is an invalid case's problem. Fixtures/toml-test-failures.txt lists
/// the cases the reader cannot pass yet, and the tests fail on a case that fails without its line or passes with one.
/// </summary>
public class TomlTestSuiteTests
{
	private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Fixtures", "TomlTest");

	private static readonly string FailuresFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "toml-test-failures.txt");

	private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	[VerifyTest]
	public void ValidCasesReadToTheirJson() => CheckAgainstTheList("valid/", ValidProblem);

	[VerifyTest]
	public void InvalidCasesGiveAProblem() => CheckAgainstTheList("invalid/", InvalidProblem);

	[VerifyTest]
	public void TheListNamesOnlyCasesOfTheFixture()
	{
		var cases = Cases("valid/").Concat(Cases("invalid/")).ToHashSet();
		var unknown = KnownFailures().Keys.Where(name => !cases.Contains(name)).ToList();
		unknown.Should().BeEmpty($"{string.Join('\n', unknown)}");
	}

	[VerifyTest]
	public void TheFixtureHoldsBothKindsOfCase()
	{
		Cases("valid/").Should().NotBeEmpty();
		Cases("invalid/").Should().NotBeEmpty();
	}

	private static void CheckAgainstTheList(string prefix, Func<string, string?> problemOf)
	{
		var known = KnownFailures();
		var problems = new List<string>();
		foreach (var name in Cases(prefix))
		{
			var problem = problemOf(name);
			if (problem is not null && !known.ContainsKey(name))
			{
				problems.Add($"{name}: {problem}");
			}
			else if (problem is null && known.TryGetValue(name, out var cause))
			{
				problems.Add($"{name} passes, so remove it from toml-test-failures.txt, where its cause is '{cause}'.");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>The names of the cases under <paramref name="prefix"/>, such as <c>valid/array/array</c>, from the fixture's list.</summary>
	private static List<string> Cases(string prefix) =>
		File.ReadAllLines(Path.Combine(Folder, "files-toml-1.0.0"))
			.Where(line => line.StartsWith(prefix, StringComparison.Ordinal) && line.EndsWith(".toml", StringComparison.Ordinal))
			.Select(line => line[..^".toml".Length])
			.ToList();

	/// <summary>
	/// The cases of toml-test-failures.txt with their causes. A line that starts with <c>#</c> is a comment, a line with a
	/// space is the cause and issue of the cases under it, and any other line is a case.
	/// </summary>
	private static Dictionary<string, string> KnownFailures()
	{
		var failures = new Dictionary<string, string>(StringComparer.Ordinal);
		string? cause = null;
		foreach (var line in File.ReadAllLines(FailuresFile))
		{
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			if (line.Contains(' ', StringComparison.Ordinal))
			{
				cause = line;
				continue;
			}

			failures.Add(line, cause ?? throw new InvalidOperationException($"The case {line} has no cause line above it."));
		}

		return failures;
	}

	private static string? ValidProblem(string name)
	{
		var text = Decode(name, out var decodeProblem);
		if (text is null)
		{
			return decodeProblem;
		}

		var diagnostics = new List<MermaidDiagnostic>();
		var root = TomlReader.Read(text, diagnostics);
		if (root is null)
		{
			return $"the reader refused it: {string.Join("; ", diagnostics)}";
		}

		using var json = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Folder, name + ".json")));
		return Compare(json.RootElement, root, "");
	}

	private static string? InvalidProblem(string name)
	{
		var text = Decode(name, out _);
		if (text is null)
		{
			return null;
		}

		var diagnostics = new List<MermaidDiagnostic>();
		try
		{
			if (TomlReader.Read(text, diagnostics) is not null)
			{
				return "the reader read it without a problem";
			}
		}
		catch (MermaidResourceLimitException)
		{
			return null;
		}

		return diagnostics.Count > 0 ? null : "the reader returned no tree and no problem";
	}

	private static string? Decode(string name, out string? problem)
	{
		problem = null;
		try
		{
			return StrictUtf8.GetString(File.ReadAllBytes(Path.Combine(Folder, name + ".toml")));
		}
		catch (DecoderFallbackException e)
		{
			problem = $"the bytes are not UTF-8: {e.Message}";
			return null;
		}
	}

	/// <summary>Compares a value with toml-test's JSON of it, and returns the first difference with its key path.</summary>
	private static string? Compare(JsonElement expected, TomlValue actual, string path)
	{
		if (expected.ValueKind == JsonValueKind.Array)
		{
			if (actual.Kind != TomlValueKind.Array)
			{
				return $"{path}: expected an array, read {actual.TypeName}";
			}

			var length = expected.GetArrayLength();
			if (length != actual.Items.Count)
			{
				return $"{path}: expected {length} items, read {actual.Items.Count}";
			}

			for (var i = 0; i < length; i++)
			{
				var problem = Compare(expected[i], actual.Items[i], $"{path}[{i}]");
				if (problem is not null)
				{
					return problem;
				}
			}

			return null;
		}

		if (IsScalar(expected))
		{
			return CompareScalar(expected.GetProperty("type").GetString()!, expected.GetProperty("value").GetString()!, actual, path);
		}

		if (actual.Kind != TomlValueKind.Table)
		{
			return $"{path}: expected a table, read {actual.TypeName}";
		}

		var keys = expected.EnumerateObject().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
		var extra = actual.Entries.Keys.Where(key => !keys.Contains(key)).ToList();
		if (extra.Count > 0)
		{
			return $"{path}: read keys the JSON does not have: {string.Join(", ", extra)}";
		}

		foreach (var property in expected.EnumerateObject())
		{
			var item = actual[property.Name];
			if (item is null)
			{
				return $"{path}: the key '{property.Name}' is missing";
			}

			var problem = Compare(property.Value, item, path.Length == 0 ? property.Name : $"{path}.{property.Name}");
			if (problem is not null)
			{
				return problem;
			}
		}

		return null;
	}

	/// <summary>Whether a JSON object is toml-test's form of a scalar, <c>{"type": ..., "value": ...}</c>, and not a table.</summary>
	private static bool IsScalar(JsonElement element) =>
		element.ValueKind == JsonValueKind.Object
		&& element.EnumerateObject().Count() == 2
		&& element.TryGetProperty("type", out var type) && type.ValueKind == JsonValueKind.String
		&& element.TryGetProperty("value", out var value) && value.ValueKind == JsonValueKind.String;

	private static string? CompareScalar(string type, string value, TomlValue actual, string path)
	{
		var actualType = actual.Kind switch
		{
			TomlValueKind.String => "string",
			TomlValueKind.Integer => "integer",
			TomlValueKind.Float => "float",
			TomlValueKind.Boolean => "bool",
			TomlValueKind.OffsetDateTime => "datetime",
			TomlValueKind.LocalDateTime => "datetime-local",
			TomlValueKind.LocalDate => "date-local",
			TomlValueKind.LocalTime => "time-local",
			_ => actual.TypeName,
		};
		if (actualType != type)
		{
			return $"{path}: expected {type}, read {actualType}";
		}

		var same = actual.Kind switch
		{
			TomlValueKind.String => actual.Text == value,
			TomlValueKind.Integer => actual.Integer == long.Parse(value, CultureInfo.InvariantCulture),
			TomlValueKind.Float => SameFloat(value, actual.Float),
			TomlValueKind.Boolean => (actual.Boolean ? "true" : "false") == value,
			_ => SameDateTime(actual.Kind, value, actual.DateTime),
		};
		return same ? null : $"{path}: expected {type} '{value}', read '{Describe(actual)}'";
	}

	/// <summary>As toml-test compares floats: NaN equals NaN whatever its sign, and other values compare as numbers, so -0 equals 0.</summary>
	private static bool SameFloat(string expected, double actual)
	{
		var text = expected.ToLowerInvariant().TrimStart('+', '-');
		if (text == "nan")
		{
			return double.IsNaN(actual);
		}

		var number = expected.ToLowerInvariant() switch
		{
			"inf" or "+inf" => double.PositiveInfinity,
			"-inf" => double.NegativeInfinity,
			_ => double.Parse(expected, NumberStyles.Float, CultureInfo.InvariantCulture),
		};
		return number == actual;
	}

	/// <summary>As toml-test compares dates and times: an offset date-time by its instant, and the local kinds by their fields.</summary>
	private static bool SameDateTime(TomlValueKind kind, string expected, TomlDateTime actual)
	{
		var parsed = ParseDateTime(expected);
		return kind == TomlValueKind.OffsetDateTime
			? Instant(parsed) == Instant(actual)
			: parsed.Fields() with { OffsetMinutes = 0 } == actual.Fields() with { OffsetMinutes = 0 };
	}

	/// <summary>Reads toml-test's RFC 3339 text: a date, a time, or both joined by <c>T</c>, with an optional fraction and offset.</summary>
	private static TomlDateTime ParseDateTime(string text)
	{
		text = text.Replace(' ', 'T').Replace('t', 'T').Replace('z', 'Z');
		int year = 0, month = 0, day = 0;
		var i = 0;
		if (text.Length >= 10 && text[4] == '-')
		{
			year = Number(text, 0, 4);
			month = Number(text, 5, 2);
			day = Number(text, 8, 2);
			if (text.Length == 10)
			{
				return new TomlDateTime(year, month, day, 0, 0, 0, 0, 0);
			}

			i = 11;
		}

		var hour = Number(text, i, 2);
		var minute = Number(text, i + 3, 2);
		var second = Number(text, i + 6, 2);
		i += 8;
		var nanosecond = 0;
		if (i < text.Length && text[i] == '.')
		{
			var start = ++i;
			while (i < text.Length && char.IsAsciiDigit(text[i]))
			{
				i++;
			}

			nanosecond = int.Parse(text.AsSpan(start, i - start)[..Math.Min(9, i - start)].ToString().PadRight(9, '0'), CultureInfo.InvariantCulture);
		}

		var offset = 0;
		if (i < text.Length && text[i] is '+' or '-')
		{
			offset = (text[i] == '-' ? -1 : 1) * ((Number(text, i + 1, 2) * 60) + Number(text, i + 4, 2));
		}

		return new TomlDateTime(year, month, day, hour, minute, second, nanosecond, offset);
	}

	private static int Number(string text, int start, int count) => int.Parse(text.AsSpan(start, count), CultureInfo.InvariantCulture);

	/// <summary>Nanoseconds since 0001-01-01 UTC. A leap second counts as the second after 59.</summary>
	private static Int128 Instant(TomlDateTime value)
	{
		var days = new DateOnly(value.Year, value.Month, value.Day).DayNumber;
		var seconds = ((long)days * 86_400) + (value.Hour * 3_600) + (value.Minute * 60) + value.Second - (value.OffsetMinutes * 60L);
		return ((Int128)seconds * 1_000_000_000) + value.Nanosecond;
	}

	private static string Describe(TomlValue value) => value.Kind switch
	{
		TomlValueKind.String => value.Text,
		TomlValueKind.Integer => value.Integer.ToString(CultureInfo.InvariantCulture),
		TomlValueKind.Float => value.Float.ToString("R", CultureInfo.InvariantCulture),
		TomlValueKind.Boolean => value.Boolean ? "true" : "false",
		_ => value.Text,
	};
}
