using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The annotations of a sequence diagram in the enhanced layout. Every diagram is drawn in both outputs, and
/// <see cref="SequencePicture.Problems"/> and <see cref="SequencePicture.BlockProblems"/> find no fault in either.
/// </summary>
public class SequenceEnhancedAnnotationTests
{
	private const string Checkout = """
		%% @subtitle The shop tries a second card.
		sequenceDiagram
		    participant W as Web page
		    %% @about Takes orders and keeps their state.
		    participant S as Shop
		    participant B as Bank
		    %% @phase Place the order
		    %% @took 24 ms
		    W->>S: Order the basket
		    %% @phase Charge the card
		    %% @took 31 ms
		    S->>B: Charge the first card
		    %% @took 310 ms @fail
		    %% @note One decline in nine is saved by the second card.
		    B-->>S: Declined
		    %% @retry @took 29 ms
		    %% @wait 2 s, so the bank is not flooded
		    S->>B: Charge the second card
		    %% @took 742 ms @ok
		    B-->>S: Paid
		    %% @phase Answer the customer
		    %% @took 26 ms
		    S-->>W: The order is placed
		""";

	// The look is locked, because a generated diagram may name another one.
	private static readonly Mermaid Host = new(
		new MermaidOptions { Look = EnhancedSequenceLook.Instance.Name, LockLook = true },
		looks: [EnhancedSequenceLook.Instance]);

	private static SequencePicture Draw(string source, Mermaid? host = null)
	{
		host ??= Host;
		SequencePicture? picture = null;
		foreach (var output in new[] { SvgOutput.Attributes, SvgOutput.Stylesheet })
		{
			picture = new SequencePicture(host.RenderSvg(source, new RenderOptions { Output = output }));
			var problems = picture.Problems();
			problems.AddRange(picture.BlockProblems(SequenceDb.From((SequenceDocument)host.Parse(source))));
			problems.Should().BeEmpty($"{source}\n{string.Join('\n', problems)}");
		}

		return picture!;
	}

	private static SequencePicture Body(string body) => Draw("sequenceDiagram\n" + body);

	private static List<string> Legend(SequencePicture picture) => picture.Words("stm-frame-legend");

	/// <summary>The texts that stand at the left in the band, from the top.</summary>
	private static List<string> Band(SequencePicture picture, int band) =>
		[.. picture.Texts.Where(t => picture.Bands[band].Holds(t) && t.Right < picture.Cards.Min(c => c.Left)).OrderBy(t => t.Top).Select(t => string.Join(' ', t.Lines))];

	[VerifyTest]
	public void AReaderSeesWhichPhaseTookLongestWhichCallFailedAndThatTheRetryWorked()
	{
		var picture = Draw(Checkout);

		picture.Bands.Should().HaveCount(3);
		Band(picture, 0).Should().Equal(["Place the order", "24 ms"]);
		Band(picture, 1).Should().Equal(["Charge the card", "1.11 s", "longest", "without the wait"]);
		Band(picture, 2).Should().Equal(["Answer the customer", "26 ms"]);
		Legend(picture).Should().Equal(["Failed", "Tried again", "Worked", "Waiting"]);
		Outcomes(picture).Should().Equal(["Declined: fail", "Charge the second card: again", "Paid: good"]);
	}

	/// <summary>The messages with a sign, each with the signs its line has.</summary>
	private static List<string> Outcomes(SequencePicture picture)
	{
		var outcomes = new List<string>();
		foreach (var message in picture.Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-seq-message"))
		{
			var signs = message.Elements().Where(e => (string?)e.Attribute("class") == "stm-tone-sign").ToList();
			if (signs.Count == 0)
			{
				continue;
			}

			var words = signs.Select(s => ((string)s.Elements().Last().Attribute("d")!) switch
			{
				"M-3,-3L3,3M3,-3L-3,3" => "fail",
				"M-3.5,0.2L-1,2.8L3.8,-2.6" => "good",
				_ => "again",
			});
			outcomes.Add($"{message.Elements().Single(e => (string?)e.Attribute("class") == "stm-seq-text").Value}: {string.Join(' ', words)}");

			// The line has the colour of the last sign.
			var line = (string)message.Elements().Single(e => (string?)e.Attribute("class") == "stm-seq-line").Attribute("stroke")!;
			((string)signs[^1].Elements().First().Attribute("fill")!).Should().Be(line);
		}

		return outcomes;
	}

	[VerifyTest]
	public void EachMessageStandsInTheBandOfItsPhase()
	{
		var picture = Body("A->>B: Before\n%% @phase One\nA->>B: 1\nB->>A: 2\n%% @phase Two\nloop Each\nA->>B: 3\nend\nA->>B: 4\n");

		int?[] bands = [null, 0, 0, 1, 1];
		for (var i = 0; i < bands.Length; i++)
		{
			for (var band = 0; band < 2; band++)
			{
				picture.Bands[band].Holds(picture.Lines[i].Box).Should().Be(bands[i] == band, $"message {i} in band {band}");
			}
		}

		picture.Bands[1].Holds(picture.Frames[0]).Should().BeTrue("the block");
		picture.Bands.All(b => b.Right > picture.Cards.Max(c => c.Right)).Should().BeTrue("the bands reach past the cards");
	}

	[VerifyTest]
	[Row("%% @took 300 ms\nA->>B: 1\n%% @took 0.4 s\nB->>A: 2", "700 ms")]
	[Row("%% @took 0.1 s\nA->>B: 1\n%% @took 0.2 s\nB->>A: 2", "300 ms")]
	[Row("%% @took 999.6 ms\nA->>B: 1", "1 s")]
	[Row("%% @took 59.97 s\nA->>B: 1", "1 min")]
	[Row("%% @took 100 s\nA->>B: 1", "1 min 40 s")]
	[Row("%% @took 1 h\nA->>B: 1\n%% @took 12 min\nA->>B: 1", "1 h 12 min")]
	[Row("%% @took 4 d\nA->>B: 1\n%% @took 3 h\nA->>B: 1", "4 d 3 h")]
	[Row("%% @took 1 s\nA->>B: 1\nB->>A: 2", null)]
	[Row("Note over A: Alone", null)]
	[Row("%% @took 1 s\nA->>B: 1\nNote over A: A note has no time", "1 s")]
	[Row("loop Each\n%% @took 1 s\nA->>B: 1\nend", "1 s")]
	[Row("alt Yes\n%% @took 1 s\nA->>B: 1\nelse No\nend", "1 s")]
	[Row("alt Yes\n%% @took 1 s\nA->>B: 1\nelse No\n%% @took 2 s\nA->>B: 2\nend", null)]
	[Row("critical Yes\n%% @took 1 s\nA->>B: 1\noption No\n%% @took 2 s\nA->>B: 2\nend", null)]
	[Row("par One\n%% @took 1 s\nA->>B: 1\nand Two\n%% @took 2 s\nA->>B: 2\nend", null)]
	[Row("par One\nloop Each\n%% @took 1 s\nA->>B: 1\nend\nend", null)]
	public void ATotalIsTheSumOfTheTimesOrMissing(string rows, string? total)
	{
		var block = rows.StartsWith("Note", StringComparison.Ordinal) ? $"%% @phase P\nloop\n{rows}\nend" : $"%% @phase P\n{rows}";

		Body(block + "\n").Words("stm-seq-phase-time").Should().Equal(total is null ? [] : [total]);
	}

	[VerifyTest]
	public void TheTimesStandInAColumnWithTheLongestMarked()
	{
		var picture = Draw(Checkout);

		var times = picture.Texts.Where(t => t.Name == "stm-seq-time").ToList();
		times.Select(t => t.Lines[0]).Should().Equal(["24 ms", "31 ms", "310 ms", "29 ms", "742 ms", "26 ms"]);
		times.Select(t => Math.Round(t.Right, 1)).Distinct().Should().HaveCount(1);
		times.Min(t => t.Left).Should().BeGreaterThan(picture.Cards.Max(c => c.Right));
		for (var i = 0; i < times.Count; i++)
		{
			var text = NotNull(picture.Lines[i].Text);
			((times[i].Top + times[i].Bottom) / 2).Should().BeInRange(text.Top, text.Bottom, text.ToString());
		}

		var words = picture.Texts.Where(t => t.Name == "stm-seq-time-word" && t.Left > times[0].Left - 10).ToList();
		words.Select(t => t.Lines[0]).Should().Equal(["Time", "longest"]);
		words[1].Top.Should().BeInRange(times[4].Bottom - 3, times[4].Bottom + 3);
	}

	[VerifyTest]
	public void NothingIsTheLongestWhenNothingIsShorterOrAPhaseHasNoTotal()
	{
		static List<string> Longest(string body) => [.. Body(body).Words("stm-seq-time-word").Where(w => w == "longest")];

		Longest("%% @took 1 s\nA->>B: 1\n").Should().BeEmpty();
		Longest("%% @phase P\n%% @took 1 s\nA->>B: 1\n%% @phase Q\n%% @took 1000 ms\nA->>B: 1\n").Should().BeEmpty();
		Longest("%% @phase P\n%% @took 1 s\nA->>B: 1\n%% @phase Q\n%% @took 2 s\nA->>B: 1\n").Should().HaveCount(2);
		Longest("%% @phase P\n%% @took 1 s\nA->>B: 1\n%% @phase Q\n%% @took 2 s\nA->>B: 1\n%% @phase R\nA->>B: 1\n").Should().HaveCount(1);
	}

	[VerifyTest]
	public void AWaitIsAHatchedStretchOfItsSenderAboveItsMessage()
	{
		var picture = Body("A->>+B: Ask\n%% @wait The shelf is empty\nB->>A: Later\n%% @wait One more day\nA->>B: Again\n");

		picture.Waits.Should().HaveCount(2);
		picture.Waits.Select(w => w.Middle).Should().Equal([picture.X("B"), picture.X("A")]);
		picture.Waits[0].Bottom.Should().BeInRange(picture.Lines[0].Y, picture.Lines[1].Y);
		picture.Waits[0].Top.Should().BeGreaterThan(picture.Lines[0].Y);
		picture.Words("stm-seq-wait-text").Should().Equal(["The shelf is empty", "One more day"]);
		picture.Root.Descendants().Count(e => (string?)e.Attribute("class") == "stm-tone-hatch").Should().Be(3);
		Legend(picture).Should().Equal(["Waiting"]);
	}

	[VerifyTest]
	public void AWaitInABlockStandsInItsFrame()
	{
		var picture = Body("loop Each\n%% @wait A long text of what it is that the sender waits for\nB->>A: Later\nend\nA->>B: Done\n");

		picture.Frames[0].Holds(picture.Waits[0]).Should().BeTrue("the stretch");
		picture.Frames[0].Holds(picture.Texts.Single(t => t.Name == "stm-seq-wait-text")).Should().BeTrue("the text");
	}

	[VerifyTest]
	public void AParticipantHasWhatItIsOnItsCard()
	{
		var picture = Body("%% @about Keeps the state.\nparticipant A@{ \"type\": \"database\" } as Store\n%% @about First\nparticipant B\n%% @about Last\nparticipant B\nA->>B: 1\n");

		picture.Words("stm-seq-about").Should().Equal(["Keeps the state.", "Last"]);
		picture.Card("A").Holds(picture.Text("Keeps the state.")).Should().BeTrue("the card");
		picture.Text("Keeps the state.").Top.Should().BeGreaterThanOrEqualTo(picture.Text("Database").Bottom - 4);
	}

	[VerifyTest]
	public void ANoteStandsBesideItsRow()
	{
		var picture = Body("A->>B: 1\n%% @note Late: The bus was full.\n%% @note Twice\nA->>B: 2\nA->>B: 3\n%% @note In the block\nloop Each\n%% @note On a note\nNote over A: n\nend\n");

		picture.Words("stm-seq-remark-heading").Should().Equal(["Late"]);
		picture.Words("stm-seq-remark").Should().Equal(["The bus was full.", "Twice", "In the block", "On a note"]);
		var heading = picture.Text("Late");
		heading.Top.Should().BeInRange(picture.Lines[0].Y, picture.Lines[1].Y);
		heading.Left.Should().BeGreaterThan(picture.Cards.Max(c => c.Right));
		picture.Text("In the block").Top.Should().BeGreaterThan(picture.Lines[2].Y);
		picture.Marks.Should().BeEmpty();

		// The notes of a row that the next row has none of take no room from it.
		var rows = picture.Lines.Select(l => l.Y).ToList();
		(rows[2] - rows[1]).Should().Be(rows[1] - rows[0]);
	}

	[VerifyTest]
	public void ANoteWithoutRoomIsANumberedMarkWithItsTextUnderThePicture()
	{
		const string Long = "The desk left the number of the card out, because the card was a new one, so the university could not tell who would pay for a lost book, and sent the form back on the same day with a letter.";
		var picture = Body($"%% @note The group\nbox Front\n%% @note The card\nparticipant A\nend\n%% @note {Long}\n%% @note Short\nA->>B: 1\n%% @note The made one\ncreate participant C\nB->>C: 2\n%% @note It works\nactivate A\n");

		picture.Words("stm-seq-remark").Should().Equal(["Short"]);
		string.Join('|', picture.Words("stm-frame-note").Select(w => w.Replace('|', ' '))).Replace("|", " ", StringComparison.Ordinal)
			.Should().Be($"The group The card It works {Long} The made one");
		var inPicture = picture.Marks.Take(picture.Marks.Count / 2).ToList();
		picture.Marks.Should().HaveCount(10);
		inPicture.Select(m => m.Id).ToHashSet().Should().HaveCount(5);
		Box("1").Top.Should().BeLessThan(picture.Card("A").Top);
		picture.Card("A").Holds(Box("2")).Should().BeTrue("the mark on the card");
		picture.Card("A").Holds(Box("3")).Should().BeTrue("the mark of the activation");
		picture.Card("C").Holds(Box("5")).Should().BeTrue("the mark of the created participant");

		SequencePicture.Box Box(string number) => picture.Marks.Where(m => m.Id == number).MinBy(m => m.Top)!;
	}

	[VerifyTest]
	public void ANoteAboutNothingThatIsDrawnStandsUnderThePicture()
	{
		var picture = Body("A->>B: 1\n%% @note Nobody\nactivate C\n%% @note Empty\nbox Nothing\nend\n");

		picture.Marks.Should().BeEmpty();
		picture.Words("stm-frame-note").Should().Equal(["Nobody", "Empty"]);
	}

	[VerifyTest]
	public void ARefusedAnnotationDrawsNothing()
	{
		var plain = Body("loop\nA->>B: 1\nend\n");
		var refused = Body("%% @took 1 s\nloop\n%% @phase P\n%% @took soon\n%% @about A\n%% @fail x\n%% @tok 1 s\nA->>B: 1\nend\n");

		refused.Root.ToString().Should().Be(plain.Root.ToString());
	}

	[VerifyTest]
	public void TheMermaidLookDrawsNoAnnotation()
	{
		var options = new RenderOptions { Look = "mermaid" };
		var plain = string.Join('\n', Checkout.Split('\n').Where(l => !l.TrimStart().StartsWith("%%", StringComparison.Ordinal)));
		Mermaid.Default.RenderSvg(Checkout, options).Should().Be(Mermaid.Default.RenderSvg(plain, options));
	}

	[VerifyTest]
	public void EveryLookAndThemeDrawsReadableColours()
	{
		var draws = new List<(string Name, Mermaid Host, string Source, string Background)>();
		foreach (var look in StmLook.All)
		{
			var enhanced = new EnhancedSequenceLook("enhanced-" + look.Name, look);
			draws.Add((look.Name, new Mermaid(new MermaidOptions { Look = enhanced.Name }, looks: [enhanced]), Checkout, look.Background));
		}

		foreach (var theme in new[] { "default", "dark", "forest", "neutral", "base" })
		{
			draws.Add((theme, Host, $"---\nconfig:\n  theme: {theme}\n---\n{Checkout}", theme == "dark" ? "#333" : "#fff"));
		}

		foreach (var (name, host, source, background) in draws)
		{
			var picture = Draw(source, host);
			var band = picture.Root.Descendants().First(e => (string?)e.Attribute("class") == "stm-seq-phase");
			var fill = SchemeColor.Mix(SchemeColor.FromKhroma((string)band.Attribute("fill")!), SchemeColor.FromKhroma(background), (double)band.Attribute("fill-opacity")!);
			foreach (var text in picture.Texts.Where(t => t.Name is "stm-seq-phase-name" or "stm-seq-phase-time" or "stm-seq-time" or "stm-seq-time-word" or "stm-seq-remark" or "stm-seq-wait-text"))
			{
				SchemeColor.Contrast(SchemeColor.FromKhroma(text.Fill), fill).Should().BeGreaterThanOrEqualTo(4.5, $"{text} in {name}");
			}

			foreach (var line in picture.Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-seq-line"))
			{
				SchemeColor.Contrast(SchemeColor.FromKhroma((string)line.Attribute("stroke")!), fill).Should().BeGreaterThanOrEqualTo(3, $"a line in {name}");
			}
		}
	}

	[VerifyTest]
	public void ATallDiagramOfManyPhasesDraws()
	{
		var source = new StringBuilder("%% @phase\nsequenceDiagram\n");
		for (var i = 1; i <= 12; i++)
		{
			source.Append(CultureInfo.InvariantCulture, $"%% @phase Phase {i} with a name that is longer than its column\n%% @took {i} s\nA->>B: {i}\n%% @took 1 s @retry @ok\nB->>C: Again\n%% @note Row {i}\nC-->>A: Back\n");
		}

		var picture = Draw(source.ToString());
		picture.Bands.Should().HaveCount(12);
		picture.Cards.Should().HaveCount(6);
		picture.Cards.Where(c => c.Id.Length == 0).All(c => c.Top > picture.Bands[^1].Bottom).Should().BeTrue("the repeated cards are under the bands");
		picture.Words("stm-seq-phase-time").Should().BeEmpty();
	}

	[VerifyTest]
	public void AnyDiagramWithAnnotationsDrawsWithItsTextsFree() =>
		SequenceGenerator.Document.Sample(
			document =>
			{
				foreach (var output in new[] { SvgOutput.Attributes, SvgOutput.Stylesheet })
				{
					var picture = new SequencePicture(Host.RenderSvg(document, new RenderOptions { Output = output }));
					var problems = picture.Problems();
					problems.AddRange(picture.BlockProblems(SequenceDb.From(document)));
					problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{Mermaid.Default.Write(document)}");
				}
			},
			iter: 300);

	/// <summary>The checks of the other tests find a part that is moved.</summary>
	[VerifyTest]
	[Row("stm-seq-wait", "y", 40, "is crossed by the line")]
	[Row("stm-seq-phase", "y", 60, "is over stm-seq-phase")]
	[Row("stm-seq-phase-name", "x", -30, "is past its box")]
	public void ThePictureReportsAPartThatIsMoved(string type, string name, double by, string problem)
	{
		var document = System.Xml.Linq.XDocument.Parse(Host.RenderSvg(Checkout));
		var part = document.Descendants().First(e => (string?)e.Attribute("class") == type);
		part.SetAttributeValue(name, ((double)part.Attribute(name)! + by).ToString(CultureInfo.InvariantCulture));

		string.Join('\n', new SequencePicture(document.ToString(System.Xml.Linq.SaveOptions.DisableFormatting)).Problems()).Should().Contain(problem);
	}
}
