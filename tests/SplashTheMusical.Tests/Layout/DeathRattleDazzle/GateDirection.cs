namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The direction ranks follow each other in, in the order of the core's <c>LayoutDirection</c>, so a value of one is a
/// value of the other. It is our own, as the rest of the gate's model is.
/// </summary>
internal enum GateDirection
{
	TopToBottom,
	BottomToTop,
	LeftToRight,
	RightToLeft,
}
