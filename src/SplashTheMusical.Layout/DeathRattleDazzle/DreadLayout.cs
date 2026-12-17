namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// DeathRattleDazzle's entry point. It draws a graph whose every component is a rooted tree, and that has no group, by
/// the tree path, <see cref="DreadTree"/>, and every other graph by the layered path, <see cref="DreadLayered"/>, with
/// the slide rules as the options ask.
/// </summary>
/// <remarks>
/// <para>
/// The research code of ipjohnson/SplashTheMusical#824 has the two paths and the forest test, <c>Forest.Classify</c>,
/// but no entry point that picks between them. Taking the tree path exactly when the test finds <c>Kind.Rooted</c> is
/// the plan's design for the engine, and our own. No paper is behind it.
/// </para>
/// <para>
/// Kinds of graph the research code does not take go to the layered path. A nested group gets a frame of its own inside
/// its parent's, and a group with no node a frame of its title's size, as <see cref="DreadBands"/> says. A self loop
/// gets no route, and nor does an edge that ends on a group, as the research code leaves such an edge out of its data,
/// until a later phase draws them. A pair of nodes that must share a rank, which the research code has no case of, goes
/// to the layered path, which does not yet hold the pair to one rank.
/// </para>
/// </remarks>
internal static class DreadLayout
{
	/// <summary>
	/// Lays out <paramref name="input"/> with the buffers of <paramref name="scratch"/>, within the limits of
	/// <paramref name="options"/>, and gives the scratch's result, which stays valid until the scratch's next layout.
	/// <paramref name="check"/> is the host's, which throws to stop the layout, or null for none. Throws
	/// <see cref="ArgumentException"/> when <see cref="DreadInput.Validate"/> refuses the graph or
	/// <see cref="DreadOptions.Validate"/> refuses the options, and <see cref="DreadTooLargeException"/> when the layered
	/// path would make more items, or the graph has more groups, than <see cref="DreadOptions.MostItems"/>.
	/// </summary>
	public static DreadResult Run(DreadInput input, DreadScratch scratch, DreadOptions options, DreadCheck? check = null)
	{
		input.Validate();
		options.Validate();
		scratch.Begin(check);
		scratch.Check.Now();
		if (scratch.Forest.Classify(input) == DreadForestKind.Rooted)
		{
			scratch.Check.Now();
			var result = scratch.Start(input);
			scratch.Tree.Layout(input, scratch.Forest, result, scratch.Check);
			return result;
		}

		return DreadLayered.Run(input, scratch, options, check);
	}
}
