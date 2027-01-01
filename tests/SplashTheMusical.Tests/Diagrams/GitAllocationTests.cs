using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The git graph parser rents its text, tokens, values and the db's tables from the array pool, and interns names and
/// ids, so a parse allocates only the document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/>
/// holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class GitAllocationTests
{
	// No #name; entity code: FlowchartText.Prepare's ContainsAnyExceptInRange call allocates 96 bytes for each one. No <,
	// because the db's sanitizeText then writes a new string.
	private const string Source = "gitGraph LR:\n  title Git  flow\n  accTitle: a title\n  accDescr {\n    one\n    two\n  }\n  commit id: \"A\" msg: \"start\" tag: 'v1'\n  branch develop order: 2\n  commit type: HIGHLIGHT\n  checkout main\n  merge develop id: \"M\" tag: \"m\\n&amp;\"\n  switch develop\n  cherry-pick id: \"A\" tag: \"x\"\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("gitGraph", 0, ResourceLimits.Default, []);
		GitDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = GitParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		context.Diagnostics.Should().BeEmpty();
		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((GitDocument)Sink!));
		parse.Should().Be(model);
	}

	[VerifyTest]
	public void CommentsThatAreNoAnnotationsAllocateNothing()
	{
		const string Commented = "%% a comment\n" + Source + "  %% @2 is no word\n  %% mail ada@example.org\n  %%\n";
		var context = new DiagramParseContext("gitGraph", 0, ResourceLimits.Default, []);
		var commented = new DiagramParseContext("gitGraph", Commented.IndexOf("gitGraph", StringComparison.Ordinal), ResourceLimits.Default, []);

		var without = Allocations.Measure(() => Sink = GitParser.Parse(Source, context));
		var with = Allocations.Measure(() => Sink = GitParser.Parse(Commented, commented));

		commented.Diagnostics.Should().BeEmpty();
		with.Should().Be(without);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static GitDocument Model()
	{
		var a = Copy("A");
		var develop = Copy("develop");
		var main = Copy("main");
		var document = new GitDocument
		{
			Direction = GitDirection.LR,
			DiagramTitle = Copy("Git flow"),
			AccessibilityTitle = Copy("a title"),
			AccessibilityDescription = Copy("one\ntwo"),
		};
		var commit = new GitCommit { Id = a, Message = Copy("start") };
		commit.Tags.Add(Copy("v1"));
		document.Statements.Add(commit);
		document.Statements.Add(new GitBranch(develop) { Order = 2 });
		document.Statements.Add(new GitCommit { Type = GitCommitType.Highlight });
		document.Statements.Add(new GitCheckout(main));
		var merge = new GitMerge(develop) { Id = Copy("M") };
		merge.Tags.Add(Copy("m\n&amp;"));
		document.Statements.Add(merge);
		document.Statements.Add(new GitCheckout(develop));
		var cherryPick = new GitCherryPick { Id = a };
		cherryPick.Tags.Add(Copy("x"));
		document.Statements.Add(cherryPick);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
