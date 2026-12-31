namespace SplashTheMusical.Rendering.Shapes;

internal readonly struct ShapePoint(double x, double y)
{
	public double X { get; init; } = x;

	public double Y { get; init; } = y;
}
