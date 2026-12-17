namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// DeathRattleDazzle's layered path, for the graphs the tree path does not take: cycles, edges past a tree, and groups.
/// It draws every edge as an orthogonal trace with a port and a track of its own.
/// </summary>
/// <remarks>
/// <para>
/// It is <c>LayeredLayout.Layout</c> of the research code of ipjohnson/SplashTheMusical#824 without its second pass,
/// which #824 lists as tried and dropped. The stages run in the research code's order, each in a file of its own that
/// names its sources: <see cref="DreadBands"/>, <see cref="DreadCycles"/>, <see cref="DreadRanks"/>,
/// <see cref="DreadItems"/>, <see cref="DreadOrder"/>, <see cref="DreadPorts"/>, <see cref="DreadCross"/>,
/// <see cref="DreadTracks"/>, <see cref="DreadRoutes"/> and the slide rules of <see cref="DreadSlides"/>.
/// <see cref="DreadOptions.Slides"/> is the switch of the slide rules, as <c>slides</c> is the research code's, and
/// <see cref="DreadOptions.Work"/> gives them their work. The host's <see cref="DreadCheck"/> is called between the stages
/// and ticks in their loops, and the item stage throws <see cref="DreadTooLargeException"/> for a graph that would make
/// more than <see cref="DreadOptions.MostItems"/> items.
/// </para>
/// <para>
/// It frames every group, at every depth, which the research code does not: <see cref="DreadBands"/> says how. When the
/// research code's order passes the frame of a group that holds neither end of a segment's edge, and
/// <see cref="DreadOptions.ClearFrames"/> is set, the item and order stages run again with frames kept clear: compaction
/// parts an edge from a shared dummy in such a group, <see cref="DreadGroupOrder"/> and <see cref="DreadSides"/> give the
/// order search a start that passes no such frame where an order of the ranks allows it, and the cost charges each pass.
/// A graph whose research order passes none keeps the research code's drawing. Some graphs have no order that passes
/// none, such as three groups on the same ranks with an edge between each pair, and then the cuts of
/// <see cref="DreadSides"/> keep the passes few. This is our own. What it
/// does not do, as the research code does not: room for labels in a top-to-bottom graph with wide text, self loops,
/// edges that end on a group, and node outlines other than the box. A self loop and an edge that ends on a group get no
/// route. #824 records that the research code draws a label touching something in
/// about 3% of diagrams, and two traces on one line in about 0.3%.
/// </para>
/// </remarks>
internal static class DreadLayered
{
	/// <summary>
	/// Lays out <paramref name="input"/> by the layered path with the buffers of <paramref name="scratch"/>, within the
	/// limits of <paramref name="options"/>, and gives the scratch's result. <paramref name="check"/> is the host's, which
	/// throws to stop the layout, or null for none, and is called between the stages. Throws
	/// <see cref="ArgumentException"/> when <see cref="DreadInput.Validate"/> refuses the graph or
	/// <see cref="DreadOptions.Validate"/> refuses the options, and <see cref="DreadTooLargeException"/> when the graph
	/// would make more items, or has more groups, than <see cref="DreadOptions.MostItems"/>.
	/// </summary>
	public static DreadResult Run(DreadInput input, DreadScratch scratch, DreadOptions options, DreadCheck? check = null)
	{
		input.Validate();
		options.Validate();
		scratch.Begin(check);
		var now = scratch.Check;
		now.Now();

		var result = scratch.Start(input);
		if (input.GroupCount > options.MostItems)
		{
			throw new DreadTooLargeException("groups", input.GroupCount, options.MostItems);
		}

		DreadBands.Run(input, scratch);
		now.Now();
		if (input.NodeCount == 0)
		{
			DreadRoutes.Empties(input, scratch, result);
			return result;
		}

		DreadCycles.Run(input, scratch);
		now.Now();
		DreadRanks.Run(input, scratch);
		now.Now();
		DreadItems.Run(input, scratch, options);
		now.Now();
		DreadOrder.Run(input, scratch, options);
		now.Now();
		if (options.ClearFrames && scratch.BandCount > 0 && DreadCost.Passes(scratch) > 0)
		{
			scratch.ClearFrames = true;
			DreadItems.Run(input, scratch, options);
			now.Now();
			DreadOrder.Run(input, scratch, options);
			now.Now();
		}

		DreadPorts.Run(input, scratch);
		now.Now();
		DreadCross.Run(input, scratch);
		now.Now();
		DreadTracks.Run(input, scratch, options);
		now.Now();
		DreadRoutes.Run(input, scratch, result);
		if (options.Slides)
		{
			now.Now();
			DreadSlides.Run(input, scratch, result, options);
		}

		return result;
	}
}
