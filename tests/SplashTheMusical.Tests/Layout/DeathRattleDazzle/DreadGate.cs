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
/// Three things the research code has no case of are judged here as follows. An edge end that is a group lies on the
/// border of the group's frame. An invisible edge is not drawn, so its route and its labels are not judged. A label the
/// engine did not place is not judged.
/// </para>
/// </remarks>
internal sealed class DreadGate
{
	private const double Eps = 0.01;

	public int NodeOverlaps { get; private set; }

	public int TracesThroughNodes { get; private set; }

	public int TracesOnOneLine { get; private set; }

	public int SlantedSegments { get; private set; }

	public int EndsOffBorder { get; private set; }

	public int LabelHits { get; private set; }

	public bool Passes => NodeOverlaps + TracesThroughNodes + TracesOnOneLine + SlantedSegments + EndsOffBorder + LabelHits == 0;

	/// <summary>Each fault the gate found, by its name and count, for a check's message.</summary>
	public override string ToString() =>
		$"node overlaps {NodeOverlaps}, traces through nodes {TracesThroughNodes}, traces on one line {TracesOnOneLine}, "
		+ $"slanted segments {SlantedSegments}, ends off border {EndsOffBorder}, label hits {LabelHits}";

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
		}

		return gate;
	}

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
