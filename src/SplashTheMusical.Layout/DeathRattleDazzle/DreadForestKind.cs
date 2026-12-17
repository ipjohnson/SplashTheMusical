namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// What <see cref="DreadForest.Classify"/> finds a graph to be: a rooted forest, which the tree path draws, or the first
/// reason it is not one. The kinds are the research code's <c>Forest.Kind</c> of ipjohnson/SplashTheMusical#824, less
/// its <c>ForeignEnds</c>, and with <see cref="SameRank"/>, <see cref="LeastLength"/> and <see cref="EndLabels"/>, which are
/// our own.
/// </summary>
internal enum DreadForestKind
{
	/// <summary>Every component is a tree whose edges all run away from its root or all run toward it.</summary>
	Rooted,

	/// <summary>The graph has a group. A <see cref="DreadInput"/> whose edge ends on a group has one, so the research code's <c>ForeignEnds</c> is this kind.</summary>
	HasGroups,

	/// <summary>The graph has a pair of nodes that must share a rank, which the research code has no case of.</summary>
	SameRank,

	/// <summary>An edge has a least length of more than one rank, which the tree path does not keep.</summary>
	LeastLength,

	/// <summary>An edge has a label at its head or its tail, which the tree path does not place.</summary>
	EndLabels,

	SelfLoop,

	/// <summary>Two edges join one pair of nodes, in either direction.</summary>
	ParallelEdges,

	/// <summary>The edges close a cycle when their direction is ignored.</summary>
	Cycle,

	/// <summary>A component has a node of two incoming edges and a node of two outgoing edges, so it runs neither way.</summary>
	Mixed,
}
