using AwesomeAssertions;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("gitGraph", ...)</c>, the parser of mermaid 12.3.0, and the
/// errors of the db in mermaid 12.3.0's <c>gitGraphAst.ts</c>.
/// </summary>
public class GitParserTests
{
	[Test]
	[Arguments("gitGraph")]
	[Arguments("gitGraph:")]
	[Arguments("gitGraph :\ncommit")]
	[Arguments("gitGraph TB:\ncommit")]
	[Arguments("gitGraph BT :\ncommit")]
	[Arguments("gitGraph commit")]
	[Arguments("gitGraph %% c\ncommit")]
	[Arguments("\n\ngitGraph\ncommit\n")]
	[Arguments("gitGraph\ncommit \"a message\"\n")]
	[Arguments("gitGraph\ncommit id:\"1\" msg:\"m\" tag:\"v1\" tag:'v2' type:HIGHLIGHT\n")]
	[Arguments("gitGraph\ncommit\nbranch 1.0.1\nbranch azAZ_-./test\nbranch \"branch\"\nbranch commits\n")]
	[Arguments("gitGraph\ncommit\nbranch feature order: 3\nswitch main\n")]
	[Arguments("gitGraph\r\n  commit\r\n  branch b\r\n  commit\r\n  checkout main\r\n  merge b\r\n")]
	[Arguments("gitGraph\n  title  x   y %% c\n  accTitle: t\n  accDescr {\n    d\n  }\n  commit\n")]
	[Arguments("gitGraph\ncommit id: \"A\"\nbranch b\ncommit\ncherry-pick id: \"A\" tag: \"\"\n")]
	[Arguments("gitGraph\ncommit\n%%{init: {\"theme\": \"dark\"}}%%\ncommit\n")]
	public void AcceptsWhatTheGrammarAndTheDbAccept(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[Test]
	[Arguments("gitGraphx\n")]
	[Arguments("gitGraph LR\ncommit\n")]
	[Arguments("gitGraph\ncommit commit\n")]
	[Arguments("gitGraph\ncommit id: A\n")]
	[Arguments("gitGraph\ncommit oops:\"x\"\n")]
	[Arguments("gitGraph\ncommit type: normal\n")]
	[Arguments("gitGraph\nbranch commit\n")]
	[Arguments("gitGraph\nbranch 12\n")]
	[Arguments("gitGraph\nbranch title\n")]
	[Arguments("gitGraph\nbranch b order: x\n")]
	[Arguments("gitGraph\nbranch b order: -1\n")]
	[Arguments("gitGraph\ncommit\nreset main\n")]
	[Arguments("gitGraph\ncommit\nreset main^\n")]
	[Arguments("gitGraph\ncommit id:\"1\" commit id:\"2\"\n")]
	[Arguments("commit\ngitGraph\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[Test]
	[Arguments("gitGraph\ncheckout b\n", "Trying to checkout branch which is not yet created. (Help try using \"branch b\")")]
	[Arguments("gitGraph\ncommit\nbranch main\n", "Trying to create an existing branch. (Help: Either use a new name if you want create a new branch or try using \"checkout main\")")]
	[Arguments("gitGraph\nmerge b\n", "Incorrect usage of \"merge\". Current branch (main)has no commits")]
	[Arguments("gitGraph\ncommit\nmerge b\n", "Incorrect usage of \"merge\". Branch to be merged (b) does not exist")]
	[Arguments("gitGraph\ncommit\nbranch b\nmerge b\n", "Incorrect usage of \"merge\". Cannot merge a branch to itself")]
	[Arguments("gitGraph\nbranch b\ncheckout main\ncommit\nmerge b\n", "Incorrect usage of \"merge\". Branch to be merged (b) has no commits")]
	[Arguments("gitGraph\ncommit\nbranch b\ncheckout main\nmerge b\n", "Incorrect usage of \"merge\". Both branches have same head")]
	[Arguments("gitGraph\ncommit\nbranch b\ncommit\nbranch c\nmerge b\n", "Cannot merge branch 'b' into itself.")]
	[Arguments("gitGraph\ncommit id: \"1\"\nbranch b\ncommit\ncheckout main\nmerge b id: \"1\"\n", "Incorrect usage of \"merge\". Commit with id:1 already exists, use different custom id")]
	[Arguments("gitGraph\ncommit\ncherry-pick\n", "Incorrect usage of \"cherryPick\". Source commit id should exist and provided")]
	[Arguments("gitGraph\ncommit\ncherry-pick id: \"A\"\n", "Incorrect usage of \"cherryPick\". Source commit id should exist and provided")]
	[Arguments("gitGraph\ncommit id: \"A\"\ncherry-pick id: \"A\"\n", "Incorrect usage of \"cherryPick\". Source commit is already on current branch")]
	[Arguments("gitGraph\ncommit id: \"A\"\nbranch b\ncherry-pick id: \"A\" parent: \"X\"\n", "Invalid operation: The specified parent commit is not an immediate parent of the cherry-picked commit.")]
	[Arguments("gitGraph\ncommit id: \"Z\"\nbranch b\ncommit id: \"A\"\ncheckout main\nmerge b id: \"M\"\nbranch c\ncherry-pick id: \"M\"\n", "Incorrect usage of cherry-pick: If the source commit is a merge commit, an immediate parent commit must be specified.")]
	public void RefusesWhatTheDbRefusesWithItsMessage(string source, string message)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		diagnostics.Single().Message.Should().Be(message);
	}

	[Test]
	public void ReportsAParseErrorBeforeADbError()
	{
		Mermaid.Default.TryParse("gitGraph\ncheckout b\ncommit oops\n", out _, out var diagnostics).Should().BeFalse();
		diagnostics.Single().Message.Should().StartWith("Parsing failed:");
	}

	[Test]
	public void ReadsEveryStatementAndOption()
	{
		const string Source = "gitGraph BT:\n  title My  graph\n  commit id: \"A\" msg: \"first\" \"second\" tag: \"t1\" tag: \"t2\" type: REVERSE type: HIGHLIGHT\n  branch \"dev elop\" order: 2\n  commit\n  switch main\n  merge \"dev elop\" id: \"M\" tag: \"m\" type: NORMAL\n  branch c\n  cherry-pick id: \"M\" parent: \"A\" tag: \"x\"\n";

		Mermaid.Default.TryParse(Source, out var parsed, out _).Should().BeTrue();
		var document = (GitDocument)parsed!;
		document.Direction.Should().Be(GitDirection.BT);
		document.DiagramTitle.Should().Be("My graph");
		document.Statements.Should().HaveCount(7);
		var commit = (GitCommit)document.Statements[0];
		commit.Id.Should().Be("A");
		commit.Message.Should().Be("second");
		commit.Type.Should().Be(GitCommitType.Highlight);
		string.Join(",", commit.Tags).Should().Be("t1,t2");
		var branch = (GitBranch)document.Statements[1];
		branch.Name.Should().Be("dev elop");
		branch.Order.Should().Be(2);
		((GitCommit)document.Statements[2]).Id.Should().BeNull();
		((GitCheckout)document.Statements[3]).Branch.Should().Be("main");
		var merge = (GitMerge)document.Statements[4];
		merge.Branch.Should().BeSameAs(branch.Name);
		merge.Id.Should().Be("M");
		merge.Type.Should().Be(GitCommitType.Normal);
		merge.Tags.Single().Should().Be("m");
		var cherryPick = (GitCherryPick)document.Statements[6];
		cherryPick.Id.Should().Be("M");
		cherryPick.Parent.Should().Be("A");
		cherryPick.Tags.Single().Should().Be("x");
	}

	[Test]
	public void KeepsEntityCodesAndReadsEscapes()
	{
		Mermaid.Default.TryParse("gitGraph\ncommit id: \"a#quot;b\" tag: \"x\\ny\"\n", out var parsed, out _).Should().BeTrue();
		var commit = (GitCommit)((GitDocument)parsed!).Statements[0];
		commit.Id.Should().Be("a#quot;b");
		commit.Tags.Single().Should().Be("x\ny");
	}

	[Test]
	public void GivesTheCommitsAndBranchesOfTheDb()
	{
		Mermaid.Default.TryParse("gitGraph\ncommit id: \"Z\"\nbranch b\ncommit id: \"A\"\ncommit id: \"Z\"\ncheckout main\ncommit\nmerge b tag: \"m\"\nbranch c\ncherry-pick id: \"A\"\ncherry-pick id: \"Z\" tag: \"\"\n", out var parsed, out _).Should().BeTrue();
		var data = GitData.Build((GitDocument)parsed!);

		string.Join(",", data.Branches.Select(b => b.Name)).Should().Be("main,b,c");
		var lines = data.Commits.Select(c => $"{c.Id}|{c.Branch}|{c.Kind}|{string.Join(";", c.Tags)}|{c.MergedFrom}").ToList();
		lines.Should().Equal(
			"A|b|Normal||",
			"Z|b|Normal||",
			"|main|Normal||",
			"|main|Merge|m|b",
			"|c|CherryPick|cherry-pick:A|",
			"|c|CherryPick||");
	}
}
