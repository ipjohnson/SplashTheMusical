using CsCheck;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The annotations of <c>docs/enhanced-diagrams.md</c> on a git graph: where each goes, its warnings and the write.</summary>
public class GitAnnotationTests
{
	private const string Words = "Its words are @about, @date, @title, @subtitle, @source, @leftout, @look and @note.";

	private const string NoDate = "'@date' takes a date as YYYY-MM-DD, with a time as HH:mm after it or without, and ";

	/// <summary>A source in the writer's own form, with each word at each of its places and above each kind of statement.</summary>
	private const string Release = """
		%% @subtitle The fault was fixed from the released version.
		%% @about What customers run: "stable" #1
		gitGraph TB:
		    title A release with a hotfix
		    %% @date 2027-02-01
		    %% @note First: at 10:30; good #1
		    commit id: "Release 1" tag: "v1.0"
		    %% @about New search: "four weeks" of work #35; & 100%%
		    %% @note Ask @ada first
		    branch search order: 2
		    %% @date 2027-02-03 @date 2027-02-04 09:05
		    commit id: "Search index"
		    %% @note Back to "main"
		    checkout main
		    %% @about One fault that kept people out
		    branch fix-login
		    %% @date 2027-02-09 23:59
		    %% @note Reported by nine customers.
		    %% @note It's fixed
		    commit id: "Accept long names" type: HIGHLIGHT
		    checkout main
		    %% @date 2027-02-10
		    %% @note commit id: "x"
		    merge fix-login tag: "v1.0.1"
		    checkout search
		    %% @date 2028-02-29 00:00
		    %% @note Taken over
		    cherry-pick id: "Accept long names"

		""";

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void EachAnnotationIsKeptAboveItsStatementThroughAWrite(string newLine)
	{
		var (document, warnings) = Parse(Release.ReplaceLineEndings(newLine));

		warnings.Should().Equal(["11:8: warning: '@date' is given again on line 11, and the last one counts."]);
		Text(document.DiagramAnnotations).Should().Be("subtitle=The fault was fixed from the released version. 1:4|about=What customers run: \"stable\" #1 2:4");
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(
			["date=2027-02-01 5:8|note=First: at 10:30; good #1 6:8",
			"about=New search: \"four weeks\" of work #35; & 100%% 8:8|note=Ask @ada first 9:8",
			"date=2027-02-03 11:8|date=2027-02-04 09:05 11:25",
			"note=Back to \"main\" 13:8",
			"about=One fault that kept people out 15:8",
			"date=2027-02-09 23:59 17:8|note=Reported by nine customers. 18:8|note=It's fixed 19:8",
			"",
			"date=2027-02-10 22:8|note=commit id: \"x\" 23:8",
			"",
			"date=2028-02-29 00:00 26:8|note=Taken over 27:8"]);
		Mermaid.Default.Write(document).Should().Be(Release.ReplaceLineEndings("\n"));
	}

	[VerifyTest]
	public void TheWholeGraphsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @date in the front matter"
			---
			%% @source The log
			gitGraph
			%% @about What customers run
			title Releases
			%% @note Above the accessibility title
			accTitle: Releases
			%% @note Above the description
			accDescr {
			  two

			  lines
			}
			%% @leftout The renewal
			%%{init: {"theme": "dark"}}%%
			%% @date 2027-02-01
			commit
			%% @subtitle Below the commits
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"source=The log 4:4|about=What customers run 6:4|note=Above the accessibility title 8:4|note=Above the description 10:4|leftout=The renewal 16:4|subtitle=Below the commits 20:4");
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(["date=2027-02-01 18:4"]);
		var written = Mermaid.Default.Write(document);
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	/// <summary>The lexer has rules of its own for <c>%%</c>, for the header and for a string on more than one line.</summary>
	[VerifyTest]
	[Row("gitGraph\n%% @note x\n\n%% plain\ncommit", "note=x 2:4")]
	[Row("gitGraph\n%% @note x\n%%\ncommit", "note=x 2:4")]
	[Row("gitGraph\n%%\n  %%@note x  \ncommit", "note=x 3:5")]
	[Row("gitGraph %% @note no\n%% @note x\ncommit", "note=x 2:4")]
	[Row("gitGraph:\n%% @note x\ncommit", "note=x 2:4")]
	[Row("gitGraph LR:\n%% @note x\ncommit", "note=x 2:4")]
	[Row("\n\ngitGraph commit\n%% @note x\ncommit", "/note=x 4:4")]
	[Row("gitGraph\ncommit %% @note no\n%% @note x\ncommit", "/note=x 3:4")]
	[Row("gitGraph\ncommit %% \"\n%% @note x \"\ncommit", "/note=x \" 3:4")]
	[Row("gitGraph\ncommit id: \"a\n\nb\"\n%% @note x\ncommit", "/note=x 5:4")]
	[Row("gitGraph\ncommit id: \"a\n%% @note x\nb\"\ncommit", "/note=x 3:4")]
	[Row("gitGraph\ncommit\n%%{init: {}}%% %% @note x\ncommit", "/note=x 3:19")]
	[Row("gitGraph\ncommit\n%%{init: {\n}}%%\n%% @note x\ncommit", "/note=x 5:4")]
	[Row("gitGraph\ncommit\n%% @note x\nswitch main", "/note=x 3:4")]
	public void AnAnnotationStandsAboveTheNextStatement(string source, string expected)
	{
		var (document, warnings) = Parse(source + "\n");

		warnings.Should().BeEmpty();
		string.Join('/', document.Statements.Select(s => Text(s.Annotations))).Should().Be(expected);
	}

	[VerifyTest]
	[Row("%% @dtae 2027-02-01", "4:4: warning: A git graph has no word '@dtae'. Did you mean '@date'? " + Words)]
	[Row("%% @owner Ada", "4:4: warning: A git graph has no word '@owner'. " + Words)]
	[Row("%% @note", "4:4: warning: '@note' takes a text, and none is given.")]
	[Row("%% @date", "4:4: warning: " + NoDate + "none is given.")]
	[Row("%% @date Monday: #1", "4:10: warning: " + NoDate + "'Monday: #1' is none.")]
	[Row("%% @date \"2027-02-01\"", "4:10: warning: " + NoDate + "'\"2027-02-01\"' is none.")]
	[Row("%% @date 2027-02-29", "4:10: warning: " + NoDate + "'2027-02-29' is none.")]
	[Row("%% @date 2027-02-01 24:00", "4:10: warning: " + NoDate + "'2027-02-01 24:00' is none.")]
	[Row("%% @about Work", "4:4: warning: '@about' stands above the keyword line, a setting of the diagram or a branch, not above a merge.")]
	public void AProblemIsAWarningAndTheGraphDrawsTheSame(string comment, string warning)
	{
		const string Before = "gitGraph\ncommit id: \"A\"\nbranch b\n";
		const string After = "commit id: \"B\"\ncheckout main\nmerge b id: \"C\"\n";
		var at = comment.Contains("@about", StringComparison.Ordinal) ? After.IndexOf("merge", StringComparison.Ordinal) : 0;
		var source = Before + After.Insert(at, comment + "\n");

		var (document, warnings) = Parse(source);

		warnings.Should().Equal([at == 0 ? warning : "6" + warning[1..]]);
		document.Statements[at == 0 ? 2 : 4].Annotations.Should().HaveCount(1);
		document.Statements[at == 0 ? 2 : 4].Annotations[0].Ignored.Should().BeTrue();
		Mermaid.Default.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(Before + After));
		var written = Mermaid.Default.Write(document);
		written.Should().Contain(comment + "\n");
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("%% @date 2027-02-01\ngitGraph\ncommit\n", "1:4: warning: '@date' stands above a commit, a merge or a cherry-pick, not above the keyword line.")]
	[Row("gitGraph\n%% @date 2027-02-01\ntitle T\ncommit\n", "2:4: warning: '@date' stands above a commit, a merge or a cherry-pick, not above a setting of the diagram.")]
	[Row("gitGraph\n%% @date 2027-02-01\nbranch b\n", "2:4: warning: '@date' stands above a commit, a merge or a cherry-pick, not above a branch.")]
	[Row("gitGraph\n%% @date 2027-02-01\ncheckout main\n", "2:4: warning: '@date' stands above a commit, a merge or a cherry-pick, not above a checkout.")]
	[Row("gitGraph\n%% @about Work\ncommit\n", "2:4: warning: '@about' stands above the keyword line, a setting of the diagram or a branch, not above a commit.")]
	[Row("gitGraph\n%% @about Work\nswitch main\n", "2:4: warning: '@about' stands above the keyword line, a setting of the diagram or a branch, not above a checkout.")]
	[Row("gitGraph\ncommit id: \"A\"\nbranch b\n%% @about Work\ncherry-pick id: \"A\"\n", "4:4: warning: '@about' stands above the keyword line, a setting of the diagram or a branch, not above a cherry-pick.")]
	[Row("%% @about One\n%% @about Two\ngitGraph\ncommit\n", "1:4: warning: '@about' is given again on line 2, and the last one counts.")]
	[Row("%% @about One\ngitGraph\n%% @about Two\ntitle T\ncommit\n", "1:4: warning: '@about' is given again on line 3, and the last one counts.")]
	[Row("gitGraph\n%% @about One\n%% @about Two\nbranch b\n", "2:4: warning: '@about' is given again on line 3, and the last one counts.")]
	public void AMisplacedOrRepeatedAnnotationIsAWarningAndAWriteKeepsIt(string source, string warning)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		var written = Mermaid.Default.Write(document);
		foreach (var line in source.Split('\n').Where(l => l.StartsWith("%%", StringComparison.Ordinal)))
		{
			written.Should().Contain(line + "\n");
		}

		var again = Parse(written);
		Ignored(again.Document).Should().Equal(Ignored(document));
		Mermaid.Default.Write(again.Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("gitGraph\ncommit\n%% @date 2027-02-01\n", "3:4: warning: '@date' has no statement under it.")]
	[Row("gitGraph\ncommit\n%% @about Work: #1", "3:4: warning: '@about' has no statement under it.")]
	[Row("gitGraph\ncommit\n%% @note \"Late\"\n\n%% plain\n%%\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("gitGraph\n%% @note Empty\n", "2:4: warning: '@note' has no statement under it.")]
	[Row("gitGraph\n%% @note a %%{ }\ncommit\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AWriteLeavesOutAnAnnotationWithNoPlace(string source, string warning)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		Mermaid.Default.Write(document).Should().NotContain("%%");
	}

	[VerifyTest]
	[Row("1970-01-01", 0.0)]
	[Row("1970-01-02 01:02", 90_120_000.0)]
	[Row("2027-02-09", 1_802_131_200_000.0)]
	[Row("2028-02-29 23:59", 1_835_481_540_000.0)]
	[Row("2027-12-31", 1_830_211_200_000.0)]
	public void ReadsADate(string value, double milliseconds) => GitAnnotations.Date(value).Should().Be(milliseconds);

	[VerifyTest]
	[Row("")]
	[Row("2027")]
	[Row("2027-2-9")]
	[Row("27-02-2009")]
	[Row("2027/02/09")]
	[Row("2027-00-09")]
	[Row("2027-13-09")]
	[Row("2027-02-00")]
	[Row("2027-02-29")]
	[Row("2100-02-29")]
	[Row("2027-04-31")]
	[Row("2027-12-32")]
	[Row("2027-02-0x")]
	[Row("+027-02-09")]
	[Row("2027-02-09T09:30")]
	[Row("2027-02-09 9:30")]
	[Row("2027-02-09 09.30")]
	[Row("2027-02-09 24:00")]
	[Row("2027-02-09 09:60")]
	[Row("2027-02-09 -1:30")]
	[Row("2027-02-09 09:30:00")]
	[Row("2027-02-29 09:30")]
	public void RefusesWhatIsNoDate(string value) => GitAnnotations.Date(value).Should().BeNull();

	/// <summary>Annotations between any lines of a graph, also inside a description and a string, change none of its statements.</summary>
	[VerifyTest]
	public void TheStatementsAreTheSameWithTheCommentsAsWithout()
	{
		string[] lines =
		[
			"gitGraph BT:", "title A day: #quot;long#quot;", "", "accTitle: T", "accDescr {", "one", "two", "}", "commit id: \"A\" msg: \"a #35; b\" tag: 'v1' tag: \"v2\"",
			"commit \"first", "second\"", "%%", "branch \"two words\" order: 3", "commit id: 'B' type: REVERSE", "", "checkout main", "merge \"two words\" id: \"M\" tag: \"m\" type: HIGHLIGHT",
			"switch \"two words\"", "cherry-pick id: \"M\" parent: \"B\" tag: \"picked\"", "commit",
		];
		string[] comments = ["%% @about Yes: \"two", "  %% @date 2027-02-09 09:30 #1; or #quot;", "%%@note It's: 10:30", "%% @note commit id: \"A\"", "%% @note } %", "%% @date", "%% @title b"];
		var plain = Statements(Parse(string.Join('\n', lines)).Document);
		plain.Should().HaveCount(10);

		Gen.Select(Gen.Int[0, lines.Length], Gen.Int[0, comments.Length - 1]).Array[1, 8].Sample(places =>
		{
			var commented = new List<string>();
			for (var i = 0; i <= lines.Length; i++)
			{
				commented.AddRange(places.Where(p => p.Item1 == i).Select(p => comments[p.Item2]));
				if (i < lines.Length)
				{
					commented.Add(lines[i]);
				}
			}

			var source = string.Join('\n', commented);
			Statements(Parse(source).Document).Should().Equal(plain, source);
		});
	}

	[VerifyTest]
	[Row("Date", "2027-02-01", "a word with a capital")]
	[Row("date", "", "an empty value")]
	[Row("date", "2027-02-01 @note x", "another annotation in a short value")]
	[Row("note", " less", "space before the value")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("title", "Releases", "a word of the whole graph above a commit")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		var document = new GitBuilder().Commit("A").Build();
		document.Statements[0].Annotations = [new(word, value)];

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[VerifyTest]
	[Row("gitGraph\n%% @dtae x\ncommit\ncommit oops\n")]
	[Row("gitGraph\n%% @dtae x\ncommit\ncheckout nowhere\n")]
	public void AGraphThatIsRefusedStillReportsItsError(string source)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	[VerifyTest]
	public void CommentsDirectivesAndLineBreaksInAnyOrderKeepEachAnnotationOnItsLineAndReadBack()
	{
		string[] pieces = ["%%", "%%{", "%%{init: {}}%%", "}%%", "%", ":", " @about b: \"5", " @date 2027-02-09", " @date #1", "@note x", " ", "\n", "\n", "\r\n", "\r", "\ncommit", "\ncommit \"a", "\"", "\nbranch b", "\ncheckout main", "\ntitle T", "accDescr {", "}", "---", "\u2028"];
		var parsed = 0;
		Gen.Int[0, pieces.Length - 1].Select(i => pieces[i]).Array[0, 20].Sample(
			parts =>
			{
				var source = "gitGraph\n%% @date 2027-02-01\ncommit\n" + string.Concat(parts);
				if (!Mermaid.Default.TryParse(source, out var read, out _))
				{
					return;
				}

				_ = Interlocked.Increment(ref parsed);
				var document = (GitDocument)read!;
				var lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
				foreach (var annotation in document.DiagramAnnotations.Concat(document.Statements.SelectMany(s => s.Annotations)))
				{
					lines[annotation.Line - 1][(annotation.Column - 1)..].Should().StartWith("@" + annotation.Word, source);
				}

				string written;
				try
				{
					written = Mermaid.Default.Write(document);
				}
				catch (ArgumentException)
				{
					// A title or a string can hold what the grammar has no way to write, with an annotation or without.
					foreach (var statement in document.Statements)
					{
						statement.Annotations = [];
					}

					document.DiagramAnnotations = [];
					Throws<ArgumentException>(() => Mermaid.Default.Write(document));
					return;
				}

				var again = (GitDocument)Mermaid.Default.Parse(written);
				Values(again).Should().Equal(Values(document), source);
				Ignored(again).Should().Equal(Ignored(document), source);
			},
			iter: 20_000);

		parsed.Should().BeGreaterThan(1_000);
	}

	/// <summary>The annotations of the graph and then of each statement, without their places.</summary>
	private static List<string> Values(GitDocument document) =>
		[.. Lists(document).Select(list => string.Join('|', list.Select(a => $"{a.Word}={a.Value}")))];

	private static List<bool> Ignored(GitDocument document) => [.. Lists(document).SelectMany(list => list).Select(a => a.Ignored)];

	private static IEnumerable<IReadOnlyList<MermaidAnnotation>> Lists(GitDocument document) =>
		new[] { document.DiagramAnnotations }.Concat(document.Statements.Select(s => s.Annotations));

	/// <summary>Every value of the graph, without the annotations.</summary>
	private static List<string> Statements(GitDocument document) =>
	[
		$"{document.Direction}|{document.DiagramTitle}|{document.AccessibilityTitle}|{document.AccessibilityDescription}",
		.. document.Statements.Select(s => s switch
		{
			GitCommit c => $"commit {c.Id}|{c.Message}|{string.Join(',', c.Tags)}|{c.Type}",
			GitBranch b => $"branch {b.Name}|{b.Order}",
			GitMerge m => $"merge {m.Branch}|{m.Id}|{string.Join(',', m.Tags)}|{m.Type}",
			GitCheckout c => $"checkout {c.Branch}",
			GitCherryPick p => $"cherry-pick {p.Id}|{p.Parent}|{string.Join(',', p.Tags)}",
			_ => s.GetType().Name,
		}),
	];

	private static (GitDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((GitDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}
