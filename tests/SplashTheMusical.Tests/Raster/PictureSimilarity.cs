using SkiaSharp;

namespace SplashTheMusical.Tests.Raster;

/// <summary>
/// The structural similarity of two pictures as L4 scores it, ported from <c>similarity</c> in tools/oracle/l4-page.mjs:
/// over the luma of 8 by 8 windows a stride of 4 apart, with the constants of Wang et al. 2004. An image smaller than a
/// window is one window. <see cref="Mean"/> is the mean of every window. <see cref="Worst"/> is the least mean of the
/// windows of one <see cref="RegionSide"/> by <see cref="RegionSide"/> block, where a window belongs to the block its top
/// left corner is in, and <see cref="RegionX"/> and <see cref="RegionY"/> are that block's top left corner.
/// </summary>
internal readonly record struct PictureSimilarity(double Mean, double Worst, int RegionX, int RegionY)
{
	public const int RegionSide = 32;

	/// <summary>
	/// The similarity of <paramref name="drawn"/> from its row <paramref name="top"/> down to <paramref name="reference"/>,
	/// over the reference's size. A pixel of the reference that <paramref name="drawn"/> does not reach is compared with
	/// white.
	/// </summary>
	public static PictureSimilarity Of(SKBitmap reference, SKBitmap drawn, int top = 0)
	{
		var width = reference.Width;
		var height = reference.Height;
		return Of(Luma(reference, width, height, 0), Luma(drawn, width, height, top), width, height);
	}

	/// <summary>The luma of a picture from its row <paramref name="top"/> down on a width by height canvas, white where the picture does not reach.</summary>
	private static double[] Luma(SKBitmap bitmap, int width, int height, int top)
	{
		var luma = new double[width * height];
		Array.Fill(luma, 0.299 * 255 + 0.587 * 255 + 0.114 * 255);
		var pixels = bitmap.Pixels;
		for (var row = 0; row < Math.Min(height, bitmap.Height - top); row++)
		{
			for (var column = 0; column < Math.Min(width, bitmap.Width); column++)
			{
				var pixel = pixels[(row + top) * bitmap.Width + column];
				luma[row * width + column] = 0.299 * pixel.Red + 0.587 * pixel.Green + 0.114 * pixel.Blue;
			}
		}

		return luma;
	}

	public static PictureSimilarity Of(double[] x, double[] y, int width, int height)
	{
		const double c1 = 0.01 * 255 * (0.01 * 255);
		const double c2 = 0.03 * 255 * (0.03 * 255);
		var w = Math.Min(8, width);
		var h = Math.Min(8, height);
		var total = 0.0;
		var count = 0;
		var columns = (width + RegionSide - 1) / RegionSide;
		var blockTotals = new double[columns * ((height + RegionSide - 1) / RegionSide)];
		var blockCounts = new int[blockTotals.Length];
		var n = w * h;
		var divisor = n - 1 == 0 ? 1 : n - 1;
		foreach (var top in Starts(height, h))
		{
			foreach (var left in Starts(width, w))
			{
				double mx = 0, my = 0;
				for (var r = top; r < top + h; r++)
				{
					for (var c = left; c < left + w; c++)
					{
						mx += x[r * width + c];
						my += y[r * width + c];
					}
				}

				mx /= n;
				my /= n;
				double vx = 0, vy = 0, cov = 0;
				for (var r = top; r < top + h; r++)
				{
					for (var c = left; c < left + w; c++)
					{
						var dx = x[r * width + c] - mx;
						var dy = y[r * width + c] - my;
						vx += dx * dx;
						vy += dy * dy;
						cov += dx * dy;
					}
				}

				vx /= divisor;
				vy /= divisor;
				cov /= divisor;
				var s = (2 * mx * my + c1) * (2 * cov + c2) / ((mx * mx + my * my + c1) * (vx + vy + c2));
				total += s;
				count++;
				var block = top / RegionSide * columns + left / RegionSide;
				blockTotals[block] += s;
				blockCounts[block]++;
			}
		}

		var worst = double.PositiveInfinity;
		var at = 0;
		for (var i = 0; i < blockTotals.Length; i++)
		{
			if (blockCounts[i] > 0 && blockTotals[i] / blockCounts[i] < worst)
			{
				worst = blockTotals[i] / blockCounts[i];
				at = i;
			}
		}

		return new PictureSimilarity(total / count, worst, at % columns * RegionSide, at / columns * RegionSide);
	}

	private static List<int> Starts(int size, int window)
	{
		var starts = new List<int>();
		for (var i = 0; i + window <= size; i += 4)
		{
			starts.Add(i);
		}

		if (starts.Count == 0 || starts[^1] != size - window)
		{
			starts.Add(size - window);
		}

		return starts;
	}
}
