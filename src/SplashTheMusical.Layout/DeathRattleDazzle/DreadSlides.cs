namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The last stage of the layered path: small rules applied to its finished routes, one trace at a time, with nothing
/// laid out again. Each rule slides one inner segment of a trace sideways, which shortens the trace or takes a bend out
/// of it.
/// </summary>
/// <remarks>
/// <para>
/// It is the research code's <c>Cleanup.cs</c> of ipjohnson/SplashTheMusical#824, as <c>LayeredLayout.Layout</c> applies
/// it with <c>slides: true</c>. The rules are the research code's own, and no paper is behind them. A segment between
/// two turns that go back on each other is a detour, and it slides inward to shorten it. A segment between two turns
/// that go the same way is a step, and it slides until one of the turns is gone. A slide is kept only when the trace
/// stays clear of every node, label, frame and other trace, crosses no more traces than before, and ends shorter or
/// with fewer bends. A trace of an edge that compaction joined to others stays as it is, so a shared line is not
/// pulled apart.
/// </para>
/// <para>
/// A self loop and a loop on a frame stay as <see cref="DreadLoops"/> drew them, a trace keeps clear of the labels at
/// other edges' heads and tails as of their centre labels, and a first segment keeps room for the label at its tail as
/// the last keeps room for the labels at its head. These are our own, and change nothing of a graph without them.
/// </para>
/// <para>
/// The work is bounded by counts and never by time, so a graph always gives the same drawing. A call tries at most
/// <see cref="DreadOptions.Tries"/> traces, and stops trying when it has looked at more points of other traces than
/// <see cref="DreadOptions.Work"/>, both of which scale with the graph's items. <see cref="DreadScratch.SlideTries"/>, <see cref="DreadScratch.SlideWork"/> and
/// <see cref="DreadScratch.SlideMoves"/> hold what the last call counted.
/// </para>
/// <para>
/// The research code keeps a dictionary of the segments it has found clear while one trace is tried, because most
/// segments of a candidate are segments of the trace as it is. Here that is a table of open addressing in flat arrays,
/// which finds a segment by the same equality of its two points and whether it is an end segment. A miss looks at the
/// other traces again and adds to the work, as it does in the research code, so the work limit stops at the same place.
/// A route that slides is written over its old points, because a slide never adds a point.
/// </para>
/// </remarks>
internal static class DreadSlides
{
	/// <summary>How close two coordinates are to count as one line.</summary>
	private const double Eps = 0.01;

	/// <summary>The length the first and the last segment of a trace keep, so it leaves and enters its node squarely.</summary>
	private const double Stub = 14;

	/// <summary>The room a segment keeps from a node it does not end on.</summary>
	private const double Clearance = 8;

	/// <summary>The room a segment keeps from another edge's label.</summary>
	private const double LabelClearance = 3;

	/// <summary>The room the last segment keeps beyond its label and the marker at its end.</summary>
	private const double LabelRoom = 16;

	/// <summary>The most rounds over every trace.</summary>
	private const int Rounds = 200;

	/// <summary>The most places a detour is tried at.</summary>
	private const int MostTargets = 4096;

	/// <summary>The prime a hash of the table of segments is reduced by.</summary>
	private const int HashModulus = 1_048_573;

	/// <summary>
	/// Applies the slide rules to the routes of <paramref name="result"/>, which <see cref="DreadRoutes"/> wrote, within
	/// <see cref="DreadOptions.Tries"/> and <see cref="DreadOptions.Work"/> of the graph's items.
	/// </summary>
	public static void Run(DreadInput input, DreadScratch scratch, DreadResult result, DreadOptions options)
	{
		scratch.SlideTries = 0;
		scratch.SlideWork = 0;
		scratch.SlideMoves = 0;
		var limit = options.Work(scratch.ItemCount);
		var tries = options.Tries(scratch.ItemCount);

		var routes = 0;
		var longest = 0;
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			if (result.RouteLength[e] > 0)
			{
				routes++;
				longest = Math.Max(longest, result.RouteLength[e]);
			}
		}

		scratch.SlideRoute = DreadScratch.Ints(scratch.SlideRoute, routes);
		scratch.SlideBox = DreadScratch.Doubles(scratch.SlideBox, 4 * routes);
		scratch.SlideStale = DreadScratch.Bools(scratch.SlideStale, routes);
		scratch.SlideTargets = DreadScratch.Doubles(scratch.SlideTargets, MostTargets);
		scratch.SlideMoved = DreadScratch.Doubles(scratch.SlideMoved, 2 * longest);
		scratch.SlideSimple = DreadScratch.Doubles(scratch.SlideSimple, 2 * longest);
		scratch.SlideRouteCount = routes;
		var r0 = 0;
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			if (result.RouteLength[e] > 0)
			{
				scratch.SlideRoute[r0++] = e;
			}
		}

		for (var r = 0; r < routes; r++)
		{
			scratch.Check.Tick();
			Box(scratch, result, r);
			scratch.SlideStale[r] = true;
		}

		Forget(scratch);
		for (var round = 0; round < Rounds; round++)
		{
			var changed = false;
			for (var r = 0; r < routes; r++)
			{
				scratch.Check.Tick();
				// A trace that failed, with nothing near it changed since, would fail the same way again.
				if (!scratch.SlideStale[r])
				{
					continue;
				}

				while (scratch.SlideTries < tries && scratch.SlideWork < limit && TryRoute(input, scratch, result, r))
				{
					changed = true;
					scratch.SlideMoves++;
				}

				scratch.SlideStale[r] = false;
			}

			if (!changed)
			{
				break;
			}
		}
	}

	/// <summary>Tries the slides of route <paramref name="r"/> in turn, keeps the first that passes, and gives whether one did.</summary>
	private static bool TryRoute(DreadInput input, DreadScratch scratch, DreadResult result, int r)
	{
		scratch.SlideTries++;
		var edge = scratch.SlideRoute[r];
		if (input.EdgeSource[edge] == input.EdgeTarget[edge] || scratch.EdgeJoined[edge])
		{
			return false;
		}

		var pitch = input.Pitch;
		var points = result.Points;
		var start = 2 * result.RouteStart[edge];
		var count = result.RouteLength[edge];
		var before = -1;
		var length = Length(points, start, count);
		var label = edge * DreadInput.LabelSlots + DreadInput.CentreLabel;
		var head = edge * DreadInput.LabelSlots + DreadInput.HeadLabel;
		var tail = edge * DreadInput.LabelSlots + DreadInput.TailLabel;
		var targets = scratch.SlideTargets;
		var moved = scratch.SlideMoved;
		var simple = scratch.SlideSimple;

		// Whether a segment is clear does not change while this trace is tried, so each answer is kept.
		Forget(scratch);
		for (var i = 1; i + 2 < count; i++)
		{
			var px = points[start + 2 * i];
			var py = points[start + 2 * i + 1];
			var horizontal = Math.Abs(py - points[start + 2 * i + 3]) < Eps;
			var at = horizontal ? py : px;
			var previous = horizontal ? points[start + 2 * i - 1] : points[start + 2 * i - 2];
			var next = horizontal ? points[start + 2 * i + 5] : points[start + 2 * i + 4];
			var targetCount = 0;
			if ((previous - at) * (next - at) > 0)
			{
				// A detour: slide toward the nearer end, and when that is blocked, as far toward it as is free.
				var nearer = Math.Abs(previous - at) <= Math.Abs(next - at) ? previous : next;
				for (var t = nearer; Math.Abs(t - at) > pitch / 2 && targetCount < MostTargets; t += Math.Sign(at - nearer) * pitch)
				{
					targets[targetCount++] = t;
				}
			}
			else
			{
				// A step: slide to either end, which removes that turn.
				targets[targetCount++] = previous;
				targets[targetCount++] = next;
			}

			for (var k = 0; k < targetCount; k++)
			{
				var target = targets[k];

				// The first and last segments keep a stub, and room for the labels beside them.
				var room = Stub;
				if (i + 2 == count - 1 && result.LabelPlaced[label])
				{
					var lastHorizontal = Math.Abs(points[start + 2 * count - 3] - points[start + 2 * count - 1]) < Eps;
					room = Math.Max(Stub, (lastHorizontal ? input.LabelWidth[label] : input.LabelHeight[label]) + LabelRoom + input.EdgeTargetMarker[edge]);
				}

				if (i + 2 == count - 1 && result.LabelPlaced[head])
				{
					var lastHorizontal = Math.Abs(points[start + 2 * count - 3] - points[start + 2 * count - 1]) < Eps;
					room = Math.Max(room, (lastHorizontal ? input.LabelWidth[head] : input.LabelHeight[head]) + LabelRoom + input.EdgeTargetMarker[edge]);
				}

				var firstRoom = Stub;
				if (i == 1 && result.LabelPlaced[tail])
				{
					var firstHorizontal = Math.Abs(points[start + 1] - points[start + 3]) < Eps;
					firstRoom = Math.Max(Stub, (firstHorizontal ? input.LabelWidth[tail] : input.LabelHeight[tail]) + LabelRoom + DreadTracks.LabelLift + input.EdgeSourceMarker[edge]);
				}

				if ((i == 1 && Math.Abs(target - previous) < firstRoom) || (i + 2 == count - 1 && Math.Abs(target - next) < room))
				{
					continue;
				}

				Array.Copy(points, start, moved, 0, 2 * count);
				if (horizontal)
				{
					moved[2 * i + 1] = target;
					moved[2 * i + 3] = target;
				}
				else
				{
					moved[2 * i] = target;
					moved[2 * i + 2] = target;
				}

				var kept = Simplify(moved, count, simple);
				if (kept < 2 || (kept >= count && Length(simple, 0, kept) > length - 0.5))
				{
					continue;
				}

				var clear = true;
				for (var s = 0; clear && s + 1 < kept; s++)
				{
					var ax = simple[2 * s];
					var ay = simple[2 * s + 1];
					var bx = simple[2 * s + 2];
					var by = simple[2 * s + 3];
					var end = s == 0 || s + 2 == kept;
					var found = Recall(scratch, ax, ay, bx, by, end);
					if (found >= 0)
					{
						clear = found == 1;
					}
					else
					{
						clear = Clear(input, scratch, result, r, ax, ay, bx, by, end);
						Remember(scratch, ax, ay, bx, by, end, clear);
					}
				}

				if (!clear)
				{
					continue;
				}

				if (before < 0)
				{
					before = Crossings(scratch, result, r, points, start, count);
				}

				if (Crossings(scratch, result, r, simple, 0, kept) > before)
				{
					continue;
				}

				var box = scratch.SlideBox;
				var wasMinX = box[4 * r];
				var wasMinY = box[4 * r + 1];
				var wasMaxX = box[4 * r + 2];
				var wasMaxY = box[4 * r + 3];
				result.ReplaceRoute(edge, simple, kept);
				Box(scratch, result, r);
				var nowMinX = box[4 * r];
				var nowMinY = box[4 * r + 1];
				var nowMaxX = box[4 * r + 2];
				var nowMaxY = box[4 * r + 3];

				// Only a trace near where this one was or is can now be tried with another outcome.
				for (var o = 0; o < scratch.SlideRouteCount; o++)
				{
					scratch.Check.Tick();
					var minX = box[4 * o];
					var minY = box[4 * o + 1];
					var maxX = box[4 * o + 2];
					var maxY = box[4 * o + 3];
					var nearWas = maxX + pitch >= wasMinX && minX - pitch <= wasMaxX && maxY + pitch >= wasMinY && minY - pitch <= wasMaxY;
					var nearNow = maxX + pitch >= nowMinX && minX - pitch <= nowMaxX && maxY + pitch >= nowMinY && minY - pitch <= nowMaxY;
					scratch.SlideStale[o] = scratch.SlideStale[o] || nearWas || nearNow;
				}

				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the segment of route <paramref name="r"/> from a to b may lie there. An end segment may touch its own nodes.</summary>
	private static bool Clear(DreadInput input, DreadScratch scratch, DreadResult result, int r, double ax, double ay, double bx, double by, bool end)
	{
		var edge = scratch.SlideRoute[r];
		var from = input.EdgeSource[edge];
		var to = input.EdgeTarget[edge];
		for (var v = 0; v < input.NodeCount; v++)
		{
			scratch.Check.Tick();
			if (end && (v == from || v == to))
			{
				continue;
			}

			if (HitsBox(ax, ay, bx, by, result.NodeX[v], result.NodeY[v], result.NodeWidth[v], result.NodeHeight[v], Clearance))
			{
				return false;
			}
		}

		for (var o = 0; o < scratch.SlideRouteCount; o++)
		{
			scratch.Check.Tick();
			var other = scratch.SlideRoute[o];
			if (other == edge)
			{
				continue;
			}

			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = other * DreadInput.LabelSlots + slot;
				if (result.LabelPlaced[label]
					&& HitsBox(ax, ay, bx, by, result.LabelX[label], result.LabelY[label], input.LabelWidth[label], input.LabelHeight[label], LabelClearance))
				{
					return false;
				}
			}
		}

		// A trace is kept out of a frame it neither starts nor ends in.
		for (var g = 0; g < input.GroupCount; g++)
		{
			scratch.Check.Tick();
			if (result.GroupFramed[g] && !InFrame(result, from, g) && !InFrame(result, to, g)
				&& HitsBox(ax, ay, bx, by, result.GroupLeft[g] + result.GroupWidth[g] / 2, result.GroupTop[g] + result.GroupHeight[g] / 2, result.GroupWidth[g], result.GroupHeight[g], 0))
			{
				return false;
			}
		}

		var pitch = input.Pitch;
		var horizontal = Math.Abs(ay - by) < Eps;
		var points = result.Points;
		for (var o = 0; o < scratch.SlideRouteCount; o++)
		{
			scratch.Check.Tick();
			if (o == r || !Near(scratch, o, ax, ay, bx, by, pitch))
			{
				continue;
			}

			var otherEdge = scratch.SlideRoute[o];
			var start = 2 * result.RouteStart[otherEdge];
			var count = result.RouteLength[otherEdge];
			scratch.SlideWork += count;
			for (var i = 0; i + 1 < count; i++)
			{
				var cx = points[start + 2 * i];
				var cy = points[start + 2 * i + 1];
				var dx = points[start + 2 * i + 2];
				var dy = points[start + 2 * i + 3];
				if ((Math.Abs(cy - dy) < Eps) != horizontal)
				{
					continue;
				}

				var apart = horizontal ? Math.Abs(cy - ay) : Math.Abs(cx - ax);
				var overlap = horizontal
					? Math.Min(Math.Max(ax, bx), Math.Max(cx, dx)) - Math.Max(Math.Min(ax, bx), Math.Min(cx, dx))
					: Math.Min(Math.Max(ay, by), Math.Max(cy, dy)) - Math.Max(Math.Min(ay, by), Math.Min(cy, dy));
				if (apart < pitch - Eps && overlap > -pitch / 2)
				{
					return false;
				}
			}
		}

		return true;
	}

	/// <summary>How many segments of other traces the <paramref name="count"/> points from <paramref name="start"/> cross.</summary>
	private static int Crossings(DreadScratch scratch, DreadResult result, int r, double[] of, int start, int count)
	{
		var crossings = 0;
		var points = result.Points;
		for (var i = 0; i + 1 < count; i++)
		{
			var ax = of[start + 2 * i];
			var ay = of[start + 2 * i + 1];
			var bx = of[start + 2 * i + 2];
			var by = of[start + 2 * i + 3];
			var horizontal = Math.Abs(ay - by) < Eps;
			for (var o = 0; o < scratch.SlideRouteCount; o++)
			{
				scratch.Check.Tick();
				if (o == r || !Near(scratch, o, ax, ay, bx, by, 0))
				{
					continue;
				}

				var otherEdge = scratch.SlideRoute[o];
				var otherStart = 2 * result.RouteStart[otherEdge];
				var otherCount = result.RouteLength[otherEdge];
				scratch.SlideWork += otherCount;
				for (var j = 0; j + 1 < otherCount; j++)
				{
					var cx = points[otherStart + 2 * j];
					var cy = points[otherStart + 2 * j + 1];
					var ex = points[otherStart + 2 * j + 2];
					var ey = points[otherStart + 2 * j + 3];
					if ((Math.Abs(cy - ey) < Eps) == horizontal)
					{
						continue;
					}

					var h1x = horizontal ? ax : cx;
					var h1y = horizontal ? ay : cy;
					var h2x = horizontal ? bx : ex;
					var v1x = horizontal ? cx : ax;
					var v1y = horizontal ? cy : ay;
					var v2y = horizontal ? ey : by;
					if (v1x > Math.Min(h1x, h2x) + Eps && v1x < Math.Max(h1x, h2x) - Eps && h1y > Math.Min(v1y, v2y) + Eps && h1y < Math.Max(v1y, v2y) - Eps)
					{
						crossings++;
					}
				}
			}
		}

		return crossings;
	}

	private static double Length(double[] points, int start, int count)
	{
		var sum = 0.0;
		for (var i = 0; i + 1 < count; i++)
		{
			sum += Math.Abs(points[start + 2 * i] - points[start + 2 * i + 2]) + Math.Abs(points[start + 2 * i + 1] - points[start + 2 * i + 3]);
		}

		return sum;
	}

	/// <summary>
	/// Writes the <paramref name="count"/> points of <paramref name="points"/> to <paramref name="into"/> without a point
	/// on the one before it, and with a point in line with the two before it in that one's place, and gives their count.
	/// Every point it keeps but the ends turns. The research code checks a point only once, so a slide that runs a trace
	/// back over itself can leave a point that does not turn, which a later slide moves sideways into a slanted segment.
	/// </summary>
	/// <summary>
	/// Whether the centre of node <paramref name="v"/> lies inside the frame of group <paramref name="g"/>. Nodes and
	/// frames stay where they are while the slide rules run, so the research code's table of these answers is not kept.
	/// </summary>
	private static bool InFrame(DreadResult result, int v, int g)
	{
		var x = result.NodeX[v];
		var y = result.NodeY[v];
		return x > result.GroupLeft[g] && x < result.GroupLeft[g] + result.GroupWidth[g]
			&& y > result.GroupTop[g] && y < result.GroupTop[g] + result.GroupHeight[g];
	}

	private static int Simplify(double[] points, int count, double[] into)
	{
		var kept = 0;
		for (var i = 0; i < count; i++)
		{
			var x = points[2 * i];
			var y = points[2 * i + 1];

			// A point in line with the last two takes the last one's place, which may leave the last on the one before
			// or in line with the two before, so the check runs again until the last point turns.
			var same = false;
			while (kept > 0)
			{
				if (Math.Abs(into[2 * kept - 2] - x) < Eps && Math.Abs(into[2 * kept - 1] - y) < Eps)
				{
					same = true;
					break;
				}

				if (kept < 2)
				{
					break;
				}

				var ax = into[2 * kept - 4];
				var ay = into[2 * kept - 3];
				var bx = into[2 * kept - 2];
				var by = into[2 * kept - 1];
				if (!(Math.Abs(ax - bx) < Eps && Math.Abs(bx - x) < Eps) && !(Math.Abs(ay - by) < Eps && Math.Abs(by - y) < Eps))
				{
					break;
				}

				kept--;
			}

			if (same)
			{
				continue;
			}

			into[2 * kept] = x;
			into[2 * kept + 1] = y;
			kept++;
		}

		return kept;
	}

	/// <summary>Sets the box around route <paramref name="r"/>, which a check against another trace starts with.</summary>
	private static void Box(DreadScratch scratch, DreadResult result, int r)
	{
		var edge = scratch.SlideRoute[r];
		var start = 2 * result.RouteStart[edge];
		var count = result.RouteLength[edge];
		var minX = double.PositiveInfinity;
		var minY = double.PositiveInfinity;
		var maxX = double.NegativeInfinity;
		var maxY = double.NegativeInfinity;
		for (var i = 0; i < count; i++)
		{
			var x = result.Points[start + 2 * i];
			var y = result.Points[start + 2 * i + 1];
			minX = Math.Min(minX, x);
			minY = Math.Min(minY, y);
			maxX = Math.Max(maxX, x);
			maxY = Math.Max(maxY, y);
		}

		scratch.SlideBox[4 * r] = minX;
		scratch.SlideBox[4 * r + 1] = minY;
		scratch.SlideBox[4 * r + 2] = maxX;
		scratch.SlideBox[4 * r + 3] = maxY;
	}

	/// <summary>Whether the box of route <paramref name="r"/>, grown by <paramref name="grow"/>, meets the segment from a to b.</summary>
	private static bool Near(DreadScratch scratch, int r, double ax, double ay, double bx, double by, double grow)
	{
		var box = scratch.SlideBox;
		return Math.Max(ax, bx) + grow >= box[4 * r] && Math.Min(ax, bx) - grow <= box[4 * r + 2]
			&& Math.Max(ay, by) + grow >= box[4 * r + 1] && Math.Min(ay, by) - grow <= box[4 * r + 3];
	}

	/// <summary>Whether the segment from a to b passes inside the box of centre x, y, grown by <paramref name="grow"/>.</summary>
	internal static bool HitsBox(double ax, double ay, double bx, double by, double x, double y, double width, double height, double grow) =>
		Math.Max(ax, bx) > x - width / 2 - grow + Eps && Math.Min(ax, bx) < x + width / 2 + grow - Eps
		&& Math.Max(ay, by) > y - height / 2 - grow + Eps && Math.Min(ay, by) < y + height / 2 + grow - Eps;

	/// <summary>Empties the table of segments found clear or not.</summary>
	private static void Forget(DreadScratch scratch)
	{
		scratch.KnownCount = 0;
		if (scratch.KnownSlot.Length == 0 || scratch.KnownStamp == int.MaxValue)
		{
			var size = Math.Max(64, scratch.KnownSlot.Length);
			scratch.KnownSlot = new int[size];
			scratch.KnownKey = new double[4 * size];
			scratch.KnownEnd = new bool[size];
			scratch.KnownClear = new bool[size];
			scratch.KnownStamp = 1;
			return;
		}

		scratch.KnownStamp++;
	}

	/// <summary>Gives 1 when the table holds the segment as clear, 0 when it holds it as not clear, and -1 when it does not hold it.</summary>
	private static int Recall(DreadScratch scratch, double ax, double ay, double bx, double by, bool end)
	{
		var mask = scratch.KnownSlot.Length - 1;
		var slot = Hash(ax, ay, bx, by, end) & mask;
		while (scratch.KnownSlot[slot] == scratch.KnownStamp)
		{
			var key = scratch.KnownKey;
			if (key[4 * slot] == ax && key[4 * slot + 1] == ay && key[4 * slot + 2] == bx && key[4 * slot + 3] == by && scratch.KnownEnd[slot] == end)
			{
				return scratch.KnownClear[slot] ? 1 : 0;
			}

			slot = (slot + 1) & mask;
		}

		return -1;
	}

	/// <summary>Adds a segment the table does not hold, with whether it is clear.</summary>
	private static void Remember(DreadScratch scratch, double ax, double ay, double bx, double by, bool end, bool clear)
	{
		if (2 * (scratch.KnownCount + 1) > scratch.KnownSlot.Length)
		{
			Grow(scratch, 2 * scratch.KnownSlot.Length);
		}

		Put(scratch, ax, ay, bx, by, end, clear);
		scratch.KnownCount++;
	}

	private static void Put(DreadScratch scratch, double ax, double ay, double bx, double by, bool end, bool clear)
	{
		var mask = scratch.KnownSlot.Length - 1;
		var slot = Hash(ax, ay, bx, by, end) & mask;
		while (scratch.KnownSlot[slot] == scratch.KnownStamp)
		{
			slot = (slot + 1) & mask;
		}

		scratch.KnownSlot[slot] = scratch.KnownStamp;
		scratch.KnownKey[4 * slot] = ax;
		scratch.KnownKey[4 * slot + 1] = ay;
		scratch.KnownKey[4 * slot + 2] = bx;
		scratch.KnownKey[4 * slot + 3] = by;
		scratch.KnownEnd[slot] = end;
		scratch.KnownClear[slot] = clear;
	}

	/// <summary>Makes the table <paramref name="size"/> slots, a power of two, and puts what it held back in.</summary>
	private static void Grow(DreadScratch scratch, int size)
	{
		var oldSlot = scratch.KnownSlot;
		var oldKey = scratch.KnownKey;
		var oldEnd = scratch.KnownEnd;
		var oldClear = scratch.KnownClear;
		var oldStamp = scratch.KnownStamp;
		scratch.KnownSlot = new int[size];
		scratch.KnownKey = new double[4 * size];
		scratch.KnownEnd = new bool[size];
		scratch.KnownClear = new bool[size];
		scratch.KnownStamp = 1;
		for (var i = 0; i < oldSlot.Length; i++)
		{
			if (oldSlot[i] == oldStamp)
			{
				Put(scratch, oldKey[4 * i], oldKey[4 * i + 1], oldKey[4 * i + 2], oldKey[4 * i + 3], oldEnd[i], oldClear[i]);
			}
		}
	}

	/// <summary>
	/// A hash of a segment, the same for two segments the table counts as one. It reads the coordinates to a sixteenth,
	/// so it needs no bits of a double, and a coordinate that is not finite hashes as 0.
	/// </summary>
	private static int Hash(double ax, double ay, double bx, double by, bool end)
	{
		var h = end ? 1 : 0;
		h = Mix(h, ax);
		h = Mix(h, ay);
		h = Mix(h, bx);
		return Mix(h, by);
	}

	/// <summary>Mixes a coordinate into a hash from 0 to <see cref="HashModulus"/>, with no step that overflows an int.</summary>
	private static int Mix(int h, double value)
	{
		var scaled = value * 16;
		var part = double.IsFinite(scaled) && Math.Abs(scaled) < 1e9 ? (int)Math.Floor(scaled) % HashModulus : 0;
		return ((h * 31 + part) % HashModulus + HashModulus) % HashModulus;
	}
}
