namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where each block of a side wants to stand along the path, and how hard, from the edges that touch it.
/// </summary>
/// <remarks>
/// A place on the path is a key: twice the index of a block, and one more for the point on the hop after it. An edge from
/// the path pulls with <see cref="FromPath"/> and one that only leads back with <see cref="ToPath"/>. A block that
/// several pull wants the place in the middle of them by their pull, which is the place of one of them, so that a
/// straight line can join the two. An edge that is a stub pulls nothing.
/// </remarks>
internal sealed class FigurePulls
{
	/// <summary>The pull of an edge that comes from the path.</summary>
	public const double FromPath = 10;

	/// <summary>The pull of an edge that only leads back to the path, and of a block that is joined to no block of the path.</summary>
	public const double ToPath = 1;

	/// <summary>The sources an edge may have as a line. With more it is a stub.</summary>
	public const int MostSources = 3;

	private readonly Dictionary<string, int> _keys = new(StringComparer.Ordinal);
	private readonly Dictionary<string, int> _points = new(StringComparer.Ordinal);
	private readonly Dictionary<string, FigureWish> _named = new(StringComparer.Ordinal);
	private readonly Dictionary<FigureBlock, FigureWish> _wishes = [];

	public FigurePulls(FigureDocument document, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(document);
		foreach (var block in document.Row?.Blocks ?? [])
		{
			AddKey(block, 0);
		}

		var path = document.Path ?? new FigurePath();
		for (var i = 0; i < path.Blocks.Count; i++)
		{
			AddKey(path.Blocks[i], 2 * i);
		}

		for (var i = 0; i < path.Hops.Count; i++)
		{
			if (path.Hops[i].Point is { } point)
			{
				_ = _points.TryAdd(point, (2 * i) + 1);
			}
		}

		var wishes = new List<FigureWish>();
		AddBlocks(document.Left, wishes);
		AddBlocks(document.Right, wishes);
		Read(document.Left, checkpoint);
		Read(document.Right, checkpoint);
		foreach (var wish in wishes)
		{
			wish.Settle();
		}

		Follow(wishes, checkpoint);
	}

	/// <summary>Whether the edges from a stop to the next are one sentence and a dashed line.</summary>
	public static bool IsStub(FigureStop from, FigureStop to)
	{
		ArgumentNullException.ThrowIfNull(from);
		ArgumentNullException.ThrowIfNull(to);
		return (from.Ends.Count > MostSources && !to.Both) || (from.Ends.Count > 0 && from.Ends[0].Kind == FigureEndKind.Any);
	}

	/// <summary>The key of the place an end has on the path, or <c>null</c> for a block of a side. A block of the row has the first.</summary>
	public int? KeyOf(FigureEnd end)
	{
		ArgumentNullException.ThrowIfNull(end);
		return end.Kind == FigureEndKind.Any || end.Names.Count == 0 ? null
			: (end.Kind == FigureEndKind.Point ? _points : _keys).TryGetValue(end.Names[0], out var key) ? key : null;
	}

	/// <summary>The key a block of a side wants to stand beside, or <c>null</c> for one that no edge places.</summary>
	public int? WishOf(FigureBlock block) => _wishes[block].Key;

	public double WeightOf(FigureBlock block) => _wishes[block].Weight;

	private void AddKey(FigureBlock block, int key)
	{
		foreach (var name in block.Names)
		{
			_ = _keys.TryAdd(name.Text, key);
		}
	}

	private void AddBlocks(FigureSide? side, List<FigureWish> wishes)
	{
		foreach (var block in side?.Blocks ?? [])
		{
			var wish = new FigureWish();
			wishes.Add(wish);
			_wishes[block] = wish;
			foreach (var name in block.Names)
			{
				_ = _named.TryAdd(name.Text, wish);
			}
		}
	}

	private void Read(FigureSide? side, Checkpoint checkpoint)
	{
		foreach (var edge in side?.Edges ?? [])
		{
			checkpoint.Check();
			if (edge is FigureJoin join)
			{
				foreach (var member in join.Members)
				{
					if (join.Target is { } target)
					{
						Join(member.End, target, both: false);
					}

					foreach (var leaving in join.Leaving)
					{
						Join(member.End, leaving.End, both: false);
					}
				}

				continue;
			}

			var stops = ((FigureChain)edge).Stops;
			for (var i = 1; i < stops.Count; i++)
			{
				if (IsStub(stops[i - 1], stops[i]))
				{
					continue;
				}

				foreach (var from in stops[i - 1].Ends)
				{
					foreach (var to in stops[i].Ends)
					{
						Join(from, to, stops[i].Both);
					}
				}
			}
		}
	}

	private void Join(FigureEnd from, FigureEnd to, bool both)
	{
		var (source, target) = (SideOf(from), SideOf(to));
		if (source is not null && target is not null)
		{
			if (!ReferenceEquals(source, target))
			{
				source.To.Add(target);
				target.From.Add(source);
			}
		}
		else if (target is not null && KeyOf(from) is { } start)
		{
			target.Pulls.Add((start, FromPath));
		}
		else if (source is not null && KeyOf(to) is { } end)
		{
			source.Pulls.Add((end, both ? FromPath : ToPath));
		}
	}

	private FigureWish? SideOf(FigureEnd end) =>
		end.Kind == FigureEndKind.Block && end.Names.Count > 0 && _named.TryGetValue(end.Names[0], out var wish) ? wish : null;

	/// <summary>
	/// Gives the blocks that touch no block of the path the wish of one they are joined to, those next to a block with a
	/// wish first: the furthest along of those that lead to it, or else the nearest of those it leads to.
	/// </summary>
	private static void Follow(List<FigureWish> wishes, Checkpoint checkpoint)
	{
		var known = new List<FigureWish>();
		foreach (var wish in wishes)
		{
			if (wish.Key is not null)
			{
				known.Add(wish);
			}
		}

		while (known.Count > 0)
		{
			var next = new List<FigureWish>();
			foreach (var wish in known)
			{
				checkpoint.Check();
				foreach (var to in wish.To)
				{
					if (to.Key is null)
					{
						if (to.Following is null)
						{
							next.Add(to);
						}

						to.Following = Math.Max(to.Following ?? 0, wish.Key!.Value);
					}
				}
			}

			foreach (var wish in known)
			{
				foreach (var from in wish.From)
				{
					if (from.Key is null && from.Following is null)
					{
						if (from.Leading is null)
						{
							next.Add(from);
						}

						from.Leading = Math.Min(from.Leading ?? int.MaxValue, wish.Key!.Value);
					}
				}
			}

			foreach (var wish in next)
			{
				wish.Key = wish.Following ?? wish.Leading;
				wish.Weight = ToPath;
			}

			known = next;
		}
	}

	private sealed class FigureWish
	{
		public int? Key { get; set; }

		public double Weight { get; set; }

		public List<(int Key, double Weight)> Pulls { get; } = [];

		/// <summary>The blocks of a side that lead to it.</summary>
		public List<FigureWish> From { get; } = [];

		/// <summary>The blocks of a side that it leads to.</summary>
		public List<FigureWish> To { get; } = [];

		public int? Following { get; set; }

		public int? Leading { get; set; }

		/// <summary>Finds the place in the middle of the pulls, the first of two that are equally near.</summary>
		public void Settle()
		{
			foreach (var (_, weight) in Pulls)
			{
				Weight += weight;
			}

			Pulls.Sort(static (a, b) => a.Key - b.Key);
			var before = 0.0;
			foreach (var (key, weight) in Pulls)
			{
				before += weight;
				if (2 * before >= Weight)
				{
					Key = key;
					return;
				}
			}
		}
	}
}
