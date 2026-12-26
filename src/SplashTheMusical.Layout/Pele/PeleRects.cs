namespace SplashTheMusical.Layout.Pele;

/// <summary>A list of boxes, each by its left, top, right and bottom.</summary>
internal sealed class PeleRects
{
	public PeleRects(int capacity)
	{
		X0 = new double[capacity];
		Y0 = new double[capacity];
		X1 = new double[capacity];
		Y1 = new double[capacity];
	}

	public double[] X0 { get; private set; }

	public double[] Y0 { get; private set; }

	public double[] X1 { get; private set; }

	public double[] Y1 { get; private set; }

	public int Count { get; private set; }

	public void Add(double x0, double y0, double x1, double y1)
	{
		if (Count == X0.Length)
		{
			var size = Math.Max(8, Count * 2);
			X0 = Grown(X0, size);
			Y0 = Grown(Y0, size);
			X1 = Grown(X1, size);
			Y1 = Grown(Y1, size);
		}

		X0[Count] = x0;
		Y0[Count] = y0;
		X1[Count] = x1;
		Y1[Count] = y1;
		Count++;
	}

	/// <summary>Adds the box of the given size with its middle at (<paramref name="x"/>, <paramref name="y"/>).</summary>
	public void AddCentred(double x, double y, double width, double height) => Add(x - (width / 2), y - (height / 2), x + (width / 2), y + (height / 2));

	/// <summary>The first box the given one overlaps by more than rounding, or -1. Boxes that share a side are clear.</summary>
	public int FirstHit(double x0, double y0, double x1, double y1)
	{
		const double Noise = 1e-6;
		for (var i = 0; i < Count; i++)
		{
			if (x0 < X1[i] - Noise && X0[i] < x1 - Noise && y0 < Y1[i] - Noise && Y0[i] < y1 - Noise)
			{
				return i;
			}
		}

		return -1;
	}

	private static double[] Grown(double[] from, int size)
	{
		var to = new double[size];
		Array.Copy(from, to, from.Length);
		return to;
	}
}
