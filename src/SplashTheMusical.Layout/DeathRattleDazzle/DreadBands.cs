namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The first stage of the layered path: a band for every group that holds a node at any depth, each inside the band of
/// the group that holds it, and the size of the frame of every group that holds no node. The later stages lay a band out
/// across its ranks with a border item at each side in every rank, so nothing foreign lies inside its frame.
/// </summary>
/// <remarks>
/// <para>
/// It is the start of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824, which makes a
/// band of each outermost group alone. A frame drawn around the nodes of each group, on one partition of the whole graph
/// into layers, is what Sander, "Layout of compound directed graphs", Technical Report A/03/96, Universität des
/// Saarlandes, 1996, sets out to give, as its abstract says. The border items are the research code's way to keep such a
/// frame clear, and are not taken from that report.
/// </para>
/// <para>
/// A band at every depth is our own. A nested band is one block of the list of its parent's band in each rank, as an
/// outermost band is one block of a rank's top list, so a group's items stay between its borders and its parent's. The
/// bands are numbered in the order of the first node they hold, as the research code numbers them, and the groups that
/// hold one node from the outermost in, so a band comes after its parent. A graph whose groups are not nested gets the
/// research code's bands.
/// </para>
/// <para>
/// A group that holds no node is no band. Its frame is the size of its title when it holds no group either, and else
/// holds the frames of its groups side by side, a node gap apart, with its padding around them and its title above.
/// This is our own. <see cref="DreadItems"/> gives the outermost such group in a band an item of that size, and
/// <see cref="DreadRoutes"/> places the others.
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
		scratch.BandParent = DreadScratch.Ints(scratch.BandParent, groups);
		scratch.GroupBand = DreadScratch.Ints(scratch.GroupBand, groups);
		scratch.GroupChain = DreadScratch.Ints(scratch.GroupChain, groups);
		var nodeBand = scratch.NodeBand;
		var bandGroup = scratch.BandGroup;
		var groupBand = scratch.GroupBand;
		var chain = scratch.GroupChain;
		Array.Fill(groupBand, -1, 0, groups);
		var bands = 0;
		for (var v = 0; v < n; v++)
		{
			scratch.Check.Tick();
			var depth = 0;
			for (var g = input.NodeGroup[v]; g >= 0 && groupBand[g] < 0; g = input.GroupParent[g])
			{
				scratch.Check.Tick();
				chain[depth++] = g;
			}

			for (var k = depth - 1; k >= 0; k--)
			{
				scratch.Check.Tick();
				var g = chain[k];
				var parent = input.GroupParent[g];
				groupBand[g] = bands;
				bandGroup[bands] = g;
				scratch.BandParent[bands] = parent >= 0 ? groupBand[parent] : -1;
				bands++;
			}

			nodeBand[v] = input.NodeGroup[v] >= 0 ? groupBand[input.NodeGroup[v]] : -1;
		}

		scratch.BandCount = bands;
		EmptySizes(input, scratch);
	}

	/// <summary>The outermost band of <paramref name="band"/>, or -1 for no band.</summary>
	public static int Outermost(DreadScratch scratch, int band)
	{
		while (band >= 0 && scratch.BandParent[band] >= 0)
		{
			scratch.Check.Tick();
			band = scratch.BandParent[band];
		}

		return band;
	}

	/// <summary>
	/// The size of the frame of each group that holds no node, from the innermost out, because a group comes after the
	/// group that holds it.
	/// </summary>
	private static void EmptySizes(DreadInput input, DreadScratch scratch)
	{
		var groups = input.GroupCount;
		scratch.EmptyWidth = DreadScratch.Doubles(scratch.EmptyWidth, groups);
		scratch.EmptyHeight = DreadScratch.Doubles(scratch.EmptyHeight, groups);
		scratch.EmptyRow = DreadScratch.Doubles(scratch.EmptyRow, groups);
		scratch.EmptyTallest = DreadScratch.Doubles(scratch.EmptyTallest, groups);
		var width = scratch.EmptyWidth;
		var height = scratch.EmptyHeight;
		var row = scratch.EmptyRow;
		var tallest = scratch.EmptyTallest;
		Array.Fill(row, -1, 0, groups);
		Array.Clear(tallest, 0, groups);
		for (var g = groups - 1; g >= 0; g--)
		{
			scratch.Check.Tick();
			if (scratch.GroupBand[g] >= 0)
			{
				width[g] = 0;
				height[g] = 0;
				continue;
			}

			var padding = input.GroupPadding[g];
			if (row[g] < 0)
			{
				width[g] = input.GroupTitleWidth[g];
				height[g] = input.GroupTitleHeight[g];
			}
			else
			{
				width[g] = Math.Max(input.GroupTitleWidth[g], row[g] + 2 * padding);
				height[g] = input.GroupTitleHeight[g] + tallest[g] + 2 * padding;
			}

			var parent = input.GroupParent[g];
			if (parent >= 0)
			{
				row[parent] = row[parent] < 0 ? width[g] : row[parent] + input.NodeGap + width[g];
				tallest[parent] = Math.Max(tallest[parent], height[g]);
			}
		}
	}
}
