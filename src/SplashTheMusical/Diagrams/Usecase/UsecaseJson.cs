using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The JSON object of a <c>json</c> statement, as <c>usecaseJson.ts</c> reads it with <c>JSON.parse</c> and as
/// <c>flattenJsonRows</c> of <c>usecaseDb.ts</c> turns it into table rows. A key that repeats keeps the place it first
/// had and the value it last had, which is what <c>PropertyOrderCollector</c> and <c>JSON.parse</c> give together.
/// </summary>
internal static class UsecaseJson
{
	/// <summary>A row of the table: the key's path, and the value as JavaScript's <c>String</c> writes it.</summary>
	public readonly struct Row(string key, string value)
	{
		public string Key { get; } = key;

		public string Value { get; } = value;
	}

	/// <summary>
	/// The problem <c>JSON.parse</c> has with <paramref name="json"/>, or <c>null</c>. A value nested deeper than
	/// <see cref="ResourceLimits.MaxRecursionDepth"/> throws <see cref="MermaidResourceLimitException"/>.
	/// </summary>
	public static string? Check(ReadOnlySpan<char> json, in ResourceGuard guard) =>
		JsonReader.Validate(json, guard, out var problem) ? null : $"Invalid JSON at position {problem.Offset}";

	/// <summary>The rows of <paramref name="json"/>, which <see cref="Check"/> accepts.</summary>
	public static List<Row> Rows(string json)
	{
		var value = JsonReader.Read(json, [], ResourceLimits.Unlimited)
			?? throw new InvalidOperationException("The JSON of a usecase json statement is invalid.");
		var rows = new List<Row>();
		Visit(value, "", rows);
		return rows;
	}

	private static void Visit(JsonNode value, string path, List<Row> rows)
	{
		switch (value.Kind)
		{
			case JsonKind.Array when value.Items.Count == 0:
				rows.Add(new Row(path, "[]"));
				return;
			case JsonKind.Array when AllScalars(value.Items):
				for (var i = 0; i < value.Items.Count; i++)
				{
					rows.Add(new Row(i == 0 ? path : "", Display(value.Items[i])));
				}

				return;
			case JsonKind.Array:
				for (var i = 0; i < value.Items.Count; i++)
				{
					Visit(value.Items[i], string.Create(CultureInfo.InvariantCulture, $"{path}[{i}]"), rows);
				}

				return;
			case JsonKind.Object when value.Members.Count == 0:
				rows.Add(new Row(path, "{}"));
				return;
			case JsonKind.Object:
				// A key that repeats keeps its first place and takes its last value.
				var visited = new HashSet<string>(StringComparer.Ordinal);
				foreach (var member in value.Members)
				{
					var key = member.Key;
					if (visited.Add(key))
					{
						Visit(value.Get(key)!, path.Length > 0 ? $"{path}.{key}" : key, rows);
					}
				}

				return;
			default:
				rows.Add(new Row(path, Display(value)));
				return;
		}
	}

	private static bool AllScalars(IReadOnlyList<JsonNode> items)
	{
		foreach (var item in items)
		{
			if (item.Kind is JsonKind.Array or JsonKind.Object)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary><c>displayJsonScalar</c>.</summary>
	private static string Display(JsonNode value) => value.Kind switch
	{
		JsonKind.Null => "null",
		JsonKind.Boolean => value.Boolean ? "true" : "false",
		JsonKind.Number => JsNumber.ToString(value.Number),
		_ => value.Text!,
	};
}
