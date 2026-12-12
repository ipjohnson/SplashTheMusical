using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine's end labels on every recorded flat ELK call with one: <see cref="EndLabelPreprocessor"/>,
/// <see cref="EndLabelSorter"/> and <see cref="EndLabelPostprocessor"/> must give every end label's box and the canvas
/// across the layers exactly.
/// </summary>
/// <remarks>
/// The state round the processors is <see cref="RrkSizeTests"/>'s: ELK's layers and order from the log, the new
/// engine's node sizes, ports and margins, and each node's place solved from the recording. Where no offset of the
/// graph holds the route ends across the layers exactly, the calls of #720 in <c>rrk-exact.txt</c>, the places across
/// the layers are ELK's only to their rounding, and so the label boxes and the canvas are compared across the layers to
/// within <see cref="RrkSizeTests.RoundingUnits"/> units in the last place, as the ends are. The canvas along the layers
/// comes from <see cref="OrthogonalEdgeRouter"/>, which <see cref="RrkRouteTests"/> holds. The labels of a self loop
/// are not end labels to these processors, because <c>SelfLoopPreProcessor</c> takes the loop out of the graph before
/// them and <c>SelfLoopRouter</c> places its labels, so they are not compared. Nor is the canvas of a call with a self
/// loop, whose margins <c>SelfLoopRouter</c> widens (#724).
/// </remarks>
public sealed class RrkEndLabelTests
{
	private const int MaxReported = 20;

	/// <summary>The cases whose canvas across the layers a dummy spans, and their issue.</summary>
	private const string ExactFile = "Fixtures/rrk-exact.txt";

	/// <summary>The issue of the calls whose canvas across the layers a dummy spans, which the assembled engine places.</summary>
	private const string DummyIssue = "#723";

	/// <summary>The two canvas cases of #584, whose canvas misses the cardinality beside the last edge in the current engine.</summary>
	private static readonly string[] CanvasCases =
	[
		"class/mermaider-i88-cardinality",
		"class/mermaider-spec-class-cardinality-beside-relation-label",
	];

	[Test]
	public void EveryFlatCallWithEndLabelsHasElksEndLabelBoxesAndCanvas()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var score = new RrkEndLabelScore();
		var problems = new List<string>();
		var spanned = new HashSet<string>(StringComparer.Ordinal);
		var calls = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!IsFlatWithEndLabels(call))
				continue;
			calls++;
			if (!logs.TryGetValue((name, record.Number), out var log))
			{
				problems.Add($"{name} layout {record.Number}: no log");
				continue;
			}

			var before = score.Problems.Count;
			var dummies = score.DummyCanvases;
			RrkSizeTests.Score(call, log, new RrkSizeTests.Stats(), [], score);
			if (score.DummyCanvases > dummies)
				spanned.Add(name);
			if (score.Problems.Count > before)
				problems.Add($"{name} layout {record.Number}: {string.Join("; ", score.Problems.Skip(before).Take(3))}");
		}

		var listed = ListedCases();
		problems.AddRange(spanned.Except(listed).Order(StringComparer.Ordinal).Select(c => $"{c} has a canvas across the layers that a dummy spans, and {ExactFile} does not list it under {DummyIssue}"));
		problems.AddRange(listed.Except(spanned).Order(StringComparer.Ordinal).Select(c => $"{c} is listed in {ExactFile} under {DummyIssue} and its canvas is not spanned by a dummy: remove it"));
		calls.Should().BeGreaterThan(0);
		score.Labels.Should().BeGreaterThan(0);
		score.Canvases.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {calls} flat calls with end labels differ; {score}");
	}

	[Test]
	[Arguments("class/mermaider-i88-cardinality")]
	[Arguments("class/mermaider-spec-class-cardinality-beside-relation-label")]
	public void TheCanvasOfACardinalityBesideTheLastEdgeIsElks(string name)
	{
		CanvasCases.Should().Contain(name);
		var log = ElkLogs.All().First(l => l.Case == name);
		var record = RrkCall.Records().First(r => r.Name == name).Record;
		var call = new RrkCall(record);
		call.Fill();
		var score = new RrkEndLabelScore();
		RrkSizeTests.Score(call, log, new RrkSizeTests.Stats(), [], score);
		score.Problems.Should().BeEmpty($"{string.Join('\n', score.Problems)}");
		score.Canvases.Should().Be(1);
		score.Rounded.Should().Be(0);
		score.Labels.Should().Be(2);
	}

	[Test]
	public void AnEndLabelOffElksIsReported()
	{
		var name = CanvasCases[0];
		var log = ElkLogs.All().First(l => l.Case == name);
		var record = RrkCall.Records().First(r => r.Name == name).Record;
		var call = new RrkCall(record);
		var (id, route) = call.Recorded.Edges.First(e => e.Value.Labels.Count > 1);
		var labels = route.Labels.ToList();
		var own = labels[1];
		labels[1] = own with { X = own.X + 1 };
		var edges = call.Recorded.Edges.ToDictionary(e => e.Key, e => e.Key == id ? route with { Labels = labels } : e.Value);
		var moved = new RrkCall(record, call.Recorded with { Edges = edges });
		moved.Fill();
		var score = new RrkEndLabelScore();
		RrkSizeTests.Score(moved, log, new RrkSizeTests.Stats(), [], score);
		score.Problems.Should().Contain($"{id} label 1 is ({own.X}, {own.Y}, {own.Width}, {own.Height}), not ({labels[1].X}, {labels[1].Y}, {labels[1].Width}, {labels[1].Height})", name);
	}

	/// <summary>The cases of <see cref="ExactFile"/> under the issue line of <see cref="DummyIssue"/>.</summary>
	private static HashSet<string> ListedCases()
	{
		var cases = new HashSet<string>(StringComparer.Ordinal);
		var under = false;
		foreach (var line in File.ReadLines(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", ExactFile)))
		{
			if (line.Length == 0 || line[0] == '#')
				continue;
			if (line.Contains(' ', StringComparison.Ordinal))
				under = line.StartsWith("bug " + DummyIssue + " ", StringComparison.Ordinal);
			else if (under)
				cases.Add(line);
		}

		return cases;
	}

	private static bool IsFlatWithEndLabels(RrkCall call) =>
		!call.Input.Root.Children.Any(n => n.Children.Count > 0)
		&& call.Fill().IsLayered(0)
		&& call.Input.Edges.Any(e => e.Labels.Any(l => l.Placement != LabelPlacement.Center));
}

/// <summary>The end label boxes and the canvas across the layers that <see cref="RrkSizeTests.Score"/> compares for <see cref="RrkEndLabelTests"/>.</summary>
internal sealed class RrkEndLabelScore
{
	public readonly List<string> Problems = [];
	public int Labels;
	public int Canvases;
	public int Rounded;
	public int SelfLoopCanvases;
	public int DummyCanvases;
	public int DummyEndCanvases;

	/// <summary>
	/// Compares each end label's box and the canvas across the layers with the recording: along the layers exactly, and
	/// across them exactly where <paramref name="exact"/>, else to within <see cref="RrkSizeTests.RoundingUnits"/>.
	/// </summary>
	public void Compare(RrkCall call, LayeredLayout layout, bool horizontal, bool exact, RrkCanvasAcross canvas, double recordedAcross)
	{
		Rounded += exact ? 0 : 1;
		if (call.Input.Edges.Any(e => e.Source == e.Target))
		{
			SelfLoopCanvases++;
		}
		else if (Same(canvas.Canvas, recordedAcross, exact))
		{
			Canvases++;
			DummyEndCanvases += canvas.DummyAtEnd ? 1 : 0;
		}
		else if (canvas.DummyAtEnd && canvas.DummyBeyond(call, horizontal))
		{
			DummyCanvases++;
		}
		else
		{
			Problems.Add($"the canvas is {canvas.Canvas} across the layers, not {recordedAcross}");
		}

		foreach (var edge in call.Input.Edges)
		{
			if (edge.Source == edge.Target || !call.Recorded.Edges.TryGetValue(edge.Id, out var route) || route.Labels.Count != edge.Labels.Length)
				continue;
			var own = layout.Edges[edge.Id].Labels;
			for (var i = 0; i < edge.Labels.Length; i++)
			{
				if (edge.Labels[i].Placement == LabelPlacement.Center)
					continue;
				Labels++;
				var (box, recorded) = (own[i], route.Labels[i]);
				var (along, recordedAlong) = horizontal ? (box.X, recorded.X) : (box.Y, recorded.Y);
				var (across, recordedAcrossLabel) = horizontal ? (box.Y, recorded.Y) : (box.X, recorded.X);
				if (along != recordedAlong || !Same(across, recordedAcrossLabel, exact) || box.Width != recorded.Width || box.Height != recorded.Height)
					Problems.Add($"{edge.Id} label {i} is ({box.X}, {box.Y}, {box.Width}, {box.Height}), not ({recorded.X}, {recorded.Y}, {recorded.Width}, {recorded.Height})");
			}
		}
	}

	private static bool Same(double own, double recorded, bool exact) =>
		RrkSizeTests.SameEnd(new LayeredPoint(0, own), new LayeredPoint(0, recorded), true, exact);

	public override string ToString() =>
		$"{Labels} end labels, {Canvases} canvases, {DummyEndCanvases} of them from the real nodes at the layers' ends, {SelfLoopCanvases} canvases of calls with a self loop and {DummyCanvases} spanned by a dummy not compared, {Rounded} calls held across the layers to their rounding";
}

/// <summary>
/// The canvas across the layers as <see cref="LayerSizeAndGraphHeightCalculator"/> gives it from the first and last
/// node of each layer. A dummy's place across the layers is <c>BKNodePlacer</c>'s, which the state of
/// <see cref="RrkSizeTests"/> does not hold (#720), so where a layer starts or ends with a dummy the canvas is the
/// calculator's arithmetic over the layers' real ends, and the real ends' span in the recording's coordinates tells
/// whether a dummy can reach past them.
/// </summary>
internal readonly record struct RrkCanvasAcross(double Canvas, bool DummyAtEnd, double RecordedLow, double RecordedHigh)
{
	public static RrkCanvasAcross Of(RrkCall call, RrkModel model, int top, List<int> layers, bool horizontal, double calculated)
	{
		var lists = model.Lists;
		var dummyAtEnd = layers.Any(l => lists.Count(model.LayerNodes(l)) > 0
			&& (model.TypeOf(lists.Get(model.LayerNodes(l), 0)) != NodeType.Normal || model.TypeOf(lists.Last(model.LayerNodes(l))) != NodeType.Normal));
		if (!dummyAtEnd)
			return new RrkCanvasAcross(calculated, false, 0, 0);
		var (minY, maxY) = (double.PositiveInfinity, double.NegativeInfinity);
		var (low, high) = (double.PositiveInfinity, double.NegativeInfinity);
		foreach (var layer in layers)
		{
			var nodes = model.LayerNodes(layer);
			if (lists.Count(nodes) == 0)
				continue;
			var first = lists.Get(nodes, 0);
			if (model.TypeOf(first) == NodeType.Normal)
			{
				var margin = model.NodeMargin[first * 4 + RrkModel.Top];
				minY = Math.Min(minY, model.NodeY[first] - margin);
				low = Math.Min(low, Recorded(call, model, first, horizontal) - margin);
			}

			var last = lists.Last(nodes);
			if (model.TypeOf(last) == NodeType.Normal)
			{
				var margin = model.NodeMargin[last * 4 + RrkModel.Bottom];
				maxY = Math.Max(maxY, model.NodeY[last] + model.NodeHeight[last] + margin);
				high = Math.Max(high, Recorded(call, model, last, horizontal) + model.NodeHeight[last] + margin);
			}
		}

		var padding = top * 4;
		return new RrkCanvasAcross(maxY - minY + model.GraphPadding[padding + RrkModel.Top] + model.GraphPadding[padding + RrkModel.Bottom], true, low, high);
	}

	/// <summary>Whether a recorded route point or centre label lies past the real ends' span, by more than an edge's thickness inside it.</summary>
	public bool DummyBeyond(RrkCall call, bool horizontal)
	{
		var (low, high) = (RecordedLow + 1, RecordedHigh - 1);
		foreach (var edge in call.Input.Edges)
		{
			if (!call.Recorded.Edges.TryGetValue(edge.Id, out var route))
				continue;
			if (route.Points.Any(p => (horizontal ? p.Y : p.X) < low || (horizontal ? p.Y : p.X) > high))
				return true;
			for (var i = 0; i < route.Labels.Count && i < edge.Labels.Length; i++)
			{
				var box = route.Labels[i];
				var (from, size) = horizontal ? (box.Y, box.Height) : (box.X, box.Width);
				if (edge.Labels[i].Placement == LabelPlacement.Center && (from < low || from + size > high))
					return true;
			}
		}

		return false;
	}

	private static double Recorded(RrkCall call, RrkModel model, int node, bool horizontal)
	{
		var box = call.Recorded.Nodes[call.Nodes[model.NodeOrigin(node)].Id];
		return horizontal ? box.Y : box.X;
	}
}
