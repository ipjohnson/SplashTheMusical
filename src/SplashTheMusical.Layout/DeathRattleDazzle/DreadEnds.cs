namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// Edges that end on a group. The layered path lays out a work graph in which every edge's end is a node, and then
/// writes the drawing of the input from it, with each route cut where it meets the frame of the group it ends on.
/// </summary>
/// <remarks>
/// <para>
/// The research code of ipjohnson/SplashTheMusical#824 leaves an edge that ends on a group out of its data, and #824
/// lists it as not handled. All of this is our own, and no paper is behind it.
/// </para>
/// <para>
/// An end that is a group stands in the work graph for a node, in one of four ways. A group that holds no node at any
/// depth becomes a frame node: a node of its frame's size in the group that holds it, which keeps that size, and whose
/// box is the group's frame. The group and the groups inside it leave the work graph, and their frames are placed inside
/// the frame node's box as <see cref="DreadRoutes.Empties"/> places them. An edge whose two ends are one group that holds
/// a node is a loop on its frame, which <see cref="DreadLoops"/> draws. An end on a group that holds the other end
/// becomes a node of no size outside the group, in the group that holds it, so the route leaves the frame. Any other end
/// on a group becomes the first node the group holds by declared order, so the group is ranked after or before the other
/// end as that node is, and the route enters the frame on the way there.
/// </para>
/// <para>
/// A route of the last two kinds is cut at the first point, walking from its other end, where it meets the frame of its
/// group, so it ends on the frame's border. Each part of the route that is kept is a part of a route of the work graph,
/// so it keeps clear of every node as that route does. The labels of a cut route are placed again: the centre label at
/// the middle of its longest segment, and a label at a cut end beside the route's last or first segment. A label keeps
/// the marker at a cut end and a label lift clear of that end, and a centre label whose middle lies closer to an end
/// moves along its segment when the segment is long enough. No room is kept for them.
/// </para>
/// <para>
/// A graph with no edge that ends on a group is laid out as it is, with no work graph.
/// </para>
/// </remarks>
internal static class DreadEnds
{
	/// <summary>How close a point is to a frame's border to lie on it.</summary>
	private const double Eps = 1e-9;

	/// <summary>What <see cref="End"/> gives for an end that takes a new node outside its group.</summary>
	private const int Outside = -2;

	/// <summary>The key of a node the author did not declare, before its index is added, as <see cref="DreadCycles"/> keys it.</summary>
	private const double Undeclared = 1e9;

	/// <summary>
	/// Gives the graph the layered path lays out for <paramref name="input"/>: <paramref name="input"/> itself when no
	/// edge ends on a group, or else a work graph whose first nodes are the input's. Fills the frame nodes, the loops on
	/// frames and the groups each route is cut at in <paramref name="scratch"/> for the graph it gives.
	/// </summary>
	public static DreadInput Work(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var groups = input.GroupCount;
		var any = false;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			any = any || input.EdgeSource[e] < 0 || input.EdgeTarget[e] < 0;
		}

		if (!any)
		{
			Plain(input, scratch);
			return input;
		}

		scratch.GroupHolds = DreadScratch.Bools(scratch.GroupHolds, groups);
		scratch.GroupEnd = DreadScratch.Bools(scratch.GroupEnd, groups);
		scratch.GroupFrameNode = DreadScratch.Bools(scratch.GroupFrameNode, groups);
		scratch.GroupDropped = DreadScratch.Bools(scratch.GroupDropped, groups);
		scratch.GroupWork = DreadScratch.Ints(scratch.GroupWork, groups);
		scratch.GroupNode = DreadScratch.Ints(scratch.GroupNode, groups);
		var holds = scratch.GroupHolds;
		var isEnd = scratch.GroupEnd;
		var frameNode = scratch.GroupFrameNode;
		var dropped = scratch.GroupDropped;
		Array.Clear(holds, 0, groups);
		Array.Clear(isEnd, 0, groups);
		for (var v = 0; v < n; v++)
		{
			for (var g = input.NodeGroup[v]; g >= 0 && !holds[g]; g = input.GroupParent[g])
			{
				scratch.Check.Tick();
				holds[g] = true;
			}
		}

		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (input.EdgeSource[e] < 0)
			{
				isEnd[input.EdgeSourceGroup[e]] = true;
			}

			if (input.EdgeTarget[e] < 0)
			{
				isEnd[input.EdgeTargetGroup[e]] = true;
			}
		}

		// A group comes after the group that holds it, so a group's frame node is known before its parent is looked at.
		for (var g = groups - 1; g >= 0; g--)
		{
			frameNode[g] = isEnd[g] && !holds[g];
			if (frameNode[g])
			{
				for (var p = input.GroupParent[g]; p >= 0 && !holds[p]; p = input.GroupParent[p])
				{
					scratch.Check.Tick();
					holds[p] = true;
				}
			}
		}

		var workGroups = 0;
		var frames = 0;
		for (var g = 0; g < groups; g++)
		{
			scratch.Check.Tick();
			var parent = input.GroupParent[g];
			dropped[g] = frameNode[g] || (parent >= 0 && dropped[parent]);
			scratch.GroupWork[g] = dropped[g] ? -1 : workGroups++;
			scratch.GroupNode[g] = frameNode[g] ? n + frames++ : -1;
		}

		Sizes(input, scratch);
		var outside = 0;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			outside += IsOutside(input, scratch, e, true) ? 1 : 0;
			outside += IsOutside(input, scratch, e, false) ? 1 : 0;
		}

		var work = new DreadInput(n + frames + outside, m, workGroups, input.SameRankCount, input.OutlinePointCount)
		{
			Direction = input.Direction,
			NodeGap = input.NodeGap,
			RankGap = input.RankGap,
			Pitch = input.Pitch,
			Compaction = input.Compaction,
		};
		Nodes(input, scratch, work);
		Groups(input, scratch, work);
		Edges(input, scratch, work, n + frames);
		return work;
	}

	/// <summary>Fills the arrays of <see cref="Work"/> for <paramref name="input"/> laid out as it is: no frame node, no loop on a frame, and no cut.</summary>
	public static void Plain(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		scratch.NodeFixed = DreadScratch.Bools(scratch.NodeFixed, n);
		scratch.EdgeFrameLoop = DreadScratch.Ints(scratch.EdgeFrameLoop, m);
		scratch.EdgeCutSource = DreadScratch.Ints(scratch.EdgeCutSource, m);
		scratch.EdgeCutTarget = DreadScratch.Ints(scratch.EdgeCutTarget, m);
		Array.Clear(scratch.NodeFixed, 0, n);
		Array.Fill(scratch.EdgeFrameLoop, -1, 0, m);
		Array.Fill(scratch.EdgeCutSource, -1, 0, m);
		Array.Fill(scratch.EdgeCutTarget, -1, 0, m);
	}

	/// <summary>
	/// Writes the drawing of <paramref name="input"/> from <paramref name="drawn"/>, the drawing of the work graph
	/// <paramref name="work"/>, and gives it.
	/// </summary>
	public static DreadResult Finish(DreadInput input, DreadInput work, DreadScratch scratch, DreadResult drawn)
	{
		var n = input.NodeCount;
		var result = scratch.Drawing(input);
		result.Width = drawn.Width;
		result.Height = drawn.Height;
		for (var v = 0; v < n; v++)
		{
			result.NodeX[v] = drawn.NodeX[v];
			result.NodeY[v] = drawn.NodeY[v];
			result.NodeWidth[v] = drawn.NodeWidth[v];
			result.NodeHeight[v] = drawn.NodeHeight[v];
		}

		Frames(input, scratch, drawn, result);
		var longest = 0;
		for (var e = 0; e < input.EdgeCount; e++)
		{
			longest = Math.Max(longest, drawn.RouteLength[e]);
		}

		scratch.RoutePoints = DreadScratch.Doubles(scratch.RoutePoints, 2 * longest);
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			Route(input, work, scratch, drawn, result, e);
		}

		return result;
	}

	/// <summary>Copies the nodes of the input to the work graph, and adds each frame node, of its group's frame's size.</summary>
	private static void Nodes(DreadInput input, DreadScratch scratch, DreadInput work)
	{
		var n = input.NodeCount;
		scratch.NodeFixed = DreadScratch.Bools(scratch.NodeFixed, work.NodeCount);
		Array.Clear(scratch.NodeFixed, 0, work.NodeCount);
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			work.NodeWidth[v] = input.NodeWidth[v];
			work.NodeHeight[v] = input.NodeHeight[v];
			work.NodeGroup[v] = input.NodeGroup[v] >= 0 ? scratch.GroupWork[input.NodeGroup[v]] : -1;
			work.NodeDeclared[v] = input.NodeDeclared[v];
			work.NodeOutline[v] = input.NodeOutline[v];
		}

		for (var v = n; v <= work.NodeCount; v++)
		{
			work.NodeOutline[v] = input.OutlinePointCount;
		}

		Array.Copy(input.Outline, work.Outline, 2 * input.OutlinePointCount);
		for (var v = n; v < work.NodeCount; v++)
		{
			work.NodeDeclared[v] = -1;
		}

		for (var g = 0; g < input.GroupCount; g++)
		{
			scratch.Check.Tick();
			var v = scratch.GroupNode[g];
			if (v >= 0)
			{
				var parent = input.GroupParent[g];
				work.NodeWidth[v] = scratch.EndWidth[g];
				work.NodeHeight[v] = scratch.EndHeight[g];
				work.NodeGroup[v] = parent >= 0 ? scratch.GroupWork[parent] : -1;
				scratch.NodeFixed[v] = true;
			}
		}
	}

	private static void Groups(DreadInput input, DreadScratch scratch, DreadInput work)
	{
		for (var g = 0; g < input.GroupCount; g++)
		{
			scratch.Check.Tick();
			var w = scratch.GroupWork[g];
			if (w < 0)
			{
				continue;
			}

			var parent = input.GroupParent[g];
			work.GroupParent[w] = parent >= 0 ? scratch.GroupWork[parent] : -1;
			work.GroupPadding[w] = input.GroupPadding[g];
			work.GroupTitleWidth[w] = input.GroupTitleWidth[g];
			work.GroupTitleHeight[w] = input.GroupTitleHeight[g];
			work.GroupDirection[w] = input.GroupDirection[g];
		}

		for (var p = 0; p < input.SameRankCount; p++)
		{
			work.SameRankFirst[p] = input.SameRankFirst[p];
			work.SameRankSecond[p] = input.SameRankSecond[p];
		}
	}

	/// <summary>
	/// Copies the edges to the work graph with each end that is a group made a node, the nodes outside groups numbered
	/// from <paramref name="firstOutside"/>, and fills the loops on frames and the cuts.
	/// </summary>
	private static void Edges(DreadInput input, DreadScratch scratch, DreadInput work, int firstOutside)
	{
		var m = input.EdgeCount;
		scratch.EdgeFrameLoop = DreadScratch.Ints(scratch.EdgeFrameLoop, m);
		scratch.EdgeCutSource = DreadScratch.Ints(scratch.EdgeCutSource, m);
		scratch.EdgeCutTarget = DreadScratch.Ints(scratch.EdgeCutTarget, m);
		var next = firstOutside;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			work.EdgeDeclared[e] = input.EdgeDeclared[e];
			work.EdgeLine[e] = input.EdgeLine[e];
			work.EdgeMinLength[e] = input.EdgeMinLength[e];
			work.EdgeInvisible[e] = input.EdgeInvisible[e];
			work.EdgeSourceMarker[e] = input.EdgeSourceMarker[e];
			work.EdgeTargetMarker[e] = input.EdgeTargetMarker[e];
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				work.LabelShown[label] = input.LabelShown[label];
				work.LabelWidth[label] = input.LabelWidth[label];
				work.LabelHeight[label] = input.LabelHeight[label];
			}

			scratch.EdgeFrameLoop[e] = -1;
			scratch.EdgeCutSource[e] = -1;
			scratch.EdgeCutTarget[e] = -1;
			var sourceGroup = input.EdgeSource[e] < 0 ? input.EdgeSourceGroup[e] : -1;
			var targetGroup = input.EdgeTarget[e] < 0 ? input.EdgeTargetGroup[e] : -1;
			if (sourceGroup >= 0 && sourceGroup == targetGroup && !scratch.GroupFrameNode[sourceGroup])
			{
				scratch.EdgeFrameLoop[e] = scratch.GroupWork[sourceGroup];
				continue;
			}

			for (var end = 0; end < 2; end++)
			{
				var source = end == 0;
				var v = End(input, scratch, e, source);
				if (v == Outside)
				{
					var group = source ? input.EdgeSourceGroup[e] : input.EdgeTargetGroup[e];
					var parent = input.GroupParent[group];
					v = next++;
					work.NodeGroup[v] = parent >= 0 ? scratch.GroupWork[parent] : -1;
				}

				if (source)
				{
					work.EdgeSource[e] = v;
				}
				else
				{
					work.EdgeTarget[e] = v;
				}
			}
		}

		Reps(scratch, work);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (scratch.EdgeFrameLoop[e] >= 0)
			{
				work.EdgeSource[e] = scratch.WorkRep[scratch.EdgeFrameLoop[e]];
				work.EdgeTarget[e] = work.EdgeSource[e];
				continue;
			}

			if (work.EdgeSource[e] < 0)
			{
				work.EdgeSource[e] = scratch.WorkRep[scratch.EdgeCutSource[e]];
			}

			if (work.EdgeTarget[e] < 0)
			{
				work.EdgeTarget[e] = scratch.WorkRep[scratch.EdgeCutTarget[e]];
			}
		}
	}

	/// <summary>
	/// The work graph's node at the source end, or the target end, of edge <paramref name="e"/>: the node itself, a frame
	/// node, <see cref="Outside"/> for a new node outside the group, or -1 for the group's first node, which
	/// <see cref="Reps"/> finds. Sets the cut of an end that is a group that holds a node.
	/// </summary>
	private static int End(DreadInput input, DreadScratch scratch, int e, bool source)
	{
		var node = source ? input.EdgeSource[e] : input.EdgeTarget[e];
		var group = source ? input.EdgeSourceGroup[e] : input.EdgeTargetGroup[e];
		if (node >= 0)
		{
			return node;
		}

		if (scratch.GroupFrameNode[group])
		{
			return scratch.GroupNode[group];
		}

		if (source)
		{
			scratch.EdgeCutSource[e] = scratch.GroupWork[group];
		}
		else
		{
			scratch.EdgeCutTarget[e] = scratch.GroupWork[group];
		}

		return IsOutside(input, scratch, e, source) ? Outside : -1;
	}

	/// <summary>
	/// Whether the source end, or the target end, of edge <paramref name="e"/> is a group that holds a node and holds the
	/// other end, so the work graph gives it a node outside the group.
	/// </summary>
	private static bool IsOutside(DreadInput input, DreadScratch scratch, int e, bool source)
	{
		var group = source ? (input.EdgeSource[e] < 0 ? input.EdgeSourceGroup[e] : -1) : (input.EdgeTarget[e] < 0 ? input.EdgeTargetGroup[e] : -1);
		if (group < 0 || scratch.GroupFrameNode[group])
		{
			return false;
		}

		var otherNode = source ? input.EdgeTarget[e] : input.EdgeSource[e];
		var otherGroup = source ? input.EdgeTargetGroup[e] : input.EdgeSourceGroup[e];
		if (otherNode < 0 && otherGroup == group)
		{
			return false;
		}

		var from = otherNode >= 0 ? input.NodeGroup[otherNode] : otherGroup;
		for (var g = from; g >= 0; g = input.GroupParent[g])
		{
			scratch.Check.Tick();
			if (g == group)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Finds for each group of the work graph the first node it holds at any depth by declared order, and by index on a tie.</summary>
	private static void Reps(DreadScratch scratch, DreadInput work)
	{
		var groups = work.GroupCount;
		scratch.WorkRep = DreadScratch.Ints(scratch.WorkRep, groups);
		var rep = scratch.WorkRep;
		Array.Fill(rep, -1, 0, groups);
		for (var v = 0; v < work.NodeCount; v++)
		{
			for (var g = work.NodeGroup[v]; g >= 0; g = work.GroupParent[g])
			{
				scratch.Check.Tick();
				if (rep[g] < 0 || Key(work, v) < Key(work, rep[g]))
				{
					rep[g] = v;
				}
			}
		}
	}

	private static double Key(DreadInput input, int v) => input.NodeDeclared[v] < 0 ? Undeclared + v : input.NodeDeclared[v];

	/// <summary>
	/// The frame size of each group the work graph leaves out, from the innermost out, as <see cref="DreadBands"/> sizes the
	/// frame of a group that holds no node.
	/// </summary>
	private static void Sizes(DreadInput input, DreadScratch scratch)
	{
		var groups = input.GroupCount;
		scratch.EndWidth = DreadScratch.Doubles(scratch.EndWidth, groups);
		scratch.EndHeight = DreadScratch.Doubles(scratch.EndHeight, groups);
		scratch.EndRow = DreadScratch.Doubles(scratch.EndRow, groups);
		scratch.EndTallest = DreadScratch.Doubles(scratch.EndTallest, groups);
		var width = scratch.EndWidth;
		var height = scratch.EndHeight;
		var row = scratch.EndRow;
		var tallest = scratch.EndTallest;
		Array.Fill(row, -1, 0, groups);
		Array.Clear(tallest, 0, groups);
		for (var g = groups - 1; g >= 0; g--)
		{
			scratch.Check.Tick();
			width[g] = 0;
			height[g] = 0;
			if (!scratch.GroupDropped[g])
			{
				continue;
			}

			var padding = input.GroupPadding[g];
			if (row[g] < 0)
			{
				width[g] = input.GroupTitleWidth[g];
				height[g] = input.GroupTitleHeight[g];
			}
			else
			{
				width[g] = Math.Max(input.GroupTitleWidth[g], row[g] + 2 * padding);
				height[g] = input.GroupTitleHeight[g] + tallest[g] + 2 * padding;
			}

			var parent = input.GroupParent[g];
			if (parent >= 0 && scratch.GroupDropped[parent])
			{
				row[parent] = row[parent] < 0 ? width[g] : row[parent] + input.NodeGap + width[g];
				tallest[parent] = Math.Max(tallest[parent], height[g]);
			}
		}
	}

	/// <summary>
	/// Writes each group's frame: the work graph's frame of a group it keeps, the box of a frame node, and a frame inside a
	/// frame node's box in a row after its parent's padding and title, as <see cref="DreadRoutes.Empties"/> places it.
	/// </summary>
	private static void Frames(DreadInput input, DreadScratch scratch, DreadResult drawn, DreadResult result)
	{
		var groups = input.GroupCount;
		scratch.EndNextX = DreadScratch.Doubles(scratch.EndNextX, groups);
		scratch.EndNextY = DreadScratch.Doubles(scratch.EndNextY, groups);
		for (var g = 0; g < groups; g++)
		{
			scratch.Check.Tick();
			var w = scratch.GroupWork[g];
			if (w >= 0)
			{
				result.GroupFramed[g] = drawn.GroupFramed[w];
				result.GroupLeft[g] = drawn.GroupLeft[w];
				result.GroupTop[g] = drawn.GroupTop[w];
				result.GroupWidth[g] = drawn.GroupWidth[w];
				result.GroupHeight[g] = drawn.GroupHeight[w];
				continue;
			}

			var v = scratch.GroupNode[g];
			if (v >= 0)
			{
				result.GroupLeft[g] = drawn.NodeX[v] - drawn.NodeWidth[v] / 2;
				result.GroupTop[g] = drawn.NodeY[v] - drawn.NodeHeight[v] / 2;
			}
			else
			{
				var parent = input.GroupParent[g];
				result.GroupLeft[g] = scratch.EndNextX[parent];
				result.GroupTop[g] = scratch.EndNextY[parent];
				scratch.EndNextX[parent] += scratch.EndWidth[g] + input.NodeGap;
			}

			result.GroupFramed[g] = true;
			result.GroupWidth[g] = scratch.EndWidth[g];
			result.GroupHeight[g] = scratch.EndHeight[g];
			scratch.EndNextX[g] = result.GroupLeft[g] + input.GroupPadding[g];
			scratch.EndNextY[g] = result.GroupTop[g] + input.GroupTitleHeight[g] + input.GroupPadding[g];
		}
	}

	/// <summary>Writes edge <paramref name="e"/>'s route, cut at the frames of its ends' groups, and its labels.</summary>
	private static void Route(DreadInput input, DreadInput work, DreadScratch scratch, DreadResult drawn, DreadResult result, int e)
	{
		var points = scratch.RoutePoints;
		var count = drawn.RouteLength[e];
		for (var i = 0; i < count; i++)
		{
			points[2 * i] = drawn.PointX(e, i);
			points[2 * i + 1] = drawn.PointY(e, i);
		}

		var cutTarget = scratch.EdgeCutTarget[e];
		var cutSource = scratch.EdgeCutSource[e];
		if (cutTarget >= 0)
		{
			count = CutEnd(points, count, drawn, cutTarget);
		}

		if (cutSource >= 0)
		{
			count = CutStart(points, count, drawn, cutSource);
		}

		for (var i = 0; i < count; i++)
		{
			result.AddPoint(e, points[2 * i], points[2 * i + 1]);
		}

		var owner = drawn.RouteOwner[e];
		result.RouteOwner[e] = owner < input.NodeCount ? owner : -1;
		for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
		{
			var label = e * DreadInput.LabelSlots + slot;
			result.LabelPlaced[label] = drawn.LabelPlaced[label];
			result.LabelX[label] = drawn.LabelX[label];
			result.LabelY[label] = drawn.LabelY[label];
		}

		if ((cutTarget < 0 && cutSource < 0) || count == 0)
		{
			return;
		}

		var centre = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
		if (work.LabelShown[centre])
		{
			var longest = 0;
			var length = -1.0;
			for (var i = 0; i + 1 < count; i++)
			{
				var span = Math.Abs(points[2 * i + 2] - points[2 * i]) + Math.Abs(points[2 * i + 3] - points[2 * i + 1]);
				if (span > length)
				{
					length = span;
					longest = i;
				}
			}

			var next = Math.Min(longest + 1, count - 1);
			var ax = points[2 * longest];
			var ay = points[2 * longest + 1];
			var bx = points[2 * next];
			var by = points[2 * next + 1];
			var half = (Math.Abs(by - ay) <= Math.Abs(bx - ax) ? work.LabelWidth[centre] : work.LabelHeight[centre]) / 2;
			var low = half + (longest == 0 ? DreadRoutes.LabelLift + work.EdgeSourceMarker[e] : 0);
			var high = length - half - (next == count - 1 ? DreadRoutes.LabelLift + work.EdgeTargetMarker[e] : 0);
			if (low <= high && (length / 2 < low || length / 2 > high))
			{
				// The middle lies within a marker and a label lift of an end, so the label moves along to clear it.
				var along = Math.Clamp(length / 2, low, high) / length;
				Put(result, centre, ax + (bx - ax) * along, ay + (by - ay) * along);
			}
			else
			{
				Put(result, centre, (ax + bx) / 2, (ay + by) / 2);
			}
		}

		var head = e * DreadInput.LabelSlots + DreadInput.HeadLabel;
		if (cutTarget >= 0 && work.LabelShown[head])
		{
			Beside(work, result, head, points, count - 1, Math.Max(count - 2, 0), DreadRoutes.LabelLift + work.EdgeTargetMarker[e]);
		}

		var tail = e * DreadInput.LabelSlots + DreadInput.TailLabel;
		if (cutSource >= 0 && work.LabelShown[tail])
		{
			Beside(work, result, tail, points, 0, Math.Min(1, count - 1), DreadRoutes.LabelLift + work.EdgeSourceMarker[e]);
		}
	}

	/// <summary>
	/// Places <paramref name="label"/> beside the segment from point <paramref name="end"/> of <paramref name="points"/>
	/// toward point <paramref name="toward"/>, <paramref name="lift"/> along it from the end and a label gap to its side.
	/// </summary>
	private static void Beside(DreadInput work, DreadResult result, int label, double[] points, int end, int toward, double lift)
	{
		var ex = points[2 * end];
		var ey = points[2 * end + 1];
		var dx = points[2 * toward] - ex;
		var dy = points[2 * toward + 1] - ey;
		var width = work.LabelWidth[label];
		var height = work.LabelHeight[label];
		if (Math.Abs(dx) >= Math.Abs(dy))
		{
			var step = dx < 0 ? -1.0 : 1.0;
			Put(result, label, ex + step * (lift + width / 2), ey + DreadPorts.LabelGap + height / 2);
		}
		else
		{
			var step = dy < 0 ? -1.0 : 1.0;
			Put(result, label, ex + DreadPorts.LabelGap + width / 2, ey + step * (lift + height / 2));
		}
	}

	private static void Put(DreadResult result, int label, double x, double y)
	{
		result.LabelPlaced[label] = true;
		result.LabelX[label] = x;
		result.LabelY[label] = y;
	}

	/// <summary>
	/// Cuts the route of <paramref name="count"/> points at the first point, from its start, on the frame of work group
	/// <paramref name="group"/>, and gives the points it keeps. A route that never meets the frame is kept whole.
	/// </summary>
	private static int CutEnd(double[] points, int count, DreadResult drawn, int group)
	{
		for (var i = 0; i + 1 < count; i++)
		{
			var at = Touch(points, i, i + 1, drawn, group);
			if (at >= 0)
			{
				Along(points, i, i + 1, at, i + 1);
				return i + 2;
			}
		}

		return count;
	}

	/// <summary>
	/// Cuts the route of <paramref name="count"/> points at the first point, from its end, on the frame of work group
	/// <paramref name="group"/>, and gives the points it keeps, moved to the start of <paramref name="points"/>.
	/// </summary>
	private static int CutStart(double[] points, int count, DreadResult drawn, int group)
	{
		for (var i = count - 1; i > 0; i--)
		{
			var at = Touch(points, i, i - 1, drawn, group);
			if (at >= 0)
			{
				Along(points, i, i - 1, at, i - 1);
				Array.Copy(points, 2 * (i - 1), points, 0, 2 * (count - i + 1));
				return count - i + 1;
			}
		}

		return count;
	}

	/// <summary>Writes the point <paramref name="at"/> along the segment from point <paramref name="from"/> toward point <paramref name="to"/> over point <paramref name="into"/>.</summary>
	private static void Along(double[] points, int from, int to, double at, int into)
	{
		var px = points[2 * from];
		var py = points[2 * from + 1];
		var qx = points[2 * to];
		var qy = points[2 * to + 1];
		var horizontal = Math.Abs(py - qy) <= Math.Abs(px - qx);
		var step = horizontal ? (qx < px ? -1.0 : 1.0) : (qy < py ? -1.0 : 1.0);
		points[2 * into] = horizontal ? px + step * at : px;
		points[2 * into + 1] = horizontal ? py : py + step * at;
	}

	/// <summary>
	/// How far along the segment from point <paramref name="from"/> toward point <paramref name="to"/> it first meets the
	/// border of the frame of work group <paramref name="group"/>, or -1 when it does not. The segment runs across or down
	/// the page.
	/// </summary>
	private static double Touch(double[] points, int from, int to, DreadResult drawn, int group)
	{
		var px = points[2 * from];
		var py = points[2 * from + 1];
		var qx = points[2 * to];
		var qy = points[2 * to + 1];
		var left = drawn.GroupLeft[group];
		var top = drawn.GroupTop[group];
		var right = left + drawn.GroupWidth[group];
		var bottom = top + drawn.GroupHeight[group];
		return Math.Abs(py - qy) <= Math.Abs(px - qx)
			? Meet(px, qx, py, left, right, top, bottom)
			: Meet(py, qy, px, top, bottom, left, right);
	}

	/// <summary>
	/// How far from <paramref name="p"/> a segment from <paramref name="p"/> to <paramref name="q"/> on the line
	/// <paramref name="line"/> first meets a box from <paramref name="low"/> to <paramref name="high"/> along it and from
	/// <paramref name="sideLow"/> to <paramref name="sideHigh"/> across it, or -1.
	/// </summary>
	private static double Meet(double p, double q, double line, double low, double high, double sideLow, double sideHigh)
	{
		if (line < sideLow - Eps || line > sideHigh + Eps)
		{
			return -1;
		}

		var least = Math.Min(p, q);
		var most = Math.Max(p, q);
		var best = -1.0;
		if (low >= least - Eps && low <= most + Eps)
		{
			best = Math.Abs(low - p);
		}

		if (high >= least - Eps && high <= most + Eps && (best < 0 || Math.Abs(high - p) < best))
		{
			best = Math.Abs(high - p);
		}

		// A segment that runs along the box's side meets it where it first lies beside the box.
		if (Math.Abs(line - sideLow) <= Eps || Math.Abs(line - sideHigh) <= Eps)
		{
			var x = Math.Clamp(p, low, high);
			if (x >= least - Eps && x <= most + Eps && (best < 0 || Math.Abs(x - p) < best))
			{
				best = Math.Abs(x - p);
			}
		}

		return best;
	}
}
