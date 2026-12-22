namespace SplashTheMusical.Viewer;

/// <summary>A group of a diagram that a viewer opens and closes: its id, and the id of the group that holds it or <c>null</c> at the top.</summary>
public sealed record CollapseGroup(string Id, string? Parent);

/// <summary>
/// The groups of a diagram and which of them are closed, as docs/viewers.md's "Collapse and expand" sets out. It is a
/// value, and each call gives a new one. The state is the set of closed groups alone, so the same set gives the same
/// <see cref="Closed"/> whatever calls led to it, and a host draws it with <see cref="RenderOptions.CollapsedGroups"/>.
/// </summary>
public sealed class CollapseState
{
	private readonly CollapseGroup[] _groups;
	private readonly bool[] _closed;
	private readonly Dictionary<string, int> _index;

	/// <param name="groups">The diagram's groups. A group whose id is given twice counts once, at its first place.</param>
	/// <param name="closed">The ids of the closed groups. An id that names no group is left out.</param>
	public CollapseState(IReadOnlyList<CollapseGroup> groups, IReadOnlyCollection<string> closed)
	{
		var index = new Dictionary<string, int>(StringComparer.Ordinal);
		var kept = new List<CollapseGroup>();
		for (var i = 0; i < groups.Count; i++)
		{
			if (!index.ContainsKey(groups[i].Id))
			{
				index[groups[i].Id] = kept.Count;
				kept.Add(groups[i]);
			}
		}

		_groups = new CollapseGroup[kept.Count];
		for (var i = 0; i < _groups.Length; i++)
		{
			_groups[i] = kept[i];
		}

		_index = index;
		_closed = new bool[_groups.Length];
		foreach (var id in closed)
		{
			if (index.TryGetValue(id, out var at))
			{
				_closed[at] = true;
			}
		}
	}

	/// <summary>The state of a diagram's groups as <see cref="Mermaid.Groups"/> gives them, each closed where a render draws it collapsed.</summary>
	public static CollapseState FromGroups(IReadOnlyList<DiagramGroup> groups)
	{
		var all = new CollapseGroup[groups.Count];
		var closed = new List<string>();
		for (var i = 0; i < all.Length; i++)
		{
			all[i] = new CollapseGroup(groups[i].Id, groups[i].Parent);
			if (groups[i].Collapsed)
			{
				closed.Add(groups[i].Id);
			}
		}

		return new CollapseState(all, closed);
	}

	/// <summary>The diagram's groups, in the order they were given.</summary>
	public IReadOnlyList<CollapseGroup> Groups => _groups;

	/// <summary>The ids of the closed groups, in the order of <see cref="Groups"/>.</summary>
	public IReadOnlyList<string> Closed
	{
		get
		{
			var ids = new List<string>();
			for (var i = 0; i < _groups.Length; i++)
			{
				if (_closed[i])
				{
					ids.Add(_groups[i].Id);
				}
			}

			return ids;
		}
	}

	/// <summary>Whether the id names a group of the diagram.</summary>
	public bool Has(string id) => _index.ContainsKey(id);

	/// <summary>Whether the group is closed. An id that names no group is not.</summary>
	public bool IsClosed(string id) => _index.TryGetValue(id, out var at) && _closed[at];

	/// <summary>Whether the group is drawn, as a frame or as one node: no group that holds it is closed.</summary>
	public bool IsShown(string id) => _index.ContainsKey(id) && HiddenBy(id) is null;

	/// <summary>The id of the outermost closed group that holds the group, which a drawing shows in its place, or <c>null</c>.</summary>
	public string? HiddenBy(string id)
	{
		string? outermost = null;
		var steps = 0;
		var at = _index.TryGetValue(id, out var start) ? start : -1;
		while (at >= 0 && steps++ <= _groups.Length)
		{
			var parent = _groups[at].Parent;
			at = parent is not null && _index.TryGetValue(parent, out var next) ? next : -1;
			if (at >= 0 && _closed[at])
			{
				outermost = _groups[at].Id;
			}
		}

		return outermost;
	}

	/// <summary>
	/// Opens the group and each group that holds it, so the group's frame is drawn. The groups inside it keep their
	/// state, so one that was closed stays closed. An id that names no group changes nothing.
	/// </summary>
	public CollapseState Open(string id)
	{
		if (!_index.TryGetValue(id, out var at))
		{
			return this;
		}

		var closed = Copy();
		var steps = 0;
		while (at >= 0 && steps++ <= _groups.Length)
		{
			closed[at] = false;
			var parent = _groups[at].Parent;
			at = parent is not null && _index.TryGetValue(parent, out var next) ? next : -1;
		}

		return With(closed);
	}

	/// <summary>Closes the group. The groups inside it keep their state. An id that names no group changes nothing.</summary>
	public CollapseState Close(string id)
	{
		if (!_index.TryGetValue(id, out var at) || _closed[at])
		{
			return this;
		}

		var closed = Copy();
		closed[at] = true;
		return With(closed);
	}

	private bool[] Copy()
	{
		var closed = new bool[_closed.Length];
		for (var i = 0; i < closed.Length; i++)
		{
			closed[i] = _closed[i];
		}

		return closed;
	}

	/// <summary>Opens a closed group and closes an open one, as a click on its title does.</summary>
	public CollapseState Toggle(string id) => IsClosed(id) ? Open(id) : Close(id);

	/// <summary>Opens every group.</summary>
	public CollapseState OpenAll() => With(new bool[_groups.Length]);

	/// <summary>Closes every group, so a drawing shows the groups at the top, and each opens to the groups inside it.</summary>
	public CollapseState CloseAll()
	{
		var closed = new bool[_groups.Length];
		for (var i = 0; i < closed.Length; i++)
		{
			closed[i] = true;
		}

		return With(closed);
	}

	// The class has one constructor, so InauguralSwim's targets construct it as .NET does.
	private CollapseState With(bool[] closed)
	{
		var ids = new List<string>();
		for (var i = 0; i < closed.Length; i++)
		{
			if (closed[i])
			{
				ids.Add(_groups[i].Id);
			}
		}

		return new CollapseState(_groups, ids);
	}
}
