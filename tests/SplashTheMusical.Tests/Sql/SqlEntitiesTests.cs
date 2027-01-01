using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Diagrams.Er;

namespace SplashTheMusical.Tests.Sql;

/// <summary>The entities and the lines that the tables and the foreign keys of a file become.</summary>
public class SqlEntitiesTests
{
	/// <summary>The line of a foreign key from <c>b</c> to <c>a</c>, whose ends and dashes the constraints give.</summary>
	[VerifyTest]
	[Row("x int REFERENCES a", "a |o..o{ b : x")]
	[Row("x int NOT NULL REFERENCES a", "a ||..o{ b : x")]
	[Row("x int UNIQUE REFERENCES a", "a |o..o| b : x")]
	[Row("x int NOT NULL UNIQUE REFERENCES a (id)", "a ||..o| b : x")]
	[Row("x int PRIMARY KEY REFERENCES a", "a ||--o| b : x")]
	[Row("x int REFERENCES a, y int, PRIMARY KEY (y, X)", "a ||--o{ b : x")]
	[Row("x int REFERENCES a, y int, UNIQUE (x, y)", "a |o..o{ b : x")]
	[Row("x int NOT NULL, y int NOT NULL, FOREIGN KEY (x, y) REFERENCES a (id, no)", "a ||..o{ b : x, y")]
	[Row("x int NOT NULL, y int, FOREIGN KEY (x, y) REFERENCES a (id, no)", "a |o..o{ b : x, y")]
	[Row("x int, y int, PRIMARY KEY (x, y), FOREIGN KEY (y, x) REFERENCES a (id, no)", "a ||--o| b : y, x")]
	[Row("x int, y int, z int, PRIMARY KEY (x, y, z), FOREIGN KEY (x, y) REFERENCES a (id, no)", "a ||--o{ b : x, y")]
	[Row("x int PRIMARY KEY, y int NOT NULL, FOREIGN KEY (x, y) REFERENCES a (id, no)", "a ||..o| b : x, y")]
	[Row("x int, y int UNIQUE, FOREIGN KEY (x, y) REFERENCES a (id, no)", "a |o..o| b : x, y")]
	[Row("x int NOT NULL, FOREIGN KEY (x) REFERENCES a, UNIQUE (x)", "a ||..o| b : x")]
	public void TheEndsOfALineFollowTheConstraints(string elements, string line)
	{
		var document = SqlCorpus.Entities($"CREATE TABLE a (id int, no int, PRIMARY KEY (id, no));\nCREATE TABLE b ({elements});");

		SqlCorpus.Lines(document).Should().Equal([line]);
	}

	[VerifyTest]
	public void ALaterStatementChangesTheEnds()
	{
		const string Tables = "CREATE TABLE b (x int);\nCREATE TABLE a (id int);\nALTER TABLE b ADD CONSTRAINT f FOREIGN KEY (x) REFERENCES a (id);\n";

		SqlCorpus.Lines(SqlCorpus.Entities(Tables)).Should().Equal(["a |o..o{ b : x"]);
		SqlCorpus.Lines(SqlCorpus.Entities(Tables + "CREATE UNIQUE INDEX i ON b (x);")).Should().Equal(["a |o..o| b : x"]);
		SqlCorpus.Lines(SqlCorpus.Entities(Tables + "CREATE UNIQUE INDEX i ON b (x) WHERE x > 1;")).Should().Equal(["a |o..o{ b : x"]);
		SqlCorpus.Lines(SqlCorpus.Entities(Tables + "ALTER TABLE b ADD PRIMARY KEY (x);")).Should().Equal(["a ||--o| b : x"]);
	}

	[VerifyTest]
	public void EachForeignKeyIsALineAndATableOfItselfHasOne()
	{
		var document = SqlCorpus.Entities(
			"CREATE TABLE place (id int PRIMARY KEY, part_of int REFERENCES place);\nCREATE TABLE trip (start int NOT NULL REFERENCES place, finish int REFERENCES Place);");

		SqlCorpus.Lines(document).Should().Equal(["place |o..o{ place : part_of", "place ||..o{ trip : start", "place |o..o{ trip : finish"]);
	}

	[VerifyTest]
	public void AColumnHasItsTypeItsKeysAndItsComment()
	{
		var document = SqlCorpus.Entities(
			"""
			CREATE TABLE a (id int PRIMARY KEY, code varchar( 12 ) UNIQUE COMMENT 'On the box', b int UNIQUE REFERENCES b, c, PRIMARY KEY (b));
			CREATE TABLE b (id int, no int, at timestamp with time zone, UNIQUE (id, no));
			CREATE TABLE made AS SELECT 1;
			""");

		SqlCorpus.Rows(document).Should().Equal([
			"a",
			"  int id PK",
			"  varchar( 12 ) code UK - On the box",
			"  int b PK,FK,UK",
			"  \u00A0 c",
			"b",
			"  int id UK",
			"  int no UK",
			"  timestamp with time zone at",
			"made",
		]);
	}

	/// <summary>A table the file does not create is one entity without rows, after the file's own, for all the keys that name it.</summary>
	[VerifyTest]
	public void AForeignKeyToATableThatIsNotInTheFileDrawsItWithoutColumns()
	{
		var document = SqlCorpus.Entities("CREATE TABLE a (x int REFERENCES gone, y int NOT NULL REFERENCES Gone (id), z int REFERENCES lost);\nCREATE TABLE b (x int REFERENCES GONE);");

		SqlCorpus.Rows(document).Where(r => r[0] != ' ').Should().Equal(["a", "b", "gone", "lost"]);
		document.Statements.OfType<ErEntity>().Where(e => e.Name is "gone" or "lost").Should().OnlyContain(e => e.Attributes == null);
		SqlCorpus.Lines(document).Should().Equal(["gone |o..o{ a : x", "gone ||..o{ a : y", "lost |o..o{ a : z", "gone |o..o{ b : x"]);
	}

	[VerifyTest]
	[Row("CREATE TABLE s.a (x int REFERENCES s.b);\nCREATE TABLE S.b (id int);", "a|b")]
	[Row("CREATE TABLE s.a (x int REFERENCES b);\nCREATE TABLE s.b (id int);", "a|b")]
	[Row("CREATE TABLE s.a (x int REFERENCES c);", "a|c")]
	[Row("CREATE TABLE s.a (x int);\nCREATE TABLE t.b (id int);", "s.a|t.b")]
	[Row("CREATE TABLE s.a (x int);\nCREATE TABLE t.a (id int);", "s.a|t.a")]
	[Row("CREATE TABLE a (x int);\nCREATE TABLE t.a (id int);", "a|t.a")]
	[Row("CREATE TABLE s.a (x int REFERENCES t.b);", "s.a|t.b")]
	[Row("CREATE TABLE a (x int REFERENCES t.b);", "a|t.b")]
	[Row("CREATE TABLE a (x int REFERENCES t.a);", "a")]
	[Row("CREATE TABLE db.s.a (x int);\nCREATE TABLE db..b (id int);", "s.a|b")]
	[Row("CREATE TABLE s.a (x int);\nCREATE TABLE \"s.a\" (x int);", "s.a|\"s.a\"")]
	[Row("CREATE TABLE \"v1.a\" (x int);", "v1.a")]
	public void TheSchemaIsShownWhenTheFileUsesMoreThanOne(string text, string names) =>
		string.Join('|', SqlCorpus.Entities(text).Statements.OfType<ErEntity>().Select(e => e.Name)).Should().Be(names);

	[VerifyTest]
	public void TheCaseOfTheEndsHasEachOfThem()
	{
		var document = SqlCorpus.Entities(SqlCorpus.File("ends.sql"));

		SqlCorpus.Lines(document).Should().Equal([
			"ship |o..o{ ship : sister",
			"ship ||--o{ crew.berth : ship",
			"crew.sailor ||--o{ crew.berth : sailor",
			"ship ||..o{ cabin : ship",
			"register |o..o| cabin : ship_code, ship_year",
			"cabin ||..o{ crew.ticket : ship, deck",
			"crew.sailor ||..o| crew.ticket : sailor",
			"harbour.master ||..o{ log : port",
			"register |o..o{ log : entry",
		]);
		SqlCorpus.Rows(document).Where(r => r[0] != ' ').Should().Equal(["ship", "crew.sailor", "crew.berth", "cabin", "crew.ticket", "log", "register", "harbour.master"]);
	}

	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void TheCaseOfTheWordsDrawsThemAsTheyAre(bool html)
	{
		var texts = Texts(SqlCorpus.Source("words.sql"), html);

		foreach (var text in (string[])[
			"_log_", "_id_", "_not italic_, **not bold** and 2 * 3 * 4", "a*b*c", "a < b & c > d, <b>no tag</b>", "<i>x</i>", "#quot; #35; &amp; fa:fa-car",
			"C:\\temp\\_new_, \u223C5 to \u223C10", "two words", "The first line and the second", "enum('draft', 'ordered', 'packed', 'sen…",
			"What the shop last did with the order, which the customer s…", "__migrations", "_of_",
		])
		{
			texts.Where(t => Reads(t, text)).Should().NotBeEmpty($"'{text}' is not among {Shown(texts)}");
		}
	}

	/// <summary>No name, type or comment is read as Markdown, HTML, an entity code or an icon, with either kind of label.</summary>
	[VerifyTest]
	public void AnyTextIsDrawnAsItIs()
	{
		var part = Gen.OneOf("_", "*", "\\", "&", "<", ">", "#", ";", ":", "~", " ", "-", "`", "!", "/", "(", "[", "a", "B", "7", "é", "fa", "fa:fa-car", "#35", "amp;", "br", "<br>", "<!--", "-->", "$$", "😀");
		part.Array[1, 12].Select(string.Concat).Where(t => t.Trim().Length > 0).Sample(
			text =>
			{
				var comment = text.Replace("\\", "\\\\", StringComparison.Ordinal);
				var name = $"`{text.Replace("`", "``", StringComparison.Ordinal)}`";
				var source = $"sql\nCREATE TABLE {name} (id int COMMENT '{comment}') ENGINE=InnoDB;\nCREATE TABLE second ({name} int REFERENCES third);";
				var line = string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));
				var cell = line.Count(c => c == '~') > 1 ? line.Replace('~', '\u223C') : line;
				foreach (var html in (bool[])[true, false])
				{
					var texts = Texts(source, html);
					var cells = cell.Length > 60 ? 2 : 3;
					if (!texts.Any(t => Reads(t, line)) || texts.Count(t => Reads(t, cell)) < cells)
					{
						Fail($"'{text}' is drawn as {Shown(texts)} with htmlLabels {html}.");
					}
				}
			},
			iter: 400);
	}

	/// <summary>The label of a foreign key's line may wrap after a hyphen inside a word, and a character that is not the name's is still found.</summary>
	[VerifyTest]
	[Row("the name of a column fa:fa-carriage", "fa:fa-")]
	[Row("the name of a column <!--everything", "<!--")]
	public void ANameThatWrapsInsideAWordIsReadAsItIs(string name, string end)
	{
		var texts = Texts($"sql\nCREATE TABLE a (`{name}` int REFERENCES b);", html: true);

		texts.Where(t => Reads(t, name)).Should().HaveCount(2, "the column and the line have the name");
		var lines = Single(texts, t => t.Length > 1);
		lines.Should().HaveCount(2);
		lines[0].Should().EndWith(end);
		for (var i = 0; i < lines.Length; i++)
		{
			for (var at = 0; at <= lines[i].Length; at++)
			{
				bool ReadsWith(string line) => Reads([.. lines[..i], line, .. lines[(i + 1)..]], name);
				ReadsWith(lines[i].Insert(at, "q")).Should().BeFalse($"line {i} gains a character at {at}");
				if (at < lines[i].Length)
				{
					ReadsWith(lines[i].Remove(at, 1)).Should().BeFalse($"line {i} loses its character at {at}");
					ReadsWith(lines[i].Remove(at, 1).Insert(at, "q")).Should().BeFalse($"line {i} has another character at {at}");
				}
			}
		}

		Reads(lines[..1], name).Should().BeFalse("the last line is lost");
		Reads([.. lines, lines[1]], name).Should().BeFalse("the last line is there twice");
	}

	/// <summary>Whether the lines of a text hold <paramref name="text"/> and nothing else. A line ends at a space, which is not drawn, or inside a word.</summary>
	private static bool Reads(string[] lines, string text)
	{
		var at = 0;
		foreach (var line in lines)
		{
			at += at > 0 && at < text.Length && text[at] == ' ' ? 1 : 0;
			if (line.Length == 0 || !text.AsSpan(at).StartsWith(line, StringComparison.Ordinal))
			{
				return false;
			}

			at += line.Length;
		}

		return at == text.Length;
	}

	private static string Shown(List<string[]> texts) => string.Join(" | ", texts.Select(lines => string.Join('\u23CE', lines)));

	/// <summary>The texts of the drawing of <paramref name="source"/>, each as its lines. A line starts at a part with an <c>x</c>, and has a part for each word without HTML labels.</summary>
	private static List<string[]> Texts(string source, bool html)
	{
		var options = new RenderOptions { SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["htmlLabels"] = MermaidValue.FromBoolean(html) }) };
		var svg = XDocument.Parse(SqlCorpus.Stm.RenderSvg(source, options), LoadOptions.PreserveWhitespace);
		return [.. svg.Descendants().Where(e => e.Name.LocalName == "text")
			.Select(t => t.Elements().Aggregate(new List<string>(), (lines, part) =>
			{
				if (lines.Count == 0 || part.Attribute("x") is not null)
				{
					lines.Add("");
				}

				lines[^1] += part.Value;
				return lines;
			}).Select(line => line.Trim(' ')).ToArray())];
	}
}
