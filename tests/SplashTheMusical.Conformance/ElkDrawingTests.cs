using System.Collections.Concurrent;
using System.Globalization;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Every flowchart, state, class, ER, requirement, agentflow and usecase case with an ELK recording drawn through the ported output glue of
/// <c>render.ts</c>, <see cref="Diagrams.Flowchart.FlowchartElk.Draw"/>: from ELK's recorded result, which is the
/// ceiling of the engine, and from the layered engine's result, as each type's module draws it. With
/// <see cref="ElkDrawing.SvgFolderVariable"/> set it writes the SVGs for <c>raster.mjs</c>, and with
/// <see cref="ElkDrawing.ReportVariable"/> each case's differences, each in a folder or file named after the drawing.
/// </summary>
public class ElkDrawingTests
{
	/// <summary>
	/// The share of each type's cases that pass L0 to L3 when drawn from ELK's own result. It is the ceiling rollout steps
	/// 12 and 13 can reach with an engine that reproduces ELK, and only rises.
	/// </summary>
	private static readonly Dictionary<string, double> L3Floors = new(StringComparer.Ordinal)
	{
		["flowchart"] = 0.921,
		["state"] = 0.756,
		["class"] = 0.853,
		["er"] = 0.878,
		["requirement"] = 0.894,
		["agentflow"] = 0.989,
		["usecase"] = 1,
	};

	/// <summary>
	/// The share of each type's cases that pass L0 to L3 when drawn from the layered engine's layout, at the step that put
	/// the ports of crossed container borders into S5, for usecase at the step that read
	/// <c>elk.portAlignment.default</c> <c>CENTER</c> (#428), and for flowchart and state at the step that fixed their
	/// biggest drawing and raster-only causes. Each only rises.
	/// </summary>
	private static readonly Dictionary<string, double> EngineL3Floors = new(StringComparer.Ordinal)
	{
		["flowchart"] = 0.834,
		["state"] = 0.666,
		["class"] = 0.804,
		["er"] = 0.820,
		["requirement"] = 0.838,
		["agentflow"] = 0.927,
		["usecase"] = 0.821,
	};

	/// <summary>The fewest recordings each type has.</summary>
	private static readonly Dictionary<string, int> Counts = new(StringComparer.Ordinal)
	{
		["flowchart"] = 800,
		["state"] = 300,
		["class"] = 400,
		["er"] = 350,
		["requirement"] = 170,
		["agentflow"] = 190,
		["usecase"] = 110,
	};

	private static readonly ConcurrentDictionary<(string Type, bool Engine), Lazy<List<ElkDrawingOutcome>>> Drawn = new();

	private static List<ElkDrawingOutcome> Outcomes(string type, bool engine) =>
		Drawn.GetOrAdd((type, engine), key => new(() => ElkDrawing.Run(CorpusCheck.CorpusRoot, ElkInputTests.Outcomes.Value, key.Type, key.Engine))).Value;

	[Test]
	[Arguments("flowchart")]
	[Arguments("state")]
	[Arguments("class")]
	[Arguments("er")]
	[Arguments("requirement")]
	[Arguments("agentflow")]
	[Arguments("usecase")]
	public void EveryRecordingDrawsThroughTheGlue(string type)
	{
		var outcomes = Outcomes(type, engine: false);
		Write(outcomes, type, "recorded");
		var failed = outcomes.Where(o => o.Error is not null).Select(o => o.Case + ": " + o.Error).ToList();
		var least = Counts[type];
		outcomes.Count.Should().BeGreaterThanOrEqualTo(least);
		failed.Should().BeEmpty($"{string.Join('\n', failed)}");
	}

	[Test]
	[Arguments("flowchart")]
	[Arguments("state")]
	[Arguments("class")]
	[Arguments("er")]
	[Arguments("requirement")]
	[Arguments("agentflow")]
	[Arguments("usecase")]
	public void TheDrawingsReachTheL3Floor(string type)
	{
		var outcomes = Outcomes(type, engine: false);
		var share = (double)outcomes.Count(o => o.PassesL3) / outcomes.Count;
		var floor = L3Floors[type];
		share.Should().BeGreaterThanOrEqualTo(floor, string.Create(CultureInfo.InvariantCulture, $"{type} L3 {share:P1} of {outcomes.Count}, floor {floor:P1}"));
	}

	[Test]
	[Arguments("flowchart")]
	[Arguments("state")]
	[Arguments("class")]
	[Arguments("er")]
	[Arguments("requirement")]
	[Arguments("agentflow")]
	[Arguments("usecase")]
	public void EveryRecordingDrawsWithTheEngine(string type)
	{
		var outcomes = Outcomes(type, engine: true);
		Write(outcomes, type, "engine");
		var failed = outcomes.Where(o => o.Error is not null).Select(o => o.Case + ": " + o.Error).ToList();
		var least = Counts[type];
		outcomes.Count.Should().BeGreaterThanOrEqualTo(least);
		failed.Should().BeEmpty($"{string.Join('\n', failed)}");
	}

	[Test]
	[Arguments("flowchart")]
	[Arguments("state")]
	[Arguments("class")]
	[Arguments("er")]
	[Arguments("requirement")]
	[Arguments("agentflow")]
	[Arguments("usecase")]
	public void TheEngineDrawingsReachTheL3Floor(string type)
	{
		var outcomes = Outcomes(type, engine: true);
		var share = (double)outcomes.Count(o => o.PassesL3) / outcomes.Count;
		var floor = EngineL3Floors[type];
		share.Should().BeGreaterThanOrEqualTo(floor, string.Create(CultureInfo.InvariantCulture, $"{type} L3 {share:P1} of {outcomes.Count}, floor {floor:P1}"));
	}

	/// <param name="drawing"><c>recorded</c> or <c>engine</c>, the subfolder of the SVGs and the suffix of the report.</param>
	private static void Write(List<ElkDrawingOutcome> outcomes, string type, string drawing)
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

			File.WriteAllLines(report + "." + type + "." + drawing, lines);
		}
	}
}
