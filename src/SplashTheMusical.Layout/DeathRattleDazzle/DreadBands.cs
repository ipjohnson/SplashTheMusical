namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The first stage of the layered path: the outermost group of each node, which the later stages lay out as a band
/// across the group's ranks with a border item at each side in every rank, so nothing foreign lies inside its frame.
/// </summary>
/// <remarks>
/// <para>
/// It is the start of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824. Border items
/// are known from compound graph layout, such as Sander, "Layout of compound directed graphs", 1996. The research code
/// follows the idea and not that paper's method, and cites the paper from memory, so the citation should be checked
/// before it is relied on. Making only the outermost groups bands is the research code's own limit, which a later phase
/// lifts.
/// </para>
/// <para>
/// A band is numbered in the order of the first node it holds, as the research code numbers them, and a group that
/// holds no node is no band. The research code climbs at most 64 groups from a node, and so does this.
/// </para>
/// </remarks>
internal static class DreadBands
{
	public static void Run(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var groups = input.GroupCount;
		scratch.NodeBand = DreadScratch.Ints(scratch.NodeBand, n);
		scratch.BandGroup = DreadScratch.Ints(scratch.BandGroup, groups);
		var nodeBand = scratch.NodeBand;
		var bandGroup = scratch.BandGroup;
		var bands = 0;
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			nodeBand[v] = -1;
			var outermost = input.NodeGroup[v];
			if (outermost < 0)
			{
				continue;
			}

			var climbed = 1;
			while (input.GroupParent[outermost] >= 0 && climbed < 64)
			{
				outermost = input.GroupParent[outermost];
				climbed++;
			}

			var at = -1;
			for (var b = 0; b < bands; b++)
			{
				if (bandGroup[b] == outermost)
				{
					at = b;
					break;
				}
			}

			if (at < 0)
			{
				at = bands;
				bandGroup[bands] = outermost;
				bands++;
			}

			nodeBand[v] = at;
		}

		scratch.BandCount = bands;
	}
}
