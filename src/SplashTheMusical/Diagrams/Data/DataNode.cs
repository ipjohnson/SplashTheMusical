namespace SplashTheMusical.Diagrams.Data;

/// <summary>What a <see cref="DataNode"/> is, whatever format it came from.</summary>
internal enum DataKind
{
	/// <summary>A JSON object, a YAML mapping or a TOML table. Its entries are its keys.</summary>
	Map,

	/// <summary>A JSON or TOML array or a YAML sequence. Its entries are its items, keyed from 0.</summary>
	List,

	/// <summary>A YAML stream of more than one document. Its entries are the documents, keyed from 0.</summary>
	Documents,

	/// <summary>A string, a number, a boolean, a null, a date or a time.</summary>
	Scalar,

	/// <summary>A YAML alias, which refers to <see cref="DataNode.Target"/>.</summary>
	Alias,
}

/// <summary>One key of a map, one item of a list or one document of a stream, and its value.</summary>
internal readonly struct DataEntry(string key, DataNode value)
{
	public string Key { get; } = key;

	public DataNode Value { get; } = value;
}

/// <summary>
/// A node of a data document, mapped from the tree of its format's reader, which is all <see cref="DataLevels"/> reads.
/// </summary>
internal sealed class DataNode
{
	/// <summary>The most characters of a string a row shows whole. A longer string is a level of its own.</summary>
	public const int LongText = 60;

	private DataNode(DataKind kind, string type)
	{
		Kind = kind;
		Type = type;
	}

	public DataKind Kind { get; }

	/// <summary>The type's name as the format names it, such as <c>object</c>, <c>mapping</c> or <c>offset date-time</c>.</summary>
	public string Type { get; }

	/// <summary>The text of a scalar: a string's value, or a number, boolean, null, date or time as the format writes it.</summary>
	public string Text { get; private init; } = "";

	/// <summary>Whether the scalar is a string, whose text may be long enough to be a level of its own.</summary>
	public bool IsString { get; private init; }

	/// <summary>The entries of a map, a list or a stream, in the order of the source.</summary>
	public IReadOnlyList<DataEntry> Entries { get; private init; } = [];

	/// <summary>The name of the YAML anchor on the node, or <c>null</c>.</summary>
	public string? Anchor { get; set; }

	/// <summary>
	/// The name a reference to the anchored node opens it by, unique in the document, which <see cref="DataReader"/> gives
	/// a node that opens a level and that an alias refers to. <c>null</c> for any other node.
	/// </summary>
	public string? Definition { get; set; }

	/// <summary>The node an alias refers to, or <c>null</c> for any other kind.</summary>
	public DataNode? Target { get; private init; }

	public bool IsCollection => Kind is DataKind.Map or DataKind.List or DataKind.Documents;

	/// <summary>Whether a string is long: longer than <see cref="LongText"/> or of more than one line.</summary>
	public bool IsLong => IsString && (Text.Length > LongText || Text.Contains('\n', StringComparison.Ordinal));

	/// <summary>Whether a row of the node opens a level: a collection with entries, or a long string.</summary>
	public bool Opens => (IsCollection && Entries.Count > 0) || IsLong;

	public static DataNode Scalar(string type, string text, bool isString = false) =>
		new(DataKind.Scalar, type) { Text = text, IsString = isString };

	public static DataNode Map(string type, List<DataEntry> entries) => new(DataKind.Map, type) { Entries = entries };

	public static DataNode List(string type, List<DataEntry> items) => new(DataKind.List, type) { Entries = items };

	public static DataNode Documents(List<DataEntry> documents) => new(DataKind.Documents, "stream") { Entries = documents };

	/// <summary>An alias named <paramref name="name"/> of <paramref name="target"/>.</summary>
	public static DataNode Alias(string name, DataNode target) => new(DataKind.Alias, target.Type) { Text = name, Target = target };
}
