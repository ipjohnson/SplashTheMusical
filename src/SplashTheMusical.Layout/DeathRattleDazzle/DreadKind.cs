namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>What an item of a level is, as the values of <see cref="DreadLevel.NodeKind"/> and of the items the layout makes.</summary>
/// <remarks>The values are those of <c>Kind</c> in pele's <c>layered.ts</c>, where <see cref="Bend"/> is <c>Dummy</c>.</remarks>
internal static class DreadKind
{
	/// <summary>A node of the level: a node of the diagram, or the box of a group.</summary>
	public const int Node = 0;

	/// <summary>A point an edge passes in a rank between its ends, which the layout makes.</summary>
	public const int Bend = 1;

	/// <summary>An edge's label as an item of a rank, which the layout makes.</summary>
	public const int Label = 2;

	/// <summary>A point of the first rank where an edge crosses the border of the level's group.</summary>
	public const int StartPort = 3;

	/// <summary>A point of the last rank where an edge crosses the border of the level's group.</summary>
	public const int EndPort = 4;
}
