using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The numbered marks of the notes in a class diagram: where each stands, its text under the picture and what it keeps
/// off. Every diagram is drawn in both outputs, and <see cref="MarkedPicture.Problems"/> finds no fault.
/// </summary>
public class ClassMarkTests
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

	private static (double X, double Y) Middle(SequencePicture.Box box) => ((box.Left + box.Right) / 2, (box.Top + box.Bottom) / 2);

	private static void ShouldBeAt(SequencePicture.Box mark, double x, double y)
	{
		Middle(mark).X.Should().BeInRange(x - Near, x + Near);
		Middle(mark).Y.Should().BeInRange(y - Near, y + Near);
	}

	[VerifyTest]
	public void AReaderSeesANumberAtTheClassAndTheTextWithTheSameNumberUnderThePicture()
	{
		var picture = Draw("classDiagram\nclass Loaf\n%% @note Every order is paid before it is baked.\nclass Order {\n+int id\n}\nOrder --> Loaf\n", 1);

		picture.Notes.Should().Equal([(1, "Order", "Every order is paid before it is baked.")]);
		ShouldBeAt(picture[1], picture.Part("Order").Right, picture.Part("Order").Top);
	}

	[VerifyTest]
	public void ANoteWithAHeadingOfItsOwnKeepsIt() =>
		Draw("classDiagram\n%% @note Paid first: Nothing is baked before.\nclass Order\n", 1).Notes.Should().Equal([(1, "Paid first", "Nothing is baked before.")]);

	[VerifyTest]
	[Row("classDiagram\n%% @note N\nclass A[\"The **big** one\"]\n", "The big one")]
	[Row("classDiagram\n%% @note N\nclass List~int~\n", "List<int>")]
	[Row("classDiagram\nclass A\n%% @note N\nA : +int id\n", "A: int id")]
	[Row("classDiagram\nclass A\n%% @note N\n<<enum>> A\n", "A")]
	[Row("classDiagram\nclass A\n%% @note N\nlink A \"https://example.com\"\n", "A")]
	[Row("classDiagram\nclass A\nclass B\n%% @note N\ncssClass \"A,B\" old\n", "A")]
	[Row("classDiagram\nclass A\n%% @note N\nstyle A fill:#fff\n", "A")]
	[Row("classDiagram\n%% @note N\nA --> B : one & two\n", "A and B: one & two")]
	[Row("classDiagram\n%% @note N\nA --> B\n", "A and B")]
	[Row("classDiagram\nclass A[\"First\"]\n%% @note N\nA --() B\n", "First and B")]
	[Row("classDiagram\nclass A {\n%% @note N\n+go(int a)$ bool\n}\n", "A: go(int a) : bool")]
	[Row("classDiagram\n%% @note N\nnamespace Shop[\"The shop\"] {\nclass A\n}\n", "The shop")]
	[Row("classDiagram\n%% @note N\nnote \"Closed on Monday\"\n", "")]
	public void TheHeadingIsTheNameOfThePart(string source, string heading) =>
		Draw(source, 1).Notes.Should().Equal([(1, heading, "N")]);

	[VerifyTest]
	[Row("TB", "")]
	[Row("BT", "")]
	[Row("LR", "")]
	[Row("RL", "")]
	[Row("TB", "---\nconfig:\n  layout: elk\n---\n")]
	[Row("TB", "---\nconfig:\n  layout: dread\n---\n")]
	[Row("TB", "---\nconfig:\n  theme: dark\n---\n")]
	[Row("TB", "---\nconfig:\n  look: classic\n---\n")]
	[Row("TB", "---\nconfig:\n  look: handDrawn\n---\n")]
	[Row("TB", "---\nconfig:\n  htmlLabels: false\n---\n")]
	[Row("LR", "---\nconfig:\n  class:\n    hierarchicalNamespaces: false\n---\n")]
	public void EachPartHasItsMarkInEveryDirectionAndLayout(string direction, string config)
	{
		var picture = Draw(
			$$"""
			{{config}}classDiagram
			direction {{direction}}
			%% @note The namespace
			namespace Shop {
			%% @note The class
			class Loaf {
			%% @note The attribute
			+int weight
			+Date baked
			%% @note The method
			+isFresh() bool
			}
			}
			%% @note The relation
			Order *-- Loaf : holds
			%% @note The loop
			Order --> Order : repeats
			%% @note The box
			note for Order "Closed on Monday"
			""",
			7);
		var (loaf, shop) = (picture.Part("Loaf"), picture.Part("Shop"));

		ShouldBeAt(picture[picture.NumberOf("The namespace")], shop.Right, shop.Top);
		ShouldBeAt(picture[picture.NumberOf("The class")], loaf.Right, loaf.Top);
		foreach (var (note, member) in new[] { ("The attribute", "+int weight"), ("The method", "+isFresh() : bool") })
		{
			var row = picture.Texts.Single(t => t.Id.Replace(" ", "", StringComparison.Ordinal) == member.Replace(" ", "", StringComparison.Ordinal));
			ShouldBeAt(picture[picture.NumberOf(note)], loaf.Right, Middle(row).Y);
		}

		foreach (var (note, label) in new[] { ("The relation", "holds"), ("The loop", "repeats") })
		{
			var text = picture.Texts.Single(t => t.Id == label);
			var mark = Middle(picture[picture.NumberOf(note)]);
			Math.Min(Math.Abs(mark.X - text.Left), Math.Abs(mark.X - text.Right)).Should().BeLessThan(45, note);
			Math.Abs(mark.Y - Middle(text).Y).Should().BeLessThan(45, note);
		}

		picture.Notes.Single(n => n.Text == "The box").Heading.Should().BeEmpty();
	}

	[VerifyTest]
	public void TwoNotesAtOnePartStandSideBySideInTheOrderOfTheSource()
	{
		var picture = Draw("classDiagram\n%% @note First\n%% @note Second\nclass Order {\n+int id\n}\n%% @note Third\nOrder : +int total\n%% @note Fourth\nlink Order \"https://example.com\"\n", 4);
		var order = picture.Part("Order");

		picture.Notes.Select(n => n.Text).Should().Equal(["First", "Second", "Fourth", "Third"]);
		ShouldBeAt(picture[3], order.Right, order.Top);
		foreach (var number in new[] { 1, 2 })
		{
			picture[number].Top.Should().Be(picture[3].Top);
			(picture[number + 1].Left - picture[number].Right).Should().BeInRange(1.9, 2.1);
		}
	}

	[VerifyTest]
	public void ThePictureGrowsForAMarkAtItsEdgeAndDrawsNothingElseElsewhere()
	{
		const string Plain = "classDiagram\nclass A\n";
		var with = Draw("classDiagram\n%% @note N\nclass A\n", 1);
		var words = new MarkedPicture(Mermaid.Default.RenderSvg("%% @source S\n" + Plain, Attributes));

		with.Canvas!.Holds(with[1]).Should().BeTrue();
		(with.Part("A").Right - with.Part("A").Left).Should().Be(words.Part("A").Right - words.Part("A").Left);
		with.Texts.Select(t => t.Id).Should().Equal(words.Texts.Select(t => t.Id));
		(with.Canvas.Right - with.Canvas.Left).Should().BeGreaterThan(words.Canvas!.Right - words.Canvas.Left);
	}

	[VerifyTest]
	public void TheNumbersFollowTheReadingOrderOfThePictureAndNotOfTheSource()
	{
		// The classes stand in two rows, with the namespace around the second one.
		var picture = Draw(
			"""
			classDiagram
			%% @note The shop
			namespace Shop {
			%% @note Right
			class Right
			%% @note Left
			class Left {
			%% @note A member
			+int id
			}
			}
			%% @note Top
			class Top
			Top --> Left
			Top --> Right
			""",
			5);
		var (left, right) = (picture.Part("Left"), picture.Part("Right"));

		string[] row = left.Left < right.Left ? ["Left", "A member", "Right"] : ["Right", "Left", "A member"];
		picture.Notes.OrderBy(n => n.Number).Select(n => n.Text).Should().Equal(["Top", "The shop", .. row]);
	}

	[VerifyTest]
	public void TenNotesAndMoreHaveWiderMarks()
	{
		var members = string.Concat(Enumerable.Range(1, 104).Select(i => $"%% @note Text {i}\n+int f{i}\n"));
		var picture = Draw("classDiagram\nclass A {\n" + members + "}\n", 104);

		picture.Notes.OrderBy(n => n.Number).Select(n => n.Text).Should().Equal(Enumerable.Range(1, 104).Select(i => $"Text {i}"));
		(picture[104].Right - picture[104].Left).Should().BeGreaterThan(picture[1].Right - picture[1].Left);
	}

	/// <summary>A label with no room beside it, and a member whose text reaches the edge of its class.</summary>
	[VerifyTest]
	[Row("classDiagram\ndirection LR\n%% @note N\nA \"1\" --> \"many\" B : a\n")]
	[Row("classDiagram\n%% @note N\nA \"one\" --> \"many\" B\n%% @note M\nA \"1\" --> \"*\" B\n%% @note O\nB --> A : back\n")]
	[Row("---\nconfig:\n  flowchart:\n    padding: 0\n  class:\n    padding: 0\n---\nclassDiagram\nclass A {\n%% @note N\n+String aMemberThatIsAsWideAsItsClass\n}\n")]
	[Row("---\ntitle: A title over the class that is far wider than it\n---\nclassDiagram\n%% @note N\nclass A\n")]
	public void AMarkMovesOffATextAndOffAnotherMark(string source) => Draw(source, source.Split("@note").Length - 1);

	[VerifyTest]
	public void TheNotesOfTheWholePictureStandAfterTheMarks()
	{
		var picture = Draw("%% @title The shop\n%% @note About all of it\nclassDiagram\n%% @note About one\nclass A\n%% @note About the direction\ndirection LR\n", 1);
		var texts = picture.Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-frame-note").Select(e => e.Value);

		picture.Notes[0].Heading.Should().Be("A");
		VerifyEquivalent(texts.ToHashSet(), new HashSet<string> { "About one", "About all of it", "About the direction" });
	}

	[VerifyTest]
	public void TheLookMermaidDrawsNoMark()
	{
		const string Source = "classDiagram\n%% @note N\nclass A {\n%% @note M\n+int id\n}\n%% @note O\nA --> B\n";
		var plain = string.Join('\n', Source.Split('\n').Where(l => !l.StartsWith("%%", StringComparison.Ordinal)));
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var mermaid = new RenderOptions { Output = output, Look = "mermaid" };
			Mermaid.Default.RenderSvg(Source, mermaid).Should().Be(Mermaid.Default.RenderSvg(plain, mermaid));
			Mermaid.Default.RenderSvg("%% @look mermaid\n" + Source, new RenderOptions { Output = output }).Should().Be(Mermaid.Default.RenderSvg(plain, mermaid));
		}
	}

	[VerifyTest]
	public void StrictStylingKeepsTheNotesOfWhatItDrops()
	{
		const string Source = "classDiagram\nclass A\nclass B\n%% @note One\nstyle A fill:#f00\n%% @note Two\ncssClass \"B,A\" old\n%% @note Three\nclass C:::old {\n%% @note Four\n+int id\n}\n%% @note Five\nnamespace N {\nclass D:::old\n}\n";
		var picture = Draw(Source, 5, new RenderOptions { StrictStyling = new StrictStyling() });

		VerifyEquivalent(
			picture.Notes.Select(n => $"{n.Heading}={n.Text}").ToHashSet(),
			new HashSet<string> { "A=One", "B=Two", "C=Three", "C: int id=Four", "N=Five" });
	}

	/// <summary>A style of no class draws nothing, so its note stands under the picture without a number.</summary>
	[VerifyTest]
	public void ANoteAboutWhatIsNotDrawnKeepsItsTextWithoutANumber()
	{
		var picture = Draw("classDiagram\n%% @note One\nclass A\n%% @note Lost\nstyle Nowhere fill:#f00\n", 1);

		picture.Root.Descendants().Where(e => ((string?)e.Attribute("class"))?.StartsWith("stm-frame-note", StringComparison.Ordinal) == true).Select(e => e.Value)
			.Should().Equal(["A", "One", "Nowhere", "Lost"]);
	}

	[VerifyTest]
	public void EveryLookDrawsTheMarks()
	{
		foreach (var look in StmLook.All.Select(l => l.Name).Append(StmDefaultLook.Instance.Name))
		{
			var picture = Draw("classDiagram\n%% @note N\nclass A {\n%% @note M\n+int id\n}\n", 2, new RenderOptions { Look = look });

			picture.Notes.Select(n => n.Heading).Should().Equal(["A", "A: int id"], look);
		}
	}
}
