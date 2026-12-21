namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// What a caller that lays out one level of a diagram at a time asks of the layered path beside the graph: nodes held
/// in the first or last rank, nodes whose ports are given, and nodes held to a place across their rank. A layout with
/// holds takes the layered path even for a forest of rooted trees, and its graph has no group.
/// </summary>
/// <remarks>
/// The holds are an object of their own, and not arrays of <see cref="DreadInput"/>, so a layout without them
/// allocates nothing for them. <see cref="DreadLayout.Run"/> keeps them in the scratch for the stages that read them:
/// <see cref="DreadRanks"/> the pins, <see cref="DreadOrder"/> and <see cref="DreadCost"/> the places,
/// <see cref="DreadPorts"/> the given ports and the pins, and <see cref="DreadCross"/> the pins. All of it is our own.
/// </remarks>
internal sealed class DreadHolds
{
	/// <summary>The value of <see cref="NodePin"/> for a node of the first rank.</summary>
	public const int PinFirst = 1;

	/// <summary>The value of <see cref="NodePin"/> for a node of the last rank.</summary>
	public const int PinLast = 2;

	/// <summary>
	/// The value of <see cref="NodePlace"/>, <see cref="EdgeSourcePort"/> and <see cref="EdgeTargetPort"/> for a place
	/// the engine picks, which is not a number.
	/// </summary>
	public const double Free = double.NaN;

	/// <summary>
	/// <see cref="PinFirst"/> for each node that is held in the first rank, <see cref="PinLast"/> for each that is held in
	/// the last, and 0 for the others, or null when no node is pinned. The pinned nodes of a side have their rank to
	/// themselves, stand a pitch apart, and take ports a pitch apart with no room beyond them, so a pinned node is where
	/// the lines of one connection cross the frame around the graph. No edge enters a node pinned first and none leaves
	/// a node pinned last.
	/// </summary>
	public int[]? NodePin { get; set; }

	/// <summary>
	/// Whether each node keeps its size and takes the places of <see cref="EdgeSourcePort"/> and
	/// <see cref="EdgeTargetPort"/> for the ends of its edges, or null when no node does.
	/// </summary>
	public bool[]? NodePortsGiven { get; set; }

	/// <summary>
	/// Where each edge leaves its source across the rank, from the node's centre, or <see cref="Free"/> for a place the
	/// engine picks, or null. It is read only for a source of <see cref="NodePortsGiven"/>.
	/// </summary>
	public double[]? EdgeSourcePort { get; set; }

	/// <summary>Where each edge enters its target across the rank, from the node's centre, as <see cref="EdgeSourcePort"/> is.</summary>
	public double[]? EdgeTargetPort { get; set; }

	/// <summary>
	/// The place across its rank each node is held to, from 0 for the first of the rank to 1 for the last, or
	/// <see cref="Free"/> for a node the order search places freely, or null. Each place a node sits from its held place
	/// costs <see cref="PlaceWeight"/> crossings.
	/// </summary>
	public double[]? NodePlace { get; set; }

	/// <summary>The cost, in crossings, of one place between a node and the place <see cref="NodePlace"/> holds it to.</summary>
	public double PlaceWeight { get; set; }

	/// <summary>
	/// Throws <see cref="ArgumentException"/>, naming the first fault, when the holds do not fit
	/// <paramref name="input"/>: the graph has a group, an array is not one for each node or edge, a pin is not one of
	/// its values, the weight is negative or not finite, or an edge enters a node pinned first or leaves one pinned last.
	/// </summary>
	public void Validate(DreadInput input)
	{
		if (input.GroupCount > 0)
		{
			throw new ArgumentException("A graph with holds has a group.");
		}

		if ((NodePin is not null && NodePin.Length != input.NodeCount) || (NodePortsGiven is not null && NodePortsGiven.Length != input.NodeCount)
			|| (NodePlace is not null && NodePlace.Length != input.NodeCount))
		{
			throw new ArgumentException("The pins, the given ports or the held places are not one for each node.");
		}

		if ((EdgeSourcePort is not null && EdgeSourcePort.Length != input.EdgeCount) || (EdgeTargetPort is not null && EdgeTargetPort.Length != input.EdgeCount))
		{
			throw new ArgumentException("The given ports are not one for each edge.");
		}

		if (!(PlaceWeight >= 0) || !double.IsFinite(PlaceWeight))
		{
			throw new ArgumentException("The weight of a held place is negative or not finite.");
		}

		if (NodePin is null)
		{
			return;
		}

		for (var v = 0; v < input.NodeCount; v++)
		{
			if (NodePin[v] < 0 || NodePin[v] > PinLast)
			{
				throw new ArgumentException($"Node {v} has a pin that is not 0, PinFirst or PinLast.");
			}
		}

		for (var e = 0; e < input.EdgeCount; e++)
		{
			if ((input.EdgeTarget[e] >= 0 && NodePin[input.EdgeTarget[e]] == PinFirst) || (input.EdgeSource[e] >= 0 && NodePin[input.EdgeSource[e]] == PinLast))
			{
				throw new ArgumentException($"Edge {e} enters a node pinned first or leaves a node pinned last.");
			}
		}
	}
}
