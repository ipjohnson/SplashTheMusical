using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of an XY chart draws every case of corpus/xychart that mermaid.js draws, in both outputs and in every
/// look, with each bar, point, target, event and callout at its value, in a colour that can be read, and no text cut or
/// over something else.
/// </summary>
public class XyChartEnhancedTests
{
	[VerifyTest]
	public void EveryCaseDrawsInEveryLookWithItsTextsFreeAndItsValuesInPlace()
	{
		var looks = new List<(IDiagramLook Look, string Background)> { (EnhancedXyChartLook.Instance, "#ffffff") };
		looks.AddRange(StmLook.All.Select(l => ((IDiagramLook)new EnhancedXyChartLook("enhanced-" + l.Name, l), l.Background)));
		var hosts = looks.ConvertAll(l => (Host: new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = l.Look.Name }, looks: [l.Look]), l.Look.Name, l.Background));
		var mermaidLook = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var (drawn, bars) = (0, 0);
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("xychart/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (mermaidLook.Facts(source).Svg is null)
			{
				continue;
			}

			drawn++;
			foreach (var (host, look, background) in hosts)
			{
				var document = (XyChartDocument)host.Parse(source)!;

				// A theme that the source names takes the place of the look's own, with its background.
				var page = source.Contains("theme: dark", StringComparison.Ordinal) ? "#333333"
					: source.Contains("theme: ", StringComparison.Ordinal) || source.Contains("'theme'", StringComparison.Ordinal) ? "#ffffff" : background;
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var picture = new XyChartPicture(host.RenderSvg(document, new RenderOptions { Output = output }), page);
					var orientation = source.Contains("chartOrientation: horizontal", StringComparison.Ordinal) || source.Contains("\"chartOrientation\": \"horizontal\"", StringComparison.Ordinal) ? "horizontal" : null;
					var db = XyChartDb.From(document, orientation);
					problems.AddRange(picture.Problems().Concat(picture.ValueProblems(db)).Concat(picture.AnnotationProblems(document, db)).Select(p => $"{name} in {look}, {output}: {p}"));
					bars += picture.Bars.Count;
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Take(60))}");
		drawn.Should().BeGreaterThan(0);
		bars.Should().BeGreaterThan(0);
	}

	/// <summary>STM refuses no comment of the cases written for the annotations, so each draws all that its source says.</summary>
	[VerifyTest]
	public void TheAnnotatedCasesHaveNoWarning()
	{
		var host = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
		var problems = new List<string>();
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("xychart/stm-xychart-", StringComparison.Ordinal)).ToList();
		foreach (var name in cases)
		{
			host.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out _, out var diagnostics).Should().BeTrue(name);
			problems.AddRange(diagnostics.Select(d => $"{name}: {d}"));
		}

		cases.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>The oracle's facts and boxes of a chart with annotations are those of the same chart without a comment.</summary>
	[VerifyTest]
	public void AnAnnotatedChartIsInMermaidWhatItIsWithoutItsComments()
	{
		const string Annotated = "stm-xychart-checkout";
		static string[] Lines(string file) => File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "xychart", file));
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
