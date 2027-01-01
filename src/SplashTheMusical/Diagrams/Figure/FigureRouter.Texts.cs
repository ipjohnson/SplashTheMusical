namespace SplashTheMusical.Diagrams.Figure;

internal sealed partial class FigureRouter
{
	private const double ChipPaddingX = 5;
	private const double ChipPaddingY = 1;

	/// <summary>
	/// The part of a text's width that a coloured chip leaves free at each side of the text. A font without a width table,
	/// such as the default theme's Trebuchet MS, is measured as another one and draws some texts a tenth wider.
	/// </summary>
	private const double ChipSlack = 0.05;

	/// <summary>The least gap between a text with its padding and anything else.</summary>
	private const double Clearance = 2;

	/// <summary>The gap between a text with its padding and its own line.</summary>
	private const double LineGap = 3;

	/// <summary>The gap between a text with its padding and the block its line starts at.</summary>
	private const double BlockGap = 4;

	private const double ArrowLength = 10;
	private const double ArrowHalf = 5;
	private const double DotHalf = 4;

	/// <summary>The width at which the text of an edge goes on in a second line.</summary>
	private const double MostTextWidth = 120;

	/// <summary>The same for a text that finds no place so.</summary>
	private const double NarrowTextWidth = 88;

	/// <summary>The width of a text with a word that is wider than <see cref="MostTextWidth"/>.</summary>
	private const double WidestTextWidth = 240;

	/// <summary>The text in the lines it may stand in, the best first.</summary>
	private List<FigureLines> Wraps(string text)
	{
		var runs = FigureTexts.Runs(text);
		var word = Math.Ceiling(_texts.WidestWord(FigureTextKind.Edge, runs));
		var wraps = new List<FigureLines> { _texts.Wrap(FigureTextKind.Edge, runs, Math.Clamp(word, MostTextWidth, WidestTextWidth)) };
		if (wraps[0].Width > NarrowTextWidth && word <= NarrowTextWidth)
		{
			wraps.Add(_texts.Wrap(FigureTextKind.Edge, runs, NarrowTextWidth));
		}

		return wraps;
	}

	/// <summary>
	/// Gives each text a place beside its line, those of straight lines first and those of a shared line last, and returns
	/// the ones that find none.
	/// </summary>
	private List<Text> PlaceTexts(FigurePlaces places)
	{
		var left = new List<Text>();
		if (_wires.Count == 0)
		{
			return left;
		}

		var space = SpaceOf(places);
		for (var turn = 0; turn < 3; turn++)
		{
			foreach (var wire in _wires)
			{
				foreach (var text in wire.Texts)
				{
					var order = text.Source.Term is null ? 2 : wire.Home is { HasPlace: true } || wire.Row.Count > 0 ? 1 : 0;
					if (order != turn)
					{
						continue;
					}

					_checkpoint.Check();
					if (Find(places, text, space) is { } chip)
					{
						wire.Route.Chips.Add(chip);
						space.Add(chip.Box);
					}
					else
					{
						left.Add(text);
					}
				}
			}
		}

		return left;
	}

	/// <summary>Everything that a text may not cover.</summary>
	private static Space SpaceOf(FigurePlaces places)
	{
		var space = new Space(places.Width, places.Height);
		foreach (var blocks in new[] { places.Row, places.Path, places.Left, places.Right })
		{
			foreach (var block in blocks)
			{
				space.Add(block.Box);
			}
		}

		foreach (var label in places.Labels)
		{
			space.Add(label.Box);
		}

		foreach (var hop in places.Hops)
		{
			space.Add(new FigureBox(hop.X1, hop.Y1, hop.X2 - hop.X1, hop.Y2 - hop.Y1));
			if (hop.Diamond is { } diamond)
			{
				space.Add(diamond);
			}

			foreach (var label in new[] { hop.Event, hop.Name })
			{
				if (label is not null)
				{
					space.Add(label.Box);
				}
			}
		}

		foreach (var stub in places.Stubs)
		{
			space.Add(new FigureBox(stub.X, Math.Min(stub.Y1, stub.Y2), 0, Math.Abs(stub.Y2 - stub.Y1)));
			foreach (var sentence in stub.Sentences)
			{
				space.Add(sentence.Label.Box);
			}
		}

		foreach (var line in places.RowLines)
		{
			space.Add(line);
		}

		foreach (var route in places.Routes)
		{
			foreach (var line in route.Lines)
			{
				space.Add(line);
			}

			foreach (var dot in route.Dots)
			{
				space.Add(new FigureBox(dot.X - DotHalf, dot.Y - DotHalf, 2 * DotHalf, 2 * DotHalf));
			}
		}

		return space;
	}

	/// <summary>The first free place for the text, from its end of the line on.</summary>
	private FigureChip? Find(FigurePlaces places, Text text, Space space)
	{
		foreach (var part in Walk(places, text))
		{
			foreach (var lines in text.Wraps)
			{
				if (Find(part, lines, text.SignRoom, text.IsLastOfSeveral, space) is { } chip)
				{
					return chip;
				}
			}
		}

		return null;
	}

	/// <summary>The room at each side of a chip's text. Only a chip with a sign is coloured, so only it has the slack.</summary>
	private static double ChipPadding(FigureLines lines, double signRoom) => ChipPaddingX + (signRoom > 0 ? Math.Ceiling(lines.Width * ChipSlack) : 0);

	private static double ChipWidth(FigureLines lines, double signRoom) => lines.Width + signRoom + (2 * ChipPadding(lines, signRoom));

	/// <summary>The first free place beside a part of a line, from its start to its end.</summary>
	/// <param name="swap">Whether the place under the line, or at its left, comes before the one over it or at its right.</param>
	private FigureChip? Find(Walked part, FigureLines lines, double signRoom, bool swap, Space space)
	{
		var (width, height) = (ChipWidth(lines, signRoom), lines.Height + (2 * ChipPaddingY));
		var padding = ChipPadding(lines, signRoom);
		var (from, to) = (part.From, part.To);
		var isLevel = from.Y == to.Y;
		var (start, end, size) = isLevel ? (from.X, to.X, width) : (from.Y, to.Y, height);
		var way = end < start ? -1 : 1;
		var length = Math.Abs(end - start);

		FigureChip? Try(double offset, double gap)
		{
			for (var side = 0; side < 2; side++)
			{
				var second = side == 0 == swap;
				var along = way > 0 ? start + offset : start - offset - size;
				var x = isLevel ? along : second ? from.X - gap - width : from.X + gap;
				var y = !isLevel ? along : second ? from.Y + gap : from.Y - gap - height;
				var box = new FigureBox(x, y, width, height);
				if ((part.Room is not { } room || (Across(box).Start >= Across(room).Start && Across(box).End <= Across(room).End)) && space.IsFree(box))
				{
					// The lines of a text start, or end, at the side that is next to its line.
					var atEnd = isLevel ? way < 0 : second;
					var label = new FigureLabel(lines, atEnd ? box.Right - padding : x + padding + signRoom, y + ChipPaddingY, atEnd ? FigureAnchor.End : FigureAnchor.Start);
					return new FigureChip(label, box, signRoom > 0 ? FigureTones.SignBefore(lines, x + ChipPaddingX + signRoom, label.Y) : null);
				}
			}

			return null;
		}

		if (length < size + (2 * BlockGap) + ArrowLength)
		{
			// Beside a short part that the text is as long as, an arrow's head is in the way of the nearer place.
			var middle = (length - size) / 2;
			for (var shift = 0.0; shift <= Math.Max(0, -middle); shift += Grid)
			{
				if ((Try(middle + shift, ArrowHalf + Clearance) ?? Try(middle - shift, ArrowHalf + Clearance)) is { } chip)
				{
					return chip;
				}
			}
		}

		for (var offset = BlockGap; offset < length; offset += Grid)
		{
			// A text may stand out over the end of a level line, where the line turns away from it.
			if (!isLevel && offset + (size / 2) > length)
			{
				break;
			}

			if (Try(offset, LineGap) is { } chip)
			{
				return chip;
			}
		}

		return null;
	}

	/// <summary>
	/// The parts of a net's line that a text may stand beside, the best first: the part at its own end, and then those next to
	/// it that no other text's end lies on. The text of a whole net may stand beside all of the lane, and that of a line from
	/// one block to another at its end too.
	/// </summary>
	private List<Walked> Walk(FigurePlaces places, Text text)
	{
		var walk = new List<Walked>();
		var wire = text.Wire;
		if (wire.Between is { } between)
		{
			var (from, to) = Ends(places, between);
			walk.Add(new Walked(from, to, null));
			return walk;
		}

		var term = text.Source.Term ?? OnlyTarget(wire.Net);
		var at = double.NaN;
		if (term is { Part: FigurePart.Row })
		{
			var index = wire.Row.IndexOf(term);
			var (x, bottom) = (wire.RowPorts[index], BoxOf(places, term).Bottom);
			walk.Add(new Walked(new FigurePoint(x, bottom), new FigurePoint(x, wire.RowLine), null));
			var next = wire.Home is { } lane ? _turned ? wire.EndLine : lane.Line : wire.RowPorts[wire.RowPorts.Length - 1 - index];
			if (next != x)
			{
				walk.Add(new Walked(new FigurePoint(x, wire.RowLine), new FigurePoint(next, wire.RowLine), null));
			}

			at = _turned ? double.PositiveInfinity : double.NegativeInfinity;
		}
		else if (term is not null && PortOf(wire, term, out var port) is { } lane)
		{
			var room = BoxOf(places, lane.Channel.Kind);
			var start = PointOf(places, lane.Channel, term, port.At);
			if (!lane.HasPlace)
			{
				var across = Across(room);
				walk.Add(new Walked(
					start,
					port.OtherTerm is { } other ? PointOf(places, lane.Channel, ReferenceEquals(other, term) ? port.Term! : other, port.At)
						: At(_start + port.At, IsAfter(lane.Channel, term) ? across.Start : across.End),
					room));
			}
			else
			{
				walk.Add(new Walked(start, At(_start + port.At, lane.Line), room));
			}

			if (ReferenceEquals(lane, wire.Home))
			{
				at = port.At;
			}
			else if (lane.HasPlace)
			{
				AddLane(walk, places, wire, lane, port.At, text.Source.IsWhole);
			}
		}

		if (wire.Home is { HasPlace: true } home)
		{
			AddLane(walk, places, wire, home, at, text.Source.IsWhole);
			if (text.Source.IsWhole && wire.Net.Terms.Count == 2 && term is { IsSource: true } && PortOf(wire, wire.Net.Terms[1], out var end) is { HasPlace: true } into)
			{
				walk.Add(new Walked(PointOf(places, into.Channel, wire.Net.Terms[1], end.At), At(_start + end.At, into.Line), BoxOf(places, into.Channel.Kind)));
			}
		}

		return walk;
	}

	/// <summary>
	/// Adds the parts of a lane between two places where a line joins it, the nearest to a place first. The text of one end
	/// has only the part that leads from its own line alone.
	/// </summary>
	/// <param name="at">The place the text's end joins the lane at, or not a number for none.</param>
	private void AddLane(List<Walked> walk, FigurePlaces places, Wire wire, Lane lane, double at, bool isWhole)
	{
		var joints = new List<double>();
		foreach (var port in lane.Ports)
		{
			joints.Add(port.At);
		}

		if (lane.ToStart)
		{
			joints.Add(double.NegativeInfinity);
		}

		if (lane.ToEnd)
		{
			joints.Add(double.PositiveInfinity);
		}

		joints.Sort(static (a, b) => a.CompareTo(b));
		if (!isWhole && at != joints[0] && at != joints[^1])
		{
			return;
		}

		double Place(double joint) => double.IsNegativeInfinity(joint) ? wire.RowLine : double.IsPositiveInfinity(joint) ? wire.EndLine : _start + joint;
		var room = BoxOf(places, lane.Channel.Kind);
		var parts = new List<(double From, double To, double Distance)>();
		var place = double.IsNaN(at) ? Place(joints[0]) : Place(at);
		for (var i = 1; i < joints.Count; i++)
		{
			var (from, to) = (Place(joints[i - 1]), Place(joints[i]));
			if (from == to || (!isWhole && joints[i - 1] != at && joints[i] != at))
			{
				continue;
			}

			parts.Add(to <= place ? (to, from, place - to) : (from, to, Math.Max(0, from - place)));
		}

		parts.Sort(static (a, b) => a.Distance != b.Distance ? a.Distance.CompareTo(b.Distance) : a.From != b.From ? a.From.CompareTo(b.From) : a.To.CompareTo(b.To));
		foreach (var (from, to, _) in parts)
		{
			walk.Add(new Walked(At(from, lane.Line), At(to, lane.Line), room));
		}
	}

	private static FigureTerm? OnlyTarget(FigureNet net)
	{
		FigureTerm? target = null;
		foreach (var term in net.Terms)
		{
			if (!term.IsSource)
			{
				if (target is not null)
				{
					return null;
				}

				target = term;
			}
		}

		return target;
	}

	/// <summary>The lane of the net that a port of the term stands at, with the port.</summary>
	private static Lane? PortOf(Wire wire, FigureTerm term, out Port port)
	{
		foreach (var lane in new[] { wire.Home, wire.Far })
		{
			foreach (var candidate in lane?.Ports ?? [])
			{
				if (ReferenceEquals(candidate.Term, term) || ReferenceEquals(candidate.OtherTerm, term))
				{
					port = candidate;
					return lane;
				}
			}
		}

		port = null!;
		return null;
	}

	/// <summary>
	/// Makes room for a text that found no place: first beside the block where its line starts, then before the start or
	/// after the end of the path for a line near it, and then at each side of the lane, which a straight line gets for it. Returns false when the
	/// text has had all of them.
	/// </summary>
	private bool Widen(Text text)
	{
		var (width, height) = (ChipWidth(text.Wraps[0], text.SignRoom), text.Wraps[0].Height + (2 * ChipPaddingY));
		var size = FigureCards.Up((_turned ? height : width) + BlockGap + LineGap + Clearance, Grid);
		var wire = text.Wire;
		var term = text.Source.Term ?? OnlyTarget(wire.Net);

		// Another text of this round may have made the room already, so it is held to what was drawn.
		while (text.Widened < 5 && wire.Between is null)
		{
			text.Widened++;
			if (text.Widened == 1)
			{
				if (term is { Part: FigurePart.Row })
				{
					var room = FigureCards.Up(height + BlockGap + Clearance, Grid);
					if (wire.RowRoom < room)
					{
						_rowRoom = Math.Max(_rowRoom, room);
						return true;
					}
				}
				else if (term is not null && PortOf(wire, term, out _) is { } lane)
				{
					var channel = lane.Channel;
					var needed = size + (term.HasArrow ? ArrowLength : 0);
					var isAfter = IsAfter(channel, term);
					if ((isAfter ? channel.Measured.After : channel.Measured.Before) < needed)
					{
						(channel.RoomBefore, channel.RoomAfter) = isAfter
							? (channel.RoomBefore, Math.Max(channel.RoomAfter, needed))
							: (Math.Max(channel.RoomBefore, needed), channel.RoomAfter);
						return true;
					}
				}
			}
			else if (text.Widened == 2)
			{
				if (term is not null && PortOf(wire, term, out var port) is not null)
				{
					var length = (_turned ? width : height) + LineGap;
					var (before, after) = (length - _start - port.At, _start + port.At + length - _end - wire.EndRoom);
					if (after > 0 && (before <= 0 || text.IsLastOfSeveral != _turned))
					{
						_endRoom = Math.Max(_endRoom, wire.EndRoom + FigureCards.Up(after, Grid));
						return true;
					}

					if (before > 0)
					{
						_startRoom = Math.Max(_startRoom, wire.StartRoom + FigureCards.Up(before, Grid));
						return true;
					}
				}
			}
			else if (text.Widened == 3)
			{
				if (wire.Home is { HasPlace: false } straight)
				{
					Bend(straight);
					return true;
				}
			}
			else if (wire.Home is { HasPlace: true } home)
			{
				if (text.Widened == 4 && home.RoomAfter < size)
				{
					home.RoomAfter = size;
					return true;
				}

				if (text.Widened == 5 && home.RoomBefore < size)
				{
					home.RoomBefore = size;
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>Gives a straight line between two blocks a lane, because other lines are too near to it for its text.</summary>
	private void Bend(Lane lane)
	{
		_ = Part(lane.Ports[0]);
		foreach (var port in lane.Channel.Ports)
		{
			Want(port);
		}

		SettlePorts(lane.Channel);
		PlaceLanes(lane.Channel);
		OrderTexts();
	}

	private void Report(Text text)
	{
		var edge = text.Wire.Net.Edge;
		_context.Report(new MermaidDiagnostic(
			DiagnosticSeverity.Warning,
			$"The text of '{text.Source.Name}' is not drawn, because it has no place where it covers nothing: '{text.Source.Text}'. Write fewer words, or join edges that say the same.",
			edge.Line,
			edge.Column)
		{
			Code = FigureProblems.NoRoomForText,
		});
	}

	/// <summary>A text of a net with what it was tried with.</summary>
	private sealed class Text(Wire wire, FigureNetText source, List<FigureLines> wraps, double signRoom)
	{
		/// <summary>The room before the text for the sign of the edge's kind.</summary>
		public double SignRoom { get; } = signRoom;

		public Wire Wire { get; } = wire;

		public FigureNetText Source { get; } = source;

		public List<FigureLines> Wraps { get; } = wraps;

		/// <summary>The places that were widened for it.</summary>
		public int Widened { get; set; }

		/// <summary>
		/// Whether its line is the last of several at its block, or the first for a path to the right. The text then stands
		/// under the line, or at its left, where no other line of the block is.
		/// </summary>
		public bool IsLastOfSeveral { get; set; }
	}

	/// <summary>A straight part of a line that a text may stand beside.</summary>
	/// <param name="room">The channel that the text stays in, or <c>null</c> for anywhere.</param>
	private sealed class Walked(FigurePoint from, FigurePoint to, FigureBox? room)
	{
		public FigurePoint From { get; } = from;

		public FigurePoint To { get; } = to;

		public FigureBox? Room { get; } = room;
	}

	/// <summary>The boxes of a picture that a text may not cover, by the strip of the picture they stand in.</summary>
	private sealed class Space(double width, double height)
	{
		private const double Strip = 64;

		private readonly Dictionary<int, List<FigureBox>> _strips = [];

		public void Add(FigureBox box)
		{
			for (var strip = StripOf(box.Y); strip <= StripOf(box.Bottom); strip++)
			{
				if (!_strips.TryGetValue(strip, out var boxes))
				{
					_strips[strip] = boxes = [];
				}

				boxes.Add(box);
			}
		}

		public void Add(FigureStroke line)
		{
			var points = line.Points;
			for (var i = 1; i < points.Count; i++)
			{
				var (from, to) = (points[i - 1], points[i]);
				Add(new FigureBox(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y), Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y)));
			}

			if (line.HasArrowAtStart)
			{
				AddArrow(points[0], points[1]);
			}

			if (line.HasArrowAtEnd)
			{
				AddArrow(points[^1], points[^2]);
			}
		}

		/// <summary>Whether the box is in the picture and nothing stands in it or nearer than <see cref="Clearance"/>.</summary>
		public bool IsFree(FigureBox box)
		{
			if (box.X < 0 || box.Y < 0 || box.Right > width || box.Bottom > height)
			{
				return false;
			}

			for (var strip = StripOf(box.Y - Clearance); strip <= StripOf(box.Bottom + Clearance); strip++)
			{
				foreach (var other in _strips.GetValueOrDefault(strip) ?? [])
				{
					if (other.X < box.Right + Clearance && other.Right > box.X - Clearance && other.Y < box.Bottom + Clearance && other.Bottom > box.Y - Clearance)
					{
						return false;
					}
				}
			}

			return true;
		}

		private static int StripOf(double y) => (int)Math.Floor(y / Strip);

		private void AddArrow(FigurePoint tip, FigurePoint from)
		{
			var (x, y) = (Math.Sign(from.X - tip.X) * ArrowLength, Math.Sign(from.Y - tip.Y) * ArrowLength);
			Add(x == 0
				? new FigureBox(tip.X - ArrowHalf, Math.Min(tip.Y, tip.Y + y), 2 * ArrowHalf, ArrowLength)
				: new FigureBox(Math.Min(tip.X, tip.X + x), tip.Y - ArrowHalf, ArrowLength, 2 * ArrowHalf));
		}
	}
}
