using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of a sequence diagram with no annotation. Every diagram is drawn in both outputs, and
/// <see cref="SequencePicture.Problems"/> and <see cref="SequencePicture.BlockProblems"/> find no fault in either. The corpus runs in the conformance project.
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

	private const string Nested = """
		sequenceDiagram
		    Reader->>Shop: Order two books
		    loop Each book of the order
		        Shop->>Store: Is it here?
		        alt It is on the shelf
		            Store-->>Shop: Yes
		            loop Until the box is full
		                Shop->>Shop: Pack it
		            end
		        else It is sold out
		            Store-->>Shop: No
		            opt The reader agreed to wait
		                Shop->>Printer: Print one more
		            end
		        end
		        Shop->>Shop: Cross it off the list
		    end
		    Shop-->>Reader: The parcel
		""";

	private static readonly Mermaid Host = Mermaid.Default;

	/// <summary>Draws the diagram in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	private static SequencePicture Draw(string source, Mermaid? host = null)
	{
		host ??= Host;
		var picture = new SequencePicture(host.RenderSvg(source));
		var attributes = new SequencePicture(host.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes }));
		foreach (var drawn in new[] { picture, attributes })
		{
			var problems = drawn.Problems();
			problems.AddRange(drawn.BlockProblems(SequenceDb.From((SequenceDocument)host.Parse(source))));
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		}

		attributes.Texts.Select(t => t.ToString()).Should().Equal(picture.Texts.Select(t => t.ToString()).ToList());
		return picture;
	}

	private static string Configured(string config, string source) => $"---\nconfig:\n  {config}\n---\n{source}";

	[VerifyTest]
	[Row("")]
	[Row("---\nanimation: walk\n---\n")]
	public void TheDefaultIsTheEnhancedLayoutAndTheLookMermaidIsTheWayBack(string before)
	{
		var source = before + Order;
		var mermaid = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" });
		mermaid.Should().Contain("actor-top");
		mermaid.Should().NotContain("stm-seq-");

		var plain = Mermaid.Default.RenderSvg(source);
		plain.Should().Contain("stm-seq-card");
		plain.Should().NotContain("actor-top");
		Mermaid.Default.RenderSvg($"{before}%% @look mermaid\n{Order}").Should().Be(mermaid);
	}

	[VerifyTest]
	public void ZenUmlKeepsItsOwnLayoutInEveryLook() =>
		Mermaid.Default.RenderSvg("zenuml\n  A->B: hello").Should().NotContain("stm-seq-");

	[VerifyTest]
	[Row("loop Every day\n A->>B: 1\n end", "loop", "Every day")]
	[Row("opt If open\n A->>B: 1\n end", "opt", "If open")]
	[Row("break When closed\n A->>B: 1\n end", "break", "When closed")]
	[Row("alt Open\n A->>B: 1\n else Closed\n A->>B: 2\n else Moved\n A->>B: 3\n end", "alt,else,else", "Open,Closed,Moved")]
	[Row("par To B\n A->>B: 1\n and To A\n B->>A: 2\n end", "par,and", "To B,To A")]
	[Row("par_over Both\n A->>B: 1\n and Later\n B->>A: 2\n end", "par,and", "Both,Later")]
	[Row("critical Connect\n A->>B: 1\n option Timeout\n A->>A: 2\n end", "critical,option", "Connect,Timeout")]
	[Row("loop\n A->>B: 1\n end", "loop", "")]
	[Row("alt\n A->>B: 1\n else\n A->>B: 2\n end", "alt,else", "")]
	public void EachBlockHasItsWordsOnTabs(string block, string words, string titles)
	{
		var picture = Draw($"sequenceDiagram\n    A->>B: Before\n    {block}\n    B-->>A: After\n");

		picture.Frames.Should().HaveCount(1);
		picture.Words("stm-seq-block-word").Should().Equal([.. words.Split(',')]);
		picture.Words("stm-seq-block-title").Should().Equal([.. titles.Split(',', StringSplitOptions.RemoveEmptyEntries)]);
		picture.Tabs.Should().HaveCount(words.Split(',').Length);
		picture.Dividers.Should().HaveCount(picture.Tabs.Count - 1);
		picture.Tints.Should().HaveCount(picture.Tabs.Count / 2);
	}

	[VerifyTest]
	public void NestedBlocksStandInEachOtherAroundTheirMessages()
	{
		var picture = Draw(Nested);

		var (each, shelf, full, wait) = (picture.Frames[0], picture.Frames[1], picture.Frames[2], picture.Frames[3]);
		foreach (var (outer, inner) in new[] { (each, shelf), (shelf, full), (shelf, wait) })
		{
			outer.Holds(inner).Should().BeTrue($"{inner} in {outer}");
		}

		full.Touches(wait).Should().BeFalse("the two blocks in the branches of the alt");
		picture.Dividers.Single().Top.Should().BeInRange(full.Bottom, wait.Top);
		each.Left.Should().BeGreaterThan(picture.X("Reader"));
		var last = picture.Lines[^1];
		last.Y.Should().BeGreaterThan(each.Bottom);
	}

	[VerifyTest]
	public void BlocksNestToAnyDepth()
	{
		const int Depth = 12;
		var source = new StringBuilder("sequenceDiagram\n    Z->>A: Start\n");
		for (var i = 1; i <= Depth; i++)
		{
			source.Append(CultureInfo.InvariantCulture, $"    loop Level {i}\n");
		}

		source.Append("    A->>B: Deep\n");
		source.Insert(source.Length, "    end\n", Depth);
		var picture = Draw(source.Append("    B->>C: Done\n").ToString());

		picture.Frames.Should().HaveCount(Depth);
		picture.Frames[0].Left.Should().BeGreaterThan(picture.X("Z"));
		picture.Frames[0].Right.Should().BeLessThan(picture.X("C"));
	}

	[VerifyTest]
	public void ALongTitleWrapsInItsFrame()
	{
		const string Long = "Until every page of the application is signed by the person who sent it and by the office";
		foreach (var message in new[] { "A->>B: 1", "B->>B: 1", "C->>C: 1" })
		{
			var picture = Draw($"sequenceDiagram\n    participant A\n    participant B\n    participant C\n    alt {Long}\n        {message}\n    else {Long}<br/>or later\n        {message}\n    end\n");

			foreach (var title in picture.Texts.Where(t => t.Name == "stm-seq-block-title"))
			{
				title.Lines.Count.Should().BeGreaterThan(1, message);
				string.Join(' ', title.Lines).Should().Contain(Long, message);
			}

			(picture.Frames[0].Right - picture.Frames[0].Left).Should().BeLessThan(320, message);
		}

		var wide = Draw($"sequenceDiagram\n    participant A as {new string('a', 24)}\n    participant B as {new string('b', 24)}\n    participant C as {new string('c', 24)}\n    loop {Long[..60]}\n        A->>C: 1\n    end\n");
		wide.Words("stm-seq-block-title").Should().Equal([Long[..60].Trim()]);
	}

	[VerifyTest]
	public void ABlockReachesAroundNotesLoopsAndCards()
	{
		var picture = Draw("sequenceDiagram\n    participant A\n    participant B\n    loop Notes\n        Note left of A: At the left of the first\n        B->>B: A text at the right of the last one\n        Note over A,B: Over both\n    end\n    opt New\n        create participant C\n        B->>C: Start\n    end\n");

		picture.Frames[0].Holds(picture.Notes[0]).Should().BeTrue("the note at the left");
		picture.Frames[1].Holds(picture.Card("C")).Should().BeTrue("the created card");
		picture.Frames[1].Left.Should().BeGreaterThan(picture.X("A"));
	}

	[VerifyTest]
	public void AnActivationPassesABlockOrStartsInIt()
	{
		var passing = Draw("sequenceDiagram\n    A->>+B: Ask\n    loop Each\n        B->>C: Look\n    end\n    deactivate B\n    B-->>A: Answer\n");
		var (bar, frame) = (passing.Activations.Single(), passing.Frames.Single());
		bar.Top.Should().BeLessThan(frame.Top);
		bar.Bottom.Should().BeGreaterThan(frame.Bottom);

		var inside = Draw("sequenceDiagram\n    A->>B: Ask\n    loop Each\n        activate B\n        B->>C: Look\n        deactivate B\n    end\n");
		inside.Frames.Single().Holds(inside.Activations.Single()).Should().BeTrue("the activation in the block");
	}

	[VerifyTest]
	public void AnEmptyBlockDraws()
	{
		var picture = Draw("sequenceDiagram\n    A->>B: Hello\n    loop Nothing\n    end\n    alt\n    else Nor here\n    end\n    rect rgb(200, 220, 240)\n    end\n");

		picture.Frames.Should().HaveCount(2);
		picture.Areas.Should().HaveCount(1);
		Draw("sequenceDiagram\n    loop Nothing\n    end\n").Frames.Should().BeEmpty();
	}

	[VerifyTest]
	public void ARectIsAnAreaOfItsColourWithoutATab()
	{
		string[] Fills(string source) => [.. Draw(source).Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-seq-rect").Select(e => (string)e.Attribute("fill")!)];
		string Rect(string color) => $"sequenceDiagram\n    rect {color}\n        A->>B: Hello\n        rect {color}\n            B-->>A: Hello\n        end\n    end\n";

		Draw(Rect("rgb(200, 220, 240)")).Tabs.Should().BeEmpty();
		Fills(Rect("rgb(200, 220, 240)"))[0].Should().Be("#c8dcf0");
		foreach (var color in new[] { "rgb(200, 220, 240)", "rgb(0, 0, 90)", "rgba(0, 0, 255, 0.1)", "rgb(255, 255, 255)", "transparent", "" })
		{
			var fills = Fills(Rect(color));
			fills.Should().HaveCount(2, color);
			var text = SchemeColor.FromKhroma(Draw(Rect(color)).Texts.First(t => t.Name == "stm-seq-text").Fill);
			foreach (var fill in fills)
			{
				SchemeColor.Contrast(SchemeColor.FromKhroma(fill), text).Should().BeGreaterThanOrEqualTo(4.5, color);
			}

			fills[1].Should().NotBe(fills[0], color);
			fills[0].Should().NotBe("#ffffff", color);
		}
	}

	[VerifyTest]
	public void ATintOfABranchShowsTheGroupBehindIt()
	{
		var picture = Draw("sequenceDiagram\n    box rgb(200, 120, 240) Group\n    participant A\n    participant B\n    end\n    alt One\n        A->>B: 1\n    else Two\n        A->>B: 2\n    end\n");

		var tint = picture.Root.Descendants().Single(e => (string?)e.Attribute("class") == "stm-seq-branch");
		((double)tint.Attribute("fill-opacity")!).Should().BeLessThan(0.2);
		picture.Tints.Single().Top.Should().Be(picture.Dividers.Single().Top);
		picture.Tints.Single().Bottom.Should().Be(picture.Frames.Single().Bottom);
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
			var host = new Mermaid(new MermaidOptions { Look = look.Name });
			Draw(Order, host).Cards.Should().HaveCount(3, look.Name);
			Draw(Nested, host).Frames.Should().HaveCount(4, look.Name);
		}

		foreach (var theme in new[] { "dark", "forest", "neutral", "base" })
		{
			Draw(Configured($"theme: {theme}", Order)).Cards.Should().HaveCount(3, theme);
			Draw(Configured($"theme: {theme}", Nested)).Frames.Should().HaveCount(4, theme);
		}
	}

	[VerifyTest]
	[Row("Yellow", "#ffffcc")]
	[Row("Purple", "#e6cce6")]
	[Row("rgb(200,255,200)", "#ccffcc")]
	[Row("rgb(240,250,240)", "#f0faf0")]
	[Row("transparent", "#f2f2f2")]
	public void ABoxKeepsItsColourAsATint(string color, string tint)
	{
		var picture = Draw(Configured("theme: default", $"sequenceDiagram\n    box {color} Group\n    participant A\n    end\n    A->>B: Hello\n"));
		var (r, g, b) = Channels((string)picture.Root.Descendants().First(e => (string?)e.Attribute("class") == "stm-seq-group").Attribute("fill")!);
		var (wantR, wantG, wantB) = Channels(tint);

		r.Should().BeApproximately(wantR, 2, "red");
		g.Should().BeApproximately(wantG, 2, "green");
		b.Should().BeApproximately(wantB, 2, "blue");

		static (double R, double G, double B) Channels(string hex)
		{
			var color = SchemeColor.FromKhroma(hex);
			return (color.R, color.G, color.B);
		}
	}

	[VerifyTest]
	public void APaleYellowRectKeepsItsColour()
	{
		var picture = Draw(Configured("theme: default", "sequenceDiagram\n    rect rgb(255, 255, 230)\n    A->>B: Hello\n    end\n"));
		picture.Root.ToString().Should().Contain("#ffffe6");
	}

	[VerifyTest]
	public void AnEscapedTagIsText()
	{
		var picture = Draw("sequenceDiagram\n    participant A as One<br>two #lt;br#gt;\n    A->>B: #lt;b#gt; is bold #9829; #amp; <i>plain</i>\n");
		picture.Texts.SelectMany(t => t.Lines).ToList().Should().Contain("two <br>");
		string.Join(' ', picture.Texts.Single(t => t.Name == "stm-seq-text").Lines).Should().Be("<b> is bold ♥ & plain");
	}

	[VerifyTest]
	public void ASheenThatWouldHideTheNamesIsNotDrawn()
	{
		var studio = new RenderOptions { Look = "studio" };
		Mermaid.Default.RenderSvg(Order, studio).Should().Contain("class=\"stm-sheen\"");
		Mermaid.Default.RenderSvg(Configured("theme: dark", Order), studio).Should().NotContain("class=\"stm-sheen\"");
	}

	[VerifyTest]
	public void TextsAreReadableInADarkTheme()
	{
		var picture = Draw(Configured("theme: dark", "sequenceDiagram\n    autonumber\n    box rgb(240, 240, 120) Group\n    actor A\n    end\n    A->>B: Hello\n    Note over A: A note\n    rect rgb(200, 240, 200)\n    loop Again\n    B->>A: Hello\n    end\n    end\n"));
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
		Readable("stm-seq-text", Fill("stm-seq-rect"));
		Readable("stm-seq-block-word", Fill("stm-seq-tab"));
		Readable("stm-seq-block-title", Fill("stm-seq-tab"));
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

	/// <summary>The checks of the blocks find one that is moved or has another size.</summary>
	[VerifyTest]
	[Row("y", 40, "crosses the line")]
	[Row("x", -8, "touches stm-seq-frame")]
	[Row("height", -40, "is not in branch")]
	[Row("height", 60, "is in stm-seq-frame")]
	public void ThePictureReportsABlockThatIsMoved(string name, double by, string problem)
	{
		var document = System.Xml.Linq.XDocument.Parse(Host.RenderSvg(Nested));
		var frame = document.Descendants().Where(e => (string?)e.Attribute("class") == "stm-seq-frame").ElementAt(2);
		frame.SetAttributeValue(name, ((double)frame.Attribute(name)! + by).ToString(CultureInfo.InvariantCulture));
		var picture = new SequencePicture(document.ToString(System.Xml.Linq.SaveOptions.DisableFormatting));

		string.Join('\n', picture.Problems().Concat(picture.BlockProblems(SequenceDb.From((SequenceDocument)Host.Parse(Nested))))).Should().Contain(problem);
	}
}
