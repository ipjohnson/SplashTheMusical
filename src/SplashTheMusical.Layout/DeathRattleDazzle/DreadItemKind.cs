namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// What an item of a rank is, as <see cref="DreadScratch.ItemKind"/> holds it. The first four kinds are the research code's,
/// from ipjohnson/SplashTheMusical#824. A dummy is the item an edge gets in a rank it passes, after Sugiyama, Tagawa and
/// Toda, 1981. A border item is one side of a group's band in a rank, an idea known from compound graph layout such as
/// Sander, 1996. The research code cites both from memory, and the citations should be checked before they are relied on.
/// </summary>
internal static class DreadItemKind
{
	public const int Node = 0;

	public const int Dummy = 1;

	/// <summary>The border item at the start of a band in a rank.</summary>
	public const int Top = 2;

	/// <summary>The border item at the end of a band in a rank.</summary>
	public const int Bottom = 3;

	/// <summary>
	/// The item of a group that holds no node, in the first rank of the band that holds it, as big as the group's frame.
	/// It is our own.
	/// </summary>
	public const int Group = 4;
}
