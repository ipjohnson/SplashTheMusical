namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// Measures what a <see cref="PwtBox"/> holds besides boxes, such as a text, which the engine knows only by the index
/// in <see cref="PwtBox.Content"/>. The engine holds no text and no font, because InauguralSwim transpiles this folder
/// as a unit of its own.
/// </summary>
internal interface IPwtContent
{
	/// <summary>The narrowest the content can be, which for a text is its longest part that does not break.</summary>
	double MinWidth(int content);

	/// <summary>The width of the content when nothing makes it wrap.</summary>
	double MaxWidth(int content);

	/// <summary>The height of the content when it is <paramref name="width"/> wide.</summary>
	double Height(int content, double width);
}
