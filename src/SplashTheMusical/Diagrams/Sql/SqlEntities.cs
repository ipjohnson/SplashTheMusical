using System.Text;
using SplashTheMusical.Diagrams.Er;

namespace SplashTheMusical.Diagrams.Sql;

/// <summary>
/// Maps the tables of a SQL file onto an <see cref="ErDocument"/>: an entity per table with an attribute per column, then
/// an entity for each table that only a foreign key names, then a relationship per foreign key from the table it
/// references. <c>docs/sql.md</c> says what each end of a line means.
/// </summary>
internal static class SqlEntities
{
	/// <summary>The most characters of a type, such as an <c>enum</c> with its values. A longer one is cut.</summary>
	private const int LongestType = 40;

	/// <summary>The most characters of a comment. A longer one is cut.</summary>
	private const int LongestComment = 60;

	/// <summary>A space that an entity keeps, for a cell of a column without a type.</summary>
	private const string BlankCell = "\u00A0";

	public static ErDocument Build(IReadOnlyList<SqlTable> tables, Checkpoint checkpoint)
	{
		var showsSchema = UsesSchemas(tables);
		var document = new ErDocument();
		foreach (var table in tables)
		{
			document.Statements.Add(Entity(table, showsSchema));
		}

		// The names of the tables the file does not create, by their upper case.
		var missing = new Dictionary<string, string>(StringComparer.Ordinal);
		var lines = new List<ErStatement>();
		foreach (var table in tables)
		{
			var name = NameOf(table.Name, showsSchema);
			foreach (var key in table.ForeignKeys)
			{
				checkpoint.Check(key.Line, key.Column);
				var references = NameOf(key.Target?.Name ?? key.Table, showsSchema);
				if (key.Target is null)
				{
					var upper = references.ToUpperInvariant();
					if (missing.TryGetValue(upper, out var first))
					{
						references = first;
					}
					else
					{
						missing.Add(upper, references);
						document.Statements.Add(Named(references));
					}
				}

				lines.Add(Line(table, name, key, references));
			}
		}

		document.Statements.AddRange(lines);
		return document;
	}

	/// <summary>Whether the tables are of more than one schema. The tables without a schema count as one more.</summary>
	private static bool UsesSchemas(IReadOnlyList<SqlTable> tables)
	{
		string? schema = null;
		var hasDefault = false;
		foreach (var table in tables)
		{
			hasDefault |= table.Name.Schema is null;
			if (IsOther(table.Name.Schema, ref schema))
			{
				return true;
			}

			foreach (var key in table.ForeignKeys)
			{
				if (key.Target is null && IsOther(key.Table.Schema, ref schema))
				{
					return true;
				}
			}
		}

		return hasDefault && schema is not null;
	}

	/// <summary>Whether <paramref name="name"/> is a schema other than <paramref name="schema"/>, which the first one sets.</summary>
	private static bool IsOther(string? name, ref string? schema)
	{
		schema ??= name;
		return name is not null && !string.Equals(name, schema, StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>The name of an entity. With the schema before it, a name with a <c>.</c> of its own keeps its quotes.</summary>
	private static string NameOf(SqlName name, bool showsSchema)
	{
		if (!showsSchema)
		{
			return name.Name.Length == 0 ? "\"\"" : name.Name;
		}

		return name.Schema is null ? Part(name.Name) : $"{Part(name.Schema)}.{Part(name.Name)}";
	}

	private static string Part(string name) => name.Length == 0 || name.Contains('.', StringComparison.Ordinal) ? $"\"{name}\"" : name;

	private static ErEntity Named(string name)
	{
		var label = Cell(name);
		if (label.Length == 0)
		{
			label = "\"\"";
		}

		return new ErEntity(name) { Alias = label == name ? null : label };
	}

	private static ErEntity Entity(SqlTable table, bool showsSchema)
	{
		var (primary, foreign, unique) = (new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal));
		foreach (var key in table.Keys)
		{
			AddTo(key.IsPrimary ? primary : unique, key.Columns);
		}

		foreach (var key in table.ForeignKeys)
		{
			AddTo(foreign, key.Columns);
		}

		var attributes = new List<ErAttribute>(table.Columns.Count);
		foreach (var column in table.Columns)
		{
			var type = Cell(Cut(OneLine(column.Type), LongestType));
			var name = Cell(OneLine(column.Name));
			var comment = column.Comment is null ? "" : Cell(Cut(OneLine(column.Comment), LongestComment));
			var attribute = new ErAttribute(type.Length == 0 ? BlankCell : type, name.Length == 0 ? "\"\"" : name) { Comment = comment.Length == 0 ? null : comment };
			var upper = column.Name.ToUpperInvariant();
			if (primary.Contains(upper))
			{
				attribute.Keys.Add("PK");
			}

			if (foreign.Contains(upper))
			{
				attribute.Keys.Add("FK");
			}

			if (unique.Contains(upper))
			{
				attribute.Keys.Add("UK");
			}

			attributes.Add(attribute);
		}

		var entity = Named(NameOf(table.Name, showsSchema));
		entity.Attributes = attributes;
		return entity;
	}

	private static void AddTo(HashSet<string> names, IReadOnlyList<string> columns)
	{
		foreach (var column in columns)
		{
			names.Add(column.ToUpperInvariant());
		}
	}

	/// <summary>The line of <paramref name="key"/> from the table it references to <paramref name="table"/>, which has it.</summary>
	private static ErRelationship Line(SqlTable table, string name, SqlForeignKey key, string references)
	{
		var columns = new HashSet<string>(StringComparer.Ordinal);
		AddTo(columns, key.Columns);

		// A row with a null in one of the columns references nothing.
		var mayBeNull = false;
		foreach (var column in key.Columns)
		{
			mayBeNull |= table.Find(column) is not { IsNullable: false };
		}

		// Two rows cannot have the same values in columns that hold a whole key.
		var isUnique = false;
		var inPrimary = new HashSet<string>(StringComparer.Ordinal);
		foreach (var own in table.Keys)
		{
			isUnique |= HoldsAll(columns, own.Columns);
			if (own.IsPrimary)
			{
				AddTo(inPrimary, own.Columns);
			}
		}

		return new ErRelationship(references, name, Literal(string.Join(", ", key.Columns)))
		{
			CardinalityA = mayBeNull ? ErCardinality.ZeroOrOne : ErCardinality.OnlyOne,
			CardinalityB = isUnique ? ErCardinality.ZeroOrOne : ErCardinality.ZeroOrMore,
			Identifying = HoldsAll(inPrimary, key.Columns),
		};
	}

	private static bool HoldsAll(HashSet<string> names, IReadOnlyList<string> columns)
	{
		foreach (var column in columns)
		{
			if (!names.Contains(column.ToUpperInvariant()))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary><paramref name="text"/> with each run of white space and control characters as one space, and none at its ends.</summary>
	private static string OneLine(string text)
	{
		var line = new StringBuilder(text.Length);
		var hasSpace = false;
		foreach (var c in text)
		{
			if (char.IsWhiteSpace(c) || char.IsControl(c))
			{
				hasSpace = line.Length > 0;
				continue;
			}

			if (hasSpace)
			{
				line.Append(' ');
				hasSpace = false;
			}

			line.Append(c);
		}

		return line.ToString();
	}

	private static string Cut(string text, int length)
	{
		if (text.Length <= length)
		{
			return text;
		}

		var end = length - 1;
		if (char.IsHighSurrogate(text[end - 1]))
		{
			end--;
		}

		return text[..end].TrimEnd() + "…";
	}

	/// <summary>
	/// <paramref name="text"/> as an entity draws it in its title or in a cell. An entity reads a pair of <c>~</c> as <c>&lt;</c> and
	/// <c>&gt;</c> and has no escape for it, so the character that looks like it takes its place.
	/// </summary>
	private static string Cell(string text)
	{
		var at = text.IndexOf('~', StringComparison.Ordinal);
		var isPair = at >= 0 && text.IndexOf('~', at + 1) >= 0;
		return Literal(isPair ? text.Replace('~', '\u223C') : text);
	}

	/// <summary>
	/// The label that draws <paramref name="text"/> as it is. ER's labels are Markdown with HTML, entity codes such as
	/// <c>#35;</c> and icons such as <c>fa:fa-car</c>. An empty HTML comment keeps the characters of a code or an icon apart.
	/// </summary>
	private static string Literal(string text)
	{
		text = OneLine(text);
		var label = new StringBuilder(text.Length);
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			switch (c)
			{
				case '&':
					label.Append("&amp;");
					break;
				case '<':
					label.Append("&lt;");
					break;
				case '>':
					label.Append("&gt;");
					break;
				case '\\' or '*':
				case '_' when !IsLetterOrDigit(text, i - 1) || !IsLetterOrDigit(text, i + 1):
					label.Append('\\').Append(c);
					break;
				case '#' when text.IndexOf(';', i) >= 0:
				case ':' when text.AsSpan(i + 1).StartsWith("fa-", StringComparison.Ordinal):
					label.Append(c).Append("<!---->");
					break;
				default:
					label.Append(c);
					break;
			}
		}

		return label.ToString();
	}

	private static bool IsLetterOrDigit(string text, int at) => at >= 0 && at < text.Length && char.IsLetterOrDigit(text[at]);
}
