using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class GitWriterTests
{
	[VerifyTest]
	public void WritesOneStatementPerLine()
	{
		var document = new GitDocument
		{
			Direction = GitDirection.TB,
			DiagramTitle = "Flow",
			AccessibilityTitle = "a title",
			Statements =
			[
				new GitCommit { Id = "A", Message = "first", Tags = ["v1", "v2"], Type = GitCommitType.Highlight },
				new GitBranch("feature/x") { Order = 2 },
				new GitCommit(),
				new GitCheckout("main"),
				new GitMerge("feature/x") { Id = "M", Tags = ["m"], Type = GitCommitType.Reverse },
				new GitBranch("two words"),
				new GitCherryPick { Id = "M", Parent = "A", Tags = [""] },
			],
		};

		Mermaid.Default.Write(document).Should().Be("""
			gitGraph TB:
			    title Flow
			    accTitle: a title
			    commit id: "A" msg: "first" tag: "v1" tag: "v2" type: HIGHLIGHT
			    branch feature/x order: 2
			    commit
			    checkout main
			    merge feature/x id: "M" tag: "m" type: REVERSE
			    branch "two words"
			    cherry-pick id: "M" parent: "A" tag: ""

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[VerifyTest]
	[Row("commit")]
	[Row("title")]
	[Row("titles")]
	[Row("12")]
	[Row("LR")]
	[Row("a.")]
	[Row("")]
	[Row("a \"b\" \\ c")]
	[Row("x\ny")]
	public void QuotesABranchNameThatIsNotOneReference(string name)
	{
		var document = new GitBuilder().Commit().Branch(name).Commit().Checkout(GitDb.MainBranch).Merge(name).Build();

		var written = Mermaid.Default.Write(document);

		written.Should().Contain("branch \"");
		var read = (GitDocument)Mermaid.Default.Parse(written);
		DocumentDump.Lines(read).Should().Equal(DocumentDump.Lines(document));
	}

	[VerifyTest]
	[Row("commits")]
	[Row("1.0.1")]
	[Row("LRx")]
	[Row("cherry-picked")]
	public void LeavesAReferenceUnquoted(string name)
	{
		var document = new GitBuilder().Branch(name).Build();

		Mermaid.Default.Write(document).Should().Be($"gitGraph\n    branch {name}\n");
	}

	[VerifyTest]
	public void RefusesStatementsTheDbRefuses()
	{
		var document = new GitBuilder().Checkout("nowhere").Build();

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>().WithMessage("*Trying to checkout branch which is not yet created*");
	}

	[VerifyTest]
	[Row(-1.0)]
	[Row(1.5)]
	public void RefusesAnOrderIntCannotRead(double order)
	{
		var document = new GitBuilder().Branch("b", order).Build();

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[VerifyTest]
	public void RefusesATitleThatDoesNotReadBack()
	{
		var document = new GitDocument { DiagramTitle = "a %% b" };

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[VerifyTest]
	public void WritesAnUnsetDirectionAsTheBareHeader()
	{
		var document = new GitBuilder().Commit("A", tag: "v1").Build();

		var written = Mermaid.Default.Write(document);

		written.Should().Be("gitGraph\n    commit id: \"A\" tag: \"v1\"\n");
		((GitDocument)Mermaid.Default.Parse(written)).Direction.Should().BeNull();
	}
}
