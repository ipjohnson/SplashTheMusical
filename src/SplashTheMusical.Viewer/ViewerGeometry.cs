namespace SplashTheMusical.Viewer;

/// <summary>A point, in the diagram's units or in the viewer's pixels as the member that takes or gives it says.</summary>
public sealed record ViewerPoint(double X, double Y);

/// <summary>The size of the viewer's box in pixels.</summary>
public sealed record ViewerSize(double Width, double Height);

/// <summary>
/// A box with its left, its top and its size, such as a diagram's <c>viewBox</c> or an element's bounds. A negative
/// width or height is read as 0.
/// </summary>
public sealed record ViewerRect(double X, double Y, double Width, double Height)
{
	public double Right => X + Math.Max(Width, 0);

	public double Bottom => Y + Math.Max(Height, 0);

	/// <summary>Whether the point is inside the box or on its edge.</summary>
	public bool Contains(double x, double y) => x >= X && x <= Right && y >= Y && y <= Bottom;

	/// <summary>Whether the two boxes share a point, an edge included.</summary>
	public bool Intersects(ViewerRect other) => other.X <= Right && other.Right >= X && other.Y <= Bottom && other.Bottom >= Y;

	/// <summary>The least box that holds both.</summary>
	public ViewerRect Union(ViewerRect other)
	{
		var left = Math.Min(X, other.X);
		var top = Math.Min(Y, other.Y);
		return new ViewerRect(left, top, Math.Max(Right, other.Right) - left, Math.Max(Bottom, other.Bottom) - top);
	}
}
