using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of an ER diagram draws every case of corpus/er that mermaid.js's layout draws, in both outputs, with
/// no text over a line, a table or another text. Each line ends at the row of its foreign key where the source shows it, and
/// no other one points at a column. The area of each group holds its own tables and no other, and no line goes through its
/// title. The looks studio and midnight have other widths and corners than stm, and draw each case as well. A case that
/// asks for mermaid.js's handDrawn look keeps mermaid.js's layout in each of them.
/// </summary>
public class ErEnhancedTests
{
	private static readonly Mermaid Host = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	[VerifyTest]
	[Row("stm")]
	[Row("studio")]
	[Row("midnight")]
	public void EveryCaseDrawsWithItsTextsFreeAndItsLinesAtTheirRows(string look)
	{
		var mermaidLook = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var (drawn, atRows) = (0, 0);
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("er/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (mermaidLook.Facts(source).Svg is null || Host.Parse(source) is not ErDocument document)
			{
				continue;
			}

			if (MermaidConfig.Resolve(null, document, document.DiagramType).Look == "handDrawn")
			{
				if (Host.RenderSvg(document, new RenderOptions { Look = look }).Contains("stm-er-table", StringComparison.Ordinal))
				{
					problems.Add($"{name} in {look}: the handDrawn look is lost");
				}

				continue;
			}

			drawn++;
			var db = ErDb.From(document);
			atRows += ErForeignKeys.Of(db).Count(k => k is not null);
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var picture = new ErPicture(Host.RenderSvg(document, new RenderOptions { Look = look, Output = output }));
				var at = $"{name} in {look} in {(output == SvgOutput.Attributes ? "attributes" : "stylesheet")}";
				problems.AddRange(picture.Problems().Concat(picture.EndProblems(document)).Concat(picture.GroupProblems(document)).Concat(picture.TitleBoxes.Select(b => $"a line goes through {b}")).Select(p => $"{at}: {p}"));
				var tables = db.Entities.Where(e => !db.IsSubgraph(e.Name)).ToList();
				if (picture.Tables.Count != tables.Count || picture.Tables.Sum(t => t.Rows.Count) != tables.Sum(e => e.Attributes.Count))
				{
					problems.Add($"{at}: {picture.Tables.Count} tables for {tables.Count}, or not every column");
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems)}");
		drawn.Should().BeGreaterThan(0);
		atRows.Should().BeGreaterThan(0);
	}

	/// <summary>STM refuses no comment of the cases written for the annotations, so each draws all that its source says.</summary>
	[VerifyTest]
	public void TheAnnotatedCasesHaveNoWarning()
	{
		var problems = new List<string>();
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("er/stm-er-", StringComparison.Ordinal)).ToList();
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
		const string Annotated = "stm-er-library";
		static string[] Lines(string file) => File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "er", file));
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
