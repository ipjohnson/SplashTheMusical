using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// ELK's order of each node's free ports after P3 on a nested call, taken from the recording, for the tests that hold a
/// nested run at ELK's order while P3 does not sweep into nested graphs.
/// </summary>
/// <remarks>
/// ELK logs no port list of a nested graph. <c>LabelAndNodeSizeProcessor</c> places a node's ports along each side in
/// the order of its port list, east ports from the top down and west ports from the bottom up in the internal direction,
/// so the recorded ends of their edges give that order. A port on a node its edge starts or ends at lies at the route's
/// first or last point. A port of a container that its edge crosses lies where the route crosses the container's
/// border on the port's side. The internal y across the layers is the recorded y in a graph laid out right or left, the
/// recorded x in one laid out down or up.
/// </remarks>
internal sealed class RrkHeldPortOrder
{
	private readonly RrkCall _call;
	private readonly Dictionary<string, (double X, double Y)> _absolute = new(StringComparer.Ordinal);
	private readonly LayeredDirection _direction;

	public RrkHeldPortOrder(RrkCall call)
	{
		_call = call;
		_direction = call.Input.Root.Graph?.Direction ?? LayeredDirection.Down;
		AddAbsolute(call.Input.Root, 0, 0);
	}

	/// <summary>Each side group whose order <see cref="Hold"/> changed: its node, its side and each port's edge with its place.</summary>
	public readonly List<string> Changes = [];

	/// <summary>The number of side groups whose order <see cref="Hold"/> changed.</summary>
	public int Changed => Changes.Count;

	private void AddAbsolute(LayeredNode node, double x, double y)
	{
		var box = _call.Recorded.Nodes[node.Id];
		var (ax, ay) = node == _call.Input.Root ? (0.0, 0.0) : (x + box.X, y + box.Y);
		_absolute[node.Id] = (ax, ay);
		foreach (var child in node.Children)
			AddAbsolute(child, ax, ay);
	}

	/// <summary>Sorts the east and west ports of every node in a layer of the model's graphs by their recorded places.</summary>
	public void Hold(RrkModel model)
	{
		var lists = model.Lists;
		for (var graph = 0; graph < model.GraphCount; graph++)
		{
			var layers = model.Layers(graph);
			for (var l = 0; l < lists.Count(layers); l++)
			{
				var nodes = model.LayerNodes(lists.Get(layers, l));
				for (var n = 0; n < lists.Count(nodes); n++)
				{
					var node = lists.Get(nodes, n);
					Hold(model, node, PortSide.East);
					Hold(model, node, PortSide.West);
				}
			}
		}
	}

	private void Hold(RrkModel model, int node, PortSide side)
	{
		var lists = model.Lists;
		var ports = model.Ports(node);
		var indices = new List<int>();
		var keyed = new List<(int Port, double Key)>();
		for (var i = 0; i < lists.Count(ports); i++)
		{
			var port = lists.Get(ports, i);
			if (model.Side(port) != side)
				continue;
			if (Key(model, node, port, side) is not { } key)
				return;
			indices.Add(i);
			keyed.Add((port, side == PortSide.West ? -key : key));
		}

		if (indices.Count < 2)
			return;
		var sorted = keyed.OrderBy(k => k.Key).Select(k => k.Port).ToList();
		if (!sorted.SequenceEqual(keyed.Select(k => k.Port)))
			Changes.Add($"{_call.Nodes[model.NodeOrigin(node)].Id} {side}: {string.Join(" ", keyed.Select(k => $"{EdgeId(model, k.Port)}={k.Key}"))}");
		for (var i = 0; i < indices.Count; i++)
			lists.Set(ports, indices[i], sorted[i]);
	}

	private string EdgeId(RrkModel model, int port) => _call.Input.Edges[model.EdgeOrigin(model.ConnectedEdge(port, 0))].Id;

	/// <summary>The recorded place of the port across the layers in the internal direction, or null when it has none.</summary>
	private double? Key(RrkModel model, int node, int port, PortSide side)
	{
		var origin = model.NodeOrigin(node);
		if (origin < 0 || model.NestedGraph(node) >= 0 || model.Degree(port) == 0)
			return null;
		var edgeOrigin = model.EdgeOrigin(model.ConnectedEdge(port, 0));
		if (edgeOrigin < 0)
			return null;
		var edge = _call.Input.Edges[edgeOrigin];
		if (!_call.Recorded.Edges.TryGetValue(edge.Id, out var route) || route.Points.Count < 2)
			return null;
		var (cx, cy) = route.Container.Length == 0 ? (0.0, 0.0) : _absolute[route.Container];
		var points = route.Points.Select(p => (X: cx + p.X, Y: cy + p.Y)).ToList();
		var id = _call.Nodes[origin].Id;
		if (edge.Source == id)
			return Across(points[0]);
		if (edge.Target == id)
			return Across(points[^1]);
		return BorderCrossing(points, id, side);
	}

	private double Across((double X, double Y) point) => _direction switch
	{
		LayeredDirection.Down or LayeredDirection.Up => point.X,
		_ => point.Y,
	};

	/// <summary>Where the route crosses the side of the container's recorded box the internal side stands for, across the layers.</summary>
	private double? BorderCrossing(List<(double X, double Y)> points, string container, PortSide side)
	{
		var (x, y) = _absolute[container];
		var box = _call.Recorded.Nodes[container];
		var east = side == PortSide.East;
		var (vertical, line) = _direction switch
		{
			LayeredDirection.Right => (true, east ? x + box.Width : x),
			LayeredDirection.Left => (true, east ? x : x + box.Width),
			LayeredDirection.Up => (false, east ? y : y + box.Height),
			_ => (false, east ? y + box.Height : y),
		};
		for (var i = 0; i + 1 < points.Count; i++)
		{
			var (a, b) = (points[i], points[i + 1]);
			var (from, to) = vertical ? (a.X, b.X) : (a.Y, b.Y);
			if (Math.Min(from, to) <= line && line <= Math.Max(from, to))
				return Across(from == line ? a : b);
		}

		return null;
	}
}
