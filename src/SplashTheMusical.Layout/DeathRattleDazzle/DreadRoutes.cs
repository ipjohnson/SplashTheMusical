namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The end of the layered path's drawing: the coordinates of the items turned to the page for the graph's direction,
/// and written to a <see cref="DreadResult"/> as each node's centre and size, each edge's route through its ports and
/// tracks, each edge's label and the frame of each outermost group.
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
/// A frame spans its band's border items across the flow and its nodes with 16 to spare along it. The research code
/// estimates a group's title as 13 times 0.56 per character, and here the title is
/// <see cref="DreadInput.GroupTitleWidth"/>, with the research code's 24 of room. A title wider than its frame widens a
/// frame in the last rank of a left-to-right graph, where nothing lies beyond it. The research code shortens any other
/// title to fit, which a drawing of positions leaves to the renderer. Only the outermost groups are framed.
/// </para>
/// </remarks>
internal static class DreadRoutes
{
	/// <summary>How close two points are to count as one, or two coordinates to count as one line.</summary>
	private const double Same = 1e-6;

	/// <summary>The room between a frame and the deepest end of its nodes along the flow.</summary>
	private const double FrameRoom = 16;

	/// <summary>The room a title keeps beyond its width.</summary>
	private const double TitleRoom = 24;

	/// <summary>The room between a label and the rank its edge ends in.</summary>
	private const double LabelLift = 10;

	public static void Run(DreadInput input, DreadScratch scratch, DreadResult result)
	{
		var n = input.NodeCount;
		var ranks = scratch.RankCount;
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var levelStart = scratch.LevelStart;
		var levelDepth = scratch.LevelDepth;
		var rank = scratch.NodeRank;
		var total = levelStart[ranks - 1] + levelDepth[ranks - 1];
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
			var breadth = scratch.ItemBreadth[item];
			result.NodeWidth[v] = horizontal ? input.NodeWidth[v] : breadth;
			result.NodeHeight[v] = horizontal ? breadth : input.NodeHeight[v];
			var c = DreadCross.Centre(scratch, item);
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

		for (var b = 0; b < scratch.BandCount; b++)
		{
			Frame(input, scratch, result, b, total, minCross);
		}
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
				var t = levelStart[r + 1] - LabelLift - labelDepth / 2;
				result.LabelPlaced[label] = true;
				result.LabelX[label] = PageX(toY, t, total, minCross, horizontal, reversed);
				result.LabelY[label] = PageY(toY, t, total, minCross, horizontal, reversed);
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

	/// <summary>
	/// Adds the point at <paramref name="c"/> across the flow and <paramref name="t"/> along it to the first
	/// <paramref name="count"/> points of <paramref name="points"/>, and gives their new count. A point on the last
	/// point is dropped, and one in line with the last two takes the last one's place.
	/// </summary>
	private static int Add(double[] points, int count, double c, double t, double total, double minCross, bool horizontal, bool reversed)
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

	private static void Frame(DreadInput input, DreadScratch scratch, DreadResult result, int b, double total, double minCross)
	{
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var reversed = input.Direction == DreadDirection.BottomToTop || input.Direction == DreadDirection.RightToLeft;
		var levelStart = scratch.LevelStart;
		var levelDepth = scratch.LevelDepth;
		var first = double.PositiveInfinity;
		var last = double.NegativeInfinity;
		for (var v = 0; v < input.NodeCount; v++)
		{
			scratch.Check.Tick();
			if (scratch.NodeBand[v] == b)
			{
				var r = scratch.NodeRank[v];
				var centre = levelStart[r] + levelDepth[r] / 2;
				var depth = DreadTracks.Depth(input, v);
				first = Math.Min(first, centre - depth / 2 - FrameRoom);
				last = Math.Max(last, centre + depth / 2 + FrameRoom);
			}
		}

		var slot = scratch.BandFirst[b] * scratch.BandCount + b;
		var topC = scratch.ItemStart[scratch.BorderTop[slot]];
		var bottomC = DreadCross.End(scratch, scratch.BorderBottom[slot]);
		var ax = PageX(topC, first, total, minCross, horizontal, reversed);
		var ay = PageY(topC, first, total, minCross, horizontal, reversed);
		var bx = PageX(bottomC, last, total, minCross, horizontal, reversed);
		var by = PageY(bottomC, last, total, minCross, horizontal, reversed);
		var group = scratch.BandGroup[b];
		var width = Math.Abs(ax - bx);
		var title = input.GroupTitleWidth[group] + TitleRoom;
		if (title > width && scratch.BandLast[b] == scratch.RankCount - 1 && horizontal && !reversed)
		{
			width = title;
		}

		var left = Math.Min(ax, bx);
		var top = Math.Min(ay, by);
		var height = Math.Abs(ay - by);
		result.GroupFramed[group] = true;
		result.GroupLeft[group] = left;
		result.GroupTop[group] = top;
		result.GroupWidth[group] = width;
		result.GroupHeight[group] = height;
		result.Width = Math.Max(result.Width, left + width);
		result.Height = Math.Max(result.Height, top + height);
	}

	/// <summary>The x on the page of the point at <paramref name="c"/> across the flow and <paramref name="t"/> along it.</summary>
	private static double PageX(double c, double t, double total, double minCross, bool horizontal, bool reversed) =>
		horizontal ? (reversed ? total - t : t) : c - minCross;

	/// <summary>The y on the page of the point at <paramref name="c"/> across the flow and <paramref name="t"/> along it.</summary>
	private static double PageY(double c, double t, double total, double minCross, bool horizontal, bool reversed) =>
		horizontal ? c - minCross : (reversed ? total - t : t);
}
