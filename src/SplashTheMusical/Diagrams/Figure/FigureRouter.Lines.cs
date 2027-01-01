namespace SplashTheMusical.Diagrams.Figure;

internal sealed partial class FigureRouter
{
	/// <summary>The gap between a stub's sentence and its line.</summary>
	private const double SentenceGap = 4;

	/// <summary>Half the gap in a line that another one runs over.</summary>
	private const double GapHalf = 4;

	/// <summary>The lines that two blocks of a column have straight between them. More of them run outside.</summary>
	private const int MostBetween = 2;

	/// <summary>The path's start in the places that are drawn.</summary>
	private double _start;

	/// <summary>Where the longest of the path and its sides ends in the places that are drawn.</summary>
	private double _end;

	/// <summary>A point by its places along and across the path.</summary>
	private FigurePoint At(double along, double across) => _turned ? new FigurePoint(along, across) : new FigurePoint(across, along);

	private (double Start, double End) Across(FigureBox box) => _turned ? (box.Y, box.Bottom) : (box.X, box.Right);

	private (double Start, double End) Length(FigureBox box) => _turned ? (box.X, box.Right) : (box.Y, box.Bottom);

	private static FigureBox BoxOf(FigurePlaces places, FigureChannel channel) => channel switch
	{
		FigureChannel.LeftOutside => places.LeftOutside,
		FigureChannel.Left => places.LeftChannel,
		FigureChannel.Right => places.RightChannel,
		_ => places.RightOutside,
	};

	/// <summary>
	/// The nets of two blocks that stand next to each other in a column, which are straight lines between them. A net whose
	/// text has no room there is not among them.
	/// </summary>
	private Dictionary<FigureNet, Neighbours> FindNeighbours(List<FigureNet> nets)
	{
		var found = new List<(FigureNet Net, FigureTerm First, FigureTerm Second)>();
		foreach (var net in nets)
		{
			_checkpoint.Check();
			if (net.Terms.Count != 2 || net.Texts.Count > 1 || ReferenceEquals(net.Terms[0].Block, net.Terms[1].Block))
			{
				continue;
			}

			var (first, second) = (net.Terms[0], net.Terms[1]);
			if (Length(BoxOf(_first, first)).Start > Length(BoxOf(_first, second)).Start)
			{
				(first, second) = (second, first);
			}

			if (IsFreeBetween(first, second))
			{
				found.Add((net, first, second));
			}
		}

		var between = new Dictionary<FigureNet, Neighbours>();
		for (var i = 0; i < found.Count; i++)
		{
			var (net, first, second) = found[i];
			var (before, all) = (0, 0);
			for (var j = 0; j < found.Count; j++)
			{
				var same = ReferenceEquals(found[j].First.Block, first.Block) && ReferenceEquals(found[j].Second.Block, second.Block);
				all += same ? 1 : 0;
				before += same && j < i ? 1 : 0;
			}

			if (before >= MostBetween)
			{
				continue;
			}

			double[] parts = all == 1 ? [0.5, 0.125] : [0.125 + (0.5 * before)];
			foreach (var part in parts)
			{
				var neighbours = new Neighbours(first, second, part);
				if (HasRoom(net, neighbours, all == 1 ? 1 - part : 0.5 - (before * 0.125)))
				{
					between[net] = neighbours;
					break;
				}
			}
		}

		return between;
	}

	/// <summary>Whether nothing stands between two blocks of a column that are far enough apart for a line.</summary>
	private bool IsFreeBetween(FigureTerm first, FigureTerm second)
	{
		var (from, to) = (BoxOf(_first, first), BoxOf(_first, second));
		var (start, end) = (Length(from).End, Length(to).Start);
		var (low, high) = (Math.Max(Across(from).Start, Across(to).Start), Math.Min(Across(from).End, Across(to).End));
		if (end - start < Stem || high <= low)
		{
			return false;
		}

		bool IsBetween(FigureBox box) => Length(box).Start < end && Length(box).End > start && Across(box).Start < high && Across(box).End > low;
		foreach (var block in first.Part == FigurePart.Left ? _first.Left : _first.Right)
		{
			if (IsBetween(block.Box))
			{
				return false;
			}
		}

		foreach (var stub in _first.Stubs)
		{
			foreach (var sentence in stub.Sentences)
			{
				if (IsBetween(sentence.Label.Box))
				{
					return false;
				}
			}
		}

		return true;
	}

	/// <summary>Whether the text of a net has room beside a straight line between two blocks.</summary>
	/// <param name="share">The part of the blocks' width from the line on that the text may take.</param>
	private bool HasRoom(FigureNet net, Neighbours between, double share)
	{
		if (net.Texts.Count == 0)
		{
			return true;
		}

		var (from, to) = (BoxOf(_first, between.First), BoxOf(_first, between.Second));
		var gap = Length(to).Start - Length(from).End;
		var size = Math.Min(Across(from).End, Across(to).End) - Math.Max(Across(from).Start, Across(to).Start);
		foreach (var lines in Wraps(net.Texts[0].Text))
		{
			var (width, height) = (ChipWidth(lines, _placer.SignRoom(net.Edge)), lines.Height + (2 * ChipPaddingY));
			if (_turned
				? width + (2 * Clearance) <= gap && height + ArrowHalf + Clearance <= size * between.Part
				: height + (2 * Clearance) <= gap && width + ArrowHalf + (2 * Clearance) <= size * share)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Draws the line of every net into the places.</summary>
	private void Draw(FigurePlaces places)
	{
		if (_wires.Count == 0)
		{
			return;
		}

		_start = PathStart(places);
		_end = places.End;
		foreach (var channel in _channels)
		{
			var start = Across(BoxOf(places, channel.Kind)).Start;
			foreach (var lane in channel.Lanes)
			{
				lane.Line = start + lane.Across;
			}
		}

		foreach (var wire in _wires)
		{
			wire.RowLine = places.RowEnd + _rowRoom + (wire.RowLane * Pitch);
			(wire.RowRoom, wire.StartRoom, wire.EndRoom) = (_rowRoom, _startRoom, _endRoom);
			wire.EndLine = places.End + _endRoom + Stem + (wire.EndLane * Pitch);
		}

		PlaceRowPorts(places);
		foreach (var wire in _wires)
		{
			_checkpoint.Check();
			wire.Route = new FigureRoute(wire.Net.Edge, wire.Net.StubTarget is not null);
			places.Routes.Add(wire.Route);
			if (wire.Between is { } between)
			{
				var (from, to) = Ends(places, between);
				Add(wire.Route, [from, to], between.First, between.Second);
			}
			else
			{
				Draw(places, wire);
			}
		}

		AddGaps(places);
	}

	private void Draw(FigurePlaces places, Wire wire)
	{
		var (net, route) = (wire.Net, wire.Route);

		// The lines run into the one end that all others share, or out of it.
		var hubIsSource = net.Count(sources: false) > 1 && net.Count(sources: true) == 1;
		var under = new List<Arm>();
		for (var i = 0; i < wire.Row.Count; i++)
		{
			var at = wire.RowPorts[i];
			under.Add(new Arm(at, new FigurePoint(at, wire.RowLine), [new FigurePoint(at, BoxOf(places, wire.Row[i]).Bottom)], wire.Row[i]));
		}

		if (wire.Home is not { } home)
		{
			Finish(route, under, hubIsSource);
			return;
		}

		if (!home.HasPlace && wire.Far is null)
		{
			var port = home.Ports[0];
			Add(route, [PointOf(places, home.Channel, port.Term!, port.At), PointOf(places, home.Channel, port.OtherTerm!, port.At)], port.Term!, port.OtherTerm);
			return;
		}

		var arms = Arms(places, home);
		var end = new List<Arm>();
		if (under.Count > 0)
		{
			var at = _turned ? wire.EndLine : home.Line;
			var points = Join(route, under, new Arm(at, new FigurePoint(at, wire.RowLine), [], null), hubIsSource, out var first);
			if (_turned)
			{
				end.Add(new Arm(wire.RowLine, points[^1], points, first));
			}
			else
			{
				arms.Add(new Arm(double.NegativeInfinity, points[^1], points, first));
			}
		}

		if (wire.Far is { } far)
		{
			var at = wire.Band is { } band ? _start + band : wire.EndLine;
			var points = Join(route, Arms(places, far), new Arm(wire.Band is null ? double.PositiveInfinity : at, At(at, far.Line), [], null), hubIsSource, out var first);
			if (wire.Band is null)
			{
				end.Add(new Arm(far.Line, points[^1], points, first));
			}
			else
			{
				arms.Add(new Arm(at, At(at, home.Line), points, first));
			}
		}

		if (end.Count > 0)
		{
			var points = Join(route, end, new Arm(home.Line, At(wire.EndLine, home.Line), [], null), hubIsSource, out var first);
			arms.Add(new Arm(double.PositiveInfinity, points[^1], points, first));
		}

		Finish(route, arms, hubIsSource);
	}

	/// <summary>Joins the arms of a net at the one that is its hub, and so ends the net's line.</summary>
	private static void Finish(FigureRoute route, List<Arm> arms, bool hubIsSource)
	{
		var hub = arms[0];
		foreach (var arm in arms)
		{
			if (arm.Term!.IsSource == hubIsSource && (hub.Term!.IsSource != hubIsSource || arm.IsAligned))
			{
				hub = arm;
			}
		}

		_ = arms.Remove(hub);
		_ = Join(route, arms, hub, !hubIsSource, out _);
	}

	/// <summary>The arms of a lane: one for each block that a port of it stands at.</summary>
	private List<Arm> Arms(FigurePlaces places, Lane lane)
	{
		var arms = new List<Arm>();
		foreach (var port in lane.Ports)
		{
			foreach (var term in new[] { port.Term, port.OtherTerm })
			{
				if (term is not null)
				{
					arms.Add(new Arm(_start + port.At, At(_start + port.At, lane.Line), [PointOf(places, lane.Channel, term, port.At)], term) { IsAligned = port.OtherTerm is not null });
				}
			}
		}

		return arms;
	}

	/// <summary>
	/// Adds the lines of arms that one straight line joins: the line from the first of them to the hub, and a line from each
	/// other one to where it meets the first. A hub that is no end of the net takes the first line's points.
	/// </summary>
	/// <param name="wantsSource">Whether a source is to be the first of them, or else a target.</param>
	private static List<FigurePoint> Join(FigureRoute route, List<Arm> arms, Arm hub, bool wantsSource, out FigureTerm first)
	{
		var (main, most) = (arms[0], -1);
		foreach (var arm in arms)
		{
			var score = (arm.At == hub.At ? 4 : 0) + (arm.Term!.IsSource == wantsSource ? 2 : 0) + (IsFarthest(arms, arm, hub) ? 1 : 0);
			(main, most) = score > most ? (arm, score) : (main, most);
		}

		first = main.Term!;
		List<FigurePoint> points = [.. main.Points, main.Joint, hub.Joint];
		if (hub.Term is { } last)
		{
			for (var i = hub.Points.Count - 1; i >= 0; i--)
			{
				points.Add(hub.Points[i]);
			}

			Add(route, points, main.Term!, last);
		}

		foreach (var arm in arms)
		{
			if (ReferenceEquals(arm, main))
			{
				continue;
			}

			// The farthest one of each side runs along the lane to the line that is there.
			var joint = !IsFarthest(arms, arm, hub) ? arm.Joint : Side(arm, hub) == Side(main, hub) ? main.Joint : hub.Joint;
			Add(route, [.. arm.Points, arm.Joint, joint], arm.Term!, null);
			route.Dots.Add(joint);
		}

		return points;
	}

	private static int Side(Arm arm, Arm hub) => arm.At < hub.At ? -1 : arm.At > hub.At ? 1 : 0;

	private static bool IsFarthest(List<Arm> arms, Arm arm, Arm hub)
	{
		var side = Side(arm, hub);
		foreach (var other in arms)
		{
			if (Side(other, hub) == side && (side < 0 ? other.At < arm.At : other.At > arm.At))
			{
				return false;
			}
		}

		return side != 0;
	}

	/// <summary>Adds a line from one term to another, or to where it joins a line, in the direction of the edge.</summary>
	private static void Add(FigureRoute route, List<FigurePoint> points, FigureTerm first, FigureTerm? last)
	{
		var corners = new List<FigurePoint>();
		foreach (var point in points)
		{
			if (corners.Count > 0 && corners[^1].X == point.X && corners[^1].Y == point.Y)
			{
				continue;
			}

			if (corners.Count > 1 && ((corners[^1].X == point.X && corners[^2].X == point.X) || (corners[^1].Y == point.Y && corners[^2].Y == point.Y)))
			{
				corners.RemoveAt(corners.Count - 1);
			}

			corners.Add(point);
		}

		var (start, end) = (first.HasArrow, last?.HasArrow ?? false);
		if (!first.IsSource)
		{
			corners.Reverse();
			(start, end) = (end, start);
		}

		route.Lines.Add(new FigureStroke(corners, start, end));
	}

	/// <summary>Whether a term stands after a channel that its line runs in.</summary>
	private static bool IsAfter(Channel channel, FigureTerm term) => (term.Part is FigurePart.Path or FigurePart.Point) == channel.PathIsAfter;

	/// <summary>Where a line meets a block, a point or a sentence from a channel, on the outline of its rounded corner.</summary>
	/// <param name="at">The place along the path, from the path's start.</param>
	private FigurePoint PointOf(FigurePlaces places, Channel channel, FigureTerm term, double at)
	{
		var isAfter = IsAfter(channel, term);
		at += _start;
		if (term.Part == FigurePart.Sentence)
		{
			var text = Across(places.Stubs[term.Index].Sentences[0].Label.Box);
			return At(at, isAfter ? text.Start - SentenceGap : text.End + SentenceGap);
		}

		var diamond = term.Part == FigurePart.Point ? places.Hops[term.Index].Diamond : null;
		var block = diamond is null ? places.Blocks[term.Block!.Names[0].Text] : null;
		var box = diamond ?? block!.Box;
		var (start, end) = Length(box);
		var inset = block is null ? Math.Abs(at - ((start + end) / 2)) : Inset(block.Card.Radius, Math.Min(at - start, end - at));
		return At(at, isAfter ? Across(box).Start + inset : Across(box).End - inset);
	}

	/// <summary>How far the outline of a rounded corner is from the box's side, at a distance from the corner.</summary>
	private static double Inset(double radius, double distance) =>
		distance >= radius ? 0 : radius - Math.Sqrt((radius * radius) - ((radius - distance) * (radius - distance)));

	/// <summary>The ends of a straight line between two blocks of a column.</summary>
	private (FigurePoint From, FigurePoint To) Ends(FigurePlaces places, Neighbours between)
	{
		var (first, second) = (places.Blocks[between.First.Block!.Names[0].Text], places.Blocks[between.Second.Block!.Names[0].Text]);
		var (low, high) = Across(first.Box);
		var (secondLow, secondHigh) = Across(second.Box);
		var (from, to) = (Math.Max(low, secondLow), Math.Min(high, secondHigh));
		var at = Snap(from + ((to - from) * between.Part));
		return (
			At(Length(first.Box).End - Inset(first.Card.Radius, Math.Min(at - low, high - at)), at),
			At(Length(second.Box).Start + Inset(second.Card.Radius, Math.Min(at - secondLow, secondHigh - at)), at));
	}

	/// <summary>
	/// Gives each line that meets a block of the row its place under it: where its next upright part stands when that is under
	/// the block, or else an even part of the block, and apart from every other upright part under the row. A block that a net
	/// both leaves and leads to has two places.
	/// </summary>
	private void PlaceRowPorts(FigurePlaces places)
	{
		// An upright part that runs on from the row has its wire, one end of which may stand at the same place.
		var taken = new List<(double At, Wire? Wire)>();
		foreach (var wire in _wires)
		{
			wire.RowPorts = new double[wire.Row.Count];
			if (wire.RowLane >= 0 && wire.Home is { } home)
			{
				taken.Add((_turned ? wire.EndLine : home.Line, wire));
			}
		}

		if (_rowLanes == 0)
		{
			return;
		}

		var counts = new Dictionary<FigureBlock, int>();
		var used = new Dictionary<FigureBlock, int>();
		foreach (var wire in _wires)
		{
			foreach (var term in wire.Row)
			{
				counts[term.Block!] = counts.GetValueOrDefault(term.Block!) + 1;
			}
		}

		foreach (var wire in _wires)
		{
			var hasStraight = false;
			for (var i = 0; i < wire.Row.Count; i++)
			{
				var (block, box) = (wire.Row[i].Block!, BoxOf(places, wire.Row[i]));
				used[block] = used.GetValueOrDefault(block) + 1;
				var own = wire.Home is { } home ? _turned ? wire.EndLine : home.Line : double.NegativeInfinity;
				var (low, high) = (box.X + Corner, box.Right - Corner);
				var isStraight = !hasStraight && own >= low && own <= high;
				hasStraight |= isStraight;
				var wanted = isStraight ? own : Snap(box.X + (box.Width * used[block] / (counts[block] + 1)));
				wire.RowPorts[i] = FreePlace(taken, isStraight ? wire : null, wanted, low, high);
				taken.Add((wire.RowPorts[i], null));
			}
		}
	}

	private static double FreePlace(List<(double At, Wire? Wire)> taken, Wire? wire, double wanted, double low, double high)
	{
		foreach (var (gap, step) in new[] { (2 * Grid, Grid), (Grid, Grid), (1, 1) })
		{
			for (var distance = 0.0; distance <= high - low; distance += step)
			{
				foreach (var at in new[] { wanted + distance, wanted - distance })
				{
					if (at >= low && at <= high && IsFree(taken, wire, at, gap))
					{
						return at;
					}
				}
			}
		}

		return wanted;
	}

	private static bool IsFree(List<(double At, Wire? Wire)> taken, Wire? wire, double at, double gap)
	{
		foreach (var (other, owner) in taken)
		{
			if (Math.Abs(other - at) < gap && !(other == at && owner is not null && ReferenceEquals(owner, wire)))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Gives the lower of two lines that cross a gap. A part along the path is the lower of two edges, so the parts that end
	/// at a block are whole. Every edge is lower than the path.
	/// </summary>
	private void AddGaps(FigurePlaces places)
	{
		var (along, across) = (new List<LinePart>(), new List<LinePart>());
		foreach (var route in places.Routes)
		{
			foreach (var line in route.Lines)
			{
				for (var i = 1; i < line.Points.Count; i++)
				{
					var (from, to) = (line.Points[i - 1], line.Points[i]);
					var part = new LinePart(route, line, i - 1, _turned ? from.Y : from.X, _turned ? from.X : from.Y, _turned ? to.X : to.Y);
					if (_turned ? from.Y == to.Y : from.X == to.X)
					{
						along.Add(part);
					}
					else
					{
						across.Add(new LinePart(route, line, i - 1, _turned ? from.X : from.Y, _turned ? from.Y : from.X, _turned ? to.Y : to.X));
					}
				}
			}
		}

		foreach (var part in along)
		{
			_checkpoint.Check();
			var crossings = new List<double>();
			foreach (var other in across)
			{
				if (!ReferenceEquals(other.Route, part.Route) && IsInside(part.At, other) && IsInside(other.At, part))
				{
					crossings.Add(other.At);
				}
			}

			AddGaps(part, crossings, isAlong: true);
		}

		foreach (var part in across)
		{
			var crossings = new List<double>();
			foreach (var hop in places.Hops)
			{
				var (at, start, end) = _turned ? (hop.Y1, hop.X1, hop.X2) : (hop.X1, hop.Y1, hop.Y2);
				if (IsInside(at, part) && part.At > start && part.At < end)
				{
					crossings.Add(at);
				}
			}

			AddGaps(part, crossings, isAlong: false);
		}
	}

	private static bool IsInside(double at, LinePart part) => at > Math.Min(part.From, part.To) && at < Math.Max(part.From, part.To);

	/// <summary>Adds the gaps of one part of a line, in its direction. Gaps that touch are one.</summary>
	private void AddGaps(LinePart part, List<double> crossings, bool isAlong)
	{
		if (crossings.Count == 0)
		{
			return;
		}

		crossings.Sort(static (a, b) => a.CompareTo(b));
		var found = new List<(double From, double To)>();
		var (low, high) = (Math.Min(part.From, part.To) + 1, Math.Max(part.From, part.To) - 1);
		foreach (var at in crossings)
		{
			var gap = (From: Math.Max(low, at - GapHalf), To: Math.Min(high, at + GapHalf));
			if (found.Count > 0 && found[^1].To >= gap.From)
			{
				found[^1] = (found[^1].From, gap.To);
			}
			else
			{
				found.Add(gap);
			}
		}

		if (part.From > part.To)
		{
			found.Reverse();
		}

		foreach (var (from, to) in found)
		{
			var (first, second) = part.From > part.To ? (to, from) : (from, to);
			var gaps = part.Line.Gaps;
			var index = gaps.Count;
			while (index > 0 && gaps[index - 1].Part > part.Index)
			{
				index--;
			}

			gaps.Insert(index, isAlong
				? new FigureGap(part.Index, At(first, part.At), At(second, part.At))
				: new FigureGap(part.Index, At(part.At, first), At(part.At, second)));
		}
	}

	/// <summary>A straight part of a line, at one place across it and from one place to another along it.</summary>
	private sealed class LinePart(FigureRoute route, FigureStroke line, int index, double at, double from, double to)
	{
		public FigureRoute Route { get; } = route;

		public FigureStroke Line { get; } = line;

		public int Index { get; } = index;

		public double At { get; } = at;

		public double From { get; } = from;

		public double To { get; } = to;
	}

	/// <summary>A line from an end of a net to the straight line that joins it with the others.</summary>
	/// <param name="at">Where it meets the straight line, along that line.</param>
	/// <param name="points">Its points before it meets the line.</param>
	private sealed class Arm(double at, FigurePoint joint, List<FigurePoint> points, FigureTerm? term)
	{
		public double At { get; } = at;

		public FigurePoint Joint { get; } = joint;

		public List<FigurePoint> Points { get; } = points;

		public FigureTerm? Term { get; } = term;

		/// <summary>Whether one port joins it with the term that faces it.</summary>
		public bool IsAligned { get; init; }
	}

	/// <summary>Two blocks that stand next to each other in a column, with a straight line between them.</summary>
	/// <param name="part">Where the line stands, as a part of the blocks' width.</param>
	private sealed class Neighbours(FigureTerm first, FigureTerm second, double part)
	{
		public FigureTerm First { get; } = first;

		public FigureTerm Second { get; } = second;

		public double Part { get; } = part;
	}
}
