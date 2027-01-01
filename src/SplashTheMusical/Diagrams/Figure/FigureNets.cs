namespace SplashTheMusical.Diagrams.Figure;

/// <summary>Where a <see cref="FigureTerm"/> stands.</summary>
internal enum FigurePart
{
	Row,
	Path,
	Point,
	Left,
	Right,

	/// <summary>The sentence of a stub whose target is no block of a side. It stands in the column of the edge's side.</summary>
	Sentence,
}

/// <summary>The room a net's line runs in. Left and right are above and below for a path to the right.</summary>
internal enum FigureChannel
{
	/// <summary>Outside the blocks at the left.</summary>
	LeftOutside,

	/// <summary>Between the blocks at the left and the path.</summary>
	Left,

	/// <summary>Between the path and the blocks at the right.</summary>
	Right,

	/// <summary>Outside the blocks at the right.</summary>
	RightOutside,

	/// <summary>Under the row, for a net of the row's blocks alone.</summary>
	UnderRow,
}

/// <summary>A place where a net's line starts or ends.</summary>
/// <param name="index">The index of the block in its part, of the hop or of the stub.</param>
/// <param name="block">The block, or <c>null</c> for a point and a sentence.</param>
internal sealed class FigureTerm(FigurePart part, int index, FigureBlock? block, bool isSource, bool hasArrow)
{
	public FigurePart Part { get; } = part;

	public int Index { get; set; } = index;

	public FigureBlock? Block { get; } = block;

	public bool IsSource { get; } = isSource;

	public bool HasArrow { get; } = hasArrow;
}

/// <summary>A text of a net.</summary>
/// <param name="term">The term the text stands at, or <c>null</c> for the text of a line that several sources share.</param>
/// <param name="isWhole">Whether the text is the whole net's, so it may stand at any part of the line, and not one term's alone.</param>
/// <param name="name">The edge as a message names it.</param>
internal sealed class FigureNetText(FigureTerm? term, bool isWhole, string text, string name)
{
	public FigureTerm? Term { get; } = term;

	public bool IsWhole { get; } = isWhole;

	public string Text { get; } = text;

	public string Name { get; } = name;
}

/// <summary>The terms that one line joins: a stop of a chain with the next one, or a whole join.</summary>
internal sealed class FigureNet(FigureEdge edge, FigureEnd? stubTarget = null)
{
	public FigureEdge Edge { get; } = edge;

	/// <summary>The target of a stub, whose sentence is the one source, or <c>null</c>.</summary>
	public FigureEnd? StubTarget { get; } = stubTarget;

	public List<FigureTerm> Terms { get; } = [];

	public List<FigureNetText> Texts { get; } = [];

	public FigureChannel Channel { get; set; }

	public int Count(bool sources)
	{
		var count = 0;
		foreach (var term in Terms)
		{
			count += term.IsSource == sources ? 1 : 0;
		}

		return count;
	}
}

/// <summary>
/// The nets of a figure's edges, each with the channel its line runs in, and what the blocks and the points need for the
/// lines that meet them.
/// </summary>
/// <remarks>
/// A net of one column runs outside it. Any other net that touches one column runs between that column and the path. A net
/// that touches both columns, or none, runs at the side its edge stands under.
/// </remarks>
internal sealed class FigureNets
{
	/// <summary>The length a face has for each line that meets it.</summary>
	private const double PortRoom = 16;

	/// <summary>
	/// What a line with a text needs more beside a path that runs down. The texts of the first and the last line of a face
	/// stand over and under it, and those between them stand between two lines.
	/// </summary>
	private const double TextRoom = 12;

	/// <summary>The same for a point, whose lines stand nearer to each other.</summary>
	private const double PointRoom = 8;

	private const int Channels = 5;

	private readonly Dictionary<string, FigureTerm> _places = new(StringComparer.Ordinal);
	private readonly Dictionary<string, int> _points = new(StringComparer.Ordinal);
	private readonly HashSet<FigureBlock> _stubbed = [];

	/// <summary>The lines that meet each block in each channel, and then those with a text there.</summary>
	private readonly Dictionary<FigureBlock, int[]> _faces = [];
	private readonly Dictionary<int, int[]> _pointFaces = [];
	private readonly bool _turned;

	public FigureNets(FigureDocument document, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(document);
		_turned = document.Direction == FigureDirection.Right;
		AddPlaces(FigurePart.Row, document.Row?.Blocks);
		AddPlaces(FigurePart.Path, document.Path?.Blocks);
		AddPlaces(FigurePart.Left, document.Left?.Blocks);
		AddPlaces(FigurePart.Right, document.Right?.Blocks);
		var hops = document.Path?.Hops ?? [];
		for (var i = 0; i < hops.Count; i++)
		{
			if (hops[i].Point is { } point)
			{
				_ = _points.TryAdd(point, i);
			}
		}

		Read(document.Left, FigureChannel.Left, checkpoint);
		Read(document.Right, FigureChannel.Right, checkpoint);
		foreach (var net in Nets)
		{
			net.Channel = ChannelOf(net);
			Count(net);
		}
	}

	public List<FigureNet> Nets { get; } = [];

	/// <summary>Whether a line starts or ends at a block of the row.</summary>
	public bool TouchesRow { get; private set; }

	/// <summary>Whether a line, other than the dashed one of a stub over it, starts or ends at the block.</summary>
	public bool Touches(FigureBlock block) => _faces.ContainsKey(block);

	/// <summary>Whether a line meets the point of the hop at the left, or else at the right.</summary>
	public bool TouchesPoint(int hop, FigureChannel channel) => _pointFaces.TryGetValue(hop, out var faces) && faces[(int)channel] > 0;

	/// <summary>The least length along the path at which the lines that meet the block stand apart.</summary>
	public double LengthOf(FigureBlock block)
	{
		if (!_faces.TryGetValue(block, out var faces))
		{
			return 0;
		}

		var longest = 0.0;
		for (var i = 0; i < Channels; i++)
		{
			longest = Math.Max(longest, ((faces[i] + 1) * PortRoom) + (_turned ? 0 : Math.Max(0, faces[Channels + i] - 2) * TextRoom));
		}

		return FigureCards.Up(longest);
	}

	/// <summary>The size of a point's diamond at which the lines that meet it stand apart.</summary>
	public double SizeOf(int hop, double least) => _pointFaces.TryGetValue(hop, out var faces) && Most(faces) > 2 ? Math.Max(least, (Most(faces) + 1) * PointRoom) : least;

	private static int Most(int[] faces)
	{
		var most = 0;
		for (var i = 0; i < Channels; i++)
		{
			most = Math.Max(most, faces[i]);
		}

		return most;
	}

	private void AddPlaces(FigurePart part, List<FigureBlock>? blocks)
	{
		for (var i = 0; i < (blocks?.Count ?? 0); i++)
		{
			foreach (var name in blocks![i].Names)
			{
				_ = _places.TryAdd(name.Text, new FigureTerm(part, i, blocks[i], false, false));
			}
		}
	}

	private void Read(FigureSide? side, FigureChannel channel, Checkpoint checkpoint)
	{
		foreach (var edge in side?.Edges ?? [])
		{
			checkpoint.Check();
			if (edge is FigureJoin join)
			{
				ReadJoin(join, channel);
			}
			else
			{
				ReadChain((FigureChain)edge, channel);
			}
		}
	}

	private void ReadChain(FigureChain chain, FigureChannel channel)
	{
		for (var i = 1; i < chain.Stops.Count; i++)
		{
			var (from, to) = (chain.Stops[i - 1], chain.Stops[i]);
			if (FigurePulls.IsStub(from, to))
			{
				foreach (var target in to.Ends)
				{
					if (Find(target) is not { } place)
					{
						continue;
					}

					if (place.Part is FigurePart.Left or FigurePart.Right)
					{
						_ = _stubbed.Add(place.Block!);
						continue;
					}

					var stub = new FigureNet(chain, target) { Channel = channel };
					stub.Terms.Add(new FigureTerm(FigurePart.Sentence, 0, null, isSource: true, hasArrow: false));
					stub.Terms.Add(new FigureTerm(place.Part, place.Index, place.Block, isSource: false, hasArrow: true));
					Nets.Add(stub);
				}

				continue;
			}

			var net = new FigureNet(chain) { Channel = channel };
			foreach (var end in from.Ends)
			{
				_ = Add(net, end, isSource: true, to.Both);
			}

			foreach (var end in to.Ends)
			{
				_ = Add(net, end, isSource: false, hasArrow: true);
			}

			var name = $"{Names(from.Ends)} {(to.Both ? "<->" : "->")} {Names(to.Ends)}";
			AddText(net, net.Count(sources: true) == 1 ? net.Terms[0] : null, isWhole: true, chain.Text, name);
			AddNet(net);
		}
	}

	private void ReadJoin(FigureJoin join, FigureChannel channel)
	{
		var net = new FigureNet(join) { Channel = channel };
		var target = join.Target is { } end ? Names([end]) : "";
		foreach (var member in join.Members)
		{
			if (Add(net, member.End, isSource: true, hasArrow: false) is { } term)
			{
				AddText(net, term, isWhole: false, member.Text, $"{Names([member.End])} -> {target}");
			}
		}

		if (join.Target is not null && Add(net, join.Target, isSource: false, hasArrow: true) is { } into)
		{
			// An edge that leaves the line for another target takes a part of it, and with one source no part is shared.
			var isWhole = join.Leaving.Count == 0 && net.Count(sources: true) > 1;
			AddText(net, isWhole ? null : into, isWhole, join.Text, $"join -> {target}");
		}

		foreach (var leaving in join.Leaving)
		{
			if (Add(net, leaving.End, isSource: false, hasArrow: true) is { } term)
			{
				AddText(net, term, isWhole: false, leaving.Text, $"join -> {Names([leaving.End])}");
			}
		}

		AddNet(net);
	}

	private void AddNet(FigureNet net)
	{
		if (net.Count(sources: true) > 0 && net.Count(sources: false) > 0)
		{
			Nets.Add(net);
		}
	}

	private static void AddText(FigureNet net, FigureTerm? term, bool isWhole, string? text, string name)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			net.Texts.Add(new FigureNetText(term, isWhole, text, name));
		}
	}

	private static string Names(List<FigureEnd> ends)
	{
		var names = "";
		foreach (var end in ends)
		{
			var name = string.Join(" + ", end.Names);
			names += (names.Length > 0 ? ", " : "") + (end.Kind == FigureEndKind.Point ? $"({name})" : name);
		}

		return names;
	}

	/// <summary>The place an end names, or <c>null</c> for <c>any</c> and for a name the figure does not have.</summary>
	private FigureTerm? Find(FigureEnd end)
	{
		if (end.Kind == FigureEndKind.Any || end.Names.Count == 0)
		{
			return null;
		}

		return end.Kind == FigureEndKind.Block ? _places.GetValueOrDefault(end.Names[0])
			: _points.TryGetValue(end.Names[0], out var hop) ? new FigureTerm(FigurePart.Point, hop, null, false, false)
			: null;
	}

	/// <summary>Adds a term for the end, unless the net has one there that starts or ends as it does.</summary>
	private FigureTerm? Add(FigureNet net, FigureEnd end, bool isSource, bool hasArrow)
	{
		if (Find(end) is not { } place)
		{
			return null;
		}

		foreach (var other in net.Terms)
		{
			if (other.IsSource == isSource && other.Part == place.Part && other.Index == place.Index)
			{
				return other;
			}
		}

		var term = new FigureTerm(place.Part, place.Index, place.Block, isSource, hasArrow);
		net.Terms.Add(term);
		return term;
	}

	private FigureChannel ChannelOf(FigureNet net)
	{
		var (left, right, others, row, stubbed) = (0, 0, 0, 0, false);
		foreach (var term in net.Terms)
		{
			left += term.Part == FigurePart.Left ? 1 : 0;
			right += term.Part == FigurePart.Right ? 1 : 0;
			row += term.Part == FigurePart.Row ? 1 : 0;
			others += term.Part is FigurePart.Path or FigurePart.Point or FigurePart.Sentence ? 1 : 0;
			stubbed |= term.Block is { } block && _stubbed.Contains(block);
		}

		TouchesRow |= row > 0;
		if (row == net.Terms.Count)
		{
			return FigureChannel.UnderRow;
		}

		if (left > 0 == right > 0)
		{
			return net.Channel;
		}

		// The sentence of a stub stands outside its block beside a path to the right, where the line would run.
		var outside = row + others == 0 && !(_turned && stubbed);
		return left > 0 ? outside ? FigureChannel.LeftOutside : FigureChannel.Left : outside ? FigureChannel.RightOutside : FigureChannel.Right;
	}

	/// <summary>Counts the net's lines at each face they meet.</summary>
	private void Count(FigureNet net)
	{
		foreach (var term in net.Terms)
		{
			var channel = term.Part == FigurePart.Left && net.Channel == FigureChannel.Right ? FigureChannel.Left
				: term.Part == FigurePart.Right && net.Channel == FigureChannel.Left ? FigureChannel.Right
				: net.Channel;
			int[]? faces = null;
			if (term.Block is { } block && !_faces.TryGetValue(block, out faces))
			{
				_faces[block] = faces = new int[2 * Channels];
			}
			else if (term.Part == FigurePart.Point && !_pointFaces.TryGetValue(term.Index, out faces))
			{
				_pointFaces[term.Index] = faces = new int[2 * Channels];
			}

			if (faces is not null)
			{
				faces[(int)channel]++;
				foreach (var text in net.Texts)
				{
					faces[Channels + (int)channel] += ReferenceEquals(text.Term, term) ? 1 : 0;
				}
			}
		}
	}
}
