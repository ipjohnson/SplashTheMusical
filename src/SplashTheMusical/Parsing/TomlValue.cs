namespace SplashTheMusical.Parsing;

/// <summary>The types of a TOML value, as TOML 1.0 names them.</summary>
internal enum TomlValueKind : byte
{
	String,
	Integer,
	Float,
	Boolean,
	OffsetDateTime,
	LocalDateTime,
	LocalDate,
	LocalTime,
	Array,
	Table,
}

/// <summary>How a table was made, which decides what may add keys to it later.</summary>
internal enum TomlTableOrigin : byte
{
	/// <summary>The document's root table.</summary>
	Root,

	/// <summary>Named only as a prefix of a <c>[table]</c> header's key. A later header may still define it.</summary>
	Implicit,

	/// <summary>Defined by a <c>[table]</c> header, or an element of an array of tables.</summary>
	Header,

	/// <summary>Made by a dotted key of a key/value line. Only another dotted key may add a key to it.</summary>
	Dotted,

	/// <summary>An inline table. Nothing may add a key to it, or to a table inside it.</summary>
	Inline,
}

/// <summary>
/// The fields of a TOML date or time. Which fields a value has depends on its <see cref="TomlValueKind"/>: a local date
/// has no time, a local time no date, and only an offset date-time has <see cref="OffsetMinutes"/>. Digits of a fraction
/// past the ninth are dropped from <see cref="Nanosecond"/>.
/// </summary>
internal readonly struct TomlDateTime(
	int year,
	int month,
	int day,
	int hour,
	int minute,
	int second,
	int nanosecond,
	int offsetMinutes)
{
	public int Year { get; } = year;

	public int Month { get; } = month;

	public int Day { get; } = day;

	public int Hour { get; } = hour;

	public int Minute { get; } = minute;

	public int Second { get; } = second;

	public int Nanosecond { get; } = nanosecond;

	public int OffsetMinutes { get; } = offsetMinutes;
}

/// <summary>
/// A value <see cref="TomlReader"/> read: a scalar, an array or a table. A table keeps its keys in the order the source
/// gives them. <see cref="Line"/> and <see cref="Column"/> are the place of the value's first character, and
/// <see cref="KeyLine"/> and <see cref="KeyColumn"/> the place of the key that names it in its table.
/// </summary>
internal sealed class TomlValue
{
	private readonly string? _text;
	private readonly long _integer;
	private readonly double _float;
	private readonly bool _boolean;
	private readonly TomlDateTime _dateTime;
	private readonly List<TomlValue>? _items;
	private readonly OrderedDictionary<string, TomlValue>? _entries;

	private TomlValue(TomlValueKind kind, int line, int column)
	{
		Kind = kind;
		Line = line;
		Column = column;
	}

	private TomlValue(TomlValueKind kind, int line, int column, string text)
		: this(kind, line, column) => _text = text;

	private TomlValue(long value, int line, int column)
		: this(TomlValueKind.Integer, line, column) => _integer = value;

	private TomlValue(double value, int line, int column)
		: this(TomlValueKind.Float, line, column) => _float = value;

	private TomlValue(bool value, int line, int column)
		: this(TomlValueKind.Boolean, line, column) => _boolean = value;

	private TomlValue(TomlValueKind kind, TomlDateTime value, string text, int line, int column)
		: this(kind, line, column, text) => _dateTime = value;

	private TomlValue(List<TomlValue> items, int line, int column)
		: this(TomlValueKind.Array, line, column) => _items = items;

	private TomlValue(TomlTableOrigin origin, int line, int column)
		: this(TomlValueKind.Table, line, column)
	{
		_entries = [];
		Origin = origin;
	}

	public TomlValueKind Kind { get; }

	public int Line { get; private set; }

	public int Column { get; private set; }

	/// <summary>The line of the key that names the value in its table, or 0 for an item of an array or the root.</summary>
	public int KeyLine { get; private set; }

	public int KeyColumn { get; private set; }

	/// <summary>The text of a string, without its quotes and with its escapes decoded, or the source text of a date or time.</summary>
	public string Text => _text ?? throw WrongKind(TomlValueKind.String);

	public long Integer => Kind == TomlValueKind.Integer ? _integer : throw WrongKind(TomlValueKind.Integer);

	public double Float => Kind == TomlValueKind.Float ? _float : throw WrongKind(TomlValueKind.Float);

	public bool Boolean => Kind == TomlValueKind.Boolean ? _boolean : throw WrongKind(TomlValueKind.Boolean);

	public TomlDateTime DateTime => IsDateTime ? _dateTime : throw WrongKind(TomlValueKind.OffsetDateTime);

	public IReadOnlyList<TomlValue> Items => _items ?? throw WrongKind(TomlValueKind.Array);

	/// <summary>Whether the array holds the tables of <c>[[name]]</c> headers, which a later header may add to.</summary>
	public bool IsArrayOfTables { get; internal set; }

	public IReadOnlyDictionary<string, TomlValue> Entries => _entries ?? throw WrongKind(TomlValueKind.Table);

	/// <summary>How a table was made. A later header may change <see cref="TomlTableOrigin.Implicit"/> to <see cref="TomlTableOrigin.Header"/>.</summary>
	public TomlTableOrigin Origin { get; internal set; }

	public bool IsDateTime => Kind is TomlValueKind.OffsetDateTime or TomlValueKind.LocalDateTime or TomlValueKind.LocalDate or TomlValueKind.LocalTime;

	/// <summary>The value of <paramref name="key"/> in a table, or <c>null</c> when the key is missing or this is not a table.</summary>
	public TomlValue? this[string key] => _entries is not null && _entries.TryGetValue(key, out var value) ? value : null;

	/// <summary>The key and value of entry <paramref name="index"/> of a table.</summary>
	public KeyValuePair<string, TomlValue> EntryAt(int index) => (_entries ?? throw WrongKind(TomlValueKind.Table)).GetAt(index);

	public static TomlValue FromString(string value, int line, int column) => new(TomlValueKind.String, line, column, value);

	public static TomlValue FromInteger(long value, int line, int column) => new(value, line, column);

	public static TomlValue FromFloat(double value, int line, int column) => new(value, line, column);

	public static TomlValue FromBoolean(bool value, int line, int column) => new(value, line, column);

	/// <summary>A date or time of <paramref name="kind"/>, which is one of the four date and time kinds.</summary>
	public static TomlValue FromDateTime(TomlValueKind kind, TomlDateTime value, string text, int line, int column) =>
		new(kind, value, text, line, column);

	public static TomlValue NewArray(int line, int column) => new([], line, column);

	public static TomlValue NewTable(TomlTableOrigin origin, int line, int column) => new(origin, line, column);

	internal void Add(TomlValue item) => (_items ?? throw WrongKind(TomlValueKind.Array)).Add(item);

	/// <summary>Adds <paramref name="value"/> under <paramref name="key"/>, or returns <c>false</c> when the table has the key.</summary>
	internal bool TryAdd(string key, TomlValue value, int keyLine, int keyColumn)
	{
		if (!(_entries ?? throw WrongKind(TomlValueKind.Table)).TryAdd(key, value))
		{
			return false;
		}

		value.KeyLine = keyLine;
		value.KeyColumn = keyColumn;
		return true;
	}

	/// <summary>
	/// Defines an <see cref="TomlTableOrigin.Implicit"/> table by the header at <paramref name="line"/> and
	/// <paramref name="column"/>, whose key part that names the table is at <paramref name="keyLine"/> and
	/// <paramref name="keyColumn"/>.
	/// </summary>
	internal void DefineByHeader(int line, int column, int keyLine, int keyColumn)
	{
		Origin = TomlTableOrigin.Header;
		Line = line;
		Column = column;
		KeyLine = keyLine;
		KeyColumn = keyColumn;
	}

	/// <summary>The type's name as TOML gives it, such as <c>offset date-time</c>, or <c>inline table</c> and <c>array of tables</c>.</summary>
	public string TypeName => Kind switch
	{
		TomlValueKind.String => "string",
		TomlValueKind.Integer => "integer",
		TomlValueKind.Float => "float",
		TomlValueKind.Boolean => "boolean",
		TomlValueKind.OffsetDateTime => "offset date-time",
		TomlValueKind.LocalDateTime => "local date-time",
		TomlValueKind.LocalDate => "local date",
		TomlValueKind.LocalTime => "local time",
		TomlValueKind.Array => IsArrayOfTables ? "array of tables" : "array",
		_ => Origin == TomlTableOrigin.Inline ? "inline table" : "table",
	};

	private InvalidOperationException WrongKind(TomlValueKind expected) =>
		new($"The TOML value's kind is {Kind}, not {expected}.");
}
