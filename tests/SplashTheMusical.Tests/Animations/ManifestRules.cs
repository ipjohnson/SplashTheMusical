using System.Text.Json;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The rules of docs/animation/manifest.schema.json, checked by hand: the required members, their types and bounds, no
/// member the schema does not name, and the file or bundle form throughout. It also checks what the schema says in words:
/// the steps run from 0 to the duration without gaps, each layer's index is its position and names its file, and every
/// track names a layer.
/// </summary>
internal static class ManifestRules
{
	private static readonly string[] Top = ["version", "svg", "svgText", "viewBox", "fontFamily", "duration", "autoplay", "loop", "hold", "intro", "steps", "names", "layers", "tracks", "view", "ending", "endings"];
	private static readonly string[] Ending = ["name", "as", "begin", "manifest"];
	private static readonly string[] Roles = ["ok", "fail", "warn", "info"];
	private static readonly string[] TopRequired = ["version", "viewBox", "fontFamily", "duration", "autoplay", "loop", "hold", "intro", "steps", "names", "layers", "tracks"];
	private static readonly string[] Step = ["begin", "end", "label", "from", "to"];
	private static readonly string[] Layer = ["id", "index", "svg", "svgText", "path", "fill", "stroke", "strokeWidth", "dash", "center", "fixed"];
	private static readonly string[] Travel = ["layer", "property", "begin", "dur", "ease", "reverse", "dot", "highlight"];

	/// <summary>Each rule <paramref name="manifest"/> breaks, with its place.</summary>
	public static List<string> Problems(string manifest, bool bundle)
	{
		using var json = JsonDocument.Parse(manifest);
		var problems = new List<string>();
		Check(json.RootElement, bundle, problems, null);
		return problems;
	}

	/// <param name="folder">The folder of a nested manifest's files, <c>ending-&lt;n&gt;/</c>, or <c>null</c> for the top's.</param>
	private static void Check(JsonElement root, bool bundle, List<string> problems, string? folder)
	{
		if (!Object(root, "$", Top, TopRequired, problems))
		{
			return;
		}

		var file = bundle ? "svgText" : "svg";
		var other = bundle ? "svg" : "svgText";
		Required(root, "$", file, problems);
		Absent(root, "$", other, problems);
		NonEmptyString(root.GetProperty(file), "$." + file, problems);
		if (root.GetProperty("version") is not { ValueKind: JsonValueKind.Number } version || version.GetDouble() != 1)
		{
			problems.Add("$.version is not 1");
		}

		var viewBox = root.GetProperty("viewBox");
		if (Numbers(viewBox, "$.viewBox", 4, problems) && (viewBox[2].GetDouble() < 0 || viewBox[3].GetDouble() < 0))
		{
			problems.Add("$.viewBox has a negative size");
		}

		NonEmptyString(root.GetProperty("fontFamily"), "$.fontFamily", problems);

		var duration = Number(root.GetProperty("duration"), "$.duration", problems);
		if (duration is <= 0)
		{
			problems.Add("$.duration is not above 0");
		}

		Boolean(root.GetProperty("autoplay"), "$.autoplay", problems);
		Boolean(root.GetProperty("loop"), "$.loop", problems);
		Seconds(root.GetProperty("hold"), "$.hold", problems);
		var intro = Number(root.GetProperty("intro"), "$.intro", problems);
		CheckSteps(root.GetProperty("steps"), duration, problems);
		if (intro is > 0 && root.GetProperty("steps") is { ValueKind: JsonValueKind.Array } steps
			&& !steps.EnumerateArray().SkipLast(1).Any(s => s.TryGetProperty("end", out var end) && end.ValueKind == JsonValueKind.Number && end.GetDouble() == intro))
		{
			problems.Add($"$.intro {intro} is not the end of a step before the last");
		}
		else if (intro is < 0)
		{
			problems.Add("$.intro is below 0");
		}
		var names = root.GetProperty("names");
		if (names.ValueKind != JsonValueKind.Object)
		{
			problems.Add("$.names is not an object");
		}
		else
		{
			foreach (var name in names.EnumerateObject())
			{
				if (name.Value.ValueKind != JsonValueKind.String)
				{
					problems.Add($"$.names.{name.Name} is not a string");
				}
			}
		}

		// An animated element's id repeats on each of its layers, a static:<n> id counts from 0, an id's painter members
		// are on one layer, and each layer's index is its position.
		var layers = new HashSet<string>(StringComparer.Ordinal);
		var painted = new HashSet<string>(StringComparer.Ordinal);
		var statics = 0;
		var layerArray = root.GetProperty("layers");
		if (Array(layerArray, "$.layers", problems))
		{
			var i = 0;
			foreach (var layer in layerArray.EnumerateArray())
			{
				var position = i++;
				var place = $"$.layers[{position}]";
				var fileName = bundle ? null : $"{folder}layer-{position}.svg";
				if (CheckLayer(layer, place, position, fileName, file, other, problems) is not { } id)
				{
					continue;
				}

				layers.Add(id);
				var painter = layer.EnumerateObject().Any(p => p.Name is "path" or "fill" or "stroke" or "strokeWidth" or "dash" or "center");
				if (id.StartsWith("static:", StringComparison.Ordinal))
				{
					if (id != $"static:{statics++}")
					{
						problems.Add($"{place}.id '{id}' is not static:{statics - 1}");
					}

					if (painter)
					{
						problems.Add($"{place} is static and carries a painter's member");
					}
				}
				else if (painter && !painted.Add(id))
				{
					problems.Add($"{place} carries a painter's member that an earlier layer of '{id}' carries");
				}
			}
		}

		var tracks = root.GetProperty("tracks");
		if (Array(tracks, "$.tracks", problems))
		{
			var i = 0;
			foreach (var track in tracks.EnumerateArray())
			{
				var place = $"$.tracks[{i++}]";
				CheckTrack(track, place, layers, problems);
				if (track.TryGetProperty("layer", out var name) && name.GetString() is { } layer && layer.StartsWith("static:", StringComparison.Ordinal))
				{
					problems.Add($"{place} animates the static layer '{layer}'");
				}
			}
		}

		if (root.TryGetProperty("view", out var view))
		{
			CheckView(view, duration, problems);
		}

		if (!bundle && folder is not null)
		{
			var files = layerArray.ValueKind == JsonValueKind.Array ? layerArray.EnumerateArray().Select(l => l.TryGetProperty("svg", out var f) ? f.GetString() : null) : [];
			if (root.GetProperty("svg").GetString() is not { } svg || !svg.StartsWith(folder, StringComparison.Ordinal) || files.Any(f => f?.StartsWith(folder, StringComparison.Ordinal) != true))
			{
				problems.Add($"$ names a file outside {folder}");
			}
		}

		var hasEnding = root.TryGetProperty("ending", out var ending);
		if (hasEnding != root.TryGetProperty("endings", out var endings))
		{
			problems.Add("$ has one of ending and endings without the other");
		}
		else if (hasEnding)
		{
			CheckEndings(ending, endings, bundle, folder is not null, problems);
		}
	}

	// The endings: each with its name, role and begin, the played one by ending, and the manifest of each other one in
	// the same form with its files in ending-<n>/, except in a manifest that is itself an ending's.
	private static void CheckEndings(JsonElement ending, JsonElement endings, bool bundle, bool nested, List<string> problems)
	{
		if (!Array(endings, "$.endings", problems) || endings.GetArrayLength() == 0)
		{
			problems.Add("$.endings is not a list of at least one ending");
			return;
		}

		var played = ending.ValueKind == JsonValueKind.Number && ending.TryGetInt32(out var index) && index >= 0 && index < endings.GetArrayLength() ? index : -1;
		if (played < 0)
		{
			problems.Add("$.ending is not the index of an ending");
		}

		var names = new HashSet<string>(StringComparer.Ordinal);
		var i = 0;
		foreach (var item in endings.EnumerateArray())
		{
			var place = $"$.endings[{i}]";
			if (Object(item, place, Ending, ["name", "as", "begin"], problems))
			{
				NonEmptyString(item.GetProperty("name"), place + ".name", problems);
				if (item.GetProperty("name").GetString() is { } name && !names.Add(name))
				{
					problems.Add($"{place}.name '{name}' is the name of an earlier ending");
				}

				if (item.GetProperty("as") is var role && role.ValueKind != JsonValueKind.Null && !(role.ValueKind == JsonValueKind.String && Roles.Contains(role.GetString())))
				{
					problems.Add($"{place}.as is not a role or null");
				}

				Seconds(item.GetProperty("begin"), place + ".begin", problems);
				if (item.TryGetProperty("manifest", out var manifest))
				{
					if (nested || i == played)
					{
						problems.Add($"{place}.manifest is in a manifest that is an ending's, or of the ending the manifest plays");
					}

					var inner = new List<string>();
					Check(manifest, bundle, inner, $"ending-{i}/");
					problems.AddRange(inner.Select(p => place + ".manifest" + p[1..]));
					if (!manifest.TryGetProperty("ending", out var own) || own.ValueKind != JsonValueKind.Number || own.GetInt32() != i)
					{
						problems.Add($"{place}.manifest does not play ending {i}");
					}
				}
			}

			i++;
		}
	}

	// The view's keys: the first at 0 without an ease, each later one with one, in time order, each [x, y, scale] with a
	// scale above 0. Its box, when it has one, is as the view box.
	private static void CheckView(JsonElement view, double? duration, List<string> problems)
	{
		if (!Object(view, "$.view", ["keys", "box"], ["keys"], problems))
		{
			return;
		}

		if (view.TryGetProperty("box", out var box) && Numbers(box, "$.view.box", 4, problems) && (box[2].GetDouble() < 0 || box[3].GetDouble() < 0))
		{
			problems.Add("$.view.box has a negative size");
		}

		var keys = view.GetProperty("keys");
		if (!Array(keys, "$.view.keys", problems) || keys.GetArrayLength() < 2)
		{
			problems.Add("$.view.keys is not a list of at least two keys");
			return;
		}

		var i = 0;
		double? previous = null;
		foreach (var key in keys.EnumerateArray())
		{
			var place = $"$.view.keys[{i}]";
			string[] names = i == 0 ? ["t", "v"] : ["t", "v", "ease"];
			if (!Object(key, place, names, names, problems))
			{
				i++;
				continue;
			}

			var t = Seconds(key.GetProperty("t"), place + ".t", problems);
			if ((i == 0 && t is not 0) || (previous is { } p && t is { } at && at < p) || (t is { } late && duration is { } d && late > d))
			{
				problems.Add($"{place}.t is not 0 for the first key, in time order, or within the duration");
			}

			previous = t;
			if (key.TryGetProperty("ease", out var ease))
			{
				Ease(ease, place + ".ease", problems);
			}

			var v = key.GetProperty("v");
			if (Numbers(v, place + ".v", 3, problems) && !(v[2].GetDouble() > 0))
			{
				problems.Add($"{place}.v has a scale that is not above 0");
			}

			i++;
		}
	}

	private static void CheckSteps(JsonElement steps, double? duration, List<string> problems)
	{
		if (!Array(steps, "$.steps", problems))
		{
			return;
		}

		if (steps.GetArrayLength() == 0)
		{
			problems.Add("$.steps is empty");
			return;
		}

		double? previous = 0;
		var i = 0;
		foreach (var step in steps.EnumerateArray())
		{
			var place = $"$.steps[{i++}]";
			if (!Object(step, place, Step, Step, problems))
			{
				previous = null;
				continue;
			}

			var begin = Seconds(step.GetProperty("begin"), place + ".begin", problems);
			var end = Seconds(step.GetProperty("end"), place + ".end", problems);
			if (step.GetProperty("label").ValueKind != JsonValueKind.String)
			{
				problems.Add(place + ".label is not a string");
			}

			foreach (var end2 in (string[])["from", "to"])
			{
				if (step.GetProperty(end2).ValueKind is not (JsonValueKind.String or JsonValueKind.Null))
				{
					problems.Add($"{place}.{end2} is neither a string nor null");
				}
			}

			if (previous is { } p && begin is { } b && b != p)
			{
				problems.Add($"{place} begins at {b}, not where the step before it ends, {p}");
			}

			if (begin is { } from && end is { } to && to < from)
			{
				problems.Add($"{place} ends before it begins");
			}

			previous = end;
		}

		if (previous is { } last && duration is { } d && last != d)
		{
			problems.Add($"the last step ends at {last}, not at the duration, {d}");
		}
	}

	/// <param name="fileName">The file form's name of the layer's SVG, or <c>null</c> in the bundle form.</param>
	private static string? CheckLayer(JsonElement layer, string place, int position, string? fileName, string file, string other, List<string> problems)
	{
		if (!Object(layer, place, Layer, ["id", "index"], problems))
		{
			return null;
		}

		Required(layer, place, file, problems);
		Absent(layer, place, other, problems);
		if (layer.TryGetProperty(file, out var svg))
		{
			NonEmptyString(svg, $"{place}.{file}", problems);
			if (fileName is not null && svg.ValueKind == JsonValueKind.String && svg.GetString() != fileName)
			{
				problems.Add($"{place}.svg '{svg.GetString()}' is not {fileName}");
			}
		}

		var index = layer.GetProperty("index");
		if (index.ValueKind != JsonValueKind.Number || !index.TryGetInt32(out var value) || value < 0)
		{
			problems.Add($"{place}.index {index.GetRawText()} is not a non-negative integer");
		}
		else if (value != position)
		{
			problems.Add($"{place}.index {value} is not its position, {position}");
		}

		var id = layer.GetProperty("id");
		NonEmptyString(id, place + ".id", problems);
		if (layer.TryGetProperty("path", out var path))
		{
			NonEmptyString(path, place + ".path", problems);
		}

		foreach (var paint in (string[])["fill", "stroke"])
		{
			if (layer.TryGetProperty(paint, out var color))
			{
				Color(color, $"{place}.{paint}", problems);
			}
		}

		if (layer.TryGetProperty("strokeWidth", out var width) && Number(width, place + ".strokeWidth", problems) is < 0)
		{
			problems.Add(place + ".strokeWidth is negative");
		}

		if (layer.TryGetProperty("dash", out var dash))
		{
			Dash(dash, place + ".dash", problems);
		}

		if (layer.TryGetProperty("fixed", out var isFixed))
		{
			if (isFixed.ValueKind != JsonValueKind.True)
			{
				problems.Add($"{place}.fixed is not true");
			}
		}

		if (layer.TryGetProperty("center", out var center))
		{
			Numbers(center, place + ".center", 2, problems);
		}

		return id.ValueKind == JsonValueKind.String ? id.GetString() : null;
	}

	private static void CheckTrack(JsonElement track, string place, HashSet<string> layers, List<string> problems)
	{
		if (track.ValueKind != JsonValueKind.Object || !track.TryGetProperty("property", out var propertyValue) || propertyValue.ValueKind != JsonValueKind.String)
		{
			problems.Add(place + " is not an object with a property");
			return;
		}

		var property = propertyValue.GetString();
		if (property == "travel")
		{
			if (!Object(track, place, Travel, ["layer", "property", "begin", "dur", "ease"], problems))
			{
				return;
			}

			Seconds(track.GetProperty("begin"), place + ".begin", problems);
			if (Number(track.GetProperty("dur"), place + ".dur", problems) is <= 0)
			{
				problems.Add(place + ".dur is not above 0");
			}

			Ease(track.GetProperty("ease"), place + ".ease", problems);
			if (track.TryGetProperty("reverse", out var reverse) && reverse.ValueKind != JsonValueKind.True)
			{
				problems.Add(place + ".reverse is not true");
			}

			var dot = track.TryGetProperty("dot", out var dotValue);
			var highlight = track.TryGetProperty("highlight", out var highlightValue);
			if (!dot && !highlight)
			{
				problems.Add(place + " has neither a dot nor a highlight");
			}

			if (dot && Object(dotValue, place + ".dot", ["r", "fill"], ["r", "fill"], problems))
			{
				if (Number(dotValue.GetProperty("r"), place + ".dot.r", problems) is <= 0)
				{
					problems.Add(place + ".dot.r is not above 0");
				}

				Color(dotValue.GetProperty("fill"), place + ".dot.fill", problems);
			}

			if (highlight && Object(highlightValue, place + ".highlight", ["width", "opacity", "until"], ["width", "opacity", "until"], problems))
			{
				if (Number(highlightValue.GetProperty("width"), place + ".highlight.width", problems) is <= 0)
				{
					problems.Add(place + ".highlight.width is not above 0");
				}

				if (Number(highlightValue.GetProperty("opacity"), place + ".highlight.opacity", problems) is < 0 or > 1)
				{
					problems.Add(place + ".highlight.opacity is not from 0 to 1");
				}

				Seconds(highlightValue.GetProperty("until"), place + ".highlight.until", problems);
			}
		}
		else
		{
			if (property is not ("opacity" or "translate" or "scale" or "fill" or "stroke" or "stroke-width" or "dash"))
			{
				problems.Add($"{place}.property '{property}' is not a property of the schema");
				return;
			}

			if (!Object(track, place, ["layer", "property", "keys"], ["layer", "property", "keys"], problems))
			{
				return;
			}

			var keys = track.GetProperty("keys");
			if (!Array(keys, place + ".keys", problems) || keys.GetArrayLength() == 0)
			{
				problems.Add(place + ".keys is not a list of at least one key");
				return;
			}

			var i = 0;
			double? previous = null;
			foreach (var key in keys.EnumerateArray())
			{
				var keyPlace = $"{place}.keys[{i}]";
				string[] names = i == 0 ? ["t", "v"] : ["t", "v", "ease"];
				i++;
				if (!Object(key, keyPlace, names, names, problems))
				{
					continue;
				}

				var t = Seconds(key.GetProperty("t"), keyPlace + ".t", problems);
				if (previous is { } p && t is { } at && at < p)
				{
					problems.Add(keyPlace + ".t is before the key before it");
				}

				previous = t;
				if (key.TryGetProperty("ease", out var ease))
				{
					Ease(ease, keyPlace + ".ease", problems);
				}

				Value(key.GetProperty("v"), property, keyPlace + ".v", problems);
			}
		}

		if (track.GetProperty("layer") is var layer && (layer.ValueKind != JsonValueKind.String || !layers.Contains(layer.GetString()!)))
		{
			problems.Add($"{place}.layer names no layer");
		}
	}

	private static void Value(JsonElement value, string property, string place, List<string> problems)
	{
		switch (property)
		{
			case "opacity":
				if (Number(value, place, problems) is < 0 or > 1)
				{
					problems.Add(place + " is not from 0 to 1");
				}

				break;
			case "scale":
			case "stroke-width":
				if (Number(value, place, problems) is < 0)
				{
					problems.Add(place + " is negative");
				}

				break;
			case "translate":
				Numbers(value, place, 2, problems);
				break;
			case "fill":
			case "stroke":
				Color(value, place, problems);
				break;
			default:
				Dash(value, place, problems);
				break;
		}
	}

	private static void Dash(JsonElement dash, string place, List<string> problems)
	{
		if (!Object(dash, place, ["pattern", "offset"], ["pattern", "offset"], problems))
		{
			return;
		}

		var pattern = dash.GetProperty("pattern");
		if (!Array(pattern, place + ".pattern", problems) || pattern.GetArrayLength() == 0)
		{
			problems.Add(place + ".pattern is not a list of at least one length");
		}
		else
		{
			foreach (var length in pattern.EnumerateArray())
			{
				if (Number(length, place + ".pattern", problems) is < 0)
				{
					problems.Add(place + ".pattern has a negative length");
				}
			}
		}

		Number(dash.GetProperty("offset"), place + ".offset", problems);
	}

	private static void Ease(JsonElement ease, string place, List<string> problems)
	{
		if (Numbers(ease, place, 4, problems) && (ease[0].GetDouble() is < 0 or > 1 || ease[2].GetDouble() is < 0 or > 1))
		{
			problems.Add(place + " has an x outside 0 to 1");
		}
	}

	private static void Color(JsonElement color, string place, List<string> problems)
	{
		var text = color.ValueKind == JsonValueKind.String ? color.GetString()! : "";
		var hex = text.Length is 7 or 9 && text[0] == '#' && text.AsSpan(1).IndexOfAnyExcept("0123456789abcdefABCDEF") < 0;
		if (!hex)
		{
			problems.Add($"{place} '{text}' is not #rrggbb or #rrggbbaa");
		}
	}

	private static bool Object(JsonElement value, string place, string[] allowed, string[] required, List<string> problems)
	{
		if (value.ValueKind != JsonValueKind.Object)
		{
			problems.Add(place + " is not an object");
			return false;
		}

		foreach (var property in value.EnumerateObject())
		{
			if (!allowed.Contains(property.Name))
			{
				problems.Add($"{place} has the member '{property.Name}', which the schema does not name");
			}
		}

		var complete = true;
		foreach (var name in required)
		{
			complete &= Required(value, place, name, problems);
		}

		return complete;
	}

	private static bool Required(JsonElement value, string place, string name, List<string> problems)
	{
		if (value.TryGetProperty(name, out _))
		{
			return true;
		}

		problems.Add($"{place} has no '{name}'");
		return false;
	}

	private static void Absent(JsonElement value, string place, string name, List<string> problems)
	{
		if (value.TryGetProperty(name, out _))
		{
			problems.Add($"{place} has '{name}', which its form does not take");
		}
	}

	private static bool Array(JsonElement value, string place, List<string> problems)
	{
		if (value.ValueKind == JsonValueKind.Array)
		{
			return true;
		}

		problems.Add(place + " is not an array");
		return false;
	}

	private static bool Numbers(JsonElement value, string place, int count, List<string> problems)
	{
		if (value.ValueKind != JsonValueKind.Array || value.GetArrayLength() != count || value.EnumerateArray().Any(n => n.ValueKind != JsonValueKind.Number))
		{
			problems.Add($"{place} is not {count} numbers");
			return false;
		}

		return true;
	}

	private static double? Number(JsonElement value, string place, List<string> problems)
	{
		if (value.ValueKind == JsonValueKind.Number)
		{
			return value.GetDouble();
		}

		problems.Add(place + " is not a number");
		return null;
	}

	private static double? Seconds(JsonElement value, string place, List<string> problems)
	{
		var seconds = Number(value, place, problems);
		if (seconds is < 0)
		{
			problems.Add(place + " is negative");
		}

		return seconds;
	}

	private static void Boolean(JsonElement value, string place, List<string> problems)
	{
		if (value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
		{
			problems.Add(place + " is not a boolean");
		}
	}

	private static void NonEmptyString(JsonElement value, string place, List<string> problems)
	{
		if (value.ValueKind != JsonValueKind.String || value.GetString()!.Length == 0)
		{
			problems.Add(place + " is not a non-empty string");
		}
	}

	/// <summary>The places where two JSON documents differ as values: key order and whitespace do not count, array order does.</summary>
	public static List<string> Differences(string expected, string actual)
	{
		using var left = JsonDocument.Parse(expected);
		using var right = JsonDocument.Parse(actual);
		var differences = new List<string>();
		Compare(left.RootElement, right.RootElement, "$", differences);
		return differences;
	}

	private static void Compare(JsonElement expected, JsonElement actual, string place, List<string> differences)
	{
		if (expected.ValueKind != actual.ValueKind)
		{
			differences.Add($"{place}: expected {expected.GetRawText()}, got {actual.GetRawText()}");
			return;
		}

		switch (expected.ValueKind)
		{
			case JsonValueKind.Object:
				var names = expected.EnumerateObject().Select(p => p.Name).Union(actual.EnumerateObject().Select(p => p.Name));
				foreach (var name in names)
				{
					var inExpected = expected.TryGetProperty(name, out var e);
					var inActual = actual.TryGetProperty(name, out var a);
					if (inExpected && inActual)
					{
						Compare(e, a, $"{place}.{name}", differences);
					}
					else
					{
						differences.Add(inExpected ? $"{place}.{name} is missing" : $"{place}.{name} is not expected: {a.GetRawText()}");
					}
				}

				break;
			case JsonValueKind.Array:
				if (expected.GetArrayLength() != actual.GetArrayLength())
				{
					differences.Add($"{place}: expected {expected.GetArrayLength()} items, got {actual.GetArrayLength()}");
				}

				for (var i = 0; i < Math.Min(expected.GetArrayLength(), actual.GetArrayLength()); i++)
				{
					Compare(expected[i], actual[i], $"{place}[{i}]", differences);
				}

				break;
			case JsonValueKind.Number:
				if (expected.GetDouble() != actual.GetDouble())
				{
					differences.Add($"{place}: expected {expected.GetRawText()}, got {actual.GetRawText()}");
				}

				break;
			case JsonValueKind.String:
				if (expected.GetString() != actual.GetString())
				{
					differences.Add($"{place}: expected {expected.GetRawText()}, got {actual.GetRawText()}");
				}

				break;
		}
	}
}
