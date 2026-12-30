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

		foreach (var segment in normalized)
		{
			var key = segment.Key;
			var data = segment.Data;
			switch (key)
			{
				case 'M':
					currentPoints = AppendPendingPoints(sets, currentPoints, pendingCurve, tolerance);
					start = new(data[0], data[1]);
					currentPoints.Add(start);
					break;
				case 'L':
					AppendPendingCurve(currentPoints, pendingCurve, tolerance);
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
					AppendPendingCurve(currentPoints, pendingCurve, tolerance);
					currentPoints.Add(start);
					break;
			}
		}

		AppendPendingPoints(sets, currentPoints, pendingCurve, tolerance);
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
	}

	private static void AppendPendingCurve(List<RoughPoint> currentPoints, List<RoughPoint> pendingCurve, double tolerance)
	{
		if (pendingCurve.Count >= 4)
		{
			currentPoints.AddRange(PointsOnCurve.PointsOnBezierCurves(pendingCurve, tolerance));
		}

		pendingCurve.Clear();
	}

	/// <summary>Adds the subpath to <paramref name="sets"/> when it has points, and returns the list for the next one.</summary>
	private static List<RoughPoint> AppendPendingPoints(List<List<RoughPoint>> sets, List<RoughPoint> currentPoints, List<RoughPoint> pendingCurve, double tolerance)
	{
		AppendPendingCurve(currentPoints, pendingCurve, tolerance);
		if (currentPoints.Count == 0)
		{
			return currentPoints;
		}

		sets.Add(currentPoints);
		return [];
	}
}
