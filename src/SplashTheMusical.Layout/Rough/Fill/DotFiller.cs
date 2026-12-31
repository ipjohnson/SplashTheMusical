namespace SplashTheMusical.Layout.Rough.Fill;

/// <summary>
/// roughjs 4.6.6's <c>DotFiller</c>: ellipses of the fill weight along horizontal hachure lines. Each dot's centre is
/// moved by <c>Math.random</c> whatever the seed, so a dotted fill always draws from <see cref="RoughOptions.Unseeded"/>.
/// </summary>
internal static class DotFiller
{
	public static RoughOpSet FillPolygons(RoughPoint[][] polygonList, RoughOptions o)
	{
		o = new RoughOptions(o) { HachureAngle = 0 };
		var lines = RoughFiller.PolygonHachureLines(polygonList, o);
		return DotsOnLines(lines, o);
	}

	private static RoughOpSet DotsOnLines(List<RoughLine> lines, RoughOptions o)
	{
		var ops = new List<RoughOp>();
		var gap = o.HachureGap;
		if (gap < 0)
		{
			gap = o.StrokeWidth * 4;
		}

		gap = Math.Max(gap, 0.1);
		var fweight = o.FillWeight;
		if (fweight < 0)
		{
			fweight = o.StrokeWidth / 2;
		}

		var ro = gap / 4;
		foreach (var line in lines)
		{
			var length = line.Length;
			var dl = length / gap;
			var count = Math.Ceiling(dl) - 1;
			var offset = length - count * gap;
			var x = (line.Start.X + line.End.X) / 2 - gap / 4;
			var minY = Math.Min(line.Start.Y, line.End.Y);
			o.Budget.Add(count);
			for (var i = 0; i < count; i++)
			{
				o.Check.Tick();
				var y = minY + offset + i * gap;
				var cx = x - ro + o.MathRandom() * 2 * ro;
				var cy = y - ro + o.MathRandom() * 2 * ro;
				ops.AddRange(RoughRenderer.Ellipse(cx, cy, fweight, fweight, o).Ops);
			}
		}

		return new RoughOpSet(RoughOpSetType.FillSketch, ops);
	}
}
