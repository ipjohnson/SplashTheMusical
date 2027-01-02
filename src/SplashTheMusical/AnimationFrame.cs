namespace SplashTheMusical;

/// <summary>
/// The state of an <see cref="AnimatedSvg"/>'s layers at a time of the cycle, which <see cref="AnimatedSvg.StateAt"/>
/// gives a player that draws the base and the layers itself, such as the Flutter viewer's. It is what
/// <see cref="AnimatedSvg.FrameAt"/> writes into the still, as values.
/// </summary>
public sealed class AnimationFrame
{
	internal AnimationFrame(AnimationView? view, IReadOnlyList<AnimationLayerFrame> layers)
	{
		View = view;
		Layers = layers;
	}

	/// <summary>
	/// The transform a close focus gives the base and every layer but the <see cref="AnimatedLayer.Fixed"/> ones, or
	/// <c>null</c> when the view is at rest.
	/// </summary>
	public AnimationView? View { get; }

	/// <summary>The state of each layer of <see cref="AnimatedSvg.Layers"/>, by its index.</summary>
	public IReadOnlyList<AnimationLayerFrame> Layers { get; }
}

/// <summary>The view's transform: a point <c>p</c> of the diagram is drawn at <c>(X, Y) + Scale · p</c>.</summary>
public sealed record AnimationView(double X, double Y, double Scale)
{
	/// <summary>
	/// The part of the root's view box the moved layers are drawn in, which cuts them off at its edge, or <c>null</c> for
	/// all of it. A diagram with a title, notes or sources around its picture has one, the picture's.
	/// </summary>
	public AnimationBox? Box { get; init; }
}

/// <summary>
/// A 2D affine transform. The point <c>(x, y)</c> goes to <c>(A·x + C·y + E, B·x + D·y + F)</c>, as an SVG
/// <c>matrix(A, B, C, D, E, F)</c> takes it.
/// </summary>
public sealed record AnimationMatrix(double A, double B, double C, double D, double E, double F);

/// <summary>One layer's state at a time.</summary>
/// <param name="Opacity">The layer's opacity, from 0 to 1, applied to the layer as a group.</param>
/// <param name="Transform">The layer's translate and its scale about its centre in the root's coordinates, or <c>null</c> at rest.</param>
/// <param name="Paint">
/// The paint of the layer's shape, <see cref="AnimatedLayer.Shape"/>, when a track changes it from the still's, or
/// <c>null</c>. The player draws the shape with it in place of the shape's SVG.
/// </param>
/// <param name="Marks">The running travels' highlights and dots, drawn after the shape's markers, in the shape's coordinates.</param>
public sealed record AnimationLayerFrame(double Opacity, AnimationMatrix? Transform, AnimationShapePaint? Paint, IReadOnlyList<AnimationMark> Marks);

/// <summary>The paint of a layer's shape at a time.</summary>
/// <param name="Fill">The fill as <c>#rrggbb</c>, or <c>null</c> for none.</param>
/// <param name="FillOpacity">The fill's opacity, from 0 to 1.</param>
/// <param name="Stroke">The stroke as <c>#rrggbb</c>, or <c>null</c> for none.</param>
/// <param name="StrokeOpacity">The stroke's opacity, from 0 to 1.</param>
/// <param name="StrokeWidth">The stroke's width in the shape's coordinates.</param>
/// <param name="Dashes">The dash array, or <c>null</c> for a solid stroke.</param>
/// <param name="DashOffset">Where along the dash array the path starts.</param>
public sealed record AnimationShapePaint(string? Fill, double FillOpacity, string? Stroke, double StrokeOpacity, double StrokeWidth, IReadOnlyList<double>? Dashes, double DashOffset);

/// <summary>A running travel's highlight and dot, either of which may be absent.</summary>
public sealed record AnimationMark(AnimationHighlightStroke? Highlight, AnimationDotFill? Dot);

/// <summary>A travel's highlight: a stroke of <paramref name="Path"/>, dashed to end at the dot while the travel runs.</summary>
/// <param name="Path">The path data in the shape's coordinates, reversed for a reverse travel when it can be.</param>
/// <param name="Stroke">The colour as <c>#rrggbb</c>.</param>
/// <param name="Opacity">The stroke's opacity, from 0 to 1.</param>
/// <param name="Width">The stroke's width. Its ends are round.</param>
/// <param name="Dashes">The dash array, or <c>null</c> when the whole path is drawn.</param>
/// <param name="DashOffset">Where along the dash array the path starts.</param>
public sealed record AnimationHighlightStroke(string Path, string Stroke, double Opacity, double Width, IReadOnlyList<double>? Dashes, double DashOffset);

/// <summary>A travel's dot: a circle in the shape's coordinates.</summary>
/// <param name="Fill">The colour as <c>#rrggbb</c>.</param>
/// <param name="Opacity">The fill's opacity, from 0 to 1.</param>
public sealed record AnimationDotFill(double X, double Y, double Radius, string Fill, double Opacity);

/// <summary>
/// The shape of a layer that a track paints, dashes or travels, cut out of the layer: the layer's SVG before it, the
/// shape alone, its markers and the rest, each with the layer's root, so a player draws them in that order with the shape
/// redrawn and the marks after the markers.
/// </summary>
/// <param name="Before">The layer's elements before the shape.</param>
/// <param name="ShapeSvg">The shape's element alone.</param>
/// <param name="Markers">The elements after the shape that end with its markers.</param>
/// <param name="After">The rest of the layer.</param>
/// <param name="Name">The shape's element name, such as <c>path</c>, <c>line</c> or <c>rect</c>. A <c>line</c> has no fill.</param>
/// <param name="Outline">The shape's outline as path data in its own coordinates.</param>
/// <param name="ToRoot">The transform from the shape's coordinates to the root's.</param>
public sealed record AnimatedShape(string Before, string ShapeSvg, string Markers, string After, string Name, string Outline, AnimationMatrix ToRoot);
