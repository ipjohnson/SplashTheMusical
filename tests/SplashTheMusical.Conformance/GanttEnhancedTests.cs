using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of a gantt chart draws every case of corpus/gantt that mermaid.js draws, in both outputs, with
/// no text over a bar it does not belong to, over another text or past the canvas.
/// </summary>
public class GanttEnhancedTests
{
	private static readonly Mermaid Host = new(new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = EnhancedGanttLook.Instance.Name }, looks: [EnhancedGanttLook.Instance]);

	[VerifyTest]
	public void EveryCaseDrawsWithItsTextsFree()
	{
		var mermaidLook = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var drawn = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("gantt/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (mermaidLook.Facts(source).Svg is null)
			{
				Draws(source, GanttFacts.OracleDay).Should().BeFalse(name);
				continue;
			}

			drawn++;
			var document = (GanttDocument)Host.Parse(source);
			var middle = Middle(document);
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				foreach (var now in new[] { GanttFacts.OracleDay, middle ?? GanttFacts.OracleDay }.Distinct())
				{
					var picture = new GanttPicture(Host.RenderSvg(document, new RenderOptions { Output = output, Now = now }));
					var at = $"{name} in {(output == SvgOutput.Attributes ? "attributes" : "stylesheet")} at {now:u}";
					problems.AddRange(picture.Problems().Select(p => $"{at}: {p}"));
					if (now == middle && document.TodayMarker != "off" && !picture.Markers.Any(m => m.Name == "stm-gantt-today"))
					{
						problems.Add($"{at}: no line for today");
					}

					var bars = GanttDb.Resolve(document, now.ToUnixTimeMilliseconds()).Tasks.Count(t => !t.Vert && t.StartTime is { } start && double.IsFinite(start));
					if (picture.Bars.Count != bars)
					{
						problems.Add($"{at}: {picture.Bars.Count} bars for {bars} tasks");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems)}");
		drawn.Should().BeGreaterThan(0);
	}

	/// <summary>STM refuses no comment of the cases written for the annotations, so each draws all that its source says.</summary>
	[VerifyTest]
	public void TheAnnotatedCasesHaveNoWarning()
	{
		var problems = new List<string>();
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("gantt/stm-gantt-", StringComparison.Ordinal)).ToList();
		foreach (var name in cases)
		{
			Host.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out _, out var diagnostics).Should().BeTrue(name);
			problems.AddRange(diagnostics.Select(d => $"{name}: {d}"));
		}

		cases.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>The oracle's facts and boxes of a chart with annotations are those of the same chart without a comment.</summary>
	[VerifyTest]
	public void AnAnnotatedChartIsInMermaidWhatItIsWithoutItsComments()
	{
		const string Annotated = "stm-gantt-shop-opens";
		static string[] Lines(string file) => File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "gantt", file));
		Lines(Annotated + ".mmd").Where(l => !l.TrimStart().StartsWith("%%", StringComparison.Ordinal)).Should().Equal(Lines(Annotated + "-plain.mmd"));
		foreach (var kind in new[] { ".facts.txt", ".boxes.txt" })
		{
			static bool Hashed(string line) => line.StartsWith("# source ", StringComparison.Ordinal);
			var lines = Lines(Annotated + kind).Where(l => !Hashed(l)).ToList();
			lines.Count.Should().BeGreaterThan(5);
			lines.Should().Equal(Lines(Annotated + "-plain" + kind).Where(l => !Hashed(l)).ToList());
		}
	}

	private static bool Draws(string source, DateTimeOffset now)
	{
		try
		{
			Host.RenderSvg(source, new RenderOptions { Now = now });
			return true;
		}
		catch (MermaidParseException)
		{
			return false;
		}
	}

	/// <summary>A time in the middle of the chart, where the line for today is drawn, or null for a chart with no time.</summary>
	private static DateTimeOffset? Middle(GanttDocument document)
	{
		double[] times = [.. GanttDb.Resolve(document, GanttFacts.OracleNow).Tasks
			.SelectMany(t => new[] { t.StartTime, t.EndTime }).OfType<double>().Where(double.IsFinite)];
		return times.Length == 0 ? null : DateTimeOffset.FromUnixTimeMilliseconds((long)((times.Min() + times.Max()) / 2));
	}
}
