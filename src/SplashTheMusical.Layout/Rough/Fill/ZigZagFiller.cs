namespace SplashTheMusical.Layout.Rough.Fill;

/// <summary>roughjs 4.6.6's <c>ZigZagFiller</c>: two lines from either side of each hachure line's start to its end.</summary>
internal static class ZigZagFiller
{
	public static RoughOpSet FillPolygons(RoughPoint[][] polygonList, RoughOptions o)
	{
		var gap = o.HachureGap;
		if (gap < 0)
		{
			gap = o.StrokeWidth * 4;
		}

		gap = Math.Max(gap, 0.1);
		var lines = RoughFiller.PolygonHachureLines(polygonList, new RoughOptions(o) { HachureGap = gap });
		var zigZagAngle = Math.PI / 180 * o.HachureAngle;
		var zigzagLines = new List<RoughLine>(lines.Count * 2);
		var dgx = gap * 0.5 * FillMath.Cos(zigZagAngle, o.NodeMath);
		var dgy = gap * 0.5 * FillMath.Sin(zigZagAngle, o.NodeMath);
		foreach (var line in lines)
		{
			var length = line.Length;
			if (length != 0 && !double.IsNaN(length))
			{
				var (p1, p2) = (line.Start, line.End);
				zigzagLines.Add(new RoughLine(new RoughPoint(p1.X - dgx, p1.Y + dgy), p2));
				zigzagLines.Add(new RoughLine(new RoughPoint(p1.X + dgx, p1.Y - dgy), p2));
			}
		}

		return new RoughOpSet(RoughOpSetType.FillSketch, RoughFiller.RenderLines(zigzagLines, o));
	}
}
