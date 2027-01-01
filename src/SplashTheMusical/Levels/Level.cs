namespace SplashTheMusical.Levels;

/// <summary>
/// One level of a tree that is drawn one level at a time, as a list in a frame of fixed size under breadcrumbs. It knows
/// nothing of the format the tree came from, so an OpenAPI document and a data document map onto the same model.
/// </summary>
internal sealed class Level
{
	public required string Title { get; init; }

	/// <summary>The level's text in the breadcrumbs. Default: <c>null</c>, which shows <see cref="Title"/>.</summary>
	public string? Crumb { get; init; }

	/// <summary>A line under the title, such as a description. Default: none.</summary>
	public string? Note { get; init; }

	/// <summary>
	/// The level's size, such as <c>2 keys</c>, which an outline shows on the row that has the level open in place.
	/// Default: none, and that row keeps its <see cref="LevelRow.Preview"/>.
	/// </summary>
	public string? Count { get; init; }

	public IReadOnlyList<LevelRow> Rows { get; init; } = [];

	/// <summary>
	/// The switch of row filters, such as an OpenAPI schema's required, all, request and response fields. Default: none,
	/// and every row shows.
	/// </summary>
	public IReadOnlyList<LevelFilter> Filters { get; init; } = [];

	/// <summary>
	/// The schema whose fields the level lists, or for a request body's level the one of its first media type that has one.
	/// The form of a level is made from it. Default: none.
	/// </summary>
	public MermaidValue? Schema { get; init; }

	/// <summary>The index in <see cref="Filters"/> of the filter a level shows first.</summary>
	public int DefaultFilter { get; init; }

	public string CrumbText => Crumb ?? Title;

	/// <summary>The rows that the filter at <paramref name="filter"/> in <see cref="Filters"/> keeps, in order.</summary>
	/// <exception cref="ArgumentOutOfRangeException">A level with filters is given an index outside them.</exception>
	public IReadOnlyList<LevelRow> RowsOf(int filter)
	{
		if (Filters.Count == 0)
		{
			return Rows;
		}
		ArgumentOutOfRangeException.ThrowIfNegative(filter);
		ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(filter, Filters.Count);
		var kept = new List<LevelRow>();
		var keep = Filters[filter];
		for (var i = 0; i < Rows.Count; i++)
		{
			if (keep.Includes(Rows[i]))
			{
				kept.Add(Rows[i]);
			}
		}
		return kept;
	}
}

/// <summary>One filter of a level's switch: its name on the switch and the rows it keeps.</summary>
internal sealed class LevelFilter
{
	private readonly Func<LevelRow, bool> _includes;

	public LevelFilter(string name, Func<LevelRow, bool> includes)
	{
		Name = name;
		_includes = includes;
	}

	public string Name { get; }

	public bool Includes(LevelRow row) => _includes(row);
}

/// <summary>
/// One row of a <see cref="Level"/>: its cells, and whether it drills to a child level, refers to a named definition of
/// its <see cref="LevelTree"/>, or is a leaf.
/// </summary>
internal sealed class LevelRow
{
	private readonly Func<Level>? _child;
	private readonly string? _reference;
	private string? _preview;
	private Level? _childLevel;

	public required string Name { get; init; }

	/// <summary>
	/// The text a focus names the row by. Default: <c>null</c>, which is <see cref="Name"/>. It may differ from the name,
	/// as a path row named <c>{id}</c> has the key <c>/{id}</c>.
	/// </summary>
	public string? Key { get; init; }

	/// <summary>
	/// The row's number, such as a protobuf field's. The numbers of a level stand in a column of their own before the names.
	/// Default: none, and a level without a number has no column.
	/// </summary>
	public string? Number { get; init; }

	/// <summary>
	/// How many rows above it the row stands under, such as 1 for a field of a protobuf <c>oneof</c>, and 2 for an element
	/// of a choice that an XML Schema's base type has. A line for each joins the rows that stand under it. Default: 0.
	/// </summary>
	public int Nesting { get; init; }

	/// <summary>
	/// Whether the row's key continues the focus segment that named the row above it in the trail, as the segments of a
	/// path do: <c>/plans</c>, then <c>/{id}</c>, are named by the one segment <c>/plans/{id}</c>.
	/// </summary>
	public bool Continues { get; init; }

	/// <summary>Texts drawn as dark pills, such as a path's <c>{param}</c>.</summary>
	public IReadOnlyList<string> Pills { get; init; } = [];

	/// <summary>Coloured chips, such as an operation's methods or an enum's values.</summary>
	public IReadOnlyList<LevelMark> Chips { get; init; } = [];

	/// <summary>
	/// Whether a name too long for the row is cut to leave room for the chips, as a channel's address is for its actions.
	/// Default: <c>false</c>, and the chips that do not fit after the name are counted instead.
	/// </summary>
	public bool KeepsChips { get; init; }

	/// <summary>Coloured badges, such as a response's status.</summary>
	public IReadOnlyList<LevelMark> Badges { get; init; } = [];

	public string? Type { get; init; }

	/// <summary>A short text after the type, such as a value, a count or a summary.</summary>
	public string? Preview
	{
		get => _preview ??= PreviewText?.Invoke();
		init => _preview = value;
	}

	/// <summary>
	/// Builds <see cref="Preview"/> on its first read, so a row that is not drawn costs none. Default: none, and
	/// <see cref="Preview"/> is the text it was set to.
	/// </summary>
	public Func<string>? PreviewText { get; init; }

	public LevelRowFlags Flags { get; init; }

	/// <summary>
	/// Builds the level the row drills to. It runs on the first drill and its level is kept, so a level is built only when
	/// a trail reaches it. It and <see cref="Reference"/> are not both set.
	/// </summary>
	public Func<Level>? Child
	{
		get => _child;
		init
		{
			if (value is not null && _reference is not null)
			{
				throw new InvalidOperationException($"The row '{Name}' refers to '{_reference}' and cannot drill to a child level too.");
			}
			_child = value;
		}
	}

	/// <summary>
	/// The name of the <see cref="LevelTree"/> definition the row refers to, such as a schema. Every reference to a name
	/// opens the same level. A viewer's drill on a reference to a level already on the trail goes back up to it, as
	/// <see cref="LevelTrail.DepthOf"/> gives, so a cycle of references never deepens the trail. It and
	/// <see cref="Child"/> are not both set.
	/// </summary>
	public string? Reference
	{
		get => _reference;
		init
		{
			if (value is not null && _child is not null)
			{
				throw new InvalidOperationException($"The row '{Name}' drills to a child level and cannot refer to '{value}' too.");
			}
			_reference = value;
		}
	}

	/// <summary>
	/// The number of rows of the level the row opens, where the mapping knows it without building the level. Default:
	/// <c>null</c>, not known.
	/// </summary>
	public int? LevelRows { get; init; }

	public string TrailKey => Key ?? Name;

	public LevelRowKind Kind => _child is not null ? LevelRowKind.Child : _reference is not null ? LevelRowKind.Reference : LevelRowKind.Leaf;

	/// <summary>The level <see cref="Child"/> builds, built once. <c>null</c> for a row that has no child.</summary>
	public Level? ChildLevel()
	{
		if (_child is null)
		{
			return null;
		}
		var level = _childLevel;
		if (level is not null)
		{
			return level;
		}
		var made = _child();
		return Interlocked.CompareExchange(ref _childLevel, made, null) ?? made;
	}
}

internal enum LevelRowKind
{
	Leaf,
	Child,
	Reference,
}

[Flags]
internal enum LevelRowFlags
{
	None = 0,
	Required = 1,
	ReadOnly = 2,
	WriteOnly = 4,
	Nullable = 8,
	Deprecated = 16,
}

/// <summary>A chip or a badge: its text and the colour it is drawn in.</summary>
internal readonly struct LevelMark(string text, LevelTone tone = LevelTone.Neutral)
{
	public string Text { get; } = text;

	public LevelTone Tone { get; } = tone;
}

/// <summary>The colour of a <see cref="LevelMark"/>. A look picks the shade of each.</summary>
internal enum LevelTone
{
	Neutral,
	Blue,
	Green,
	Orange,
	Teal,
	Red,
	Amber,
	Grey,
}
