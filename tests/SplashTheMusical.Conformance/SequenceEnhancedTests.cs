using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of a sequence diagram draws every case of corpus/sequence that mermaid.js draws, in both outputs, with
/// no text over a line, a card or another text. Each message and note is in the blocks that hold it in the source. The
/// looks studio and midnight have other widths and corners than stm, and draw each case as well.
/// </summary>
public class SequenceEnhancedTests
{
	private static readonly Mermaid Host = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	[VerifyTest]
	[Row("stm")]
	[Row("studio")]
	[Row("midnight")]
	public void EveryCaseDrawsWithItsTextsFreeAndItsMessagesInTheirBlocks(string look)
	{
		var mermaidLook = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var (drawn, blocks) = (0, 0);
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("sequence/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (mermaidLook.Facts(source).Svg is null)
			{
				continue;
			}

			// A few sequence cases are of another type, such as one whose keyword the fuzzer changed.
			if (Host.Parse(source) is not SequenceDocument document)
			{
				continue;
			}

			var db = SequenceDb.From(document);
			if (document.Statements.Any(s => s is SequenceBlock))
			{
				blocks++;
			}

			drawn++;
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var picture = new SequencePicture(Host.RenderSvg(document, new RenderOptions { Look = look, Output = output }));
				var at = $"{name} in {look} in {(output == SvgOutput.Attributes ? "attributes" : "stylesheet")}";
				problems.AddRange(picture.Problems().Concat(picture.BlockProblems(db)).Select(p => $"{at}: {p}"));
				Compare("messages", picture.Lines.Count, db.Messages.Count(m => m.To is not null && m.Type != SequenceLineType.Note));
				Compare("notes", picture.Notes.Count, db.Messages.Count(m => m.Type == SequenceLineType.Note));
				if (!source.Contains("hideUnusedParticipants", StringComparison.Ordinal))
				{
					Compare("cards", picture.Cards.Count(c => c.Id.Length > 0), db.Actors.Count);
				}

				void Compare(string what, int have, int want)
				{
					if (have != want)
					{
						problems.Add($"{at}: {have} {what} for {want}");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems)}");
		drawn.Should().BeGreaterThan(0);
		blocks.Should().BeGreaterThan(0);
	}

	/// <summary>STM refuses no comment of the cases written for the annotations, so each draws all that its source says.</summary>
	[VerifyTest]
	public void TheAnnotatedCasesHaveNoWarning()
	{
		var problems = new List<string>();
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("sequence/stm-sequence-", StringComparison.Ordinal)).ToList();
		foreach (var name in cases)
		{
			Host.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out _, out var diagnostics).Should().BeTrue(name);
			problems.AddRange(diagnostics.Select(d => $"{name}: {d}"));
		}

		cases.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>The oracle's facts and boxes of a diagram with annotations are those of the same diagram without a comment.</summary>
	[VerifyTest]
	public void AnAnnotatedDiagramIsInMermaidWhatItIsWithoutItsComments()
	{
		const string Annotated = "stm-sequence-declined-card";
		static string[] Lines(string file) => File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "sequence", file));
		Lines(Annotated + ".mmd").Where(l => !l.TrimStart().StartsWith("%%", StringComparison.Ordinal)).Should().Equal(Lines(Annotated + "-plain.mmd"));
		foreach (var kind in new[] { ".facts.txt", ".boxes.txt" })
		{
			static bool Hashed(string line) => line.StartsWith("# source ", StringComparison.Ordinal);
			var lines = Lines(Annotated + kind).Where(l => !Hashed(l)).ToList();
			lines.Count.Should().BeGreaterThan(5);
			lines.Should().Equal(Lines(Annotated + "-plain" + kind).Where(l => !Hashed(l)).ToList());
		}
	}
}
