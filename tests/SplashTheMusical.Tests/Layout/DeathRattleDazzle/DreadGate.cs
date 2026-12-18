using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The gate of the research code's <c>Scorer.cs</c>, from ipjohnson/SplashTheMusical#824: the faults a drawing of DeathRattleDazzle
/// must not have. Each is a count, and a drawing passes with all at zero. It reads only the finished geometry of a
/// <see cref="DreadInput"/> and its <see cref="DreadResult"/>, so it judges any drawing.
/// </summary>
/// <remarks>
/// <para>
/// The six measures are the research code's, with its tolerance of 0.01. A node is its box as drawn, whatever its
/// outline. Two traces of one owner may share a line, because the research code lets edges that leave one port share
/// it. The research code's seventh rule, that two runs give the same output, is a test of the engine and not of one
/// drawing.
/// </para>
/// <para>
/// The six frame rules are ours, for the frames of nested groups, which the research code does not draw. Every group
/// has a frame. A node lies inside the frame of each group that holds it, and no other node overlaps that frame. Two
/// frames of groups that neither holds the other do not overlap. Each member of a group, a node it holds directly or the
/// frame of a group it holds, lies inside its frame with the group's padding around it and the title's height above it.
/// A trace enters a frame only when the frame's group holds one of its ends. A group with no member has a frame of its
/// title's size. Some graphs have no order on their ranks that keeps every trace out of foreign frames, such as three
/// groups on the same ranks with an edge between each pair, and <see cref="DreadFrameOracle"/> tells them.
/// <see cref="DreadFramesTests"/> holds the layered path to zero <see cref="TracesThroughFrames"/> on every other graph.
/// </para>
/// <para>
/// Three things the research code has no case of are judged here as follows. An edge end that is a group lies on the
/// border of the group's frame. An invisible edge is not drawn, so its route and its labels are not judged. A label the
/// engine did not place is not judged.
/// </para>
/// <para>
/// The marker rule is ours too. The caller draws a marker, such as an arrowhead, over the stretch of a trace that
/// <see cref="DreadInput.EdgeSourceMarker"/> or <see cref="DreadInput.EdgeTargetMarker"/> gives back from that end.
/// No label of the edge comes within <see cref="MarkerGap"/> of that stretch, and no label covers an end of its trace.
/// </para>
/// </remarks>
internal sealed class DreadGate
{
	private const double Eps = 0.01;

	/// <summary>The least room between a label and the marker at an end of its own edge's trace.</summary>
	public const double MarkerGap = 2;

	public int NodeOverlaps { get; private set; }

	public int TracesThroughNodes { get; private set; }

	public int TracesOnOneLine { get; private set; }

	public int SlantedSegments { get; private set; }

	public int EndsOffBorder { get; private set; }

	public int LabelHits { get; private set; }

	/// <summary>
	/// Labels that come within <see cref="MarkerGap"/> of the stretch of their own edge's trace that the marker at an end
	/// covers, once for each label and end.
	/// </summary>
	public int LabelsOnMarkers { get; private set; }

	/// <summary>Nodes that do not lie inside the frame of a group that holds them, or whose group has no frame.</summary>
	public int NodesOutsideFrames { get; private set; }

	/// <summary>Nodes that overlap the frame of a group that does not hold them.</summary>
	public int ForeignNodesInFrames { get; private set; }

	/// <summary>Pairs of frames that overlap, of groups neither of which holds the other.</summary>
	public int FrameOverlaps { get; private set; }

	/// <summary>
	/// Members of a group without the group's padding around them and its title's room above them inside its frame. A
	/// node outside the frame is one of <see cref="NodesOutsideFrames"/> instead.
	/// </summary>
	public int CrowdedFrames { get; private set; }

	/// <summary>Segments that enter the frame of a group that holds neither end of their edge.</summary>
	public int TracesThroughFrames { get; private set; }

	/// <summary>The edges of <see cref="TracesThroughFrames"/>, each counted once.</summary>
	public int EdgesThroughFrames { get; private set; }

	/// <summary>Groups with no member whose frame is missing or is not the size of their title.</summary>
	public int EmptyFramesOffSize { get; private set; }

	public bool Passes =>
		NodeOverlaps + TracesThroughNodes + TracesOnOneLine + SlantedSegments + EndsOffBorder + LabelHits + LabelsOnMarkers
		+ NodesOutsideFrames + ForeignNodesInFrames + FrameOverlaps + CrowdedFrames + TracesThroughFrames + EmptyFramesOffSize == 0;

	/// <summary>Each fault the gate found, by its name and count, for a check's message.</summary>
	public override string ToString() =>
		$"node overlaps {NodeOverlaps}, traces through nodes {TracesThroughNodes}, traces on one line {TracesOnOneLine}, "
		+ $"slanted segments {SlantedSegments}, ends off border {EndsOffBorder}, label hits {LabelHits}, labels on markers {LabelsOnMarkers}, "
		+ $"nodes outside frames {NodesOutsideFrames}, foreign nodes in frames {ForeignNodesInFrames}, frame overlaps {FrameOverlaps}, "
		+ $"crowded frames {CrowdedFrames}, traces through frames {TracesThroughFrames}, empty frames off size {EmptyFramesOffSize}";

	private readonly record struct Segment(double Ax, double Ay, double Bx, double By, int Edge, int Owner)
	{
		public bool Horizontal => Math.Abs(Ay - By) < Eps;

		public bool Vertical => Math.Abs(Ax - Bx) < Eps;

		public double MinX => Math.Min(Ax, Bx);

		public double MaxX => Math.Max(Ax, Bx);

		public double MinY => Math.Min(Ay, By);

		public double MaxY => Math.Max(Ay, By);
	}

	public static DreadGate Measure(DreadInput input, DreadResult result)
	{
		var gate = new DreadGate();
		var n = input.NodeCount;
		for (var i = 0; i < n; i++)
		{
			for (var j = i + 1; j < n; j++)
			{
				if (Math.Abs(result.NodeX[i] - result.NodeX[j]) < (result.NodeWidth[i] + result.NodeWidth[j]) / 2 - Eps
					&& Math.Abs(result.NodeY[i] - result.NodeY[j]) < (result.NodeHeight[i] + result.NodeHeight[j]) / 2 - Eps)
				{
					gate.NodeOverlaps++;
				}
			}
		}

		var segments = new List<Segment>();
		for (var e = 0; e < input.EdgeCount; e++)
		{
			var count = result.RouteLength[e];
			if (input.EdgeInvisible[e] || count == 0)
			{
				continue;
			}

			if (!OnEnd(input, result, input.EdgeSource[e], input.EdgeSourceGroup[e], result.PointX(e, 0), result.PointY(e, 0))
				|| !OnEnd(input, result, input.EdgeTarget[e], input.EdgeTargetGroup[e], result.PointX(e, count - 1), result.PointY(e, count - 1)))
			{
				gate.EndsOffBorder++;
			}

			for (var i = 0; i + 1 < count; i++)
			{
				var segment = new Segment(result.PointX(e, i), result.PointY(e, i), result.PointX(e, i + 1), result.PointY(e, i + 1), e, result.RouteOwner[e]);
				if (!segment.Horizontal && !segment.Vertical)
				{
					gate.SlantedSegments++;
				}

				segments.Add(segment);
				for (var v = 0; v < n; v++)
				{
					if (v != input.EdgeSource[e] && v != input.EdgeTarget[e]
						&& Hits(segment, result.NodeX[v], result.NodeY[v], result.NodeWidth[v], result.NodeHeight[v]))
					{
						gate.TracesThroughNodes++;
					}
				}
			}
		}

		for (var i = 0; i < segments.Count; i++)
		{
			for (var j = i + 1; j < segments.Count; j++)
			{
				var a = segments[i];
				var b = segments[j];
				if (a.Edge != b.Edge && a.Owner != b.Owner && Overlap(a, b) > Eps)
				{
					gate.TracesOnOneLine++;
				}
			}
		}

		var labels = input.EdgeCount * DreadInput.LabelSlots;
		for (var label = 0; label < labels; label++)
		{
			if (!Judged(input, result, label))
			{
				continue;
			}

			var x = result.LabelX[label];
			var y = result.LabelY[label];
			var width = input.LabelWidth[label];
			var height = input.LabelHeight[label];
			for (var v = 0; v < n; v++)
			{
				if (Math.Abs(x - result.NodeX[v]) < (width + result.NodeWidth[v]) / 2 - Eps
					&& Math.Abs(y - result.NodeY[v]) < (height + result.NodeHeight[v]) / 2 - Eps)
				{
					gate.LabelHits++;
				}
			}

			for (var other = label + 1; other < labels; other++)
			{
				if (Judged(input, result, other)
					&& Math.Abs(x - result.LabelX[other]) < (width + input.LabelWidth[other]) / 2 - Eps
					&& Math.Abs(y - result.LabelY[other]) < (height + input.LabelHeight[other]) / 2 - Eps)
				{
					gate.LabelHits++;
				}
			}

			var edge = label / DreadInput.LabelSlots;
			foreach (var segment in segments)
			{
				if (segment.Edge != edge && Hits(segment, x, y, width, height))
				{
					gate.LabelHits++;
				}
			}

			foreach (var atTarget in new[] { false, true })
			{
				var marker = atTarget ? input.EdgeTargetMarker[edge] : input.EdgeSourceMarker[edge];
				foreach (var piece in Stretch(result, edge, atTarget, marker))
				{
					if (Hits(piece, x, y, width + 2 * MarkerGap, height + 2 * MarkerGap))
					{
						gate.LabelsOnMarkers++;
						break;
					}
				}
			}
		}

		MeasureFrames(input, result, segments, gate);
		return gate;
	}

	private static void MeasureFrames(DreadInput input, DreadResult result, List<Segment> segments, DreadGate gate)
	{
		var n = input.NodeCount;
		var groups = input.GroupCount;
		for (var v = 0; v < n; v++)
		{
			var box = NodeBox(result, v);
			for (var g = input.NodeGroup[v]; g >= 0; g = input.GroupParent[g])
			{
				if (!result.GroupFramed[g] || !Within(box, FrameBox(result, g)))
				{
					gate.NodesOutsideFrames++;
				}
			}

			for (var g = 0; g < groups; g++)
			{
				if (result.GroupFramed[g] && !HoldsNode(input, g, v) && Overlap(box, FrameBox(result, g)))
				{
					gate.ForeignNodesInFrames++;
				}
			}
		}

		for (var g = 0; g < groups; g++)
		{
			for (var h = g + 1; h < groups; h++)
			{
				if (result.GroupFramed[g] && result.GroupFramed[h] && !HoldsGroup(input, g, h) && !HoldsGroup(input, h, g)
					&& Overlap(FrameBox(result, g), FrameBox(result, h)))
				{
					gate.FrameOverlaps++;
				}
			}
		}

		for (var g = 0; g < groups; g++)
		{
			var members = 0;
			var frame = FrameBox(result, g);
			var padding = input.GroupPadding[g];
			var title = input.GroupTitleHeight[g];
			for (var v = 0; v < n; v++)
			{
				if (input.NodeGroup[v] != g)
				{
					continue;
				}

				members++;
				var box = NodeBox(result, v);
				if (result.GroupFramed[g] && Within(box, frame) && !Within(Grown(box, padding, title), frame))
				{
					gate.CrowdedFrames++;
				}
			}

			for (var h = g + 1; h < groups; h++)
			{
				if (input.GroupParent[h] != g)
				{
					continue;
				}

				members++;
				if (result.GroupFramed[h] && (!result.GroupFramed[g] || !Within(Grown(FrameBox(result, h), padding, title), frame)))
				{
					gate.CrowdedFrames++;
				}
			}

			if (members == 0
				&& (!result.GroupFramed[g] || Math.Abs(result.GroupWidth[g] - input.GroupTitleWidth[g]) > Eps || Math.Abs(result.GroupHeight[g] - title) > Eps))
			{
				gate.EmptyFramesOffSize++;
			}
		}

		var through = new HashSet<int>();
		foreach (var segment in segments)
		{
			var e = segment.Edge;
			for (var g = 0; g < groups; g++)
			{
				if (result.GroupFramed[g] && !HoldsEnd(input, g, input.EdgeSource[e], input.EdgeSourceGroup[e])
					&& !HoldsEnd(input, g, input.EdgeTarget[e], input.EdgeTargetGroup[e])
					&& Hits(segment, result.GroupLeft[g] + result.GroupWidth[g] / 2, result.GroupTop[g] + result.GroupHeight[g] / 2, result.GroupWidth[g], result.GroupHeight[g]))
				{
					gate.TracesThroughFrames++;
					through.Add(e);
				}
			}
		}

		gate.EdgesThroughFrames = through.Count;
	}

	/// <summary>A box as its left, top, right and bottom.</summary>
	private readonly record struct Box(double Left, double Top, double Right, double Bottom);

	private static Box NodeBox(DreadResult result, int v) =>
		new(result.NodeX[v] - result.NodeWidth[v] / 2, result.NodeY[v] - result.NodeHeight[v] / 2, result.NodeX[v] + result.NodeWidth[v] / 2, result.NodeY[v] + result.NodeHeight[v] / 2);

	private static Box FrameBox(DreadResult result, int g) =>
		new(result.GroupLeft[g], result.GroupTop[g], result.GroupLeft[g] + result.GroupWidth[g], result.GroupTop[g] + result.GroupHeight[g]);

	/// <summary>The box with <paramref name="padding"/> around it and <paramref name="title"/> more above it.</summary>
	private static Box Grown(Box box, double padding, double title) =>
		new(box.Left - padding, box.Top - padding - title, box.Right + padding, box.Bottom + padding);

	private static bool Within(Box inner, Box outer) =>
		inner.Left >= outer.Left - Eps && inner.Top >= outer.Top - Eps && inner.Right <= outer.Right + Eps && inner.Bottom <= outer.Bottom + Eps;

	/// <summary>Whether the insides of the two boxes overlap.</summary>
	private static bool Overlap(Box a, Box b) =>
		a.Right > b.Left + Eps && a.Left < b.Right - Eps && a.Bottom > b.Top + Eps && a.Top < b.Bottom - Eps;

	/// <summary>Whether group <paramref name="g"/> holds node <paramref name="v"/> at any depth.</summary>
	private static bool HoldsNode(DreadInput input, int g, int v)
	{
		var group = input.NodeGroup[v];
		return group >= 0 && HoldsGroup(input, g, group);
	}

	/// <summary>Whether group <paramref name="g"/> is group <paramref name="h"/> or holds it at any depth.</summary>
	private static bool HoldsGroup(DreadInput input, int g, int h)
	{
		for (var x = h; x >= 0; x = input.GroupParent[x])
		{
			if (x == g)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether group <paramref name="g"/> holds an edge's end: its node, or its group.</summary>
	private static bool HoldsEnd(DreadInput input, int g, int node, int group) =>
		node >= 0 ? HoldsNode(input, g, node) : HoldsGroup(input, g, group);

	private static bool Judged(DreadInput input, DreadResult result, int label) =>
		input.LabelShown[label] && result.LabelPlaced[label] && !input.EdgeInvisible[label / DreadInput.LabelSlots];

	/// <summary>Whether the point lies on the border of the end's box: the node's as drawn, or the group's frame.</summary>
	private static bool OnEnd(DreadInput input, DreadResult result, int node, int group, double x, double y)
	{
		if (node >= 0)
		{
			return OnBorder(x, y, result.NodeX[node], result.NodeY[node], result.NodeWidth[node], result.NodeHeight[node]);
		}

		var width = result.GroupWidth[group];
		var height = result.GroupHeight[group];
		return result.GroupFramed[group] && OnBorder(x, y, result.GroupLeft[group] + width / 2, result.GroupTop[group] + height / 2, width, height);
	}

	private static bool OnBorder(double px, double py, double x, double y, double width, double height)
	{
		var dx = Math.Abs(px - x);
		var dy = Math.Abs(py - y);
		var inside = dx <= width / 2 + Eps && dy <= height / 2 + Eps;
		return inside && (Math.Abs(dx - width / 2) < Eps || Math.Abs(dy - height / 2) < Eps);
	}

	/// <summary>
	/// The pieces of edge <paramref name="e"/>'s trace within <paramref name="length"/> of its end at the target or at
	/// the source, from that end, which is a piece of no length when <paramref name="length"/> is 0.
	/// </summary>
	private static List<Segment> Stretch(DreadResult result, int e, bool atTarget, double length)
	{
		var pieces = new List<Segment>();
		var count = result.RouteLength[e];
		var left = length;
		for (var k = 0; k + 1 < count; k++)
		{
			var i = atTarget ? count - 1 - k : k;
			var j = atTarget ? i - 1 : i + 1;
			var ax = result.PointX(e, i);
			var ay = result.PointY(e, i);
			var bx = result.PointX(e, j);
			var by = result.PointY(e, j);
			var span = Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
			if (span >= left)
			{
				var f = span > 0 ? left / span : 0;
				pieces.Add(new Segment(ax, ay, ax + (bx - ax) * f, ay + (by - ay) * f, e, -1));
				break;
			}

			pieces.Add(new Segment(ax, ay, bx, by, e, -1));
			left -= span;
		}

		return pieces;
	}

	/// <summary>Whether the segment passes through the inside of the box.</summary>
	private static bool Hits(Segment s, double x, double y, double width, double height) =>
		s.MaxX > x - width / 2 + Eps && s.MinX < x + width / 2 - Eps && s.MaxY > y - height / 2 + Eps && s.MinY < y + height / 2 - Eps;

	/// <summary>The length two segments share when they lie on one line.</summary>
	private static double Overlap(Segment a, Segment b)
	{
		if (a.Horizontal && b.Horizontal && Math.Abs(a.Ay - b.Ay) < Eps)
		{
			return Math.Min(a.MaxX, b.MaxX) - Math.Max(a.MinX, b.MinX);
		}

		if (a.Vertical && b.Vertical && Math.Abs(a.Ax - b.Ax) < Eps)
		{
			return Math.Min(a.MaxY, b.MaxY) - Math.Max(a.MinY, b.MinY);
		}

		return 0;
	}
}
