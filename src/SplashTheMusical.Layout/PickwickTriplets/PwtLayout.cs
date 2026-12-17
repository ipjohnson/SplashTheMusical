namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>PickwickTriplets, the engine of the layout <c>mockup</c>: it gives every box of a tree its place.</summary>
internal static class PwtLayout
{
	/// <summary>
	/// Places <paramref name="root"/> and every box under it. The root is <paramref name="width"/> wide, and
	/// <paramref name="height"/> tall when <paramref name="hasHeight"/> is set, or else as tall as what it holds.
	/// </summary>
	public static void Run(PwtBox root, double width, double height, bool hasHeight, IPwtContent content)
	{
		root.X = 0;
		root.Y = 0;
		PwtFlex.Place(root, width, height, hasHeight, content);
		PwtPositioned.Run(root, content);
	}
}
