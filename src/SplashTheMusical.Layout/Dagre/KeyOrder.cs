namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// A set of handles that iterates in the order of a JavaScript object's keys. graphlib keeps nodes, edges, children,
/// predecessors and successors as object keys, and dagre's results depend on that order. A key that is an array index
/// comes first in numeric order. The other keys follow in insertion order, and a key that is deleted and added again
/// moves to the end. Each key also holds a count, for graphlib's predecessor and successor maps.
/// </summary>
/// <remarks>
/// <see cref="ToArray"/> returns one array until the keys change, so the callers share it and must not write to it. A
/// change drops the array rather than writing over it, so a loop over the keys may change them. <see cref="Walk"/> reads
/// the keys without an array, for a loop that does not change them.
/// </remarks>
internal sealed class KeyOrder
{
	private const int LookupThreshold = 16;

	/// <summary>
	/// The most array index keys <see cref="CopyTo"/> sorts on the stack each time. Past it, the keys stay sorted in
	/// <see cref="_sorted"/> and only the keys added since are sorted and merged in.
	/// </summary>
	private const int StackSorted = 16;

	/// <summary>The most keys added since the last merge that are sorted on the stack.</summary>
	private const int StackMerged = 64;

	private int[] _keys = [];
	private long[] _indexes = [];
	private int[] _counts = [];
	private int _length;
	private int _live;
	private int _indexed;
	private Dictionary<int, int>? _positions;
	private int[]? _snapshot;
	private int[]? _spare;

	/// <summary>Counts the changes of the order, so that a <see cref="Walker"/> can tell that the keys changed under it.</summary>
	private int _version;

	/// <summary>The sorted array index keys, made when the set first has more than <see cref="StackSorted"/>.</summary>
	private SortedKeys? _sorted;

	public int Count => _live;

	/// <summary>
	/// Removes every key and keeps the arrays, so that the set can be filled again without allocating. The last array
	/// <see cref="ToArray"/> gave is written over when the set is filled again, which <see cref="Graph{TNode,TEdge}"/>
	/// does only after <see cref="Graph{TNode,TEdge}.Reset"/>, when no caller of the graph before holds it.
	/// </summary>
	public void Clear()
	{
		_length = 0;
		_live = 0;
		_indexed = 0;
		_positions?.Clear();
		_spare = _snapshot ?? _spare;
		_snapshot = null;
		_sorted?.Clear();
		_version++;
	}

	public bool Contains(int key) => Find(key) >= 0;

	/// <summary>Adds the key at the end. Returns false and leaves the order alone when the key is present.</summary>
	/// <param name="arrayIndex">The key's value as an array index, or -1 when the key is not one.</param>
	public bool Add(int key, long arrayIndex)
	{
		if (Find(key) >= 0)
		{
			return false;
		}

		Append(key, arrayIndex, 1);
		return true;
	}

	/// <summary>graphlib's <c>incrementOrInitEntry</c>.</summary>
	public void Increment(int key, long arrayIndex)
	{
		var position = Find(key);
		if (position >= 0)
		{
			// The count is not part of the order, so the snapshot stays.
			_counts[position]++;
		}
		else
		{
			Append(key, arrayIndex, 1);
		}
	}

	/// <summary>graphlib's <c>decrementOrRemoveEntry</c>.</summary>
	public void Decrement(int key)
	{
		var position = Find(key);
		if (position >= 0 && --_counts[position] == 0)
		{
			RemoveAt(position);
		}
	}

	public bool Remove(int key)
	{
		var position = Find(key);
		if (position < 0)
		{
			return false;
		}

		RemoveAt(position);
		return true;
	}

	/// <summary>The keys in JavaScript's order, as <c>_.keys</c> returns them. The caller must not write to the array.</summary>
	public int[] ToArray()
	{
		if (_snapshot is null)
		{
			int[] result;
			if (_live == 0)
			{
				result = [];
			}
			else if (_spare is not null && _spare.Length == _live)
			{
				result = _spare;
				_spare = null;
			}
			else
			{
				result = new int[_live];
			}

			CopyTo(result);
			_snapshot = result;
		}

		return _snapshot;
	}

	/// <summary>The keys in order without an array, for a loop that does not change them.</summary>
	public Walker Walk() => new(this);

	public void CopyTo(Span<int> destination)
	{
		if (_snapshot is not null)
		{
			_snapshot.CopyTo(destination);
			return;
		}

		var next = 0;
		if (_indexed > StackSorted)
		{
			var sorted = Merge();
			sorted.Keys.AsSpan(0, sorted.Count).CopyTo(destination);
			next = sorted.Count;
		}
		else if (_indexed > 0)
		{
			Span<long> indexes = stackalloc long[StackSorted];
			Span<int> keys = stackalloc int[StackSorted];
			for (var i = 0; i < _length; i++)
			{
				if (_counts[i] > 0 && _indexes[i] >= 0)
				{
					indexes[next] = _indexes[i];
					keys[next++] = _keys[i];
				}
			}

			// Array indexes are distinct, so an unstable sort gives the one order.
			indexes[..next].Sort(keys[..next]);
			keys[..next].CopyTo(destination);
		}

		for (var i = 0; i < _length; i++)
		{
			if (_counts[i] > 0 && _indexes[i] < 0)
			{
				destination[next++] = _keys[i];
			}
		}
	}

	/// <summary>The first key in order, or -1 when the set is empty.</summary>
	public int First()
	{
		if (_live == 0)
		{
			return -1;
		}

		if (_indexed > 0)
		{
			var best = -1;
			for (var i = 0; i < _length; i++)
			{
				if (_counts[i] > 0 && _indexes[i] >= 0 && (best < 0 || _indexes[i] < _indexes[best]))
				{
					best = i;
				}
			}

			return _keys[best];
		}

		for (var i = 0; i < _length; i++)
		{
			if (_counts[i] > 0)
			{
				return _keys[i];
			}
		}

		return -1;
	}

	/// <summary>
	/// Brings <see cref="_sorted"/> up to the array index keys of the set: sorts the keys added since the last merge and
	/// merges them in, or sorts them all again when one was removed.
	/// </summary>
	private SortedKeys Merge()
	{
		var s = _sorted ??= new SortedKeys();
		if (s.Stale)
		{
			s.Count = 0;
			s.Through = 0;
			s.Stale = false;
		}

		var added = _indexed - s.Count;
		if (added > 0)
		{
			if (added > StackMerged && s.AddedIndexes.Length < added)
			{
				s.AddedIndexes = new long[Math.Max(added, s.AddedIndexes.Length * 2)];
				s.AddedKeys = new int[s.AddedIndexes.Length];
			}

			Span<long> addedIndexes = added <= StackMerged ? stackalloc long[StackMerged] : s.AddedIndexes;
			Span<int> addedKeys = added <= StackMerged ? stackalloc int[StackMerged] : s.AddedKeys;

			var count = 0;
			for (var i = s.Through; i < _length; i++)
			{
				if (_counts[i] > 0 && _indexes[i] >= 0)
				{
					addedIndexes[count] = _indexes[i];
					addedKeys[count++] = _keys[i];
				}
			}

			addedIndexes = addedIndexes[..count];
			addedKeys = addedKeys[..count];
			addedIndexes.Sort(addedKeys);

			var total = s.Count + count;
			if (s.Indexes.Length < total)
			{
				var size = Math.Max(total, s.Indexes.Length * 2);
				Array.Resize(ref s.Indexes, size);
				Array.Resize(ref s.Keys, size);
			}

			// Merges from the back, so that the sorted keys move at most once.
			var from = s.Count - 1;
			var write = total - 1;
			for (var j = count - 1; j >= 0; j--)
			{
				while (from >= 0 && s.Indexes[from] > addedIndexes[j])
				{
					s.Indexes[write] = s.Indexes[from];
					s.Keys[write--] = s.Keys[from--];
				}

				s.Indexes[write] = addedIndexes[j];
				s.Keys[write--] = addedKeys[j];
			}

			s.Count = total;
		}

		s.Through = _length;
		return s;
	}

	private int Find(int key)
	{
		if (_positions is not null)
		{
			return _positions.TryGetValue(key, out var position) ? position : -1;
		}

		for (var i = 0; i < _length; i++)
		{
			if (_keys[i] == key && _counts[i] > 0)
			{
				return i;
			}
		}

		return -1;
	}

	private void Append(int key, long arrayIndex, int count)
	{
		_snapshot = null;
		_version++;
		if (_length == _keys.Length)
		{
			if (_length > 0 && _live * 2 <= _length)
			{
				Compact();
			}
			else
			{
				var size = Math.Max(4, _keys.Length * 2);
				Array.Resize(ref _keys, size);
				Array.Resize(ref _indexes, size);
				Array.Resize(ref _counts, size);
			}
		}

		_keys[_length] = key;
		_indexes[_length] = arrayIndex;
		_counts[_length] = count;
		_positions?.Add(key, _length);
		_length++;
		_live++;
		if (arrayIndex >= 0)
		{
			_indexed++;
		}

		if (_positions is null && _live > LookupThreshold)
		{
			BuildPositions();
		}
	}

	private void RemoveAt(int position)
	{
		_snapshot = null;
		_version++;
		_counts[position] = 0;
		_positions?.Remove(_keys[position]);
		_live--;
		if (_indexes[position] >= 0)
		{
			_indexed--;
			_sorted?.Stale = true;
		}

		if (position == _length - 1)
		{
			_length--;
			if (_sorted is not null)
			{
				_sorted.Through = Math.Min(_sorted.Through, _length);
			}
		}
	}

	private void Compact()
	{
		var next = 0;
		for (var i = 0; i < _length; i++)
		{
			if (_counts[i] > 0)
			{
				_keys[next] = _keys[i];
				_indexes[next] = _indexes[i];
				_counts[next] = _counts[i];
				next++;
			}
		}

		_length = next;
		_sorted?.Stale = true;
		if (_positions is not null)
		{
			BuildPositions();
		}
	}

	private void BuildPositions()
	{
		_positions ??= [];
		_positions.Clear();
		for (var i = 0; i < _length; i++)
		{
			if (_counts[i] > 0)
			{
				_positions[_keys[i]] = i;
			}
		}
	}

	/// <summary>
	/// The array index keys in numeric order as of the last merge, the positions below <see cref="Through"/>. A removal
	/// of an array index key, or a move of the positions, makes them stale. A new one is stale, as it has not seen the
	/// removals before it.
	/// </summary>
	private sealed class SortedKeys
	{
		public long[] Indexes = [];
		public int[] Keys = [];
		public long[] AddedIndexes = [];
		public int[] AddedKeys = [];
		public int Count;
		public int Through;
		public bool Stale = true;

		public void Clear()
		{
			Count = 0;
			Through = 0;
			Stale = false;
		}
	}

	/// <summary>
	/// The keys of a <see cref="KeyOrder"/> in order. A set without array index keys is read in place, and another
	/// through its <see cref="ToArray"/>. It throws when the set changes during the loop.
	/// </summary>
	public struct Walker
	{
		private readonly KeyOrder _order;
		private readonly int[]? _array;
		private readonly int _version;
		private readonly int _end;
		private int _at;

		public Walker(KeyOrder order)
		{
			_order = order;
			_version = order._version;
			_array = order._indexed > 0 ? order.ToArray() : null;
			_end = _array?.Length ?? order._length;
			_at = -1;
		}

		public readonly int Current => _array is null ? _order._keys[_at] : _array[_at];

		public readonly Walker GetEnumerator() => this;

		public bool MoveNext()
		{
			if (_order._version != _version)
			{
				throw new InvalidOperationException("The keys changed during a loop over them.");
			}

			if (_array is not null)
			{
				return ++_at < _end;
			}

			while (++_at < _end)
			{
				if (_order._counts[_at] > 0)
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// The keys of one set and then of another, as graphlib's <c>nodeEdges</c> and <c>neighbors</c> list them, without an
	/// array. A key of the second set that <c>skip</c> holds is left out, as <c>_.union</c> leaves it out.
	/// </summary>
	public struct PairWalker(Walker first, Walker second, KeyOrder? skip)
	{
		private Walker _first = first;
		private Walker _second = second;
		private bool _inSecond;

		public int Current { get; private set; }

		public readonly PairWalker GetEnumerator() => this;

		public bool MoveNext()
		{
			if (!_inSecond)
			{
				if (_first.MoveNext())
				{
					Current = _first.Current;
					return true;
				}

				_inSecond = true;
			}

			while (_second.MoveNext())
			{
				var key = _second.Current;
				if (skip is null || !skip.Contains(key))
				{
					Current = key;
					return true;
				}
			}

			return false;
		}
	}
}
