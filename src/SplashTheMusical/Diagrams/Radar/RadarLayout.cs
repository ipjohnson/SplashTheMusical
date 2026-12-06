using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// The layout of a radar chart, as <c>draw</c> in <c>renderer.ts</c> places it: the graticule, the axes and their
/// labels, the curves, the legend and the title, in a group translated to the middle of the chart.
/// </summary>
public sealed class RadarLayout : DiagramLayout
{
	internal RadarLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The centre of the chart, which the group of the chart is translated to.</summary>
	internal ShapePoint Center { get; init; }

	/// <summary>The <c>graticule</c> option: circles, or polygons through the axes.</summary>
	internal RadarGraticule Graticule { get; init; }

	/// <summary>The radius of each tick's circle or polygon, from the centre out.</summary>
	internal double[] Rings { get; init; } = [];

	/// <summary>The unit direction of each axis, which a polygon of <see cref="Rings"/> passes through at its radius.</summary>
	internal ShapePoint[] RingDirections { get; init; } = [];

	internal RadarAxisDrawing[] Axes { get; init; } = [];

	/// <summary>The curves <c>drawCurves</c> draws: those with one value per axis.</summary>
	internal RadarCurveDrawing[] Curves { get; init; } = [];

	/// <summary>The legend entries, one per curve drawn or not, or none when <c>showLegend</c> is false.</summary>
	internal RadarLegendDrawing[] Legend { get; init; } = [];

	/// <summary>
	/// The text of the title element: the <c>title</c> statement's, or else the front matter's, which mermaid.js sets
	/// before the parse. It is empty when the diagram has neither.
	/// </summary>
	internal string Title { get; init; } = "";

	/// <summary>The <c>y</c> of the title, relative to <see cref="Center"/>.</summary>
	internal double TitleY { get; init; }

	/// <summary><c>curveTension</c>, the tension of the closed curves.</summary>
	internal double CurveTension { get; init; }
}

/// <summary>A <c>line.radarAxisLine</c> from the centre and its <c>text.radarAxisLabel</c>.</summary>
/// <param name="End">The line's end, relative to the centre.</param>
/// <param name="LabelAt">The label's <c>x</c> and <c>y</c>, relative to the centre.</param>
/// <param name="Anchor">The label's <c>text-anchor</c>: <c>start</c>, <c>middle</c> or <c>end</c>.</param>
/// <param name="Baseline">The label's <c>dominant-baseline</c>: <c>hanging</c>, <c>auto</c> or <c>central</c>.</param>
internal readonly record struct RadarAxisDrawing(string Label, ShapePoint End, ShapePoint LabelAt, string Anchor, string Baseline);

/// <summary>
/// A <c>path</c> or <c>polygon</c> of class <c>radarCurve-N</c>, through a point per axis.
/// </summary>
/// <param name="Index">The curve's index among all the curves, which names its class.</param>
/// <param name="Points">The point on each axis, relative to the centre.</param>
internal readonly record struct RadarCurveDrawing(int Index, string Label, ShapePoint[] Points);

/// <summary>A legend entry: a group with a 12 by 12 <c>rect</c> of class <c>radarLegendBox-N</c> and the curve's label.</summary>
/// <param name="Index">The curve's index, which names the swatch's class.</param>
/// <param name="At">The group's translation, relative to the centre.</param>
internal readonly record struct RadarLegendDrawing(int Index, string Label, ShapePoint At);

/// <summary>
/// <c>closedRoundCurve</c> of <c>renderer.ts</c>: a closed Catmull-Rom curve through the points as cubic Béziers, whose
/// control points are each point moved by <paramref name="Tension"/> times the vector between its neighbours.
/// </summary>
internal readonly record struct RadarCurvePath(ShapePoint[] Points, double Tension) : ISvgValue
{
	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		var n = Points.Length;
		text.Append("M");
		text.Append(Points[0].X);
		text.Append(",");
		text.Append(Points[0].Y);
		for (var i = 0; i < n; i++)
		{
			var (c1, c2, end) = Segment(i);
			text.Append(" C");
			text.Append(c1.X);
			text.Append(",");
			text.Append(c1.Y);
			text.Append(" ");
			text.Append(c2.X);
			text.Append(",");
			text.Append(c2.Y);
			text.Append(" ");
			text.Append(end.X);
			text.Append(",");
			text.Append(end.Y);
		}

		text.Append(" Z");
		written = text.Length;
		return !text.Overflowed;
	}

	/// <summary>The control points and the end of the segment from point <paramref name="i"/> to the next.</summary>
	public (ShapePoint Control1, ShapePoint Control2, ShapePoint End) Segment(int i)
	{
		var n = Points.Length;
		var p0 = Points[(i - 1 + n) % n];
		var p1 = Points[i];
		var p2 = Points[(i + 1) % n];
		var p3 = Points[(i + 2) % n];
		var c1 = new ShapePoint(p1.X + ((p2.X - p0.X) * Tension), p1.Y + ((p2.Y - p0.Y) * Tension));
		var c2 = new ShapePoint(p2.X - ((p3.X - p1.X) * Tension), p2.Y - ((p3.Y - p1.Y) * Tension));
		return (c1, c2, p2);
	}

	public override string ToString() => SvgText.Format(this);
}

/// <summary>The <c>points</c> of a graticule polygon: the point at <paramref name="Radius"/> on each direction.</summary>
internal readonly record struct RadarRingPoints(ShapePoint[] Directions, double Radius) : ISvgValue
{
	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		for (var i = 0; i < Directions.Length; i++)
		{
			if (i > 0)
			{
				text.Append(" ");
			}

			text.Append(Radius * Directions[i].X);
			text.Append(",");
			text.Append(Radius * Directions[i].Y);
		}

		written = text.Length;
		return !text.Overflowed;
	}

	public override string ToString() => SvgText.Format(this);
}
