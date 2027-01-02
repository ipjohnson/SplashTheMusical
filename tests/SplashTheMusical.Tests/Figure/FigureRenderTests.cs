using System.Xml.Linq;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Figure;

/// <summary>What a render of a figure writes, with the frame around the picture: in every look, in both outputs, and with nothing over anything else.</summary>
public class FigureRenderTests
{
	private const string Small =
		"figure A lost key\nsubtitle: In a **small** house.\npath:\n  reported: The tenant says which `key` is gone.\n  > it is on the list\n  handed over [end]: The tenant signs.\n";

	private static readonly SvgOutput[] Outputs = [SvgOutput.Stylesheet, SvgOutput.Attributes];

	private static readonly string[] Looks = [.. StmLook.All.Select(look => look.Name), "stm", "mermaid"];

	public static IEnumerable<(string Name, string Source)> Figures() => FigureRoutesTests.BothWays().Concat(FigurePlacesTests.Figures()).Concat(FigureTracksTests.Figures()).Concat(FigureLanePlacesTests.Figures()).Concat(FigureMapTests.Figures()).Concat(FigureNestTests.Figures()).Append(("every part", LookCases.Figure)).Append(("every part of tracks", LookCases.FigureTracks));

	public static IEnumerable<string> LookNames() => Looks;

	[VerifyTest]
	[RowSource(nameof(LookNames))]
	public void EachCaseDrawsInTheLookInBothOutputs(string look)
	{
		foreach (var (name, source) in FigureRoutesTests.Cases().Concat(FigureTracksTests.Figures()).Concat(FigureLanePlacesTests.Figures()).Concat(FigureMapTests.Cases()).Concat(FigureNestTests.Figures()).Append(("every part of a map", LookCases.FigureMap)).Append(("every part", LookCases.Figure)).Append(("every part of tracks", LookCases.FigureTracks)))
		{
			var document = (FigureDocument)Mermaid.Default.Parse(source);
			foreach (var output in Outputs)
			{
				var texts = Texts(SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look, Output = output })));
				var names = texts.Where(text => text.Class == "stm-figure-name").Select(text => text.Text).ToHashSet();
				foreach (var lane in document.Lanes)
				{
					names.Should().Contain(lane.Name.Text, $"{name} in {look}");
				}

				var stations = document.Tracks.SelectMany(track => track.Stations).ToList();
				foreach (var blocks in new[] { document.Row?.Blocks, document.Path?.Blocks, document.Left?.Blocks, document.Right?.Blocks, [.. stations.Select(station => station.Block)], [.. stations.Select(station => station.Beside).OfType<FigureBlock>()], FigureMapTests.Blocks(document.Map), FigureChains.Blocks(document.Nests) })
				{
					foreach (var block in blocks ?? [])
					{
						names.Should().Contain(block.Display, $"{name} in {look}");
					}
				}
			}
		}
	}

	[VerifyTest]
	[RowSource(nameof(Figures))]
	public void TheFrameCoversNothing(string name, string source)
	{
		var problems = FigureLayoutCheck.Problems(Layout(source));
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheFrameOfARandomFigureCoversNothing() =>
		Gen.OneOf(FigureGenerator.Document, FigureGenerator.Tracks, FigureLanePlacesTests.Drawn, FigureGenerator.Map, FigureGenerator.Nests).Sample(
			document =>
			{
				var reports = new List<MermaidDiagnostic>();
				var found = FigureLayoutCheck.Problems(FigureLayoutStep.Run(document, Context(document, reports))).ToLookup(FigureLayoutCheck.IsLeftOut);
				var problems = found[false].ToList();
				problems.Should().BeEmpty($"{string.Join('\n', problems)}");
				if (document.Nests.Count > 0)
				{
					reports.Should().HaveCount(found[true].Count(), "what is left out is reported");
				}
			},
			iter: 1000);

	/// <summary>The shared check finds a part of the frame that is put over the picture, and names both.</summary>
	[VerifyTest]
	public void TheSharedCheckHoldsTheFrameToo()
	{
		var layout = Layout(FigureCorpusTests.Source("pull-request"));
		FigureLayout Moved(double left, double top, FigureBox? panel = null) =>
			new(layout.Places, layout.Frame, layout.Band, left, top, layout.Width, NotNull(layout.Height)) { Tones = layout.Tones, Colors = layout.Colors, Document = layout.Document, Panel = panel };

		FigureLayoutCheck.Problems(Moved(layout.Left, 0)).Should().Contain("the frame's text 'Point: rules are checked' covers the block 'draft'");
		FigureLayoutCheck.Problems(Moved(layout.Left, layout.Top, layout.Places.Blocks["conflicted"].Box)).Should().Contain("the panel of the notes covers the block 'conflicted'");
		FigureLayoutCheck.Problems(Moved(-500, layout.Top)).Should().Contain("the block 'changes-requested' is off the frame's canvas");
	}

	[VerifyTest]
	[Row("pull-request", "conflicted")]
	[Row("online-order", "second try")]
	public void TheNotesStandUnderTheShorterSide(string name, string last)
	{
		var layout = Layout(FigureCorpusTests.Source(name));
		var (panel, side) = (NotNull(layout.Panel), layout.Places.Blocks[last].Box);

		(panel.X, panel.Width).Should().Be((side.X, side.Width));
		panel.Y.Should().BeGreaterThan(side.Bottom);
		panel.Bottom.Should().BeLessThanOrEqualTo(layout.Places.End);
		NotesInside(layout, panel).Should().BeTrue();
	}

	[VerifyTest]
	public void NotesThatDoNotFitStandUnderThePicture()
	{
		var source = FigureCorpusTests.Source("pull-request");
		var words = string.Concat(Enumerable.Repeat("  A note that takes three lines of the room under the shorter side, and more of them than it has.\n", 9));
		foreach (var (name, figure) in new[] { ("too many", source.TrimEnd() + "\n" + words), ("no side", Small + "notes:\n  One: A note.\n") })
		{
			var layout = Layout(figure);

			layout.Panel.HasValue.Should().BeFalse(name);
			layout.Frame.NotesHeight.HasValue.Should().BeFalse(name);
			layout.Frame.TextBoxes().Count(box => box.Y >= layout.Top + layout.Places.Height).Should().BeGreaterThan(0, name);
			FigureLayoutCheck.Problems(layout).Should().BeEmpty(name);
		}
	}

	[VerifyTest]
	public void TheLegendHoldsWhatTheFigureUses()
	{
		Legend(FigureCorpusTests.Source("pull-request")).Should().Be(
			"Work: something runs|Decision: waits on a person|End: nothing follows|Point: rules are checked|Uses a CI runner|Fail: something went wrong");
		Legend("figure\nrole spare = active: no block has it\nrole own = good\nmark unused: nobody\nkind away = other: never\npath:\n  a [own, end]: A.\n  b [wait]: B.\n").Should().Be(
			"Own|Wait: nothing happens until something else does");
		Legend("figure\npath:\n  a: A.\n  b: B.\n").Should().Be("");
	}

	/// <summary>Only a role gives a card a colour, so the theme's node colour is nowhere in a figure.</summary>
	[VerifyTest]
	public void APlainCardHasNotTheThemesNodeColour()
	{
		var node = Mermaid.Default.ResolveStyles("figure").Config.ThemeVariables!["mainBkg"]!.String;
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(Small));
		var cards = svg.Descendants().Where(e => (string?)e.Attribute("class") == "stm-figure-card").Select(e => (string?)e.Attribute("fill")).ToList();

		cards.Should().HaveCount(2);
		cards[0].Should().NotBe(node);
		cards[1].Should().NotBe(cards[0]);
	}

	[VerifyTest]
	public void TheEndIsAPillAndAnEdgesTextAChipInItsKindsColour()
	{
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(LookCases.Figure));
		IEnumerable<XElement> Of(string @class) => svg.Descendants().Where(e => (string?)e.Attribute("class") == @class);

		Of("stm-figure-card").Count(card => (double)card.Attribute("rx")! > 20).Should().Be(2);
		Of("stm-figure-chip").Select(chip => (string?)chip.Attribute("fill")).Distinct().Count().Should().Be(2);
		Of("stm-figure-chip").Count().Should().Be(2, "one edge of the kind fail and one of the kind act have a text");
		Of("stm-figure-band").Count().Should().Be(1);
	}

	[VerifyTest]
	public void TheTitleAndTheSubtitleNameTheDocument()
	{
		foreach (var output in Outputs)
		{
			var root = NotNull(XDocument.Parse(Mermaid.Default.RenderSvg(Small, new RenderOptions { Output = output })).Root);
			var (title, description) = (root.Elements().First(e => e.Name.LocalName == "title"), root.Elements().First(e => e.Name.LocalName == "desc"));

			(title.Value, description.Value).Should().Be(("A lost key", "In a small house."));
			((string?)root.Attribute("aria-labelledby"), (string?)root.Attribute("aria-describedby")).Should().Be(((string?)title.Attribute("id"), (string?)description.Attribute("id")));
		}

		var bare = NotNull(XDocument.Parse(Mermaid.Default.RenderSvg("figure\npath:\n  a: A.\n")).Root);
		bare.Elements().Count(e => e.Name.LocalName is "title" or "desc").Should().Be(0);
	}

	/// <summary>The attribute output names the host's one font family on each text, so its code is in that.</summary>
	[VerifyTest]
	public void CodeIsMonospacedAndBoldWordsAreBold()
	{
		foreach (var output in Outputs)
		{
			var spans = XDocument.Parse(Mermaid.Default.RenderSvg(Small, new RenderOptions { Output = output })).Descendants().Where(e => e.Name.LocalName == "tspan").ToList();

			((string?)Single(spans, span => span.Value == "key").Attribute("font-family")).Should().Be(output == SvgOutput.Attributes ? null : "monospace");
			((string?)Single(spans, span => span.Value.Trim() == "small").Attribute("font-weight")).Should().Be("700");
			string.Concat(spans.Select(span => span.Value)).Should().NotContain("**");
		}
	}

	/// <summary>A font may draw a run wider or narrower than STM measures it, so only the first run of a line has a place.</summary>
	[VerifyTest]
	public void TheRunsOfALineFollowEachOther()
	{
		var source = FigureCorpusTests.Source("letter-round");
		foreach (var output in Outputs)
		{
			var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Output = output }));
			var texts = Texts(svg).Select(text => text.Text).ToList();
			foreach (var words in new[]
			{
				"The committee reads each letter with the key minutes and answers it.",
				"The secretary writes the day into the file letters.txt and nothing else.",
				"The secretary answers with a short letter.",
				"A note with code and bold words, the file rules.txt and a word after it.",
				"the rule water is not clear",
				"most say no twice",
				"Source: The rules of the garden in the file rules.txt of the secretary",
			})
			{
				texts.Should().Contain(words);
			}

			texts.Where(text => text != text.Trim() || text.Contains("  ", StringComparison.Ordinal)).Should().BeEmpty();
			var spans = XDocument.Parse(svg).Descendants().Where(e => e.Name.LocalName == "tspan").ToList();
			spans.Count(span => span.Attribute("x") is null).Should().BeGreaterThan(20);
			foreach (var span in spans)
			{
				(span.Attribute("x") is null).Should().Be(span.Attribute("y") is null, span.Value);
				if (span.Attribute("x") is not null && span.ElementsBeforeSelf().LastOrDefault() is { } before)
				{
					var y = before.ElementsBeforeSelf().Append(before).Last(e => e.Attribute("y") is not null).Attribute("y")!;
					((double)span.Attribute("y")!).Should().BeGreaterThan((double)y, "a run with a place starts a line");
				}
			}
		}
	}

	/// <summary>A figure with neither a title nor another part of the frame has the margin of one around it.</summary>
	[VerifyTest]
	public void AFigureWithoutAFrameHasAMargin()
	{
		var layout = Layout("figure\npath:\n  a: A.\n  b: B.\n");
		var band = layout.Band;

		(layout.Left + band.X, layout.Top + band.Y).Should().Be((FrameLayout.Margin, FrameLayout.Margin));
		layout.Width.Should().Be(band.Width + (2 * FrameLayout.Margin));
		NotNull(layout.Height).Should().Be(band.Height + (2 * FrameLayout.Margin));
	}

	/// <summary>A figure's source has no styling of its own, so a strict render refuses none of it.</summary>
	[VerifyTest]
	public void AStrictRenderDrawsTheSame()
	{
		var strict = new RenderOptions { StrictStyling = new StrictStyling { Mode = StrictStylingMode.Refuse } };

		Mermaid.Default.RenderSvg(LookCases.Figure, strict).Should().Be(Mermaid.Default.RenderSvg(LookCases.Figure));
	}

	[VerifyTest]
	public void ACancelledLayoutStops()
	{
		var document = (FigureDocument)Mermaid.Default.Parse(FigureCorpusTests.Source("online-order"));
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => FigureLayoutStep.Run(document, Context(document, cancellationToken: source.Token)));
	}

	private static bool NotesInside(FigureLayout layout, FigureBox panel)
	{
		var inside = layout.Frame.TextBoxes().Where(box => box.X >= layout.Left + panel.X && box.X + box.Width <= layout.Left + panel.Right && box.Y >= layout.Top + panel.Y && box.Y + box.Height <= layout.Top + panel.Bottom).ToList();
		var notes = layout.Document.Notes.Sum(note => FigureTexts.Plain(note.Text)!.Length);
		return inside.Sum(box => box.Text.Length) >= notes * 0.9;
	}

	private static string Legend(string source) =>
		string.Join('|', Texts(Mermaid.Default.RenderSvg(source)).Where(text => text.Class == "stm-frame-legend").Select(text => text.Text));

	private static List<(string? Class, string Text)> Texts(string svg) =>
		XDocument.Parse(svg).Descendants().Where(e => e.Name.LocalName == "text").Select(e => ((string?)e.Attribute("class"), string.Join(' ', Lines(e)))).ToList();

	// A line's first run has the line's y, and the others follow it with none.
	private static List<string> Lines(XElement text)
	{
		if (!text.HasElements)
		{
			return [text.Value];
		}

		var lines = new List<string>();
		foreach (var span in text.Elements())
		{
			if (span.Attribute("y") is not null)
			{
				lines.Add(span.Value);
			}
			else
			{
				lines[^1] += span.Value;
			}
		}

		return lines;
	}

	private static FigureLayout Layout(string source)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		return FigureLayoutStep.Run(document, Context(document));
	}

	private static DiagramRenderContext Context(FigureDocument document, List<MermaidDiagnostic>? diagnostics = null, CancellationToken cancellationToken = default) =>
		new(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited, diagnostics: diagnostics, cancellationToken: cancellationToken);
}
