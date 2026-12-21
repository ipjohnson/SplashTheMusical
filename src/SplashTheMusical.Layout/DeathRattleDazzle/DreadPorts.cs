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
/// <para>
/// Three things are our own. A node keeps room across its rank beyond its box, on the side after its centre, for its
/// self loops and their labels, so its ports and its box keep the centre they would have without it. A frame node of
/// <see cref="DreadEnds"/>, which is the frame of a group, keeps its size and spreads its ports evenly inside it. A
/// label at an edge's head or tail sits beside its trace, so the ports that enter or leave a node keep room for it as
/// the ports that enter a node keep room for a centre label.
/// </para>
/// </remarks>
internal static class DreadPorts
{
	/// <summary>The least room a node keeps beyond its outermost ports, which the research code gives it.</summary>
	private const double NodeMargin = 16;

	/// <summary>The most room between two neighbouring ports that leave a node, which the research code gives it.</summary>
	private const double WidestStep = 20;

	/// <summary>The room between two labels whose edges end side by side, which the research code gives it.</summary>
	public const double LabelGap = 6;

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
		var holds = scratch.Holds;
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

		LoopRooms(input, scratch, horizontal);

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
			// apart where the clamp throws. A frame node spreads them over its breadth.
			var breadth = scratch.ItemBreadth[i];
			var given = holds is not null && holds.NodePortsGiven is not null && holds.NodePortsGiven[scratch.ItemNode[i]];
			var fixedSize = scratch.NodeFixed[scratch.ItemNode[i]] || given;

			// A pinned node takes its ports a pitch apart with no room beyond them.
			var tight = holds is not null && holds.NodePin is not null && holds.NodePin[scratch.ItemNode[i]] != 0;
			var step = tight ? pitch : fixedSize ? breadth / Math.Max(k, 1) : k > 1 ? Math.Max(pitch, Math.Min((breadth - NodeMargin) / (k - 1), WidestStep)) : 0;
			var tails = false;
			for (var x = 0; x < k; x++)
			{
				fromPort[portOut[outStart[i] + x]] = (x - (k - 1) / 2.0) * step;
				tails = tails || scratch.SegmentNearFromBreadth[portOut[outStart[i] + x]] > 0;
			}

			// A label at an edge's tail sits beside its trace, so the ports that leave a node with one keep room for it.
			var spread = (k - 1) * step;
			if (tails && !fixedSize)
			{
				var across = 0.0;
				offsets[0] = 0;
				for (var x = 1; x < k; x++)
				{
					var a = TailRoom(scratch, portOut[outStart[i] + x - 1]);
					var b = TailRoom(scratch, portOut[outStart[i] + x]);
					across += Math.Max(step, a + b > 0 ? (a + b) / 2 + LabelGap : 0);
					offsets[x] = across;
				}

				for (var x = 0; x < k; x++)
				{
					fromPort[portOut[outStart[i] + x]] = offsets[x] - across / 2;
				}

				spread = across;
			}

			var at = 0.0;
			if (entering > 0)
			{
				offsets[0] = 0;
			}

			for (var x = 1; x < entering; x++)
			{
				var a = Room(scratch, portIn[inStart[i] + x - 1]);
				var b = Room(scratch, portIn[inStart[i] + x]);
				at += fixedSize ? breadth / entering : Math.Max(pitch, a + b > 0 ? (a + b) / 2 + LabelGap : 0);
				offsets[x] = at;
			}

			var room = scratch.NodeLoopRoom[scratch.ItemNode[i]];
			for (var x = 0; x < entering; x++)
			{
				toPort[portIn[inStart[i] + x]] = offsets[x] - at / 2 - room / 2;
			}

			if (room > 0)
			{
				for (var x = 0; x < k; x++)
				{
					fromPort[portOut[outStart[i] + x]] -= room / 2;
				}
			}

			if (given)
			{
				Given(holds!, scratch, outStart[i], k, portOut, fromPort, true);
				Given(holds!, scratch, inStart[i], entering, portIn, toPort, false);
			}

			var held = tight ? Math.Max(breadth, Math.Max(spread, at)) : fixedSize ? breadth : Math.Max(breadth, Math.Max(spread, at) + NodeMargin);
			scratch.ItemBreadth[i] = held + room;
		}
	}

	/// <summary>
	/// Gives the <paramref name="count"/> segments of one side of a node of <see cref="DreadHolds.NodePortsGiven"/>, from
	/// <paramref name="start"/> in <paramref name="ports"/>, the places the input names for the ends of their edges
	/// there, and puts the segments in the order of their places. A segment whose edge names no place keeps the place it
	/// has. A turned edge leaves by its target, so its end at a side it leaves is its target's.
	/// </summary>
	private static void Given(DreadHolds holds, DreadScratch scratch, int start, int count, int[] ports, double[] place, bool leaving)
	{
		for (var x = 0; x < count; x++)
		{
			scratch.Check.Tick();
			var s = ports[start + x];
			var e = scratch.SegmentEdge[s];
			var given = leaving != scratch.EdgeTurned[e] ? holds.EdgeSourcePort : holds.EdgeTargetPort;
			if (given is not null && !double.IsNaN(given[e]))
			{
				place[s] = given[e];
			}
		}

		for (var x = 1; x < count; x++)
		{
			var s = ports[start + x];
			var y = x - 1;
			while (y >= 0 && place[ports[start + y]] > place[s])
			{
				scratch.Check.Tick();
				ports[start + y + 1] = ports[start + y];
				y--;
			}

			ports[start + y + 1] = s;
		}
	}

	/// <summary>
	/// The breadth across the ranks segment <paramref name="s"/> keeps for its labels where it enters its node: its centre
	/// label's, and on one side of that the label at its head with a gap.
	/// </summary>
	private static double Room(DreadScratch scratch, int s)
	{
		var head = scratch.SegmentNearToBreadth[s];
		return scratch.SegmentLabelBreadth[s] + (head > 0 ? 2 * (LabelGap + head) : 0);
	}

	/// <summary>The breadth segment <paramref name="s"/> keeps where it leaves its node for the label at its tail, on one side of it with a gap.</summary>
	private static double TailRoom(DreadScratch scratch, int s)
	{
		var tail = scratch.SegmentNearFromBreadth[s];
		return tail > 0 ? 2 * (LabelGap + tail) : 0;
	}

	/// <summary>
	/// Gives each node in <see cref="DreadScratch.NodeLoopRoom"/> the room its self loops take beyond its box across its
	/// rank: a pitch for each loop, and each loop's labels side by side with a <see cref="LabelGap"/> before each. A loop
	/// of a group's frame, <see cref="DreadScratch.EdgeFrameLoop"/>, takes no room of its node.
	/// </summary>
	private static void LoopRooms(DreadInput input, DreadScratch scratch, bool horizontal)
	{
		var n = input.NodeCount;
		scratch.NodeLoopRoom = DreadScratch.Doubles(scratch.NodeLoopRoom, n);
		var room = scratch.NodeLoopRoom;
		Array.Clear(room, 0, n);
		for (var e = 0; e < input.EdgeCount; e++)
		{
			scratch.Check.Tick();
			var v = input.EdgeSource[e];
			if (v < 0 || v != input.EdgeTarget[e] || scratch.EdgeFrameLoop[e] >= 0)
			{
				continue;
			}

			room[v] += input.Pitch;
			for (var slot = 0; slot < DreadInput.LabelSlots; slot++)
			{
				var label = e * DreadInput.LabelSlots + slot;
				if (input.LabelShown[label])
				{
					room[v] += LabelGap + (horizontal ? input.LabelHeight[label] : input.LabelWidth[label]);
				}
			}
		}
	}
}
