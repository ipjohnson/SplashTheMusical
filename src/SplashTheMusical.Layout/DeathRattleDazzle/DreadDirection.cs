namespace SplashTheMusical.Layout.Dread;

/// <summary>
/// The direction ranks follow each other in, in the order of the core's <c>LayoutDirection</c>, so a value of one is a
/// value of the other. It is our own, as the rest of the dread engine's model is.
/// </summary>
internal enum DreadDirection
{
	TopToBottom,
	BottomToTop,
	LeftToRight,
	RightToLeft,
}
