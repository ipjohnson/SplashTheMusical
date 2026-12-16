using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// A drawing made by hand for the gate's tests. <see cref="Clean"/> is three nodes of 40 by 20, A at (0, 0), B
/// at (0, 100) and C at (200, 0), with A to B straight down and C to B down and across to B's right side, and A to B's
/// label clear of everything at (-50, 50). Each test changes one thing and builds it.
/// </summary>
internal sealed class DreadSketch
{
	public List<SketchNode> Nodes { get; } = [];

	public List<SketchEdge> Edges { get; } = [];

	public List<SketchGroup> Groups { get; } = [];

	public static DreadSketch Clean()
	{
		var sketch = new DreadSketch();
		sketch.Nodes.Add(new SketchNode(0, 0));
		sketch.Nodes.Add(new SketchNode(0, 100));
		sketch.Nodes.Add(new SketchNode(200, 0));
		sketch.Edges.Add(new SketchEdge { From = 0, To = 1, Owner = 0, Points = [0, 10, 0, 90], Label = new SketchLabel(-50, 50) });
		sketch.Edges.Add(new SketchEdge { From = 2, To = 1, Owner = 2, Points = [200, 10, 200, 100, 20, 100] });
		return sketch;
	}

	public (DreadInput Input, DreadResult Result) Build()
	{
		var input = new DreadInput(Nodes.Count, Edges.Count, Groups.Count, 0, 0);
		var result = new DreadResult();
		result.Reset(Nodes.Count, Edges.Count, Groups.Count);
		for (var v = 0; v < Nodes.Count; v++)
		{
			input.NodeWidth[v] = Nodes[v].Width;
			input.NodeHeight[v] = Nodes[v].Height;
			result.NodeX[v] = Nodes[v].X;
			result.NodeY[v] = Nodes[v].Y;
			result.NodeWidth[v] = Nodes[v].Width;
			result.NodeHeight[v] = Nodes[v].Height;
		}

		for (var g = 0; g < Groups.Count; g++)
		{
			result.GroupFramed[g] = Groups[g].Framed;
			result.GroupLeft[g] = Groups[g].Left;
			result.GroupTop[g] = Groups[g].Top;
			result.GroupWidth[g] = Groups[g].Width;
			result.GroupHeight[g] = Groups[g].Height;
		}

		for (var e = 0; e < Edges.Count; e++)
		{
			var edge = Edges[e];
			input.EdgeSource[e] = edge.FromGroup ? -1 : edge.From;
			input.EdgeSourceGroup[e] = edge.FromGroup ? edge.From : -1;
			input.EdgeTarget[e] = edge.To;
			input.EdgeInvisible[e] = edge.Invisible;
			result.RouteOwner[e] = edge.Owner;
			for (var i = 0; i + 1 < edge.Points.Length; i += 2)
			{
				result.AddPoint(e, edge.Points[i], edge.Points[i + 1]);
			}

			if (edge.Label is { } label)
			{
				var at = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
				input.LabelShown[at] = true;
				input.LabelWidth[at] = 30;
				input.LabelHeight[at] = 14;
				result.LabelPlaced[at] = label.Placed;
				result.LabelX[at] = label.X;
				result.LabelY[at] = label.Y;
			}
		}

		input.Validate();
		return (input, result);
	}
}

internal sealed record SketchNode(double X, double Y, double Width = 40, double Height = 20);

internal sealed record SketchGroup(double Left, double Top, double Width, double Height, bool Framed = true);

internal sealed record SketchLabel(double X, double Y, bool Placed = true);

internal sealed class SketchEdge
{
	/// <summary>The source node, or the source group when <see cref="FromGroup"/>.</summary>
	public int From { get; set; }

	public bool FromGroup { get; set; }

	public int To { get; set; }

	public int Owner { get; set; }

	public bool Invisible { get; set; }

	/// <summary>The route's points as x and y in turn.</summary>
	public double[] Points { get; set; } = [];

	/// <summary>The centre label of 30 by 14, or none.</summary>
	public SketchLabel? Label { get; set; }
}
