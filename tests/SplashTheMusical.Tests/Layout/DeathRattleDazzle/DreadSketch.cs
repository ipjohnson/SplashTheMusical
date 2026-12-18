using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// A drawing made by hand for the gate's tests. <see cref="Clean"/> is three nodes of 40 by 20, A at (0, 0), B
/// at (0, 100) and C at (200, 0), with A to B straight down and C to B down and across to B's right side, and A to B's
/// label clear of everything at (-50, 50). <see cref="Framed"/> has groups. Each test changes one thing and builds it.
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

	/// <summary>
	/// <see cref="Clean"/> without its label, with A in group I inside group O, which also holds B, and an empty group
	/// E. I and O have a padding of 10 and a title 20 high, and their frames are as tight as that allows: I is
	/// (-30, -40) to (30, 20) and O is (-40, -70) to (40, 120). E is a frame of its title's size, 50 by 20, at
	/// (100, 150). C is in no group, and its trace enters O, which holds its target B.
	/// </summary>
	public static DreadSketch Framed()
	{
		var sketch = Clean();
		sketch.Edges[0].Label = null;
		sketch.Nodes[0] = sketch.Nodes[0] with { Group = 1 };
		sketch.Nodes[1] = sketch.Nodes[1] with { Group = 0 };
		sketch.Groups.Add(new SketchGroup(-40, -70, 80, 190) { Padding = 10, TitleHeight = 20 });
		sketch.Groups.Add(new SketchGroup(-30, -40, 60, 60) { Parent = 0, Padding = 10, TitleHeight = 20 });
		sketch.Groups.Add(new SketchGroup(100, 150, 50, 20) { TitleWidth = 50, TitleHeight = 20 });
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
			input.NodeGroup[v] = Nodes[v].Group;
			result.NodeX[v] = Nodes[v].X;
			result.NodeY[v] = Nodes[v].Y;
			result.NodeWidth[v] = Nodes[v].Width;
			result.NodeHeight[v] = Nodes[v].Height;
		}

		for (var g = 0; g < Groups.Count; g++)
		{
			input.GroupParent[g] = Groups[g].Parent;
			input.GroupPadding[g] = Groups[g].Padding;
			input.GroupTitleWidth[g] = Groups[g].TitleWidth;
			input.GroupTitleHeight[g] = Groups[g].TitleHeight;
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
			input.EdgeSourceMarker[e] = edge.SourceMarker;
			input.EdgeTargetMarker[e] = edge.TargetMarker;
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

internal sealed record SketchNode(double X, double Y, double Width = 40, double Height = 20, int Group = -1);

internal sealed record SketchGroup(double Left, double Top, double Width, double Height, bool Framed = true)
{
	public int Parent { get; init; } = -1;

	public double Padding { get; init; }

	public double TitleWidth { get; init; }

	public double TitleHeight { get; init; }
}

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

	/// <summary>The length of the marker at the source.</summary>
	public double SourceMarker { get; set; }

	/// <summary>The length of the marker at the target.</summary>
	public double TargetMarker { get; set; }
}
