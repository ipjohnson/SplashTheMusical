using System.Globalization;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Every flowchart case with an ELK recording drawn through the ported output glue of <c>render.ts</c>,
/// <see cref="Diagrams.Flowchart.FlowchartElk.Draw"/>: from ELK's recorded result, which is the ceiling of the engine,
/// and from the layered engine's result, as <see cref="Diagrams.Flowchart.FlowchartModule.Layout"/> draws it. With
/// <see cref="ElkDrawing.SvgFolderVariable"/> set it writes the SVGs for <c>raster.mjs</c>, and with
/// <see cref="ElkDrawing.ReportVariable"/> each case's differences, each in a folder or file named after the drawing.
/// </summary>
public class ElkDrawingTests
{
	/// <summary>
	/// The share of the cases that pass L0 to L3 when drawn from ELK's own result. It is the ceiling rollout step 12 can
	/// reach with an engine that reproduces ELK, and only rises.
	/// </summary>
	private const double L3Floor = 0.92;

	/// <summary>
	/// The share of the cases that pass L0 to L3 when drawn from the layered engine's layout, 77.4% at rollout step 12.
	/// The step's target is 85%, and it only rises.
	/// </summary>
	private const double EngineL3Floor = 0.774;

	private static readonly Lazy<List<ElkDrawingOutcome>> Outcomes = new(() => ElkDrawing.Run(CorpusCheck.CorpusRoot, ElkInputTests.Outcomes.Value));

	private static readonly Lazy<List<ElkDrawingOutcome>> EngineOutcomes = new(() => ElkDrawing.Run(CorpusCheck.CorpusRoot, ElkInputTests.Outcomes.Value, engine: true));

	[Test]
	public void EveryFlowchartRecordingDrawsThroughTheGlue()
	{
		var outcomes = Outcomes.Value;
		Write(outcomes, "recorded");
		var failed = outcomes.Where(o => o.Error is not null).Select(o => o.Case + ": " + o.Error).ToList();
		Verify(() => outcomes.Count >= 800);
		Verify(!failed.Any(), $"{string.Join('\n', failed)}");
	}

	[Test]
	public void TheDrawingsReachTheL3Floor()
	{
		var outcomes = Outcomes.Value;
		var share = (double)outcomes.Count(o => o.PassesL3) / outcomes.Count;
		Verify(share >= L3Floor, string.Create(CultureInfo.InvariantCulture, $"L3 {share:P1} of {outcomes.Count}, floor {L3Floor:P1}"));
	}

	[Test]
	public void EveryFlowchartRecordingDrawsWithTheEngine()
	{
		var outcomes = EngineOutcomes.Value;
		Write(outcomes, "engine");
		var failed = outcomes.Where(o => o.Error is not null).Select(o => o.Case + ": " + o.Error).ToList();
		Verify(() => outcomes.Count >= 800);
		Verify(!failed.Any(), $"{string.Join('\n', failed)}");
	}

	[Test]
	public void TheEngineDrawingsReachTheL3Floor()
	{
		var outcomes = EngineOutcomes.Value;
		var share = (double)outcomes.Count(o => o.PassesL3) / outcomes.Count;
		Verify(share >= EngineL3Floor, string.Create(CultureInfo.InvariantCulture, $"L3 {share:P1} of {outcomes.Count}, floor {EngineL3Floor:P1}"));
	}

	/// <param name="drawing"><c>recorded</c> or <c>engine</c>, the subfolder of the SVGs and the suffix of the report.</param>
	private static void Write(List<ElkDrawingOutcome> outcomes, string drawing)
	{
		if (Environment.GetEnvironmentVariable(ElkDrawing.SvgFolderVariable) is { Length: > 0 } root)
		{
			var folder = Path.Combine(root, drawing);
			foreach (var outcome in outcomes.Where(o => o.Svg is not null))
			{
				var path = Path.Combine(folder, outcome.Case + ".svg");
				Directory.CreateDirectory(Path.GetDirectoryName(path)!);
				File.WriteAllText(path, outcome.Svg);
			}
		}

		if (Environment.GetEnvironmentVariable(ElkDrawing.ReportVariable) is { Length: > 0 } report)
		{
			var lines = new List<string>();
			foreach (var outcome in outcomes)
			{
				var levels = outcome.Comparison is { } c ? string.Join(' ', c.Levels.Select(l => l.Level + "=" + l.Outcome)) : "error";
				lines.Add(string.Join('\t', "case", outcome.Case, outcome.InputSame ? "input-same" : "input-differs", outcome.PassesL3 ? "l3-pass" : "l3-fail", levels, outcome.Error ?? ""));
				foreach (var difference in outcome.Comparison?.Levels.SelectMany(l => l.Differences) ?? [])
				{
					lines.Add("\t" + difference);
				}
			}

			File.WriteAllLines(report + "." + drawing, lines);
		}
	}
}
