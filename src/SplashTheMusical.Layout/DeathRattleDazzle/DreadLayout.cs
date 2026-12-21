namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// DeathRattleDazzle's entry point. It draws a graph whose every component is a rooted tree, and that has no group and
/// nothing else the tree path does not keep, by the tree path, <see cref="DreadTree"/>, and every other graph by the layered path, <see cref="DreadLayered"/>, with
/// the slide rules as the options ask.
/// </summary>
/// <remarks>
/// <para>
/// The research code of ipjohnson/SplashTheMusical#824 has the two paths and the forest test, <c>Forest.Classify</c>,
/// but no entry point that picks between them. Taking the tree path exactly when the test finds <c>Kind.Rooted</c> is
/// the plan's design for the engine, and our own. No paper is behind it.
/// </para>
/// <para>
/// Kinds of graph the research code does not take go to the layered path, which draws every graph a
/// <see cref="DreadInput"/> holds. A nested group gets a frame of its own inside its parent's, and a group with no node a
/// frame of its title's size, as <see cref="DreadBands"/> says. A self loop, two or more edges between one pair of
/// nodes, an edge that ends on a group, a pair of nodes that must share a rank, an edge of a least length over one rank
/// and a label at an edge's head or tail each send a graph to the layered path, because the tree path keeps none of them,
/// and <see cref="DreadLayered"/> names the stage that draws each. An invisible edge is laid out by either path as any
/// edge is, so its ends are placed by it.
/// </para>
/// <para>
/// A group's own direction, <see cref="DreadInput.GroupDirection"/>, is not honoured: a group is laid out in the graph's
/// direction, as everything else is.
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
	public static DreadResult Run(DreadInput input, DreadScratch scratch, DreadOptions options, DreadCheck? check = null) =>
		Run(input, scratch, options, check, null);

	/// <summary>
	/// <see cref="Run(DreadInput, DreadScratch, DreadOptions, DreadCheck?)"/> with the holds of a caller that lays out
	/// one level at a time, which take the layered path, or with none. Throws <see cref="ArgumentException"/> too when
	/// <see cref="DreadHolds.Validate"/> refuses the holds for the graph.
	/// </summary>
	public static DreadResult Run(DreadInput input, DreadScratch scratch, DreadOptions options, DreadCheck? check, DreadHolds? holds)
	{
		input.Validate();
		options.Validate();
		if (holds is not null)
		{
			holds.Validate(input);
		}

		scratch.Begin(check);
		scratch.Holds = holds;
		scratch.Check.Now();
		if (holds is null && scratch.Forest.Classify(input) == DreadForestKind.Rooted)
		{
			scratch.Check.Now();
			var result = scratch.Start(input);
			scratch.Tree.Layout(input, scratch.Forest, result, scratch.Check);
			return result;
		}

		return DreadLayered.Run(input, scratch, options, check);
	}
}
