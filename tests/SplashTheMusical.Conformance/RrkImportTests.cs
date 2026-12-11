using System.Globalization;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine's import and export on every recorded ELK call. Each layout run of the call is imported into the
/// model, the model takes every node's box, every route and every label box from the recording, and the export gives
/// the call's <see cref="LayeredLayout"/>, which must equal the recording in every number. The import is checked
/// against the input walked on its own, and the port lists of the flat calls against ELK's log.
/// </summary>
public sealed class RrkImportTests
{
	private const int MaxReported = 20;

	/// <summary>
	/// ELK's value of each <see cref="SpacingOption"/> for each set of spacing options mermaid gives a graph, as
	/// <c>LayeredSpacings</c> derives it: elkjs's <c>(default / 20) * base</c>, worked out in JavaScript.
	/// </summary>
	private static readonly Dictionary<(double Base, double? NodeNode, double? EdgeEdge, double? EdgeNodeBetweenLayers), double[]> Expected = new()
	{
		[(20, null, null, null)] = [20, 20, 10, 2, 10, 0, 5, 1, 1, 10, 10, 10, 10, 20],
		[(40, null, null, null)] = [40, 40, 20, 4, 20, 0, 10, 2, 2, 20, 20, 20, 20, 40],
		[(24, 50, 20, 30)] = [50, 24, 20, 2.4000000000000004, 12, 0, 6, 1.2000000000000002, 1.2000000000000002, 12, 12, 12, 30, 24],
		[(15, 15, null, null)] = [15, 15, 7.5, 1.5, 7.5, 0, 3.75, 0.75, 0.75, 7.5, 7.5, 7.5, 7.5, 15],
		[(15, 15, 20, 30)] = [15, 15, 20, 1.5, 7.5, 0, 3.75, 0.75, 0.75, 7.5, 7.5, 7.5, 30, 15],
	};

	[Test]
	public void TheExportOfEveryRecordedCallWithItsNodesAndRoutesSetFromTheRecordingEqualsTheRecordingInEveryNumber()
	{
		var problems = new List<string>();
		var calls = 0;
		foreach (var (name, record) in Records())
		{
			calls++;
			var call = new Call(record);
			call.Run(setFromRecording: true);
			if (FirstDifference(call.Export(), call.Recorded) is { } difference)
				problems.Add($"{name} layout {record.Number}: {difference}");
		}

		calls.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {calls} calls differ");
	}

	[Test]
	public void EachRunImportsItsNodesPortsEdgesLabelsSpacingsAndModelOrdersAndASecondImportAndExportAllocateNothing()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var calls = 0;
		foreach (var (name, record) in Records())
		{
			calls++;
			var call = new Call(record);
			var found = new List<string>();
			call.Run(setFromRecording: false, (run, graph) => CheckImport(call, run, graph, found));
			var runs = Enumerable.Range(0, call.Scratch.Graph.RunCount).Select(call.Scratch.Graph.Run).Select(run =>
				!call.Scratch.Graph.IsLayered(run) ? "other" : call.Scratch.Graph.Hierarchy(run) == HierarchyHandling.IncludeChildren ? "compound" : "flat");
			if (!logs.TryGetValue((name, record.Number), out var log))
				found.Add("no log");
			else if (!runs.SequenceEqual(LoggedRuns(log)))
				found.Add($"the runs are {string.Join(' ', runs)}, not {string.Join(' ', LoggedRuns(log))}");
			var allocated = call.Run(setFromRecording: false);
			if (allocated != 0)
				found.Add($"the second import and export allocated {allocated} bytes");
			problems.AddRange(found.Select(p => $"{name} layout {record.Number}: {p}"));
		}

		calls.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} problems");
	}

	[Test]
	public void ThePortListsAndNodeModelOrdersOfEveryFlatCallAgreeWithElksLog()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var flat = 0;
		foreach (var (name, record) in Records())
		{
			var call = new Call(record);
			if (call.Input.Root.Children.Any(n => n.Children.Count > 0))
				continue;
			flat++;
			if (!logs.TryGetValue((name, record.Number), out var log))
			{
				problems.Add($"{name} layout {record.Number}: no log");
				continue;
			}

			var found = new List<string>();
			call.Run(setFromRecording: false, (_, graph) => CheckAgainstLog(call, log, graph, found));
			problems.AddRange(found.Select(p => $"{name} layout {record.Number}: {p}"));
		}

		flat.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} problems in {flat} flat calls");
	}

	[Test]
	public void SolveFindsTheDoubleWhoseSumIsTheTarget()
	{
		var x = Solve(v => v + 24, 99.99999999999999, 99.99999999999999 - 24);
		(x + 24).Should().Be(99.99999999999999);
		var y = Solve(v => 0.1 + v, 0.30000000000000004, 0.30000000000000004 - 0.1);
		(0.1 + y).Should().Be(0.30000000000000004);
	}

	/// <summary>
	/// The kind of each layout run of ELK's log, in its order: <c>compound</c> for a run of ELK Layered that runs the
	/// compound graph preprocessor, <c>flat</c> for one that does not, and <c>other</c> for another algorithm.
	/// </summary>
	private static List<string> LoggedRuns(ElkLog log)
	{
		var runs = new List<string>();
		foreach (var task in log.Tasks)
		{
			if (task.Depth == 1)
				runs.Add(task.Name == "Layered layout" ? "flat" : "other");
			else if (task.Depth == 2 && task.Name == "Compound graph preprocessor" && runs.Count > 0)
				runs[^1] = "compound";
		}

		return runs;
	}

	private static IEnumerable<(string Name, ElkRecord Record)> Records()
	{
		foreach (var file in ElkRecords.Files(CorpusCheck.CorpusRoot, thirdParty: true))
		{
			var name = file[..^".elk.txt".Length];
			foreach (var record in ElkRecords.ReadLayered(Path.Combine(CorpusCheck.CorpusRoot, file)))
				yield return (name, record);
		}
	}

	/// <summary>One recorded call: its input in <see cref="RrkGraph"/>, its recorded layout, and its runs.</summary>
	private sealed class Call
	{
		public readonly ElkRecord Record;
		public readonly LayeredInput Input;
		public readonly LayeredLayout Recorded;
		public readonly List<LayeredNode> Nodes = [];
		public readonly RrkScratch Scratch = new();
		private readonly HashSet<string> _otherAlgorithm;

		public Call(ElkRecord record)
		{
			Record = record;
			Input = ElkLayeredInput.From(record.Input);
			Recorded = ElkDrawing.Result(record);
			_otherAlgorithm = [.. record.Input.Options
				.Where(o => o.OwnerKind == "node" && !o.IsProperty && o.Key == "elk.algorithm" && o.Value != "elk.layered")
				.Select(o => o.Owner)];
		}

		/// <summary>
		/// Fills the graph and lays out its runs in ELK's order: each run of ELK Layered is imported and exported, with
		/// every node, route and label set from the recording when <paramref name="setFromRecording"/>, and a run of
		/// another algorithm takes its result from the recording. Returns the bytes the imports and exports allocated.
		/// </summary>
		public long Run(bool setFromRecording, Action<int, int>? imported = null)
		{
			var graph = Scratch.Graph;
			RrkLayered.Fill(graph, Input, Nodes);
			for (var node = 0; node < Nodes.Count; node++)
			{
				if (_otherAlgorithm.Contains(Nodes[node].Id))
					graph.SetLayered(node, false);
			}

			var allocated = 0L;
			var runs = graph.LayoutRuns();
			for (var i = 0; i < runs; i++)
			{
				var run = graph.Run(i);
				if (!graph.IsLayered(run))
				{
					CopyRun(run);
					continue;
				}

				var model = Scratch.Model;
				var before = GC.GetAllocatedBytesForCurrentThread();
				model.Reset();
				var top = Scratch.Importer.ImportGraph(graph, model, run);
				allocated += GC.GetAllocatedBytesForCurrentThread() - before;
				imported?.Invoke(run, top);
				if (setFromRecording)
					SetFromRecording(model);
				before = GC.GetAllocatedBytesForCurrentThread();
				Scratch.Transferrer.ApplyLayout(model, graph, top);
				allocated += GC.GetAllocatedBytesForCurrentThread() - before;
			}

			return allocated;
		}

		public LayeredLayout Export() => RrkLayered.Layout(Scratch.Graph, Nodes, Input);

		/// <summary>The result of a run of <c>elk.box</c> or <c>elk.rectpacking</c>, which the new engine does not lay out, from the recording.</summary>
		private void CopyRun(int run)
		{
			var graph = Scratch.Graph;
			SetBox(run, Recorded.Nodes[Nodes[run].Id], position: false);
			for (var child = graph.FirstChild(run); child >= 0; child = graph.NextSibling(child))
				SetBox(child, Recorded.Nodes[Nodes[child].Id], position: true);
		}

		private void SetBox(int node, LayeredBox box, bool position)
		{
			var graph = Scratch.Graph;
			if (position)
			{
				graph.X[node] = box.X;
				graph.Y[node] = box.Y;
			}

			graph.Width[node] = box.Width;
			graph.Height[node] = box.Height;
		}

		/// <summary>
		/// Sets the run's model to the recording: each graph's size, each node's position and, where the export writes it,
		/// its size, each edge's bend points and its ports' anchors, and each label's box, each solved so that the export's
		/// own arithmetic gives the recorded number.
		/// </summary>
		private void SetFromRecording(RrkModel model)
		{
			var graph = Scratch.Graph;
			var transferrer = Scratch.Transferrer;
			for (var g = 0; g < model.GraphCount; g++)
			{
				if (model.ParentNode(g) < 0)
				{
					var box = Recorded.Nodes[Nodes[model.GraphOrigin(g)].Id];
					var (left, right) = (model.GraphPadding[g * 4 + RrkModel.Left], model.GraphPadding[g * 4 + RrkModel.Right]);
					var (top, bottom) = (model.GraphPadding[g * 4 + RrkModel.Top], model.GraphPadding[g * 4 + RrkModel.Bottom]);
					model.GraphWidth[g] = Solve(w => { model.GraphWidth[g] = w; return model.ActualWidth(g); }, box.Width, box.Width - left - right);
					model.GraphHeight[g] = Solve(h => { model.GraphHeight[g] = h; return model.ActualHeight(g); }, box.Height, box.Height - top - bottom);
				}
			}

			for (var node = 0; node < model.NodeCount; node++)
			{
				var origin = model.NodeOrigin(node);
				if (origin < 0)
					continue;
				var box = Recorded.Nodes[Nodes[origin].Id];
				var g = model.NodeGraph(node);
				var (offsetX, offsetY) = (ElkGraphLayoutTransferrer.OffsetX(model, g), ElkGraphLayoutTransferrer.OffsetY(model, g));
				model.NodeX[node] = Solve(x => x + offsetX, box.X, box.X - offsetX);
				model.NodeY[node] = Solve(y => y + offsetY, box.Y, box.Y - offsetY);
				if (graph.HasSizeConstraints(origin) || model.NestedGraph(node) >= 0)
				{
					model.NodeWidth[node] = box.Width;
					model.NodeHeight[node] = box.Height;
				}
			}

			for (var edge = 0; edge < model.EdgeCount; edge++)
			{
				var origin = model.EdgeOrigin(edge);
				if (origin < 0 || !Recorded.Edges.TryGetValue(Input.Edges[origin].Id, out var route) || route.Points.Count < 2)
					continue;
				var (edgeX, edgeY) = (transferrer.EdgeOffsetX(model, edge), transferrer.EdgeOffsetY(model, edge));
				var collecting = ElkGraphLayoutTransferrer.CollectingGraph(model, edge);
				var (offsetX, offsetY) = (ElkGraphLayoutTransferrer.OffsetX(model, collecting), ElkGraphLayoutTransferrer.OffsetY(model, collecting));
				var points = route.Points;
				for (var i = 1; i < points.Count - 1; i++)
				{
					var point = points[i];
					var bend = model.AddPoint(Solve(x => x + edgeX, point.X, point.X - edgeX), Solve(y => y + edgeY, point.Y, point.Y - edgeY));
					model.Lists.Add(model.BendPoints(edge), bend);
				}

				var (source, target) = (model.Source(edge), model.Target(edge));
				// A port at minus its node's position makes its absolute anchor its anchor, so an end solves as a bend point does.
				var (sourceNode, targetNode) = (model.PortNode(source), model.PortNode(target));
				var into = model.IsDescendant(targetNode, sourceNode);
				model.PortX[source] = into ? 0 : -model.NodeX[sourceNode];
				model.PortY[source] = into ? 0 : -model.NodeY[sourceNode];
				model.PortX[target] = -model.NodeX[targetNode];
				model.PortY[target] = -model.NodeY[targetNode];
				var (start, end) = (points[0], points[^1]);
				model.PortAnchorX[source] = Solve(
					a => { model.PortAnchorX[source] = a; return ElkGraphLayoutTransferrer.SourcePointX(model, edge, offsetX) + edgeX; },
					start.X,
					start.X - edgeX - (ElkGraphLayoutTransferrer.SourcePointX(model, edge, offsetX) - model.PortAnchorX[source]));
				model.PortAnchorY[source] = Solve(
					a => { model.PortAnchorY[source] = a; return ElkGraphLayoutTransferrer.SourcePointY(model, edge, offsetY) + edgeY; },
					start.Y,
					start.Y - edgeY - (ElkGraphLayoutTransferrer.SourcePointY(model, edge, offsetY) - model.PortAnchorY[source]));
				model.PortAnchorX[target] = Solve(
					a => { model.PortAnchorX[target] = a; return ElkGraphLayoutTransferrer.TargetPointX(model, edge) + edgeX; },
					end.X,
					end.X - edgeX - (ElkGraphLayoutTransferrer.TargetPointX(model, edge) - model.PortAnchorX[target]));
				model.PortAnchorY[target] = Solve(
					a => { model.PortAnchorY[target] = a; return ElkGraphLayoutTransferrer.TargetPointY(model, edge) + edgeY; },
					end.Y,
					end.Y - edgeY - (ElkGraphLayoutTransferrer.TargetPointY(model, edge) - model.PortAnchorY[target]));

				var labels = model.EdgeLabels(edge);
				for (var i = 0; i < model.Lists.Count(labels); i++)
				{
					var label = model.Lists.Get(labels, i);
					var box = route.Labels[model.LabelOrigin(label) - graph.EdgeFirstLabel(origin)];
					model.LabelX[label] = Solve(x => x + edgeX, box.X, box.X - edgeX);
					model.LabelY[label] = Solve(y => y + edgeY, box.Y, box.Y - edgeY);
					model.LabelWidth[label] = box.Width;
					model.LabelHeight[label] = box.Height;
				}
			}
		}
	}

	/// <summary>
	/// The double <c>x</c> near <paramref name="guess"/> for which <paramref name="f"/>, which does not decrease, gives
	/// <paramref name="target"/>, found a step of one unit in the last place at a time. When there is none, the guess,
	/// so that the export shows the difference.
	/// </summary>
	private static double Solve(Func<double, double> f, double target, double guess)
	{
		var x = guess;
		for (var step = 0; step < 64; step++)
		{
			var y = f(x);
			if (y == target)
				return x;
			x = y < target ? Math.BitIncrement(x) : Math.BitDecrement(x);
		}

		f(guess);
		return guess;
	}

	/// <summary>The first number in which two layouts differ, with both values, or null when they are equal in every number.</summary>
	private static string? FirstDifference(LayeredLayout actual, LayeredLayout recorded)
	{
		foreach (var (id, box) in recorded.Nodes)
		{
			if (!actual.Nodes.TryGetValue(id, out var own))
				return $"no box of {id}";
			if (BoxDifference(own, box) is { } difference)
				return $"{id}: {difference}";
		}

		if (actual.Nodes.Keys.FirstOrDefault(id => !recorded.Nodes.ContainsKey(id)) is { } extra)
			return $"a box of {extra}, which the recording does not have";

		foreach (var (id, route) in recorded.Edges)
		{
			if (!actual.Edges.TryGetValue(id, out var own))
				return $"no route of {id}";
			if (own.Container != route.Container)
				return $"{id} is in {own.Container}, not {route.Container}";
			if (own.Points.Count != route.Points.Count)
				return $"{id} has {own.Points.Count} points, not {route.Points.Count}";
			for (var i = 0; i < route.Points.Count; i++)
			{
				if (own.Points[i].X != route.Points[i].X || own.Points[i].Y != route.Points[i].Y)
					return $"point {i} of {id} is {Point(own.Points[i])}, not {Point(route.Points[i])}";
			}

			if (own.Labels.Count != route.Labels.Count)
				return $"{id} has {own.Labels.Count} labels, not {route.Labels.Count}";
			for (var i = 0; i < route.Labels.Count; i++)
			{
				if (BoxDifference(own.Labels[i], route.Labels[i]) is { } difference)
					return $"label {i} of {id}: {difference}";
			}
		}

		return actual.Edges.Keys.FirstOrDefault(id => !recorded.Edges.ContainsKey(id)) is { } more
			? $"a route of {more}, which the recording does not have"
			: null;
	}

	private static string? BoxDifference(LayeredBox own, LayeredBox recorded) =>
		own.X == recorded.X && own.Y == recorded.Y && own.Width == recorded.Width && own.Height == recorded.Height
			? null
			: $"{Box(own)}, not {Box(recorded)}";

	private static string Box(LayeredBox box) =>
		string.Create(CultureInfo.InvariantCulture, $"({box.X:R}, {box.Y:R}, {box.Width:R}, {box.Height:R})");

	private static string Point(LayeredPoint point) => string.Create(CultureInfo.InvariantCulture, $"({point.X:R}, {point.Y:R})");

	private static List<int> Items(RrkModel model, int list) =>
		[.. Enumerable.Range(0, model.Lists.Count(list)).Select(index => model.Lists.Get(list, index))];

	/// <summary>
	/// Checks a run's model against the input: each graph holds its container's children in order with their sizes,
	/// spacings and padding; each node has one port per end of the edges the run takes, on the sides of the direction;
	/// each edge has the labels ELK imports; the model orders count the root's children and the root run's edges; and
	/// each graph has the properties its edges give it.
	/// </summary>
	private static void CheckImport(Call call, int run, int top, List<string> problems)
	{
		var model = call.Scratch.Model;
		var graph = call.Scratch.Graph;
		var root = run == 0;
		for (var g = top; g < model.GraphCount; g++)
		{
			var owner = call.Nodes[model.GraphOrigin(g)];
			var options = owner.Graph!;
			var key = (options.SpacingBase, options.NodeNode, options.EdgeEdge, options.EdgeNodeBetweenLayers);
			model.NodeTypeSpacings.Prepare(g);
			var spacings = Enumerable.Range(0, RrkModel.SpacingOptions).Select(o => model.Spacing(g, (SpacingOption)o)).ToList();
			if (!Expected.TryGetValue(key, out var expected))
				problems.Add($"no expected spacings for {key}");
			else if (!spacings.SequenceEqual(expected))
				problems.Add($"the spacings of {owner.Id} are {string.Join(' ', spacings)}");

			var padding = options.Padding ?? LayeredPadding.Default;
			var label = options.Header is { Height: > 0 } header ? header.Height + 5 : 0;
			double[] pads = [padding.Top + label, padding.Bottom, padding.Left, padding.Right];
			if (!Enumerable.Range(0, 4).Select(i => model.GraphPadding[g * 4 + i]).SequenceEqual(pads))
				problems.Add($"the padding of {owner.Id} is not {string.Join(' ', pads)}");
			if (model.GraphDirection(g) != Direction(call.Nodes[run].Graph!.Direction))
				problems.Add($"the graph of {owner.Id} is {model.GraphDirection(g)}");

			var members = Items(model, model.LayerlessNodes(g));
			if (!members.Select(n => call.Nodes[model.NodeOrigin(n)].Id).SequenceEqual(owner.Children.Select(c => c.Id)))
			{
				problems.Add($"{owner.Id}'s graph does not hold its children in order");
				continue;
			}

			foreach (var node in members)
			{
				var origin = model.NodeOrigin(node);
				if (model.NodeWidth[node] != graph.Width[origin] || model.NodeHeight[node] != graph.Height[origin])
					problems.Add($"{call.Nodes[origin].Id} is not {graph.Width[origin]} by {graph.Height[origin]}");
				var order = root && model.NodeGraph(node) == top ? members.IndexOf(node) : -1;
				if (model.NodeModelOrder(node) != order)
					problems.Add($"{call.Nodes[origin].Id} has the model order {model.NodeModelOrder(node)}, not {order}");
				var nested = model.NestedGraph(node);
				var included = call.Nodes[origin].Graph is { Hierarchy: LayeredHierarchy.IncludeChildren } && graph.IsLayered(origin);
				if ((nested >= 0) != included || model.IsCompound(node) != call.Nodes[origin].Children.Count > 0)
					problems.Add($"{call.Nodes[origin].Id} has the nested graph {nested}");
			}

			if (root && g == top && model.MaxModelOrderNodes(g) != members.Count)
				problems.Add($"the root graph's MAX_MODEL_ORDER_NODES is {model.MaxModelOrderNodes(g)}, not {members.Count}");
		}

		var properties = new int[model.GraphCount];
		for (var edge = 0; edge < model.EdgeCount; edge++)
		{
			var origin = model.EdgeOrigin(edge);
			var id = call.Input.Edges[origin].Id;
			var (source, target) = (model.Source(edge), model.Target(edge));
			if (call.Nodes[model.NodeOrigin(model.PortNode(source))].Id != call.Input.Edges[origin].Source
				|| call.Nodes[model.NodeOrigin(model.PortNode(target))].Id != call.Input.Edges[origin].Target
				|| !Items(model, model.Outgoing(source)).SequenceEqual([edge]) || !Items(model, model.Incoming(target)).SequenceEqual([edge])
				|| Items(model, model.Incoming(source)).Count != 0 || Items(model, model.Outgoing(target)).Count != 0)
				problems.Add($"the edge {id} does not join its ends through ports of its own");
			if (model.EdgeModelOrder(edge) != (root ? edge : -1))
				problems.Add($"the edge {id} has the model order {model.EdgeModelOrder(edge)}");

			var side = Direction(call.Nodes[run].Graph!.Direction) switch
			{
				Layout.Rrk.Direction.Up => PortSide.North,
				Layout.Rrk.Direction.Right => PortSide.East,
				Layout.Rrk.Direction.Left => PortSide.West,
				_ => PortSide.South,
			};
			if (model.Side(source) != side || model.Side(target) != Opposed(side))
				problems.Add($"the ports of {id} are on {model.Side(source)} and {model.Side(target)}");

			var (from, to) = (graph.Source(origin), graph.Target(origin));
			var holder = graph.IsDescendant(to, from) ? from : graph.IsDescendant(from, to) ? to : graph.Container(origin);
			var lgraph = holder == run ? top : model.NestedGraph(call.Scratch.Importer.LNodeOf(holder));
			if (model.PortNode(source) == model.PortNode(target))
				properties[lgraph] |= 1 << (int)GraphProperties.SelfLoops;

			var imported = call.Input.Edges[origin].Labels.Where(l => l.Width > 0 || l.Height > 0 || l.Blank).ToList();
			var labels = Items(model, model.EdgeLabels(edge));
			if (!labels.Select(l => (model.LabelWidth[l], model.LabelHeight[l])).SequenceEqual(imported.Select(l => (l.Width, l.Height))))
				problems.Add($"the labels of {id} differ");
			foreach (var l in imported)
				properties[lgraph] |= 1 << (int)(l.Placement == LabelPlacement.Center ? GraphProperties.CenterLabels : GraphProperties.EndLabels);
		}

		for (var g = top; g < model.GraphCount; g++)
		{
			if (model.GraphPropertyBits(g) != properties[g])
				problems.Add($"the graph of {call.Nodes[model.GraphOrigin(g)].Id} has the properties {model.GraphPropertyBits(g)}, not {properties[g]}");
		}
	}

	/// <summary>
	/// Checks a flat call's root graph against ELK's log after <c>SortByInputModelProcessor</c>. Each node's ports, as
	/// pairs of a direction and the node at the other end, equal the import's, with the edge of each port pointing to the
	/// later of the logged layers of its ends, and its other end a dummy unless the edge spans one layer without a centre
	/// label. Self loops have left the graph by then. In each logged layer without a dummy, where
	/// <c>ModelOrderNodeComparator</c> compares model orders alone, the nodes are in the order of their model orders.
	/// </summary>
	private static void CheckAgainstLog(Call call, ElkLog log, int top, List<string> problems)
	{
		if (log.Tasks.FirstOrDefault(t => t.Sorted is not null)?.Sorted is not { } sorted)
		{
			problems.Add("the log has no sorted layers");
			return;
		}

		var model = call.Scratch.Model;
		var layerOf = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var layer = 0; layer < sorted.Layers.Count; layer++)
		{
			var real = sorted.Layers[layer].Where(n => n.Id is not null).Select(n => n.Id!).ToList();
			foreach (var node in real)
				layerOf[node] = layer;
			var lnodes = real.Select(id => call.Nodes.FindIndex(m => m.Id == id)).Select(n => n < 0 ? -1 : call.Scratch.Importer.LNodeOf(n)).ToList();
			if (lnodes.Contains(-1))
			{
				problems.Add($"layer {layer} holds {string.Join(' ', real)}, not all of them nodes of the run");
				continue;
			}

			var orders = lnodes.Select(model.NodeModelOrder).ToList();
			if (real.Count == sorted.Layers[layer].Count && !orders.SequenceEqual(orders.Order()))
				problems.Add($"layer {layer} holds the model orders {string.Join(' ', orders)}");
		}

		var logged = sorted.Ports.Where(p => p.Node.Id is not null).ToDictionary(p => p.Node.Id!, StringComparer.Ordinal);
		foreach (var lnode in Items(model, model.LayerlessNodes(top)))
		{
			var id = call.Nodes[model.NodeOrigin(lnode)].Id;
			if (!logged.TryGetValue(id, out var ports))
			{
				problems.Add($"the log has no ports of {id}");
				continue;
			}

			var expected = new List<string>();
			foreach (var port in Items(model, model.Ports(lnode)))
			{
				var edge = model.Lists.Count(model.Outgoing(port)) > 0 ? model.Lists.Get(model.Outgoing(port), 0) : model.Lists.Get(model.Incoming(port), 0);
				var (source, target) = (model.PortNode(model.Source(edge)), model.PortNode(model.Target(edge)));
				if (source == target)
					continue;
				var other = call.Nodes[model.NodeOrigin(source == lnode ? target : source)].Id;
				if (!layerOf.TryGetValue(id, out var here) || !layerOf.TryGetValue(other, out var there))
				{
					problems.Add($"the log has no layer of {id} or {other}");
					continue;
				}

				var centre = Items(model, model.EdgeLabels(edge)).Any(l =>
					call.Scratch.Graph.Placement(model.LabelOrigin(l)) == EdgeLabelPlacement.Center);
				var neighbour = Math.Abs(here - there) == 1 && !centre ? other : "dummy";
				expected.Add($"{(here < there ? ">>" : "<<")} {neighbour}");
			}

			var actual = ports.Ports.Select(p => $"{p.Arrow} {p.OtherNode?.Id ?? "dummy"}").ToList();
			if (!expected.Order(StringComparer.Ordinal).SequenceEqual(actual.Order(StringComparer.Ordinal)))
				problems.Add($"the ports of {id} are [{string.Join(", ", actual)}], not [{string.Join(", ", expected)}]");
		}
	}

	private static Layout.Rrk.Direction Direction(LayeredDirection direction) => direction switch
	{
		LayeredDirection.Up => Layout.Rrk.Direction.Up,
		LayeredDirection.Right => Layout.Rrk.Direction.Right,
		LayeredDirection.Left => Layout.Rrk.Direction.Left,
		_ => Layout.Rrk.Direction.Down,
	};

	private static PortSide Opposed(PortSide side) => side switch
	{
		PortSide.North => PortSide.South,
		PortSide.South => PortSide.North,
		PortSide.East => PortSide.West,
		_ => PortSide.East,
	};
}
