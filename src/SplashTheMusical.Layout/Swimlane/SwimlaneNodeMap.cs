namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// The <c>nodeByIdMap</c> that <c>postProcessSwimlaneLayout</c> builds and its passes read: each node by its id, with
/// the last node of an id winning, and <see cref="Values"/> in the order each id first appears, as a <c>Map</c> keeps it.
/// </summary>
internal sealed class SwimlaneNodeMap
{
	private readonly Dictionary<string, int> _index = new(StringComparer.Ordinal);
	private readonly List<SwimlaneNode> _values = [];

	public SwimlaneNodeMap(IEnumerable<SwimlaneNode> nodes)
	{
		foreach (var node in nodes)
		{
			if (_index.TryGetValue(node.Id, out var at))
			{
				_values[at] = node;
			}
			else
			{
				_index[node.Id] = _values.Count;
				_values.Add(node);
			}
		}
	}

	/// <summary><c>[...nodeByIdMap.values()]</c>.</summary>
	public IReadOnlyList<SwimlaneNode> Values => _values;

	/// <summary><c>nodeByIdMap.get(id)</c>.</summary>
	public SwimlaneNode? Get(string? id) => id is not null && _index.TryGetValue(id, out var at) ? _values[at] : null;

	public bool TryGetValue(string? id, out SwimlaneNode node)
	{
		node = Get(id)!;
		return node is not null;
	}
}
