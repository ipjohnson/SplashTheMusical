namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layered path's port stage: each edge leaves and enters a node at a port of its own on the node's side, the
/// ports of a side follow the order of the items they lead to, and the node grows across its rank to hold them.
/// </summary>
/// <remarks>
/// <para>
/// It is the start of the part of <c>LayeredLayout.Layout</c> in the research code of ipjohnson/SplashTheMusical#824
/// that follows the comment that begins "Everything after the order is fixed". A port per edge is the research code's
/// own, from the owner's pick of ports of their own over a shared trunk on every row of the research's first sheet. No
/// paper is behind it.
/// </para>
/// <para>
/// The ports that leave a node are spread evenly, between the pitch and 20 apart. The ports that enter it are spread
/// by the labels their edges carry, so two labelled edges that end side by side leave room for both labels. The
/// research code sorts each node's segments in place with .NET's unstable sort, and so two edges between the same two
/// items keep .NET's order, which <see cref="DreadSort"/> repeats. Here the sorted segments are kept apart, in
/// <see cref="DreadScratch.PortOut"/> and <see cref="DreadScratch.PortIn"/>, because the order stage's lists stay in
/// the order of their index.
/// </para>
/// </remarks>
internal static class DreadPorts
{
	/// <summary>The least room a node keeps beyond its outermost ports, which the research code gives it.</summary>
	private const double NodeMargin = 16;

	/// <summary>The most room between two neighbouring ports that leave a node, which the research code gives it.</summary>
	private const double WidestStep = 20;

	/// <summary>The room between two labels whose edges end side by side, which the research code gives it.</summary>
	private const double LabelGap = 6;

	public static void Run(DreadInput input, DreadScratch scratch)
	{
		var n = input.NodeCount;
		var items = scratch.ItemCount;
		var segments = scratch.SegmentCount;
		var horizontal = input.Direction == DreadDirection.LeftToRight || input.Direction == DreadDirection.RightToLeft;
		var pitch = input.Pitch;
		scratch.SegmentFromPort = DreadScratch.Doubles(scratch.SegmentFromPort, segments);
		scratch.SegmentToPort = DreadScratch.Doubles(scratch.SegmentToPort, segments);
		scratch.PortOut = DreadScratch.Ints(scratch.PortOut, segments);
		scratch.PortIn = DreadScratch.Ints(scratch.PortIn, segments);
		var fromPort = scratch.SegmentFromPort;
		var toPort = scratch.SegmentToPort;
		var portOut = scratch.PortOut;
		var portIn = scratch.PortIn;
		Array.Clear(fromPort, 0, segments);
		Array.Clear(toPort, 0, segments);
		Array.Copy(scratch.ItemOut, portOut, segments);
		Array.Copy(scratch.ItemIn, portIn, segments);
		for (var v = 0; v < n; v++)
		{
			scratch.ItemBreadth[scratch.NodeItem[v]] = horizontal ? input.NodeHeight[v] : input.NodeWidth[v];
		}

		DreadBlocks.Flatten(scratch);

		var outStart = scratch.ItemOutStart;
		var inStart = scratch.ItemInStart;
		var most = 0;
		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			most = Math.Max(most, Math.Max(outStart[i + 1] - outStart[i], inStart[i + 1] - inStart[i]));
		}

		scratch.SortBlocks = DreadScratch.Ints(scratch.SortBlocks, most);
		scratch.SortKeys = DreadScratch.Doubles(scratch.SortKeys, most);
		scratch.PortOffset = DreadScratch.Doubles(scratch.PortOffset, most);
		var sortBlocks = scratch.SortBlocks;
		var sortKeys = scratch.SortKeys;
		var offsets = scratch.PortOffset;
		var place = scratch.ItemPlace;
		for (var i = 0; i < items; i++)
		{
			scratch.Check.Tick();
			if (scratch.ItemKind[i] != DreadItemKind.Node)
			{
				continue;
			}

			var k = outStart[i + 1] - outStart[i];
			for (var x = 0; x < k; x++)
			{
				sortBlocks[x] = portOut[outStart[i] + x];
				sortKeys[x] = place[scratch.SegmentTo[sortBlocks[x]]];
			}

			DreadSort.Sort(sortBlocks, sortKeys, k, false);
			Array.Copy(sortBlocks, 0, portOut, outStart[i], k);

			var entering = inStart[i + 1] - inStart[i];
			for (var x = 0; x < entering; x++)
			{
				sortBlocks[x] = portIn[inStart[i] + x];
				sortKeys[x] = place[scratch.SegmentFrom[sortBlocks[x]]];
			}

			DreadSort.Sort(sortBlocks, sortKeys, entering, false);
			Array.Copy(sortBlocks, 0, portIn, inStart[i], entering);

			// The research code's Math.Clamp to the pitch and 20, written so that a pitch over 20 keeps the ports a pitch
			// apart where the clamp throws.
			var breadth = scratch.ItemBreadth[i];
			var step = k > 1 ? Math.Max(pitch, Math.Min((breadth - NodeMargin) / (k - 1), WidestStep)) : 0;
			for (var x = 0; x < k; x++)
			{
				fromPort[portOut[outStart[i] + x]] = (x - (k - 1) / 2.0) * step;
			}

			var at = 0.0;
			if (entering > 0)
			{
				offsets[0] = 0;
			}

			for (var x = 1; x < entering; x++)
			{
				var a = scratch.SegmentLabelBreadth[portIn[inStart[i] + x - 1]];
				var b = scratch.SegmentLabelBreadth[portIn[inStart[i] + x]];
				at += Math.Max(pitch, a + b > 0 ? (a + b) / 2 + LabelGap : 0);
				offsets[x] = at;
			}

			for (var x = 0; x < entering; x++)
			{
				toPort[portIn[inStart[i] + x]] = offsets[x] - at / 2;
			}

			scratch.ItemBreadth[i] = Math.Max(breadth, Math.Max((k - 1) * step, at) + NodeMargin);
		}
	}
}
