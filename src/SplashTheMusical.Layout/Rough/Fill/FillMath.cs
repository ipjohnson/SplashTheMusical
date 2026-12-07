using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough.Fill;

/// <summary>
/// The <c>Math</c> functions of the fills, as <see cref="RoughOptions.NodeMath"/> chooses them. A fill rounds and
/// floors values its sines and cosines give, so their last bit can add or drop a line or a dash.
/// </summary>
internal static class FillMath
{
	public static double Sin(double x, bool nodeMath) => nodeMath ? JsMath.Sin(x) : JsMath.ChromiumSin(x);

	public static double Cos(double x, bool nodeMath) => nodeMath ? JsMath.Cos(x) : JsMath.ChromiumCos(x);

	/// <summary><c>Math.atan</c>, which V8 computes with fdlibm in Node and in Chromium.</summary>
	public static double Atan(double x) => JsMath.Atan(x);
}
