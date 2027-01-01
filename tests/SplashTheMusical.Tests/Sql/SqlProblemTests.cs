namespace SplashTheMusical.Tests.Sql;

/// <summary>What the reader of a SQL file warns of, and what it does with a file that is damaged or too large.</summary>
public class SqlProblemTests
{
	[VerifyTest]
	public void TheKeywordLineHoldsOnlyTheKeyword()
	{
		SqlText.Read("sql CREATE TABLE a (id int);", out var problems).Should().BeNull();

		problems.Should().Equal(["1:5: error: The keyword line holds only 'sql', and the schema starts on the next line."]);
	}

	/// <summary>A table that cannot be read is one warning at its line, and the tables around it stay.</summary>
	[VerifyTest]
	[Row("CREATE TABLE b (id = int);", "4:1: warning: The table 'b' is not read: expected the type of the column 'id' at column 20, not '='.")]
	[Row("CREATE TABLE b (\n  id int,\n  5 int\n);", "4:1: warning: The table 'b' is not read: expected a column or a constraint at column 3 of the statement's line 3, not '5'.")]
	[Row("CREATE TABLE b (id int;", "4:1: warning: The table 'b' is not read: expected ',' or ')' at column 23, not ';'.")]
	[Row("CREATE TABLE b (id int\nGO", "4:1: warning: The table 'b' is not read: expected ',' or ')' at column 1 of the statement's line 2, not 'GO'.")]
	[Row("CREATE TABLE b (id int, x numeric(10", "4:1: warning: The table 'b' is not read: expected ')' at column 1 of the statement's line 2, not 'CREATE'.")]
	[Row("CREATE TABLE b (id int 5);", "4:1: warning: The table 'b' is not read: expected the type of the column 'id' at column 24, not '5'.")]
	[Row("CREATE TABLE b (id int CHECK (id > 0);", "4:1: warning: The table 'b' is not read: expected ',' or ')' at column 38, not ';'.")]
	[Row("CREATE TABLE b id int;", "4:1: warning: The table 'b' is not read: expected '(' and the columns of the table at column 16, not 'id'.")]
	[Row("CREATE TABLE b;", "4:1: warning: The table 'b' is not read: expected '(' and the columns of the table at column 15, not ';'.")]
	[Row("CREATE TABLE (id int);", "4:1: warning: This CREATE TABLE is not read: expected the name of the table at column 14, not '('.")]
	[Row("CREATE TABLE s.(id int);", "4:1: warning: This CREATE TABLE is not read: expected the name of the table at column 16, not '('.")]
	[Row("CREATE TABLE b (id int, PRIMARY KEY);", "4:1: warning: The table 'b' is not read: expected '(' and the columns of the key at column 36, not ')'.")]
	[Row("CREATE TABLE b (id int, PRIMARY KEY (id);", "4:1: warning: The table 'b' is not read: expected ',' or ')' at column 41, not ';'.")]
	[Row("CREATE TABLE b (id int, FOREIGN KEY);", "4:1: warning: The table 'b' is not read: expected '(' and the columns of the foreign key at column 36, not ')'.")]
	[Row("CREATE TABLE b (id int, FOREIGN KEY (id) a (id));", "4:1: warning: The table 'b' is not read: expected 'REFERENCES' at column 42, not 'a'.")]
	[Row("CREATE TABLE b (id int REFERENCES (id));", "4:1: warning: The table 'b' is not read: expected the table the foreign key references at column 35, not '('.")]
	[Row("CREATE TABLE b (id int, CONSTRAINT 5 UNIQUE (id));", "4:1: warning: The table 'b' is not read: expected the name of the constraint at column 36, not '5'.")]
	[Row("CREATE TABLE b (id int) INHERITS (a;", "4:1: warning: The table 'b' is not read: expected ',' or ')' at column 36, not ';'.")]
	[Row("CREATE TABLE b PARTITION a;", "4:1: warning: The table 'b' is not read: expected 'OF' and the table this is a partition of at column 26, not 'a'.")]
	[Row("CREATE TABLE b (\n  id int DEFAULT 'x,\n  y int\n);", "4:1: warning: The table 'b' is not read: the string at column 18 of the statement's line 2 has no ' at its end.")]
	[Row("CREATE TABLE b (\n  `id int\n);", "4:1: warning: The table 'b' is not read: the name at column 3 of the statement's line 2 has no ` at its end.")]
	[Row("ALTER TABLE a ADD CONSTRAINT p PRIMARY KEY;", "4:1: warning: What this ALTER TABLE adds to 'a' is not read: expected '(' and the columns of the key at column 43, not ';'.")]
	[Row("ALTER TABLE b ADD x int;", "4:1: warning: The file creates no table 'b' before this line, so what this ALTER TABLE adds to it is missing.")]
	[Row("CREATE TABLE A (id int);", "4:1: warning: The file creates the table 'A' before this line too, and only the first is read.")]
	[Row("SELECT 'x;", "4:8: warning: The string has no ' at its end.")]
	public void AWrongStatementIsOneWarningAndTheOtherTablesStay(string text, string warning)
	{
		var tables = SqlText.Tables($"CREATE TABLE a (id int);\n\n{text}\nCREATE TABLE z (id int);\n", warning);

		tables.Select(t => t.Name.Name).Should().Equal(["a", "z"]);
	}

	[VerifyTest]
	[Row("CREATE TABLE b LIKE c;", "3:21: warning: The file creates no table 'c' before this line, so the columns that 'b' takes from it are missing.")]
	[Row("CREATE TABLE b (LIKE c);", "3:22: warning: The file creates no table 'c' before this line, so the columns that 'b' takes from it are missing.")]
	public void ATableWhoseSourceIsMissingStays(string text, string warning) =>
		SqlText.Tables($"CREATE TABLE a (id int);\n{text}", warning).Should().HaveCount(2);

	/// <summary>What the file says of a table that was not read gives no second warning.</summary>
	[VerifyTest]
	public void ATableThatIsNotReadIsOneWarning()
	{
		var tables = SqlText.Tables(
			"CREATE TABLE b (id = 1);\nALTER TABLE b ADD x int;\nCREATE TABLE c LIKE b;\nCREATE UNIQUE INDEX i ON b (id);\nCREATE TABLE a (x int REFERENCES b);",
			"2:1: warning: The table 'b' is not read: expected the type of the column 'id' at column 20, not '='.");

		tables.Select(t => t.Name.Name).Should().Equal(["c", "a"]);
		Single(tables[1].ForeignKeys).Target.Should().BeNull();
	}

	/// <summary>What has no end takes the rest of the file with it, and the tables before it stay.</summary>
	[VerifyTest]
	[Row("/* b", "3:1: warning: The comment has no */ at its end.")]
	[Row("SELECT $b$ b", "3:8: warning: The string has no $b$ at its end.")]
	[Row("CREATE PROCEDURE p() BEGIN SELECT 1;", "3:1: warning: The body of this routine has a BEGIN without its END, so the rest of the file is not read.")]
	[Row("CREATE TABLE b (id int, /* x", "3:1: warning: The table 'b' is not read: the comment at column 25 has no */ at its end.")]
	public void WhatHasNoEndKeepsTheTablesBeforeIt(string text, string warning) =>
		Single(SqlText.Tables($"CREATE TABLE a (id int);\n{text}\nCREATE TABLE z (id int);", warning)).Name.Name.Should().Be("a");

	[VerifyTest]
	[Row("", "2:1")]
	[Row("\n-- nothing\nSELECT 1;", "4:1")]
	[Row("CREATE TABLE sqlite_sequence(name,seq);", "2:1")]
	public void AFileWithoutATableIsAnError(string text, string place)
	{
		SqlText.Read("sql\n" + text, out var problems).Should().BeNull();

		problems.Should().Equal([$"{place}: error: The file has no CREATE TABLE statement, so there is no table to draw."]);
	}

	[VerifyTest]
	public void AFileWhoseTablesAreNotReadIsAnErrorAfterTheirWarnings()
	{
		SqlText.Read("sql\n\nCREATE TABLE a (5);\nCREATE TABLE b;", out var problems).Should().BeNull();

		problems.Should().Equal([
			"3:1: warning: The table 'a' is not read: expected a column or a constraint at column 17, not '5'.",
			"4:1: warning: The table 'b' is not read: expected '(' and the columns of the table at column 15, not ';'.",
			"3:1: error: No table of the file could be read, so there is no table to draw.",
		]);
	}

	[VerifyTest]
	[Row("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb", "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb…")]
	[Row("'b\n c'", "'b…")]
	public void ALongTokenIsCutInAProblem(string token, string cut) =>
		SqlText.Tables(
			$"CREATE TABLE a {token};\nCREATE TABLE z (id int);",
			$"2:1: warning: The table 'a' is not read: expected '(' and the columns of the table at column 16, not '{cut}'.").Should().HaveCount(1);

	[VerifyTest]
	public void ASourceOverALimitIsRefused()
	{
		var limits = ResourceLimits.Default with { RenderDeadline = null };
		const string Source = "sql\nCREATE TABLE a (id int);\nCREATE TABLE b (id int REFERENCES a);\nSELECT 1;";

		NotNull(SqlText.Read(Source, out _, limits with { MaxLines = 3, MaxElements = 3 }));
		Limit(Source, limits with { MaxLines = 2 }).Should().Be("MaxLines");
		Limit(Source, limits with { MaxElements = 2 }).Should().Be("MaxElements");
		Limit(Source, limits with { MaxLineLength = 30 }).Should().Be("MaxLineLength");
		Limit(Source, limits with { MaxInputLength = 50 }).Should().Be("MaxInputLength");
		Limit("sql\nCREATE TABLE a (b int, c int);\nCREATE TABLE d LIKE a;", limits with { MaxElements = 3 }).Should().Be("MaxElements");

		// Each table has twice the keys of the one before it.
		var doubled = string.Concat(Enumerable.Range(1, 40).Select(i => $"CREATE TABLE a{i} (LIKE a{i - 1} INCLUDING ALL, LIKE a{i - 1} INCLUDING ALL);\n"));
		Limit("sql\nCREATE TABLE a0 (id int PRIMARY KEY);\n" + doubled, limits).Should().Be("MaxElements");
	}

	[VerifyTest]
	public void ACancelledReadStops()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => SqlText.Read("sql\nCREATE TABLE a (id int);", out _, cancellation: source.Token));
	}

	/// <summary>The time to read a source is linear in its length, also when each part of it has no end.</summary>
	[VerifyTest]
	[Trait("Category", "Deadline")]
	[Row("[a ")]
	[Row("$a$b ")]
	[Row("/* ")]
	[Row("/*! /* */ ")]
	[Row("'\\'\n")]
	[Row("CREATE PROCEDURE p AS SELECT 1;\n")]
	[Row("COPY a FROM stdin;\n")]
	[Row("CREATE TABLE a (")]
	[Row("((")]
	[Row("\nCREATE\n")]
	public void ASourceOfOneRepeatedPartIsReadWithinTheDeadline(string part)
	{
		var limits = ResourceLimits.Default with { MaxLineLength = int.MaxValue, MaxLines = int.MaxValue };
		const string Start = "sql\nCREATE TABLE z (id int);\n";
		var source = Start + string.Concat(Enumerable.Repeat(part, (limits.MaxInputLength - Start.Length) / part.Length));

		NotNull(SqlText.Read(source, out _, limits));
	}

	/// <summary>A dump cut at any place, or with one character taken out or put in, still gives a document and only warnings, or an error when no table is left.</summary>
	[VerifyTest]
	[Row("library.sql")]
	[Row("shop.sql")]
	[Row("garden.sql")]
	[Row("museum.sql")]
	public void ADamagedDumpStillGivesADocument(string name)
	{
		var source = SqlText.Corpus(name);

		// A prime step keeps the test short and still reaches each kind of place.
		for (var at = "sql\n".Length; at < source.Length; at += 29)
		{
			foreach (var damaged in (string[])[source[..at], source.Remove(at, 1), source.Insert(at, "'"), source.Insert(at, "("), source.Insert(at, ";"), source.Insert(at, "$$")])
			{
				var document = SqlText.Read(damaged, out var problems);
				problems.Where(p => p.Contains(": error: ", StringComparison.Ordinal)).Should().HaveCount(document is null ? 1 : 0);
			}
		}
	}

	private static string Limit(string source, ResourceLimits limits) =>
		Throws<MermaidResourceLimitException>(() => SqlText.Read(source, out _, limits)).LimitName;
}
