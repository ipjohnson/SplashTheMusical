namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// A port of dagre's <c>order/resolve-conflicts.js</c>, after Forster, "A Fast and Simple Heuristic for Constrained
/// Two-Level Crossing Reduction". Entries whose barycenters break an edge of the constraint graph are merged into one
/// entry that keeps the constraint, with their barycenters and weights combined. Its objects and lists come from an
/// <see cref="OrderScratch"/>.
/// </summary>
internal static class ResolveConflicts
{
	/// <summary>Nodes that sort as one, with the lowest index of their entries.</summary>
	public sealed class Resolved
	{
		public List<int> Vs { get; set; } = [];

		public int I { get; set; }

		public double? Barycenter { get; set; }

		public double Weight { get; set; }

		public int Indegree { get; set; }

		public List<Resolved> In { get; } = [];

		public List<Resolved> Out { get; } = [];

		public bool Merged { get; set; }

		/// <summary>Makes the entry of one node, as dagre's <c>{ indegree: 0, in: [], out: [], vs: [entry.v], i }</c>.</summary>
		public void Reset(List<int> vs, int v, int i)
		{
			Vs = vs;
			vs.Add(v);
			I = i;
			Barycenter = null;
			Weight = 0;
			Indegree = 0;
			In.Clear();
			Out.Clear();
			Merged = false;
		}
	}

	public static List<Resolved> Run(LayerGraph g, List<SortSubgraph.Entry> entries, ConstraintGraph cg, OrderScratch scratch)
	{
		var mapped = scratch.Mapped;
		var bySource = scratch.BySource.Start(g.SourceHandleCount);
		var hasArrayIndex = false;
		for (var i = 0; i < entries.Count; i++)
		{
			g.Check.Tick();
			var entry = entries[i];
			var tmp = scratch.Resolved(entry.V, i);
			if (entry.Barycenter is not null)
			{
				tmp.Barycenter = entry.Barycenter;
				tmp.Weight = entry.Weight;
			}

			mapped[entry.V] = tmp;
			bySource[g.Source(entry.V)] = entry.V;
			hasArrayIndex |= g.ArrayIndex(entry.V) >= 0;
		}

		// dagre finds the constraint graph's nodes in the layer graph by name. Only an entry's node has a mapped entry,
		// so the others need not be found.
		foreach (var e in cg.WalkEdges())
		{
			g.Check.Tick();
			var v = bySource[cg.Source(cg.EdgeV(e))];
			var w = bySource[cg.Source(cg.EdgeW(e))];
			if (v >= 0 && w >= 0 && mapped[v] is { } entryV && mapped[w] is { } entryW)
			{
				entryW.Indegree++;
				entryV.Out.Add(entryW);
			}
		}

		// _.filter over mappedEntries visits them in the order of the object's keys: array indexes in numeric order,
		// then the other names in the order they were set. The layer graph's names are unique, so each node has one key.
		var sourceSet = scratch.ResolvedList();
		if (hasArrayIndex)
		{
			var indexed = new List<(long ArrayIndex, Resolved Entry)>();
			foreach (var entry in entries)
			{
				if (g.ArrayIndex(entry.V) is var arrayIndex and >= 0)
				{
					indexed.Add((arrayIndex, mapped[entry.V]!));
				}
			}

			indexed.Sort(static (a, b) => a.ArrayIndex.CompareTo(b.ArrayIndex));
			foreach (var (_, entry) in indexed)
			{
				if (entry.Indegree == 0)
				{
					sourceSet.Add(entry);
				}
			}
		}

		foreach (var entry in entries)
		{
			var resolved = mapped[entry.V]!;
			mapped[entry.V] = null;
			if ((!hasArrayIndex || g.ArrayIndex(entry.V) < 0) && resolved.Indegree == 0)
			{
				sourceSet.Add(resolved);
			}
		}

		return DoResolveConflicts(sourceSet, g.Check, scratch);
	}

	private static List<Resolved> DoResolveConflicts(List<Resolved> sourceSet, LayoutCheck check, OrderScratch scratch)
	{
		var entries = scratch.ResolvedList();
		while (sourceSet.Count > 0)
		{
			check.Tick();
			var entry = sourceSet[^1];
			sourceSet.RemoveAt(sourceSet.Count - 1);
			entries.Add(entry);

			entry.In.Reverse();
			foreach (var uEntry in entry.In)
			{
				if (uEntry.Merged)
				{
					continue;
				}

				if (uEntry.Barycenter is null || entry.Barycenter is null || uEntry.Barycenter >= entry.Barycenter)
				{
					MergeEntries(entry, uEntry);
				}
			}

			foreach (var wEntry in entry.Out)
			{
				wEntry.In.Add(entry);
				if (--wEntry.Indegree == 0)
				{
					sourceSet.Add(wEntry);
				}
			}
		}

		entries.RemoveAll(static entry => entry.Merged);
		return entries;
	}

	/// <summary>Merges the source into the target: the source's nodes come first.</summary>
	private static void MergeEntries(Resolved target, Resolved source)
	{
		double sum = 0;
		double weight = 0;

		if (IsTruthy(target.Weight))
		{
			sum += target.Barycenter!.Value * target.Weight;
			weight += target.Weight;
		}

		if (IsTruthy(source.Weight))
		{
			sum += source.Barycenter!.Value * source.Weight;
			weight += source.Weight;
		}

		target.Vs.InsertRange(0, source.Vs);
		target.Barycenter = sum / weight;
		target.Weight = weight;
		target.I = Math.Min(source.I, target.I);
		source.Merged = true;
	}

	private static bool IsTruthy(double value) => value != 0 && !double.IsNaN(value);
}

/// <summary>
/// The graph of order constraints between clusters that one sweep builds up, with the layout graph's names, as
/// dagre's <c>new Graph()</c> in <c>sweepLayerGraphs</c>. <see cref="Source"/> gives each node's handle in the layout
/// graph, which identifies it across the layer graphs.
/// </summary>
internal sealed class ConstraintGraph : Graph<ConstraintLabel, ConstraintLabel>
{
	private readonly ConstraintLabel _label = new();
	private readonly HandleMap _handles = new();
	private int[] _sources = [];

	/// <summary>Empties the graph for a sweep of a layout graph with <paramref name="count"/> node handles.</summary>
	public ConstraintGraph Start(int count)
	{
		Reset(directed: true, multigraph: false, compound: false);
		_handles.Start(count);
		return this;
	}

	/// <summary>The node's handle in the layout graph.</summary>
	public int Source(int v) => _sources[v];

	/// <summary>Adds the edge between the layer graph's two nodes, and the nodes it does not have.</summary>
	public void SetEdge(LayerGraph g, int v, int w) => SetEdge(Ensure(g, v), Ensure(g, w), _label);

	private int Ensure(LayerGraph g, int lv)
	{
		var source = g.Source(lv);
		var v = _handles[source];
		if (v >= 0)
		{
			return v;
		}

		v = AddNode(g.Name(lv), g.ArrayIndex(lv), _label);
		_handles[source] = v;
		if (v >= _sources.Length)
		{
			Array.Resize(ref _sources, Math.Max(v + 1, _sources.Length * 2));
		}

		_sources[v] = source;
		return v;
	}
}

/// <summary>The label of each node and edge of a <see cref="ConstraintGraph"/>, which dagre's constraint graph leaves empty.</summary>
internal sealed class ConstraintLabel;
