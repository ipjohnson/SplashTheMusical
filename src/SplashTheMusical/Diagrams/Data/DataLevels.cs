using System.Globalization;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.Data;

/// <summary>
/// Maps a <see cref="DataTree"/> onto the level model, whatever format it came from. The top level is the root. A
/// map's rows are its keys and a list's rows are its items from 0, each with its type and a preview, and a row that
/// holds a map, a list or a long string drills into it. A YAML alias is a row that refers to its anchored node, which
/// the tree defines once. A stream of several YAML documents has a top level whose rows are the documents.
/// </summary>
internal static class DataLevels
{
	/// <summary>The most characters of a line of a long string's level, which breaks a longer line at a space.</summary>
	public const int LineLength = 72;

	private const string Ellipsis = "…";

	public static LevelTree Tree(DataTree data, DataFormat format)
	{
		var root = data.Root;
		var note = Join(FormatName(format), Summary(root));
		var top = root.Kind == DataKind.Scalar
			? new Level { Title = "root", Note = note, Rows = [Row("value", root)] }
			: LevelOf("root", root, note);
		var tree = new LevelTree(top);
		foreach (var node in data.Definitions)
		{
			tree.Define(node.Definition!, () => LevelOf(node.Definition!, node, Summary(node)));
		}

		return tree;
	}

	/// <summary>The preview of a node in its row, such as <c>{ 5 keys }</c>, <c>[ 12 items ]</c> or the value.</summary>
	public static string Preview(DataNode node) => node.Kind switch
	{
		DataKind.Map => node.Entries.Count == 1 ? "{ 1 key }" : $"{{ {Count(node.Entries.Count)} keys }}",
		DataKind.List => node.Entries.Count == 1 ? "[ 1 item ]" : $"[ {Count(node.Entries.Count)} items ]",
		DataKind.Documents => node.Entries.Count == 1 ? "1 document" : $"{Count(node.Entries.Count)} documents",
		DataKind.Alias => Preview(node.Target!),
		_ when node.IsString => StringPreview(node.Text),
		_ => node.Text,
	};

	private static Level LevelOf(string title, DataNode node, string note)
	{
		if (node.Kind == DataKind.Scalar)
		{
			return TextLevel(title, node.Text, note);
		}

		var rows = new LevelRow[node.Entries.Count];
		for (var i = 0; i < rows.Length; i++)
		{
			var entry = node.Entries[i];
			rows[i] = node.Kind == DataKind.Documents ? DocumentRow(entry.Key, entry.Value) : Row(entry.Key, entry.Value);
		}

		return new Level { Title = title, Note = note, Rows = rows };
	}

	private static LevelRow Row(string key, DataNode node)
	{
		if (node.Kind == DataKind.Alias)
		{
			var target = node.Target!;
			return new LevelRow
			{
				Name = key,
				Type = target.Type,
				Preview = Preview(target),
				Badges = [new LevelMark("*" + node.Text, LevelTone.Teal)],
				Reference = target.Opens ? target.Definition : null,
			};
		}

		return new LevelRow
		{
			Name = key,
			Type = node.Type,
			Preview = Preview(node),
			Badges = node.Anchor is { } anchor ? [new LevelMark("&" + anchor, LevelTone.Teal)] : [],
			Child = node.Opens ? () => LevelOf(key, node, Summary(node)) : null,
		};
	}

	private static LevelRow DocumentRow(string key, DataNode node) => new()
	{
		Name = key,
		Type = node.Type,
		Preview = Preview(node),
		Badges = node.Anchor is { } anchor ? [new LevelMark("&" + anchor, LevelTone.Teal)] : [],
		Child = node.Opens ? () => WithCrumb(LevelOf("document " + key, node, Summary(node)), key) : null,
	};

	private static Level WithCrumb(Level level, string crumb) =>
		new() { Title = level.Title, Crumb = crumb, Note = level.Note, Rows = level.Rows };

	/// <summary>The level of a long string: its lines, each broken at a space into rows of at most <see cref="LineLength"/> characters.</summary>
	private static Level TextLevel(string title, string text, string note)
	{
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

		return new Level { Title = title, Note = note, Rows = rows };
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

	/// <summary>A level's note: the node's type and its preview, such as <c>table · { 3 keys }</c>.</summary>
	private static string Summary(DataNode node) => node.Kind switch
	{
		DataKind.Documents => Preview(node),
		DataKind.Scalar when node.IsString => $"{node.Type} · {Count(node.Text.Length)} characters",
		_ => Join(node.Type, Preview(node)),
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
