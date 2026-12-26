using SplashTheMusical.Layout.Pele;

namespace SplashTheMusical.Tests.Layout.Pele;

/// <summary>
/// The engine's drawings of the corpus's flowcharts through <see cref="PeleGate"/>, the faults a drawing of
/// <c>layout: dread</c> must not have. The gate reads finished geometry alone.
/// </summary>
public class PeleGateTests
{
	[VerifyTest]
	public void EveryCorpusFlowchartPassesTheGate()
	{
		var scratch = new PeleScratch();
		var report = new SortedDictionary<string, int>(StringComparer.Ordinal);
		var failing = new List<string>();
		var graphs = 0;
		var passes = 0;
		foreach (var spec in GateGraphs.Graphs(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Pele", "graphs.txt"))))
		{
			var input = GateGraphs.Parse(spec);
			var gate = PeleGate.Measure(input, Lay(input, scratch));
			graphs++;
			passes += gate.Passes ? 1 : 0;
			foreach (var part in gate.ToString().Split(", "))
			{
				var at = part.LastIndexOf(' ');
				if (int.Parse(part[(at + 1)..], System.Globalization.CultureInfo.InvariantCulture) > 0)
				{
					report[part[..at]] = report.GetValueOrDefault(part[..at]) + 1;
				}
			}

			if (!gate.Passes && failing.Count < 12)
			{
				failing.Add($"{spec.Split('\n')[0]}: {gate}");
			}
		}

		graphs.Should().BeGreaterThan(1000);
		passes.Should().Be(graphs, $"{string.Join('\n', report.Select(p => $"{p.Key}: {p.Value} graphs"))}\n{string.Join('\n', failing)}");
	}

	/// <summary>The new engine's drawing of <paramref name="input"/>, with the rules and the separation <c>layout: dread</c> has.</summary>
	internal static GateResult Lay(GateInput input, PeleScratch scratch)
	{
		var d = Diagram(input);
		PeleDiagramLayout.Run(d, scratch);
		return Result(input, d);
	}

	/// <summary>What the new engine is given for <paramref name="input"/>.</summary>
	internal static PeleDiagram Diagram(GateInput input)
	{
		var d = new PeleDiagram(input.NodeCount, input.GroupCount, input.EdgeCount)
		{
			Direction = (int)input.Direction,
			Routing = PeleCrossings.Stepped,
			HeadRoom = 7,
			EdgeSpacing = 24,
			Centre = true,
			EndsInLine = true,
			Narrow = true,
			Pack = true,
			Square = true,
			ChoosePull = true,
		};
		d.Metrics.PortPitch = 24;
		d.Metrics.MinPitch = 24;
		d.Metrics.TrackPitch = 24;
		d.Metrics.TrackSpread = 24;
		for (var i = 0; i < input.NodeCount; i++)
		{
			d.NodeWidth[i] = input.NodeWidth[i];
			d.NodeHeight[i] = input.NodeHeight[i];
			d.NodeParent[i] = input.NodeGroup[i];
		}

		for (var j = 0; j < input.GroupCount; j++)
		{
			d.GroupParent[j] = input.GroupParent[j];
			d.GroupDirection[j] = input.GroupDirection[j];
			d.GroupPadTop[j] = input.GroupPadding[j];
			d.GroupPadRight[j] = input.GroupPadding[j];
			d.GroupPadBottom[j] = input.GroupPadding[j];
			d.GroupPadLeft[j] = input.GroupPadding[j];
			d.GroupTitleWidth[j] = input.GroupTitleWidth[j];
			d.GroupTitleHeight[j] = input.GroupTitleHeight[j];
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			d.EdgeSource[e] = input.EdgeSource[e] >= 0 ? input.EdgeSource[e] : input.NodeCount + input.EdgeSourceGroup[e];
			d.EdgeTarget[e] = input.EdgeTarget[e] >= 0 ? input.EdgeTarget[e] : input.NodeCount + input.EdgeTargetGroup[e];
			d.EdgeMinLen[e] = input.EdgeMinLength[e];
			d.EdgeStartMarker[e] = input.EdgeSourceMarker[e];
			d.EdgeEndMarker[e] = input.EdgeTargetMarker[e];
			var slot = e * GateInput.LabelSlots;
			if (input.LabelShown[slot] && input.LabelWidth[slot] > 0)
			{
				d.EdgeLabelWidth[e] = input.LabelWidth[slot];
				d.EdgeLabelHeight[e] = input.LabelHeight[slot];
			}

			if (input.LabelShown[slot + GateInput.TailLabel])
			{
				d.EdgeStartLabelWidth[e] = input.LabelWidth[slot + GateInput.TailLabel];
				d.EdgeStartLabelHeight[e] = input.LabelHeight[slot + GateInput.TailLabel];
			}

			if (input.LabelShown[slot + GateInput.HeadLabel])
			{
				d.EdgeEndLabelWidth[e] = input.LabelWidth[slot + GateInput.HeadLabel];
				d.EdgeEndLabelHeight[e] = input.LabelHeight[slot + GateInput.HeadLabel];
			}
		}

		return d;
	}

	// The engine's answer for `input` as a result of today's engine, which the gate reads.
	private static GateResult Result(GateInput input, PeleDiagram d)
	{
		var result = new GateResult();
		result.Reset(input.NodeCount, input.EdgeCount, input.GroupCount);
		result.Width = d.Width;
		result.Height = d.Height;
		for (var i = 0; i < input.NodeCount; i++)
		{
			result.NodeX[i] = d.NodeX[i];
			result.NodeY[i] = d.NodeY[i];
			result.NodeWidth[i] = input.NodeWidth[i];
			result.NodeHeight[i] = input.NodeHeight[i];
		}

		for (var j = 0; j < input.GroupCount; j++)
		{
			result.GroupFramed[j] = true;
			result.GroupLeft[j] = d.GroupX[j] - (d.GroupWidth[j] / 2);
			result.GroupTop[j] = d.GroupY[j] - (d.GroupHeight[j] / 2);
			result.GroupWidth[j] = d.GroupWidth[j];
			result.GroupHeight[j] = d.GroupHeight[j];
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			var route = d.EdgeRoute[e];
			for (var k = 0; k < route.Count; k += 3)
			{
				result.AddPoint(e, route.Values[k], route.Values[k + 1]);
			}

			var slot = e * GateInput.LabelSlots;
			if (d.EdgeLabelWidth[e] > 0)
			{
				result.LabelPlaced[slot] = true;
				result.LabelX[slot] = d.EdgeLabelX[e];
				result.LabelY[slot] = d.EdgeLabelY[e];
			}

			if (d.EdgeStartLabelWidth[e] > 0 && route.Count > 0)
			{
				result.LabelPlaced[slot + GateInput.TailLabel] = true;
				result.LabelX[slot + GateInput.TailLabel] = d.EdgeStartLabelX[e];
				result.LabelY[slot + GateInput.TailLabel] = d.EdgeStartLabelY[e];
			}

			if (d.EdgeEndLabelWidth[e] > 0 && route.Count > 0)
			{
				result.LabelPlaced[slot + GateInput.HeadLabel] = true;
				result.LabelX[slot + GateInput.HeadLabel] = d.EdgeEndLabelX[e];
				result.LabelY[slot + GateInput.HeadLabel] = d.EdgeEndLabelY[e];
			}
		}

		return result;
	}
}
