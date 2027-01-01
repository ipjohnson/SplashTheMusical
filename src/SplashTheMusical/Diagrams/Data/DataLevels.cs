using System.Globalization;
using System.Text;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.Data;

/// <summary>
/// Maps a <see cref="DataTree"/> onto the level model, whatever format it came from. The top level is the root. A
/// map's rows are its keys and a list's rows are its items from 0, each with its type and a preview, and a row that
/// holds a map, a list or a long string drills into it. A YAML alias is a row that refers to its anchored node, which
/// the tree defines once. A stream of several YAML documents has a top level whose rows are the documents.
/// </summary>
/// <remarks>
/// An outline draws no types, so its mapping quotes a string, which tells <c>"1"</c> from <c>1</c>. It also writes the
/// count of a note as <c>6 keys</c> and not <c>{ 6 keys }</c>.
/// </remarks>
internal static class DataLevels
{
	/// <summary>The most characters of a line of a long string's level, which breaks a longer line at a space.</summary>
	public const int LineLength = 72;

	/// <summary>The most characters of a map's or a list's preview before its <c>…</c>. A row is narrower than that.</summary>
	public const int PreviewLength = 200;

	/// <summary>The levels of content in a preview. A map or a list below them shows its count.</summary>
	private const int PreviewDepth = 2;

	private const string Ellipsis = "…";

	public static LevelTree Tree(DataTree data, DataFormat format, bool outline)
	{
		var root = data.Root;
		var note = Join(FormatName(format), Summary(root, outline));
		var top = root.Kind == DataKind.Scalar
			? new Level { Title = "root", Note = note, Rows = [Row("value", root, outline)] }
			: LevelOf("root", root, note, outline);
		var tree = new LevelTree(top);
		foreach (var node in data.Definitions)
		{
			tree.Define(node.Definition!, () => LevelOf(node.Definition!, node, Summary(node, outline), outline));
		}

		return tree;
	}

	/// <summary>
	/// The preview of a node in its row: the content of a map or a list, such as <c>{ street: "12 Harbour Rd" }</c> or
	/// <c>[ "books", "coffee" ]</c>, or a scalar's value. Content goes two levels deep, and a map or a list below them is
	/// its count. A preview longer than <see cref="PreviewLength"/> is cut with <c>…</c>. A string is as it is, or
	/// <paramref name="quoted"/>.
	/// </summary>
	public static string Preview(DataNode node, bool quoted) => node.Kind switch
	{
		DataKind.Map or DataKind.List => Content(node),
		DataKind.Documents => Counts(node),
		DataKind.Alias => Preview(node.Target!, quoted),
		_ when node.IsString => quoted ? QuotedPreview(node.Text) : StringPreview(node.Text),
		_ => node.Text,
	};

	/// <summary>The number of entries of a collection as a preview writes it, such as <c>{ 5 keys }</c> or <c>[ 12 items ]</c>.</summary>
	private static string Counts(DataNode node) => node.Kind switch
	{
		DataKind.Map => $"{{ {Size(node)} }}",
		DataKind.List => $"[ {Size(node)} ]",
		_ => Size(node),
	};

	/// <summary>The size of a node that opens a level, such as <c>5 keys</c>, <c>12 items</c> or <c>84 characters</c>.</summary>
	private static string Size(DataNode node) => node.Kind switch
	{
		DataKind.Map => node.Entries.Count == 1 ? "1 key" : $"{Count(node.Entries.Count)} keys",
		DataKind.List => node.Entries.Count == 1 ? "1 item" : $"{Count(node.Entries.Count)} items",
		DataKind.Documents => node.Entries.Count == 1 ? "1 document" : $"{Count(node.Entries.Count)} documents",
		_ => $"{Count(node.Text.Length)} characters",
	};

	private static string QuotedPreview(string text)
	{
		var quoted = new StringBuilder();
		AppendQuoted(quoted, text.Length == 0 ? "" : StringPreview(text));
		return quoted.ToString();
	}

	private static string Content(DataNode node)
	{
		var text = new StringBuilder();
		AppendCollection(text, node, 1);
		if (text.Length <= PreviewLength)
		{
			return text.ToString();
		}

		var end = char.IsHighSurrogate(text[PreviewLength - 1]) ? PreviewLength - 1 : PreviewLength;
		return string.Concat(text.ToString(0, end).AsSpan().TrimEnd(), Ellipsis);
	}

	/// <summary>Writes a map or a list at <paramref name="depth"/>, and stops once the text is longer than <see cref="PreviewLength"/>.</summary>
	private static void AppendCollection(StringBuilder text, DataNode node, int depth)
	{
		var map = node.Kind == DataKind.Map;
		if (node.Entries.Count == 0)
		{
			text.Append(map ? "{}" : "[]");
			return;
		}

		if (depth > PreviewDepth)
		{
			text.Append(Counts(node));
			return;
		}

		text.Append(map ? "{ " : "[ ");
		for (var i = 0; i < node.Entries.Count && text.Length <= PreviewLength; i++)
		{
			if (i > 0)
			{
				text.Append(", ");
			}

			var entry = node.Entries[i];
			if (map)
			{
				AppendKey(text, entry.Key);
				text.Append(": ");
			}

			AppendValue(text, entry.Value, depth + 1);
		}

		text.Append(map ? " }" : " ]");
	}

	/// <summary>
	/// Writes a value inside a preview. A string is quoted, an alias is its name, such as <c>*base</c>, and any other
	/// scalar, such as a date, is as its format writes it.
	/// </summary>
	private static void AppendValue(StringBuilder text, DataNode node, int depth)
	{
		if (node.Kind == DataKind.Alias)
		{
			text.Append('*').Append(node.Text);
		}
		else if (node.IsCollection)
		{
			AppendCollection(text, node, depth);
		}
		else if (node.IsString)
		{
			AppendQuoted(text, node.Text.Length == 0 ? "" : StringPreview(node.Text));
		}
		else
		{
			text.Append(node.Text);
		}
	}

	/// <summary>Writes a key as it is, or quoted when it is empty, has a space at an end, or holds a character that the preview gives a meaning.</summary>
	private static void AppendKey(StringBuilder text, string key)
	{
		if (key.Length == 0 || char.IsWhiteSpace(key[0]) || char.IsWhiteSpace(key[^1]) || key.AsSpan().IndexOfAny("\"\\,:{}[]\t\r\n") >= 0)
		{
			AppendQuoted(text, key);
		}
		else
		{
			text.Append(key);
		}
	}

	private static void AppendQuoted(StringBuilder text, string value)
	{
		text.Append('"');
		for (var i = 0; i < value.Length && text.Length <= PreviewLength; i++)
		{
			var c = value[i];
			switch (c)
			{
				case '"' or '\\':
					text.Append('\\').Append(c);
					break;
				case '\t':
					text.Append("\\t");
					break;
				case '\r':
					text.Append("\\r");
					break;
				case '\n':
					text.Append("\\n");
					break;
				default:
					text.Append(c);
					break;
			}
		}

		text.Append('"');
	}

	private static Level LevelOf(string title, DataNode node, string note, bool outline)
	{
		if (node.Kind == DataKind.Scalar)
		{
			return TextLevel(title, node, note);
		}

		var rows = new LevelRow[node.Entries.Count];
		for (var i = 0; i < rows.Length; i++)
		{
			var entry = node.Entries[i];
			rows[i] = node.Kind == DataKind.Documents ? DocumentRow(entry.Key, entry.Value, outline) : Row(entry.Key, entry.Value, outline);
		}

		return new Level { Title = title, Note = note, Count = Size(node), Rows = rows };
	}

	private static LevelRow Row(string key, DataNode node, bool outline)
	{
		if (node.Kind == DataKind.Alias)
		{
			var target = node.Target!;
			return new LevelRow
			{
				Name = key,
				Type = target.Type,
				PreviewText = () => Preview(target, outline),
				Badges = [new LevelMark("*" + node.Text, LevelTone.Teal)],
				LevelRows = RowsOf(target),
				Reference = target.Opens ? target.Definition : null,
			};
		}

		return new LevelRow
		{
			Name = key,
			Type = node.Type,
			PreviewText = () => Preview(node, outline),
			Badges = node.Anchor is { } anchor ? [new LevelMark("&" + anchor, LevelTone.Teal)] : [],
			LevelRows = RowsOf(node),
			Child = node.Opens ? () => LevelOf(key, node, Summary(node, outline), outline) : null,
		};
	}

	/// <summary>The rows of the level of a map or a list. The lines of a long string are counted only when its level is built.</summary>
	private static int? RowsOf(DataNode node) => node.IsCollection ? node.Entries.Count : null;

	private static LevelRow DocumentRow(string key, DataNode node, bool outline) => new()
	{
		Name = key,
		Type = node.Type,
		PreviewText = () => Preview(node, outline),
		Badges = node.Anchor is { } anchor ? [new LevelMark("&" + anchor, LevelTone.Teal)] : [],
		LevelRows = RowsOf(node),
		Child = node.Opens ? () => WithCrumb(LevelOf("document " + key, node, Summary(node, outline), outline), key) : null,
	};

	private static Level WithCrumb(Level level, string crumb) =>
		new() { Title = level.Title, Crumb = crumb, Note = level.Note, Count = level.Count, Rows = level.Rows };

	/// <summary>The level of a long string: its lines, each broken at a space into rows of at most <see cref="LineLength"/> characters.</summary>
	private static Level TextLevel(string title, DataNode node, string note)
	{
		var text = node.Text;
		var rows = new List<LevelRow>();
		var start = 0;
		while (start < text.Length)
		{
			var end = text.IndexOf('\n', start);
			if (end < 0)
			{
				end = text.Length;
			}

			AddLine(rows, text.AsSpan(start, end - start));
			start = end + 1;
		}

		return new Level { Title = title, Note = note, Count = Size(node), Rows = rows };
	}

	private static void AddLine(List<LevelRow> rows, ReadOnlySpan<char> line)
	{
		do
		{
			var cut = line.Length;
			var next = line.Length;
			if (line.Length > LineLength)
			{
				var space = line[..(LineLength + 1)].LastIndexOf(' ');
				if (space > 0)
				{
					cut = space;
					next = space + 1;
				}
				else
				{
					cut = char.IsHighSurrogate(line[LineLength - 1]) ? LineLength - 1 : LineLength;
					next = cut;
				}
			}

			var number = Count(rows.Count + 1);
			rows.Add(new LevelRow { Name = line[..cut].ToString(), Key = number });
			line = line[next..];
		}
		while (!line.IsEmpty);
	}

	/// <summary>A level's note: the node's type and its count, such as <c>table · { 3 keys }</c>, or <c>table · 3 keys</c> in an outline.</summary>
	private static string Summary(DataNode node, bool outline) => node.Kind switch
	{
		DataKind.Documents => Size(node),
		DataKind.Map or DataKind.List => Join(node.Type, outline ? Size(node) : Counts(node)),
		DataKind.Scalar when node.IsString => Join(node.Type, Size(node)),
		_ => Join(node.Type, Preview(node, outline)),
	};

	private static string StringPreview(string text)
	{
		if (text.Length == 0)
		{
			return "\"\"";
		}

		var line = text.IndexOf('\n');
		var end = line < 0 ? text.Length : line;
		if (end > DataNode.LongText)
		{
			end = char.IsHighSurrogate(text[DataNode.LongText - 1]) ? DataNode.LongText - 1 : DataNode.LongText;
		}

		return end == text.Length ? text : string.Concat(text.AsSpan(0, end).TrimEnd(), Ellipsis);
	}

	private static string FormatName(DataFormat format) => format switch
	{
		DataFormat.Json => "JSON",
		DataFormat.Yaml => "YAML",
		_ => "TOML",
	};

	private static string Join(string first, string second) => first + " · " + second;

	private static string Count(int count) => count.ToString(CultureInfo.InvariantCulture);
}
