namespace SplashTheMusical.Layout.PickwickTriplets;

/// <summary>
/// What the cells of an automatic table ask of each column: the narrowest and widest it may be, whether a cell gives it
/// a width in pixels, and the percentage a cell gives it.
/// </summary>
internal sealed class PwtTableColumns
{
	public PwtTableColumns(int count)
	{
		Min = new double[count];
		Max = new double[count];
		Percent = new double[count];
		Constrained = new bool[count];
	}

	public double[] Min { get; }

	public double[] Max { get; }

	/// <summary>The percentage of the table's content width, or 0 for a column without one.</summary>
	public double[] Percent { get; }

	/// <summary>Whether a cell of the column has a width in pixels, which makes that width the column's widest.</summary>
	public bool[] Constrained { get; }
}
