using System.Text;
using Kind = SplashTheMusical.Diagrams.Sql.SqlTokenKind;

namespace SplashTheMusical.Diagrams.Sql;

/// <content>The part that reads a <c>CREATE TABLE</c> and an <c>ALTER TABLE</c>.</content>
internal ref partial struct SqlReader
{
	/// <summary>Reads a <c>CREATE TABLE</c> after those words. The statement starts at <paramref name="start"/>.</summary>
	private void ReadTable(SqlToken start)
	{
		_isReading = true;
		var mayExist = Keyword is "IF";
		SkipIfExists();
		var name = ReadName("the name of the table");
		var table = new SqlTable(name ?? new SqlName(null, ""), start.Line, start.Column);
		if (name is not null)
		{
			ReadBody(table);
		}

		_isReading = false;
		if (_failure is not null)
		{
			Warn(name is null ? $"This CREATE TABLE is not read: {_failure}." : $"The table '{name}' is not read: {_failure}.", start);
			_unread.Add(table.Name.Name.ToUpperInvariant());
			return;
		}

		// SQLite keeps its own tables under these names, and its .dump writes one.
		if (table.Name.Name.StartsWith("sqlite_", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}

		var key = table.Name.Name.ToUpperInvariant();
		if (!_byName.TryGetValue(key, out var same))
		{
			same = [];
			_byName.Add(key, same);
		}

		foreach (var other in same)
		{
			if (string.Equals(other.Name.Schema, table.Name.Schema, StringComparison.OrdinalIgnoreCase))
			{
				if (!mayExist)
				{
					Warn($"The file creates the table '{name}' at line {other.Line} too, and only that one is read.", start);
				}

				return;
			}
		}

		same.Add(table);
		_tables.Add(table);
		Count(1);
	}

	private void Count(int elements)
	{
		_elements += elements;
		_guard.Elements(_elements, _lexer.Cursor);
	}

	/// <summary>Skips <c>IF EXISTS</c> or <c>IF NOT EXISTS</c>.</summary>
	private void SkipIfExists()
	{
		if (Keyword is "IF")
		{
			Next();
			while (Keyword is "NOT" or "EXISTS")
			{
				Next();
			}
		}
	}

	/// <summary>Reads what follows the name of a table: its list, or the table or the query it is made from, and its options.</summary>
	private void ReadBody(SqlTable table)
	{
		switch (Keyword)
		{
			case "LIKE":
				Next();
				CopyWithKeys(table);
				return;
			case "PARTITION":
				Next();
				if (Keyword is not "OF")
				{
					Expected("'OF' and the table this is a partition of");
					return;
				}

				Next();
				CopyWithKeys(table);
				return;

			// A query, a virtual table of SQLite and a table of a PostgreSQL type do not say their columns.
			case "AS" or "SELECT" or "WITH" or "USING" or "OF":
				return;
		}

		if (!At('('))
		{
			Expected("'(' and the columns of the table");
			return;
		}

		if (KeywordAhead() is "SELECT" or "WITH" || !ReadList(table))
		{
			return;
		}

		while (!AtEnd && Keyword is not ("AS" or "SELECT"))
		{
			switch (Keyword)
			{
				case "INHERITS":
					Next();
					CopyInherited(table);
					break;
				case "COMMENT":
					Next();
					table.Comment = ReadCommentText() ?? table.Comment;
					break;
				default:
					SkipToken();
					break;
			}
		}
	}

	/// <summary>Reads the text of MySQL's <c>COMMENT</c>, with or without a <c>=</c> before it.</summary>
	private string? ReadCommentText()
	{
		if (At('='))
		{
			Next();
		}

		if (Current.Kind is not (Kind.String or Kind.QuotedName))
		{
			return null;
		}

		var text = _lexer.Value();
		Next();
		return text;
	}

	private void CopyInherited(SqlTable table)
	{
		var at = 0;
		do
		{
			Next();
			CopyOf(table, ref at);
		}
		while (At(','));

		if (At(')'))
		{
			Next();
		}
		else
		{
			Expected("',' or ')'");
		}
	}

	private void CopyWithKeys(SqlTable table)
	{
		var at = 0;
		if (CopyOf(table, ref at) is { } source)
		{
			CopyKeys(table, source);
		}
	}

	private void CopyKeys(SqlTable table, SqlTable source)
	{
		Count(source.Keys.Count);
		table.Keys.AddRange(source.Keys);
	}

	/// <summary>
	/// Reads the name of a table and gives <paramref name="table"/> its columns from <paramref name="at"/> on, which then is
	/// the place after them. It gives the table of the name, or <c>null</c> with a warning.
	/// </summary>
	private SqlTable? CopyOf(SqlTable table, ref int at)
	{
		var place = Current;
		if (ReadName("the name of a table") is not { } name)
		{
			return null;
		}

		if (Find(name, table) is not { } source)
		{
			if (!_unread.Contains(name.Name.ToUpperInvariant()))
			{
				Warn($"The file creates no table '{name}' before this line, so the columns that '{table.Name}' takes from it are missing.", place);
			}

			return null;
		}

		Count(source.Columns.Count);
		source.RequirePrimaryKey();
		foreach (var column in source.Columns)
		{
			var copy = new SqlColumn(column.Name, column.Line, column.Column) { Type = column.Type, IsNullable = column.IsNullable, Comment = column.Comment };
			at += table.Add(copy, at) ? 1 : 0;
		}

		return source;
	}

	/// <summary>Reads the columns and constraints between the parentheses, and gives whether all can be read.</summary>
	private bool ReadList(SqlTable table)
	{
		_inParentheses = true;
		Next();

		// SQL Server allows a ',' before the ')'.
		while (!At(')') && ReadElement(table) && At(','))
		{
			Next();
		}

		if (!At(')'))
		{
			return Expected("',' or ')'");
		}

		_inParentheses = false;
		Next();
		return _failure is null;
	}

	private readonly bool AtElementEnd => At(',') || At(')') || AtEnd;

	/// <summary>Reads a column or a constraint to the <c>,</c> or the <c>)</c> after it.</summary>
	private bool ReadElement(SqlTable table)
	{
		_guard.Checkpoint.Check(Current.Line, Current.Column);
		var word = Keyword;
		switch (word)
		{
			case "CONSTRAINT":
				Next();
				if (IsConstraint(Keyword))
				{
					return ReadConstraint(table);
				}

				if (!IsName)
				{
					return Expected("the name of the constraint");
				}

				Next();
				return ReadConstraint(table);
			case "UNIQUE" or "CHECK":
			case "PRIMARY" or "FOREIGN" when KeywordAhead() is "KEY":
			case "EXCLUDE" or "LIKE" when !IsColumnAhead():
				return ReadConstraint(table);
			case "INDEX" or "KEY" or "FULLTEXT" or "SPATIAL" when !IsColumnAhead():
			case "PERIOD" when KeywordAhead() is "FOR":
			case "DEFAULT":
				SkipElement();
				return true;
			default:
				return ReadColumn(table);
		}
	}

	private static bool IsConstraint(string word) => word is "PRIMARY" or "UNIQUE" or "FOREIGN" or "CHECK" or "EXCLUDE" or "DEFAULT" or "NOT";

	/// <summary>
	/// Whether the current word, which may start an index or a constraint, is the name of a column, as in
	/// <c>key varchar(20)</c>. An index has a list of names in parentheses after it, and a column has a type.
	/// </summary>
	private readonly bool IsColumnAhead()
	{
		var ahead = _lexer;
		ahead.Next();

		if (ahead.Current.Kind is not (Kind.Word or Kind.QuotedName))
		{
			return ahead.Text is not "(";
		}

		if (Keyword is "LIKE" || ahead.Text.ToString().ToUpperInvariant() is "KEY" or "INDEX" or "USING")
		{
			return false;
		}

		ahead.Next();
		if (ahead.Current.Kind == Kind.Word)
		{
			var word = ahead.Text.ToString().ToUpperInvariant();
			return word is not "USING" && !(Keyword is "INDEX" && word is "UNIQUE" or "CLUSTERED" or "NONCLUSTERED");
		}

		if (ahead.Current.Kind != Kind.Symbol || ahead.Text is not "(")
		{
			return true;
		}

		ahead.Next();
		return ahead.Current.Kind is Kind.Number or Kind.String || ahead.Text.Equals("MAX", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>Reads a constraint of the table after its name. It skips one that adds no key.</summary>
	private bool ReadConstraint(SqlTable table)
	{
		var word = Keyword;
		switch (word)
		{
			case "PRIMARY" or "UNIQUE":
				Next();
				var usesIndex = false;
				while (!AtElementEnd && !At('('))
				{
					usesIndex |= Keyword is "USING";
					Next();
				}

				if (At('('))
				{
					if (ReadNames() is { } columns)
					{
						table.Keys.Add(new SqlKey(word is "PRIMARY", columns));
					}
				}
				else if (!usesIndex)
				{
					return Expected("'(' and the columns of the key");
				}

				break;
			case "FOREIGN":
				while (!AtElementEnd && !At('('))
				{
					Next();
				}

				if (!At('('))
				{
					return Expected("'(' and the columns of the foreign key");
				}

				var from = ReadNames();
				if (Keyword is not "REFERENCES")
				{
					return Expected("'REFERENCES'");
				}

				ReadReference(table, from ?? []);
				break;
			case "LIKE":
				Next();
				var at = table.Columns.Count;
				var source = CopyOf(table, ref at);
				while (!AtElementEnd)
				{
					if (source is not null && Keyword is "INCLUDING" && KeywordAhead() is "ALL" or "INDEXES")
					{
						CopyKeys(table, source);
					}

					Next();
				}

				break;
		}

		SkipElement();
		return _failure is null;
	}

	/// <summary>Reads a <c>REFERENCES</c> with its table and its columns, and not the actions after them.</summary>
	private void ReadReference(SqlTable table, IReadOnlyList<string> columns)
	{
		var place = Current;
		Next();
		if (ReadName("the table the foreign key references") is not { } target)
		{
			return;
		}

		var references = At('(') ? ReadNames() : null;
		if (_failure is null)
		{
			Count(1);
			table.ForeignKeys.Add(new SqlForeignKey(columns, target, references ?? [], place.Line, place.Column));
		}
	}

	/// <summary>
	/// Reads the columns of a key or an index from the <c>(</c> on, without the order and the length after each. It gives
	/// <c>null</c> when one is an expression.
	/// </summary>
	private List<string>? ReadNames()
	{
		var names = new List<string>();
		var hasExpression = false;
		var wasInParentheses = _inParentheses;
		_inParentheses = true;
		do
		{
			Next();
			if (IsName)
			{
				names.Add(_lexer.Value());
				Next();
			}
			else
			{
				hasExpression = true;
			}

			while (!AtElementEnd)
			{
				if (At('('))
				{
					var ahead = _lexer;
					ahead.Next();
					hasExpression |= ahead.Current.Kind != Kind.Number;
				}
				else
				{
					hasExpression |= Current.Kind is not (Kind.Word or Kind.QuotedName) && !At('.');
				}

				SkipToken();
			}
		}
		while (At(','));

		_inParentheses = wasInParentheses;
		if (!At(')'))
		{
			Expected("',' or ')'");
			return null;
		}

		Next();
		return hasExpression ? null : names;
	}

	/// <summary>Reads a column to the <c>,</c> or the <c>)</c> after it.</summary>
	private bool ReadColumn(SqlTable table)
	{
		if (!IsName)
		{
			return Expected("a column or a constraint");
		}

		var column = new SqlColumn(_lexer.Value(), Current.Line, Current.Column);
		Next();
		if (!ReadType(column))
		{
			return false;
		}

		table.Add(column, table.Columns.Count);
		while (!AtElementEnd)
		{
			ReadAttribute(table, column);
		}

		return _failure is null;
	}

	/// <summary>Reads the type of <paramref name="column"/>, which ends at the first word of an attribute or a constraint.</summary>
	private bool ReadType(SqlColumn column)
	{
		var type = new StringBuilder();
		var end = 0;
		var depth = 0;
		var isAfterDot = false;
		while (depth > 0 ? !AtEnd : !AtElementEnd && (isAfterDot || !IsAttribute(type.Length == 0)))
		{
			isAfterDot = At('.');
			if (depth == 0 && Current.Kind is Kind.Number or Kind.String)
			{
				return Expected($"the type of the column '{column.Name}'");
			}

			if (Current.Kind == Kind.Symbol)
			{
				depth += _source[Current.Start] switch { '(' or '[' => 1, ')' or ']' => -1, _ => 0 };
				if (type.Length == 0 || (depth == 0 && !At(')') && !At(']') && !At('.') && !At('%')))
				{
					return Expected($"the type of the column '{column.Name}'");
				}
			}

			type.Append(type.Length > 0 && Current.Start > end ? " " : "");

			// 'integer [3]' of PostgreSQL has the length of an array there, and '[int]' of SQL Server a name.
			var isBracketed = Current.Kind == Kind.QuotedName && _source[Current.Start] == '[' && !char.IsAsciiDigit(_source[Current.Start + 1]);
			type.Append(isBracketed ? _lexer.Value() : _lexer.Text);
			end = Current.End;
			Next();
		}

		column.Type = type.ToString();
		return depth == 0 || Expected("')'");
	}

	/// <summary>Whether the current word ends the type before it.</summary>
	private readonly bool IsAttribute(bool isFirst) => Keyword switch
	{
		"NOT" or "NULL" or "DEFAULT" or "PRIMARY" or "KEY" or "UNIQUE" or "CHECK" or "REFERENCES" or "FOREIGN" or "CONSTRAINT" or "INDEX" => true,
		"COLLATE" or "CHARSET" or "GENERATED" or "AS" or "IDENTITY" or "AUTO_INCREMENT" or "AUTOINCREMENT" or "COMMENT" or "ON" => true,
		"ROWGUIDCOL" or "SPARSE" or "PERSISTED" or "FILESTREAM" or "MASKED" or "ENCRYPTED" or "HIDDEN" => true,
		"VISIBLE" or "INVISIBLE" or "VIRTUAL" or "STORED" or "STORAGE" or "COMPRESSION" or "COLUMN_FORMAT" or "SRID" or "OPTIONS" => true,
		"DEFERRABLE" or "INITIALLY" or "MATCH" or "FIRST" or "AFTER" => true,
		"CHARACTER" => !isFirst && KeywordAhead() is "SET",

		// 'timestamp with time zone' is a type, and 'WITH VALUES' is none.
		"WITH" => KeywordAhead() is not ("TIME" or "LOCAL"),
		_ => false,
	};

	/// <summary>Reads the next attribute of a column, or skips one token that says nothing about a key.</summary>
	private void ReadAttribute(SqlTable table, SqlColumn column)
	{
		var word = Keyword;
		if (word is "REFERENCES")
		{
			ReadReference(table, [column.Name]);
			return;
		}

		// A name after a '.' is no keyword, as in the cast 'a'::public.comment.
		if (At('.'))
		{
			Next();
			if (!AtElementEnd)
			{
				Next();
			}

			return;
		}

		SkipToken();
		switch (word)
		{
			case "NOT" when Keyword is "NULL":
				column.IsNullable = false;
				Next();
				break;
			case "PRIMARY" when Keyword is "KEY":
				Next();
				table.Keys.Add(new SqlKey(isPrimary: true, [column.Name]));
				break;

			// MySQL's short form of PRIMARY KEY.
			case "KEY":
				table.Keys.Add(new SqlKey(isPrimary: true, [column.Name]));
				break;
			case "UNIQUE":
				if (Keyword is "KEY")
				{
					Next();
				}

				table.Keys.Add(new SqlKey(isPrimary: false, [column.Name]));
				break;
			case "FOREIGN" when Keyword is "KEY":
				Next();
				break;

			// The first token of the expression may be NULL. What follows it, such as a cast, is skipped token by token.
			case "DEFAULT" when !AtElementEnd:
				SkipToken();
				break;
			case "CONSTRAINT" when IsName && !IsConstraint(Keyword):
			case "COLLATE" or "AFTER" when IsName:
				Next();
				break;
			case "COMMENT":
				column.Comment = ReadCommentText() ?? column.Comment;
				break;
			case "ON" when Keyword is "DELETE" or "UPDATE":
				Next();
				if (Keyword is "SET")
				{
					Next();
					if (!AtElementEnd)
					{
						Next();
					}
				}

				break;
		}
	}

	/// <summary>Moves past the current token, or past what is in the parentheses or the brackets it opens.</summary>
	private void SkipToken()
	{
		if (!At('(') && !At('['))
		{
			Next();
			return;
		}

		var wasInParentheses = _inParentheses;
		_inParentheses = true;
		var depth = 0;
		do
		{
			depth += At('(') || At('[') ? 1 : At(')') || At(']') ? -1 : 0;
			Next();
		}
		while (depth > 0 && !AtEnd);

		_inParentheses = wasInParentheses;
		if (depth > 0)
		{
			Expected("')'");
		}
	}

	private void SkipElement()
	{
		while (!AtElementEnd)
		{
			SkipToken();
		}
	}

	/// <summary>Reads an <c>ALTER</c> after that word, for what an <c>ALTER TABLE</c> adds. The statement starts at <paramref name="start"/>.</summary>
	private void ReadAlter(SqlToken start)
	{
		if (Keyword is "DEFINER")
		{
			while (!AtEnd && !IsRoutine(Keyword) && Keyword is not "VIEW")
			{
				Next();
			}
		}

		if (IsRoutine(Keyword))
		{
			SkipRoutine(start);
			return;
		}

		if (Keyword is not "TABLE")
		{
			return;
		}

		Next();
		_isReading = true;
		SkipIfExists();
		if (Keyword is "ONLY")
		{
			Next();
		}

		if (ReadName("the name of the table") is not { } name)
		{
			_isReading = false;
			return;
		}

		if (At('*'))
		{
			Next();
		}

		var table = Find(name);
		var adds = ReadActions(table ?? new SqlTable(name, start.Line, start.Column));
		_isReading = false;
		if (!adds || _unread.Contains(name.Name.ToUpperInvariant()))
		{
			return;
		}

		if (_failure is not null)
		{
			Warn($"What this ALTER TABLE adds to '{name}' is not read: {_failure}.", start);
		}
		else if (table is null)
		{
			Warn($"The file creates no table '{name}' before this line, so what this ALTER TABLE adds to it is missing.", start);
		}
	}

	/// <summary>Reads the actions of an <c>ALTER TABLE</c>, and gives whether one adds something to <paramref name="table"/>.</summary>
	private bool ReadActions(SqlTable table)
	{
		var adds = false;
		var isAdding = false;
		while (!AtEnd)
		{
			// SQL Server writes 'WITH CHECK' before the ADD of a constraint.
			if (Keyword is "WITH" && KeywordAhead() is "CHECK" or "NOCHECK")
			{
				Next();
				Next();
			}

			if (Keyword is "ADD")
			{
				Next();
				isAdding = Keyword is not ("PARTITION" or "VALUE");
				if (Keyword is "COLUMN")
				{
					Next();
				}

				SkipIfExists();
			}
			else
			{
				// SQL Server writes one ADD before a list of columns.
				isAdding = isAdding && !IsAction(Keyword);
			}

			adds |= isAdding;
			if (!isAdding)
			{
				SkipElement();
			}
			else if (!(At('(') ? ReadList(table) : ReadElement(table)))
			{
				return true;
			}

			if (!At(','))
			{
				break;
			}

			Next();
		}

		return adds;
	}

	/// <summary>Whether <paramref name="word"/> starts an action of an <c>ALTER TABLE</c> other than <c>ADD</c>.</summary>
	private static bool IsAction(string word) =>
		word is "DROP" or "ALTER" or "MODIFY" or "CHANGE" or "RENAME" or "ENABLE" or "DISABLE" or "OWNER" or "SET" or "VALIDATE" or "ATTACH" or "DETACH"
			or "ENGINE" or "AUTO_INCREMENT" or "COMMENT" or "CONVERT" or "ORDER" or "CHARACTER" or "CHARSET" or "COLLATE" or "ALGORITHM" or "LOCK" or "FORCE"
			or "ROW_FORMAT" or "PARTITION";
}
