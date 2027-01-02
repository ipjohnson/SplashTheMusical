using System.Text.Json;

namespace SplashTheMusical.Native;

/// <summary>The options JSON of a call is wrong. The message names the option.</summary>
internal sealed class RenderOptionsException(string message) : Exception(message);

/// <summary>
/// Reads the JSON object of a render's options into <see cref="RenderOptions"/>. Each key is a property of it that is
/// plain data, in camel case. A <c>null</c> is an option left out, and an unknown key is refused.
/// </summary>
internal static class RenderOptionsReader
{
	private static readonly JsonDocumentOptions Options = new() { AllowDuplicateProperties = false };

	/// <exception cref="RenderOptionsException">The text is not a JSON object of known options and right values.</exception>
	public static RenderOptions Read(ReadOnlySpan<byte> json)
	{
		if (json.IsEmpty)
		{
			return new RenderOptions();
		}

		try
		{
			using var document = JsonDocument.Parse(json.ToArray(), Options);
			return Read(document.RootElement);
		}
		catch (JsonException exception)
		{
			throw new RenderOptionsException($"The options are not JSON: {exception.Message}");
		}
		catch (InvalidOperationException)
		{
			throw new RenderOptionsException("The options hold a string that is not Unicode text.");
		}
	}

	private static RenderOptions Read(JsonElement root)
	{
		if (root.ValueKind != JsonValueKind.Object)
		{
			throw new RenderOptionsException("The options are not a JSON object.");
		}

		var options = new RenderOptions();
		foreach (var property in root.EnumerateObject())
		{
			if (property.Value.ValueKind != JsonValueKind.Null)
			{
				options = With(options, property.Name, property.Value);
			}
		}

		return options;
	}

	private static RenderOptions With(RenderOptions options, string name, JsonElement value) => name switch
	{
		"svgId" => options with { SvgId = Text(name, value) },
		"output" => options with { Output = Output(name, value) },
		"look" => options with { Look = Text(name, value) },
		"siteConfig" => options with { SiteConfig = value.ValueKind == JsonValueKind.Object ? Value(value) : throw Wrong(name, "an object") },
		"allowRemoteImages" => options with { AllowRemoteImages = Boolean(name, value) },
		"state" => options with { State = Text(name, value) },
		"data" => options with { Data = Texts(name, value) },
		"collapsedGroups" => options with { CollapsedGroups = TextList(name, value) },
		"focus" => options with { Focus = Text(name, value) },
		"levelPage" => options with { LevelPage = Integer(name, value) },
		"levelFilter" => options with { LevelFilter = Text(name, value) },
		"openRows" => options with { OpenRows = TextList(name, value) },
		"now" => options with { Now = Time(name, value) },
		_ => throw new RenderOptionsException($"There is no option '{name}'."),
	};

	private static string Text(string name, JsonElement value) =>
		value.ValueKind == JsonValueKind.String ? value.GetString()! : throw Wrong(name, "a string");

	private static bool Boolean(string name, JsonElement value) =>
		value.ValueKind is JsonValueKind.True or JsonValueKind.False ? value.GetBoolean() : throw Wrong(name, "true or false");

	private static int Integer(string name, JsonElement value) =>
		value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : throw Wrong(name, "a whole number");

	private static SvgOutput Output(string name, JsonElement value) => Text(name, value) switch
	{
		"stylesheet" => SvgOutput.Stylesheet,
		"attributes" => SvgOutput.Attributes,
		_ => throw Wrong(name, "'stylesheet' or 'attributes'"),
	};

	/// <summary>A time with no offset is refused, because .NET would read it in the time zone of the machine.</summary>
	private static DateTimeOffset Time(string name, JsonElement value) =>
		value.ValueKind == JsonValueKind.String && value.TryGetDateTime(out var time) && time.Kind != DateTimeKind.Unspecified
			? value.GetDateTimeOffset()
			: throw Wrong(name, "an ISO 8601 time with an offset");

	private static List<string> TextList(string name, JsonElement value)
	{
		if (value.ValueKind != JsonValueKind.Array)
		{
			throw Wrong(name, "an array of strings");
		}

		var items = new List<string>(value.GetArrayLength());
		foreach (var item in value.EnumerateArray())
		{
			items.Add(item.ValueKind == JsonValueKind.String ? item.GetString()! : throw Wrong(name, "an array of strings"));
		}

		return items;
	}

	private static Dictionary<string, string> Texts(string name, JsonElement value)
	{
		if (value.ValueKind != JsonValueKind.Object)
		{
			throw Wrong(name, "an object of strings");
		}

		var texts = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var property in value.EnumerateObject())
		{
			texts[property.Name] = property.Value.ValueKind == JsonValueKind.String ? property.Value.GetString()! : throw Wrong(name, "an object of strings");
		}

		return texts;
	}

	private static MermaidValue Value(JsonElement element)
	{
		switch (element.ValueKind)
		{
			case JsonValueKind.Object:
				var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
				foreach (var property in element.EnumerateObject())
				{
					entries[property.Name] = Value(property.Value);
				}

				return MermaidValue.FromEntries(entries);
			case JsonValueKind.Array:
				var items = new List<MermaidValue>(element.GetArrayLength());
				foreach (var item in element.EnumerateArray())
				{
					items.Add(Value(item));
				}

				return MermaidValue.FromItems(items);
			case JsonValueKind.String:
				return MermaidValue.FromString(element.GetString()!);
			case JsonValueKind.Number:
				return MermaidValue.FromNumber(element.GetDouble());
			case JsonValueKind.True:
				return MermaidValue.True;
			case JsonValueKind.False:
				return MermaidValue.False;
			default:
				return MermaidValue.Null;
		}
	}

	private static RenderOptionsException Wrong(string name, string wanted) => new($"The option '{name}' is not {wanted}.");
}
