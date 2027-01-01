using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The quotes, the fixes, the lanes and the notes of a user journey in the enhanced layout. Each drawing is checked as those
/// of <see cref="JourneyEnhancedTests"/> are, so <see cref="JourneyPicture.SourceProblems"/> holds each to its own task, and
/// <see cref="JourneyPicture.Problems"/> keeps the cards off the curve, the faces, the lines and the texts.
/// </summary>
public class JourneyEnhancedAnnotationTests
{
	private const string Library = """
		%% @subtitle The form at the desk nearly loses the reader.
		%% @note Five people
		journey
		    title Joining the library
		    section Find it
		    %% @quote It is open at 10:30
		    %% @lane Where: Phone
		    Look it up: 4: Dana
		    %% @note Law: A proof of address is needed.
		    section Join
		    %% @quote Two pages, for one book?
		    %% @fix Ask for less
		    %% @lane Where: Desk
		    %% @lane "Who, and when": Sam, at noon
		    %% @note Quick for some
		    Fill in the form: 1: Dana, Sam
		    Borrow a book: 5: Dana
		""";

	private const string LongText = "We were told a quarter past nine, then ten, and then that the group before us had not left yet, so all of us sat on the steps in the rain and ate our lunch there.";

	private static JourneyPicture Draw(string source) => JourneyEnhancedTests.Draw(source);

	private static JourneyPicture.Box Card(JourneyPicture picture, int task) =>
		picture.Places[task] is var place ? place.Row.Panels.Single(p => p.Name == "stm-journey-quote-card" && p.Left < place.X && p.Right > place.X) : null!;

	[VerifyTest]
	public void AQuoteIsACardAtItsPointInQuotationMarks()
	{
		var picture = Draw(Library);

		picture.Words("stm-journey-quote").Should().Equal(["“It is open at 10:30”", "“Two pages, for one book?”"]);
		picture.Rows[0].Stems.Select(s => s.Left).Should().Equal([picture.FaceOf(0).X, picture.FaceOf(1).X]);

		// A card stands outside the area between the curve and the score 3.
		Card(picture, 0).Bottom.Should().BeLessThan(picture.FaceOf(0).Box.Top);
		Card(picture, 1).Top.Should().BeGreaterThan(picture.FaceOf(1).Box.Bottom);
	}

	/// <summary>A word of every length, so that one of them has no room for the mark after it.</summary>
	[VerifyTest]
	public void AQuotationMarkStandsInNoLineAlone()
	{
		for (var i = 1; i < 60; i++)
		{
			var lines = Draw($"journey\n  %% @quote {new string('e', i)}\n  a: 3\n  %% @quote No\n  b: 4\n").Rows[0].Texts.First(t => t.Name == "stm-journey-quote").Lines;

			lines.Where(l => l is "“" or "”").Should().BeEmpty();
		}

		Draw("journey\n  %% @quote <br>\n  a: 3\n").Words("stm-journey-quote").Should().Equal(["“”"]);
	}

	[VerifyTest]
	public void AFixIsACardUnderItsTask()
	{
		var picture = Draw(Library);

		picture.Words("stm-journey-fix-heading").Should().Equal(["Fix"]);
		picture.Words("stm-journey-fix").Should().Equal(["Ask for less"]);
		var card = picture.Rows[0].Panels.Single(p => p.Name == "stm-journey-fix-card");
		((card.Left + card.Right) / 2).Should().BeInRange(picture.FaceOf(1).X - 0.1, picture.FaceOf(1).X + 0.1);
		card.Top.Should().BeGreaterThan(picture.Rows[0].Marks.Max(m => m.Box.Bottom));
	}

	[VerifyTest]
	public void ALaneHasACellForEachTaskAndAnEmptyOneWithoutAText()
	{
		var picture = Draw(Library);

		picture.Words("stm-journey-lane").Should().Equal(["Where", "Who, and when"]);
		picture.Words("stm-journey-cell").Should().Equal(["Phone", "Desk", "Sam, at noon"]);
		var rows = picture.Rows[0].Panels.Where(p => p.Name.StartsWith("stm-journey-cell", StringComparison.Ordinal)).GroupBy(p => p.Top).ToList();
		rows.Select(r => string.Join(' ', r.Select(c => c.Name == "stm-journey-cell-empty" ? "-" : "x"))).Should().Equal(["x x -", "- x -"]);
		rows[0].Select(c => c.Bottom).Distinct().Should().HaveCount(1);
	}

	[VerifyTest]
	public void TheLanesFollowTheOrderTheSourceNamesThem()
	{
		var picture = Draw("journey\n  %% @lane B: one\n  a: 1\n  %% @lane A: two\n  %% @lane B: three\n  b: 2\n  %% @lane C: four\n  c: 3\n");

		picture.Words("stm-journey-lane").Should().Equal(["B", "A", "C"]);
		picture.Words("stm-journey-cell").Should().Equal(["one", "three", "two", "four"]);
	}

	[VerifyTest]
	public void ANoteIsANumberedMarkWithItsTextUnderTheJourney()
	{
		var picture = Draw(Library);

		picture.Rows[0].Notes.Select(n => n.Name).Should().Equal(["1", "2"]);
		picture.Rows[0].Bands[1].Box.Holds(picture.Rows[0].Notes[0]).Should().BeTrue();
		picture.Words("stm-frame-note-heading").Should().Equal(["Law"]);
		picture.Words("stm-frame-note").Should().Equal(["A proof of address is needed.", "Quick for some", "Five people"]);
	}

	[VerifyTest]
	public void ManyNotesWrapInABandAndUnderATask()
	{
		var notes = string.Concat(Enumerable.Range(1, 12).Select(i => $"  %% @note Number {i}\n"));

		Draw($"journey\n{notes}  section Sea\n{notes}  Swim: 2\n  section Land\n  Walk: 4\n").Rows[0].Notes.Should().HaveCount(24);
		Draw($"journey\n{notes}  section A name that needs more than one line beside its numbers\n  Swim: 2\n").Rows[0].Notes.Should().HaveCount(12);
	}

	[VerifyTest]
	public void ASectionThatGoesOnHasItsNotesWhereItStarts()
	{
		var tasks = string.Concat(Enumerable.Range(1, 14).Select(i => $"  Step {i}: {i % 5}\n"));

		var picture = Draw("journey\n  section First\n  Go: 3\n  %% @note One\n  section Long\n" + tasks + "  %% @note Two\n  section Long\n  Stop: 1\n");

		picture.Rows.Should().HaveCount(2);
		picture.Rows[0].Notes.Select(n => n.Name).Should().Equal(["1", "2"]);
		picture.Rows[1].Notes.Should().BeEmpty();
	}

	/// <summary>Both sides of every task have a quote, so no card is wider than its column.</summary>
	[VerifyTest]
	[Row("1, 5, 1, 5, 1, 5")]
	[Row("1, 1, 1, 5, 5, 5")]
	[Row("3, 3, 3, 3")]
	[Row("1, 2, 3, 4, 5, 4, 3, 2, 1, 2, 3, 4, 5, 4")]
	[Row("none, 1, none, 5, none")]
	[Row("-3, 40, 2, 7, 0")]
	public void QuotesOnNeighbouringTasksStandApart(string scores)
	{
		foreach (var text in new[] { "No", "Which of the two queues is it?", LongText })
		{
			var tasks = scores.Split(", ");
			var picture = Draw("journey\n" + string.Concat(tasks.Select((s, i) => $"  %% @quote {text}\n  Step {i}: {s}\n")));

			picture.Words("stm-journey-quote").Should().HaveCount(tasks.Length);
		}
	}

	[VerifyTest]
	public void AQuoteIsWiderWhereTheTasksBesideItHaveNone()
	{
		static string Journey(string beside) =>
			$"journey\n  {beside}a: 3\n  {beside}b: 3\n  %% @quote {LongText}\n  c: 5\n  {beside}d: 3\n  {beside}e: 3\n" + string.Concat(Enumerable.Range(1, 9).Select(i => $"  Step {i}: 3\n"));

		var (alone, crowded) = (Card(Draw(Journey("")), 2), Card(Draw(Journey("%% @quote No\n  ")), 2));

		(alone.Right - alone.Left).Should().BeGreaterThan(crowded.Right - crowded.Left);
		(alone.Bottom - alone.Top).Should().BeLessThan(crowded.Bottom - crowded.Top);
	}

	[VerifyTest]
	public void ATaskWithoutAScoreHasItsQuoteAtItsWords()
	{
		var picture = Draw("journey\n  a: 1\n  %% @quote I do not know\n  b: maybe\n  c: 5\n");

		picture.Words("stm-journey-missing").Should().Equal(["No score"]);
		picture.Rows[0].Stems.Single().Left.Should().BeInRange(picture.Places[1].X - 0.1, picture.Places[1].X + 0.1);
	}

	[VerifyTest]
	public void AJourneyInRowsHasEachDetailInItsOwnRow()
	{
		var tasks = string.Concat(Enumerable.Range(1, 23).Select(i =>
			(i % 2 == 0 ? $"  %% @quote Said at {i}\n" : "") + (i % 3 == 0 ? $"  %% @fix Mend {i}\n" : "") + (i == 2 ? "  %% @lane Where: Here\n" : "") + $"  Step {i}: {1 + (i * 7 % 5)}: Ada\n"));

		var picture = Draw("journey\n" + tasks);

		picture.Rows.Count.Should().BeGreaterThan(2);

		// Every row has the lane, also one where it has no text.
		picture.Words("stm-journey-lane").Should().Equal([.. picture.Rows.Select(_ => "Where")]);
		picture.Rows[^1].Panels.Where(p => p.Name == "stm-journey-cell-empty").Should().HaveCount(picture.Rows[^1].Faces.Count);
	}

	[VerifyTest]
	public void OnlyARowWithAQuoteGrowsForIt()
	{
		// Step 5 has the lowest score, so its quote stands under the lines.
		var tasks = string.Concat(Enumerable.Range(1, 20).Select(i => $"  Step {i}: {i % 5}\n"));
		static List<double> Heights(JourneyPicture picture) => picture.Rows.ConvertAll(r => Math.Round(r.Bottom - r.Top, 1));

		var (plain, quoted) = (Heights(Draw("journey\n" + tasks)), Heights(Draw("journey\n" + tasks.Replace("  Step 5:", "  %% @quote Which of the two queues is it?\n  Step 5:", StringComparison.Ordinal))));

		quoted[0].Should().BeGreaterThan(plain[0]);
		quoted[1..].Should().Equal(plain[1..]);
	}

	[VerifyTest]
	public void ANarrowPageHoldsLongTexts()
	{
		const string Word = "Donaudampfschifffahrtsgesellschaftskapitaenswitwe";

		var picture = Draw($"---\nconfig:\n  journey:\n    useWidth: 10\n---\njourney\n  %% @quote {Word} {LongText}\n  %% @fix {Word} {LongText}\n  %% @lane {Word}: {Word}\n  %% @note {Word}\n  a: 1\n  %% @quote {LongText}\n  b: 5\n");

		picture.Rows.Should().HaveCount(2);
	}

	[VerifyTest]
	public void AnEmptySectionHasNoCell()
	{
		var picture = Draw("journey\n  section One\n  %% @lane Where: Here\n  %% @quote Go\n  Go: 5\n  section Two\n  section Three\n  Stop: 1\n");

		picture.Rows[0].Panels.Where(p => p.Name.StartsWith("stm-journey-cell", StringComparison.Ordinal)).Should().HaveCount(2);
	}

	[VerifyTest]
	public void AnAnnotationThatTheParseRefusesIsNotDrawn()
	{
		const string Plain = "journey\n  Join: 1\n  Leave: 2\n";
		var host = JourneyEnhancedTests.HostOf(EnhancedJourneyLook.Instance);
		foreach (var comment in new[] { "%% @quote \"Too long\"", "%% @quote", "%% @lane Desk", "%% @fix", "%% @note", "%% @owner Ada" })
		{
			host.RenderSvg(Plain.Replace("  Leave", $"  {comment}\n  Leave", StringComparison.Ordinal)).Should().Be(host.RenderSvg(Plain));
		}

		Draw("journey\n  %% @quote One\n  %% @quote Two\n  %% @lane Where: Desk\n  %% @lane Where: Door\n  Join: 1\n").Words("stm-journey-cell").Should().Equal(["Door"]);

		// A document that a host builds has no parse to refuse one.
		var built = new JourneyDocument { Statements = [new JourneyTask("Join", "1") { Annotations = [new("quote", "\"Too long\""), new("lane", "Desk"), new("fix", " "), new("fix", "Ask")] }] };
		var picture = new JourneyPicture(host.RenderSvg(built));
		picture.Words("stm-journey-quote").Should().BeEmpty();
		picture.Words("stm-journey-lane").Should().BeEmpty();
		picture.Words("stm-journey-fix").Should().Equal(["Ask"]);
	}

	[VerifyTest]
	public void TheLookMermaidDrawsNoneOfThem()
	{
		var plain = string.Join('\n', Library.Split('\n').Where(l => !l.TrimStart().StartsWith("%%", StringComparison.Ordinal)));

		Mermaid.Default.RenderSvg(Library, new RenderOptions { Look = "mermaid" }).Should().Be(Mermaid.Default.RenderSvg(plain, new RenderOptions { Look = "mermaid" }));
	}

	[VerifyTest]
	public void EveryLookDrawsThemInItsColours()
	{
		foreach (var look in StmLook.All)
		{
			JourneyEnhancedTests.Draw(Library, JourneyEnhancedTests.HostOf(new EnhancedJourneyLook("enhanced-" + look.Name, look)), look.Background);
		}

		foreach (var (theme, background) in new[] { ("dark", "#333333"), ("forest", "#ffffff"), ("neutral", "#ffffff"), ("base", "#ffffff") })
		{
			JourneyEnhancedTests.Draw($"---\nconfig:\n  theme: {theme}\n---\n{Library}", background: background);
		}
	}

	[VerifyTest]
	public void NoJourneyHasACardOverSomething()
	{
		var text = Gen.Frequency(
			(6, JourneyEnhancedTests.OneOf("No", "Too slow", "Which of the two queues is it?", "W", "八月の図書館は静かです", "Ask at the desk, then wait", "settlement_of_orders_of_the_whole_year")),
			(1, Gen.Const(LongText)));
		var score = Gen.Frequency((12, Gen.Int[1, 5].Select(i => i.ToString(CultureInfo.InvariantCulture))), (1, JourneyEnhancedTests.OneOf("0", "-3", "3.5", "7", "40", "none", "")));
		var lane = Gen.Select(JourneyEnhancedTests.OneOf("Where", "When", "\"Who, and how\"", "The name of a lane that is long enough to wrap in a row of one"), text, (name, cell) => $"lane {name}: {cell}");
		var annotation = Gen.Frequency((4, text.Select(t => "quote " + t)), (2, text.Select(t => "fix " + t)), (2, lane), (1, text.Select(t => "note " + t)));
		var task = Gen.Select(score, annotation.Array[0, 3], Gen.Int[0, 7], JourneyEnhancedTests.OneOf("Ada", "Ada, Ben", ""));
		Gen.Select(task.Array[0, 24], JourneyEnhancedTests.OneOf("", "", "---\nconfig:\n  journey:\n    useWidth: 400\n---\n")).Sample(
			(tasks, config) =>
			{
				var source = new StringBuilder(config + "journey\n");
				foreach (var (value, annotations, section, people) in tasks)
				{
					if (section == 0)
					{
						source.Append(CultureInfo.InvariantCulture, $"  %% @note About it\n  section Part {value}\n");
					}

					foreach (var line in annotations)
					{
						source.Append(CultureInfo.InvariantCulture, $"  %% @{line}\n");
					}

					source.Append(CultureInfo.InvariantCulture, $"  Do it: {value}: {people}\n");
				}

				Draw(source.ToString());
			},
			iter: 300);
	}
}
