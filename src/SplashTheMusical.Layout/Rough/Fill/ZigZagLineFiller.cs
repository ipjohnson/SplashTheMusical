using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough.Fill;

/// <summary>roughjs 4.6.6's <c>ZigZagLineFiller</c>: each hachure line drawn as a zigzag whose teeth are <c>zigzagOffset</c> long.</summary>
internal static class ZigZagLineFiller
{
	public static RoughOpSet FillPolygons(RoughPoint[][] polygonList, RoughOptions o)
	{
		var gap = o.HachureGap < 0 ? o.StrokeWidth * 4 : o.HachureGap;
		var zo = o.ZigzagOffset < 0 ? gap : o.ZigzagOffset;
		o = o with { HachureGap = gap + zo };
		var lines = RoughFiller.PolygonHachureLines(polygonList, o);
		return new RoughOpSet(RoughOpSetType.FillSketch, ZigzagLines(lines, zo, o));
	}

	private static List<RoughOp> ZigzagLines(List<RoughLine> lines, double zo, RoughOptions o)
	{
		var ops = new List<RoughOp>();
		foreach (var line in lines)
		{
			var length = line.Length;
			var count = JsMath.Round(length / (2 * zo));
			var (p1, p2) = line.Start.X > line.End.X ? (line.End, line.Start) : (line.Start, line.End);
			var alpha = FillMath.Atan((p2.Y - p1.Y) / (p2.X - p1.X));
			var cos = FillMath.Cos(alpha, o.NodeMath);
			var sin = FillMath.Sin(alpha, o.NodeMath);
			var toothCos = FillMath.Cos(alpha + Math.PI / 4, o.NodeMath);
			var toothSin = FillMath.Sin(alpha + Math.PI / 4, o.NodeMath);
			o.Budget.Add(2 * count * RoughFiller.StrokesPerLine(o));
			for (var i = 0; i < count; i++)
			{
				o.Check.Tick();
				var lstart = i * 2 * zo;
				var lend = (i + 1) * 2 * zo;
				var dz = Math.Sqrt(2 * Math.Pow(zo, 2));
				var startX = p1.X + lstart * cos;
				var startY = p1.Y + lstart * sin;
				var endX = p1.X + lend * cos;
				var endY = p1.Y + lend * sin;
				var middleX = startX + dz * toothCos;
				var middleY = startY + dz * toothSin;
				ops.AddRange(RoughRenderer.DoubleLineFillOps(startX, startY, middleX, middleY, o));
				ops.AddRange(RoughRenderer.DoubleLineFillOps(middleX, middleY, endX, endY, o));
			}
		}

		return ops;
	}
}
