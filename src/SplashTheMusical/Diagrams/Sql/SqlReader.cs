using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;
using Kind = SplashTheMusical.Diagrams.Sql.SqlTokenKind;

namespace SplashTheMusical.Diagrams.Sql;

/// <summary>
/// Reads the tables of a SQL file, after the keyword line <c>sql</c>, into a <see cref="SqlDocument"/>: what
/// <c>CREATE TABLE</c>, <c>ALTER TABLE ... ADD</c>, <c>CREATE UNIQUE INDEX</c> and <c>COMMENT ON</c> say in PostgreSQL,
/// MySQL, SQLite and SQL Server. It skips every other statement to its end.
/// </summary>
/// <remarks>
/// A statement ends at its <c>;</c>, at a line <c>GO</c>, at the delimiter of MySQL's <c>DELIMITER</c>, or at a line that
/// starts the next statement, because SQL Server needs no <c>;</c>. The body of a routine holds semicolons, so
/// <see cref="SkipRoutine"/> finds its end. A <c>CREATE TABLE</c> that cannot be read is a warning at its place, and the
/// other tables stay. A file that gives no table is an error. Two names are the same in upper and lower case.
/// </remarks>
internal ref partial struct SqlReader
{
	/// <summary>The most characters of a token that a problem repeats.</summary>
	private const int LongestQuoted = 40;

	private readonly ReadOnlySpan<char> _source;
	private readonly DiagramParseContext _context;
	private readonly List<SqlTable> _tables = [];

	// The tables by their name in upper case without the schema.
	private readonly Dictionary<string, List<SqlTable>> _byName = new(StringComparer.Ordinal);

	// The names in upper case of the tables with a warning, which a later statement gives no second one.
	private readonly HashSet<string> _unread = new(StringComparer.Ordinal);
	private SqlLexer _lexer;
	private ResourceGuard _guard;

	// Whether a CREATE TABLE or an ALTER TABLE is read, and why it cannot be.
	private bool _isReading;
	private string? _failure;

	// The line the current statement starts on. A problem counts its lines from there, because stm gives a file one more line.
	private int _firstLine;

	// Whether the current token is in parentheses, where a line that starts with a word such as 'end' is a column.
	private bool _inParentheses;

	// Whether the file has a line GO, as far as the reader looked for one.
	private bool _hasGo;
	private bool _hasLookedForGo;
	private int _elements;
	private bool _hasWarned;

	private SqlReader(ReadOnlySpan<char> source, int start, DiagramParseContext context)
	{
		_source = source;
		_context = context;
		_guard = ResourceGuard.Start(source, context);
		_lexer = new SqlLexer(source, start);
	}

	public static SqlDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var start = KeywordLine.After(source, Math.Min(context.BodyStart, source.Length), SqlDocument.Type, context);
		if (start < 0)
		{
			return null;
		}

		var reader = new SqlReader(source, start, context);
		reader.ReadFile();
		return reader._tables.Count == 0
			? null
			: new SqlDocument { Text = source[start..].ToString(), Tables = reader._tables, Entities = SqlEntities.Build(reader._tables, context.Checkpoint) };
	}

	private void ReadFile()
	{
		Next();
		var first = Current;
		while (Current.Kind != Kind.End)
		{
			if (Current.Kind is Kind.Semicolon or Kind.Batch)
			{
				Next();
				continue;
			}

			_isReading = false;
			_failure = null;
			_inParentheses = false;
			ReadStatement();
			_guard.Statement(_lexer.Cursor);
		}

		if (_tables.Count == 0)
		{
			var problem = _hasWarned ? "No table of the file could be read, so there is no table to draw." : "The file has no CREATE TABLE statement, so there is no table to draw.";
			_context.AddError(problem, first.Line, first.Column, first.Length);
		}

		foreach (var table in _tables)
		{
			table.RequirePrimaryKey();
			foreach (var key in table.ForeignKeys)
			{
				key.Target = Find(key.Table, table);
			}
		}
	}

	private void ReadStatement()
	{
		var start = Current;
		_firstLine = start.Line;
		var word = Keyword;
		Next();
		switch (word)
		{
			case "CREATE":
				ReadCreate(start);
				break;
			case "ALTER":
				ReadAlter(start);
				break;
			case "COMMENT":
				ReadComment();
				break;
			case "IF" or "ELSE" or "BEGIN":
				while (!AtEnd && !AtCreateOrAlter)
				{
					Next();
				}

				return;
		}

		_inParentheses = false;
		Skip();
	}

	/// <summary>Reads a <c>CREATE</c> after that word.</summary>
	private void ReadCreate(SqlToken start)
	{
		var isUnique = false;
		while (true)
		{
			switch (Keyword)
			{
				case "OR" or "REPLACE" or "ALTER" or "TEMP" or "TEMPORARY" or "GLOBAL" or "LOCAL" or "UNLOGGED" or "FOREIGN" or "EXTERNAL" or "VIRTUAL":
				case "AGGREGATE" or "CONSTRAINT" or "CLUSTERED" or "NONCLUSTERED":
					Next();
					continue;
				case "UNIQUE":
					isUnique = true;
					Next();
					continue;
				case "DEFINER":
					while (!AtEnd && !IsRoutine(Keyword) && Keyword is not "VIEW")
					{
						Next();
					}

					continue;
				case "TABLE":
					Next();
					ReadTable(start);
					return;
				case "INDEX" when isUnique:
					ReadUniqueIndex();
					return;
				case "RULE":
					SkipRule();
					return;
				case var word when IsRoutine(word):
					SkipRoutine(start);
					return;
				default:
					return;
			}
		}
	}

	private static bool IsRoutine(string word) => word is "PROCEDURE" or "PROC" or "FUNCTION" or "TRIGGER" or "EVENT";

	/// <summary>Reads a <c>CREATE UNIQUE INDEX</c> from <c>INDEX</c> on. An index that cannot be read adds no key.</summary>
	private void ReadUniqueIndex()
	{
		while (!AtEnd && Keyword is not "ON")
		{
			Next();
		}

		if (AtEnd)
		{
			return;
		}

		Next();
		if (Keyword is "ONLY")
		{
			Next();
		}

		var name = ReadName("the table of the index");
		while (!AtEnd && !At('('))
		{
			Next();
		}

		if (name is null || Find(name) is not { } table || !At('(') || ReadNames() is not { } columns)
		{
			return;
		}

		while (!AtEnd && Keyword is not "WHERE")
		{
			Next();
		}

		if (AtEnd || LeavesOutOnlyNulls(columns))
		{
			table.Keys.Add(new SqlKey(isPrimary: false, columns));
		}
	}

	/// <summary>
	/// Whether the condition of an index, from its <c>WHERE</c> on, only says that <paramref name="columns"/> are not null,
	/// as a unique index of SQL Server does to allow more than one null. Any other condition leaves out rows that may
	/// repeat.
	/// </summary>
	private bool LeavesOutOnlyNulls(List<string> columns)
	{
		Next();
		while (!AtEnd && Keyword is not ("WITH" or "ON"))
		{
			switch (Keyword)
			{
				case "IS":
					Next();
					if (Keyword is not "NOT")
					{
						return false;
					}

					break;
				case "NULL" or "AND":
					break;
				default:
					if (!At('(') && !At(')') && !(IsName && Contains(columns, _lexer.Value())))
					{
						return false;
					}

					break;
			}

			Next();
		}

		return true;
	}

	private static bool Contains(List<string> names, string name)
	{
		foreach (var other in names)
		{
			if (other.Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Reads PostgreSQL's <c>COMMENT ON</c> of a table or a column after its first word.</summary>
	private void ReadComment()
	{
		if (Keyword is not "ON")
		{
			return;
		}

		Next();
		var isColumn = Keyword is "COLUMN";
		if (!isColumn && Keyword is not "TABLE")
		{
			return;
		}

		Next();
		var parts = ReadParts("the name of the table");
		if (parts is null || Keyword is not "IS" || (isColumn && parts.Count < 2))
		{
			return;
		}

		Next();
		var comment = Current.Kind == Kind.String ? _lexer.Value() : null;
		var end = isColumn ? parts.Count - 1 : parts.Count;
		if (Find(new SqlName(end > 1 ? parts[end - 2] : null, parts[end - 1])) is not { } table)
		{
			return;
		}

		if (!isColumn)
		{
			table.Comment = comment;
		}
		else if (table.Find(parts[end]) is { } column)
		{
			column.Comment = comment;
		}
	}

	/// <summary>Moves to the end of the statement.</summary>
	private void Skip()
	{
		while (!AtEnd)
		{
			Next();
		}
	}

	/// <summary>Skips PostgreSQL's <c>CREATE RULE</c>, whose statements in parentheses have semicolons.</summary>
	private void SkipRule()
	{
		var depth = 0;
		while (Current.Kind is not (Kind.Batch or Kind.End) && !(Current.Kind == Kind.Semicolon && depth <= 0))
		{
			depth += At('(') ? 1 : At(')') ? -1 : 0;
			Next();
		}
	}

	/// <summary>
	/// Skips a procedure, a function, a trigger or an event, whose body has semicolons. In a file with lines <c>GO</c> and
	/// under MySQL's <c>DELIMITER</c> those end it. In any other the body is one statement, or what stands between
	/// <c>BEGIN</c> and its <c>END</c>. PostgreSQL's body in quotes is one string.
	/// </summary>
	private void SkipRoutine(SqlToken start)
	{
		var toBatch = _lexer.HasDelimiter || HasGo();
		var depth = 0;
		var parentheses = 0;
		var isAfterEnd = false;
		var isAfterDot = false;
		var isName = false;
		while (Current.Kind is not (Kind.Batch or Kind.End) && (toBatch || depth > 0 || Current.Kind != Kind.Semicolon))
		{
			var word = isAfterDot ? "" : Keyword;
			var isEnd = false;
			switch (word)
			{
				case "BEGIN" when !isName && parentheses == 0 && StartsBlock():
				case "CASE" when !isAfterEnd:
					depth++;
					break;
				case "END" when !isName && depth > 0:
					depth--;
					isEnd = true;
					break;

				// 'END IF' ends no BEGIN.
				case "IF" or "LOOP" or "WHILE" or "REPEAT" or "FOR" when isAfterEnd && parentheses == 0 && !Current.IsFirstOnLine:
					depth++;
					break;
			}

			parentheses += At('(') ? 1 : At(')') ? -1 : 0;
			isAfterEnd = isEnd;
			isAfterDot = At('.');
			isName = Current.Kind == Kind.Symbol ? !At(')') && !At(']') && !At(':') : IsBeforeName(word);
			Next();
		}

		if (!toBatch && depth > 0 && _lexer.MissingEnd is null)
		{
			Warn("The body of this routine has a BEGIN without its END, so the rest of the file is not read.", start);
		}
	}

	/// <summary>
	/// Whether the word after <paramref name="word"/> in the body of a routine is a name, as <c>begin</c> in
	/// <c>SET begin = 1</c>. Only some of the dialects reserve <c>BEGIN</c> and <c>END</c>.
	/// </summary>
	private static bool IsBeforeName(string word) =>
		word is "SET" or "SELECT" or "DISTINCT" or "WHERE" or "AND" or "OR" or "NOT" or "BY" or "ON" or "OF" or "HAVING" or "UPDATE" or "INTO" or "FROM"
			or "JOIN" or "TABLE" or "DECLARE" or "LIKE" or "IN" or "BETWEEN" or "WHEN" or "RETURN" or "RETURNING" or "RETURNS" or "CALL" or "EXISTS"
			or "FUNCTION" or "PROCEDURE" or "PROC" or "TRIGGER" or "EVENT";

	/// <summary>
	/// Whether a statement follows the current <c>BEGIN</c>. What follows a name is a symbol, a word that goes on with the
	/// expression or the end, and <c>BEGIN TRANSACTION</c> has no <c>END</c>.
	/// </summary>
	private readonly bool StartsBlock()
	{
		var ahead = _lexer;
		ahead.Next();
		return ahead.Current.Kind == Kind.Word
			? ahead.Text.ToString().ToUpperInvariant() is not ("TRAN" or "TRANSACTION" or "DISTRIBUTED" or "DIALOG" or "CONVERSATION" or "FROM" or "IS" or "AND"
				or "OR" or "IN" or "LIKE" or "BETWEEN" or "AS" or "ASC" or "DESC" or "THEN" or "ELSE" or "WHEN" or "WHERE" or "ON" or "USING" or "COLLATE" or "GROUP"
				or "ORDER" or "LIMIT" or "HAVING" or "UNION" or "JOIN" or "INTO")
			: ahead.Text is "(";
	}

	/// <summary>Whether the file has a line <c>GO</c>, here or further on.</summary>
	private bool HasGo()
	{
		if (!_hasGo && !_hasLookedForGo)
		{
			var ahead = _lexer;
			while (ahead.Current.Kind is not (Kind.Batch or Kind.End))
			{
				ahead.Next();
			}

			_hasGo = ahead.IsGo;
			_hasLookedForGo = true;
		}

		return _hasGo;
	}

	private readonly SqlToken Current => _lexer.Current;

	private readonly bool At(char symbol) => Current.Kind == Kind.Symbol && _source[Current.Start] == symbol;

	/// <summary>The current word in upper case, or an empty text when the token is no word without quotes.</summary>
	private readonly string Keyword => Current.Kind == Kind.Word ? _lexer.Text.ToString().ToUpperInvariant() : "";

	/// <summary>Whether the token can be a name. SQLite's <c>.dump</c> writes some in <c>'</c>.</summary>
	private readonly bool IsName => Current.Kind is Kind.Word or Kind.QuotedName or Kind.String;

	/// <summary>The keyword after the current token.</summary>
	private readonly string KeywordAhead()
	{
		var ahead = _lexer;
		ahead.Next();
		return ahead.Current.Kind == Kind.Word ? ahead.Text.ToString().ToUpperInvariant() : "";
	}

	/// <summary>Whether the statement ends before the current token.</summary>
	private readonly bool AtEnd =>
		Current.Kind is Kind.Semicolon or Kind.Batch or Kind.End
		|| (Current.IsFirstOnLine && Current.Kind == Kind.Word && (AtCreateOrAlter || (!_inParentheses && IsOtherStatement(Keyword))));

	private readonly bool AtCreateOrAlter => Keyword switch
	{
		"CREATE" => KeywordAhead() is "TABLE" or "TEMP" or "TEMPORARY" or "GLOBAL" or "LOCAL" or "UNLOGGED" or "FOREIGN" or "EXTERNAL" or "VIRTUAL"
			or "OR" or "DEFINER" or "UNIQUE" or "CLUSTERED" or "NONCLUSTERED" or "INDEX" or "VIEW" or "PROCEDURE" or "PROC" or "FUNCTION" or "TRIGGER"
			or "EVENT" or "TYPE" or "SEQUENCE" or "SCHEMA" or "DATABASE",
		"ALTER" => KeywordAhead() is "TABLE" or "VIEW" or "PROCEDURE" or "PROC" or "FUNCTION" or "TRIGGER" or "INDEX" or "DATABASE",
		_ => false,
	};

	/// <summary>Whether <paramref name="word"/> starts a statement when it is the first of a line outside of parentheses.</summary>
	private static bool IsOtherStatement(string word) =>
		word is "INSERT" or "UPDATE" or "DELETE" or "SELECT" or "MERGE" or "TRUNCATE" or "EXEC" or "EXECUTE" or "PRINT" or "DECLARE" or "USE" or "GRANT"
			or "IF" or "BEGIN" or "END" or "COMMIT" or "RAISERROR";

	private void Next()
	{
		_lexer.Next();
		if (_lexer.IsGo)
		{
			_hasGo = true;
		}

		if (_lexer.MissingEnd is not { } end)
		{
			return;
		}

		var what = end is "*/" ? "comment" : Current.Kind == Kind.QuotedName ? "name" : "string";
		if (_isReading)
		{
			_failure ??= $"the {what} {Place()} has no {end} at its end";
		}
		else
		{
			Warn($"The {what} has no {end} at its end.", Current);
		}
	}

	private void Warn(string message, SqlToken token)
	{
		_hasWarned = true;
		_context.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, token.Line, token.Column) { Length = token.Length });
	}

	/// <summary>Says why the statement cannot be read, unless an earlier token did, and gives <c>false</c>.</summary>
	private bool Expected(string what)
	{
		_failure ??= $"expected {what} {Place()}, not {Found()}";
		return false;
	}

	private readonly string Place() =>
		Current.Line == _firstLine ? $"at column {Current.Column}" : $"at column {Current.Column} of the statement's line {Current.Line - _firstLine + 1}";

	private readonly string Found()
	{
		if (Current.Kind == Kind.End)
		{
			return "the end of the file";
		}

		var text = _lexer.Text;
		var line = text.IndexOfAny('\r', '\n');
		var length = Math.Min(line < 0 ? text.Length : line, LongestQuoted);
		return length < text.Length ? $"'{text[..length].ToString()}…'" : $"'{text.ToString()}'";
	}

	private SqlName? ReadName(string what) =>
		ReadParts(what) is { } parts ? new SqlName(parts.Count > 1 && parts[^2].Length > 0 ? parts[^2] : null, parts[^1]) : null;

	/// <summary>Reads a name and those after each <c>.</c> of it. SQL Server leaves out the schema between two dots.</summary>
	private List<string>? ReadParts(string what)
	{
		var parts = new List<string>();
		while (true)
		{
			if (parts.Count > 0 && At('.'))
			{
				parts.Add("");
			}
			else if (IsName)
			{
				parts.Add(_lexer.Value());
				Next();
			}
			else
			{
				Expected(what);
				return null;
			}

			if (!At('.'))
			{
				return parts;
			}

			Next();
		}
	}

	/// <summary>
	/// The table of <paramref name="name"/>, or <c>null</c>. A name without a schema means the table of the schema of
	/// <paramref name="from"/> first, then one without a schema, then the first of the name.
	/// </summary>
	private readonly SqlTable? Find(SqlName name, SqlTable? from = null)
	{
		if (!_byName.TryGetValue(name.Name.ToUpperInvariant(), out var tables))
		{
			return null;
		}

		var schema = name.Schema ?? from?.Name.Schema;
		SqlTable? found = null;
		foreach (var table in tables)
		{
			if (string.Equals(table.Name.Schema, schema, StringComparison.OrdinalIgnoreCase))
			{
				return table;
			}

			if (table.Name.Schema is null || (found is null && name.Schema is null))
			{
				found = table;
			}
		}

		return found;
	}
}
