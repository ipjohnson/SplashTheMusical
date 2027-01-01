namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Finds the chain of a flowchart that a figure's path is: the longest one from a start, which no edge leads to, to an
/// end, which no edge leaves but a failure.
/// </summary>
/// <remarks>
/// A loop is cut at the edge that leads back into it, seen from each start on its own, so a retry does not make a chain
/// longer. A chain with no failure wins over every other, because a path is the usual way. Of two chains of one length
/// the one whose start, and then whose edges, the source names first wins.
/// </remarks>
internal sealed class FlowchartChain
{
	private readonly List<FlowchartLink>[] _leaving;
	private readonly bool[] _isStart;

	/// <summary>Whether an edge that is no failure leaves the block.</summary>
	private readonly bool[] _goesOn;

	/// <summary>Whether a node stands for any state, so it is no block and no chain starts there.</summary>
	private readonly bool[] _isAny;

	// What a walk from one start knows of each block. A block a walk has not seen has an older number in _seen.
	private readonly int[] _seen;
	private readonly bool[] _isOpen;
	private readonly int[] _length;
	private readonly int[] _next;
	private readonly int[] _edge;
	private int _walk;

	private FlowchartChain(int blocks, List<FlowchartLink> links)
	{
		_leaving = new List<FlowchartLink>[blocks];
		_isStart = new bool[blocks];
		_goesOn = new bool[blocks];
		_isAny = new bool[blocks];
		_seen = new int[blocks];
		_isOpen = new bool[blocks];
		_length = new int[blocks];
		_next = new int[blocks];
		_edge = new int[blocks];
		for (var i = 0; i < blocks; i++)
		{
			_leaving[i] = [];
			_isStart[i] = true;
		}

		foreach (var link in links)
		{
			if (link.FromAny)
			{
				_isAny[link.From] = true;
				_isStart[link.From] = false;
			}
			else if (link.From != link.To)
			{
				_leaving[link.From].Add(link);
				_isStart[link.To] = false;
				_goesOn[link.From] |= !link.Fails;
			}
		}
	}

	/// <summary>The blocks of the chain in its order. It has one block at least.</summary>
	/// <param name="blocks">The number of blocks, which is above 0.</param>
	public static List<int> Find(int blocks, List<FlowchartLink> links)
	{
		var chain = new FlowchartChain(blocks, links);
		return chain.Longest(fromStarts: true)
			?? chain.Longest(fromStarts: false)
			?? [Math.Max(Array.IndexOf(chain._isAny, false), 0)];
	}

	/// <summary>
	/// The longest chain of two blocks or more with no failure, or else with one. Each is to an end, or else to any last
	/// block, such as one that only leads back. Without <paramref name="fromStarts"/>, for a flowchart of loops, it is from
	/// the first block that has one.
	/// </summary>
	private List<int>? Longest(bool fromStarts) =>
		Longest(fromStarts, withFailures: false, toEnds: true)
		?? Longest(fromStarts, withFailures: false, toEnds: false)
		?? Longest(fromStarts, withFailures: true, toEnds: true)
		?? Longest(fromStarts, withFailures: true, toEnds: false);

	private List<int>? Longest(bool fromStarts, bool withFailures, bool toEnds)
	{
		var longest = 1;
		List<int>? best = null;
		for (var i = 0; i < _isStart.Length && (fromStarts || best is null); i++)
		{
			if (fromStarts ? _isStart[i] : _leaving[i].Count > 0)
			{
				Try(i, withFailures, toEnds, ref longest, ref best);
			}
		}

		return best;
	}

	private void Try(int start, bool withFailures, bool toEnds, ref int longest, ref List<int>? best)
	{
		Walk(start, withFailures, toEnds);
		if (_length[start] <= longest)
		{
			return;
		}

		longest = _length[start];
		best = [];
		for (var at = start; at >= 0; at = _next[at])
		{
			best.Add(at);
		}
	}

	/// <summary>
	/// Finds the longest chain from each block that <paramref name="start"/> leads to, depth first. An edge to a block that
	/// is still open leads back. A length of 0 is a block with no chain to an end.
	/// </summary>
	private void Walk(int start, bool withFailures, bool toEnds)
	{
		_walk++;
		var open = new List<int>();
		Open(start, open);
		while (open.Count > 0)
		{
			var block = open[^1];
			var edges = _leaving[block];
			if (_edge[block] < edges.Count)
			{
				var link = edges[_edge[block]];
				if ((withFailures || !link.Fails) && _seen[link.To] != _walk)
				{
					Open(link.To, open);
					continue;
				}

				if ((withFailures || !link.Fails) && !_isOpen[link.To] && _length[link.To] > 0 && _length[link.To] + 1 > _length[block])
				{
					_length[block] = _length[link.To] + 1;
					_next[block] = link.To;
				}

				_edge[block]++;
				continue;
			}

			if (_length[block] == 0 && (!toEnds || (withFailures ? edges.Count == 0 : !_goesOn[block])))
			{
				_length[block] = 1;
			}

			_isOpen[block] = false;
			open.RemoveAt(open.Count - 1);
		}
	}

	private void Open(int block, List<int> open)
	{
		_seen[block] = _walk;
		_isOpen[block] = true;
		_length[block] = 0;
		_next[block] = -1;
		_edge[block] = 0;
		open.Add(block);
	}
}
