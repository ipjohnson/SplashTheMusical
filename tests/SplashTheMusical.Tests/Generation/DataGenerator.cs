using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.Data;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random data documents: a random tree of maps, lists, strings, numbers, booleans and nulls, written as JSON, as block
/// YAML or as TOML key/value lines with inline arrays and tables, with each line ending in LF as the reader keeps it.
/// </summary>
internal static class DataGenerator
{
	private static readonly Gen<string> Key = Gen.String[Gen.Char["abcdefghijklmnopqrstuvwxyz_"], 1, 8];

	private static readonly Gen<string> Text = Gen.String[Gen.Char["abcdefghij KLMNOP-_.,:#&*!?'\"\\/<>{}[]é漢"], 0, 90];

	private static readonly Gen<Node> Scalar = Gen.OneOf(
		Text.Select(t => new Node(Kind.String, t)),
		Gen.Int[-10_000, 10_000].Select(i => new Node(Kind.Number, i.ToString(CultureInfo.InvariantCulture))),
		Gen.Bool.Select(b => new Node(Kind.Boolean, b ? "true" : "false")),
		Gen.Const(new Node(Kind.Null, "null")));

	private static readonly Gen<Node> Tree = Collection(3);

	public static Gen<DataDocument> Document { get; } =
		Gen.Select(Gen.Enum<DataFormat>(), Tree, (format, tree) => new DataDocument { Format = format, Text = Write(format, tree) });

	private enum Kind
	{
		String,
		Number,
		Boolean,
		Null,
		Map,
		List,
	}

	private sealed record Node(Kind Kind, string Text, IReadOnlyList<(string Key, Node Value)>? Entries = null);

	private static Gen<Node> Collection(int depth)
	{
		var value = depth == 0 ? Scalar : Gen.Frequency((4, Scalar), (1, Collection(depth - 1)));
		var map = Gen.Select(Key, value).List[0, 6].Select(entries =>
		{
			var unique = new List<(string, Node)>();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			foreach (var (key, node) in entries)
			{
				if (seen.Add(key))
				{
					unique.Add((key, node));
				}
			}

			return new Node(Kind.Map, "", unique);
		});
		var list = value.List[0, 6].Select(items => new Node(Kind.List, "", [.. items.Select(i => ("", i))]));
		return depth == 3 ? map : Gen.OneOf(map, list);
	}

	private static string Write(DataFormat format, Node root)
	{
		var text = new StringBuilder();
		switch (format)
		{
			case DataFormat.Json:
				WriteJson(text, root);
				text.Append('\n');
				break;
			case DataFormat.Yaml:
				WriteYaml(text, root, 0);
				break;
			default:
				WriteToml(text, root);
				break;
		}

		return text.ToString();
	}

	private static void WriteJson(StringBuilder text, Node node)
	{
		switch (node.Kind)
		{
			case Kind.Map:
				text.Append('{');
				for (var i = 0; i < node.Entries!.Count; i++)
				{
					text.Append(i > 0 ? ", " : "").Append(Quoted(node.Entries[i].Key)).Append(": ");
					WriteJson(text, node.Entries[i].Value);
				}

				text.Append('}');
				break;
			case Kind.List:
				text.Append('[');
				for (var i = 0; i < node.Entries!.Count; i++)
				{
					text.Append(i > 0 ? ", " : "");
					WriteJson(text, node.Entries[i].Value);
				}

				text.Append(']');
				break;
			case Kind.String:
				text.Append(Quoted(node.Text));
				break;
			default:
				text.Append(node.Text);
				break;
		}
	}

	// Block YAML. A map or a list with entries goes on the lines after its key or dash, two spaces further in.
	private static void WriteYaml(StringBuilder text, Node node, int indent)
	{
		if (node.Entries is not { Count: > 0 } entries)
		{
			text.Append(new string(' ', indent)).Append(YamlInline(node)).Append('\n');
			return;
		}

		foreach (var (key, value) in entries)
		{
			text.Append(new string(' ', indent)).Append(node.Kind == Kind.Map ? Quoted(key) + ":" : "-");
			if (value.Entries is { Count: > 0 })
			{
				text.Append('\n');
				WriteYaml(text, value, indent + 2);
			}
			else
			{
				text.Append(' ').Append(YamlInline(value)).Append('\n');
			}
		}
	}

	private static string YamlInline(Node node) => node.Kind switch
	{
		Kind.Map => "{}",
		Kind.List => "[]",
		Kind.String => Quoted(node.Text),
		_ => node.Text,
	};

	// The root's entries as key/value lines, with every collection inline. TOML has no null, so a null is an empty string.
	private static void WriteToml(StringBuilder text, Node root)
	{
		foreach (var (key, value) in root.Entries!)
		{
			text.Append(Quoted(key)).Append(" = ");
			WriteTomlValue(text, value);
			text.Append('\n');
		}
	}

	private static void WriteTomlValue(StringBuilder text, Node node)
	{
		switch (node.Kind)
		{
			case Kind.Map:
				text.Append('{');
				for (var i = 0; i < node.Entries!.Count; i++)
				{
					text.Append(i > 0 ? ", " : " ").Append(Quoted(node.Entries[i].Key)).Append(" = ");
					WriteTomlValue(text, node.Entries[i].Value);
				}

				text.Append(node.Entries.Count > 0 ? " }" : "}");
				break;
			case Kind.List:
				text.Append('[');
				for (var i = 0; i < node.Entries!.Count; i++)
				{
					text.Append(i > 0 ? ", " : "");
					WriteTomlValue(text, node.Entries[i].Value);
				}

				text.Append(']');
				break;
			case Kind.String:
				text.Append(Quoted(node.Text));
				break;
			case Kind.Null:
				text.Append("\"\"");
				break;
			default:
				text.Append(node.Text);
				break;
		}
	}

	/// <summary>A double-quoted string with <c>\</c> and <c>"</c> escaped, which JSON, YAML and TOML read alike.</summary>
	private static string Quoted(string text) => "\"" + text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";
}
