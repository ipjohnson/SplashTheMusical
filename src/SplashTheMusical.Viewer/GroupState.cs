namespace SplashTheMusical.Viewer;

/// <summary>
/// The open and closed groups of a diagram, which a viewer renders with <see cref="RenderOptions.CollapsedGroups"/>. It
/// is a value: <see cref="Toggle"/> gives a new state. The same set of closed groups gives the same drawing whatever
/// order they were toggled in, because the set is all a render reads.
/// </summary>
public sealed class GroupState
{
	private readonly Dictionary<string, DiagramGroup> _groups;
	private readonly HashSet<string> _closed;

	/// <summary>The state a render with no <see cref="RenderOptions.CollapsedGroups"/> draws, as <see cref="Mermaid.Groups"/> gives it.</summary>
	public GroupState(IReadOnlyList<DiagramGroup> groups)
		: this(groups, Closed(groups))
	{
	}

	private GroupState(IReadOnlyList<DiagramGroup> groups, HashSet<string> closed)
	{
		Groups = groups;
		_groups = new Dictionary<string, DiagramGroup>(groups.Count, StringComparer.Ordinal);
		foreach (var group in groups)
		{
			_groups[group.Id] = group;
		}

		_closed = closed;
		var sorted = new List<string>(closed);
		sorted.Sort(StringComparer.Ordinal);
		Collapsed = sorted;
	}

	/// <summary>Every group of the diagram, in the order <see cref="Mermaid.Groups"/> gives them.</summary>
	public IReadOnlyList<DiagramGroup> Groups { get; }

	/// <summary>The ids of the closed groups in ordinal order, the value of <see cref="RenderOptions.CollapsedGroups"/>.</summary>
	public IReadOnlyList<string> Collapsed { get; }

	/// <summary>Whether the id names a group of the diagram.</summary>
	public bool IsGroup(string id) => _groups.ContainsKey(id);

	/// <summary>Whether the group is closed, drawn as one node.</summary>
	public bool IsClosed(string id) => _closed.Contains(id);

	/// <summary>Whether the group is drawn, open or closed: no group around it is closed.</summary>
	public bool IsShown(string id)
	{
		if (!_groups.TryGetValue(id, out var group))
		{
			return false;
		}

		var parent = group.Parent;
		while (parent is not null && _groups.TryGetValue(parent, out var around))
		{
			if (_closed.Contains(parent))
			{
				return false;
			}

			parent = around.Parent;
		}

		return true;
	}

	/// <summary>
	/// The state with the group opened if it is closed and closed if it is open. A group that is not shown, or an id that
	/// names no group, gives this state. The groups inside a group keep their state while it is closed.
	/// </summary>
	public GroupState Toggle(string id)
	{
		if (!IsShown(id))
		{
			return this;
		}

		var closed = new HashSet<string>(_closed, StringComparer.Ordinal);
		if (!closed.Remove(id))
		{
			closed.Add(id);
		}

		return new GroupState(Groups, closed);
	}

	/// <summary>The state with exactly the groups named closed, those of them that are groups of the diagram.</summary>
	public GroupState With(IEnumerable<string> collapsed)
	{
		var closed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var id in collapsed)
		{
			if (_groups.ContainsKey(id))
			{
				closed.Add(id);
			}
		}

		return new GroupState(Groups, closed);
	}

	/// <summary>Whether both states close the same groups.</summary>
	public bool SameAs(GroupState other) => _closed.SetEquals(other._closed);

	private static HashSet<string> Closed(IReadOnlyList<DiagramGroup> groups)
	{
		var closed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var group in groups)
		{
			if (group.Collapsed)
			{
				closed.Add(group.Id);
			}
		}

		return closed;
	}
}
