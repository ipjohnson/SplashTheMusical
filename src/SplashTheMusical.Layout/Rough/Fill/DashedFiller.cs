namespace SplashTheMusical.Layout.Rough.Fill;

/// <summary>roughjs 4.6.6's <c>DashedFiller</c>: each hachure line cut into dashes of <c>dashOffset</c> with gaps of <c>dashGap</c>, centred on the line.</summary>
internal static class DashedFiller
{
	public static RoughOpSet FillPolygons(RoughPoint[][] polygonList, RoughOptions o) =>
		new(RoughOpSetType.FillSketch, DashedLine(RoughFiller.PolygonHachureLines(polygonList, o), o));

	private static List<RoughOp> DashedLine(List<RoughLine> lines, RoughOptions o)
	{
		var offset = o.DashOffset < 0 ? (o.HachureGap < 0 ? o.StrokeWidth * 4 : o.HachureGap) : o.DashOffset;
		var gap = o.DashGap < 0 ? (o.HachureGap < 0 ? o.StrokeWidth * 4 : o.HachureGap) : o.DashGap;
		var ops = new List<RoughOp>();
		foreach (var line in lines)
		{
			var length = line.Length;
			var count = Math.Floor(length / (offset + gap));
			var startOffset = (length + gap - count * (offset + gap)) / 2;
			var (p1, p2) = line.Start.X > line.End.X ? (line.End, line.Start) : (line.Start, line.End);
			var alpha = FillMath.Atan((p2.Y - p1.Y) / (p2.X - p1.X));
			var cos = FillMath.Cos(alpha, o.NodeMath);
			var sin = FillMath.Sin(alpha, o.NodeMath);
			o.Budget.Add(count * RoughFiller.StrokesPerLine(o));
			for (var i = 0; i < count; i++)
			{
				o.Check.Tick();
				var lstart = i * (offset + gap);
				var lend = lstart + offset;
				var startX = p1.X + lstart * cos + startOffset * cos;
				var startY = p1.Y + lstart * sin + startOffset * sin;
				var endX = p1.X + lend * cos + startOffset * cos;
				var endY = p1.Y + lend * sin + startOffset * sin;
				ops.AddRange(RoughRenderer.DoubleLineFillOps(startX, startY, endX, endY, o));
			}
		}

		return ops;
	}
}
