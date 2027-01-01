namespace SplashTheMusical.Tests.Sql;

/// <summary>What the reader of a SQL file gives: the tables of a dump of each dialect, and each form of a statement it reads.</summary>
public class SqlReaderTests
{
	[VerifyTest]
	public void ADumpOfPostgreSqlGivesEveryTable() =>
		Holds(
			"library.sql",
			"""
			72:1 library.loan
			  73:5 id: bigint
			  74:5 day: date
			  75:5 isbn: text
			  76:5 member_id: bigint
			  PK id, day
			  605:54 FK isbn -> library.book(isbn)
			  613:64 FK member_id -> library.member(id)
			129:1 library.author
			  130:5 id: integer
			  131:5 name: character varying(120)
			  132:5 Pen name: text? - The name on the cover
			  133:5 born: date?
			  134:5 aliases: text[]?
			  UK name, born
			  PK id
			  UK Pen name
			165:1 library.book - A book; one per ISBN.
			  166:5 isbn: library.isbn
			  167:5 title: text
			  168:5 author_id: integer
			  169:5 editor_id: integer?
			  170:5 genre: library.genre
			  171:5 price: numeric(10,2)? - In the reader's currency
			  172:5 pages: integer?
			  173:5 added: timestamp(3) with time zone
			  174:5 slug: text?
			  175:5 tags: jsonb
			  176:5 loan_days: interval day to second(0)?
			  PK isbn
			  581:64 FK author_id -> library.author(id)
			  589:64 FK editor_id -> library.author(id)
			202:1 library.card
			  203:5 number: character(8)
			  204:5 member_id: bigint
			  UK member_id
			  PK number
			  597:64 FK member_id -> library.member(id)
			214:1 library.loan_2026
			  215:5 id: bigint
			  216:5 day: date
			  217:5 isbn: text
			  218:5 member_id: bigint
			  PK id, day
			228:1 library.member
			  229:5 id: bigint
			  230:5 email: text
			  231:5 sponsor: bigint?
			  232:5 left_at: timestamp without time zone?
			  PK id
			  629:62 FK sponsor -> library.member(id)
			263:1 library.note
			  264:5 id: integer
			  265:5 body: text?
			  PK id
			275:1 library.member_note
			  264:5 id: integer
			  265:5 body: text?
			  276:5 member_id: bigint?
			  621:71 FK member_id -> library.member(id)
			329:1 library.search
			  330:5 term: text?
			  331:5 hits: integer?
			""");

	[VerifyTest]
	public void ADumpOfMySqlGivesEveryTable() =>
		Holds(
			"shop.sql",
			"""
			39:1 customer - People who buy; or look
			  40:3 id: int unsigned
			  41:3 email: varchar(190) - Lower case; it's the login
			  42:3 name: varchar(80)?
			  43:3 state: enum('new','on hold','it''s')
			  44:3 invited_by: int unsigned?
			  45:3 created: datetime(3)
			  46:3 secret: int?
			  PK id
			  UK email
			  51:59 FK invited_by -> customer(id)
			72:1 invoice
			  73:3 id: int
			  74:3 order_id: bigint?
			  75:3 note: text?
			  PK id
			  UK order_id
			  79:56 FK order_id -> order(id)
			99:1 order
			  100:3 id: bigint
			  101:3 customer_id: int unsigned
			  102:3 placed at: timestamp?
			  103:3 total: decimal(10,2)
			  104:3 vat: decimal(10,2)?
			  105:3 data: json?
			  PK id
			  108:57 FK customer_id -> customer(id)
			149:1 order_line
			  150:3 order_id: bigint
			  151:3 line: smallint
			  152:3 sku: char(12)
			  153:3 we`ird: int?
			  PK order_id, line
			  155:59 FK order_id -> order(id)
			175:1 visit
			  176:3 id: int
			  177:3 day: date
			  PK id, day
			""");

	[VerifyTest]
	public void ADumpOfSqliteGivesEveryTable() =>
		Holds(
			"garden.sql",
			"""
			5:1 bed
			  5:19 id: INTEGER
			  5:57 name: TEXT
			  5:84 soil type: VARCHAR(20)?
			  5:130 sun hours: REAL?
			  5:173 key: TEXT?
			  5:185 key2: ?
			  5:191 big: UNSIGNED BIG INT?
			  PK id
			  UK name
			8:1 plant
			  9:3 id: INTEGER
			  10:3 bed_id: INTEGER?
			  11:3 latin: TEXT
			  12:3 note: TEXT?
			  13:3 planted: DATE?
			  PK id
			  UK latin, bed_id
			  10:18 FK bed_id -> bed(id)
			17:1 plant label
			  17:43 plant: INTEGER
			  17:96 text: TEXT?
			  PK plant
			  17:78 FK plant -> plant()
			18:1 watering
			  18:24 plant_id: INTEGER
			  18:51 at: TEXT
			  18:69 litres: REAL?
			  PK plant_id, at
			  18:104 FK plant_id -> plant(id)
			21:1 plant_search_data
			  21:48 id: INTEGER
			  21:72 block: BLOB?
			  PK id
			24:1 plant_search_idx
			  24:47 segid: 
			  24:54 term: 
			  24:60 pgno: ?
			  PK segid, term
			25:1 plant_search_content
			  25:51 id: INTEGER
			  25:75 c0: ?
			  25:79 c1: ?
			  PK id
			26:1 plant_search_docsize
			  26:51 id: INTEGER
			  26:75 sz: BLOB?
			  PK id
			27:1 plant_search_config
			  27:50 k: 
			  27:65 v: ?
			  PK k
			29:1 gauge
			  29:21 bed_id: INTEGER?
			  29:57 litres: NUMERIC(4, 1)?
			  UK bed_id
			  29:36 FK bed_id -> bed(id)
			""");

	[VerifyTest]
	public void AScriptOfSqlServerGivesEveryTable() =>
		Holds(
			"museum.sql",
			"""
			59:1 dbo.Room
			  60:2 Id: int
			  61:2 Name: nvarchar(100)
			  62:2 Floor: smallint
			  63:2 Height ] in m: decimal(5, 2)?
			  PK Id
			  UK Floor, Name
			80:1 dbo.Exhibit
			  81:2 Id: uniqueidentifier
			  82:2 Code: dbo.Code
			  83:2 RoomId: int?
			  84:2 Title: nvarchar(max)
			  85:2 Value: money?
			  86:2 Insured: ?
			  87:2 Label: ?
			  88:2 ValidFrom: datetime2(7)
			  89:2 ValidTo: datetime2(7)
			  PK Id
			  UK Code
			  179:1 FK RoomId -> dbo.Room(Id)
			117:1 loans.Loan
			  118:2 ExhibitId: uniqueidentifier
			  119:2 Start: date
			  120:2 Borrower: varchar(80)?
			  121:2 Insurance: xml?
			  PK ExhibitId, Start
			  190:1 FK ExhibitId -> dbo.Exhibit(Id)
			134:1 dbo.Guide
			  135:2 Id: int
			  136:2 RoomId: int?
			  137:2 Since: datetime
			  PK Id
			  UK RoomId
			  185:1 FK RoomId -> dbo.Room(Id)
			""");

	/// <summary>The place of a table counts from the keyword line, whichever line break the file has.</summary>
	[VerifyTest]
	[Row("library.sql")]
	[Row("shop.sql")]
	[Row("garden.sql")]
	[Row("museum.sql")]
	public void ADumpReadsTheSameWithTheLineBreaksOfWindows(string name)
	{
		var source = SqlText.Corpus(name);
		var document = NotNull(SqlText.Read(source.Replace("\n", "\r\n", StringComparison.Ordinal), out var problems));

		problems.Should().BeEmpty();
		SqlText.Describe(document.Tables).Should().Equal(SqlText.Describe(NotNull(SqlText.Read(source, out _)).Tables));
	}

	[VerifyTest]
	public void TheDocumentKeepsTheTextAfterTheKeywordLine()
	{
		var document = NotNull(SqlText.Read("sql  \r\nCREATE TABLE a (id int);\r\n", out _));

		document.Text.Should().Be("CREATE TABLE a (id int);\r\n");
		document.DiagramType.Should().Be("sql");
	}

	/// <summary>The type of a column is the text of the file up to the first attribute.</summary>
	[VerifyTest]
	[Row("int", "int?")]
	[Row("numeric(10, 2) NOT NULL", "numeric(10, 2)")]
	[Row("NUMERIC (10,2) DEFAULT 0 NOT NULL", "NUMERIC (10,2)")]
	[Row("character varying(20) DEFAULT 'a, b) NOT NULL'::character varying", "character varying(20)?")]
	[Row("timestamp(3) with time zone DEFAULT now() NOT NULL", "timestamp(3) with time zone")]
	[Row("timestamp without time zone", "timestamp without time zone?")]
	[Row("interval day to second(3) NOT NULL", "interval day to second(3)")]
	[Row("double   precision /* wide */ NOT NULL", "double precision")]
	[Row("text[] DEFAULT ARRAY['a', 'b']::text[] NOT NULL", "text[]")]
	[Row("integer[3][3] NOT NULL", "integer[3][3]")]
	[Row("integer [3] NOT NULL", "integer [3]")]
	[Row("shop.\"Mood\" NOT NULL", "shop.\"Mood\"")]
	[Row("shop.key DEFAULT 'a'::shop.key NOT NULL", "shop.key")]
	[Row("shop.comment[] DEFAULT shop.unique('a')::shop.primary", "shop.comment[]?")]
	[Row("geometry(Point,4326)", "geometry(Point,4326)?")]
	[Row("int(11) unsigned zerofill NOT NULL AUTO_INCREMENT", "int(11) unsigned zerofill")]
	[Row("enum('a','b, c)','it''s') NOT NULL", "enum('a','b, c)','it''s')")]
	[Row("varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL", "varchar(20)")]
	[Row("char(36) CHARSET ascii NOT NULL", "char(36)")]
	[Row("[nvarchar](max) NOT NULL", "nvarchar(max)")]
	[Row("[dbo].[Code] NULL", "dbo.Code?")]
	[Row("[decimal](18, 2) CONSTRAINT [DF] DEFAULT ((0)) NOT NULL", "decimal(18, 2)")]
	[Row("UNSIGNED BIG INT", "UNSIGNED BIG INT?")]
	[Row("", "?")]
	[Row("NOT NULL", "")]
	[Row("AS (a + (b * 2)) PERSISTED NOT NULL", "")]
	[Row("int GENERATED BY DEFAULT AS IDENTITY (START WITH 1) NOT NULL", "int")]
	[Row("int DEFAULT NULL", "int?")]
	[Row("int DEFAULT -1 NOT NULL", "int")]
	[Row("int DEFAULT (1 + (2)) NOT NULL", "int")]
	[Row("int DEFAULT NEXT VALUE FOR [dbo].[seq] NOT NULL", "int")]
	[Row("int CHECK (a IN (1, 2) AND b <> ')') NOT NULL", "int")]
	[Row("timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3)", "timestamp")]
	[Row("int NOT NULL REFERENCES b (id) ON DELETE SET NULL ON UPDATE SET DEFAULT", "int")]
	[Row("int REFERENCES b ON DELETE SET DEFAULT NOT NULL", "int")]
	public void AColumnHasTheTypeOfTheFileAndWhetherItMayBeNull(string type, string expected)
	{
		var columns = Single(SqlText.Tables($"CREATE TABLE a (\n  x {type},\n  \"last, one\" int\n);")).Columns;

		columns.Should().HaveCount(2);
		(columns[0].Type + (columns[0].IsNullable ? "?" : "")).Should().Be(expected);
		columns[1].Name.Should().Be("last, one");
	}

	[VerifyTest]
	[Row("CREATE TABLE a (x int)", "a", "x")]
	[Row("create table if not exists A.b (X int)", "A.b", "X")]
	[Row("CREATE TABLE shop.dbo.b (x int)", "dbo.b", "x")]
	[Row("CREATE TABLE shop..b (x int)", "b", "x")]
	[Row("CREATE TABLE \"a \"\"b\"\"\" (\"x;y\" int)", "a \"b\"", "x;y")]
	[Row("CREATE TABLE `a``b` (`x)` int)", "a`b", "x)")]
	[Row("CREATE TABLE [a]]b] ([x,] int)", "a]b", "x,")]
	[Row("CREATE TABLE [2026] ([1 x] int)", "2026", "1 x")]
	[Row("CREATE TABLE 'a''b' ('x' int)", "a'b", "x")]
	[Row("CREATE TABLE größe (x$1 int)", "größe", "x$1")]
	[Row("CREATE TABLE #a (@x int)", "#a", "@x")]
	public void ANameLosesItsQuotes(string text, string table, string column)
	{
		var read = Single(SqlText.Tables(text));
		read.Name.ToString().Should().Be(table);
		Single(read.Columns).Name.Should().Be(column);
	}

	/// <summary>A word that starts an index or a constraint is the name of a column when a type follows it.</summary>
	[VerifyTest]
	[Row("key text PRIMARY KEY", "key")]
	[Row("key varchar(20)", "key")]
	[Row("key text UNIQUE", "key")]
	[Row("key", "key")]
	[Row("key \"char\" NOT NULL", "key")]
	[Row("key \"char\"", "key")]
	[Row("index shop.\"Mood\" DEFAULT 'a'", "index")]
	[Row("KEY \"by a\" (a)", null)]
	[Row("index int NOT NULL", "index")]
	[Row("index nvarchar(max)", "index")]
	[Row("period int", "period")]
	[Row("exclude boolean DEFAULT false", "exclude")]
	[Row("key enum('a')", "key")]
	[Row("KEY (a)", null)]
	[Row("KEY by_a (a)", null)]
	[Row("KEY `by a` (`a`(10) DESC) USING BTREE COMMENT 'a, b'", null)]
	[Row("KEY by_a USING BTREE (a)", null)]
	[Row("INDEX by_a NONCLUSTERED (a) WITH (FILLFACTOR = 80)", null)]
	[Row("FULLTEXT KEY by_a (a)", null)]
	[Row("FULLTEXT INDEX (a)", null)]
	[Row("SPATIAL INDEX by_a (a)", null)]
	[Row("CHECK (a > 0)", null)]
	[Row("CONSTRAINT c CHECK (a > 0) NOT ENFORCED", null)]
	[Row("EXCLUDE USING gist (a WITH &&) WHERE (a > 0)", null)]
	[Row("PERIOD FOR SYSTEM_TIME (a, b)", null)]
	public void AnIndexOrACheckIsNoColumn(string element, string? column)
	{
		var names = Single(SqlText.Tables($"CREATE TABLE t (a int, {element}, z int);")).Columns.Select(c => c.Name);

		names.Should().Equal(column is null ? ["a", "z"] : ["a", column, "z"]);
	}

	[VerifyTest]
	[Row("a int PRIMARY KEY", "PK a")]
	[Row("a int KEY", "PK a")]
	[Row("a int CONSTRAINT pk PRIMARY KEY CLUSTERED WITH (FILLFACTOR = 80) ON [PRIMARY]", "PK a")]
	[Row("a int PRIMARY KEY DESC ON CONFLICT REPLACE AUTOINCREMENT", "PK a")]
	[Row("a int UNIQUE", "UK a")]
	[Row("a int UNIQUE KEY", "UK a")]
	[Row("a int UNIQUE NULLS NOT DISTINCT", "UK a")]
	[Row("a int, b int, PRIMARY KEY (a, b)", "PK a, b")]
	[Row("a int, b int, CONSTRAINT PRIMARY KEY USING BTREE (a, b)", "PK a, b")]
	[Row("a int, b int, CONSTRAINT [x] PRIMARY KEY CLUSTERED ([b] ASC, [a] DESC) WITH (IGNORE_DUP_KEY = OFF) ON [PRIMARY]", "PK b, a")]
	[Row("a int, UNIQUE KEY `by a` (`a`(10))", "UK a")]
	[Row("a int, UNIQUE (a) ON CONFLICT IGNORE", "UK a")]
	[Row("a int, UNIQUE ((lower(a)))", null)]
	[Row("a int, UNIQUE (lower(a))", null)]
	public void AKeyHasItsColumns(string elements, string? key) =>
		Single(SqlText.Tables($"CREATE TABLE t ({elements});")).Keys.Select(k => $"{(k.IsPrimary ? "PK" : "UK")} {string.Join(", ", k.Columns)}").Should().Equal(key is null ? [] : [key]);

	[VerifyTest]
	[Row("x int REFERENCES b", "x -> b()")]
	[Row("x int CONSTRAINT f REFERENCES b (id) MATCH FULL DEFERRABLE", "x -> b(id)")]
	[Row("x int FOREIGN KEY REFERENCES b(id)", "x -> b(id)")]
	[Row("x int, y int, FOREIGN KEY (x, y) REFERENCES b (id, no) ON DELETE SET NULL (x)", "x, y -> b(id, no)")]
	[Row("x int, CONSTRAINT `f` FOREIGN KEY `i` (`x`) REFERENCES `b` (`id`) ON DELETE CASCADE", "x -> b(id)")]
	[Row("x int, FOREIGN KEY (x) REFERENCES B (ID)", "x -> b(ID)")]
	[Row("x int, FOREIGN KEY (x) REFERENCES later (id)", "x -> later(id)")]
	[Row("x int, FOREIGN KEY (x) REFERENCES elsewhere (id)", "x -x elsewhere(id)")]
	[Row("x int REFERENCES a", "x -> a()")]
	public void AForeignKeyFindsItsTable(string elements, string key)
	{
		var table = SqlText.Tables($"CREATE TABLE b (id int, no int); CREATE TABLE a ({elements}); CREATE TABLE later (id int);")[1];

		var read = Single(table.ForeignKeys);
		$"{string.Join(", ", read.Columns)} {(read.Target is null ? "-x" : "->")} {read.Target?.Name ?? read.Table}({string.Join(", ", read.References)})".Should().Be(key);
	}

	[VerifyTest]
	public void AForeignKeyPrefersTheTableOfItsSchema()
	{
		var tables = SqlText.Tables(
			"CREATE TABLE x.b (id int); CREATE TABLE y.b (id int); CREATE TABLE y.a (i int REFERENCES b, j int REFERENCES x.b, k int REFERENCES z.b); CREATE TABLE c (i int REFERENCES b);");

		tables[2].ForeignKeys.Select(k => k.Target?.Name.ToString()).Should().Equal(["y.b", "x.b", null]);
		Single(tables[3].ForeignKeys).Target.Should().BeSameAs(tables[0]);
	}

	[VerifyTest]
	[Row("ALTER TABLE a ADD b int NOT NULL;", "b: int")]
	[Row("ALTER TABLE a ADD COLUMN IF NOT EXISTS b int;", "b: int?")]
	[Row("ALTER TABLE a ADD COLUMN IF NOT EXISTS id text;", "")]
	[Row("ALTER TABLE IF EXISTS ONLY a ADD COLUMN b int, ADD COLUMN c text;", "b: int?|c: text?")]
	[Row("ALTER TABLE `a` ADD COLUMN `b` int NOT NULL COMMENT 'x' AFTER `id`, ADD c int FIRST, ADD INDEX (b), ENGINE=InnoDB;", "b: int|c: int?")]
	[Row("ALTER TABLE a ADD (b int, c numeric(4, 1));", "b: int?|c: numeric(4, 1)?")]
	[Row("ALTER TABLE a ADD b int NULL, c int NOT NULL, CONSTRAINT u UNIQUE (b)\nGO", "b: int?|c: int|UK b")]
	[Row("ALTER TABLE a DROP COLUMN x, ADD b int, DROP COLUMN y;", "b: int?")]
	[Row("ALTER TABLE a ADD PRIMARY KEY (id), ADD UNIQUE KEY u (id), MODIFY id int AUTO_INCREMENT;", "PK id|UK id")]
	[Row("ALTER TABLE ONLY a ADD CONSTRAINT p PRIMARY KEY (id);", "PK id")]
	[Row("ALTER TABLE a ADD CONSTRAINT p PRIMARY KEY USING INDEX i;", "")]
	[Row("ALTER TABLE a ALTER COLUMN id ADD GENERATED ALWAYS AS IDENTITY (START WITH 1);", "")]
	[Row("ALTER TABLE a WITH NOCHECK ADD CONSTRAINT c CHECK (id > 0)\nALTER TABLE a CHECK CONSTRAINT c", "")]
	[Row("ALTER TABLE a ADD b int\nUPDATE a SET b = 1, id = 2\nALTER TABLE a ADD c int", "b: int?|c: int?")]
	[Row("ALTER TABLE a ADD PARTITION (PARTITION p VALUES LESS THAN (3));", "")]
	[Row("CREATE UNIQUE INDEX i ON a (id);", "UK id")]
	[Row("CREATE UNIQUE INDEX CONCURRENTLY IF NOT EXISTS i ON ONLY a USING btree (id DESC NULLS LAST) INCLUDE (x) WITH (fillfactor = 70);", "UK id")]
	[Row("CREATE UNIQUE CLUSTERED INDEX i ON a (id) WHERE ([id] IS NOT NULL) WITH (ONLINE = OFF)", "UK id")]
	[Row("CREATE UNIQUE INDEX i ON a (id) WHERE id IS NULL;", "")]
	[Row("CREATE UNIQUE INDEX i ON a (id) WHERE deleted IS NOT NULL;", "")]
	[Row("CREATE UNIQUE INDEX i ON a (lower(id));", "")]
	[Row("CREATE UNIQUE INDEX i ON a ((id || 'a'));", "")]
	[Row("CREATE UNIQUE INDEX i ON elsewhere (id);", "")]
	[Row("CREATE UNIQUE INDEX i;", "")]
	[Row("CREATE INDEX i ON a (id);", "")]
	public void ALaterStatementAddsToItsTable(string text, string added)
	{
		var tables = SqlText.Tables($"CREATE TABLE a (id int);\n{text}\nCREATE TABLE z (id int);");

		tables.Should().HaveCount(2);
		var lines = tables[0].Columns.Skip(1).Select(c => $"{c.Name}: {c.Type}{(c.IsNullable ? "?" : "")}").Concat(tables[0].Keys.Select(k => $"{(k.IsPrimary ? "PK" : "UK")} {string.Join(", ", k.Columns)}"));
		string.Join('|', lines).Should().Be(added);
	}

	[VerifyTest]
	public void ACommentIsReadFromEachDialectsPlace()
	{
		var tables = SqlText.Tables(
			"""
			CREATE TABLE s.a (x int, y int, z int);
			COMMENT ON TABLE s.a IS 'It''s a; table';
			COMMENT ON COLUMN s.a.x IS E'line\n\'two\' \u00e9 \\';
			COMMENT ON COLUMN a."y" IS $c$it's y$c$;
			COMMENT ON COLUMN s.a.z IS 'gone';
			COMMENT ON COLUMN s.a.z IS NULL;
			COMMENT ON COLUMN s.a.none IS 'no column';
			COMMENT ON COLUMN none.x IS 'no table';
			COMMENT ON INDEX a IS 'no table';
			CREATE TABLE b (x int);
			COMMENT ON TABLE b IS N'C:\';
			""");

		tables[0].Comment.Should().Be("It's a; table");
		tables[0].Columns.Select(c => c.Comment).Should().Equal(["line\n'two' é \\", "it's y", null]);
		tables[1].Comment.Should().Be("C:\\");

		var table = Single(SqlText.Tables("CREATE TABLE b (x int COMMENT 'it\\'s ''x''\\n', y int COMMENT = \"y\\\"\") ENGINE=InnoDB COMMENT='b; \\\\';"));
		table.Comment.Should().Be("b; \\");
		table.Columns.Select(c => c.Comment).Should().Equal(["it's 'x'\n", "y\""]);
	}

	[VerifyTest]
	[Row("CREATE TABLE b LIKE a;", "id: int|x: text?|PK id")]
	[Row("CREATE TABLE b (LIKE a INCLUDING ALL, y int);", "id: int|x: text?|y: int?|PK id")]
	[Row("CREATE TABLE b (LIKE a INCLUDING DEFAULTS);", "id: int|x: text?")]
	[Row("CREATE TABLE b (y int, x text) INHERITS (a);", "id: int|y: int?|x: text?")]
	[Row("CREATE TABLE b PARTITION OF a FOR VALUES IN (1, 2);", "id: int|x: text?|PK id")]
	[Row("CREATE TABLE b AS SELECT 1 AS id, 2 AS no;", "")]
	[Row("CREATE TABLE b (SELECT * FROM a);", "")]
	[Row("CREATE TABLE b (y) AS SELECT 1;", "y: ?")]
	[Row("CREATE VIRTUAL TABLE b USING fts5(x, y);", "")]
	[Row("CREATE TABLE b ();", "")]
	[Row("CREATE TEMPORARY TABLE b (y int);", "y: int?")]
	[Row("CREATE FOREIGN TABLE b (y int OPTIONS (n 'y')) SERVER s;", "y: int?")]
	[Row("CREATE TABLE b (y int,)", "y: int?")]
	public void ATableTakesTheColumnsItIsMadeFrom(string text, string expected)
	{
		var table = SqlText.Tables($"CREATE TABLE a (id int PRIMARY KEY, x text);\n{text}")[1];

		var lines = table.Columns.Select(c => $"{c.Name}: {c.Type}{(c.IsNullable ? "?" : "")}").Concat(table.Keys.Select(k => $"{(k.IsPrimary ? "PK" : "UK")} {string.Join(", ", k.Columns)}"));
		string.Join('|', lines).Should().Be(expected);
	}

	/// <summary>
	/// A statement is skipped to its end: the table after it is read, and none in it. The <c>fake</c> table stands where a
	/// reader that ends the statement too early finds it.
	/// </summary>
	[VerifyTest]
	[RowSource(nameof(Skipped))]
	public void AStatementIsSkippedToItsEnd(string text)
	{
		var tables = SqlText.Tables($"CREATE TABLE a (id int);\n{text}\nCREATE TABLE z (id int);");

		tables.Select(t => t.Name.ToString()).Should().Equal(["a", "z"]);
	}

	public static IEnumerable<string> Skipped()
	{
		const string Fake = "CREATE TABLE fake (id int);";
		return
		[
			// Strings and their escapes.
			$"INSERT INTO a VALUES ('it''s; {Fake}');",
			$"INSERT INTO a VALUES ('\n{Fake}\n');",
			"INSERT INTO a VALUES ('C:\\');",
			$"SELECT E'it\\'s;\n{Fake}';",
			$"SELECT N'it''s;\n{Fake}';",
			$"CREATE TABLE IF NOT EXISTS a (id int) ENGINE=InnoDB;\nINSERT INTO a VALUES ('it\\'s;\n{Fake}', \"\\\";\n{Fake}\");",
			$"CREATE TABLE IF NOT EXISTS `a` (`id` int);\nINSERT INTO a VALUES ('\\\\'), ('\\';\n{Fake}');",
			"CREATE TABLE IF NOT EXISTS `a` (`id` INTEGER PRIMARY KEY AUTOINCREMENT);\nINSERT INTO a VALUES ('\\');",

			// Dollar quotes.
			$"SELECT $$it's;\n{Fake}$$;",
			$"SELECT $a$ $$;\n{Fake} $b$ $a$;",
			$"DO $do$\nBEGIN\n{Fake}\nEND\n$do$ LANGUAGE plpgsql;",
			"PREPARE p AS SELECT $1, $2;",

			// Quoted names.
			$"SELECT \"a;\n{Fake}\";",
			$"SELECT `a;\n{Fake}`;",
			"SELECT [a'b;], [c]]'] FROM [d\"];",
			"SELECT x[1], ARRAY['a]', 'b'], '{}'::int[], (ARRAY[1])[1];",

			// Comments.
			$"/* ;\n{Fake} */",
			$"/* a /* b */\n{Fake} */",
			"/* a /* b */",
			"/* a /* b */ SELECT 1; /* c */",
			$"-- it's\n--{Fake}",
			$"# it's\n#\n/*!50003 CREATE TRIGGER t /* x; */\n{Fake} END */;",
			$"SELECT 1; /*!40101 SET x = 1 */; # it's {Fake}",
			"SELECT data #>> '{a}', data #- '{b}' FROM a;",

			// Lines of the dialects' own tools.
			"\\connect \"it's\"\n\\.\n:setvar x \"it's\n.mode it's",

			// PostgreSQL's rows.
			$"COPY a (id, \"b\") FROM stdin;\n1\tit's\n{Fake}\n\\.x\n\\N\t$$\n\\.",
			"COPY a FROM stdin WITH (FORMAT csv);\n\\.",
			"COPY a TO STDOUT;",
			"COPY a FROM stdin;",

			// A row that reads as the line GO of SQL Server, after a routine and in a dump without one.
			"CREATE FUNCTION f() RETURNS int LANGUAGE sql AS $$ SELECT 1; $$;\nCREATE TABLE IF NOT EXISTS a (id int);\nCOPY a (id) FROM stdin;\nBA\t29\nGO\t52\nGO\n\\.\nSELECT 1;",
			"COPY a (id) FROM stdin;\nit's\nGO\n\\.\nCREATE FUNCTION f() RETURNS int LANGUAGE sql AS $$ SELECT 1; $$;",
			"-- PostgreSQL database dump\nCREATE FUNCTION f() RETURNS int LANGUAGE sql AS $$ SELECT 1; $$;\nCREATE VIEW v AS\n SELECT id,\n    go\n   FROM b;",

			// Names that are keywords of a body.
			"CREATE FUNCTION f(begin date, \"end\" date) RETURNS integer LANGUAGE sql AS $$ SELECT 1; $$;",
			"CREATE FUNCTION f() RETURNS TABLE(\"case\" text, begin date) LANGUAGE sql AS $$ SELECT 1; $$;",
			"CREATE FUNCTION begin() RETURNS s.begin LANGUAGE sql AS 'SELECT 1';",
			$"CREATE FUNCTION f() RETURNS int LANGUAGE sql BEGIN ATOMIC\n SELECT id,\n    begin\n   FROM a\n  ORDER BY begin;\n{Fake}\nEND;",
			$"CREATE FUNCTION f() RETURNS text LANGUAGE sql BEGIN ATOMIC\n SELECT \"substring\"('abc' FROM CASE WHEN true THEN 1 END FOR 2);\n{Fake}\nEND;",
			$"CREATE TRIGGER t AFTER INSERT ON a BEGIN\n  UPDATE a SET begin = 1, end = begin WHERE begin IS NULL AND end > 2;\n{Fake}\nEND;",
			$"CREATE TRIGGER t AFTER UPDATE OF begin ON a BEGIN\n  SELECT begin AS begin FROM a;\n{Fake}\nEND;",
			$"CREATE PROCEDURE p(begin date, end date) BEGIN DECLARE begin int; BEGIN SET begin = 2; END;\n{Fake}\nEND;",

			// Routines.
			$"CREATE FUNCTION f() RETURNS int LANGUAGE sql AS $$ SELECT 1;\n{Fake} $$;",
			$"CREATE OR REPLACE FUNCTION f() RETURNS int LANGUAGE sql BEGIN ATOMIC\n  SELECT CASE WHEN true THEN 1 END;\n{Fake}\nEND;",
			$"CREATE TRIGGER t AFTER INSERT ON a BEGIN\n  UPDATE a SET id = CASE id WHEN 1 THEN 2 END;\n{Fake}\nEND;",
			$"CREATE PROCEDURE p()\nBEGIN\n  IF x THEN SET y = 1; END IF;\n  WHILE x DO SET y = 2; END WHILE;\n  l: LOOP LEAVE l; END LOOP l;\n  CASE x WHEN 1 THEN SET y = 3; END CASE;\n{Fake}\nEND;",
			"CREATE PROCEDURE p() DELETE FROM a;",
			"CREATE TRIGGER t BEFORE INSERT ON a FOR EACH ROW EXECUTE FUNCTION f();",
			"CREATE CONSTRAINT TRIGGER t AFTER INSERT ON a FOR EACH ROW EXECUTE FUNCTION f();",
			"CREATE EVENT TRIGGER t ON ddl_command_end EXECUTE FUNCTION f();",
			"ALTER FUNCTION f() OWNER TO someone;",
			$"CREATE RULE r AS ON DELETE TO a DO INSTEAD (UPDATE a SET id = 0;\n{Fake});",
			$"CREATE PROCEDURE p AS SELECT 1; BEGIN TRANSACTION; COMMIT;\n{Fake}\nGO",
			$"CREATE PROC p AS\n{Fake}\nIF 1 = 1 BEGIN SELECT 1; END\n{Fake}\n  go 5 -- twice",
			$"CREATE OR ALTER TRIGGER t ON a AFTER INSERT AS BEGIN\n{Fake}\nEND\nGO",
			$"ALTER PROCEDURE p AS SELECT 1;\n{Fake}\nGO",
			"CREATE PROCEDURE p AS BEGIN BEGIN TRAN; COMMIT; END;",

			// MySQL's DELIMITER.
			$"DELIMITER $$\nCREATE DEFINER=`root`@`localhost` PROCEDURE p()\nBEGIN\n  SELECT '$$';\n{Fake}\nEND$$\nDELIMITER ;",
			$"DELIMITER //\nCREATE TRIGGER t BEFORE INSERT ON a FOR EACH ROW BEGIN SET @x = 1;\n{Fake}\nEND //\ndelimiter ;",
			$"DELIMITER ;;\nCREATE PROCEDURE p() SELECT 1;\n{Fake}\n;;\nDELIMITER ;",
			$"DELIMITER |\nCREATE EVENT e ON SCHEDULE EVERY 1 DAY DO BEGIN SELECT 1;\n{Fake}\nEND\nDELIMITER ;",

			// Statements that name a table.
			"CREATE PUBLICATION p FOR TABLE a;",
			"CREATE TYPE t AS TABLE (id int);",
			"GRANT CREATE TABLE TO someone;",
			"CREATE VIEW v AS SELECT 1 AS id;",
			"CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW v AS SELECT 1;",
			"DROP TABLE a;",
			"ALTER TABLE elsewhere OWNER TO someone;",
			"ALTER TABLE elsewhere ALTER COLUMN id SET DEFAULT 1;",

			// SQL Server needs no ';'.
			"USE shop\nSET NOCOUNT ON\nINSERT INTO a VALUES (1)",
			"IF 1 = 0\nBEGIN\nPRINT 'a'\nEND",
			"IF OBJECT_ID('q') IS NULL PRINT 'none'",
		];
	}

	/// <summary>A word of one dialect inside a longer name says nothing of the dialect.</summary>
	[VerifyTest]
	[Row("user_identity", "'it\\'s'")]
	[Row("identity", "'it\\'s'")]
	[Row("postgresql_users", "'it\\'s'")]
	[Row("a_pragma_autoincrement", "'it\\'s'")]
	public void ANameIsNoWordOfADialect(string name, string text) =>
		Single(SqlText.Tables($"CREATE TABLE {name} (id INT PRIMARY KEY AUTO_INCREMENT, name text) ENGINE=InnoDB;\nINSERT INTO {name} VALUES (1, {text});")).Name.Name.Should().Be(name);

	/// <summary>SQL Server Management Studio can write a table in an <c>IF</c>.</summary>
	[VerifyTest]
	[Row("IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = 1)\nBEGIN\nCREATE TABLE [b]([id] [int])\nEND\nGO")]
	[Row("IF OBJECT_ID('b') IS NULL CREATE TABLE b (id int)")]
	[Row("BEGIN TRANSACTION CREATE TABLE b (id int) COMMIT")]
	[Row("CREATE SCHEMA s\n  CREATE TABLE b (id int)")]
	[Row("DELIMITER //\nCREATE TABLE b (id int)//\nDELIMITER ;")]
	[Row("CREATE TABLE b (id int)\nGO\nCREATE PROCEDURE p AS SELECT 1; CREATE TABLE fake (id int)")]
	public void ATableIsFoundInsideAnotherStatement(string text) =>
		SqlText.Tables($"CREATE TABLE a (id int)\n{text}").Select(t => t.Name.Name).Should().Equal(["a", "b"]);

	private static void Holds(string name, string expected)
	{
		var document = NotNull(SqlText.Read(SqlText.Corpus(name), out var problems));

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		SqlText.Describe(document.Tables).Should().Equal(expected.ReplaceLineEndings("\n").Split('\n'));
	}
}
