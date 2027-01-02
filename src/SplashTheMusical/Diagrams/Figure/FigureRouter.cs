namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Draws the lines of a figure's edges over the places of <see cref="FigurePlacer"/>, with the texts of the edges.
/// </summary>
/// <remarks>
/// <para>
/// A line leaves a block at a port and runs across to its lane in a channel, along the lane, and across again to the
/// next port. Two blocks whose heights overlap are joined by one port that stands on both, and need no lane. A net of
/// both columns crosses the path between two of its blocks, or else runs around the end of the path. A net with a block
/// of the row runs under the row.
/// </para>
/// <para>
/// No two lines of a channel run along each other: every port of the channel stands at a place of its own along the path,
/// and two lanes at one place have parts of the path of their own. Where a line has to cross another, the one along the
/// path has the gap, and the path itself has none.
/// </para>
/// <para>
/// The ports and the order of the lanes do not depend on the widths of the channels. So only the widths and the texts are
/// found again when a text has no room, each time with a wider channel.
/// </para>
/// </remarks>
internal sealed partial class FigureRouter
{
	private const double Grid = 4;

	/// <summary>The gap between two lanes.</summary>
	private const double Pitch = 12;

	/// <summary>The gap between a block and the nearest lane, which an arrow's head and a dot need.</summary>
	private const double Stem = 16;

	/// <summary>The room at the outer side of the lanes outside a column.</summary>
	private const double Edge = 8;

	/// <summary>The gap between the end of a block's side and the nearest port.</summary>
	private const double Corner = 8;

	/// <summary>The least gap along the path between two lanes at one place.</summary>
	private const double LaneGap = 8;

	/// <summary>The lanes of a channel up to which their order is searched for the one with the fewest crossings.</summary>
	private const int MostSearched = 150;

	/// <summary>The gaps between two ports of a side, the widest first.</summary>
	private static readonly double[] SameGaps = [28, 28, 20, 12, 12, 8];

	/// <summary>The gaps between two ports that face each other, for each of <see cref="SameGaps"/>.</summary>
	private static readonly double[] FacingGaps = [12, 8, 8, 8, 4, 4];

	private readonly DiagramRenderContext _context;
	private readonly Checkpoint _checkpoint;
	private readonly FigurePlacer _placer;
	private readonly FigureTexts _texts;
	private readonly bool _turned;
	private readonly Channel[] _channels;
	private readonly List<Wire> _wires = [];

	/// <summary>The places with the least channels, for what stands where along the path.</summary>
	private readonly FigurePlaces _first;

	/// <summary>The places across the path where a line crosses it, from the path's start.</summary>
	private readonly List<double> _bands = [];
	private int _rowLanes;
	private int _endLanes;
	private double _rowRoom = Stem;
	private double _startRoom;
	private double _endRoom;

	private FigureRouter(FigureDocument document, DiagramRenderContext context)
	{
		_context = context;
		_checkpoint = context.Checkpoint;
		_placer = new FigurePlacer(document, context);
		_texts = _placer.Texts;
		_turned = document.Direction == FigureDirection.Right;
		_first = _placer.Place();
		_channels =
		[
			new Channel(FigureChannel.LeftOutside),
			new Channel(FigureChannel.Left),
			new Channel(FigureChannel.Right),
			new Channel(FigureChannel.RightOutside),
		];
		AddWires();
		foreach (var channel in _channels)
		{
			SpreadPorts(channel);
			SettlePorts(channel);
			PlaceLanes(channel);
		}

		OrderTexts();
	}

	/// <summary>Finds the texts whose line is the last of several at its block.</summary>
	private void OrderTexts()
	{
		foreach (var wire in _wires)
		{
			foreach (var text in wire.Texts)
			{
				if (text.Source.Term is { } term && PortOf(wire, term, out var port) is not null)
				{
					var face = ReferenceEquals(port.Term, term) ? port.Face! : port.OtherFace!;
					text.IsLastOfSeveral = face.Ports.Count > 1 && ReferenceEquals(face.Ports[_turned ? 0 : ^1], port);
				}
			}
		}
	}

	/// <summary>
	/// The figure's places with its lines and their texts, and its table under them. A text with no place is left out and
	/// reported.
	/// </summary>
	public static FigurePlaces Route(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var router = new FigureRouter(document, context);
		var places = router.Route();
		router._placer.Table?.PlaceUnder(places);
		return places;
	}

	private FigurePlaces Route()
	{
		while (true)
		{
			foreach (var channel in _channels)
			{
				channel.Measure();
			}

			var places = _placer.Place(
				Of(FigureChannel.Left).Width,
				Of(FigureChannel.Right).Width,
				new FigureRoom(
					Of(FigureChannel.LeftOutside).Width,
					Of(FigureChannel.RightOutside).Width,
					_startRoom,
					_endRoom + (_endLanes > 0 ? Stem + (_endLanes * Pitch) : 0),
					_rowLanes > 0 ? _rowRoom + (_rowLanes * Pitch) : 0));
			Draw(places);
			var left = PlaceTexts(places);
			var widened = false;
			foreach (var text in left)
			{
				widened |= Widen(text);
			}

			if (widened)
			{
				continue;
			}

			foreach (var text in left)
			{
				Report(text);
			}

			return places;
		}
	}

	private Channel Of(FigureChannel channel) => _channels[(int)channel];

	/// <summary>Where a box starts and ends along the path, from the path's start.</summary>
	private (double Start, double End) Along(FigurePlaces places, FigureBox box)
	{
		var start = PathStart(places);
		return _turned ? (box.X - start, box.Right - start) : (box.Y - start, box.Bottom - start);
	}

	private double PathStart(FigurePlaces places) => _turned ? places.Path[0].Box.X : places.Path[0].Box.Y;

	private static double Snap(double value) => Math.Floor((value / Grid) + 0.5) * Grid;

	private void AddWires()
	{
		if (_first.Path.Count == 0)
		{
			return;
		}

		var outside = new List<FigureNet>();
		foreach (var net in _placer.Nets.Nets)
		{
			if (net.Channel is FigureChannel.LeftOutside or FigureChannel.RightOutside)
			{
				outside.Add(net);
			}
		}

		var between = FindNeighbours(outside);
		foreach (var net in _placer.Nets.Nets)
		{
			_checkpoint.Check();
			var wire = new Wire(net);
			_wires.Add(wire);
			foreach (var text in net.Texts)
			{
				wire.Texts.Add(new Text(wire, text, Wraps(text.Text), _placer.SignRoom(net.Edge)));
			}

			if (between.TryGetValue(net, out var straight))
			{
				wire.Between = straight;
			}
			else
			{
				AddPorts(wire);
			}
		}
	}

	/// <summary>Gives the net its ports, and a lane in each channel it runs in.</summary>
	private void AddPorts(Wire wire)
	{
		var net = wire.Net;
		if (net.Channel == FigureChannel.UnderRow)
		{
			wire.Row.AddRange(net.Terms);
			wire.RowLane = _rowLanes++;
			return;
		}

		var home = Of(net.Channel);
		wire.Home = new Lane(home);
		home.Lanes.Add(wire.Home);
		var across = net.Channel switch { FigureChannel.Left => FigurePart.Right, FigureChannel.Right => FigurePart.Left, _ => FigurePart.Row };
		foreach (var term in net.Terms)
		{
			if (term.Part == FigurePart.Row)
			{
				wire.Row.Add(term);
			}
			else if (term.Part == across)
			{
				var far = Of(net.Channel == FigureChannel.Left ? FigureChannel.Right : FigureChannel.Left);
				if (wire.Far is null)
				{
					wire.Far = new Lane(far);
					far.Lanes.Add(wire.Far);
				}

				AddPort(wire.Far, term, wire);
			}
			else
			{
				AddPort(wire.Home, term, wire);
			}
		}

		if (wire.Row.Count > 0)
		{
			wire.RowLane = _rowLanes++;
			wire.Home.ToStart = !_turned;
			wire.Home.ToEnd = _turned;
		}

		if (wire.Far is { } lane)
		{
			if (FindBand(wire) is { } band)
			{
				_bands.Add(band);
				wire.Band = band;
				Cross(wire.Home, band);
				Cross(lane, band);
			}
			else
			{
				wire.Home.ToEnd = lane.ToEnd = true;
			}
		}

		if (wire.Home.ToEnd)
		{
			wire.EndLane = _endLanes++;
		}

		if (!home.IsOutside)
		{
			Align(wire.Home);
		}
	}

	private void AddPort(Lane lane, FigureTerm term, Wire wire)
	{
		var channel = lane.Channel;
		Face? face = null;
		var isPath = term.Part is FigurePart.Path or FigurePart.Point;
		if (term.Block is { } block)
		{
			_ = channel.Blocks.TryGetValue(block, out face);
		}
		else if (term.Part == FigurePart.Point)
		{
			_ = channel.Points.TryGetValue(term.Index, out face);
		}

		if (face is null)
		{
			face = NewFace(term, wire, isPath);
			channel.Faces.Add(face);
			if (term.Block is { } key)
			{
				channel.Blocks[key] = face;
			}
			else if (term.Part == FigurePart.Point)
			{
				channel.Points[term.Index] = face;
			}
		}

		var port = new Port(lane, channel.Made++) { Term = term, Face = face, IsAfter = isPath == channel.PathIsAfter, Low = face.Low, High = face.High };
		port.IsBefore = !port.IsAfter;
		face.Ports.Add(port);
		lane.Ports.Add(port);
		channel.Ports.Add(port);
	}

	private Face NewFace(FigureTerm term, Wire wire, bool isPath)
	{
		if (term.Part == FigurePart.Sentence)
		{
			for (var i = 0; i < _first.Stubs.Count; i++)
			{
				var stub = _first.Stubs[i];
				if (ReferenceEquals(stub.Target, wire.Net.StubTarget) && ReferenceEquals(stub.Sentences[0].Edge, wire.Net.Edge))
				{
					term.Index = i;
				}
			}

			var (from, to) = Along(_first, _first.Stubs[term.Index].Sentences[0].Label.Box);
			var middle = Snap((from + to) / 2);
			var half = _turned ? Math.Max(Grid, Math.Floor((((to - from) / 2) - Corner) / Grid) * Grid) : Grid;
			return new Face(from, to, middle - half, middle + half, isPath);
		}

		if (term.Part == FigurePart.Point)
		{
			var (from, to) = Along(_first, _first.Hops[term.Index].Diamond!.Value);
			return new Face(from, to, from + Grid, to - Grid, isPath);
		}

		var (start, end) = Along(_first, BoxOf(_first, term));
		return new Face(start, end, start + Corner, end - Corner, isPath);
	}

	private static FigureBox BoxOf(FigurePlaces places, FigureTerm term) => places.Blocks[term.Block!.Names[0].Text].Box;

	/// <summary>Leads a lane to where the net crosses the path. The line of one block that stands there needs no lane.</summary>
	private static void Cross(Lane lane, double band)
	{
		if (lane.Ports.Count == 1 && !lane.ToStart && !lane.ToEnd && band >= lane.Ports[0].Low && band <= lane.Ports[0].High)
		{
			var port = lane.Ports[0];
			(port.Low, port.High, port.IsBefore, port.IsAfter) = (band, band, true, true);
		}
		else
		{
			AddBand(lane, band);
		}
	}

	private static void AddBand(Lane lane, double band)
	{
		var channel = lane.Channel;
		var port = new Port(lane, channel.Made++) { IsAfter = channel.PathIsAfter, IsBefore = !channel.PathIsAfter, Low = band, High = band };
		lane.Ports.Add(port);
		channel.Ports.Add(port);
	}

	/// <summary>
	/// The place nearest to the net's blocks where a line can cross the path between two of its blocks, with no text and no
	/// point in its way, or <c>null</c> without one.
	/// </summary>
	private double? FindBand(Wire wire)
	{
		var (sum, count) = (0.0, 0);
		foreach (var lane in new[] { wire.Home!, wire.Far! })
		{
			foreach (var port in lane.Ports)
			{
				sum += port.Face!.Middle;
				count++;
			}
		}

		var wanted = sum / count;
		double? best = null;
		foreach (var hop in _first.Hops)
		{
			var (start, end) = Along(_first, new FigureBox(hop.X1, hop.Y1, hop.X2 - hop.X1, hop.Y2 - hop.Y1));
			for (var at = Math.Ceiling((start + Corner) / (2 * Grid)) * 2 * Grid; at <= end - Pitch; at += 2 * Grid)
			{
				if ((best is null || Math.Abs(at - wanted) < Math.Abs(best.Value - wanted)) && !_bands.Contains(at)
					&& !IsNear(at, hop.Event) && !IsNear(at, hop.Name) && !(hop.Diamond is { } diamond && IsNear(at, diamond)))
				{
					best = at;
				}
			}
		}

		return best;
	}

	private bool IsNear(double at, FigureLabel? label) => label is not null && IsNear(at, label.Box);

	private bool IsNear(double at, FigureBox box)
	{
		var (start, end) = Along(_first, box);
		return at > start - Grid && at < end + Grid;
	}

	/// <summary>
	/// Joins a source and a target of the net at the two sides of its channel by one port, when their heights overlap. The
	/// pair with the longest overlap is joined.
	/// </summary>
	private static void Align(Lane lane)
	{
		var (longest, path, side) = (-1.0, (Port?)null, (Port?)null);
		foreach (var first in lane.Ports)
		{
			foreach (var second in lane.Ports)
			{
				if (first.Face is { IsPath: true } && second.Face is { IsPath: false } && first.Term!.IsSource != second.Term!.IsSource)
				{
					var length = Math.Min(first.High, second.High) - Math.Max(first.Low, second.Low);
					if (length > longest)
					{
						(longest, path, side) = (length, first, second);
					}
				}
			}
		}

		if (path is null || side is null)
		{
			return;
		}

		path.OtherTerm = side.Term;
		path.OtherFace = side.Face;
		path.IsBefore = path.IsAfter = true;
		(path.Low, path.High) = (Math.Max(path.Low, side.Low), Math.Min(path.High, side.High));
		var face = side.Face!;
		face.Ports[face.Ports.IndexOf(side)] = path;
		_ = lane.Ports.Remove(side);
		_ = lane.Channel.Ports.Remove(side);
	}

	/// <summary>
	/// A port of a line that runs straight through the channel becomes one at each side, for a place where there is no room
	/// for the line.
	/// </summary>
	private static Port Part(Port port)
	{
		var (lane, channel) = (port.Lane, port.Lane.Channel);
		if (port.OtherFace is not { } face)
		{
			AddBand(lane, port.Low);
			port.IsAfter = port.Face!.IsPath == channel.PathIsAfter;
			port.IsBefore = !port.IsAfter;
			(port.Low, port.High) = (port.Face.Low, port.Face.High);
			return channel.Ports[^1];
		}

		var other = new Port(lane, channel.Made++) { Term = port.OtherTerm, Face = face, IsAfter = !channel.PathIsAfter, IsBefore = channel.PathIsAfter, Low = face.Low, High = face.High };
		(port.OtherTerm, port.OtherFace) = (null, null);
		(port.IsAfter, port.IsBefore) = (channel.PathIsAfter, !channel.PathIsAfter);
		(port.Low, port.High) = (port.Face!.Low, port.Face.High);
		face.Ports[face.Ports.IndexOf(port)] = other;
		lane.Ports.Add(other);
		channel.Ports.Add(other);
		return other;
	}

	/// <summary>Orders the ports of each side of a block by where they lead, and gives each the place it wants.</summary>
	private void SpreadPorts(Channel channel)
	{
		foreach (var face in channel.Faces)
		{
			_checkpoint.Check();
			var leads = new List<(Port Port, double Lead)>();
			foreach (var port in face.Ports)
			{
				leads.Add((port, Lead(port, face)));
			}

			leads.Sort(static (a, b) => a.Lead != b.Lead ? a.Lead.CompareTo(b.Lead) : a.Port.Order - b.Port.Order);
			for (var i = 0; i < leads.Count; i++)
			{
				face.Ports[i] = leads[i].Port;
			}
		}

		foreach (var port in channel.Ports)
		{
			Want(port);
		}

		foreach (var lane in channel.Lanes)
		{
			lane.Span();
		}

		if (channel.Lanes.Count > MostSearched)
		{
			return;
		}

		var better = true;
		for (var pass = 0; better && pass < 4; pass++)
		{
			better = false;
			foreach (var face in channel.Faces)
			{
				for (var i = 1; i < face.Ports.Count; i++)
				{
					_checkpoint.Check();
					var (first, second) = (face.Ports[i - 1], face.Ports[i]);
					var before = Crossings(first.Lane) + Crossings(second.Lane);
					Swap(face, i);
					if (Crossings(first.Lane) + Crossings(second.Lane) < before)
					{
						better = true;
					}
					else
					{
						Swap(face, i);
					}
				}
			}
		}
	}

	private static void Swap(Face face, int index)
	{
		(face.Ports[index - 1], face.Ports[index]) = (face.Ports[index], face.Ports[index - 1]);
		for (var i = index - 1; i <= index; i++)
		{
			Want(face.Ports[i]);
			face.Ports[i].Lane.Span();
		}
	}

	/// <summary>The middle of what the port's line leads to from a block.</summary>
	private static double Lead(Port port, Face face)
	{
		const double Far = 1e6;
		var lane = port.Lane;
		var (sum, count) = (lane.ToStart ? -Far : lane.ToEnd ? Far : 0, lane.ToStart || lane.ToEnd ? 1 : 0);
		foreach (var other in lane.Ports)
		{
			foreach (var at in new[] { other.Face, other.OtherFace })
			{
				if (at is not null && !(ReferenceEquals(other, port) && ReferenceEquals(at, face)))
				{
					sum += at.Middle;
					count++;
				}
			}

			if (other.Face is null)
			{
				sum += other.Low;
				count++;
			}
		}

		return sum / Math.Max(1, count);
	}

	/// <summary>Gives the port the place it wants: even parts of its block, and the middle of the two for one on two blocks.</summary>
	private static void Want(Port port)
	{
		if (port.Face is not { } face)
		{
			port.At = port.Low;
			return;
		}

		var wanted = Share(port, face);
		if (port.OtherFace is { } other)
		{
			wanted = (wanted + Share(port, other)) / 2;
		}

		port.At = Math.Clamp(Snap(wanted), port.Low, port.High);
	}

	private static double Share(Port port, Face face) => face.Start + ((face.End - face.Start) * (face.Ports.IndexOf(port) + 1) / (face.Ports.Count + 1));

	/// <summary>The crossings of a lane with the others of its channel, each pair in its better order.</summary>
	private static int Crossings(Lane lane)
	{
		var crossings = 0;
		foreach (var other in lane.Channel.Lanes)
		{
			if (!ReferenceEquals(other, lane))
			{
				crossings += Math.Min(Crossings(lane, other), Crossings(other, lane));
			}
		}

		return crossings;
	}

	/// <summary>The crossings of two lanes when the first stands before the second.</summary>
	private static int Crossings(Lane first, Lane second)
	{
		var crossings = 0;
		if (second.HasPlace)
		{
			foreach (var port in first.Ports)
			{
				crossings += port.IsAfter && port.At > second.Low && port.At < second.High ? 1 : 0;
			}
		}

		if (first.HasPlace)
		{
			foreach (var port in second.Ports)
			{
				crossings += port.IsBefore && port.At > first.Low && port.At < first.High ? 1 : 0;
			}
		}

		return crossings;
	}

	/// <summary>
	/// Gives each port a place of its own, as near to the one it wants as the gaps between the ports allow. Ports of blocks
	/// that are too far apart to meet are placed on their own.
	/// </summary>
	private void SettlePorts(Channel channel)
	{
		var ports = new List<Port>(channel.Ports);
		ports.Sort(static (a, b) => a.First != b.First ? a.First.CompareTo(b.First) : a.Order - b.Order);
		var start = 0;
		while (start < ports.Count)
		{
			_checkpoint.Check();
			var last = ports[start].Last;
			var end = start + 1;
			for (; end < ports.Count && ports[end].First <= last + FacingGaps[0]; end++)
			{
				last = Math.Max(last, ports[end].Last);
			}

			SettleGroup(ports.GetRange(start, end - start));
			start = end;
		}

		foreach (var lane in channel.Lanes)
		{
			lane.Span();
		}
	}

	/// <summary>Places the ports of a group. While they have no room, a line that runs straight through the channel gets two ports, the one with the least choice first.</summary>
	private void SettleGroup(List<Port> group)
	{
		while (true)
		{
			_checkpoint.Check();
			group.Sort(static (a, b) => a.At != b.At ? a.At.CompareTo(b.At) : a.IsAfter != b.IsAfter ? (a.IsAfter ? 1 : -1) : a.Order - b.Order);
			for (var i = 0; i < SameGaps.Length; i++)
			{
				if (Settle(group, SameGaps[i], FacingGaps[i]))
				{
					return;
				}
			}

			Port? narrowest = null;
			foreach (var port in group)
			{
				if (port is { Face: not null, IsBefore: true, IsAfter: true } && (narrowest is null || port.High - port.Low < narrowest.High - narrowest.Low))
				{
					narrowest = port;
				}
			}

			if (narrowest is null)
			{
				Divide(group);
				return;
			}

			var other = Part(narrowest);
			group.Add(other);
			Want(narrowest);
			Want(other);
		}
	}

	/// <summary>Places the ports of a group in their order with gaps of at least these, or moves none and returns false.</summary>
	private static bool Settle(List<Port> ports, double same, double facing)
	{
		var count = ports.Count;
		var (lows, highs, before, gaps) = (new double[count], new double[count], new int[2 * count], new double[2 * count]);
		Array.Fill(highs, double.MaxValue);
		for (var i = 0; i < count; i++)
		{
			lows[i] = Math.Max(ports[i].Low, i > 0 ? lows[i - 1] + facing : ports[i].Low);
			for (var side = 0; side < 2; side++)
			{
				var at = (2 * i) + side;
				before[at] = -1;
				if ((side == 0 ? ports[i].Face : ports[i].OtherFace) is not { } face)
				{
					continue;
				}

				for (var j = i - 1; j >= 0 && before[at] < 0; j--)
				{
					before[at] = ReferenceEquals(ports[j].Face, face) || ReferenceEquals(ports[j].OtherFace, face) ? j : -1;
				}

				// A block that is too short for the gap gives its own ports less, and the others keep theirs.
				gaps[at] = face.Ports.Count > 1 ? Math.Min(same, Math.Max(2 * Grid, Math.Floor((face.High - face.Low) / (face.Ports.Count - 1) / Grid) * Grid)) : 0;
				lows[i] = before[at] >= 0 ? Math.Max(lows[i], lows[before[at]] + gaps[at]) : lows[i];
			}
		}

		for (var i = count - 1; i >= 0; i--)
		{
			highs[i] = Math.Min(highs[i], ports[i].High);
			if (i + 1 < count)
			{
				highs[i] = Math.Min(highs[i], highs[i + 1] - facing);
			}

			if (lows[i] > highs[i])
			{
				return false;
			}

			for (var at = 2 * i; at < (2 * i) + 2; at++)
			{
				if (before[at] >= 0)
				{
					var j = before[at];
					highs[j] = Math.Min(highs[j], highs[i] - gaps[at]);
				}
			}
		}

		for (var i = 0; i < count; i++)
		{
			var low = Math.Max(ports[i].Low, i > 0 ? ports[i - 1].At + facing : ports[i].Low);
			for (var at = 2 * i; at < (2 * i) + 2; at++)
			{
				low = before[at] >= 0 ? Math.Max(low, ports[before[at]].At + gaps[at]) : low;
			}

			ports[i].At = Math.Min(Math.Max(ports[i].At, low), highs[i]);
		}

		return true;
	}

	/// <summary>
	/// Places the ports of a group that is too full for its order. Those of the path stand at multiples of 8 from the path's
	/// start and the others in the middle between two of them, so no two of them meet. Every block has a length for that.
	/// </summary>
	private static void Divide(List<Port> ports)
	{
		var faces = new List<Face>();
		foreach (var port in ports)
		{
			if (port.Face is { } face && !faces.Contains(face))
			{
				faces.Add(face);
			}
		}

		foreach (var face in faces)
		{
			const double Step = 2 * Grid;
			var first = (Math.Ceiling((face.Low - (face.IsPath ? 0 : Grid)) / Step) * Step) + (face.IsPath ? 0 : Grid);
			var places = Math.Max(1, Math.Floor((face.High - first) / Step) + 1);
			for (var i = 0; i < face.Ports.Count; i++)
			{
				face.Ports[i].At = first + (Math.Floor((i + 0.5) * places / face.Ports.Count) * Step);
			}
		}
	}

	/// <summary>
	/// Orders the lanes of a channel so that few lines cross, and gives two lanes one place when they have parts of the path
	/// of their own. The lanes stand near the blocks of the side, because most texts start at the path.
	/// </summary>
	private void PlaceLanes(Channel channel)
	{
		var order = new List<Lane>();
		foreach (var lane in channel.Lanes)
		{
			if (lane.HasPlace)
			{
				order.Add(lane);
			}
		}

		var better = order.Count <= MostSearched;
		for (var pass = 0; better && pass < 4; pass++)
		{
			better = false;
			for (var i = 0; i < order.Count; i++)
			{
				_checkpoint.Check();
				better |= MoveLane(order, i);
			}
		}

		if (!channel.LanesStartBefore)
		{
			order.Reverse();
		}

		var places = 0;
		for (var i = 0; i < order.Count; i++)
		{
			var lane = order[i];
			lane.Place = 0;
			for (var j = 0; j < i; j++)
			{
				if (lane.Low < order[j].High + LaneGap && order[j].Low < lane.High + LaneGap)
				{
					lane.Place = Math.Max(lane.Place, order[j].Place + 1);
				}
			}

			places = Math.Max(places, lane.Place + 1);
		}

		channel.Places = places;
		foreach (var lane in order)
		{
			lane.Place = channel.LanesStartBefore ? lane.Place : places - 1 - lane.Place;
		}
	}

	/// <summary>Moves a lane to where it crosses the fewest others, and returns whether it moved.</summary>
	private static bool MoveLane(List<Lane> order, int index)
	{
		var lane = order[index];
		var (best, least, cost) = (index, 0, 0);
		for (var i = index - 1; i >= 0; i--)
		{
			cost += Crossings(lane, order[i]) - Crossings(order[i], lane);
			(best, least) = cost < least ? (i, cost) : (best, least);
		}

		cost = 0;
		for (var i = index + 1; i < order.Count; i++)
		{
			cost += Crossings(order[i], lane) - Crossings(lane, order[i]);
			(best, least) = cost < least ? (i, cost) : (best, least);
		}

		if (best == index)
		{
			return false;
		}

		order.RemoveAt(index);
		order.Insert(best, lane);
		return true;
	}

	/// <summary>The room of the lanes between two columns, or outside one. What is before is at the left or above.</summary>
	private sealed class Channel(FigureChannel kind)
	{
		public FigureChannel Kind { get; } = kind;

		public bool IsOutside => Kind is FigureChannel.LeftOutside or FigureChannel.RightOutside;

		/// <summary>Whether the path stands after the channel. Outside a column it says so of the side without the column.</summary>
		public bool PathIsAfter => Kind is FigureChannel.Left or FigureChannel.RightOutside;

		/// <summary>Whether the blocks of the side stand before the lanes.</summary>
		public bool LanesStartBefore => Kind is FigureChannel.Left or FigureChannel.RightOutside;

		public List<Lane> Lanes { get; } = [];

		public List<Port> Ports { get; } = [];

		/// <summary>The ports made for it, also those that are gone.</summary>
		public int Made { get; set; }

		public List<Face> Faces { get; } = [];

		public Dictionary<FigureBlock, Face> Blocks { get; } = [];

		public Dictionary<int, Face> Points { get; } = [];

		/// <summary>The places that the lanes share.</summary>
		public int Places { get; set; }

		/// <summary>The room that a text needs before the first lane.</summary>
		public double RoomBefore { get; set; }

		/// <summary>The room that a text needs after the last lane.</summary>
		public double RoomAfter { get; set; }

		/// <summary><see cref="RoomBefore"/> and <see cref="RoomAfter"/> as the width has them.</summary>
		public (double Before, double After) Measured { get; private set; }

		public double Width { get; private set; }

		/// <summary>Finds the width, and where each lane stands from the channel's start.</summary>
		public void Measure()
		{
			Measured = (RoomBefore, RoomAfter);
			if (Ports.Count == 0)
			{
				Width = IsOutside ? 0 : FigurePlacer.LeastChannel;
				return;
			}

			// A channel with no lane has the room of its two sides.
			var last = Math.Max(1, Places);
			var gaps = new double[last + 1];
			for (var i = 1; i < Places; i++)
			{
				gaps[i] = Pitch;
			}

			gaps[0] = Math.Max(RoomBefore, Kind == FigureChannel.LeftOutside ? Edge : Stem);
			gaps[last] = Math.Max(gaps[last], Math.Max(RoomAfter, Kind == FigureChannel.RightOutside ? Edge : Stem));
			foreach (var lane in Lanes)
			{
				if (lane.HasPlace)
				{
					gaps[lane.Place] = Math.Max(gaps[lane.Place], lane.RoomBefore);
					gaps[lane.Place + 1] = Math.Max(gaps[lane.Place + 1], lane.RoomAfter);
				}
			}

			var width = 0.0;
			for (var i = 0; i < gaps.Length; i++)
			{
				gaps[i] = FigureCards.Up(gaps[i], Grid);
				width += gaps[i];
			}

			Width = FigureCards.Up(IsOutside ? width : Math.Max(width, FigurePlacer.LeastChannel));
			var spare = Kind switch
			{
				FigureChannel.LeftOutside => Width - width,
				FigureChannel.RightOutside => 0,
				_ => Math.Floor((Width - width) / 2 / Grid) * Grid,
			};
			foreach (var lane in Lanes)
			{
				if (!lane.HasPlace)
				{
					continue;
				}

				lane.Across = spare;
				for (var i = 0; i <= lane.Place; i++)
				{
					lane.Across += gaps[i];
				}
			}
		}
	}

	/// <summary>The side of a block, of a point or of a stub's sentence that faces a channel, along the path from the path's start.</summary>
	private sealed class Face(double start, double end, double low, double high, bool isPath)
	{
		public double Start { get; } = start;

		public double End { get; } = end;

		public double Middle => (Start + End) / 2;

		/// <summary>The first place for a port.</summary>
		public double Low { get; } = low;

		/// <summary>The last place for a port.</summary>
		public double High { get; } = high;

		public bool IsPath { get; } = isPath;

		/// <summary>The ports in their order along the path.</summary>
		public List<Port> Ports { get; } = [];
	}

	/// <summary>Where a line meets the side of a channel: at a block, at two that face each other, or where it crosses the path.</summary>
	private sealed class Port(Lane lane, int order)
	{
		public Lane Lane { get; } = lane;

		public int Order { get; } = order;

		public FigureTerm? Term { get; init; }

		public Face? Face { get; init; }

		public FigureTerm? OtherTerm { get; set; }

		public Face? OtherFace { get; set; }

		public bool IsBefore { get; set; }

		public bool IsAfter { get; set; }

		public double Low { get; set; }

		public double High { get; set; }

		/// <summary>The first place for it, or for the one of the two that it may become.</summary>
		public double First => Face is null ? Low : OtherFace is null ? Face.Low : Math.Min(Face.Low, OtherFace.Low);

		/// <summary>The last place for it, or for the one of the two that it may become.</summary>
		public double Last => Face is null ? High : OtherFace is null ? Face.High : Math.Max(Face.High, OtherFace.High);

		/// <summary>Its place along the path, from the path's start.</summary>
		public double At { get; set; }
	}

	/// <summary>The part of a net's line that runs along a channel.</summary>
	private sealed class Lane(Channel channel)
	{
		public Channel Channel { get; } = channel;

		public List<Port> Ports { get; } = [];

		/// <summary>Whether it runs on to the row above the path.</summary>
		public bool ToStart { get; set; }

		/// <summary>Whether it runs on past the end of the path.</summary>
		public bool ToEnd { get; set; }

		/// <summary>Whether it runs along the channel. A line between two blocks that face each other only crosses it.</summary>
		public bool HasPlace => Ports.Count > 1 || ToStart || ToEnd;

		public double Low { get; private set; }

		public double High { get; private set; }

		public int Place { get; set; }

		/// <summary>Its distance from the channel's start.</summary>
		public double Across { get; set; }

		/// <summary>Its place across the path in the picture.</summary>
		public double Line { get; set; }

		/// <summary>The room that a text beside it needs before it.</summary>
		public double RoomBefore { get; set; }

		/// <summary>The room that a text beside it needs after it.</summary>
		public double RoomAfter { get; set; }

		public void Span()
		{
			Low = ToStart ? double.NegativeInfinity : double.PositiveInfinity;
			High = ToEnd ? double.PositiveInfinity : double.NegativeInfinity;
			foreach (var port in Ports)
			{
				Low = Math.Min(Low, port.At);
				High = Math.Max(High, port.At);
			}
		}
	}

	/// <summary>A net with what its line is made of.</summary>
	private sealed class Wire(FigureNet net)
	{
		public FigureNet Net { get; } = net;

		/// <summary>The place of a line between two blocks that stand next to each other in a column, or <c>null</c>.</summary>
		public Neighbours? Between { get; set; }

		public Lane? Home { get; set; }

		/// <summary>The lane at the other side of the path, for the blocks there.</summary>
		public Lane? Far { get; set; }

		/// <summary>Where the line crosses the path, or <c>null</c> when it runs around the path's end.</summary>
		public double? Band { get; set; }

		public List<FigureTerm> Row { get; } = [];

		/// <summary>The index of its lane under the row, or -1.</summary>
		public int RowLane { get; set; } = -1;

		/// <summary>The index of its lane after the end of the path, or -1.</summary>
		public int EndLane { get; set; } = -1;

		/// <summary>Where its lane under the row stands.</summary>
		public double RowLine { get; set; }

		/// <summary>Where its lane after the end of the path stands.</summary>
		public double EndLine { get; set; }

		/// <summary>The room under the row that it was drawn with.</summary>
		public double RowRoom { get; set; }

		/// <summary>The room before the path's start that it was drawn with.</summary>
		public double StartRoom { get; set; }

		/// <summary>The room after the path's end that it was drawn with.</summary>
		public double EndRoom { get; set; }

		/// <summary>Where it meets each of <see cref="Row"/>.</summary>
		public double[] RowPorts { get; set; } = [];

		public FigureRoute Route { get; set; } = null!;

		public List<Text> Texts { get; } = [];
	}
}
