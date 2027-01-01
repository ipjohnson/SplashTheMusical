using System.Globalization;
using System.Text;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of a sequence diagram with no annotation and no block. Every diagram is drawn in both outputs, and
/// <see cref="SequencePicture.Problems"/> finds no fault in either. The corpus runs in the conformance project.
/// </summary>
public class SequenceEnhancedTests
{
	private const string Order = """
		sequenceDiagram
		    actor Reader
		    participant Shop
		    participant Store
		    Reader->>+Shop: Find a book
		    Shop->>+Store: Titles with tides
		    Store-->>-Shop: 3 titles
		    Shop-->>-Reader: The results
		""";

	private static readonly Mermaid Host = new(
		new MermaidOptions { Look = EnhancedSequenceLook.Instance.Name },
		looks: [EnhancedSequenceLook.Instance]);

	/// <summary>Draws the diagram in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	private static SequencePicture Draw(string source, Mermaid? host = null)
	{
		host ??= Host;
		var picture = new SequencePicture(host.RenderSvg(source));
		var attributes = new SequencePicture(host.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }));
		foreach (var drawn in new[] { picture, attributes })
		{
			var problems = drawn.Problems();
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		}

		attributes.Texts.Select(t => t.ToString()).Should().Equal(picture.Texts.Select(t => t.ToString()).ToList());
		return picture;
	}

	private static string Configured(string config, string source) => $"---\nconfig:\n  {config}\n---\n{source}";

	[VerifyTest]
	public void TheEnhancedLayoutIsOffUntilALookTurnsItOn()
	{
		var mermaid = Mermaid.Default.RenderSvg(Order, new RenderOptions { Look = "mermaid" });
		mermaid.Should().NotContain("stm-seq-");
		Mermaid.Default.RenderSvg(Order).Should().NotContain("stm-seq-");

		Host.RenderSvg(Order).Should().Contain("stm-seq-card");
	}

	[VerifyTest]
	[Row("loop Every day\n        A->>B: Hello\n    end")]
	[Row("alt Open\n        A->>B: Hello\n    else Closed\n        A->>B: Later\n    end")]
	[Row("rect rgb(200, 220, 240)\n        A->>B: Hello\n    end")]
	public void ASourceWithABlockDrawsInMermaidsLayout(string block)
	{
		var source = $"sequenceDiagram\n    A->>B: Before\n    {block}\n";
		Host.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" }));
	}

	[VerifyTest]
	public void EachParticipantHasACardOverItsLifelineAndEachMessageARow()
	{
		var picture = Draw(Order);

		picture.Cards.Select(c => c.Id).Should().Equal(["Reader", "Shop", "Store"]);
		picture.Lifelines.Select(l => l.Left).Should().Equal(new[] { "Reader", "Shop", "Store" }.Select(picture.X).ToList());
		picture.Words("stm-seq-text").Should().Equal(["Find a book", "Titles with tides", "3 titles", "The results"]);
		picture.Lines.Select(l => l.Dashed).Should().Equal([false, false, true, true]);
		for (var i = 0; i < picture.Lines.Count; i++)
		{
			var (line, text) = (picture.Lines[i], picture.Texts.Where(t => t.Name == "stm-seq-text").ElementAt(i));
			text.Bottom.Should().BeLessThan(line.Y, text.ToString());
			if (i > 0)
			{
				text.Top.Should().BeGreaterThan(picture.Lines[i - 1].Y, text.ToString());
			}
		}
	}

	[VerifyTest]
	public void EachTypeOfParticipantHasItsSignAndItsWord()
	{
		var source = new StringBuilder("sequenceDiagram\n    participant P\n    actor Q\n");
		var types = new[] { "boundary", "control", "entity", "database", "collections", "queue" };
		foreach (var type in types)
		{
			source.Append("    participant ").Append(type[..3]).Append("@{ \"type\": \"").Append(type).Append("\" }\n");
		}

		var picture = Draw(source.Append("    P->>que: Hello\n").ToString());

		picture.Words("stm-seq-kind").Should().Equal(["Actor", "Boundary", "Control", "Entity", "Database", "Collections", "Queue"]);
		picture.Signs.Should().HaveCount(7);
		foreach (var (sign, card) in picture.Signs.Zip(picture.Cards.Skip(1)))
		{
			card.Holds(sign).Should().BeTrue($"{sign} in {card}");
		}
	}

	[VerifyTest]
	public void AColumnIsAsWideAsItsTextsNeed()
	{
		var narrow = Draw("sequenceDiagram\n    A->>B: Hi\n    B->>C: Hi\n");
		var wide = Draw("sequenceDiagram\n    A->>B: Hi\n    B->>C: The results of the search\n");

		(wide.X("B") - wide.X("A")).Should().Be(narrow.X("B") - narrow.X("A"));
		(wide.X("C") - wide.X("B")).Should().BeGreaterThan(narrow.X("C") - narrow.X("B"));
	}

	[VerifyTest]
	public void ALongTextWrapsAndALineBreakStays()
	{
		const string Long = "Read the application and check that every page of it is signed by the person who sent it";
		var picture = Draw($"sequenceDiagram\n    participant A as The office that receives every application\n    A->>B: {Long}\n    B-->>A: One<br/>two<br>three\n    Note right of B: {Long}\n");

		var message = picture.Texts.First(t => t.Name == "stm-seq-text");
		string.Join(' ', message.Lines).Should().Be(Long);
		message.Lines.Count.Should().BeGreaterThan(2);
		(picture.X("B") - picture.X("A")).Should().BeLessThan(260);
		picture.Words("stm-seq-text")[1].Should().Be("One|two|three");
		string.Join(' ', picture.Texts.Single(t => t.Name == "stm-seq-note-text").Lines).Should().Be(Long);
		picture.Texts.First(t => t.Name == "stm-seq-name").Lines.Count.Should().Be(2);
	}

	[VerifyTest]
	public void AMessagePastALifelineHasItsTextInAGapOrCutsTheLifeline()
	{
		var gap = Draw("sequenceDiagram\n    A->>B: Hi\n    B->>C: Hi\n    A->>C: Hi\n");
		gap.Lifelines.Should().HaveCount(3);

		var cut = Draw("sequenceDiagram\n    A->>B: Hi\n    B->>C: Hi\n    A->>C: The results of the whole search\n");
		cut.Lifelines.Where(l => l.Left == cut.X("B")).Should().HaveCount(2);
		cut.Width.Should().BeInRange(gap.Width, gap.Width + 60);
	}

	[VerifyTest]
	public void AnActivationStartsAtTheLineOfItsMessageAndEndsAtTheLastOne()
	{
		var picture = Draw(Order);

		picture.Activations.Should().HaveCount(2);
		var (shop, store) = (picture.Activations[0], picture.Activations[1]);
		(shop.Top, shop.Bottom).Should().Be((picture.Lines[0].Y, picture.Lines[3].Y));
		(store.Top, store.Bottom).Should().Be((picture.Lines[1].Y, picture.Lines[2].Y));
		shop.Middle.Should().Be(picture.X("Shop"));
		picture.Lines[1].Points[0].X.Should().Be(shop.Right);
	}

	[VerifyTest]
	public void NestedActivationsStandBesideEachOther()
	{
		var picture = Draw("sequenceDiagram\n    A->>+B: One\n    A->>+B: Two\n    B-->>-A: Two done\n    B-->>-A: One done\n");

		var (outer, inner) = (picture.Activations.MinBy(b => b.Top)!, picture.Activations.MaxBy(b => b.Top)!);
		inner.Left.Should().BeGreaterThan(outer.Left);
		inner.Bottom.Should().BeLessThan(outer.Bottom);
	}

	[VerifyTest]
	public void AnActivationThatNothingEndsRunsToTheLifelinesEnd()
	{
		var picture = Draw("sequenceDiagram\n    A->>+B: One\n    A->>B: Two\n");

		picture.Activations.Single().Bottom.Should().Be(picture.Lifelines.Where(l => l.Left == picture.X("B")).Max(l => l.Bottom));
	}

	[VerifyTest]
	public void AnActivateStatementBeforeEveryMessageAndOneOfAnUnknownIdDraw()
	{
		Draw("sequenceDiagram\n    participant A\n    activate A\n    A->>B: One\n    deactivate A\n").Activations.Should().HaveCount(1);
		Draw("sequenceDiagram\n    A->>B: One\n    activate C\n").Activations.Should().BeEmpty();
	}

	[VerifyTest]
	public void AMessageToItsSenderLoopsBesideItsText()
	{
		var picture = Draw("sequenceDiagram\n    A->>+B: Ask\n    B->>B: Look it up in the list of every title\n    B-->>-A: Answer\n    B->>C: Tell\n");

		var loop = picture.Lines[1];
		var text = picture.Texts.Where(t => t.Name == "stm-seq-text").ElementAt(1);
		loop.Points[0].X.Should().Be(picture.Activations.Single().Right);
		loop.Box.Bottom.Should().BeGreaterThan(loop.Box.Top);
		text.Left.Should().BeGreaterThan(loop.Box.Right);
		text.Right.Should().BeLessThan(picture.X("C"));
	}

	[VerifyTest]
	[Row("->", false, 0)]
	[Row("-->", true, 0)]
	[Row("->>", false, 1)]
	[Row("-->>", true, 1)]
	[Row("<<->>", false, 2)]
	[Row("<<-->>", true, 2)]
	[Row("-x", false, 1)]
	[Row("--x", true, 1)]
	[Row("-)", false, 1)]
	[Row("--)", true, 1)]
	[Row("-|\\", false, 1)]
	[Row("--|\\", true, 1)]
	[Row("-|/", false, 1)]
	[Row("--|/", true, 1)]
	[Row("-\\\\", false, 1)]
	[Row("--\\\\", true, 1)]
	[Row("-//", false, 1)]
	[Row("--//", true, 1)]
	[Row("/|-", false, 1)]
	[Row("/|--", true, 1)]
	[Row("\\|-", false, 1)]
	[Row("\\|--", true, 1)]
	[Row("//-", false, 1)]
	[Row("//--", true, 1)]
	[Row("\\\\-", false, 1)]
	[Row("\\\\--", true, 1)]
	public void EveryArrowHasItsLineAndItsHeads(string arrow, bool dashed, int heads)
	{
		var picture = Draw($"sequenceDiagram\n    A{arrow}B: There\n    B{arrow}A: Back\n    A{arrow}A: Self\n");

		picture.Lines.Should().HaveCount(3);
		picture.Lines.All(l => l.Dashed == dashed).Should().BeTrue(arrow);
		picture.Heads.Should().HaveCount(3 * heads);

		// The head of the first message is at the receiver, and a reversed one at the sender.
		var left = picture.Lines.First().Box.Left;
		var reversed = arrow[0] is '/' or '\\';
		foreach (var head in picture.Heads.Take(heads).Skip(heads - 1))
		{
			(Math.Abs(head.Left - left) < 10).Should().Be(reversed, arrow);
		}
	}

	[VerifyTest]
	public void ACentralConnectionHasACircleOnItsLifeline()
	{
		var picture = Draw("sequenceDiagram\n    A->>()B: To\n    A()->>B: From\n    A()->>()B: Both\n");

		picture.Circles.Select(c => c.Middle).Should().Equal([picture.X("B"), picture.X("A"), picture.X("A"), picture.X("B")]);
		picture.Activations.Should().BeEmpty();
	}

	[VerifyTest]
	public void NumbersStandBeforeTheTextsOfTheirMessages()
	{
		var picture = Draw("sequenceDiagram\n    autonumber 10 5\n    A->>B: One\n    B->>B: Two\n    Note over A: No number\n    autonumber off\n    B-->>A: Three\n    autonumber\n    A->>B: Four<br/>and a longer line\n");

		picture.Words("stm-seq-number").Should().Equal(["10", "15", "25"]);
		picture.Pills.Should().HaveCount(3);
		foreach (var (pill, words) in picture.Pills.Zip(["One", "Two", "Four and a longer line"]))
		{
			var text = picture.Text(words).Rows[0];
			(text.Left - pill.Right).Should().BeInRange(0, 8, words);
			((pill.Top + pill.Bottom) / 2).Should().BeInRange(text.Top, text.Bottom, words);
		}
	}

	[VerifyTest]
	public void TheConfigShowsNumbersWithoutAStatement() =>
		Draw(Configured("sequence:\n    showSequenceNumbers: true", Order)).Words("stm-seq-number").Should().Equal(["1", "2", "3", "4"]);

	[VerifyTest]
	public void NotesStandBesideAndOverTheirParticipants()
	{
		var picture = Draw("sequenceDiagram\n    participant A\n    participant B\n    participant C\n    Note left of B: At the left\n    Note right of B: At the right\n    Note over B: Over one\n    Note over A,C: Over three\n");

		var (a, b, c) = (picture.X("A"), picture.X("B"), picture.X("C"));
		var (left, right, one, three) = (picture.Notes[0], picture.Notes[1], picture.Notes[2], picture.Notes[3]);
		left.Right.Should().BeLessThan(b);
		left.Left.Should().BeGreaterThan(a);
		right.Left.Should().BeGreaterThan(b);
		right.Right.Should().BeLessThan(c);
		one.Middle.Should().Be(b);
		three.Left.Should().BeLessThan(a);
		three.Right.Should().BeGreaterThan(c);
	}

	[VerifyTest]
	public void GroupsHoldTheirParticipants()
	{
		var picture = Draw("sequenceDiagram\n    box rgb(200, 220, 240) Front of the shop\n    participant A\n    participant B\n    end\n    box\n    participant C\n    end\n    participant D\n    A->>D: Hello\n");

		picture.Groups.Should().HaveCount(2);
		picture.Words("stm-seq-group-title").Should().Equal(["Front of the shop"]);
		picture.Groups[0].Holds(picture.Card("A")).Should().BeTrue("A");
		picture.Groups[0].Holds(picture.Card("B")).Should().BeTrue("B");
		picture.Groups[1].Holds(picture.Card("C")).Should().BeTrue("C");
		picture.Groups.Any(g => g.Meets(picture.Card("D"))).Should().BeFalse("D");
		picture.Groups[0].Meets(picture.Groups[1]).Should().BeFalse("the groups");
	}

	[VerifyTest]
	public void ACreatedParticipantStandsAtItsMessageAndADestroyedOneEndsInACross()
	{
		var picture = Draw("sequenceDiagram\n    A->>B: One\n    create participant C\n    B->>C: Start\n    C-->>B: Done\n    destroy C\n    B-xC: Stop\n    B->>A: Two\n");

		var (card, start, stop) = (picture.Card("C"), picture.Lines[1], picture.Lines[3]);
		card.Top.Should().BeGreaterThan(picture.Lines[0].Y);
		((card.Top + card.Bottom) / 2).Should().Be(start.Y);
		start.Points[0].X.Should().BeLessThan(card.Left);
		var end = picture.LifeEnds.Single();
		end.Middle.Should().Be(picture.X("C"));
		end.Top.Should().BeGreaterThan(stop.Y);
		end.Bottom.Should().BeLessThan(picture.Lines[4].Y + 20);
		picture.Lifelines.Where(l => l.Left == picture.X("C")).Max(l => l.Bottom).Should().BeLessThan(picture.Lifelines.Max(l => l.Bottom));
	}

	[VerifyTest]
	public void LinksAreNamedOnTheCard()
	{
		var picture = Draw("sequenceDiagram\n    participant A\n    participant B\n    links A: {\"Handbook\": \"https://example.com/h\", \"Rota\": \"https://example.com/r\"}\n    link B: Wiki @ https://example.com/w\n    A->>B: Hello\n");

		picture.Words("stm-seq-links").Should().Equal(["Links: Handbook, Rota", "Links: Wiki"]);
	}

	[VerifyTest]
	public void FifteenParticipantsStayReadable()
	{
		var source = new StringBuilder("sequenceDiagram\n");
		for (var i = 1; i <= 15; i++)
		{
			source.Append(CultureInfo.InvariantCulture, $"    participant P{i} as Service {i}\n");
		}

		for (var i = 1; i < 15; i++)
		{
			source.Append(CultureInfo.InvariantCulture, $"    P{i}->>+P{i + 1}: Ask service {i + 1}\n");
		}

		source.Append("    P15-->>P1: The answer of the last service to the first one\n    Note over P1,P15: Every service has answered\n");
		var picture = Draw(source.ToString());

		var cards = picture.Cards.Where(c => c.Id.Length > 0).ToList();
		cards.Should().HaveCount(15);
		for (var i = 1; i < cards.Count; i++)
		{
			(cards[i].Left - cards[i - 1].Right).Should().BeGreaterThanOrEqualTo(18, cards[i].Id);
		}

		// A column has the room of its own texts, and the long text wraps in the room between two activations.
		picture.Width.Should().BeLessThan(15 * 150);
	}

	[VerifyTest]
	public void ATallDiagramRepeatsItsCardsUnderTheRows()
	{
		var source = new StringBuilder("sequenceDiagram\n    participant A\n    participant B\n");
		source.Insert(source.Length, "    A->>B: Again\n", 40);
		var picture = Draw(source.ToString());
		picture.Cards.Where(c => c.Id.Length > 0).Select(c => c.Id).Should().Equal(["A", "B"]);
		var repeated = picture.Cards.Where(c => c.Id.Length == 0).ToList();
		repeated.Select(c => c.Middle).Should().Equal([picture.X("A"), picture.X("B")]);
		repeated.All(c => c.Top > picture.Lines[^1].Y).Should().BeTrue("the repeated cards are under the rows");

		Draw(Configured("sequence:\n    mirrorActors: false", source.ToString())).Cards.Should().HaveCount(2);
		Draw(Order).Cards.Should().HaveCount(3);
	}

	[VerifyTest]
	public void AnUnusedParticipantIsHiddenWhenTheConfigSaysSo()
	{
		const string Source = "sequenceDiagram\n    participant A\n    participant Idle\n    participant B\n    A->>B: Hello\n";

		Draw(Source).Cards.Should().HaveCount(3);
		Draw(Configured("sequence:\n    hideUnusedParticipants: true", Source)).Cards.Select(c => c.Id).Should().Equal(["A", "B"]);
	}

	[VerifyTest]
	public void TheConfigsAlignmentsMoveTheTexts()
	{
		const string Source = "sequenceDiagram\n    autonumber\n    A->>B: A text that makes the column wide\n    B->>A: Short\n    Note over A,B: Short note\n";
		(double Message, double Note) Left(string align)
		{
			var picture = Draw(Configured($"sequence:\n    messageAlign: {align}\n    noteAlign: {align}", Source));
			return (picture.Text("Short").Left, picture.Text("Short note").Left);
		}

		var (left, center, right) = (Left("left"), Left("center"), Left("right"));
		left.Message.Should().BeLessThan(center.Message);
		center.Message.Should().BeLessThan(right.Message);
		left.Note.Should().BeLessThan(center.Note);
		center.Note.Should().BeLessThan(right.Note);
	}

	[VerifyTest]
	public void TheFrameHasTheTitleAndTheWordsOfTheComments()
	{
		var picture = Draw("%% @subtitle From the cart to the door\n%% @note The times are in UTC.\nsequenceDiagram\n    title The order\n    A->>B: Hello\n");

		picture.Text("The order").Top.Should().BeLessThan(picture.Card("A").Top);
		picture.Text("From the cart to the door").Top.Should().BeLessThan(picture.Card("A").Top);
		picture.Text("The times are in UTC.").Top.Should().BeGreaterThan(picture.Lines[0].Y);
	}

	[VerifyTest]
	public void AFixedSizeIsWrittenWhenTheConfigTurnsTheWidthOff()
	{
		var picture = Draw(Configured("sequence:\n    useMaxWidth: false", Order));
		((string?)picture.Root.Attribute("width")).Should().Be(picture.Width.ToString(CultureInfo.InvariantCulture));
		((string?)picture.Root.Attribute("height")).Should().Be(picture.Height.ToString(CultureInfo.InvariantCulture));
		Draw(Order).Root.Attribute("height").Should().BeNull();
	}

	[VerifyTest]
	public void ADiagramWithNoParticipantAndOneWithNoMessageDraw()
	{
		Draw("sequenceDiagram\n").Cards.Should().BeEmpty();
		Draw("sequenceDiagram\n    title Nothing yet\n").Words("stm-seq-name").Should().BeEmpty();
		Draw("sequenceDiagram\n    participant A\n").Cards.Should().HaveCount(1);
	}

	[VerifyTest]
	public void EveryLookAndThemeDraws()
	{
		foreach (var look in StmLook.All)
		{
			var enhanced = new EnhancedSequenceLook("enhanced-" + look.Name, look);
			var host = new Mermaid(new MermaidOptions { Look = enhanced.Name }, looks: [enhanced]);
			Draw(Order, host).Cards.Should().HaveCount(3, look.Name);
		}

		foreach (var theme in new[] { "dark", "forest", "neutral", "base" })
		{
			Draw(Configured($"theme: {theme}", Order)).Cards.Should().HaveCount(3, theme);
		}
	}

	[VerifyTest]
	public void TextsAreReadableInADarkTheme()
	{
		var picture = Draw(Configured("theme: dark", "sequenceDiagram\n    autonumber\n    box rgb(240, 240, 120) Group\n    actor A\n    end\n    A->>B: Hello\n    Note over A: A note\n"));
		string Fill(string type) => (string)picture.Root.Descendants().First(e => (string?)e.Attribute("class") == type).Attribute("fill")!;
		void Readable(string text, string behind) =>
			SchemeColor.Contrast(SchemeColor.FromKhroma(picture.Texts.First(t => t.Name == text).Fill), SchemeColor.FromKhroma(behind)).Should().BeGreaterThanOrEqualTo(4.5, text);

		Readable("stm-seq-text", "#333");
		Readable("stm-seq-text", Fill("stm-seq-group"));
		Readable("stm-seq-number", Fill("stm-seq-group"));
		Readable("stm-seq-group-title", Fill("stm-seq-group"));
		Readable("stm-seq-name", Fill("stm-seq-card"));
		Readable("stm-seq-kind", Fill("stm-seq-card"));
		Readable("stm-seq-note-text", Fill("stm-seq-note"));
	}

	[VerifyTest]
	public void AnAnimatedSourceStillDraws()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var rendered = Host.Render("---\nanimation: auto\n---\n" + Order, new RenderOptions { Output = output });
			new SequencePicture(rendered.Svg).Lines.Should().HaveCount(4);
		}
	}

	[VerifyTest]
	public void ACancelledRenderStops()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();
		Throws<OperationCanceledException>(() => Host.RenderSvg(Order, null, source.Token));
	}

	/// <summary>The check of the other tests and of the corpus finds a text that is moved.</summary>
	[VerifyTest]
	[Row("Find a book", 0, 8, "crossed by the line")]
	[Row("Titles with tides", -60, 0, "is over stm-seq-activation")]
	[Row("3 titles", 0, -36, "is over \"3 titles\"")]
	[Row("The results", -60, 0, "crossed by stm-seq-lifeline")]
	[Row("The results", 0, 200, "is cut at")]
	[Row("Shop", 0, 60, "is past its box")]
	public void ThePictureReportsATextThatIsMoved(string words, double right, double down, string problem)
	{
		var document = System.Xml.Linq.XDocument.Parse(Host.RenderSvg(Order));
		var text = document.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == words);
		foreach (var (name, by) in new[] { ("x", right), ("y", down) })
		{
			text.SetAttributeValue(name, ((double)text.Attribute(name)! + by).ToString(CultureInfo.InvariantCulture));
		}

		string.Join('\n', new SequencePicture(document.ToString(System.Xml.Linq.SaveOptions.DisableFormatting)).Problems()).Should().Contain(problem);
	}
}
