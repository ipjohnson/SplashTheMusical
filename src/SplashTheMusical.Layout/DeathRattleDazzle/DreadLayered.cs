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
/// <see cref="DreadOptions.Slides"/> is the switch of the slide rules, as <c>slides</c> is the research code's, and a
/// crowded graph gives them <see cref="DreadOptions.CrowdedSlideWork"/> of work, as the research code does.
/// </para>
/// <para>
/// It frames every group, at every depth, which the research code does not: <see cref="DreadBands"/> says how. What it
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
	/// limits of <paramref name="options"/>, and gives the scratch's result. Throws <see cref="ArgumentException"/> when
	/// <see cref="DreadInput.Validate"/> refuses the graph or <see cref="DreadOptions.Validate"/> refuses the options.
	/// </summary>
	public static DreadResult Run(DreadInput input, DreadScratch scratch, DreadOptions options)
	{
		input.Validate();
		options.Validate();

		var result = scratch.Start(input);
		DreadBands.Run(input, scratch);
		if (input.NodeCount == 0)
		{
			DreadRoutes.Empties(input, scratch, result);
			return result;
		}

		DreadCycles.Run(input, scratch);
		DreadRanks.Run(input, scratch);
		DreadItems.Run(input, scratch);
		DreadOrder.Run(input, scratch, options);
		DreadPorts.Run(input, scratch);
		DreadCross.Run(input, scratch);
		DreadTracks.Run(input, scratch);
		DreadRoutes.Run(input, scratch, result);
		if (options.Slides)
		{
			DreadSlides.Run(input, scratch, result, options, scratch.ItemCount > options.CrowdedItems ? options.CrowdedSlideWork : 0);
		}

		return result;
	}
}
