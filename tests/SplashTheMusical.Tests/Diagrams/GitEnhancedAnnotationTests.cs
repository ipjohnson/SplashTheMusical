using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The sentences, the dates, the notes and the scale of a git graph in the enhanced layout. Each drawing is checked as those
/// of <see cref="GitEnhancedTests"/> are, so <see cref="GitPicture.SourceProblems"/> holds each text to its own commit or
/// branch, and <see cref="GitPicture.Problems"/> keeps the texts off each other, the commits, the lanes and the breaks.
/// </summary>
public class GitEnhancedAnnotationTests
{
	private const string Release = """
		%% @about What customers run
		gitGraph
		    %% @date 2027-02-01
		    commit id: "Release 1" tag: "v1.0"
		    %% @about New search, four weeks of work
		    branch search
		    %% @date 2027-02-03
		    commit id: "Search index"
		    checkout main
		    %% @about One fault that kept people out
		    %% @note Found: By the help desk.
		    branch fix-login
		    %% @date 2027-02-09 14:30
		    %% @note Reported by nine customers in one morning.
		    commit id: "Accept long names"
		    checkout main
		    %% @date 2027-02-10
		    merge fix-login id: "Fix is in" tag: "v1.0.1"
		    checkout search
		    %% @date 2027-02-20
		    commit id: "Search page"
		    checkout main
		    %% @date 2027-03-01
		    merge search id: "Search is in" tag: "v1.1"
		""";

	private const string LongText = "The form accepts names of every length and says what is wrong with an address before it is sent to the other service, in the words of the person who reads it and not in those of the service, so that nobody has to guess";

	private static GitPicture Draw(string source, bool hasNames = true, bool hasLabels = true) => GitEnhancedTests.Draw(source, hasNames: hasNames, hasLabels: hasLabels);

	/// <summary>A graph of commits without an id on one lane, so only the signs need room.</summary>
	private static string Dated(string direction, params string[] dates) =>
		$"gitGraph {direction}:\n" + string.Concat(dates.Select((d, i) => $"  %% @date {d}\n  commit id: \"{i}\"\n"));

	private static List<double> Gaps(GitPicture picture, string direction) =>
		[.. picture.Commits.Zip(picture.Commits.Skip(1), (a, b) => direction == "LR" ? b.X - a.X : Math.Abs(b.Y - a.Y))];

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("BT")]
	public void EachTextStandsAtItsCommitOrBranch(string direction)
	{
		var picture = Draw(Release.Replace("gitGraph", $"gitGraph {direction}:", StringComparison.Ordinal));

		picture.Abouts.Select(a => a.Words).Should().Equal(["What customers run", "New search, four weeks of work", "One fault that kept people out"]);
		picture.Dates.Select(d => d.Words).Should().Equal(["Feb 1, 2027", "Feb 3", "Feb 9, 14:30", "Feb 10", "Feb 20", "Mar 1"]);
		VerifyEquivalent(picture.Notes.Select(n => n.Words).ToHashSet(), new HashSet<string> { "Found: By the help desk.", "Reported by nine customers in one morning." });
		picture.Marks.Should().BeEmpty();
		picture.Breaks.Should().BeEmpty();
	}

	[VerifyTest]
	public void AMergedBranchLivesUntilItsMerge()
	{
		var picture = Draw(Release);

		// The lane of search goes on for most of the nine days from its last commit to the merge.
		var rise = picture.LineOf("Search page", "Search is in").Parts.Single(p => p.Bottom - p.Top > 20);
		(rise.Left - picture["Search page"].X).Should().BeGreaterThan((picture["Search is in"].X - picture["Search page"].X) / 2);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("BT")]
	public void EveryDateGivesTheGraphAScale(string direction)
	{
		var gaps = Gaps(Draw(Dated(direction, "2027-01-01", "2027-01-11", "2027-01-31", "2027-02-10", "2027-02-25")), direction);

		var day = gaps[0] / 10;
		gaps.Zip([10, 20, 10, 15], (length, days) => Math.Abs(length - (days * day))).Max().Should().BeLessThan(0.1);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	public void OneCommitWithoutADateLeavesTheCommitsInOrder(string direction)
	{
		var dated = Dated(direction, "2027-03-01", "2027-02-01", "2027-02-02", "2029-02-02");
		var picture = Draw(dated + "  commit id: \"last\"\n");

		picture.Dates.Select(d => d.Words).Should().Equal(["Mar 1, 2027", "Feb 1", "Feb 2", "Feb 2, 2029"]);
		picture.Breaks.Should().BeEmpty();
		Gaps(picture, direction).Max().Should().BeLessThan(90);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("BT")]
	public void ALongGapIsABreakThatNamesItsTime(string direction)
	{
		var picture = Draw(Dated(direction, "2026-11-28", "2026-11-30", "2026-12-02", "2027-09-15", "2027-09-16", "2027-09-18"));

		picture.BreakTexts.Select(t => t.Words).Should().Equal(["287 days"]);
		var gap = picture.Breaks.Single().Box;
		double Along(double x, double y) => direction == "LR" ? x : direction == "TB" ? y : -y;
		Along(gap.Left, gap.Top).Should().BeInRange(Along(picture["2"].X, picture["2"].Y), Along(picture["3"].X, picture["3"].Y));
		picture.Lines.Count(l => l.Parts.Exists(p => p.Meets(gap))).Should().Be(1);
	}

	[VerifyTest]
	public void ABreakOfLessThanADayIsInHoursOrMinutes()
	{
		Draw(Dated("LR", "2027-01-01 08:00", "2027-01-01 08:10", "2027-01-01 08:20", "2027-01-01 08:30", "2027-01-01 17:10")).BreakTexts.Single().Words.Should().Be("9 hours");
		GitMoment.Between(0, 60_000).Should().Be("1 minute");
		GitMoment.Between(0, 40 * 60_000).Should().Be("40 minutes");

		// From 14:30 on one day to the start of the thirteenth after it are 13 days of the calendar.
		GitMoment.Between(GitAnnotations.Date("2027-02-09 14:30")!.Value, GitAnnotations.Date("2027-02-22")!.Value).Should().Be("13 days");
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	public void CommitsOfOneDayStandSideBySideInOrder(string direction)
	{
		// The ones without a time stand where the source has them, and the one at 10:00 before the one at 14:30.
		var picture = Draw($"gitGraph {direction}:\n  %% @date 2027-01-01\n  commit id: \"a\"\n  branch b\n  %% @date 2027-01-05 14:30\n  commit id: \"b\"\n  %% @date 2027-01-05\n  commit id: \"c\"\n  checkout main\n  %% @date 2027-01-05 10:00\n  commit id: \"d\"\n  %% @date 2027-01-05\n  commit id: \"e\"\n  %% @date 2027-01-09\n  commit id: \"f\"\n");

		picture.Commits.OrderBy(c => direction == "LR" ? c.X : c.Y).Select(c => c.Id).Should().Equal(["a", "d", "b", "c", "e", "f"]);
		Draw(Dated(direction, "2027-01-05", "2027-01-05", "2027-01-05")).Breaks.Should().BeEmpty();
	}

	[VerifyTest]
	public void AnEarlierDateStandsInItsPlaceUnlessItsCommitFollowsALaterOne()
	{
		// The source gives all of search before the commits on main.
		var picture = Draw("gitGraph\n  %% @date 2027-01-01\n  commit id: \"a\"\n  branch search\n  %% @date 2027-01-03\n  commit id: \"s1\"\n  %% @date 2027-01-20\n  commit id: \"s2\"\n  checkout main\n  %% @date 2027-01-10\n  commit id: \"m\"\n  %% @date 2027-01-22\n  merge search id: \"in\"\n");
		picture.Commits.OrderBy(c => c.X).Select(c => c.Id).Should().Equal(["a", "s1", "m", "s2", "in"]);

		// On one branch a commit never stands before its parent. It keeps its own date.
		var late = Draw(Dated("LR", "2027-01-01", "2027-01-20", "2027-01-10", "2027-02-08"));
		late.Commits.OrderBy(c => c.X).Select(c => c.Id).Should().Equal(["0", "1", "2", "3"]);
		late.Dates.Select(d => d.Words).Should().Equal(["Jan 1, 2027", "Jan 20", "Jan 10", "Feb 8"]);
		var gaps = Gaps(late, "LR");
		gaps[1].Should().BeLessThan(gaps[0]);
		Math.Abs(gaps[2] - gaps[0]).Should().BeLessThan(0.1);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	public void ParallelCommitsShareAPlaceOnlyAtOneDate(string direction)
	{
		var picture = Draw(GitEnhancedTests.With("parallelCommits: true", $"gitGraph {direction}:\n  %% @date 2027-01-01\n  commit id: \"1\"\n  branch a\n  %% @date 2027-01-03\n  commit id: \"a1\"\n  %% @date 2027-01-03\n  commit id: \"a2\"\n  checkout main\n  branch b\n  %% @date 2027-01-03\n  commit id: \"b1\"\n  checkout main\n  %% @date 2027-01-04\n  commit id: \"2\"\n"));

		double At(string id) => direction == "LR" ? picture[id].X : picture[id].Y;
		At("b1").Should().Be(At("a1"));
		At("a2").Should().BeGreaterThan(At("a1"));
		At("2").Should().BeGreaterThan(At("a2"));
	}

	[VerifyTest]
	public void ARowGoesOnWithTheTimeThatTheRowBeforeItBegan()
	{
		var dates = Enumerable.Range(0, 40).Select(i => new DateTime(2027, 1, 1).AddDays(4 * i).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).ToArray();
		var picture = Draw(Dated("LR", dates));

		picture.Onward.Should().BeGreaterThan(0);
		picture.Width.Should().BeLessThan(1021);
		var rows = picture.Commits.GroupBy(c => c.Y).Select(r => r.ToList()).ToList();
		var step = Gaps(picture, "LR").Where(g => g > 0).Min();
		var left = picture.NameOf("main").Box.Left;
		for (var i = 1; i < rows.Count; i++)
		{
			var end = picture.Lines.SelectMany(l => l.Parts).Where(p => p.Top < rows[i - 1][0].Y && p.Bottom > rows[i - 1][0].Y).Max(p => p.Right);
			(end - rows[i - 1][^1].X + rows[i][0].X - left).Should().BeGreaterThan(step - 0.1);
		}
	}

	[VerifyTest]
	public void AGraphInRowsHasEachSentenceOnce()
	{
		var source = new StringBuilder();
		foreach (var line in GitEnhancedTests.Sixty("LR").Split('\n'))
		{
			source.Append(line.Contains("branch", StringComparison.Ordinal) ? "  %% @about The part of the work that one person can do\n" : "").Append(line).Append('\n');
		}

		var picture = Draw(source.ToString());

		picture.Names.Count.Should().BeGreaterThan(picture.Abouts.Count);
		picture.Abouts.Should().HaveCount(6);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("BT")]
	public void ALongNoteIsANumberAndALongSentenceStays(string direction)
	{
		var picture = Draw($"%% @about {LongText}\ngitGraph {direction}:\n  %% @note First: {LongText}\n  commit id: \"a\"\n  %% @about {LongText}\n  %% @note {LongText}\n  branch b\n  %% @note One\n  %% @note Two\n  %% @note {LongText}\n  commit id: \"{LongText}\"\n");

		picture.Abouts.Should().HaveCount(2);

		// The numbers follow the graph: the first commit, the branch that starts at it, and the second commit with its label.
		var marks = picture.Marks.OrderBy(m => m.Words).ToList();
		marks.Select(m => m.Words).Should().Equal(["1", "2", "3", "4"]);
		picture.NameOf("b").Box.Right.Should().BeLessThan(marks[1].Box.Left);
		marks[2].Box.Bottom.Should().Be(marks[3].Box.Bottom);
		picture.Notes.Select(n => n.Words).Should().Equal(["One", "Two"]);
		picture.Words("stm-frame-note-heading").Should().Equal(["First"]);
	}

	[VerifyTest]
	public void ManyNotesTakeTheRoomAndThenNumbers()
	{
		var notes = string.Concat(Enumerable.Range(1, 9).Select(i => $"  %% @note Number {i}\n"));

		var picture = Draw($"gitGraph\n{notes}  commit\n{notes}  branch b\n");

		picture.Notes.Should().HaveCount(12);
		picture.Marks.Should().HaveCount(6);
	}

	[VerifyTest]
	public void ANoteAboveACheckoutIsAboutItsBranch()
	{
		var picture = Draw("gitGraph\n  commit id: \"a\"\n  branch b\n  commit id: \"b\"\n  %% @note Frozen in May\n  checkout main\n  commit id: \"c\"\n");

		picture.Notes.Single().Box.Left.Should().Be(picture.NameOf("main").Box.Left);
	}

	[VerifyTest]
	public void HiddenNamesAndLabelsLeaveTheCommentsInPlace()
	{
		var names = Draw(GitEnhancedTests.With("showBranches: false", Release["%% @about What customers run\n".Length..]), hasNames: false);
		names.Names.Should().BeEmpty();
		names.Abouts.Should().HaveCount(2);

		// A branch without a commit has a lane only for its words.
		const string Empty = "gitGraph\n  commit\n  {0}branch empty\n";
		Draw(GitEnhancedTests.With("showBranches: false", Empty.Replace("{0}", "", StringComparison.Ordinal)), hasNames: false).Lines.Should().BeEmpty();
		Draw(GitEnhancedTests.With("showBranches: false", Empty.Replace("{0}", "%% @about Not begun\n  ", StringComparison.Ordinal)), hasNames: false).Abouts.Should().HaveCount(1);

		var labels = Draw(GitEnhancedTests.With("showCommitLabel: false", Release["%% @about What customers run\n".Length..]), hasLabels: false);
		labels.Labels.Should().BeEmpty();
		labels.Dates.Should().HaveCount(6);
	}

	[VerifyTest]
	public void TheNoteOfAReplacedCommitStandsUnderTheGraph()
	{
		var picture = Draw("gitGraph\n  %% @note The first try\n  %% @date 2027-01-01\n  commit id: \"a\"\n  commit id: \"b\"\n  commit id: \"a\"\n");

		picture.Words("stm-frame-note").Should().Equal(["The first try"]);
		picture.Dates.Should().BeEmpty();
	}

	[VerifyTest]
	public void AnAnnotationThatTheParseRefusesIsNotDrawn()
	{
		const string Plain = "gitGraph\n  commit id: \"a\"\n  commit id: \"b\"\n";
		var host = GitEnhancedTests.HostOf(EnhancedGitLook.Instance);
		foreach (var comment in new[] { "%% @date 2027-02-30", "%% @date", "%% @about Of a commit", "%% @note", "%% @owner Ada" })
		{
			host.RenderSvg(Plain.Replace("  commit id: \"b\"", $"  {comment}\n  commit id: \"b\"", StringComparison.Ordinal)).Should().Be(host.RenderSvg(Plain));
		}

		Draw("gitGraph\n  %% @date 2027-01-01\n  %% @date 2027-01-02\n  commit\n").Dates.Single().Words.Should().Be("Jan 2, 2027");

		// A document that a host builds has no parse to refuse one.
		var built = new GitDocument
		{
			DiagramAnnotations = [new("about", " ")],
			Statements = [new GitCommit { Annotations = [new("date", "soon"), new("note", " "), new("note", "<br>"), new("note", "Ask")] }, new GitBranch("b") { Annotations = [new("about", "<br>")] }],
		};
		var picture = new GitPicture(host.RenderSvg(built));
		picture.Problems().Should().BeEmpty();
		picture.Dates.Should().BeEmpty();
		picture.Abouts.Should().BeEmpty();
		picture.Notes.Single().Words.Should().Be("Ask");
	}

	[VerifyTest]
	public void TheLookMermaidDrawsNoneOfThem()
	{
		var plain = string.Join('\n', Release.Split('\n').Where(l => !l.TrimStart().StartsWith("%%", StringComparison.Ordinal)));

		Mermaid.Default.RenderSvg(Release, new RenderOptions { Look = "mermaid" }).Should().Be(Mermaid.Default.RenderSvg(plain, new RenderOptions { Look = "mermaid" }));
	}

	[VerifyTest]
	public void ANarrowPageHoldsLongTexts()
	{
		foreach (var width in new[] { 1, 200 })
		{
			Draw(GitEnhancedTests.With($"useWidth: {width}", Release.Replace("four weeks of work", LongText, StringComparison.Ordinal)["%% @about What customers run\n".Length..])).Dates.Should().HaveCount(6);
		}
	}

	[VerifyTest]
	public void EveryLookDrawsThemInItsColours()
	{
		var source = Release.Replace("2027-03-01", "2027-12-01", StringComparison.Ordinal);
		foreach (var look in StmLook.All)
		{
			GitEnhancedTests.Draw(source, GitEnhancedTests.HostOf(new EnhancedGitLook("enhanced-" + look.Name, look)), look.Background).Breaks.Should().HaveCount(1);
		}

		foreach (var (theme, background) in new[] { ("dark", "#333333"), ("forest", "#ffffff"), ("neutral", "#ffffff"), ("base", "#ffffff") })
		{
			GitEnhancedTests.Draw($"---\nconfig:\n  theme: {theme}\n---\n{source}", background: background);
		}
	}

	[VerifyTest]
	public void NoGraphHasACommentThatTouchesSomething()
	{
		var text = Gen.Frequency(
			(6, GitEnhancedTests.OneOf("No", "The fix for the form", "Found: By the help desk in May", "W", "八月の図書館は静かです", "One fault<br>that kept people out of the shop", "settlement_of_orders_of_the_whole_year")),
			(1, Gen.Const(LongText)));
		var word = GitEnhancedTests.OneOf("", "Go", "Search index", "Accept long names in the form of the shop");
		var comment = Gen.Select(Gen.Int[0, 9], text, Gen.Frequency((6, Gen.Int[0, 3]), (1, Gen.Int[-9, 90])), Gen.Int[0, 1439]);
		var config = Gen.Select(GitEnhancedTests.OneOf("LR", "TB", "BT"), Gen.Bool, Gen.Int[0, 3]);
		var options = Gen.Select(GitEnhancedTests.OneOf("", "", "showBranches: false", "showCommitLabel: false", "useWidth: 500"), Gen.Bool, text);
		Gen.Select(config, options, Gen.Select(Gen.Select(Gen.Int[0, 99], word, Gen.Int[0, 20]), comment).Array[0, 40]).Sample(
			(config, options, steps) =>
			{
				var (option, isDated, about) = options;
				var source = GitEnhancedTests.Random(config, [.. steps.Select(s => s.Item1)]);
				var (day, next) = (new DateTime(2027, 1, 20), 0);
				var commented = new StringBuilder();
				foreach (var line in source.Split('\n'))
				{
					var statement = line.Trim();
					var isCommit = statement.StartsWith("commit", StringComparison.Ordinal) || statement.StartsWith("merge", StringComparison.Ordinal) || statement.StartsWith("cherry-pick", StringComparison.Ordinal);
					var isBranch = statement.StartsWith("branch", StringComparison.Ordinal);
					if (isCommit || isBranch || statement.StartsWith("checkout", StringComparison.Ordinal))
					{
						var (kind, words, days, minute) = steps[next++ % steps.Length].Item2;
						day = day.AddDays(days);
						if (isCommit && (isDated || kind > 4))
						{
							commented.Append(CultureInfo.InvariantCulture, $"  %% @date {day:yyyy-MM-dd}{(kind % 3 == 0 ? $" {minute / 60:00}:{minute % 60:00}" : "")}\n");
						}

						commented.Append(isBranch && kind > 2 ? $"  %% @about {words}\n" : "");
						commented.Append(kind % 4 == 0 ? $"  %% @note {words}\n" : "");
						commented.Append(kind == 8 ? $"  %% @note {about}\n" : "");
					}
					else if (line.StartsWith("gitGraph", StringComparison.Ordinal))
					{
						commented.Append(CultureInfo.InvariantCulture, $"%% @about {about}\n");
					}

					commented.Append(line).Append('\n');
				}

				var all = option.Length == 0 ? commented.ToString() : commented.ToString().Replace("    parallelCommits", $"    {option}\n    parallelCommits", StringComparison.Ordinal);
				Draw(all, hasNames: !option.StartsWith("showBranches", StringComparison.Ordinal), hasLabels: !option.StartsWith("showCommitLabel", StringComparison.Ordinal));
			},
			iter: 300);
	}
}
