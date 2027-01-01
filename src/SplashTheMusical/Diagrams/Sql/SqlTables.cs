namespace SplashTheMusical.Diagrams.Sql;

/// <summary>The name of a table without its quotes.</summary>
/// <param name="schema">The name before the table's, such as <c>dbo</c>, or <c>null</c>. A database before it is left out.</param>
internal sealed class SqlName(string? schema, string name)
{
	public string? Schema { get; } = schema;

	public string Name { get; } = name;

	public override string ToString() => Schema is null ? Name : $"{Schema}.{Name}";
}

/// <summary>A table of a SQL file, at the line and column of its <c>CREATE</c>.</summary>
internal sealed class SqlTable(SqlName name, int line, int column)
{
	private readonly Dictionary<string, SqlColumn> _byName = new(StringComparer.Ordinal);

	public SqlName Name { get; } = name;

	public int Line { get; } = line;

	public int Column { get; } = column;

	public string? Comment { get; set; }

	/// <summary>The columns in their order. It is empty when the file does not say them, as for <c>CREATE TABLE a AS SELECT</c>.</summary>
	public List<SqlColumn> Columns { get; } = [];

	/// <summary>The primary key and the unique keys, with those of the unique indexes that cover the whole table.</summary>
	public List<SqlKey> Keys { get; } = [];

	public List<SqlForeignKey> ForeignKeys { get; } = [];

	/// <summary>The column of <paramref name="name"/>, in upper or lower case, or <c>null</c>.</summary>
	public SqlColumn? Find(string name) => _byName.GetValueOrDefault(name.ToUpperInvariant());

	/// <summary>Adds <paramref name="column"/> at <paramref name="at"/>, and gives <c>false</c> when the table has one of its name.</summary>
	public bool Add(SqlColumn column, int at)
	{
		if (!_byName.TryAdd(column.Name.ToUpperInvariant(), column))
		{
			return false;
		}

		Columns.Insert(at, column);
		return true;
	}

	/// <summary>Makes each column of the primary key one that may not be null.</summary>
	public void RequirePrimaryKey()
	{
		foreach (var key in Keys)
		{
			foreach (var name in key.Columns)
			{
				if (key.IsPrimary && Find(name) is { } column)
				{
					column.IsNullable = false;
				}
			}
		}
	}
}

internal sealed class SqlColumn(string name, int line, int column)
{
	/// <summary>The name without its quotes.</summary>
	public string Name { get; } = name;

	public int Line { get; } = line;

	public int Column { get; } = column;

	/// <summary>
	/// The type as the file writes it, with its length, such as <c>numeric(10,2)</c>. Each run of space and comments is one
	/// space, and the brackets of a name such as <c>[int]</c> are left out. It is empty for a column without one.
	/// </summary>
	public string Type { get; set; } = "";

	/// <summary>Whether the column may be null, because neither <c>NOT NULL</c> nor the primary key says otherwise.</summary>
	public bool IsNullable { get; set; } = true;

	public string? Comment { get; set; }
}

/// <summary>A primary key or a unique key.</summary>
internal sealed class SqlKey(bool isPrimary, IReadOnlyList<string> columns)
{
	public bool IsPrimary { get; } = isPrimary;

	/// <summary>The names of the columns as the key writes them, without their quotes.</summary>
	public IReadOnlyList<string> Columns { get; } = columns;
}

/// <summary>A foreign key, at the line and column of its <c>REFERENCES</c>.</summary>
internal sealed class SqlForeignKey(IReadOnlyList<string> columns, SqlName table, IReadOnlyList<string> references, int line, int column)
{
	public int Line { get; } = line;

	public int Column { get; } = column;

	/// <summary>The names of the columns as the key writes them, without their quotes.</summary>
	public IReadOnlyList<string> Columns { get; } = columns;

	/// <summary>The table the key references, as the key writes it.</summary>
	public SqlName Table { get; } = table;

	/// <summary>The columns the key references. It is empty when the key leaves them out, which means the primary key.</summary>
	public IReadOnlyList<string> References { get; } = references;

	/// <summary>The table of the file that <see cref="Table"/> names, or <c>null</c> when the file creates none or it was not read.</summary>
	public SqlTable? Target { get; set; }
}
