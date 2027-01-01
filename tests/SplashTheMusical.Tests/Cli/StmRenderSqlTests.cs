using SplashTheMusical.Tests.Sql;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm</c> on a <c>.sql</c> file as it is, and on a source with the keyword line.</summary>
public class StmRenderSqlTests
{
	[VerifyTest]
	[Row("shop.sql")]
	[Row("SHOP.SQL")]
	public void AFileDrawsItsTables(string file)
	{
		var (code, output, problems) = Run(["render", file], file, SqlCorpus.File("shop.sql"));

		(code, problems).Should().Be((0, ""));
		output.Should().Be(SqlCorpus.Stm.RenderSvg(SqlCorpus.Source("shop.sql")) + "\n");
	}

	[VerifyTest]
	public void AFileWithTheKeywordLineIsReadAsItIs()
	{
		const string Source = "sql\nCREATE TABLE a (id int);";

		Run(["render", "a.sql"], "a.sql", Source).Output.Should().Be(SqlCorpus.Stm.RenderSvg(Source) + "\n");
	}

	/// <summary>A file's comments may start as front matter or as a directive does, and are comments.</summary>
	[VerifyTest]
	[Row("---\n-- title: the shop\n---\nCREATE TABLE a (id int);\n")]
	[Row("---------\nCREATE TABLE a (id int);\n")]
	public void ACommentOfDashesIsNoFrontMatter(string text)
	{
		var (code, output, problems) = Run(["render", "a.sql"], "a.sql", text);

		(code, problems).Should().Be((0, ""));
		output.Should().Be(SqlCorpus.Stm.RenderSvg("sql\nCREATE TABLE a (id int);") + "\n");
	}

	[VerifyTest]
	public void FormatWritesTheFileBack() =>
		Run(["format", "garden.sql"], "garden.sql", SqlCorpus.File("garden.sql")).Should().Be((0, SqlCorpus.File("garden.sql"), ""));

	/// <summary>A problem's line is its line in the file, and no text of a problem names another.</summary>
	[VerifyTest]
	public void AProblemHasTheFilesLine()
	{
		Run(["parse", "a.sql"], "a.sql", "CREATE TABLE a (id int);\nCREATE TABLE b (\n  id int,\n  5 int\n);\n").Should().Be(
			(0, "2:1: warning: The table 'b' is not read: expected a column or a constraint at column 3 of the statement's line 3, not '5'.\n", ""));
		Run(["render", "none.sql"], "none.sql", "\nSELECT 1;\n").Should().Be((1, "", "2:1: error: The file has no CREATE TABLE statement, so there is no table to draw.\n"));
	}

	private static (int Code, string Output, string Problems) Run(string[] args, string file, string text)
	{
		var host = new MemoryHost { Files = { [file] = text } };

		var code = Commands.StmCommand.Run(args, host);

		return (code, host.Stdout.ToString(), host.Stderr.ToString());
	}
}
