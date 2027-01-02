namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>What takes up room in a column: the bar of a node with its name, or the lane of a flow that goes through.</summary>
/// <param name="node">The index of the node, or -1 for a lane.</param>
/// <param name="weight">The value of the node or the flow, as a part of the largest flow's.</param>
/// <param name="rank">The place in the order of the source: the index of the node, or of the node a lane comes from.</param>
internal sealed class SankeyPlace(int node, int column, double weight, int rank)
{
	public int Node { get; } = node;

	public bool IsLane => Node < 0;

	public int Column { get; } = column;

	public double Weight { get; } = weight;

	public int Rank { get; } = rank;

	/// <summary>The room over the bar, which a name there takes.</summary>
	public double Above { get; set; }

	/// <summary>The least height of the bar's room, which a name beside the bar takes.</summary>
	public double Least { get; set; }

	/// <summary>The height of the bar or the lane.</summary>
	public double Height { get; set; }

	/// <summary>The room under it.</summary>
	public double Gap { get; set; }

	/// <summary>The top of its room.</summary>
	public double Y { get; set; }

	/// <summary>The number of places over it in its column.</summary>
	public int Order { get; set; }

	/// <summary>Where <see cref="SankeyLanes"/> wants the top of its room, before it makes room for the others.</summary>
	public double Wanted { get; set; }

	/// <summary>How strongly it is wanted there.</summary>
	public double Pull { get; set; }

	public List<SankeySegment> In { get; } = [];

	public List<SankeySegment> Out { get; } = [];

	/// <summary>The height of its room.</summary>
	public double Slot => Above + Math.Max(Least, Height) + Gap;

	/// <summary>How far the bar is under the top of the room.</summary>
	public double Inset => Above + ((Math.Max(Least, Height) - Height) / 2);

	public double BarTop => Y + Inset;

	public double Middle => BarTop + (Height / 2);
}

/// <summary>The part of a flow between two columns that follow each other.</summary>
internal sealed class SankeySegment(SankeyPlace from, SankeyPlace to, int link, double weight)
{
	public SankeyPlace From { get; } = from;

	public SankeyPlace To { get; } = to;

	public int Link { get; } = link;

	public double Weight { get; } = weight;

	public double Width { get; set; }

	/// <summary>How far it starts under the top of the bar it leaves.</summary>
	public double FromOffset { get; set; }

	/// <summary>How far it ends under the top of the bar it goes to.</summary>
	public double ToOffset { get; set; }
}

/// <summary>
/// Orders the places of each column so that the flows cross each other as little as it finds, and then stands them so that the
/// flows are as level as the order leaves them.
/// </summary>
/// <remarks>
/// The order comes from sweeps to the right and back, which move each place to the weighted middle of its neighbours in the
/// column before. They start once from the order of the source and once from the largest to the smallest, and the order with
/// the least crossing is kept. Then two places beside each other change as long as that leaves less crossing. Every tie goes
/// to the order the places have, so the result is the same on every run.
/// </remarks>
/// <param name="height">The height of every column, which each of them fits.</param>
internal sealed class SankeyLanes(List<List<SankeyPlace>> columns, double height, Checkpoint checkpoint)
{
	private const int MostSweeps = 60;
	private const int LeastSweeps = 3;

	/// <summary>The work of all sweeps, in pairs of flows they compare, which bounds the time of a large sankey.</summary>
	private const double MostWork = 60_000_000;

	/// <summary>What a place costs in a sweep, in pairs of flows.</summary>
	private const double PlaceWork = 40;
	private const int MostSwapRounds = 20;
	private const int LevelRounds = 40;

	/// <summary>What a flow of no value still counts, so that it follows its neighbours too.</summary>
	private const double LeastWeight = 1e-6;

	/// <summary>What a crossing of two flows costs besides the width of the thinner one.</summary>
	private const double CrossingCost = 1;

	public void Run()
	{
		var sweeps = Sweeps();
		var best = double.PositiveInfinity;
		var bestColumns = new List<List<SankeyPlace>>();
		var bestTops = new List<double[]>();
		for (var start = 0; start < 2 && best > 0; start++)
		{
			Start(start == 1);
			var damping = 1.0;
			for (var i = 0; i < sweeps && best > 0; i++)
			{
				Sweep(true, damping);
				Keep();
				Sweep(false, damping);
				Keep();
				damping *= 0.98;
			}
		}

		for (var i = 0; i < columns.Count; i++)
		{
			columns[i] = bestColumns[i];
			Number(columns[i]);
			for (var k = 0; k < columns[i].Count; k++)
			{
				columns[i][k].Y = bestTops[i][k];
			}
		}

		Swap();
		PlaceFlows();
		Level();

		void Keep()
		{
			var cost = Crossing();
			if (cost >= best)
			{
				return;
			}

			best = cost;
			bestColumns.Clear();
			bestTops.Clear();
			foreach (var column in columns)
			{
				bestColumns.Add([.. column]);
				var tops = new double[column.Count];
				for (var i = 0; i < tops.Length; i++)
				{
					tops[i] = column[i].Y;
				}

				bestTops.Add(tops);
			}
		}
	}

	private int Sweeps()
	{
		var work = 1.0;
		foreach (var column in columns)
		{
			var flows = 0.0;
			foreach (var place in column)
			{
				flows += place.Out.Count;
			}

			work += (flows * flows / 2) + (column.Count * PlaceWork);
		}

		return (int)Math.Clamp(MostWork / (4 * work), LeastSweeps, MostSweeps);
	}

	private void Start(bool byWeight)
	{
		foreach (var column in columns)
		{
			column.Sort((a, b) =>
			{
				var order = byWeight ? b.Weight.CompareTo(a.Weight) : 0;
				order = order != 0 ? order : a.Rank.CompareTo(b.Rank);
				order = order != 0 ? order : a.IsLane.CompareTo(b.IsLane);
				return order != 0 || a.Out.Count == 0 || b.Out.Count == 0 ? order : a.Out[0].Link.CompareTo(b.Out[0].Link);
			});
			Number(column);
			var top = 0.0;
			foreach (var place in column)
			{
				place.Y = top;
				top += place.Slot;
			}
		}
	}

	private static void Number(List<SankeyPlace> column)
	{
		for (var i = 0; i < column.Count; i++)
		{
			column[i].Order = i;
		}
	}

	private void Sweep(bool toRight, double damping)
	{
		for (var i = 1; i < columns.Count; i++)
		{
			checkpoint.Check();
			var column = columns[toRight ? i : columns.Count - 1 - i];
			foreach (var place in column)
			{
				var (sum, weight) = (0.0, 0.0);
				foreach (var segment in toRight ? place.In : place.Out)
				{
					var pull = segment.Weight + LeastWeight;
					sum += pull * (toRight ? segment.From : segment.To).Middle;
					weight += pull;
				}

				place.Pull = place.Weight + LeastWeight;
				place.Wanted = weight > 0 ? place.Y + (((sum / weight) - place.Middle) * damping) : place.Y;
			}

			// An eighth of a pixel is no difference, so places with equal neighbours keep the order they have.
			column.Sort((a, b) =>
			{
				var order = Step(a).CompareTo(Step(b));
				return order != 0 ? order : a.Order.CompareTo(b.Order);
			});
			Number(column);
			Settle(column);
		}

		static double Step(SankeyPlace place) => Math.Floor(((place.Wanted + (place.Slot / 2)) * 8) + 0.3);
	}

	/// <summary>
	/// Gives each place of a column the top nearest to the one it wants, so that no two share room and none leaves the column.
	/// Places that want the same room stand together around the weighted middle of what they want.
	/// </summary>
	private void Settle(List<SankeyPlace> column)
	{
		// Each group stands together. Its top is what its places want without the ones over them.
		var tops = new double[column.Count];
		var pulls = new double[column.Count];
		var ends = new int[column.Count];
		var groups = 0;
		var above = 0.0;
		for (var i = 0; i < column.Count; i++)
		{
			tops[groups] = column[i].Wanted - above;
			pulls[groups] = column[i].Pull;
			ends[groups] = i + 1;
			groups++;
			above += column[i].Slot;
			while (groups > 1 && tops[groups - 2] >= tops[groups - 1])
			{
				var pull = pulls[groups - 2] + pulls[groups - 1];
				tops[groups - 2] = ((tops[groups - 2] * pulls[groups - 2]) + (tops[groups - 1] * pulls[groups - 1])) / pull;
				pulls[groups - 2] = pull;
				ends[groups - 2] = ends[groups - 1];
				groups--;
			}
		}

		var free = Math.Max(0, height - above);
		var at = 0;
		above = 0;
		for (var group = 0; group < groups; group++)
		{
			for (; at < ends[group]; at++)
			{
				column[at].Y = above + Math.Clamp(tops[group], 0, free);
				above += column[at].Slot;
			}
		}
	}

	/// <summary>What the crossings of the flows cost.</summary>
	private double Crossing()
	{
		var cost = 0.0;
		foreach (var column in columns)
		{
			var count = 0;
			foreach (var place in column)
			{
				count += place.Out.Count;
			}

			// The flows by the order of their starts. The arrays keep the comparison of every pair fast.
			var ends = new int[count];
			var widths = new double[count];
			var at = 0;
			foreach (var place in column)
			{
				checkpoint.Check();
				var before = at;
				foreach (var segment in place.Out)
				{
					var (end, width) = (segment.To.Order, segment.Width);
					for (var i = 0; i < before; i++)
					{
						if (ends[i] > end)
						{
							cost += Math.Min(widths[i], width) + CrossingCost;
						}
					}

					ends[at] = end;
					widths[at] = width;
					at++;
				}
			}
		}

		return cost;
	}

	/// <summary>Changes two places beside each other where that leaves less crossing, until no pair is left.</summary>
	private void Swap()
	{
		var changed = true;
		for (var round = 0; round < MostSwapRounds && changed; round++)
		{
			changed = false;
			foreach (var column in columns)
			{
				for (var i = 1; i < column.Count; i++)
				{
					checkpoint.Check();
					var (upper, lower) = (column[i - 1], column[i]);
					if (Crossing(lower, upper) < Crossing(upper, lower) - 1e-9)
					{
						(column[i - 1], column[i]) = (lower, upper);
						(upper.Order, lower.Order) = (i, i - 1);
						(upper.Y, lower.Y) = (lower.Y, upper.Y);
						changed = true;
					}
				}
			}
		}
	}

	/// <summary>What the flows of two places beside each other cost, with <paramref name="upper"/> over the other one.</summary>
	private static double Crossing(SankeyPlace upper, SankeyPlace lower)
	{
		var cost = 0.0;
		foreach (var a in upper.In)
		{
			foreach (var b in lower.In)
			{
				cost += b.From.Order < a.From.Order ? Math.Min(a.Width, b.Width) + CrossingCost : 0;
			}
		}

		foreach (var a in upper.Out)
		{
			foreach (var b in lower.Out)
			{
				cost += b.To.Order < a.To.Order ? Math.Min(a.Width, b.Width) + CrossingCost : 0;
			}
		}

		return cost;
	}

	/// <summary>Stands the flows of each bar in the order of their other ends, so that two of one bar never cross.</summary>
	private void PlaceFlows()
	{
		foreach (var column in columns)
		{
			foreach (var place in column)
			{
				checkpoint.Check();
				place.In.Sort((a, b) => a.From.Order != b.From.Order ? a.From.Order.CompareTo(b.From.Order) : a.Link.CompareTo(b.Link));
				place.Out.Sort((a, b) => a.To.Order != b.To.Order ? a.To.Order.CompareTo(b.To.Order) : a.Link.CompareTo(b.Link));
				var offset = 0.0;
				foreach (var segment in place.In)
				{
					segment.ToOffset = offset;
					offset += segment.Width;
				}

				offset = 0;
				foreach (var segment in place.Out)
				{
					segment.FromOffset = offset;
					offset += segment.Width;
				}
			}
		}
	}

	/// <summary>Moves the places without a change of their order, so that each flow ends near the height it starts at.</summary>
	private void Level()
	{
		for (var round = 0; round < LevelRounds; round++)
		{
			for (var i = 0; i < columns.Count; i++)
			{
				checkpoint.Check();
				var column = columns[round % 2 == 0 ? i : columns.Count - 1 - i];
				foreach (var place in column)
				{
					var (sum, weight) = (0.0, 0.0);
					foreach (var segment in place.In)
					{
						var pull = PullOf(segment);
						sum += pull * (segment.From.BarTop + segment.FromOffset - segment.ToOffset);
						weight += pull;
					}

					foreach (var segment in place.Out)
					{
						var pull = PullOf(segment);
						sum += pull * (segment.To.BarTop + segment.ToOffset - segment.FromOffset);
						weight += pull;
					}

					place.Wanted = (sum / weight) - place.Inset;
					place.Pull = weight;
				}

				Settle(column);
			}
		}

		// A thin flow counts too, and a lane counts more, because a long flow is easier to follow when it is straight.
		static double PullOf(SankeySegment segment) => (segment.Width + 4) * (segment.From.IsLane ? 2 : 1) * (segment.To.IsLane ? 2 : 1);
	}
}
