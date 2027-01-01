using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of an ER diagram draws every case of corpus/er that mermaid.js's layout draws, in both outputs, with
/// no text over a line, a table or another text. Each line ends at the row of its foreign key where the source shows it, and
/// no other one points at a column.
/// </summary>
public class ErEnhancedTests
{
	private static readonly Mermaid Host = new(
		new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = EnhancedErLook.Instance.Name },
		looks: [EnhancedErLook.Instance]);

	[VerifyTest]
	public void EveryCaseDrawsWithItsTextsFreeAndItsLinesAtTheirRows()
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

			drawn++;
			var db = ErDb.From(document);
			atRows += ErForeignKeys.Of(db).Count(k => k is not null);
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var picture = new ErPicture(Host.RenderSvg(document, new RenderOptions { Output = output }));
				var at = $"{name} in {(output == SvgOutput.Attributes ? "attributes" : "stylesheet")}";
				problems.AddRange(picture.Problems().Concat(picture.EndProblems(document)).Select(p => $"{at}: {p}"));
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
}
