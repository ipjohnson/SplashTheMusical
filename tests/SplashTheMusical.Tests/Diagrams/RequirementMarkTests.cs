using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The numbered marks of the notes in a requirement diagram: where each stands and its text under the picture. Every
/// diagram is drawn in both outputs, and <see cref="MarkedPicture.Problems"/> finds no fault.
/// </summary>
public class RequirementMarkTests
{
	private const string Greenhouse = """
		%% @note The requirement
		requirement water {
		id: 1
		text: the beds stay wet
		risk: high
		verifymethod: test
		}
		%% @note The element
		element valve {
		type: part
		}
		%% @note The relationship
		valve - satisfies -> water
		%% @note The loop
		water - refines -> water

		""";

	private static MarkedPicture Draw(string source, int count, RenderOptions? options = null) => MarkedPicture.Draw(source, count, options);

	[VerifyTest]
	public void AReaderSeesANumberAtTheRequirementAndTheTextWithTheSameNumberUnderThePicture()
	{
		var picture = Draw("requirementDiagram\n  %% @note Measured at noon.\n  requirement water {\n    id: 1\n  }\n  element valve {\n  }\n  %% @note One valve for two beds.\n  valve - satisfies -> water\n", 2);

		VerifyEquivalent(
			picture.Notes.Select(n => $"{n.Heading}={n.Text}").ToHashSet(),
			new HashSet<string> { "water=Measured at noon.", "valve and water: satisfies=One valve for two beds." });
		MarkedPicture.ShouldBeAt(picture[picture.NumberOf("Measured at noon.")], picture.Part("water").Right, picture.Part("water").Top);
	}

	[VerifyTest]
	[Row("%% @note Paid first: Nothing leaves before.\nelement a {\n}\n", "Paid first")]
	[Row("%% @note N\nelement \"the **old** valve\" {\n}\n", "the old valve")]
	[Row("element a {\n%% @note N\ntype: part\n}\n", "a")]
	[Row("element a {\n}\n%% @note N\nstyle a fill:#fff\n", "a")]
	[Row("element a {\n}\nelement b {\n}\n%% @note N\nclass b,a old\n", "b")]
	[Row("element a {\n}\n%% @note N\na:::old\n", "a")]
	public void TheHeadingIsTheNameOfThePart(string statements, string heading) =>
		Draw("requirementDiagram\n" + statements, 1).Notes.Single().Heading.Should().Be(heading);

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
		var picture = Draw($"---\nconfig:\n  {(config.Length == 0 ? "theme: default" : config)}\n---\nrequirementDiagram\ndirection {direction}\n{Greenhouse}", 4);

		foreach (var (note, id) in new[] { ("The requirement", "water"), ("The element", "valve") })
		{
			MarkedPicture.ShouldBeAt(picture[picture.NumberOf(note)], picture.Part(id).Right, picture.Part(id).Top);
		}

		foreach (var (note, label) in new[] { ("The relationship", "satisfies"), ("The loop", "refines") })
		{
			var text = picture.Texts.Single(t => t.Id.Contains(label, StringComparison.Ordinal));
			var (x, y) = MarkedPicture.Middle(picture[picture.NumberOf(note)]);
			x.Should().BeInRange(text.Left - 30, text.Right + 30, note);
			y.Should().BeInRange(text.Top - 30, text.Bottom + 30, note);
		}
	}

	[VerifyTest]
	public void TheLookMermaidDrawsNoMark()
	{
		const string Source = "requirementDiagram\n" + Greenhouse;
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
			_ = Draw("requirementDiagram\n" + Greenhouse, 4, new RenderOptions { Look = look });
		}
	}

	[VerifyTest]
	public void StrictStylingKeepsTheNotesOfWhatItDrops()
	{
		var picture = Draw("requirementDiagram\nelement a {\n}\n%% @note Three\nelement b {\n}\n%% @note One\nstyle a fill:#f00\n%% @note Two\nclass b,a old\nclassDef old fill:#0f0\n", 3, new RenderOptions { StrictStyling = new StrictStyling() });

		VerifyEquivalent(picture.Notes.Select(n => $"{n.Heading}={n.Text}").ToHashSet(), new HashSet<string> { "a=One", "b=Two", "b=Three" });
	}

	/// <summary>A style of a name that nothing defines draws nothing, so its note stands under the picture without a number.</summary>
	[VerifyTest]
	public void ANoteAboutWhatIsNotDrawnKeepsItsTextWithoutANumber()
	{
		var picture = Draw("requirementDiagram\n%% @note One\nelement a {\n}\n%% @note Lost\nstyle nowhere fill:#f00\n", 1);

		picture.Root.Descendants().Where(e => ((string?)e.Attribute("class"))?.StartsWith("stm-frame-note", StringComparison.Ordinal) == true).Select(e => e.Value)
			.Should().Equal(["a", "One", "nowhere", "Lost"]);
	}
}
