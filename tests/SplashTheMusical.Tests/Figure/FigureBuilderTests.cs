using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Figure;

/// <summary>What <see cref="FigureBuilder"/> builds is written and parses back to the same figure, or is refused.</summary>
public class FigureBuilderTests
{
	[VerifyTest]
	public void BuildsTheSmallFigureOfTheCorpus()
	{
		var built = new FigureBuilder("Life cycle of a pull request")
			.Subtitle("A repository with required checks and a merge queue.")
			.Role("work", "active", "something runs")
			.Role("decision", "ask", "waits on a person")
			.Mark("runner", "Uses a CI runner")
			.Point("rules are checked")
			.Path("From draft to merged")
			.Block("draft", "Not ready. No reviewer is asked yet.")
			.Hop("marked ready")
			.Block("checks", "The required checks run on the head commit.", "work", "runner")
			.Hop("checks passed")
			.Block("review", "A reviewer approves or asks for changes.", "decision")
			.Hop("approved", "merge rules")
			.Block("queued", "Waits in the merge queue for its turn.")
			.Hop("its turn")
			.Block("merging", "The queue tests it on the tip of main.", "work", "runner")
			.Hop("passed on main's tip")
			.Block("merged", "main holds the change.", "end")
			.Left()
			.Block("changes-requested", "Back with the author, who pushes a fix.")
			.Block("conflicted", "main moved, and the branch no longer merges. The author rebases.")
			.Edge("review", "changes-requested", "changes requested")
			.Edge("(merge rules)", "review", "another approval is needed")
			.Edge("queued", "conflicted", "main moved", "fail")
			.Edges(["changes-requested", "conflicted"], ["checks"], "a new push runs the checks again")
			.Right()
			.Block("failing", "A required check failed. The author reruns the job or pushes a fix.", "decision")
			.Block("closed", "Closed without a merge.", "end")
			.Join("failing", kind: "fail")
			.From("checks", "check failed")
			.From("merging", "failed in the queue")
			.Edge("failing", "checks", "rerun, new push")
			.Edge("any", "closed", "close")
			.Note("A push to the branch in any state starts the checks again and drops the approvals of the older head.")
			.Note("The queue tests each pull request on top of the ones ahead of it.")
			.Note("Who may approve and which checks are required are the branch's rules, which the point reads.")
			.Build();

		var parsed = NotNull(FigureReaderTests.Parse(FigureCorpusTests.Source("pull-request")).Document);
		DocumentDump.FirstDifference(DocumentDump.Lines(parsed), DocumentDump.Lines(built)).Should().BeNull();
		RoundTripPropertyTests.AssertRoundTrips(built);
	}

	[VerifyTest]
	public void EachCallWritesItsLine()
	{
		var built = new FigureBuilder()
			.Source("The terms of sale.")
			.LeftOut("An order in two parcels.")
			.Direction("right")
			.Role("end", words: "ended well")
			.Kind("refund", "other", "money goes back")
			.Path()
			.Block("paid", "The goods are reserved.", "wait")
			.Block("packed + labelled", null)
			.Hop(point: "address check")
			.Block("`npm test`", null, "end")
			.Row("Before an order")
			.Block("Visit", "Looks at the goods.")
			.RowNote("A visitor may leave.")
			.Left("When it goes wrong")
			.Block("support, late", "Someone decides.")
			.BlockRow("a late parcel", "Comes from")
			.BlockRow("One working day.")
			.BlockNote("Most cases end within a day.")
			.Edge("labelled", "support, late", both: true)
			.Edges(["(address check)"], ["support, late", "paid"], "no such door", "fail")
			.Join("support, late", "someone has to look")
			.From("packed + labelled")
			.Leaving("`npm test`", "not found")
			.Edge("support, late", "paid", kind: "refund")
			.Note("Each point reads a rule.", "The checks")
			.Build();

		RoundTripPropertyTests.AssertRoundTrips(built);
		Mermaid.Default.Write(built).Should().Be("""
			figure
			direction: right

			role end: ended well
			kind refund = other: money goes back

			row: Before an order
			  Visit: Looks at the goods.
			  note: A visitor may leave.

			path:
			  paid [wait]: The goods are reserved.
			  packed + labelled
			  > (address check)
			  `npm test` [end]

			left: When it goes wrong
			  "support, late": Someone decides.
			    Comes from: a late parcel
			    One working day.
			    note: Most cases end within a day.
			  labelled <-> "support, late"
			  fail (address check) -> "support, late", paid: no such door
			  join -> "support, late": someone has to look
			    packed + labelled
			    -> npm test: not found
			  refund "support, late" -> paid

			notes:
			  The checks: Each point reads a rule.

			source: The terms of sale.
			leftout: An order in two parcels.

			""");
	}

	/// <summary>A caller's text may hold anything, and no text is written so that it reads back as something else.</summary>
	[VerifyTest]
	public void ATextReadsBackAsItselfOrIsRefused()
	{
		string[] texts =
		[
			"", " ", " a", "a ", "a\u00a0", "a\nb", "a\rb", "\t", "a: b", "a:", ": a", ":a", ": a: b", "note", "note: a", "note:", "> a", "a > b", "a >", "a > (b)", "(a)", "(a) b",
			"a (b)", "->", "a -> b", "a->b", "<->", "a, b", "a + b", "+ a", "a +", "[a]", "a [b]", "\"", "\"a\"", "a\"b", "`a`", "`a, b`", "`a", "a `b`", "` a`", "``", "%% a", "a %% b", "%%{a}%%", "a %%{b",
			"any", "any time", "join", "join a", "at", "break", "fail", "fail a", "a = b", "=", "= plain", "path:", "left", "figure", "---", "日本語", "end", "8:30",
		];
		(string Place, Func<FigureBuilder, string, FigureBuilder> Add)[] places =
		[
			("subtitle", (b, t) => b.Subtitle(t)),
			("source", (b, t) => b.Source(t)),
			("leftout", (b, t) => b.LeftOut(t)),
			("point words", (b, t) => b.Point(t)),
			("role", (b, t) => b.Role(t, "plain").Left().Block("x", "X.", t)),
			("role words", (b, t) => b.Role("end", words: t)),
			("mark", (b, t) => b.Mark(t, "M").Left().Block("x", "X.", t)),
			("kind", (b, t) => b.Kind(t, "plain").Left().Edge("one", "two", "x", t)),
			("row heading", (b, t) => b.Row(t).Block("x", "X.")),
			("row note", (b, t) => b.Row().Block("x", "X.").RowNote(t)),
			("path heading", (b, t) => b.Path(t)),
			("left heading", (b, t) => b.Left(t).Block("x", "X.")),
			("right heading", (b, t) => b.Right(t).Edge("one", "two")),
			("sentence", (b, t) => b.Left().Block("x", t)),
			("path block", (b, t) => b.Block(t, "X.")),
			("side block", (b, t) => b.Left().Block(t, "X.").Edge("one", "two")),
			("row of a path block", (b, t) => b.BlockRow(t)),
			("heading in a path block", (b, t) => b.BlockRow("x", t)),
			("row of a side block", (b, t) => b.Left().Block("x", "X.").BlockRow(t)),
			("heading in a side block", (b, t) => b.Left().Block("x", "X.").BlockRow("x", t)),
			("row with a heading", (b, t) => b.BlockRow(t, "Takes")),
			("block note", (b, t) => b.BlockNote(t)),
			("event", (b, t) => b.Hop(t).Block("x", "X.")),
			("event before a point", (b, t) => b.Hop(t, "p").Block("x", "X.")),
			("point", (b, t) => b.Hop("e", t).Block("x", "X.")),
			("point alone", (b, t) => b.Hop(null, t).Block("x", "X.")),
			("edge text", (b, t) => b.Left().Edge("one", "two", t)),
			("join text", (b, t) => b.Left().Join("one", t).From("two", t).Leaving("two", t)),
			("note", (b, t) => b.Note(t)),
			("note heading", (b, t) => b.Note("x", t)),
			("title", (_, t) => new FigureBuilder(t).Path().Block("one", "One.")),
		];
		var problems = new List<string>();
		var (kept, refused) = (0, 0);
		foreach (var (place, add) in places)
		{
			foreach (var text in texts)
			{
				string written;
				MermaidDocument built;
				try
				{
					built = add(new FigureBuilder("T").Path().Block("one", "One.").Block("two", "Two."), text).Build();
					written = Mermaid.Default.Write(built);
				}
				catch (ArgumentException)
				{
					refused++;
					continue;
				}

				kept++;
				var (parsed, diagnostics) = FigureReaderTests.Parse(written);
				var difference = parsed is null ? string.Join("; ", diagnostics) : DocumentDump.FirstDifference(DocumentDump.Lines(built), DocumentDump.Lines(parsed));
				if (difference is not null)
				{
					problems.Add($"{place} '{text}': {difference}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		kept.Should().BeGreaterThan(refused);
		refused.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void NamesInQuotesAreNamedByEdges()
	{
		foreach (var name in new[] { "a, b", "join", "fail safe", "a -> b", "g: h", "`x, y`", "left + right", "> p", "%% q", "any time" })
		{
			var built = new FigureBuilder().Path().Block("one", "One.").Left().Block(name, "X.")
				.Edge(name, "one").Edges(["one", name], [name]).Join(name).From(name).Leaving(name).Build();

			RoundTripPropertyTests.AssertRoundTrips(built);
		}
	}

	[VerifyTest]
	public void ACallWithNothingToBelongToIsRefused()
	{
		FigureBuilder Path() => new FigureBuilder().Path().Block("a", "A.");

		Throws<InvalidOperationException>(() => new FigureBuilder().Block("a", "A."));
		Throws<InvalidOperationException>(() => new FigureBuilder().RowNote("n"));
		Throws<InvalidOperationException>(() => new FigureBuilder().Path().Hop("e"));
		Throws<InvalidOperationException>(() => new FigureBuilder().Path().BlockRow("r"));
		Throws<InvalidOperationException>(() => Path().Hop("e").Hop("f"));
		Throws<InvalidOperationException>(() => Path().Hop("e").BlockNote("n"));
		Throws<InvalidOperationException>(() => Path().Left().Hop("e"));
		Throws<InvalidOperationException>(() => Path().Edge("a", "a"));
		Throws<InvalidOperationException>(() => Path().Left().Path().Edge("a", "a"));
		Throws<InvalidOperationException>(() => Path().Left().Edge("a", "a").From("a"));
		Throws<InvalidOperationException>(() => Path().Left().Join("a").From("a").Edge("a", "a").Leaving("a"));
		Throws<InvalidOperationException>(() => new FigureBuilder().Build());
		Throws<InvalidOperationException>(() => new FigureBuilder().Path().Build());
		Throws<InvalidOperationException>(() => Path().Hop("e").Build());
		Throws<InvalidOperationException>(() => Path().Right().Join("a").Leaving("a").Build());
	}

	[VerifyTest]
	public void AWordTheFigureDoesNotHaveIsRefused()
	{
		FigureBuilder Path() => new FigureBuilder().Role("work", "active").Role("idle", "muted").Mark("stock", "In stock").Path();

		Throws<ArgumentException>(() => new FigureBuilder().Direction("up"));
		Throws<ArgumentException>(() => new FigureBuilder().Role("work"));
		Throws<ArgumentException>(() => new FigureBuilder().Role("work", "green"));
		Throws<ArgumentException>(() => new FigureBuilder().Kind("refund"));
		Throws<ArgumentException>(() => new FigureBuilder().Mark("end", "Is over"));
		Throws<ArgumentException>(() => Path().Block("a", "A.", "unknown"));
		Throws<ArgumentException>(() => Path().Block("a", "A.", "work", "idle"));
		Throws<ArgumentException>(() => Path().Block("a", "A.", "end", "wait"));
		Throws<ArgumentException>(() => Path().Block("a", "A.", "stock", "stock"));
		Throws<ArgumentException>(() => Path().Left().Edges([], ["a"]));
		Throws<ArgumentException>(() => Mermaid.Default.Write(Path().Block("a", "A.").Left().Edge("a", "a", kind: "refund").Build()));
	}
}
