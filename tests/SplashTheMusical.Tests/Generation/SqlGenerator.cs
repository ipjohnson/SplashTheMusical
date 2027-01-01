using CsCheck;
using SplashTheMusical.Diagrams.Sql;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random SQL files, read by the parser as a host's text would be: tables, later statements about them and statements
/// that are skipped, with names from a small list, so a key names its own table, one of another schema or one the file
/// does not create, and a table is created twice. Some documents get a front matter title.
/// </summary>
internal static class SqlGenerator
{
	private static readonly Gen<string> Name = Gen.OneOf("a", "b", "\"C d\"", "`e`", "[f.g]", "key", "\"_h_\"", "'i'");

	private static readonly Gen<string> TableName = Gen.OneOf(Name, from schema in Gen.OneOf("s", "T", "db.s", "db.") from name in Name select $"{schema}.{name}");

	private static readonly Gen<string> Names = Name.Array[1, 3].Select(n => $"({string.Join(", ", n)})");

	private static readonly Gen<string> Type = Gen.OneOf("int", "numeric(10, 2)", "varchar(max)", "timestamp with time zone", "text[]", "[dbo].[code]", "enum('x', 'y;')", "");

	private static readonly Gen<string> Text = GenText.Line.Select(t => $"'{t.Replace("'", "''", StringComparison.Ordinal).Replace("\\", "/", StringComparison.Ordinal)}'");

	private static readonly Gen<string> Attribute = Gen.OneOf(
		Gen.OneOf(" NOT NULL", " NULL", " PRIMARY KEY", " UNIQUE", " DEFAULT (1 + 2)", " CHECK (a > 0)", " COLLATE nocase", " GENERATED ALWAYS AS (1) STORED"),
		TableName.Select(t => $" REFERENCES {t} ON DELETE CASCADE"),
		Text.Select(t => $" DEFAULT {t}"),
		Text.Select(t => $" COMMENT {t}"));

	private static readonly Gen<string> Column =
		from name in Name from type in Type from attributes in Attribute.Array[0, 3] select $"{name} {type}{string.Concat(attributes)}";

	private static readonly Gen<string> Constraint = Gen.OneOf(
		Names.Select(n => $"PRIMARY KEY {n}"),
		Names.Select(n => $"CONSTRAINT k UNIQUE {n}"),
		from names in Names from table in TableName from references in Gen.OneOf(Gen.Const(""), Names) select $"FOREIGN KEY {names} REFERENCES {table} {references}");

	private static readonly Gen<string> Table =
		from name in TableName
		from elements in Gen.OneOf(Column, Column, Constraint).Array[1, 6]
		from end in Gen.OneOf(";", "\nGO", " ENGINE=InnoDB;", " WITHOUT ROWID;")
		select $"CREATE TABLE {name} (\n  {string.Join(",\n  ", elements)}\n){end}";

	private static readonly Gen<string> Statement = Gen.OneOf(
		Table,
		Table,
		from table in TableName from element in Gen.OneOf(Column, Constraint) select $"ALTER TABLE {table} ADD {element};",
		from table in TableName from names in Names select $"CREATE UNIQUE INDEX i ON {table} {names};",
		from table in TableName from text in Text select $"COMMENT ON COLUMN {table}.a IS {text};",
		Text.Select(t => $"INSERT INTO a VALUES ({t});"),
		GenText.Line.Select(t => $"-- {t}"),
		Gen.OneOf("CREATE VIEW v AS SELECT 1;", "/* CREATE TABLE x (id int); */", "CREATE TABLE broken (5);"));

	public static Gen<SqlDocument> Document { get; } =
		from statements in Statement.Array[0, 8]
		from title in GenText.Line.OrNull()
		from end in Gen.OneOf("", "\n", "\r\n\n")
		select Parse($"sql\nCREATE TABLE first (id int);\n{string.Join("\n", statements)}{end}", title);

	private static SqlDocument Parse(string text, string? title)
	{
		var document = (SqlDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}
}
