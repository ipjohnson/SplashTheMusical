namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The routes of the layered path that run through no channel: a self loop beside its node, an edge between two nodes
/// of one rank, and a loop on the frame of a group whose edge leaves and enters it.
/// </summary>
/// <remarks>
/// <para>
/// The research code of ipjohnson/SplashTheMusical#824 draws none of them. All three are our own, and no paper is behind
/// them. They are written in the flow coordinates of <see cref="DreadRoutes"/>, c across the ranks and t along them.
/// </para>
/// <para>
/// A self loop leaves its node's side after its centre across the rank, runs out a pitch for each loop, and comes back
/// into the same side. The loops of one node nest, each a pitch further out and a little further from the node's centre
/// along the rank. Their labels sit side by side beyond the outermost loop, at the node's centre along the rank. All of it
/// lies in the room <see cref="DreadPorts"/> keeps beside the node, and <see cref="DreadTracks"/> makes the rank deep
/// enough for the labels, so a loop and its labels meet no other node, trace or label.
/// </para>
/// <para>
/// An edge between two nodes of one class of <see cref="DreadScratch.NodeClass"/> leaves its source on the side after the
/// rank, near the source's end that faces its target, runs across in the first half of the rank gap, before any track,
/// and enters its target on the same side near the end that faces the source. The edges inside one rank take levels of
/// their own in that half. Their labels sit on and beside the trace, and no room is kept for them.
/// </para>
/// <para>
/// A loop on a frame leaves the frame's side after its centre across the ranks, runs out into the gap that
/// <see cref="DreadCross"/> keeps after a band, and comes back. Its labels sit beyond it, and no room is kept for them.
/// </para>
/// </remarks>
internal static class DreadLoops
{
	/// <summary>How far inside its node's box the trace of an edge inside a rank leaves it.</summary>
	private const double Inset = 4;

	/// <summary>Writes the route and labels of each self loop and each edge inside a rank.</summary>
	public static void Run(DreadInput input, DreadScratch scratch, DreadResult result, double total, double minCross)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var ranks = scratch.RankCount;
		scratch.NodeLoops = DreadScratch.Ints(scratch.NodeLoops, n);
		scratch.NodeLoopSeen = DreadScratch.Ints(scratch.NodeLoopSeen, n);
		scratch.NodeLoopAt = DreadScratch.Doubles(scratch.NodeLoopAt, n);
		scratch.RankFlatSeen = DreadScratch.Ints(scratch.RankFlatSeen, ranks);
		var loops = scratch.NodeLoops;
		var seen = scratch.NodeLoopSeen;
		Array.Clear(loops, 0, n);
		Array.Clear(seen, 0, n);
		Array.Clear(scratch.RankFlatSeen, 0, ranks);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (IsLoop(input, scratch, e))
			{
				loops[input.EdgeSource[e]]++;
			}
		}

		for (var v = 0; v < n; v++)
		{
			scratch.NodeLoopAt[v] = Breadth(input, scratch, v) / 2 + loops[v] * input.Pitch;
		}

		scratch.RoutePoints = DreadScratch.Doubles(scratch.RoutePoints, 8);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (IsLoop(input, scratch, e))
			{
				Loop(input, scratch, result, e, total, minCross, horizontal, reversed);
			}
			else if (DreadTracks.IsFlat(input, scratch, e))
			{
				Flat(input, scratch, result, e, total, minCross, horizontal, reversed);
			}
		}
	}

	/// <summary>Writes the route and labels of each loop on a frame, once <see cref="DreadRoutes"/> has written the frames.</summary>
	public static void Frames(DreadInput input, DreadScratch scratch, DreadResult result, double total, double minCross)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var loops = scratch.NodeLoops;
		var seen = scratch.NodeLoopSeen;
		Array.Clear(loops, 0, n);
		Array.Clear(seen, 0, n);
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			if (scratch.EdgeFrameLoop[e] >= 0)
			{
				loops[input.EdgeSource[e]]++;
			}
		}

		var bands = scratch.BandCount;
		var points = scratch.RoutePoints;
		for (var e = 0; e < m; e++)
		{
			scratch.Check.Tick();
			var g = scratch.EdgeFrameLoop[e];
			var b = g >= 0 ? scratch.GroupBand[g] : -1;
			if (b < 0)
			{
				continue;
			}

			var v = input.EdgeSource[e];
			var count = loops[v];
			var k = seen[v]++;
			var slot = scratch.BandFirst[b] * bands + b;
			var side = DreadCross.End(scratch, scratch.BorderBottom[slot]);
			var first = scratch.FrameFirst[b];
			var last = scratch.FrameLast[b];
			var unit = Math.Min(input.Pitch, (DreadCross.BandGap - 2) / (count + 1));
			var reach = side + (k + 1) * unit;
			var middle = (first + last) / 2;
			var q = (last - first) / 2 * (k + 1) / (count + 1);
			var at = 0;
			at = DreadRoutes.Add(points, at, side, middle - q, total, minCross, horizontal, reversed);
			at = DreadRoutes.Add(points, at, reach, middle - q, total, minCross, horizontal, reversed);
			at = DreadRoutes.Add(points, at, reach, middle + q, total, minCross, horizontal, reversed);
			at = DreadRoutes.Add(points, at, side, middle + q, total, minCross, horizontal, reversed);
			Write(result, e, v, points, at);
			var labelAt = side + count * unit;
			for (var s = 0; s < DreadInput.LabelSlots; s++)
			{
				var label = e * DreadInput.LabelSlots + s;
				if (input.LabelShown[label])
				{
					var across = horizontal ? input.LabelHeight[label] : input.LabelWidth[label];
					labelAt += DreadPorts.LabelGap;
					DreadRoutes.Place(result, label, labelAt + across / 2, middle, total, minCross, horizontal, reversed);
					labelAt += across;
				}
			}
		}
	}

	/// <summary>Whether edge <paramref name="e"/> is a self loop of a node, and not a loop on a frame.</summary>
	public static bool IsLoop(DreadInput input, DreadScratch scratch, int e)
	{
		var v = input.EdgeSource[e];
		return v >= 0 && v == input.EdgeTarget[e] && scratch.EdgeFrameLoop[e] < 0;
	}

	private static void Loop(DreadInput input, DreadScratch scratch, DreadResult result, int e, double total, double minCross, bool horizontal, bool reversed)
	{
		var v = input.EdgeSource[e];
		var r = scratch.NodeRank[v];
		var k = scratch.NodeLoopSeen[v]++;
		var count = scratch.NodeLoops[v];
		var centre = DreadRoutes.NodeCentre(scratch, v);
		var side = centre + Breadth(input, scratch, v) / 2;
		var reach = side + (k + 1) * input.Pitch;
		var middle = scratch.LevelStart[r] + scratch.LevelDepth[r] / 2;
		var q = DreadTracks.Depth(input, v) / 2 * (k + 1) / (count + 1);
		var points = scratch.RoutePoints;
		var at = 0;
		at = DreadRoutes.Add(points, at, side, middle - q, total, minCross, horizontal, reversed);
		at = DreadRoutes.Add(points, at, reach, middle - q, total, minCross, horizontal, reversed);
		at = DreadRoutes.Add(points, at, reach, middle + q, total, minCross, horizontal, reversed);
		at = DreadRoutes.Add(points, at, side, middle + q, total, minCross, horizontal, reversed);
		Write(result, e, v, points, at);
		for (var s = 0; s < DreadInput.LabelSlots; s++)
		{
			var label = e * DreadInput.LabelSlots + s;
			if (input.LabelShown[label])
			{
				var across = horizontal ? input.LabelHeight[label] : input.LabelWidth[label];
				var labelAt = scratch.NodeLoopAt[v] + DreadPorts.LabelGap;
				DreadRoutes.Place(result, label, centre + labelAt + across / 2, middle, total, minCross, horizontal, reversed);
				scratch.NodeLoopAt[v] = labelAt + across;
			}
		}
	}

	private static void Flat(DreadInput input, DreadScratch scratch, DreadResult result, int e, double total, double minCross, bool horizontal, bool reversed)
	{
		var a = input.EdgeSource[e];
		var b = input.EdgeTarget[e];
		var r = scratch.NodeRank[a];
		var k = scratch.RankFlatSeen[r]++;
		var unit = Math.Min(input.Pitch, input.RankGap / 2 / (scratch.RankFlats[r] + 1));
		var toward = scratch.ItemPlace[scratch.NodeItem[a]] < scratch.ItemPlace[scratch.NodeItem[b]] ? 1.0 : -1.0;
		var halfA = Breadth(input, scratch, a) / 2;
		var halfB = Breadth(input, scratch, b) / 2;
		var cA = DreadRoutes.NodeCentre(scratch, a) + toward * (halfA - Math.Min(Inset, halfA));
		var cB = DreadRoutes.NodeCentre(scratch, b) - toward * (halfB - Math.Min(Inset, halfB));
		var middle = scratch.LevelStart[r] + scratch.LevelDepth[r] / 2;
		var tA = middle + DreadTracks.Depth(input, a) / 2;
		var tB = middle + DreadTracks.Depth(input, b) / 2;
		var level = scratch.LevelStart[r] + scratch.LevelDepth[r] + (k + 1) * unit;
		var points = scratch.RoutePoints;
		var at = 0;
		at = DreadRoutes.Add(points, at, cA, tA, total, minCross, horizontal, reversed);
		at = DreadRoutes.Add(points, at, cA, level, total, minCross, horizontal, reversed);
		at = DreadRoutes.Add(points, at, cB, level, total, minCross, horizontal, reversed);
		at = DreadRoutes.Add(points, at, cB, tB, total, minCross, horizontal, reversed);
		Write(result, e, a, points, at);
		for (var s = 0; s < DreadInput.LabelSlots; s++)
		{
			var label = e * DreadInput.LabelSlots + s;
			if (!input.LabelShown[label])
			{
				continue;
			}

			var across = horizontal ? input.LabelHeight[label] : input.LabelWidth[label];
			var c = s == DreadInput.CentreLabel ? (cA + cB) / 2
				: s == DreadInput.TailLabel ? cA - toward * (DreadPorts.LabelGap + across / 2)
				: cB + toward * (DreadPorts.LabelGap + across / 2);
			var t = s == DreadInput.CentreLabel ? level : s == DreadInput.TailLabel ? (tA + level) / 2 : (tB + level) / 2;
			DreadRoutes.Place(result, label, c, t, total, minCross, horizontal, reversed);
		}
	}

	/// <summary>The breadth of node <paramref name="v"/>'s box across its rank, without the room of its self loops.</summary>
	private static double Breadth(DreadInput input, DreadScratch scratch, int v) =>
		scratch.ItemBreadth[scratch.NodeItem[v]] - scratch.NodeLoopRoom[v];

	private static void Write(DreadResult result, int e, int owner, double[] points, int count)
	{
		for (var p = 0; p < count; p++)
		{
			result.AddPoint(e, points[2 * p], points[2 * p + 1]);
		}

		result.RouteOwner[e] = owner;
	}
}
