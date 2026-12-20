namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// points-on-path 0.2.1's <c>pointsOnPath</c>: the points of each subpath of an SVG path, its curves flattened within a
/// tolerance, and each set simplified to a distance when one is given.
/// </summary>
internal static class PointsOnPath
{
	public static List<List<RoughPoint>> Run(string path, double tolerance, double distance, bool nodeMath) =>
		Run(PathData.Normalize(PathData.Absolutize(PathData.Parse(path)), nodeMath), tolerance, distance);

	/// <summary><c>pointsOnPath</c> of a path already normalized by <see cref="PathData.Normalize"/>.</summary>
	public static List<List<RoughPoint>> Run(List<PathSegment> normalized, double tolerance, double distance)
	{
		var sets = new List<List<RoughPoint>>();
		var currentPoints = new List<RoughPoint>();
		var start = new RoughPoint(0, 0);
		var pendingCurve = new List<RoughPoint>();

		foreach (var (key, data) in normalized)
		{
			switch (key)
			{
				case 'M':
					AppendPendingPoints();
					start = new(data[0], data[1]);
					currentPoints.Add(start);
					break;
				case 'L':
					AppendPendingCurve();
					currentPoints.Add(new(data[0], data[1]));
					break;
				case 'C':
					if (pendingCurve.Count == 0)
					{
						pendingCurve.Add(currentPoints.Count > 0 ? currentPoints[^1] : start);
					}

					pendingCurve.Add(new(data[0], data[1]));
					pendingCurve.Add(new(data[2], data[3]));
					pendingCurve.Add(new(data[4], data[5]));
					break;
				case 'Z':
					AppendPendingCurve();
					currentPoints.Add(start);
					break;
			}
		}

		AppendPendingPoints();
		if (distance == 0 || double.IsNaN(distance))
		{
			return sets;
		}

		var output = new List<List<RoughPoint>>(sets.Count);
		foreach (var set in sets)
		{
			var simplifiedSet = PointsOnCurve.Simplify(set, distance);
			if (simplifiedSet.Count > 0)
			{
				output.Add(simplifiedSet);
			}
		}

		return output;

		void AppendPendingCurve()
		{
			if (pendingCurve.Count >= 4)
			{
				currentPoints.AddRange(PointsOnCurve.PointsOnBezierCurves(pendingCurve, tolerance));
			}

			pendingCurve.Clear();
		}

		void AppendPendingPoints()
		{
			AppendPendingCurve();
			if (currentPoints.Count > 0)
			{
				sets.Add([.. currentPoints]);
				currentPoints.Clear();
			}
		}
	}
}
