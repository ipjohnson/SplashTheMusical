namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// The collections <see cref="LayeredGraph.Build"/> uses again from one layout to the next. A
/// <see cref="Dagre.DagreScratch"/> holds one, so a caller's scratch serves the dagre port and the layered engine. The
/// graph of a layout stays valid until the next layout starts with the same instance.
/// </summary>
internal sealed class LayeredScratch
{
	/// <summary>The node index of the graph, which the graph keeps.</summary>
	public Dictionary<string, int> Index { get; } = new(StringComparer.Ordinal);

	public HashSet<LayeredNode> Seen { get; } = new(ReferenceEqualityComparer.Instance);

	public Stack<(LayeredNode Node, int Parent)> Pending { get; } = new();

	public HashSet<string> EdgeIds { get; } = new(StringComparer.Ordinal);

	/// <summary>The slots of the collections, which a caller that keeps the instance can limit.</summary>
	public long Size => Index.EnsureCapacity(0) + Seen.EnsureCapacity(0) + Pending.EnsureCapacity(0) + EdgeIds.EnsureCapacity(0);

	/// <summary>Empties the collections for the next layout and keeps their buffers.</summary>
	public void Start()
	{
		Index.Clear();
		Seen.Clear();
		Pending.Clear();
		EdgeIds.Clear();
	}
}
