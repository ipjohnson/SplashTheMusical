namespace SplashTheMusical.Diagrams.Radar;

/// <summary>What <c>packages/mermaid/src/diagrams/radar/db.ts</c> gives for a <see cref="RadarDocument"/>.</summary>
internal static class RadarDb
{
	/// <summary>
	/// <c>computeCurveEntries</c>: the values in order when the first entry names no axis, and otherwise the value of the
	/// first entry that names each axis, in the axes' order. A document <see cref="RadarParser"/> accepts has such an
	/// entry for every axis, and an axis without one gets NaN.
	/// </summary>
	public static double[] Values(RadarDocument document, RadarCurve curve)
	{
		var entries = curve.Entries;
		if (entries.Count == 0 || entries[0].Axis is null)
		{
			var values = new double[entries.Count];
			for (var i = 0; i < values.Length; i++)
			{
				values[i] = entries[i].Value;
			}

			return values;
		}

		var byAxis = new double[document.Axes.Count];
		for (var i = 0; i < byAxis.Length; i++)
		{
			byAxis[i] = double.NaN;
			foreach (var entry in entries)
			{
				if (entry.Axis == document.Axes[i].Name)
				{
					byAxis[i] = entry.Value;
					break;
				}
			}
		}

		return byAxis;
	}

	/// <summary><c>setAxes</c>' and <c>setCurves</c>' label: the label, or the name when there is none.</summary>
	public static string Label(string name, string? label) => label ?? name;
}
