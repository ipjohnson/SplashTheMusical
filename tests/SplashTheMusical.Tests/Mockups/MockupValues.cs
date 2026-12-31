using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>The fields of a style's values as tuples, so a check compares them and its failure shows them.</summary>
internal static class MockupValues
{
	public static (double R, double G, double B, double A, bool Current) Fields(this MockupColor color) => (color.R, color.G, color.B, color.A, color.Current);

	public static (PwtUnit Unit, double Value) Fields(this MockupLength length) => (length.Unit, length.Value);

	/// <summary>The fields of the opaque colour <paramref name="rgb"/>, such as <c>0x1565c0</c>.</summary>
	public static (double R, double G, double B, double A, bool Current) Rgb(int rgb) => ((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF, 1, false);
}
