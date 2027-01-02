using System.Xml.Linq;
using SplashTheMusical.Looks;
using Box = SplashTheMusical.Tests.Diagrams.SequencePicture.Box;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The numbered marks of the notes in the types of <see cref="NestedNoteParts"/>: where each stands, its text under the
/// picture, and that the picture is the one without notes. Every diagram is drawn in both outputs, and
/// <see cref="MarkedPicture.Problems"/> finds no fault.
/// </summary>
public class NestedMarkTests
{
	// Half of a mark and half a line around an edge.
	private const double Near = 1.5;

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static MarkedPicture Draw(string source, int count, RenderOptions? options = null)
	{
		var picture = new MarkedPicture(Mermaid.Default.RenderSvg(source, (options ?? Attributes) with { Output = SvgOutput.Attributes }));
		var problems = picture.Problems(count);
		problems.Should().BeEmpty($"{source}\n{string.Join('\n', problems)}");
		var styled = Mermaid.Default.RenderSvg(source, (options ?? Attributes) with { Output = SvgOutput.Stylesheet });
		styled.Split("class=\"stm-mark\"").Should().HaveCount((2 * count) + 1, "a number in the picture and one under it");
		return picture;
	}

	private static (double X, double Y) Middle(Box box) => ((box.Left + box.Right) / 2, (box.Top + box.Bottom) / 2);

	private static double Number(XElement element, string name) => double.Parse((string?)element.Attribute(name) ?? "0", System.Globalization.CultureInfo.InvariantCulture);

	/// <summary>How many notes of the source have a number: every one that is not of the whole diagram.</summary>
	private static int Count(string source) => source.Split("%% @note").Length - 2;

	private static string Under(MarkedPicture picture) => string.Join('\n', picture.Notes.OrderBy(n => n.Number).Select(n => $"{n.Number} {n.Heading}: {n.Text}"));

	/// <summary>The box of the smallest rectangle around the text that is no larger part of the picture.</summary>
	private static Box Around(MarkedPicture picture, string text)
	{
		var label = picture.Texts.First(t => t.Id == text);
		return picture.Rects().Where(r => r.Holds(label)).MinBy(r => (r.Right - r.Left) * (r.Bottom - r.Top))!;
	}

	[VerifyTest]
	[RowSource(nameof(NestedNoteSources.Types), MemberType = typeof(NestedNoteSources))]
	public void AReaderSeesANumberAtEachPartAndItsTextUnderThePicture(string type)
	{
		var source = NestedNoteSources.Of(type);

		// Nothing draws an entity of an event model, so a note on one has no number.
		var picture = Draw(source, Count(source) - (type == "eventmodeling" ? 1 : 0));

		VerifyEquivalent(picture.Notes.Select(n => $"{n.Heading}: {n.Text}").ToHashSet(), new HashSet<string>(type switch
		{
			"kanban" =>
				["To do: Nothing here has a baker yet", "Order flour: Ask the mill first", "Twelve sacks: no more", "Rye loaf: The oven is full at six", "Clean the oven: Done twice a week"],
			"mindmap" =>
				["Loaf: A loaf needs a day", "Flour: Grown within ten miles", "Wheat: Milled on Tuesdays", "Warm: Never above 30 degrees", "Starter: Fed each morning", "Older: than the shop"],
			"treeView" =>
				["recipes: Every recipe of the shop", "rye.md: Kept cold", "spelt.md: From the last baker", "Nobody: can read it"],
			"ishikawa" =>
				["Loaves too flat: Five loaves of the last forty", "Oven: Checked with a second scale", "Runs cold: The thermometer is old", "Too little protein: Since the new mill", "Less: than twelve percent"],
			"eventmodeling" =>
				["OrderForm: The customer picks the loaf", "Order: Kept for a year", "Read: by the till", "Order: The fields of the form", "PlaceOrder: Asked at the till", "PlaceOrder: The rule of the shop"],
			_ =>
				new List<string>
				{
					"Customer: Pays when the loaf is ready", "Shop: The front room", "Till: Open from six", "order(loaf): Most orders come before eight", "Alt: none left: Skipped when one is left",
					"bake(): Forty minutes", "Longer: on Monday", "loaf: Still warm", "closed: The shop closes here",
				},
		}));
	}

	/// <summary>The picture with its marks taken out is the one without notes.</summary>
	[VerifyTest]
	[RowSource(nameof(NestedNoteSources.Types), MemberType = typeof(NestedNoteSources))]
	public void ANoteMovesNothing(string type)
	{
		var with = new MarkedPicture(Mermaid.Default.RenderSvg(NestedNoteSources.Of(type), Attributes));
		var without = new MarkedPicture(Mermaid.Default.RenderSvg("%% @note The whole\n" + NestedNoteSources.Plain(type), Attributes));

		with.Marks.Should().NotBeEmpty();
		without.Marks.Should().BeEmpty();
		with.Drawn().Should().Be(without.Drawn());
	}

	[VerifyTest]
	[Row("kanban", "Rye loaf", "The oven is full at six")]
	[Row("kanban", "To do", "Nothing here has a baker yet")]
	[Row("ishikawa", "Oven", "Checked with a second scale")]
	[Row("eventmodeling", "OrderForm", "The customer picks the loaf")]
	[Row("zenuml", "Customer", "Pays when the loaf is ready")]
	public void TheNumberStandsOnTheCornerOfThePart(string type, string text, string note)
	{
		var picture = Draw(NestedNoteSources.Of(type), Count(NestedNoteSources.Of(type)) - (type == "eventmodeling" ? 1 : 0));
		var part = Around(picture, text);
		var mark = Middle(picture[picture.NumberOf(note)]);

		mark.X.Should().BeInRange(part.Right - 12, part.Right + Near);
		mark.Y.Should().BeInRange(part.Top - Near, part.Top + 12);
	}

	[VerifyTest]
	[Row("mindmap\n  %% @note N\n  root((Loaf))\n    A\n    B\n", "Loaf")]
	[Row("mindmap\n  root\n    %% @note N\n    ((Fed each day))\n    B\n", "Fed each day")]
	public void TheNumberOfARoundNodeStandsOnItsOutline(string source, string label)
	{
		var picture = Draw(source, 1);
		var circle = picture.Root.Descendants().Single(e => e.Name.LocalName == "circle" && e.Ancestors().All(a => a.Name.LocalName != "defs") && Number(e, "r") > 10);
		var middle = Middle(picture.Texts.Single(t => t.Id == label));
		var mark = Middle(picture[1]);

		var distance = Math.Sqrt(Math.Pow(mark.X - middle.X, 2) + Math.Pow(mark.Y - middle.Y, 2));
		distance.Should().BeInRange(Number(circle, "r") - 3, Number(circle, "r") + 3);
		mark.X.Should().BeGreaterThan(middle.X);
		mark.Y.Should().BeLessThan(middle.Y);
	}

	[VerifyTest]
	public void TheNumberOfARowStandsAfterItsNameOnItsLine()
	{
		var picture = Draw("treeView-beta\n%% @note N\nrecipes/\n    %% @note M\n    rye.md\n    wheat.md ## The one that sells most\n", 2);

		foreach (var (text, note) in new[] { ("recipes", "N"), ("rye.md", "M") })
		{
			var name = picture.Texts.Single(t => t.Id.TrimEnd('/') == text);
			var mark = picture[picture.NumberOf(note)];
			mark.Left.Should().BeInRange(name.Right, name.Right + 20);
			Middle(mark).Y.Should().BeInRange(name.Top, name.Bottom);
		}
	}

	[VerifyTest]
	public void TwoCardsWithOneTitleHaveTheirOwnNumbers()
	{
		var picture = Draw("kanban\n  a[Left]\n    %% @note One\n    [Same]\n    %% @note Two\n    [Same]\n  b[Right]\n    %% @note Three\n    [Same]\n", 3);
		var cards = picture.Texts.Where(t => t.Id == "Same").ToList();

		cards.Should().HaveCount(3);
		foreach (var (card, note) in cards.Zip(["One", "Two", "Three"]))
		{
			Math.Abs(Middle(picture[picture.NumberOf(note)]).Y - Middle(card).Y).Should().BeLessThan(40, note);
		}

		Middle(picture[picture.NumberOf("Three")]).X.Should().BeGreaterThan(cards[1].Right);
		Under(picture).Should().Be("1 Same: One\n2 Same: Three\n3 Same: Two", "the cards of one row are numbered from left to right");
	}

	[VerifyTest]
	[Row("kanban\n  %% @note N\n  a[\"`The **big** one`\"]\n", "The big one")]
	[Row("kanban\n  a\n    %% @note N\n    b@{ label: 'Written below' }\n", "Written below")]
	[Row("mindmap\n  %% @note N\n  [\"`The **big** one`\"]\n", "The big one")]
	[Row("ishikawa-beta\n  A\n    %% @note N\n    Cause #35;1\n", "Cause #1")]
	[Row("treeView-beta\n  %% @note N\n  \"my file.md\" ## text\n", "my file.md")]
	[Row("treeView-beta\n  %% @note N\n  \"file #35;1\"\n", "file #1")]
	[Row("kanban\n  %% @note N\n  a[#quot;B#quot; & c]\n", "\"B\" & c")]
	[Row("mindmap\n  %% @note N\n  a[#quot;B#quot; & c]\n", "\"B\" & c")]
	[Row("eventmodeling\n  %% @note N\n  tf 01 evt Shop.Order\n", "Order")]
	[Row("eventmodeling\n  tf 01 evt Shop.Order\n  tf 02 cmd Pay\n  %% @note N\n  note 02 {\nx\n}\n", "Pay")]
	[Row("zenuml\n  %% @note N\n  A as \"The till\"\n  A.m()\n", "The till")]
	[Row("zenuml\n  %% @note N\n  A->B: hello there\n", "hello there")]
	[Row("zenuml\n  %% @note N\n  while(more) {\n    A.m()\n  }\n", "Loop: more")]
	[Row("zenuml\n  %% @note N\n  x = new Loaf(1)\n", "«1»")]
	public void TheHeadingIsTheNameOfThePart(string source, string heading) =>
		Draw(source, 1).Notes.Should().Equal([(1, heading, "N")]);

	/// <summary>An entity without a frame draws nothing, so its note stands under the picture without a number.</summary>
	[VerifyTest]
	[Row("eventmodeling\n  %% @note Lost\n  entity Loaf\n  %% @note N\n  tf 01 ui Form\n", "Loaf")]
	[Row("eventmodeling\n  %% @note N\n  tf 01 ui Form\n  %% @note Lost\n  data order {\nx\n}\n", "order")]
	[Row("eventmodeling\n  %% @note N\n  tf 01 ui Form\n  %% @note Lost\n  note 07 {\nx\n}\n", "07")]
	public void ANoteAboutWhatIsNotDrawnKeepsItsTextWithoutANumber(string source, string heading)
	{
		var picture = Draw(source, 1);

		VerifyEquivalent(
			picture.Root.Descendants().Where(e => ((string?)e.Attribute("class"))?.StartsWith("stm-frame-note", StringComparison.Ordinal) == true).Select(e => e.Value).ToHashSet(),
			new HashSet<string> { "Form", "N", heading, "Lost" });
	}

	[VerifyTest]
	public void AnEntitysNoteStandsAtItsFirstFrame()
	{
		var picture = Draw("eventmodeling\n  %% @note N\n  entity Order\n  tf 01 ui Form\n  tf 02 evt Order ->> 01\n  tf 03 evt Order ->> 02\n", 1);

		var mark = Middle(picture[1]);
		var boxes = picture.Texts.Where(t => t.Id == "Order").OrderBy(t => t.Left).ToList();
		picture.Notes[0].Heading.Should().Be("Order");
		mark.X.Should().BeInRange(boxes[0].Right, boxes[1].Left);
	}

	public static IEnumerable<(string Type, string Config)> Configs =>
		from type in NestedNoteSources.Types
		from config in new[]
		{
			"theme: dark", "look: classic", "look: handDrawn", "htmlLabels: false", "fontSize: 24", "theme: forest",
			type switch
			{
				"kanban" => "kanban:\n    ticketBaseUrl: 'https://example.com/#TICKET#'",
				"mindmap" => "layout: tidy-tree",
				"treeView" => "treeView:\n    rowIndent: 40",
				_ => "theme: neutral",
			},
		}
		select (type, config);

	[VerifyTest]
	[RowSource(nameof(Configs))]
	public void EachPartHasItsMarkInEveryConfiguration(string type, string config)
	{
		var source = NestedNoteSources.Of(type);

		_ = Draw($"---\ntitle: The bakery\nconfig:\n  {config}\n---\n{source}", Count(source) - (type == "eventmodeling" ? 1 : 0));
	}

	[VerifyTest]
	[RowSource(nameof(NestedNoteSources.Types), MemberType = typeof(NestedNoteSources))]
	public void EveryLookDrawsTheMarks(string type)
	{
		var source = NestedNoteSources.Of(type);
		foreach (var look in StmLook.All.Select(l => l.Name).Append(StmDefaultLook.Instance.Name))
		{
			_ = Draw(source, Count(source) - (type == "eventmodeling" ? 1 : 0), new RenderOptions { Look = look });
		}
	}

	[VerifyTest]
	[RowSource(nameof(NestedNoteSources.Types), MemberType = typeof(NestedNoteSources))]
	public void TheLookMermaidDrawsNoMark(string type)
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var mermaid = new RenderOptions { Output = output, Look = "mermaid" };
			Mermaid.Default.RenderSvg(NestedNoteSources.Of(type), mermaid).Should().Be(Mermaid.Default.RenderSvg(NestedNoteSources.Plain(type), mermaid));
			Mermaid.Default.RenderSvg("%% @look mermaid\n" + NestedNoteSources.Of(type), new RenderOptions { Output = output }).Should().Be(Mermaid.Default.RenderSvg(NestedNoteSources.Plain(type), mermaid));
		}
	}

	[VerifyTest]
	[RowSource(nameof(NestedNoteSources.Types), MemberType = typeof(NestedNoteSources))]
	public void StrictStylingKeepsTheNotes(string type)
	{
		var source = NestedNoteSources.Of(type);

		_ = Draw(source, Count(source) - (type == "eventmodeling" ? 1 : 0), new RenderOptions { StrictStyling = new StrictStyling() });
	}

	[VerifyTest]
	[Row("mindmap\n")]
	[Row("ishikawa-beta\n")]
	[Row("treeView-beta\n")]
	[Row("eventmodeling\n")]
	[Row("zenuml\n")]
	public void AnEmptyDiagramWithANoteDraws(string keyword)
	{
		var source = "%% @note N\n" + keyword;
		if (!Mermaid.Default.TryParse(source, out var document, out _))
		{
			Mermaid.Default.TryParse(keyword, out _, out _).Should().BeFalse("the source without the note is refused too");
			return;
		}

		document!.DiagramAnnotations.Should().HaveCount(1);
		Mermaid.Default.RenderSvg(source, Attributes).Should().Contain("<svg");
	}
}
