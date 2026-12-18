namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The end of the layered path's drawing: the coordinates of the items turned to the page for the graph's direction,
/// and written to a <see cref="DreadResult"/> as each node's centre and size, each edge's route through its ports and
/// tracks, each edge's label and the frame of each group.
/// </summary>
/// <remarks>
/// <para>
/// It is the end of the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824 that
/// follows the comment that begins "Everything after the order is fixed", up to the slide rules. All of it is the
/// research code's own, and no paper is behind it.
/// </para>
/// <para>
/// A route runs from its node's border through each rank it passes, and turns into a track of a channel where its ends
/// do not line up. A point on the last point is dropped, and a point in line with the last two takes the last one's
/// place, so a route has a point only where it turns. An edge the cycle stage turned is drawn from its head and then
/// reversed. A route's owner is the edge's source, whose ports the research code lets the edge's siblings share. A label
/// sits on its trace just before its target, which works left to right and is too wide top to bottom, as #824 records.
/// </para>
/// <para>
/// The research code puts a label's far side <see cref="LabelLift"/> before the rank, where the marker at the target
/// lies, so the label covers an arrowhead or touches it. Here each label keeps the length of the marker at its end,
/// from <see cref="DreadInput.EdgeSourceMarker"/> and <see cref="DreadInput.EdgeTargetMarker"/>, and a label lift beyond
/// it, and <see cref="DreadTracks"/> deepens the channel to hold that room. We chose the marker lengths of the caller
/// over a label in the middle of its trace because the label stays beside the node it leads to, as the research code
/// places it, and moves no further than the marker needs. This is our own.
/// </para>
/// <para>
/// A frame spans its band's border items across the flow and its nodes with 16 to spare along it. The research code
/// estimates a group's title as 13 times 0.56 per character, and here the title is
/// <see cref="DreadInput.GroupTitleWidth"/>, with the research code's 24 of room. A title wider than its frame widens a
/// frame in the last rank of a left-to-right graph, where nothing lies beyond it. The research code shortens any other
/// title to fit, which a drawing of positions leaves to the renderer.
/// </para>
/// <para>
/// A frame of a group inside a group, and of a group that holds no node, is our own. A band's frame holds the frames of
/// the bands inside it with its padding around them and its title's height on the side that is the top of the page, and
/// keeps at least the research code's 16 beyond its own nodes. It is written after the frames it holds, so a title that
/// widens an inner frame widens the outer one too. A group that holds no node and lies in a band is the frame of its
/// item. One in no band is placed in a row beyond the drawing, and the groups inside such a group in a row inside it.
/// </para>
/// <para>
/// A label at an edge's tail sits beside its first segment just after the rank it leaves, and a label at its head beside
/// its last segment just before the rank it enters, beyond the centre label. A self loop, an edge inside a rank and a
/// loop on a group's frame are drawn by <see cref="DreadLoops"/>. These are our own.
/// </para>
/// </remarks>
internal static class DreadRoutes
{
	/// <summary>How close two points are to count as one, or two coordinates to count as one line.</summary>
	private const double Same = 1e-6;

	/// <summary>The least room between a frame and the deepest end of its nodes along the flow, which the research code gives it.</summary>
	public const double FrameRoom = 16;

	/// <summary>The room a title keeps beyond its width.</summary>
	private const double TitleRoom = 24;

	/// <summary>The room between a label and the marker at the end of its edge in the next rank, or the rank when the end has none.</summary>
	public const double LabelLift = 10;

	public static void Run(DreadInput input, DreadScratch scratch, DreadResult result)
	{
		var n = input.NodeCount;
		var ranks = scratch.RankCount;
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var levelStart = scratch.LevelStart;
		var levelDepth = scratch.LevelDepth;
		var rank = scratch.NodeRank;
		var total = levelStart[ranks - 1] + levelDepth[ranks - 1] + scratch.EndRoom;
		var minCross = double.PositiveInfinity;
		var maxCross = double.NegativeInfinity;
		for (var i = 0; i < scratch.ItemCount; i++)
		{
			scratch.Check.Tick();
			minCross = Math.Min(minCross, scratch.ItemStart[i]);
			maxCross = Math.Max(maxCross, DreadCross.End(scratch, i));
		}

		result.Width = horizontal ? total : maxCross - minCross;
		result.Height = horizontal ? maxCross - minCross : total;
		for (var v = 0; v < n; v++)
		{
			var item = scratch.NodeItem[v];
			var breadth = scratch.ItemBreadth[item] - scratch.NodeLoopRoom[v];
			result.NodeWidth[v] = horizontal ? input.NodeWidth[v] : breadth;
			result.NodeHeight[v] = horizontal ? breadth : input.NodeHeight[v];
			var c = NodeCentre(scratch, v);
			var t = levelStart[rank[v]] + levelDepth[rank[v]] / 2;
			result.NodeX[v] = PageX(c, t, total, minCross, horizontal, reversed);
			result.NodeY[v] = PageY(c, t, total, minCross, horizontal, reversed);
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			if (scratch.ChainStart[e + 1] > scratch.ChainStart[e])
			{
				Route(input, scratch, result, e, total, minCross);
			}
		}

		DreadLoops.Run(input, scratch, result, total, minCross);
		Frames(input, scratch, result, total, minCross);
		DreadLoops.Frames(input, scratch, result, total, minCross);
		Empties(input, scratch, result);
	}

	/// <summary>The centre of node <paramref name="v"/>'s box across its rank, before the room of its self loops.</summary>
	public static double NodeCentre(DreadScratch scratch, int v)
	{
		var item = scratch.NodeItem[v];
		return scratch.ItemStart[item] + (scratch.ItemBreadth[item] - scratch.NodeLoopRoom[v]) / 2;
	}

	/// <summary>
	/// Places the frame of each group that holds no node and lies in no band: the outermost of them in a row beyond the
	/// drawing, and each inside its parent's frame, after its padding and title, in a row a node gap apart. A group of the
	/// item of a band, which <see cref="Frames"/> placed, places its own groups here too.
	/// </summary>
	public static void Empties(DreadInput input, DreadScratch scratch, DreadResult result)
	{
		var groups = input.GroupCount;
		scratch.EmptyNextX = DreadScratch.Doubles(scratch.EmptyNextX, groups);
		scratch.EmptyNextY = DreadScratch.Doubles(scratch.EmptyNextY, groups);
		var x = input.NodeCount > 0 ? result.Width + input.NodeGap : 0;
		var right = result.Width;
		var bottom = result.Height;

		// A group comes after the group that holds it, so a parent's frame is placed before its groups'.
		for (var g = 0; g < groups; g++)
		{
			scratch.Check.Tick();
			if (scratch.GroupBand[g] >= 0)
			{
				continue;
			}

			var parent = input.GroupParent[g];
			if (parent < 0)
			{
				result.GroupLeft[g] = x;
				result.GroupTop[g] = 0;
				x += scratch.EmptyWidth[g] + input.NodeGap;
			}
			else if (scratch.GroupBand[parent] < 0)
			{
				result.GroupLeft[g] = scratch.EmptyNextX[parent];
				result.GroupTop[g] = scratch.EmptyNextY[parent];
				scratch.EmptyNextX[parent] += scratch.EmptyWidth[g] + input.NodeGap;
			}

			result.GroupFramed[g] = true;
			result.GroupWidth[g] = scratch.EmptyWidth[g];
			result.GroupHeight[g] = scratch.EmptyHeight[g];
			scratch.EmptyNextX[g] = result.GroupLeft[g] + input.GroupPadding[g];
			scratch.EmptyNextY[g] = result.GroupTop[g] + input.GroupTitleHeight[g] + input.GroupPadding[g];
			right = Math.Max(right, result.GroupLeft[g] + result.GroupWidth[g]);
			bottom = Math.Max(bottom, result.GroupTop[g] + result.GroupHeight[g]);
		}

		result.Width = right;
		result.Height = bottom;
	}

	private static void Route(DreadInput input, DreadScratch scratch, DreadResult result, int e, double total, double minCross)
	{
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var levelStart = scratch.LevelStart;
		var levelDepth = scratch.LevelDepth;
		var first = scratch.ChainStart[e];
		var last = scratch.ChainStart[e + 1];

		// A route has at most four points for each segment.
		scratch.RoutePoints = DreadScratch.Doubles(scratch.RoutePoints, 8 * (last - first));
		var count = 0;
		for (var k = first; k < last; k++)
		{
			var s = scratch.Chain[k];
			var from = scratch.SegmentFrom[s];
			var to = scratch.SegmentTo[s];
			var r = scratch.ItemRank[from];
			var startT = scratch.ItemKind[from] == DreadItemKind.Node
				? levelStart[r] + levelDepth[r] / 2 + DreadTracks.Depth(input, scratch.ItemNode[from]) / 2
				: levelStart[r];
			var endT = scratch.ItemKind[to] == DreadItemKind.Node
				? levelStart[r + 1] + levelDepth[r + 1] / 2 - DreadTracks.Depth(input, scratch.ItemNode[to]) / 2
				: levelStart[r + 1] + levelDepth[r + 1];
			var fromY = DreadTracks.FromY(scratch, s);
			var toY = DreadTracks.ToY(scratch, s);
			count = Add(scratch.RoutePoints, count, fromY, startT, total, minCross, horizontal, reversed);
			if (scratch.SegmentTrack[s] >= 0)
			{
				var at = scratch.TrackBase[r] + scratch.SegmentTrack[s] * input.Pitch;
				count = Add(scratch.RoutePoints, count, fromY, at, total, minCross, horizontal, reversed);
				count = Add(scratch.RoutePoints, count, toY, at, total, minCross, horizontal, reversed);
			}

			count = Add(scratch.RoutePoints, count, toY, endT, total, minCross, horizontal, reversed);
			var labelDepth = scratch.SegmentLabelDepth[s];
			if (labelDepth > 0)
			{
				var label = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
				var t = levelStart[r + 1] - LabelLift - scratch.SegmentToMarker[s] - labelDepth / 2;
				result.LabelPlaced[label] = true;
				result.LabelX[label] = PageX(toY, t, total, minCross, horizontal, reversed);
				result.LabelY[label] = PageY(toY, t, total, minCross, horizontal, reversed);
			}

			// A label at an end sits beside the trace: after a rank, before its tracks, or before a rank, beside the centre label.
			var backward = scratch.EdgeTurned[e];
			if (k == first)
			{
				var label = e * DreadInput.LabelSlots + (backward ? DreadInput.HeadLabel : DreadInput.TailLabel);
				if (input.LabelShown[label])
				{
					var across = horizontal ? input.LabelHeight[label] : input.LabelWidth[label];
					var along = horizontal ? input.LabelWidth[label] : input.LabelHeight[label];
					var c = fromY + DreadPorts.LabelGap + across / 2;
					var t = levelStart[r] + levelDepth[r] + DreadTracks.LabelLift + scratch.SegmentFromMarker[s] + along / 2;
					Place(result, label, c, t, total, minCross, horizontal, reversed);
				}
			}

			if (k == last - 1)
			{
				var label = e * DreadInput.LabelSlots + (backward ? DreadInput.TailLabel : DreadInput.HeadLabel);
				if (input.LabelShown[label])
				{
					var across = horizontal ? input.LabelHeight[label] : input.LabelWidth[label];
					var along = horizontal ? input.LabelWidth[label] : input.LabelHeight[label];
					var c = toY + scratch.SegmentLabelBreadth[s] / 2 + DreadPorts.LabelGap + across / 2;
					var t = levelStart[r + 1] - LabelLift - scratch.SegmentToMarker[s] - along / 2;
					Place(result, label, c, t, total, minCross, horizontal, reversed);
				}
			}
		}

		var points = scratch.RoutePoints;
		var turned = scratch.EdgeTurned[e];
		for (var p = 0; p < count; p++)
		{
			var at = turned ? count - 1 - p : p;
			result.AddPoint(e, points[2 * at], points[2 * at + 1]);
		}

		result.RouteOwner[e] = input.EdgeSource[e];
	}

	/// <summary>Places <paramref name="label"/> at <paramref name="c"/> across the flow and <paramref name="t"/> along it.</summary>
	public static void Place(DreadResult result, int label, double c, double t, double total, double minCross, bool horizontal, bool reversed)
	{
		result.LabelPlaced[label] = true;
		result.LabelX[label] = PageX(c, t, total, minCross, horizontal, reversed);
		result.LabelY[label] = PageY(c, t, total, minCross, horizontal, reversed);
	}

	/// <summary>
	/// Adds the point at <paramref name="c"/> across the flow and <paramref name="t"/> along it to the first
	/// <paramref name="count"/> points of <paramref name="points"/>, and gives their new count. A point on the last
	/// point is dropped, and one in line with the last two takes the last one's place.
	/// </summary>
	public static int Add(double[] points, int count, double c, double t, double total, double minCross, bool horizontal, bool reversed)
	{
		var x = PageX(c, t, total, minCross, horizontal, reversed);
		var y = PageY(c, t, total, minCross, horizontal, reversed);
		if (count > 0 && Math.Abs(points[2 * count - 2] - x) < Same && Math.Abs(points[2 * count - 1] - y) < Same)
		{
			return count;
		}

		if (count > 1)
		{
			var ax = points[2 * count - 4];
			var ay = points[2 * count - 3];
			var bx = points[2 * count - 2];
			var by = points[2 * count - 1];
			if ((Math.Abs(ax - bx) < Same && Math.Abs(bx - x) < Same) || (Math.Abs(ay - by) < Same && Math.Abs(by - y) < Same))
			{
				points[2 * count - 2] = x;
				points[2 * count - 1] = y;
				return count;
			}
		}

		points[2 * count] = x;
		points[2 * count + 1] = y;
		return count + 1;
	}

	/// <summary>
	/// Writes the frame of each band, from the innermost out, and of each group that is an item of a band. A frame spans
	/// its band's borders across the flow, and along it its own nodes and items with their room, and the frame of each
	/// band it holds with its padding, and its title on the side that is the top of the page.
	/// </summary>
	private static void Frames(DreadInput input, DreadScratch scratch, DreadResult result, double total, double minCross)
	{
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var levelStart = scratch.LevelStart;
		var levelDepth = scratch.LevelDepth;
		var bands = scratch.BandCount;
		scratch.FrameFirst = DreadScratch.Doubles(scratch.FrameFirst, bands);
		scratch.FrameLast = DreadScratch.Doubles(scratch.FrameLast, bands);
		var first = scratch.FrameFirst;
		var last = scratch.FrameLast;
		Array.Fill(first, double.PositiveInfinity, 0, bands);
		Array.Fill(last, double.NegativeInfinity, 0, bands);
		for (var v = 0; v < input.NodeCount; v++)
		{
			scratch.Check.Tick();
			var b = scratch.NodeBand[v];
			if (b >= 0)
			{
				var r = scratch.NodeRank[v];
				var centre = levelStart[r] + levelDepth[r] / 2;
				var depth = DreadTracks.Depth(input, v);
				first[b] = Math.Min(first[b], centre - depth / 2 - Math.Max(FrameRoom, DreadTracks.TitleBefore(input, scratch, b)));
				last[b] = Math.Max(last[b], centre + depth / 2 + Math.Max(FrameRoom, DreadTracks.TitleAfter(input, scratch, b)));
			}
		}

		for (var i = 0; i < scratch.ItemCount; i++)
		{
			scratch.Check.Tick();
			if (scratch.ItemKind[i] != DreadItemKind.Group)
			{
				continue;
			}

			var b = scratch.ItemBand[i];
			var g = scratch.ItemNode[i];
			var r = scratch.ItemRank[i];
			var centre = levelStart[r] + levelDepth[r] / 2;
			var depth = DreadTracks.GroupDepth(input, scratch, g);
			first[b] = Math.Min(first[b], centre - depth / 2 - Math.Max(FrameRoom, DreadTracks.TitleBefore(input, scratch, b)));
			last[b] = Math.Max(last[b], centre + depth / 2 + Math.Max(FrameRoom, DreadTracks.TitleAfter(input, scratch, b)));
			Write(result, g, scratch.ItemStart[i], centre - depth / 2, DreadCross.End(scratch, i), centre + depth / 2, total, minCross, horizontal, reversed);
		}

		// A band comes after the band that holds it, so each band's frame is whole before its parent's takes it in.
		for (var b = bands - 1; b >= 0; b--)
		{
			scratch.Check.Tick();
			var slot = scratch.BandFirst[b] * bands + b;
			var topC = scratch.ItemStart[scratch.BorderTop[slot]];
			var bottomC = DreadCross.End(scratch, scratch.BorderBottom[slot]);
			var group = scratch.BandGroup[b];
			Write(result, group, topC, first[b], bottomC, last[b], total, minCross, horizontal, reversed);

			// A title wider than its frame widens a frame of the last rank of a left-to-right graph, where nothing lies beyond it.
			var title = input.GroupTitleWidth[group] + TitleRoom;
			if (title > result.GroupWidth[group] && scratch.BandLast[b] == scratch.RankCount - 1 && horizontal && !reversed)
			{
				result.GroupWidth[group] = title;
				last[b] = Math.Max(last[b], first[b] + title);
				result.Width = Math.Max(result.Width, result.GroupLeft[group] + title);
			}

			var parent = scratch.BandParent[b];
			if (parent >= 0)
			{
				first[parent] = Math.Min(first[parent], first[b] - DreadTracks.TitleBefore(input, scratch, parent));
				last[parent] = Math.Max(last[parent], last[b] + DreadTracks.TitleAfter(input, scratch, parent));
			}
		}
	}

	/// <summary>
	/// Writes the frame of group <paramref name="g"/> from <paramref name="lowC"/> to <paramref name="highC"/> across the
	/// flow and from <paramref name="firstT"/> to <paramref name="lastT"/> along it, and widens the drawing to hold it.
	/// </summary>
	private static void Write(DreadResult result, int g, double lowC, double firstT, double highC, double lastT, double total, double minCross, bool horizontal, bool reversed)
	{
		var ax = PageX(lowC, firstT, total, minCross, horizontal, reversed);
		var ay = PageY(lowC, firstT, total, minCross, horizontal, reversed);
		var bx = PageX(highC, lastT, total, minCross, horizontal, reversed);
		var by = PageY(highC, lastT, total, minCross, horizontal, reversed);
		var left = Math.Min(ax, bx);
		var top = Math.Min(ay, by);
		var width = Math.Abs(ax - bx);
		var height = Math.Abs(ay - by);
		result.GroupFramed[g] = true;
		result.GroupLeft[g] = left;
		result.GroupTop[g] = top;
		result.GroupWidth[g] = width;
		result.GroupHeight[g] = height;
		result.Width = Math.Max(result.Width, left + width);
		result.Height = Math.Max(result.Height, top + height);
	}

	/// <summary>The x on the page of the point at <paramref name="c"/> across the flow and <paramref name="t"/> along it.</summary>
	public static double PageX(double c, double t, double total, double minCross, bool horizontal, bool reversed) =>
		horizontal ? (reversed ? total - t : t) : c - minCross;

	/// <summary>The y on the page of the point at <paramref name="c"/> across the flow and <paramref name="t"/> along it.</summary>
	public static double PageY(double c, double t, double total, double minCross, bool horizontal, bool reversed) =>
		horizontal ? c - minCross : (reversed ? total - t : t);
}
