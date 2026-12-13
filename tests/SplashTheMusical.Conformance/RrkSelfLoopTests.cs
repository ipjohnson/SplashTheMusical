using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The sides and port order of self loops on every recorded flat ELK call with a self loop: the new engine lays out
/// each run from ELK's input with every processor the driver runs, and each end of each self loop must be on the side
/// of its node where ELK's route starts or ends, at ELK's place along that side.
/// </summary>
/// <remarks>
/// The place along the side is the port's position and anchor within its node, which <c>LabelAndNodeSizeProcessor</c>
/// gives each port from the node's ports in their order, so it holds the order. It is compared with the recorded end less
/// the recorded node's corner, to within <see cref="Tolerance"/>, because ELK adds the node's place and the port's in
/// turn. The node's place itself waits for <c>SelfLoopRouter</c>, which widens its margins. A nested call waits for row
/// 24, because the driver does not yet run P3 on a nested run.
/// </remarks>
public sealed class RrkSelfLoopTests
{
	private const int MaxReported = 20;
	private const double Tolerance = 1e-9;

	[Test]
	public void EverySelfLoopOfAFlatCallHasElksSidesAndPortOrder()
	{
		var problems = new List<string>();
		var calls = 0;
		var ends = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!IsFlatWithSelfLoops(call))
				continue;
			calls++;
			var seen = Differences(call, call.Recorded, problems, $"{name} layout {record.Number}");
			seen.Should().BeGreaterThan(0, name);
			ends += seen;
		}

		calls.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {ends} self loop ends on {calls} flat calls miss ELK's side or place");
	}

	[Test]
	public void AnEndOnAnotherSideIsReported()
	{
		var name = "state/mermaider-compat-state-multiple-self-loops";
		var (_, record) = RrkCall.Records().First(r => r.Name == name);
		var call = new RrkCall(record);
		IsFlatWithSelfLoops(call).Should().BeTrue(name);
		var (id, route) = call.Recorded.Edges.First(e => call.Input.Edges.Single(i => i.Id == e.Key) is var edge && edge.Source == edge.Target);
		var points = route.Points.ToList();
		var box = call.Recorded.Nodes[call.Input.Edges.Single(e => e.Id == id).Source];
		points[0] = points[0] with { X = box.X + box.Width };
		var edges = call.Recorded.Edges.ToDictionary(e => e.Key, e => e.Key == id ? route with { Points = points } : e.Value);

		var problems = new List<string>();
		Differences(call, call.Recorded with { Edges = edges }, problems, name);
		problems.Should().HaveCount(1, string.Join('\n', problems));
		problems[0].Should().Contain($"the source of {id} is on the side West, not East");
	}

	/// <summary>Whether the call has no container and a self loop, and its root is laid out by ELK Layered.</summary>
	private static bool IsFlatWithSelfLoops(RrkCall call) =>
		!call.Input.Root.Children.Any(n => n.Children.Count > 0)
		&& call.Input.Edges.Any(e => e.Source == e.Target)
		&& call.Fill().IsLayered(0);

	/// <summary>
	/// Lays out the call with the new engine's driver, adds a line to <paramref name="problems"/> for each end of a self
	/// loop that differs from <paramref name="expected"/>, and returns the number of ends it compared.
	/// </summary>
	private static int Differences(RrkCall call, LayeredLayout expected, List<string> problems, string label)
	{
		var compared = 0;
		call.Drive(null, (_, _) =>
		{
			var model = call.Scratch.Model;
			var slEdges = model.SelfLoopEdges;
			for (var slEdge = 0; slEdge < slEdges.Count; slEdge++)
			{
				var lEdge = slEdges.LEdge(slEdge);
				var id = call.Input.Edges[model.EdgeOrigin(lEdge)].Id;
				var points = expected.Edges[id].Points;
				var slPorts = model.SelfLoopPorts;
				Compare(call, model, slPorts.LPort(slEdges.SLSource(slEdge)), points[0], $"the source of {id}", expected, problems, label);
				Compare(call, model, slPorts.LPort(slEdges.SLTarget(slEdge)), points[^1], $"the target of {id}", expected, problems, label);
				compared += 2;
			}
		});
		return compared;
	}

	private static void Compare(RrkCall call, RrkModel model, int port, LayeredPoint end, string what, LayeredLayout expected, List<string> problems, string label)
	{
		var node = model.PortNode(port);
		if (node < 0)
		{
			problems.Add($"{label}: {what} is on no node");
			return;
		}

		var box = expected.Nodes[call.Nodes[model.NodeOrigin(node)].Id];
		var (x, y) = (end.X - box.X, end.Y - box.Y);
		var side = Near(x, 0) ? PortSide.West : Near(x, box.Width) ? PortSide.East : Near(y, 0) ? PortSide.North : Near(y, box.Height) ? PortSide.South : PortSide.Undefined;
		var (ownX, ownY) = (model.PortX[port] + model.PortAnchorX[port], model.PortY[port] + model.PortAnchorY[port]);
		if (model.Side(port) != side)
			problems.Add($"{label}: {what} is on the side {model.Side(port)}, not {side}");
		else if (!Near(ownX, x) || !Near(ownY, y))
			problems.Add($"{label}: {what} is at ({ownX}, {ownY}) in its node, not ({x}, {y})");
	}

	private static bool Near(double value, double expected) => Math.Abs(value - expected) <= Tolerance * Math.Max(1, Math.Abs(expected));
}
