using System.Text;
using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Figure;

/// <summary>The layout and the drawing of questions over their outcomes: every answer leads to its outcome, and nothing covers anything.</summary>
public class FigureQuestionsTests
{
	private const string Two =
		"figure Is the plant watered today?\noutcomes:\n  water it: Half a can.\n  leave it: The soil holds enough.\nquestions:\n  Is the soil dry?\n    Yes -> water it\n    No -> leave it\n";

	/// <summary>Three outcomes with different rows, whose third is joined by four answers, and no case.</summary>
	private const string Rows = """
		figure
		role desk = active
		mark key: Needs a key
		outcomes: There
		  a [desk, key]: First.
		    Takes: 1 day
		    Who: Ada
		  b: Second.
		  c [end]: Third.
		    Who: Ben
		    a row of no heading
		    note: A note.
		questions:
		  One?
		    1 -> c
		    2 -> a
		    3 -> c
		  Two?
		    4 -> b: at once
		    5 -> c
		    6 -> c

		""";

	/// <summary>Long texts in every place, and a word that is wider than any column.</summary>
	private const string Long = """
		figure Which form does a resident of the town fill in, and who reads it first?
		subtitle: The questions are long on purpose, and so are the answers and what happens at each outcome.
		role desk = active: someone at the town hall works on it
		outcomes: What the town hall does with the form after it came in
		  registration office [desk]: The clerk compares the form with the register and sends the resident a letter with the day it is valid from.
		    How long it takes from the day the form came in: Ten working days, and three weeks in the summer holidays when half of the office is away
		  a second letter with everything that is missing [end]: The resident gets a list.
		    What it costs: The stamp
		  Donaudampfschifffahrtsgesellschaftskapitaensmuetze: It is a hat.
		questions: What the clerk at the desk asks about every form that came in
		  Has the resident lived in the town for more than three months without having told the town hall about it, counted from the day of the lease?
		    Yes, and the lease is with the form, signed by both sides and with the date on which the resident moved in -> registration office: the clerk makes a copy of the lease and gives the original back at once
		    Yes, but there is no lease -> a second letter with everything that is missing
		    Donaudampfschifffahrtsgesellschaftskapitaensmuetzenabzeichenverordnung -> Donaudampfschifffahrtsgesellschaftskapitaensmuetze
		trace Yes, but there is no lease: The resident had moved in with a friend, who rents the flat and did not write a lease for the room. The clerk asked for a letter of the friend.
		notes:
		  The desk: It is open on Tuesdays and Thursdays from eight to noon, and on the first Saturday of a month.

		""";

	private static readonly SvgOutput[] Outputs = [SvgOutput.Stylesheet, SvgOutput.Attributes];

	public static IEnumerable<(string Name, string Source)> Figures() =>
		FigureCorpusTests.QuestionsCases().Select(name => (name, FigureCorpusTests.Source(name)))
			.Concat([
				("two outcomes", Two),
				("different rows", Rows),
				("long texts", Long),
				("twelve outcomes", Many(12)),
				("twelve outcomes and a case", Many(12) + "trace Answer 30: A case.\n"),
				("one answer", "figure\noutcomes:\n  a: A.\nquestions:\n  Is it?\n    Yes -> a\ntrace Yes: A case.\n"),
				("every part", LookCases.FigureQuestions),
			]);

	public static IEnumerable<string> LookNames() => [.. StmLook.All.Select(look => look.Name), "stm", "mermaid"];

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void NothingCoversAnything(string name, string source)
	{
		var (layout, warnings) = Layout(source);

		var problems = FigureLayoutCheck.Problems(layout);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
		warnings.Should().BeEmpty($"{name}: {string.Join('\n', warnings)}");
		AssertFollows(layout, name);
	}

	[VerifyTest]
	public void NothingCoversAnythingInARandomFigure() =>
		FigureGenerator.Questions.Sample(
			document =>
			{
				var layout = FigureLayoutStep.Run(document, Context(document, []));
				var problems = FigureLayoutCheck.Problems(layout);
				problems.Should().BeEmpty($"{string.Join('\n', problems)}");
				AssertFollows(layout, "random");
			},
			iter: 1000);

	/// <summary>The shared check finds a line and a text that stand over something else in this arrangement too.</summary>
	[VerifyTest]
	public void TheSharedCheckHoldsTheQuestions()
	{
		var places = Places(Rows);
		FigureLayoutCheck.Problems(places).Should().BeEmpty();

		places.Columns[2].Cells.Add(places.Columns[0].Cells[0]);
		places.Trail.Add(new FigureStroke([new FigurePoint(0, places.Answers[0].Box.MiddleY), new FigurePoint(places.Columns[0].X, places.Answers[0].Box.MiddleY)], hasArrowAtStart: false, hasArrowAtEnd: false));
		places.Answers[1].Line!.Gaps.Clear();
		var problems = FigureLayoutCheck.Problems(places);

		problems.Should().Contain("the text 'First.' covers the text 'First.'");
		problems.Should().Contain("the text '1' covers the trail");
		problems.Should().Contain("the trail runs through the number 1");
		FigureLayoutCheck.Problems(Places(Rows.Replace("1 -> c", "1 -> a").Replace("2 -> a", "2 -> c"), clearGaps: true)).Should().Contain("the line of answer 2 crosses the column of 'a' with no gap between them");
	}

	/// <summary>The columns keep the author's order, also where another order has fewer crossings.</summary>
	[VerifyTest]
	public void TheColumnsStandInTheOrderOfTheSource()
	{
		foreach (var (name, source) in Figures())
		{
			var (layout, _) = Layout(source);
			var columns = NotNull(layout.Questions).Columns;

			columns.Select(column => column.Outcome.Display).Should().Equal(NotNull(layout.Document.Outcomes).Blocks.Select(block => block.Display));
			columns.Zip(columns.Skip(1)).All(pair => pair.First.Block.Box.Right < pair.Second.Block.Box.X).Should().BeTrue(name);
		}
	}

	[VerifyTest]
	public void AColumnWidensWithEachAnswerThatJoinsIt()
	{
		var places = Places(Rows);
		places.Columns[2].Parts.Select(part => part.Width).Should().Equal([2.5, 4, 5.5, 7]);
		places.Columns[1].Parts.Should().HaveCount(1);

		var many = Places("figure\noutcomes:\n  a: A.\nquestions:\n  Is it?\n" + string.Concat(Enumerable.Range(0, 60).Select(i => $"    Answer {i} -> a\n")));
		var widths = many.Columns[0].Parts.Select(part => part.Width).ToList();
		widths.Should().HaveCount(60);
		widths.Zip(widths.Skip(1)).All(pair => pair.First < pair.Second).Should().BeTrue();
		widths[^1].Should().BeLessThanOrEqualTo(14.01);
	}

	/// <summary>A line has a gap at a column that has started above it, and none at one that starts further down.</summary>
	[VerifyTest]
	public void ALineHasAGapWhereItCrossesAColumn()
	{
		var places = Places(Rows);

		places.Answers.Select(answer => answer.Line!.Gaps.Count).Should().Equal([0, 0, 1, 1, 2, 2]);
		foreach (var gap in places.Answers[4].Line!.Gaps)
		{
			var column = places.Columns.Single(c => c.X > gap.From.X && c.X < gap.To.X);
			(gap.To.X - gap.From.X).Should().BeGreaterThan(column.Parts.Last(part => part.Top < gap.From.Y).Width + 4);
		}
	}

	/// <summary>A browser's font may draw a text wider than STM measures it, so the room after a text grows with it.</summary>
	[VerifyTest]
	public void AWiderFontReachesNeitherALineNorTheCanvas()
	{
		foreach (var (name, source) in Figures())
		{
			var places = Places(source);
			foreach (var answer in places.Answers)
			{
				(answer.Line!.Points[0].X - answer.Label.Box.X).Should().BeGreaterThan(answer.Label.Box.Width * 1.06, name);
				answer.Line.Points[0].X.Should().BeLessThan(places.Columns[0].X, name);
				if (answer.Note is { } note)
				{
					(places.Width - note.Box.X).Should().BeGreaterThan(note.Box.Width * 1.06, name);
				}
			}
		}
	}

	/// <summary>Outcomes that share a heading share the row, and an outcome without it has nothing there.</summary>
	[VerifyTest]
	public void TheTableHasARowForEachHeading()
	{
		var places = Places(Rows);
		double Label(string text) => places.Labels.Single(label => FigureLayoutCheck.Text(label.Text) == text).Y;
		List<(string Text, double Y)> Cells(int column) => places.Columns[column].Cells.ConvertAll(cell => (FigureLayoutCheck.Text(cell.Text), cell.Y));

		Cells(0).Select(cell => cell.Text).Should().Equal(["First.", "1 day", "Ada"]);
		Cells(1).Select(cell => cell.Text).Should().Equal(["Second."]);
		Cells(2).Select(cell => cell.Text).Should().Equal(["Third.", "Ben", "a row of no heading", "A note."]);
		(Cells(0)[1].Y, Cells(0)[2].Y, Cells(2)[1].Y).Should().Be((Label("Takes"), Label("Who"), Label("Who")));
		places.Columns.Select(column => column.Marks.Count).Should().Equal([1, 0, 0]);
		foreach (var column in places.Columns)
		{
			var box = column.Block.Box;
			column.Cells.All(cell => cell.Box.X >= box.X && cell.Box.Right <= box.Right && cell.Y >= box.Bottom).Should().BeTrue(column.Outcome.Display);
		}
	}

	[VerifyTest]
	public void TheTracedCaseIsFollowedToItsOutcome()
	{
		var places = Places(FigureCorpusTests.Source("book-donation"));

		places.Answers.Select(answer => answer.State).Should().Equal([
			.. Enumerable.Repeat(FigureAnswerState.Asked, 17), FigureAnswerState.Decided, FigureAnswerState.NotAsked, FigureAnswerState.NotAsked,
		]);
		places.Trail.Should().HaveCount(17);
		var traced = Single(places.Columns, column => column.IsTraced);
		(traced.Outcome.Display, traced.Block.Card.Number, ReferenceEquals(traced, places.Answers[17].Column)).Should().Be(("shelf", 18, true));
		var panel = NotNull(places.Case);
		(panel.Number, FigureLayoutCheck.Text(panel.Text.Text)).Should().Be((18, "A cookbook with a clean cover and no name in it. The catalogue shows 9 readers in a queue for the one copy."));
		panel.Panel.Right.Should().BeLessThan(places.Columns[0].Block.Box.X);

		var without = Places(Rows);
		without.Answers.All(answer => answer.State == FigureAnswerState.Listed).Should().BeTrue();
		(without.Trail.Count, without.Case, without.Columns.Count(column => column.IsTraced)).Should().Be((0, null, 0));
	}

	/// <summary>The one answer that decided has the strongest line, and those after it have no filled number.</summary>
	[VerifyTest]
	public void TheRowThatDecidedIsTheStrongest()
	{
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(FigureCorpusTests.Source("book-donation")));
		IEnumerable<XElement> Of(string @class) => svg.Descendants().Where(e => (string?)e.Attribute("class") == @class);

		Of("stm-figure-decided").Should().HaveCount(1);
		var widths = Of("stm-figure-answer-line").Select(line => (double)line.Attribute("stroke-width")!).ToList();
		widths.IndexOf(widths.Max()).Should().Be(17);
		widths.Count(width => width == widths.Max()).Should().Be(1);
		Of("stm-figure-answer").Count(text => (string?)text.Attribute("font-weight") == "700").Should().Be(1);
		Of("stm-mark").Count(mark => mark.Elements().First().Attribute("stroke") is not null).Should().Be(2);
		Legend(svg).Should().Be(
			"Kept: it stays in the library|Passed on: someone else gets it|Asked: a person decides|Over: nobody reads it again|Gets a number and a place in the catalogue"
			+ "|Asked in the traced case|Not asked, because an answer above it decided");
		Legend(XDocument.Parse(Mermaid.Default.RenderSvg(Two))).Should().Be("");
	}

	[VerifyTest]
	public void TheNotesStandInTheCornerOrUnderThePicture()
	{
		var (layout, _) = Layout(FigureCorpusTests.Source("book-donation"));
		var (panel, places) = (NotNull(layout.Panel), NotNull(layout.Questions));
		panel.Y.Should().BeGreaterThan(NotNull(places.Case).Panel.Bottom);
		panel.Bottom.Should().BeLessThanOrEqualTo(places.Height);
		panel.Right.Should().BeLessThan(places.Columns[0].Block.Box.X);

		var (under, _) = Layout(Two + "notes:\n" + string.Concat(Enumerable.Repeat("  A note that needs more room than the corner of this small figure has for it.\n", 6)));
		under.Panel.HasValue.Should().BeFalse();
		FigureLayoutCheck.Problems(under).Should().BeEmpty();
	}

	/// <summary>A wide figure gives its texts more lines before it goes past the width of a screen.</summary>
	[VerifyTest]
	public void TwelveOutcomesFitAScreen()
	{
		static string Source(int count) => Many(count, "It stands there until someone comes and asks for it at the desk, and nobody else may take it along.");
		var (three, _) = Layout(Source(3));
		var (twelve, warnings) = Layout(Source(12));

		warnings.Should().BeEmpty();
		twelve.Width.Should().BeLessThanOrEqualTo(FigureQuestionsPlacer.MostWidth);
		twelve.Questions!.Columns[0].Block.Box.Width.Should().BeLessThan(three.Questions!.Columns[0].Block.Box.Width);
	}

	[VerifyTest]
	public void AFigureThatIsTooWideSaysWhichWordsToShorten()
	{
		string[] names = ["front desk", "Treppenhausreinigungsplan", "Gemeinschaftsgarten"];
		var source = "figure\noutcomes:\n"
			+ string.Concat(Enumerable.Range(0, 11).Select(i => $"  {names[i % 3]} {i}: {(i == 0 ? "Nebenkostenabrechnungen" : "There")}.\n"))
			+ "questions:\n  Which?\n"
			+ string.Concat(Enumerable.Range(0, 11).Select(i => $"    Answer {i} -> {names[i % 3]} {i}\n"));
		var (layout, warnings) = Layout(source);

		Single(warnings).Should().Be(
			$"4:3 TooWide: The figure is {layout.Width} wide, and a screen shows 1920 at full size. An outcome's longest word sets the width of its column. Shorten "
			+ "'Treppenhausreinigungsplan' of 'Treppenhausreinigungsplan 1', 'Treppenhausreinigungsplan' of 'Treppenhausreinigungsplan 4', 'Treppenhausreinigungsplan' of 'Treppenhausreinigungsplan 7'.");
		layout.Width.Should().BeGreaterThan(FigureQuestionsPlacer.MostWidth);
		FigureLayoutCheck.Problems(layout).Should().BeEmpty();
	}

	[VerifyTest]
	public void AFigureOfTooManyOutcomesSaysToJoinThem()
	{
		var (layout, warnings) = Layout(Many(30, "Done."));

		Single(warnings).Should().Be(
			$"43:1 TooWide: The figure is {layout.Width} wide, and a screen shows 1920 at full size. It has 30 outcomes. Join those that a reader need not tell apart, or write two figures.");
		FigureLayoutCheck.Problems(layout).Should().BeEmpty();
	}

	[VerifyTest]
	[RowSource(nameof(LookNames))]
	public void EachFigureDrawsInTheLookInBothOutputs(string look)
	{
		foreach (var (name, source) in Figures())
		{
			var figure = (FigureDocument)Mermaid.Default.Parse(source);
			foreach (var output in Outputs)
			{
				var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look, Output = output })));
				HashSet<string> Of(string @class) => svg.Descendants().Where(e => (string?)e.Attribute("class") == @class).Select(Words).ToHashSet();
				VerifyEquivalent(Of("stm-figure-name"), NotNull(figure.Outcomes).Blocks.Select(block => Squeezed(block.Display)).ToHashSet());
				VerifyEquivalent(Of("stm-figure-answer"), NotNull(figure.Questions).Questions.SelectMany(question => question.Answers).Select(answer => Squeezed(FigureTexts.Plain(answer.Words)!)).ToHashSet());
				Of("stm-figure-sentence").IsSupersetOf(figure.Outcomes!.Blocks.Select(block => Squeezed(FigureTexts.Plain(block.Sentence)!))).Should().BeTrue($"{name} in {look}");
			}
		}
	}

	/// <summary>A line runs over the background and the bands, and is seen on both.</summary>
	[VerifyTest]
	[RowSource(nameof(LookNames))]
	public void ALineIsSeenOnABandInEveryLook(string look)
	{
		var config = Mermaid.Default.ResolveStyles("figure", new RenderOptions { Look = look }).Config;
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited);
		var colors = FigureColors.Of(context, DiagramTones.Of(context));

		foreach (var tone in Enum.GetValues<DiagramTone>())
		{
			SchemeColor.Contrast(SchemeColor.FromKhroma(colors.LineOf(tone)), SchemeColor.FromKhroma(colors.Band)).Should().BeGreaterThanOrEqualTo(DiagramTones.LineContrast, $"{tone} in {look}");
		}
	}

	[VerifyTest]
	public void TheSameSourceGivesTheSameSvgAndAStrictRenderDrawsIt()
	{
		var strict = new RenderOptions { StrictStyling = new StrictStyling { Mode = StrictStylingMode.Refuse } };

		Mermaid.Default.RenderSvg(LookCases.FigureQuestions, strict).Should().Be(Mermaid.Default.RenderSvg(LookCases.FigureQuestions));
	}

	[VerifyTest]
	public void ACancelledLayoutStops()
	{
		var document = (FigureDocument)Mermaid.Default.Parse(Two);
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => FigureLayoutStep.Run(document, Context(document, [], source.Token)));
	}

	/// <summary>
	/// A reader follows each answer: its line ends on the column of the outcome it names, and that column runs from there
	/// to the outcome's box with no part left out.
	/// </summary>
	private static void AssertFollows(FigureLayout layout, string name)
	{
		var places = NotNull(layout.Questions);
		var answers = NotNull(layout.Document.Questions).Questions.SelectMany(question => question.Answers).ToList();
		places.Answers.Select(answer => answer.Answer).SequenceEqual(answers).Should().BeTrue(name);
		places.Answers.Select(answer => answer.Number).SequenceEqual(Enumerable.Range(1, answers.Count)).Should().BeTrue(name);
		foreach (var answer in places.Answers)
		{
			var (column, line) = (NotNull(answer.Column), NotNull(answer.Line));
			column.Outcome.Names.Select(n => n.Text).Should().Contain(answer.Answer.Outcome.Names[0], name);
			var end = line.Points[^1];
			(end.X, end.Y).Should().Be((column.X, answer.Box.MiddleY), name);
			var at = end.Y;
			foreach (var part in column.Parts.Where(part => part.Bottom > end.Y))
			{
				part.Top.Should().Be(at, name);
				at = part.Bottom;
			}

			at.Should().Be(column.Block.Box.Y, name);
		}
	}

	private static string Many(int count, string sentence = "It stays there.")
	{
		var source = new StringBuilder("figure Where it goes\noutcomes:\n");
		for (var i = 0; i < count; i++)
		{
			source.Append($"  place {i}: {sentence}\n");
			source.Append(i % 3 == 1 ? "    Who: The porter\n" : "");
		}

		source.Append("questions:\n  What is it?\n");
		for (var i = 0; i < count * 3; i++)
		{
			source.Append($"    Answer {i} -> place {i * 5 % count}{(i % 4 == 0 && count <= 12 ? ": with a label" : "")}\n");
		}

		return source.ToString();
	}

	private static string Words(XElement text) => Squeezed(text.Value);

	// A wrapped text has an element for each line, and no space between two of them.
	private static string Squeezed(string text) => string.Concat(text.Where(c => !char.IsWhiteSpace(c)));

	private static string Legend(XDocument svg) =>
		string.Join('|', svg.Descendants().Where(e => (string?)e.Attribute("class") == "stm-frame-legend").Select(text => text.Value));

	private static FigureQuestionsPlaces Places(string source, bool clearGaps = false)
	{
		var places = NotNull(Layout(source).Layout.Questions);
		if (clearGaps)
		{
			places.Answers.ForEach(answer => answer.Line!.Gaps.Clear());
		}

		return places;
	}

	private static (FigureLayout Layout, List<string> Warnings) Layout(string source)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		var diagnostics = new List<MermaidDiagnostic>();
		var layout = FigureLayoutStep.Run(document, Context(document, diagnostics));
		return (layout, diagnostics.ConvertAll(problem => $"{problem.Line}:{problem.Column} {problem.Code}: {problem.Message}"));
	}

	private static DiagramRenderContext Context(FigureDocument document, List<MermaidDiagnostic> diagnostics, CancellationToken cancellationToken = default) =>
		new(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, diagnostics: diagnostics, cancellationToken: cancellationToken);
}
