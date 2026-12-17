namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// DeathRattleDazzle's layered path, for the graphs the tree path does not take: cycles, edges past a tree, and groups.
/// It draws every edge as an orthogonal trace with a port and a track of its own.
/// </summary>
/// <remarks>
/// <para>
/// It is <c>LayeredLayout.Layout</c> of the research code of ipjohnson/SplashTheMusical#824 with <c>slides: false</c>
/// and without its second pass, which #824 lists as tried and dropped. The stages run in the research code's order,
/// each in a file of its own that names its sources: <see cref="DreadBands"/>, <see cref="DreadCycles"/>,
/// <see cref="DreadRanks"/>, <see cref="DreadItems"/>, <see cref="DreadOrder"/>, <see cref="DreadPorts"/>,
/// <see cref="DreadCross"/>, <see cref="DreadTracks"/> and <see cref="DreadRoutes"/>. The slide rules of the research
/// code's <c>Cleanup.cs</c> run after the routes there, and <see cref="DreadOptions.Slides"/> is their switch.
/// </para>
/// <para>
/// What it does not do, as the research code does not: frames for nested groups, room for labels in a top-to-bottom
/// graph with wide text, self loops, edges that end on a group, and node outlines other than the box. A self loop and an
/// edge that ends on a group get no route. #824 records that the research code draws a label touching something in
/// about 3% of diagrams, and two traces on one line in about 0.3%.
/// </para>
/// </remarks>
internal static class DreadLayered
{
	/// <summary>
	/// Lays out <paramref name="input"/> by the layered path with the buffers of <paramref name="scratch"/>, within the
	/// limits of <paramref name="options"/>, and gives the scratch's result. Throws <see cref="ArgumentException"/> when
	/// <see cref="DreadInput.Validate"/> refuses the graph, <see cref="DreadOptions.Validate"/> refuses the options, or
	/// the options ask for the slide rules.
	/// </summary>
	public static DreadResult Run(DreadInput input, DreadScratch scratch, DreadOptions options)
	{
		input.Validate();
		options.Validate();
		if (options.Slides)
		{
			throw new ArgumentException("The layered path has no slide rules, so it takes no options that ask for them.");
		}

		var result = scratch.Start(input);
		if (input.NodeCount == 0)
		{
			return result;
		}

		DreadBands.Run(input, scratch);
		DreadCycles.Run(input, scratch);
		DreadRanks.Run(input, scratch);
		DreadItems.Run(input, scratch);
		DreadOrder.Run(input, scratch, options);
		DreadPorts.Run(input, scratch);
		DreadCross.Run(input, scratch);
		DreadTracks.Run(input, scratch);
		DreadRoutes.Run(input, scratch, result);
		return result;
	}
}
