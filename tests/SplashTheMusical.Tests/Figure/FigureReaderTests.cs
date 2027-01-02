using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Upstream;

namespace SplashTheMusical.Tests.Figure;

/// <summary>What <see cref="FigureReader"/> keeps of a figure. <see cref="FigureCorpusTests"/> holds the figures of <c>corpus/figure</c>.</summary>
public class FigureReaderTests
{
	private const string Key = """
		figure How a lost key is replaced
		path:
		  reported: The tenant says which key is gone.
		  > the caretaker reads it > (tenant check)
		  ordered: The locksmith cuts a key.
		  handed over [end]: The old key no longer opens the door.
		right:
		  refused [end]: The name is not on the lease.

		""";

	[VerifyTest]
	public void TheLargeFigureKeepsWhatItsSourceSaid()
	{
		var document = NotNull(Parse(FigureCorpusTests.Source("online-order")).Document);

		document.FigureTitle.Should().Be("Life cycle of an online order");
		document.Subtitle.Should().Be("A shop that sends parcels with one carrier and takes goods back for 30 days.");
		document.Sources.Should().HaveCount(1);
		document.LeftOut.Should().HaveCount(1);
		string.Join('|', document.Roles.Select(r => $"{r.Name} {r.Tone}")).Should().Be("work Active|decision Ask|stopped Muted|end ");
		string.Join('|', document.Marks.Select(m => $"{m.Name}: {m.Words}")).Should().Be("stock: Holds the goods in stock");
		document.PointWords!.Words.Should().Be("a rule decides");

		var row = NotNull(document.Row);
		row.Heading.Should().Be("From a visit to an order");
		string.Join('|', row.Blocks.Select(b => b.Display)).Should().Be("Visit|Basket|Checkout|Order");
		row.Notes.Should().HaveCount(1);

		var path = NotNull(document.Path);
		path.Heading.Should().Be("An order, state by state");
		string.Join('|', path.Blocks.Select(b => b.Display)).Should().Be("placed|paid|picking|packed + labelled|handed over|on the road|carried|delivered|kept");
		string.Join('|', path.Hops.Select(h => $"{h.Event} ({h.Point})")).Should().Be(
			"the bank answers (payment check)|a picker is free ()|all goods are found ()|the carrier's daily round ()|first scan ()|at the last depot (address check)|the customer signs ()|30 days pass ()");
		path.Blocks[2].Role.Should().Be("work");
		path.Blocks[2].Marks.Should().Equal(["stock"]);

		var right = NotNull(document.Right);
		var support = right.Blocks.Single(b => b.Display == "support case");
		string.Join('|', support.Rows.Select(r => r.Heading)).Should().Be("Comes from|Leaves to|Takes");
		support.Notes.Should().HaveCount(1);
		var refunded = right.Blocks.Single(b => b.Display == "refunded");
		refunded.End.Should().BeTrue();
		refunded.Role.Should().Be("stopped");
		string.Join('\n', NotNull(document.Left).Edges.Select(Text)).Should().Be("""
			picking -> restock, substitute: goods are missing
			restock, substitute -> picking: the goods are there, or the customer agrees
			carried <-> second try: no one is home
			fail (address check) -> parcel shop: no such door
			second try -> parcel shop: no one again
			parcel shop -> delivered: fetched
			""");
		string.Join('\n', right.Edges.Select(Text)).Should().Be("""
			fail (payment check) -> payment problem: declined
			act payment problem -> (payment check): another card
			fail join -> support case: someone has to look [handed over: not scanned for 2 days] [on the road: not scanned for 5 days] [carried: damaged] [-> lost: not found in 10 days]
			act support case -> picking: send it again
			delivered -> returning: sent back
			lost, returning -> refunded: money back
			act support case -> refunded: money back
			placed, paid, picking, restock, substitute, payment problem -> cancelled: the customer cancels
			""");
		string.Join('|', document.Notes.Select(n => n.Heading ?? "-")).Should().Be("Why the goods are held so early|The two checks|-");
	}

	/// <summary>The figures of the design: an arrangement that is read has no problem, and every other says that it is not built.</summary>
	[VerifyTest]
	public void EachFigureOfTheDesignParsesOrIsNotBuilt()
	{
		var fences = Docs("figure.md").Split("```text\n").Skip(1).Select(part => part[..part.IndexOf("```", StringComparison.Ordinal)]).Where(text => text.StartsWith("figure ", StringComparison.Ordinal)).ToList();
		var built = 0;
		foreach (var source in fences)
		{
			var (document, problems) = Parse(source);
			if (source.Contains("\npath:", StringComparison.Ordinal) || source.Contains("\nquestions:", StringComparison.Ordinal) || source.Contains("\nstages:", StringComparison.Ordinal) || source.Contains("\nlane ", StringComparison.Ordinal) || source.Contains("\nnest ", StringComparison.Ordinal))
			{
				built++;
				problems.Should().BeEmpty($"{string.Join('\n', problems)}");
				document.Should().NotBeNull();
			}
			else
			{
				document.Should().BeNull();
				problems.Should().NotBeEmpty();
				problems.Where(p => !p.Contains(" error NotBuilt: ", StringComparison.Ordinal)).Should().BeEmpty($"{string.Join('\n', problems)}");
			}
		}

		built.Should().Be(6);
		fences.Should().HaveCount(7);
		fences[0].Should().Be(FigureCorpusTests.Source("pull-request"), "corpus/figure/pull-request.figure is the example of docs/figure.md");
		fences.Should().Contain(FigureCorpusTests.Source("parcel-ways"));
		fences.Should().Contain(FigureCorpusTests.Source("tenant-project"));
	}

	[VerifyTest]
	public void TheQuestionsKeepWhatTheirSourceSaid()
	{
		var document = NotNull(Parse(FigureCorpusTests.Source("book-donation")).Document);

		document.Path.Should().BeNull();
		var outcomes = NotNull(document.Outcomes);
		outcomes.Heading.Should().Be("What happens there");
		string.Join('|', outcomes.Blocks.Select(b => b.Display)).Should().Be("paper bin|repair table|librarian's desk|reading room|shelf|school box|book sale");
		outcomes.Blocks[3].Role.Should().Be("kept");
		outcomes.Blocks[3].Marks.Should().Equal(["number"]);
		string.Join('|', outcomes.Blocks[1].Rows.Select(r => $"{r.Heading}: {r.Text}")).Should().Be("Who does it: The bookbinder, on Tuesdays|Takes: 2 weeks");
		outcomes.Blocks[2].Notes.Should().HaveCount(1);

		var questions = NotNull(document.Questions);
		(questions.Heading, questions.Line, questions.Column).Should().Be(("What the volunteer asks", 33, 1));
		string.Join('|', questions.Questions.Select(q => $"{q.Text} {q.Answers.Count}")).Should().Be(
			"Can it still be read? 4|Is it ours to keep? 4|Is it rare? 3|Who would read it? 4|Do we need it? 5");
		string.Join('|', questions.Questions[1].Answers.Select(a => $"{a.Words} => {Text(a.Outcome)}, {a.Text}")).Should().Be(
			"It has the stamp of another library => librarian's desk, |It has a name and a phone number in it => librarian's desk, |There is money, a letter or a photo in it => librarian's desk, with what was found|The first page says: not for resale => librarian's desk, ");
		var trace = NotNull(document.Trace);
		trace.Answer.Should().Be("We have 1 copy, and it is always out");
		trace.Text.Should().Be("A cookbook with a clean cover and no name in it. The catalogue shows 9 readers in a queue for the one copy.");
	}

	/// <summary>A line may name what a later one gives, and the words of a question or an answer are text.</summary>
	[VerifyTest]
	public void TheQuestionsStandInAnyOrderAndTheirWordsAreText()
	{
		var (document, problems) = Parse("""
			figure
			trace " a -> b: c ": The case: a real one.
			questions:
			  Is it [a], "b -> c" (or d): yes?
			    any, join [x] (y) -> `npm test`: at 8:30 -> later
			    "a -> b: c" -> "x, y"
			  "Does a -> b hold:"
			    any, join [x] (y) -> packed + labelled
			outcomes:
			  packed + labelled: P.
			  "x, y" [end]
			  `npm test`: T.
			""");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		var questions = NotNull(figure.Questions).Questions;
		questions.Select(q => $"{q.Line}:{q.Column} {q.Text}").Should().Equal(["4:3 Is it [a], \"b -> c\" (or d): yes?", "7:3 Does a -> b hold:"]);
		questions.SelectMany(q => q.Answers).Select(a => $"{a.Line}:{a.Column} {a.Words} => {Text(a.Outcome)} | {a.Text}").Should().Equal([
			"5:5 any, join [x] (y) => npm test | at 8:30 -> later",
			"6:5 a -> b: c => x, y | ",
			"8:5 any, join [x] (y) => packed + labelled | ",
		]);
		questions[0].Answers[1].Outcome.Column.Should().Be(20);
		(NotNull(figure.Trace).Answer, figure.Trace!.Text).Should().Be(("a -> b: c", "The case: a real one."));
		Mermaid.Default.Write(figure).Should().Be("""
			figure

			outcomes:
			  packed + labelled: P.
			  "x, y" [end]
			  `npm test`: T.

			questions:
			  Is it [a], "b -> c" (or d): yes?
			    any, join [x] (y) -> npm test: at 8:30 -> later
			    "a -> b: c" -> "x, y"
			  "Does a -> b hold:"
			    any, join [x] (y) -> packed + labelled

			trace "a -> b: c": The case: a real one.

			""");
	}

	/// <summary>A question, an answer and an outcome count as elements.</summary>
	[VerifyTest]
	public void QuestionsAreHeldToTheLimits()
	{
		const string Source = "figure\noutcomes:\n  x: X.\nquestions:\n  Is it?\n    Yes -> x\n    No -> x\n";

		Mermaid.Default.Parse(Source, new ParseOptions { Limits = ResourceLimits.Default with { MaxElements = 4 } }).Should().NotBeNull();
		Throws<MermaidResourceLimitException>(() => Mermaid.Default.Parse(Source, new ParseOptions { Limits = ResourceLimits.Default with { MaxElements = 3 } })).Diagnostics[0].Line.Should().Be(7);
	}

	[VerifyTest]
	public void AFigureIsDetectedByItsKeyword()
	{
		FigureModule.Instance.Detect("figure").Should().BeTrue();
		FigureModule.Instance.Detect("figure A title").Should().BeTrue();
		FigureModule.Instance.Detect("figures\n").Should().BeFalse();
		var document = Mermaid.Default.Parse("%% a comment\n" + Key.Replace("lost key", "C4Container", StringComparison.Ordinal));

		document.DiagramType.Should().Be("figure");
	}

	[VerifyTest]
	public void TheFrontMattersTitleIsShownWhenTheKeywordLineHasNone()
	{
		NotNull(Parse("---\ntitle: Front\n---\nfigure\npath:\n  a: First.\n").Document).ShownTitle.Should().Be("Front");
		NotNull(Parse("---\ntitle: Front\n---\nfigure Own: with a colon\npath:\n  a: First.\n").Document).ShownTitle.Should().Be("Own: with a colon");
	}

	/// <summary>A heading is text, so it may hold what its line would read as syntax elsewhere.</summary>
	[VerifyTest]
	public void ASideHasAHeadingOrNone()
	{
		var (document, problems) = Parse("figure\npath:\n  a: First.\nleft:\nright: Above -50: move -> [now], a\n  b: Later.\n  a -> b\n");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		figure.Left!.Heading.Should().BeNull();
		figure.Right!.Heading.Should().Be("Above -50: move -> [now], a");
		figure.Right.Blocks.Should().HaveCount(1);
		figure.Right.Edges.Should().HaveCount(1);
		Mermaid.Default.Write(figure).Should().Contain("\nleft:\n\nright: Above -50: move -> [now], a\n");
	}

	/// <summary>Mermaid's examples indent their body, and a fence may stand in an indented list.</summary>
	[VerifyTest]
	[Row("\n", "", "  ")]
	[Row("\r\n", "    ", "")]
	[Row("\r", "  ", "   ")]
	public void ABodyIndentedUnderItsKeywordReadsAsOneThatIsNot(string newLine, string before, string more)
	{
		var lines = Key.TrimEnd('\n').Split('\n');
		var indented = string.Join(newLine, lines.Select((line, i) => before + (i == 0 ? "" : more) + line));

		var (document, problems) = Parse(indented);

		problems.Where(p => p.Contains(" error ", StringComparison.Ordinal)).Should().BeEmpty($"{string.Join('\n', problems)}");
		Mermaid.Default.Write(NotNull(document)).Should().Be(Mermaid.Default.Write(NotNull(Parse(Key).Document)));
	}

	[VerifyTest]
	public void CommentsAndDirectivesStandOnLinesOfTheirOwnAndTheLookIsKept()
	{
		var (document, problems) = Parse("%% @look midnight\nfigure T\n%% @note is a plain comment here\npath:\n\t%% so is this\n  a: 5 %% of them.\n%%{init:\n{\"theme\": \"dark\"}}%%\n  b: Last.\n");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		figure.Path!.Blocks.Should().HaveCount(2);
		figure.Path.Blocks[0].Sentence.Should().Be("5 %% of them.");
		figure.Directives.Should().HaveCount(1);
		string.Join('|', figure.DiagramAnnotations.Select(a => $"{a.Word} {a.Value}")).Should().Be("look midnight");
		Mermaid.Default.Write(figure).Should().Contain("%% @look midnight\nfigure T\n");
	}

	/// <summary>The colons, arrows and brackets of a text are text, and a name with them stands in quotes.</summary>
	[VerifyTest]
	public void QuotesHoldANameThatItsLineWouldReadAsSyntax()
	{
		var (document, problems) = Parse("""
			figure
			role "over, or not" = muted
			path:
			  "fail: a, b -> c" [ "over, or not" ]: At 8:30: a, b -> c [d].
			  > ready > ("rules (two)")
			  `npm test` + "at night": Runs.
			right:
			  "any": A block of that name.
			  any -> "any"
			  fail "fail: a, b -> c", npm test + at night -> any time: no
			  any time: Later.
			  act ("rules (two)") -> `npm test`: by hand
			""".Replace("  any time: Later.", "  \"any time\": Later.", StringComparison.Ordinal));

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		var first = figure.Path!.Blocks[0];
		first.Display.Should().Be("fail: a, b -> c");
		first.Role.Should().Be("over, or not");
		first.Sentence.Should().Be("At 8:30: a, b -> c [d].");
		figure.Path.Blocks[1].Names.Select(n => $"{n.Text} {n.Code}").Should().Equal(["npm test True", "at night False"]);
		figure.Path.Hops[0].Point.Should().Be("rules (two)");
		figure.Right!.Edges.Select(Text).Should().Equal([
			"any -> any",
			"fail fail: a, b -> c, npm test + at night -> any time: no",
			"act (rules (two)) -> npm test: by hand",
		]);
		((FigureChain)figure.Right.Edges[0]).Stops.Select(s => s.Ends[0].Kind).Should().Equal([FigureEndKind.Any, FigureEndKind.Block]);
	}

	[VerifyTest]
	public void ThePartsOfAFigureStandInAnyOrderAndALineSaysItsPlace()
	{
		var (document, problems) = Parse("""
			figure
			left:
			  b [late]: Waits.
			  a -> b -> c: later
			  (check) -> b: no
			path:
			  a: First.
			  > > (check)
			  c [end]
			direction: right
			role late = other
			""");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var figure = NotNull(document);
		figure.Direction.Should().Be(FigureDirection.Right);
		figure.Roles[0].Tone.Should().Be(DiagramTone.Other);
		figure.Path!.Hops[0].Event.Should().BeNull();
		figure.Path.Hops[0].Point.Should().Be("check");
		var edge = (FigureChain)figure.Left!.Edges[0];
		$"{edge.Line}:{edge.Column}".Should().Be("4:3");
		edge.Stops.Select(s => $"{s.Ends[0].Line}:{s.Ends[0].Column}").Should().Equal(["4:3", "4:8", "4:13"]);
	}

	[VerifyTest]
	public void AFigureIsHeldToTheLimits()
	{
		var limits = ResourceLimits.Default with { MaxElements = 3 };

		Throws<MermaidResourceLimitException>(() => Mermaid.Default.Parse(Key, new ParseOptions { Limits = limits })).Diagnostics[0].Line.Should().Be(8);
		Mermaid.Default.Parse(Key, new ParseOptions { Limits = limits with { MaxElements = 4 } }).Should().NotBeNull();
		Throws<MermaidResourceLimitException>(() => Mermaid.Default.Parse(Key, new ParseOptions { Limits = ResourceLimits.Default with { MaxLineLength = 30 } }));
	}

	internal static (FigureDocument? Document, List<string> Problems) Parse(string source)
	{
		_ = Mermaid.Default.TryParse(source, out var document, out var diagnostics, Generation.RoundTripPropertyTests.WithoutDeadline);
		return ((FigureDocument?)document, [.. diagnostics.Select(d => d.ToString())]);
	}

	private static string Docs(string path) =>
		File.ReadAllText(Path.Combine(UpstreamFixture.Repository(), "docs", path)).Replace("\r\n", "\n", StringComparison.Ordinal);

	internal static string Text(FigureEdge edge)
	{
		var kind = edge.Kind is null ? "" : edge.Kind + " ";
		var text = edge.Text is null ? "" : ": " + edge.Text;
		return edge is FigureJoin join
			? $"{kind}join -> {Text(join.Target!)}{text}{string.Concat(join.Members.Select(m => $" [{Text(m.End)}: {m.Text}]"))}{string.Concat(join.Leaving.Select(m => $" [-> {Text(m.End)}: {m.Text}]"))}"
			: kind + string.Concat(((FigureChain)edge).Stops.Select((stop, i) => (i == 0 ? "" : stop.Both ? " <-> " : " -> ") + string.Join(", ", stop.Ends.Select(Text)))) + text;
	}

	private static string Text(FigureEnd end) => end.Kind switch
	{
		FigureEndKind.Any => "any",
		FigureEndKind.Point => $"({end.Names[0]})",
		_ => string.Join(" + ", end.Names),
	};
}
