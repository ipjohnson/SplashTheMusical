using System.Xml.Linq;
using SplashTheMusical.Looks;
using Box = SplashTheMusical.Tests.Diagrams.SequencePicture.Box;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The numbered marks of the notes in a state diagram: where each stands and its text under the picture. Every diagram is
/// drawn in both outputs, and <see cref="MarkedPicture.Problems"/> finds no fault.
/// </summary>
public class StateMarkTests
{
	private const string Loan = """
		%% @note The start
		[*] --> Shelf
		%% @note The state
		Shelf : On the shelf
		%% @note The composite state
		state Loan {
		%% @note The line inside
		Out --> Late : after a week
		%% @note The second region
		--
		Due
		}
		%% @note The line
		Shelf --> Loan : borrowed
		%% @note The loop
		Shelf --> Shelf : dusted
		%% @note The choice
		state check <<choice>>
		Loan --> check
		%% @note The box
		note right of Shelf : Ask at the desk
		%% @note The end
		check --> [*]

		""";

	/// <summary>A state has little room around its text, so the mark may stand a step outside the corner.</summary>
	private static void ShouldBeAtCorner(Box mark, Box state)
	{
		var (x, y) = MarkedPicture.Middle(mark);
		x.Should().BeInRange(state.Right - 2, state.Right + 6);
		y.Should().BeInRange(state.Top - 6, state.Top + 2);
	}

	private static MarkedPicture Draw(string source, int count, RenderOptions? options = null) => MarkedPicture.Draw(source, count, options);

	[VerifyTest]
	public void AReaderSeesANumberAtTheStateAndTheTextWithTheSameNumberUnderThePicture()
	{
		var picture = Draw("stateDiagram-v2\n  %% @note One reader at a time.\n  Shelf : On the shelf\n  %% @note One in nine is late.\n  Shelf --> Loan : borrowed\n", 2);

		picture.Notes.OrderBy(n => n.Number).Should().Equal([(1, "On the shelf", "One reader at a time."), (2, "On the shelf and Loan: borrowed", "One in nine is late.")]);
		ShouldBeAtCorner(picture[1], picture.Part("Shelf"));
	}

	[VerifyTest]
	[Row("%% @note Paid first: Nothing leaves before.\nA\n", "Paid first")]
	[Row("%% @note N\nA\n", "A")]
	[Row("%% @note N\nstate \"The **big** one\" as A\n", "The big one")]
	[Row("%% @note N\n[*] --> A\n", "Start and A")]
	[Row("%% @note N\nA --> [*] : done & gone\n", "A and End: done & gone")]
	[Row("A\n%% @note N\nstyle A fill:#fff\n", "A")]
	[Row("A\nB\n%% @note N\nclass B,A old\n", "B")]
	[Row("A\n%% @note N\nclick A href \"https://example.com\"\n", "A")]
	[Row("[*] --> A\n%% @note N\nclick [*] href \"https://example.com\"\n", "Start")]
	[Row("%% @note N\nstate \"The loan\" as S {\nA\n}\n", "The loan")]
	[Row("state S {\n%% @note N\ndirection LR\nA --> B\n}\n", "S")]
	[Row("state S {\n%% @note N\ndirection LR\nA --> B\n--\nC\n}\n", "S")]
	[Row("state S {\nA --> B\n--\n%% @note N\ndirection LR\nC\n}\n", "S")]
	[Row("state S {\nA\n--\n%% @note N\ndirection LR\nC\n--\nD\n}\n", "S")]
	[Row("state \"The loan\" as S {\nstate T {\n%% @note N\ndirection LR\nA\n--\nB\n}\n--\nC\n}\n", "T")]
	[Row("state S {\nA\n%% @note N\n--\nB\n}\n", "")]
	[Row("A\n%% @note N\nnote left of A : Ask\n", "")]
	[Row("%% @note N\nstate A <<fork>>\n", "A")]
	public void TheHeadingIsTheNameOfThePart(string statements, string heading) =>
		Draw("stateDiagram-v2\n" + statements, 1).Notes.Single().Heading.Should().Be(heading);

	[VerifyTest]
	[Row("TB", "")]
	[Row("BT", "")]
	[Row("LR", "")]
	[Row("RL", "")]
	[Row("TB", "layout: elk")]
	[Row("TB", "layout: dread")]
	[Row("TB", "theme: dark")]
	[Row("TB", "look: classic")]
	[Row("TB", "look: handDrawn")]
	[Row("TB", "htmlLabels: false")]
	public void EachPartHasItsMarkInEveryDirectionAndLayout(string direction, string config)
	{
		var picture = Draw($"---\nconfig:\n  {(config.Length == 0 ? "theme: default" : config)}\n---\nstateDiagram-v2\ndirection {direction}\n{Loan}", 10);

		foreach (var (note, id) in new[] { ("The state", "Shelf"), ("The composite state", "Loan") })
		{
			ShouldBeAtCorner(picture[picture.NumberOf(note)], picture.Part(id));
		}

		foreach (var (note, label) in new[] { ("The line", "borrowed"), ("The loop", "dusted"), ("The line inside", "after a week"), ("The box", "Ask at the desk") })
		{
			var text = picture.Texts.Single(t => t.Id == label);
			var (x, y) = MarkedPicture.Middle(picture[picture.NumberOf(note)]);
			x.Should().BeInRange(text.Left - 30, text.Right + 30, note);
			y.Should().BeInRange(text.Top - 30, text.Bottom + 30, note);
		}
	}

	/// <summary>A statement about a start that no transition draws has no part, and its text does not name the start's own id.</summary>
	[VerifyTest]
	public void ANoteAboutAStartThatIsNotDrawnNamesNoGeneratedId()
	{
		const string Source = "stateDiagram-v2\nA\n%% @note N\nclick [*] href \"https://example.com\"\n";
		var texts = XDocument.Parse(Mermaid.Default.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Attributes }))
			.Descendants().Where(e => e.Name.LocalName == "text").Select(e => e.Value).ToList();

		texts.Should().Contain("Start");
		texts.Should().Contain("N");
		texts.Where(t => t.Contains("_start", StringComparison.Ordinal)).Should().BeEmpty();
	}

	/// <summary>A <c>direction</c> is the composite state's, in whichever of its regions it stands.</summary>
	[VerifyTest]
	[Row("%% @note N\ndirection LR\nA --> B\n--\nC\n")]
	[Row("A --> B\n--\n%% @note N\ndirection LR\nC\n")]
	public void ANoteAboveADirectionStandsAtTheCompositeStateWithRegions(string statements)
	{
		var picture = Draw($"stateDiagram-v2\nstate S {{\n{statements}}}\n", 1);

		ShouldBeAtCorner(picture[1], picture.Part("S"));
	}

	/// <summary>The note above <c>--</c> is about the region under it, and not about the one that ends there.</summary>
	[VerifyTest]
	public void ANoteAboveADividerStandsAtTheRegionUnderIt()
	{
		var picture = Draw("stateDiagram-v2\nstate S {\nAbove\n%% @note N\n--\nBelow\n}\n", 1);
		var (above, below, mark) = (picture.Part("Above"), picture.Part("Below"), MarkedPicture.Middle(picture[1]));

		// Mermaid draws the regions side by side.
		(above.Right < below.Left || above.Bottom < below.Top).Should().BeTrue();
		Math.Abs(mark.X - below.Right).Should().BeLessThan(Math.Abs(mark.X - above.Right) + (above.Bottom < below.Top ? 1 : 0));
	}

	[VerifyTest]
	public void TheLookMermaidDrawsNoMark()
	{
		const string Source = "stateDiagram-v2\n" + Loan;
		var plain = string.Join('\n', Source.Split('\n').Where(l => !l.StartsWith("%%", StringComparison.Ordinal)));
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var mermaid = new RenderOptions { Output = output, Look = "mermaid" };
			Mermaid.Default.RenderSvg(Source, mermaid).Should().Be(Mermaid.Default.RenderSvg(plain, mermaid));
			Mermaid.Default.RenderSvg("%% @look mermaid\n" + Source, new RenderOptions { Output = output }).Should().Be(Mermaid.Default.RenderSvg(plain, mermaid));
		}
	}

	[VerifyTest]
	public void EveryLookDrawsTheMarks()
	{
		foreach (var look in StmLook.All.Select(l => l.Name).Append(StmDefaultLook.Instance.Name))
		{
			_ = Draw("stateDiagram-v2\n" + Loan, 10, new RenderOptions { Look = look });
		}
	}

	[VerifyTest]
	public void StrictStylingKeepsTheNotesOfWhatItDrops()
	{
		var picture = Draw("stateDiagram-v2\nA --> B\n%% @note One\nstyle A fill:#f00\n%% @note Two\nclass B,A old\n%% @note Three\nstate S {\nC\n}\nclassDef old fill:#0f0\n", 3, new RenderOptions { StrictStyling = new StrictStyling() });

		VerifyEquivalent(picture.Notes.Select(n => $"{n.Heading}={n.Text}").ToHashSet(), new HashSet<string> { "A=One", "B=Two", "S=Three" });
	}

	/// <summary>A style of a state that no statement adds draws nothing, so its note stands under the picture without a number.</summary>
	[VerifyTest]
	public void ANoteAboutWhatIsNotDrawnKeepsItsTextWithoutANumber()
	{
		var picture = Draw("stateDiagram-v2\n%% @note One\nA\n%% @note Lost\nstyle Nowhere fill:#f00\n", 1);

		picture.Root.Descendants().Where(e => ((string?)e.Attribute("class"))?.StartsWith("stm-frame-note", StringComparison.Ordinal) == true).Select(e => e.Value)
			.Should().Equal(["A", "One", "Nowhere", "Lost"]);
	}

	[VerifyTest]
	[Row("stateDiagram-v2\ndirection LR\n%% @note N\nA --> B : a\n%% @note M\nB --> A : b\n")]
	[Row("---\ntitle: A title over the state that is far wider than it\n---\nstateDiagram-v2\n%% @note N\nA\n")]
	[Row("stateDiagram-v2\n%% @note N\n%% @note M\n%% @note O\nA\n%% @note P\n%% @note Q\n[*] --> A\n")]
	[Row("stateDiagram-v2\n%% @note N\n[*] --> A\n%% @note M\nA --> [*]\n%% @note O\nstyle A fill:#fff\n")]
	public void AMarkMovesOffATextAndOffAnotherMark(string source) => Draw(source, source.Split("@note").Length - 1);
}
