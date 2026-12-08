using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough.Fill;

/// <summary>
/// roughjs 4.6.6's pattern fills: <c>getFiller</c> in <c>fillers/filler.ts</c>, <c>polygonHachureLines</c> in
/// <c>fillers/scan-line-hachure.ts</c>, and the <c>HachureFiller</c> and <c>HatchFiller</c> (<c>cross-hatch</c>).
/// The other styles are <see cref="ZigZagFiller"/>, <see cref="DotFiller"/>, <see cref="DashedFiller"/> and
/// <see cref="ZigZagLineFiller"/>. A style roughjs does not know is <c>hachure</c>.
/// </summary>
internal static class RoughFiller
{
	/// <summary>A filler's <c>fillPolygons</c>, which may rotate the polygons' points in place as <see cref="HachureFill"/> does.</summary>
	public static RoughOpSet FillPolygons(RoughPoint[][] polygonList, RoughOptions o) => o.FillStyle switch
	{
		"zigzag" => ZigZagFiller.FillPolygons(polygonList, o),
		"cross-hatch" => HatchFillPolygons(polygonList, o),
		"dots" => DotFiller.FillPolygons(polygonList, o),
		"dashed" => DashedFiller.FillPolygons(polygonList, o),
		"zigzag-line" => ZigZagLineFiller.FillPolygons(polygonList, o),
		_ => HachureFillPolygons(polygonList, o),
	};

	/// <summary>
	/// <c>polygonHachureLines</c>. With a roughness of 1 or more, a draw above 0.7 steps the scan by the gap instead of
	/// by 1. The draw is from the options' randomizer when it exists, and from <c>Math.random</c> when it does not or
	/// draws 0.
	/// </summary>
	public static List<RoughLine> PolygonHachureLines(RoughPoint[][] polygonList, RoughOptions o)
	{
		var angle = o.HachureAngle + 90;
		var gap = o.HachureGap;
		if (gap < 0)
		{
			gap = o.StrokeWidth * 4;
		}

		gap = JsMath.Round(Math.Max(gap, 0.1));
		var skipOffset = 1.0;
		if (o.Roughness >= 1)
		{
			var draw = o.Randomizer?.Next() ?? 0;
			if (draw == 0 || double.IsNaN(draw))
			{
				draw = o.MathRandom();
			}

			if (draw > 0.7)
			{
				skipOffset = gap;
			}
		}

		return HachureFill.Lines(polygonList, gap, angle, skipOffset == 0 || double.IsNaN(skipOffset) ? 1 : skipOffset, o.NodeMath, o.Check);
	}

	/// <summary><c>HachureFiller.renderLines</c>: each line drawn as a fill's double line.</summary>
	public static List<RoughOp> RenderLines(List<RoughLine> lines, RoughOptions o)
	{
		o.Budget.Add(lines.Count * StrokesPerLine(o));
		// Each stroke is a move and a curve.
		var ops = new List<RoughOp>(lines.Count * StrokesPerLine(o) * 2);
		foreach (var line in lines)
		{
			o.Check.Tick();
			RoughRenderer.DoubleLineFillOps(line.Start.X, line.Start.Y, line.End.X, line.End.Y, o, ops);
		}

		return ops;
	}

	/// <summary>The strokes <see cref="RoughRenderer.DoubleLineFillOps"/> draws per line.</summary>
	public static int StrokesPerLine(RoughOptions o) => o.DisableMultiStrokeFill ? 1 : 2;

	private static RoughOpSet HachureFillPolygons(RoughPoint[][] polygonList, RoughOptions o) =>
		new(RoughOpSetType.FillSketch, RenderLines(PolygonHachureLines(polygonList, o), o));

	private static RoughOpSet HatchFillPolygons(RoughPoint[][] polygonList, RoughOptions o)
	{
		var set = HachureFillPolygons(polygonList, o);
		var set2 = HachureFillPolygons(polygonList, o with { HachureAngle = o.HachureAngle + 90 });
		set.Ops.AddRange(set2.Ops);
		return set;
	}
}
