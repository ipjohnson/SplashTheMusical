using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of a sequence diagram draws every case of corpus/sequence without a block that mermaid.js draws, in
/// both outputs, with no text over a line, a card or another text. A case with a block draws in mermaid.js's layout.
/// </summary>
public class SequenceEnhancedTests
{
	private static readonly Mermaid Host = new(
		new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = EnhancedSequenceLook.Instance.Name },
		looks: [EnhancedSequenceLook.Instance]);

	[VerifyTest]
	public void EveryCaseWithoutABlockDrawsWithItsTextsFree()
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
				Host.RenderSvg(document).Should().NotContain("stm-seq-", name);
				continue;
			}

			drawn++;
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var picture = new SequencePicture(Host.RenderSvg(document, new RenderOptions { Output = output }));
				var at = $"{name} in {(output == SvgOutput.Attributes ? "attributes" : "stylesheet")}";
				problems.AddRange(picture.Problems().Select(p => $"{at}: {p}"));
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
}
