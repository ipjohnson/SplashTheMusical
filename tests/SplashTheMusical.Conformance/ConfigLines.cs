using System.Globalization;
using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Writes a config as the oracle writes <c>preamble-config</c> facts and the lines of config.txt: one line per path, with
/// nested mappings and sequences flattened into dotted paths and each value written as JSON.
/// </summary>
public static class ConfigLines
{
	/// <summary>
	/// The <c>config</c> facts as tools/oracle/extract.mjs writes them: a line for each path whose value differs from the
	/// site config's, and <c>missing</c> for a site path the config lacks, leaving out the theme variables.
	/// </summary>
	/// <param name="undefinedSitePaths">
	/// The site paths mermaid.js holds as <c>undefined</c>, which a <see cref="MermaidValue"/> cannot hold, or null. The
	/// oracle writes <c>missing</c> for such a path when the applied config holds a mapping there, because the mapping's
	/// entries replace the path.
	/// </param>
	public static List<string> ConfigFacts(MermaidValue site, MermaidValue applied, IReadOnlySet<string>? undefinedSitePaths = null)
	{
		const string Kind = "config";
		var sitePaths = Paths(site);
		var appliedPaths = Paths(applied);
		var facts = new List<string>();
		foreach (var (path, value) in appliedPaths)
		{
			if (!sitePaths.TryGetValue(path, out var siteValue) || siteValue != value)
			{
				facts.Add(Line(Kind, path, value));
			}
		}

		foreach (var path in sitePaths.Keys)
		{
			if (!appliedPaths.ContainsKey(path))
			{
				facts.Add(Line(Kind, path, "missing"));
			}
		}

		foreach (var path in undefinedSitePaths ?? new HashSet<string>())
		{
			if (!sitePaths.ContainsKey(path) && !appliedPaths.ContainsKey(path) && appliedPaths.Keys.Any(p => p.StartsWith(path + ".", StringComparison.Ordinal)))
			{
				facts.Add(Line(Kind, path, "missing"));
			}
		}

		return facts;

		static Dictionary<string, string> Paths(MermaidValue config)
		{
			var lines = new List<string>();
			Flatten(lines, Kind, "", config);
			var paths = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (var line in lines)
			{
				var fields = line.Split('\t', 3);
				if (fields[1] != "themeVariables" && !fields[1].StartsWith("themeVariables.", StringComparison.Ordinal))
				{
					paths[fields[1]] = fields.Length > 2 ? fields[2] : "";
				}
			}

			return paths;
		}
	}

	/// <summary>The paths config.txt in <paramref name="corpus"/> holds as <c>undefined</c>.</summary>
	public static IReadOnlySet<string> UndefinedPaths(string corpus) =>
		File.ReadLines(Path.Combine(corpus, "config.txt"))
			.Where(line => line.StartsWith("key\t", StringComparison.Ordinal) && line.EndsWith("\tundefined", StringComparison.Ordinal))
			.Select(line => line.Split('\t')[1])
			.ToHashSet(StringComparer.Ordinal);

	/// <summary>Adds a line of <paramref name="kind"/>, path and value for each value in <paramref name="value"/>.</summary>
	public static void Flatten(List<string> lines, string kind, string prefix, MermaidValue value)
	{
		switch (value.Kind)
		{
			case MermaidValueKind.Mapping:
				if (value.Entries.Count == 0 && prefix.Length > 0)
				{
					lines.Add(Line(kind, prefix, "{}"));
				}

				foreach (var (key, item) in value.Entries)
				{
					Flatten(lines, kind, prefix.Length > 0 ? prefix + "." + key : key, item);
				}

				break;
			case MermaidValueKind.Sequence:
				if (value.Items.Count == 0)
				{
					lines.Add(Line(kind, prefix, "[]"));
				}

				for (var i = 0; i < value.Items.Count; i++)
				{
					Flatten(lines, kind, prefix + "." + i.ToString(CultureInfo.InvariantCulture), value.Items[i]);
				}

				break;
			default:
				lines.Add(Line(kind, prefix, Json(value)));
				break;
		}
	}

	/// <summary>A fact line as extract.mjs's <c>tab</c> writes it: each field with its space folded and trimmed, and no trailing empty fields.</summary>
	public static string Line(params string[] fields) =>
		string.Join('\t', fields.Select(Fold)).TrimEnd('\t');

	/// <summary>JavaScript's <c>JSON.stringify</c> of a scalar.</summary>
	private static string Json(MermaidValue value)
	{
		switch (value.Kind)
		{
			case MermaidValueKind.Null:
				return "null";
			case MermaidValueKind.Boolean:
				return value.Boolean ? "true" : "false";
			case MermaidValueKind.Number:
				return double.IsFinite(value.Number) ? JsNumber.ToString(value.Number) : "null";
			default:
				var builder = new StringBuilder("\"");
				foreach (var c in value.String)
				{
					builder.Append(c switch
					{
						'"' => "\\\"",
						'\\' => "\\\\",
						'\b' => "\\b",
						'\f' => "\\f",
						'\n' => "\\n",
						'\r' => "\\r",
						'\t' => "\\t",
						< ' ' => "\\u" + ((int)c).ToString("x4", CultureInfo.InvariantCulture),
						_ => c.ToString(),
					});
				}

				return builder.Append('"').ToString();
		}
	}

	internal static string Fold(string text)
	{
		var builder = new StringBuilder(text.Length);
		var space = false;
		foreach (var c in text)
		{
			if (PreambleParser.IsSpace(c))
			{
				space = true;
				continue;
			}

			if (space && builder.Length > 0)
			{
				builder.Append(' ');
			}

			space = false;
			builder.Append(c);
		}

		return builder.ToString();
	}
}
