using System.Text;
using SplashTheMusical.Layout.Cose;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Fcose;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Layout.Sankey;
using SplashTheMusical.Layout.Swimlane;
using SplashTheMusical.Layout.Treemaps;
using SplashTheMusical.Layout.Venn;
using SplashTheMusical.Tests.Transpile.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Transpile.Probe;

/// <summary>
/// Runs each layout of src/SplashTheMusical.Layout on a small input and gives what it places as lines of text, so that
/// InauguralSwim's TypeScript, Dart and Java of the layout project can be held to .NET's lines. The probe calls only the
/// layout project and keeps to InauguralSwim's subset: no LINQ, no file or console, and every number written by
/// <see cref="JsNumber"/>. The lines of DeathRattleDazzle, named <c>dread</c>, are <see cref="DreadProbe"/>'s, which
/// InauguralSwim builds as a unit of its own beside the engine.
/// </summary>
internal static class LayoutProbe
{
	public static List<string> Lines()
	{
		var lines = new List<string>();
		DagreLines(lines);
		CoseLines(lines);
		FcoseLines(lines);
		SwimlaneLines(lines);
		VennLines(lines);
		SankeyLines(lines);
		TreemapLines(lines);
		RoughLines(lines);
		PathsLines(lines);
		foreach (var line in DreadProbe.Lines())
		{
			lines.Add(line);
		}

		return lines;
	}

	private static string N(double value) => JsNumber.ToString(value);

	private static string Maybe(double? value) => value is null ? "-" : JsNumber.ToString(value.Value);

	private static void DagreLines(List<string> lines)
	{
		List<DagreNodeInput> nodes =
		[
			new DagreNodeInput("group", null, 0, 0),
			new DagreNodeInput("a", "group", 60, 30),
			new DagreNodeInput("b", "group", 40, 40),
			new DagreNodeInput("c", null, 80, 24),
			new DagreNodeInput("d", null, 50, 30),
			new DagreNodeInput("e", null, 30, 30),
		];
		List<DagreEdgeInput> edges =
		[
			new DagreEdgeInput("a", "b", null),
			new DagreEdgeInput("b", "c", "label", 1, 1, 36, 14),
			new DagreEdgeInput("a", "d", null),
			new DagreEdgeInput("d", "e", null),
			new DagreEdgeInput("e", "a", null),
			new DagreEdgeInput("c", "c", null),
		];
		var options = new DagreOptions("tb", 40, 10, 50, 8, 8);
		var graph = DagreLayout.Run(new DagreInput(options, nodes, edges));
		lines.Add($"dagre graph {N(graph.Label.Width)} {N(graph.Label.Height)}");
		string[] ids = ["group", "a", "b", "c", "d", "e"];
		foreach (var id in ids)
		{
			var node = graph.Node(graph.NodeHandle(id));
			lines.Add($"dagre node {id} {N(node.X)} {N(node.Y)} {N(node.Width)} {N(node.Height)}");
		}

		foreach (var input in edges)
		{
			var handle = graph.FindEdge(graph.NodeHandle(input.V), graph.NodeHandle(input.W), input.Name);
			var edge = graph.Edge(handle);
			var text = new StringBuilder();
			text.Append("dagre edge ").Append(input.V).Append(' ').Append(input.W);
			if (edge.HasPosition)
			{
				text.Append(" label ").Append(N(edge.X)).Append(' ').Append(N(edge.Y));
			}

			var points = edge.Points;
			if (points is not null)
			{
				foreach (var point in points)
				{
					text.Append(' ').Append(N(point.X)).Append(',').Append(N(point.Y));
				}
			}

			lines.Add(text.ToString());
		}
	}

	private static void CoseLines(List<string> lines)
	{
		List<CoseLayoutNode> nodes =
		[
			new CoseLayoutNode("root", 80, 40),
			new CoseLayoutNode("one", 60, 30),
			new CoseLayoutNode("two", 60, 30),
			new CoseLayoutNode("three", 70, 30),
			new CoseLayoutNode("four", 50, 30),
			new CoseLayoutNode("five", 50, 30),
		];
		List<CoseLayoutEdge> edges =
		[
			new CoseLayoutEdge("e1", "root", "one"),
			new CoseLayoutEdge("e2", "root", "two"),
			new CoseLayoutEdge("e3", "root", "three"),
			new CoseLayoutEdge("e4", "two", "four"),
			new CoseLayoutEdge("e5", "two", "five"),
			new CoseLayoutEdge("e6", "one", "three"),
		];
		var (placed, routes) = CoseBilkentLayout.Execute(nodes, edges, new CoseRandom());
		foreach (var node in placed)
		{
			lines.Add($"cose node {node.Id} {N(node.X)} {N(node.Y)}");
		}

		foreach (var edge in routes)
		{
			lines.Add($"cose edge {edge.Id} {N(edge.StartX)},{N(edge.StartY)} {N(edge.MidX)},{N(edge.MidY)} {N(edge.EndX)},{N(edge.EndY)}");
		}
	}

	private static void FcoseLines(List<string> lines)
	{
		List<FcoseNode> nodes =
		[
			new FcoseNode("db", null, 80, 0, 0),
			new FcoseNode("api", null, 80, 0, 0),
			new FcoseNode("web", null, 80, 0, 0),
			new FcoseNode("cache", null, 80, 0, 0),
			new FcoseNode("queue", null, 80, 0, 0),
		];
		List<FcoseEdge> edges =
		[
			new FcoseEdge("web", "api", 120, 0.45),
			new FcoseEdge("api", "db", 120, 0.45),
			new FcoseEdge("api", "cache", 120, 0.45),
			new FcoseEdge("api", "queue", 120, 0.45),
		];
		List<string> column = ["db", "cache"];
		List<IReadOnlyList<string>> vertical = [column];
		List<FcoseRelativeConstraint> relative = [new FcoseRelativeConstraint(true, "web", "api", 160)];
		var constraints = new FcoseConstraints { Vertical = vertical, Relative = relative };
		var options = new FcoseLayoutOptions { Randomize = true };
		var graph = new FcoseGraph(nodes, edges);
		var centers = FcoseLayout.Run(graph, constraints, options, CoseRandom.Mulberry32(7), 0, 0);
		for (var i = 0; i < nodes.Count; i++)
		{
			lines.Add($"fcose node {nodes[i].Id} {N(centers[i].X)} {N(centers[i].Y)}");
		}
	}

	private static void SwimlaneLines(List<string> lines)
	{
		var graph = new SwimlaneGraph();
		var left = new SwimlaneNode { Id = "left", IsGroup = true, Padding = 8 };
		graph.Nodes.Add(left);
		var right = new SwimlaneNode { Id = "right", IsGroup = true, Padding = 8 };
		graph.Nodes.Add(right);
		var a = new SwimlaneNode { Id = "a", ParentId = "left", Width = 90, Height = 40 };
		graph.Nodes.Add(a);
		var b = new SwimlaneNode { Id = "b", ParentId = "left", Width = 90, Height = 40 };
		graph.Nodes.Add(b);
		var c = new SwimlaneNode { Id = "c", ParentId = "right", Width = 110, Height = 40 };
		graph.Nodes.Add(c);
		var d = new SwimlaneNode { Id = "d", ParentId = "right", Width = 70, Height = 50, Shape = "diamond" };
		graph.Nodes.Add(d);
		var label = new SwimlaneNode { Id = "edge-label-a-c-ac", ParentId = "right", IsEdgeLabel = true, Width = 40, Height = 18 };
		graph.Nodes.Add(label);
		var ab = new SwimlaneEdge { Id = "ab", Start = "a", End = "b" };
		graph.Edges.Add(ab);
		var ac = new SwimlaneEdge { Id = "ac", Start = "a", End = "c", LabelNodeId = "edge-label-a-c-ac" };
		graph.Edges.Add(ac);
		var cd = new SwimlaneEdge { Id = "cd", Start = "c", End = "d" };
		graph.Edges.Add(cd);
		var db = new SwimlaneEdge { Id = "db", Start = "d", End = "b" };
		graph.Edges.Add(db);
		var toLabel = new SwimlaneEdge { Id = "ac-to-label", Start = "a", End = "edge-label-a-c-ac", IsLayoutOnly = true };
		graph.Edges.Add(toLabel);
		var fromLabel = new SwimlaneEdge { Id = "ac-from-label", Start = "edge-label-a-c-ac", End = "c", IsLayoutOnly = true };
		graph.Edges.Add(fromLabel);
		var options = new SwimlaneOptions { NodeGap = 50, LayerGap = 60, Direction = "TB" };
		SwimlaneLayout.Run(graph, options);
		foreach (var node in graph.Nodes)
		{
			lines.Add($"swimlane node {node.Id} {Maybe(node.X)} {Maybe(node.Y)} {Maybe(node.Width)} {Maybe(node.Height)}");
		}

		foreach (var edge in graph.Edges)
		{
			var text = new StringBuilder();
			text.Append("swimlane edge ").Append(edge.Id);
			var points = edge.Points;
			if (points is not null)
			{
				foreach (var point in points)
				{
					text.Append(' ').Append(N(point.X)).Append(',').Append(N(point.Y));
				}
			}

			lines.Add(text.ToString());
		}
	}

	private static void VennLines(List<string> lines)
	{
		List<VennArea> areas =
		[
			new VennArea(["A"], 10),
			new VennArea(["B"], 8),
			new VennArea(["C"], 6),
			new VennArea(["A", "B"], 3),
			new VennArea(["A", "C"], 2),
			new VennArea(["B", "C"], 1),
			new VennArea(["A", "B", "C"], 0.5),
		];
		var random = new Mulberry32(1);
		var solution = VennLayout.Chart(areas, 400, 300, 15, random.Next);
		foreach (var key in solution.Circles.Keys)
		{
			if (solution.Circles.TryGetValue(key, out var circle))
			{
				lines.Add($"venn circle {key} {N(circle.X)} {N(circle.Y)} {N(circle.Radius)}");
			}
		}

		foreach (var key in solution.TextCentres.Keys)
		{
			if (solution.TextCentres.TryGetValue(key, out var centre))
			{
				lines.Add($"venn text {key} {N(centre.X)} {N(centre.Y)} {centre.Disjoint}");
			}
		}
	}

	private static void SankeyLines(List<string> lines)
	{
		var graph = new SankeyGraph();
		var solar = graph.AddNode();
		var wind = graph.AddNode();
		var grid = graph.AddNode();
		var homes = graph.AddNode();
		var industry = graph.AddNode();
		var losses = graph.AddNode();
		graph.AddLink(solar, grid, 30);
		graph.AddLink(wind, grid, 45);
		graph.AddLink(solar, homes, 10);
		graph.AddLink(grid, homes, 35);
		graph.AddLink(grid, industry, 32);
		graph.AddLink(grid, losses, 8);
		var options = new SankeyOptions { X1 = 400, Y1 = 200, NodeWidth = 10, NodePadding = 12 };
		SankeyLayout.Run(graph, options);
		foreach (var node in graph.Nodes)
		{
			lines.Add($"sankey node {node.Index} {N(node.X0)} {N(node.Y0)} {N(node.X1)} {N(node.Y1)} {N(node.Value)}");
		}

		foreach (var link in graph.Links)
		{
			lines.Add($"sankey link {link.Index} {N(link.Width)} {N(link.Y0)} {N(link.Y1)}");
		}
	}

	private static void TreemapLines(List<string> lines)
	{
		var root = new TreemapNode(0);
		var fruit = new TreemapNode(0);
		var vegetables = new TreemapNode(0);
		root.Add(fruit);
		root.Add(vegetables);
		fruit.Add(new TreemapNode(12));
		fruit.Add(new TreemapNode(7));
		fruit.Add(new TreemapNode(3));
		vegetables.Add(new TreemapNode(9));
		vegetables.Add(new TreemapNode(5));
		root.Add(new TreemapNode(4));
		Treemap.Sum(root);
		Treemap.SortByValue(root);
		Treemap.Layout(root, 300, 200, new TreemapPadding(2, 18, 2, 2, 2), false);
		foreach (var node in Treemap.Descendants(root))
		{
			lines.Add($"treemap node {node.Depth} {N(node.Value)} {N(node.X0)} {N(node.Y0)} {N(node.X1)} {N(node.Y1)}");
		}
	}

	private static void RoughLines(List<string> lines)
	{
		var rectangle = new RoughOptions { Seed = 11, Fill = "#ccc", Unseeded = CoseRandom.Mulberry32(3) };
		AddRough(lines, "rectangle", RoughGenerator.Rectangle(5, 5, 24, 12, rectangle));
		var ellipse = new RoughOptions { Seed = 12, Fill = "#eee", FillStyle = "solid" };
		AddRough(lines, "ellipse", RoughGenerator.Ellipse(40, 20, 30, 16, ellipse));
		var line = new RoughOptions { Seed = 13 };
		AddRough(lines, "line", RoughGenerator.Line(0, 0, 30, 10, line));
		var path = new RoughOptions { Seed = 14 };
		AddRough(lines, "path", RoughGenerator.Path("M0 0 L20 0 Q30 10 20 20 Z", path));
	}

	private static void AddRough(List<string> lines, string shape, RoughDrawable drawable)
	{
		foreach (var path in RoughSvg.Draw(drawable))
		{
			lines.Add($"rough {shape} {path.Stroke} {path.StrokeWidth} {path.Fill} {path.D}");
		}
	}

	private static void PathsLines(List<string> lines)
	{
		PathPoint[] points = [new PathPoint(0, 0), new PathPoint(40, 10), new PathPoint(60, 50), new PathPoint(100, 60)];
		AddCurve(lines, "basis", Curve.Basis, points);
		AddCurve(lines, "bumpX", Curve.BumpX, points);
		AddCurve(lines, "bumpY", Curve.BumpY, points);
		AddCurve(lines, "cardinal", Curve.Cardinal, points);
		AddCurve(lines, "catmullRom", Curve.CatmullRom, points);
		AddCurve(lines, "linear", Curve.Linear, points);
		AddCurve(lines, "monotoneX", Curve.MonotoneX, points);
		AddCurve(lines, "monotoneY", Curve.MonotoneY, points);
		AddCurve(lines, "natural", Curve.Natural, points);
		AddCurve(lines, "step", Curve.Step, points);
		AddCurve(lines, "stepAfter", Curve.StepAfter, points);
		AddCurve(lines, "stepBefore", Curve.StepBefore, points);
		AddCurve(lines, "rounded", Curve.Rounded, points);
		lines.Add("path edge " + EdgePath.ToString(points, Curve.Basis, "arrow_circle", "arrow_point"));

		var rounded = new StringBuilder();
		RoundedPath.Write(points, 8, rounded);
		lines.Add("path rounded " + rounded.ToString());

		List<PathPoint> across = [new PathPoint(0, 50), new PathPoint(100, 50)];
		List<PathPoint> down = [new PathPoint(50, 0), new PathPoint(50, 100)];
		List<LineJumps.Edge> crossing =
		[
			new LineJumps.Edge("across", across, "linear", null, null),
			new LineJumps.Edge("down", down, "linear", null, "arrow_point"),
		];
		var jumped = LineJumps.Apply(crossing, 6, false);
		foreach (var edge in crossing)
		{
			if (jumped.TryGetValue(edge.Id, out var data))
			{
				lines.Add($"path jump {edge.Id} {data}");
			}
		}

		var sampler = PathSampler.Read("M0 0 L30 40 Q60 0 90 40 A10 10 0 0 1 110 40");
		if (sampler is not null)
		{
			lines.Add($"path length {N(sampler.TotalLength)}");
		}
	}

	private static void AddCurve(List<string> lines, string name, Curve curve, PathPoint[] points) =>
		lines.Add($"path curve {name} {CurveWriter.ToString(curve, points)}");
}
