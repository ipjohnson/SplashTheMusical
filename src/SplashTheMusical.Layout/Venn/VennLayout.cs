using InauguralSwim;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Venn;

/// <summary>An area of a venn diagram: one set, or the overlap of several, and its size.</summary>
internal sealed class VennArea(IReadOnlyList<string> sets, double size)
{
	public IReadOnlyList<string> Sets { get; } = sets;

	public double Size { get; } = size;
}

/// <summary>Where an area's label goes. venn.js marks a centre it could not place inside the area as disjoint.</summary>
internal readonly struct VennTextCentre(double x, double y, bool disjoint)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public bool Disjoint { get; } = disjoint;
}

/// <summary>The circles of a venn layout by set id, and the text centres by the area's sets joined with commas.</summary>
internal sealed class VennSolution(JsObject<VennCircleState> circles, JsObject<VennTextCentre> textCentres)
{
	public JsObject<VennCircleState> Circles { get; } = circles;

	public JsObject<VennTextCentre> TextCentres { get; } = textCentres;
}

/// <summary>An error venn.js throws, or a <c>TypeError</c> V8 throws in its code, on areas it cannot lay out.</summary>
internal sealed class VennException(string message) : Exception(message);

/// <summary>
/// The layout of @upsetjs/venn.js 2.0.0, from layout.js and the text centres of diagram.js, with the defaults mermaid's
/// venn renderer leaves: the default loss function, normalized at an orientation of π/2, and scaled without a
/// <c>scaleToFit</c>. venn.js calls <c>Math.random</c> to start its constrained MDS layout of four sets and more, which
/// the caller gives as <c>random</c>. The optional <c>check</c> is called before each evaluation of a loss or a margin
/// and at each candidate point of the greedy layout, so a caller can stop a long layout by throwing from it.
/// </summary>
internal static class VennLayout
{
	private const double Small = 1e-10;

	/// <summary>
	/// What <c>VennDiagram</c>'s chart computes: the areas without the sets of size 0, laid out as
	/// <see cref="Layout"/> does, or nothing when no area is left.
	/// </summary>
	public static VennSolution Chart(
		IReadOnlyList<VennArea> data, double width, double height, double padding, Func<double> random, Action? check = null)
	{
		var toRemove = new HashSet<string>(StringComparer.Ordinal);
		foreach (var datum in data)
		{
			if (datum.Size == 0 && datum.Sets.Count == 1)
			{
				toRemove.Add(datum.Sets[0]);
			}
		}

		var kept = new List<VennArea>(data.Count);
		foreach (var datum in data)
		{
			var removed = false;
			foreach (var set in datum.Sets)
			{
				if (toRemove.Contains(set))
				{
					removed = true;
					break;
				}
			}

			if (!removed)
			{
				kept.Add(datum);
			}
		}

		return kept.Count > 0 ? Layout(kept, width, height, padding, random, check) : new VennSolution(new(), new());
	}

	/// <summary>
	/// <c>layout</c>'s circles and text centres: <c>venn</c>, then <c>normalizeSolution</c>, <c>scaleSolution</c> and
	/// <c>computeTextCentres</c>.
	/// </summary>
	public static VennSolution Layout(
		IReadOnlyList<VennArea> data, double width, double height, double padding, Func<double> random, Action? check = null)
	{
		var solution = NormalizeSolution(Venn(data, random, check), Math.PI / 2);
		var circles = ScaleSolution(solution, width, height, padding);
		return new VennSolution(circles, ComputeTextCentres(circles, data, check: check));
	}

	/// <summary><c>venn</c>: circles whose pairwise overlaps come close to the sizes of the areas.</summary>
	public static JsObject<VennCircleState> Venn(IReadOnlyList<VennArea> sets, Func<double> random, Action? check = null)
	{
		var areas = AddMissingAreas(sets, check);
		var circles = BestInitialLayout(areas, random, check);

		var keys = circles.Keys;
		var setIds = new string[keys.Count];
		for (var i = 0; i < setIds.Length; i++)
		{
			setIds[i] = keys[i];
		}

		var initial = new double[setIds.Length * 2];
		var current = new JsObject<VennCircleState>();
		for (var i = 0; i < setIds.Length; i++)
		{
			var circle = circles[setIds[i]];
			initial[2 * i] = circle.X;
			initial[(2 * i) + 1] = circle.Y;
			current[setIds[i]] = new VennCircleState(setIds[i], 0, 0, circle.Radius);
		}

		var (_, positions) = Fmin.NelderMead(
			values =>
			{
				check?.Invoke();
				for (var i = 0; i < setIds.Length; ++i)
				{
					var circle = current[setIds[i]];
					circle.X = values[2 * i];
					circle.Y = values[(2 * i) + 1];
				}

				return LossFunction(current, areas);
			},
			initial,
			maxIterations: 500,
			minErrorDelta: 1e-6,
			minTolerance: 1e-5);

		for (var i = 0; i < setIds.Length; ++i)
		{
			circles[setIds[i]].X = positions[2 * i];
			circles[setIds[i]].Y = positions[(2 * i) + 1];
		}

		return circles;
	}

	/// <summary><c>distanceFromIntersectArea</c>: how far apart two circles are when they overlap by the area.</summary>
	public static double DistanceFromIntersectArea(double r1, double r2, double overlap)
	{
		if (Math.Min(r1, r2) * Math.Min(r1, r2) * Math.PI <= overlap + Small)
		{
			return Math.Abs(r1 - r2);
		}

		return Fmin.Bisect(distance => CircleIntersection.CircleOverlap(r1, r2, distance) - overlap, 0, r1 + r2);
	}

	/// <summary><c>addMissingAreas</c>: the areas, then a pair of size 0 for each two sets no area pairs.</summary>
	private static List<VennArea> AddMissingAreas(IReadOnlyList<VennArea> areas, Action? check)
	{
		var result = new List<VennArea>(areas);
		var ids = new List<string>();
		var pairs = new HashSet<string>(StringComparer.Ordinal);
		foreach (var area in areas)
		{
			if (area.Sets.Count == 1)
			{
				ids.Add(area.Sets[0]);
			}
			else if (area.Sets.Count == 2)
			{
				pairs.Add(string.Join(';', area.Sets));
				pairs.Add(area.Sets[1] + ";" + area.Sets[0]);
			}
		}

		JsSort.Sort(ids, static (a, b) => a == b ? 0 : string.CompareOrdinal(a, b) < 0 ? -1 : +1);

		for (var i = 0; i < ids.Count; ++i)
		{
			check?.Invoke();
			for (var j = i + 1; j < ids.Count; ++j)
			{
				if (!pairs.Contains(ids[i] + ";" + ids[j]))
				{
					result.Add(new VennArea([ids[i], ids[j]], 0));
				}
			}
		}

		return result;
	}

	/// <summary>
	/// <c>getDistanceMatrices</c>: the distance each pair of sets needs for its overlap, and whether one is a subset of
	/// the other (1) or the two are apart (-1).
	/// </summary>
	private static (double[][] Distances, double[][] Constraints) GetDistanceMatrices(
		IReadOnlyList<VennArea> areas, List<VennArea> sets, JsObject<int> setIds)
	{
		var distances = Zeros(sets.Count, sets.Count);
		var constraints = Zeros(sets.Count, sets.Count);

		foreach (var current in areas)
		{
			if (current.Sets.Count != 2)
			{
				continue;
			}

			var left = setIds[current.Sets[0]];
			var right = setIds[current.Sets[1]];
			var r1 = Math.Sqrt(sets[left].Size / Math.PI);
			var r2 = Math.Sqrt(sets[right].Size / Math.PI);
			var distance = DistanceFromIntersectArea(r1, r2, current.Size);

			distances[left][right] = distances[right][left] = distance;

			var c = 0;
			if (current.Size + 1e-10 >= Math.Min(sets[left].Size, sets[right].Size))
			{
				c = 1;
			}
			else if (current.Size <= 1e-10)
			{
				c = -1;
			}

			constraints[left][right] = constraints[right][left] = c;
		}

		return (distances, constraints);
	}

	private static double[][] Zeros(int rows, int columns)
	{
		var result = new double[rows][];
		for (var i = 0; i < rows; i++)
		{
			result[i] = new double[columns];
		}

		return result;
	}

	/// <summary><c>constrainedMDSGradient</c>: the loss of the constrained MDS layout, and its gradient.</summary>
	private static double ConstrainedMdsGradient(double[] x, double[] fxprime, double[][] distances, double[][] constraints)
	{
		for (var i = 0; i < fxprime.Length; ++i)
		{
			fxprime[i] = 0;
		}

		var loss = 0.0;
		for (var i = 0; i < distances.Length; ++i)
		{
			var xi = x[2 * i];
			var yi = x[(2 * i) + 1];
			for (var j = i + 1; j < distances.Length; ++j)
			{
				var xj = x[2 * j];
				var yj = x[(2 * j) + 1];
				var dij = distances[i][j];
				var constraint = constraints[i][j];

				var squaredDistance = ((xj - xi) * (xj - xi)) + ((yj - yi) * (yj - yi));
				var distance = Math.Sqrt(squaredDistance);
				var delta = squaredDistance - (dij * dij);

				if ((constraint > 0 && distance <= dij) || (constraint < 0 && distance >= dij))
				{
					continue;
				}

				loss += 2 * delta * delta;

				fxprime[2 * i] += 4 * delta * (xi - xj);
				fxprime[(2 * i) + 1] += 4 * delta * (yi - yj);

				fxprime[2 * j] += 4 * delta * (xj - xi);
				fxprime[(2 * j) + 1] += 4 * delta * (yj - yi);
			}
		}

		return loss;
	}

	/// <summary>
	/// <c>bestInitialLayout</c>: the greedy layout, or the constrained MDS layout when there are 8 areas or more and its
	/// loss is lower.
	/// </summary>
	private static JsObject<VennCircleState> BestInitialLayout(List<VennArea> areas, Func<double> random, Action? check)
	{
		var initial = GreedyLayout(areas, check);

		if (areas.Count >= 8)
		{
			var constrained = ConstrainedMdsLayout(areas, random, check);
			var constrainedLoss = LossFunction(constrained, areas);
			var greedyLoss = LossFunction(initial, areas);

			if (constrainedLoss + 1e-8 < greedyLoss)
			{
				initial = constrained;
			}
		}

		return initial;
	}

	/// <summary><c>constrainedMDSLayout</c>: the best of 10 conjugate gradient runs from random points.</summary>
	private static JsObject<VennCircleState> ConstrainedMdsLayout(List<VennArea> areas, Func<double> random, Action? check)
	{
		const int Restarts = 10;

		var sets = new List<VennArea>();
		var setIds = new JsObject<int>();
		foreach (var area in areas)
		{
			if (area.Sets.Count == 1)
			{
				setIds[area.Sets[0]] = sets.Count;
				sets.Add(area);
			}
		}

		var (distances, constraints) = GetDistanceMatrices(areas, sets, setIds);

		var rowNorms = new double[distances.Length];
		for (var i = 0; i < distances.Length; i++)
		{
			rowNorms[i] = Fmin.Norm2(distances[i]);
		}

		var norm = Fmin.Norm2(rowNorms) / distances.Length;
		foreach (var row in distances)
		{
			for (var j = 0; j < row.Length; j++)
			{
				row[j] /= norm;
			}
		}

		(double Fx, double[] X)? best = null;
		for (var i = 0; i < Restarts; ++i)
		{
			var initial = new double[distances.Length * 2];
			for (var k = 0; k < initial.Length; k++)
			{
				initial[k] = random();
			}

			var current = Fmin.ConjugateGradient(
				(x, fxprime) =>
				{
					check?.Invoke();
					return ConstrainedMdsGradient(x, fxprime, distances, constraints);
				},
				initial,
				maxIterations: 500);
			if (best is null || current.Fx < best.Value.Fx)
			{
				best = current;
			}
		}

		var positions = best!.Value.X;

		var circles = new JsObject<VennCircleState>();
		for (var i = 0; i < sets.Count; ++i)
		{
			var set = sets[i].Sets[0];
			circles[set] = new VennCircleState(
				set, positions[2 * i] * norm, positions[(2 * i) + 1] * norm, Math.Sqrt(sets[i].Size / Math.PI));
		}

		return circles;
	}

	private readonly struct Overlap(string set, double size, double weight)
	{
		public string Set { get; } = set;

		public double Size { get; } = size;

		public double Weight { get; } = weight;
	}

	private readonly struct SetOverlap(string set, double size)
	{
		public string Set { get; } = set;

		public double Size { get; } = size;
	}

	/// <summary>
	/// <c>greedyLayout</c>: places the most overlapped set at the origin, then each next set at the candidate point
	/// with the lowest loss against the sets placed before it.
	/// </summary>
	private static JsObject<VennCircleState> GreedyLayout(List<VennArea> areas, Action? check)
	{
		var circles = new JsObject<VennCircleState>();
		var setOverlaps = new JsObject<List<Overlap>>();
		foreach (var area in areas)
		{
			if (area.Sets.Count == 1)
			{
				var set = area.Sets[0];
				var circle = new VennCircleState(set, 1e10, 1e10, Math.Sqrt(area.Size / Math.PI)) { Size = area.Size };
				circles[set] = circle;
				setOverlaps[set] = [];
			}
		}

		var pairs = new List<VennArea>();
		foreach (var area in areas)
		{
			if (area.Sets.Count == 2)
			{
				pairs.Add(area);
			}
		}

		foreach (var current in pairs)
		{
			var weight = 1.0;
			var left = current.Sets[0];
			var right = current.Sets[1];

			if (current.Size + Small >= Math.Min(Get(circles, left).Size, Get(circles, right).Size))
			{
				weight = 0;
			}

			Get(setOverlaps, left).Add(new Overlap(right, current.Size, weight));
			Get(setOverlaps, right).Add(new Overlap(left, current.Size, weight));
		}

		var mostOverlapped = new List<SetOverlap>();
		foreach (var set in setOverlaps.Keys)
		{
			var size = 0.0;
			foreach (var overlap in setOverlaps[set])
			{
				size += overlap.Size * overlap.Weight;
			}

			mostOverlapped.Add(new SetOverlap(set, size));
		}

		JsSort.Sort(mostOverlapped, static (a, b) => b.Size - a.Size);

		if (mostOverlapped.Count == 0)
		{
			throw new VennException("Cannot read properties of undefined (reading 'set')");
		}

		var positioned = new JsObject<bool>();

		void PositionSet(double x, double y, string index)
		{
			circles[index].X = x;
			circles[index].Y = y;
			positioned[index] = true;
		}

		PositionSet(0, 0, mostOverlapped[0].Set);

		var points = new List<(double X, double Y)>();
		for (var i = 1; i < mostOverlapped.Count; ++i)
		{
			var setIndex = mostOverlapped[i].Set;
			var overlap = new List<Overlap>();
			foreach (var o in setOverlaps[setIndex])
			{
				if (positioned.In(o.Set))
				{
					overlap.Add(o);
				}
			}

			var set = circles[setIndex];
			JsSort.Sort(overlap, static (a, b) => b.Size - a.Size);

			if (overlap.Count == 0)
			{
				throw new VennException("ERROR: missing pairwise overlap information");
			}

			points.Clear();
			for (var j = 0; j < overlap.Count; ++j)
			{
				var p1 = Get(circles, overlap[j].Set);
				var d1 = DistanceFromIntersectArea(set.Radius, p1.Radius, overlap[j].Size);

				points.Add((p1.X + d1, p1.Y));
				points.Add((p1.X - d1, p1.Y));
				points.Add((p1.X, p1.Y + d1));
				points.Add((p1.X, p1.Y - d1));

				for (var k = j + 1; k < overlap.Count; ++k)
				{
					var p2 = Get(circles, overlap[k].Set);
					var d2 = DistanceFromIntersectArea(set.Radius, p2.Radius, overlap[k].Size);

					if (CircleIntersection.CircleCircleIntersection(p1.X, p1.Y, d1, p2.X, p2.Y, d2) is { } extra)
					{
						points.Add((extra.X1, extra.Y1));
						points.Add((extra.X2, extra.Y2));
					}
				}
			}

			var bestLoss = 1e50;
			var bestPoint = points[0];
			foreach (var point in points)
			{
				check?.Invoke();
				set.X = point.X;
				set.Y = point.Y;
				var localLoss = LossFunction(circles, pairs);
				if (localLoss < bestLoss)
				{
					bestLoss = localLoss;
					bestPoint = point;
				}
			}

			PositionSet(bestPoint.X, bestPoint.Y, setIndex);
		}

		return circles;
	}

	/// <summary>
	/// <c>lossFunction</c>: the sum of the squared differences between each area's size and the overlap of its circles.
	/// </summary>
	public static double LossFunction(JsObject<VennCircleState> circles, IReadOnlyList<VennArea> overlaps)
	{
		var output = 0.0;
		List<VennCircleState>? members = null;

		foreach (var area in overlaps)
		{
			if (area.Sets.Count == 1)
			{
				continue;
			}

			double overlap;
			if (area.Sets.Count == 2)
			{
				var left = Get(circles, area.Sets[0]);
				var right = Get(circles, area.Sets[1]);
				overlap = CircleIntersection.CircleOverlap(left.Radius, right.Radius, CircleIntersection.Distance(left, right));
			}
			else
			{
				members ??= [];
				members.Clear();
				foreach (var set in area.Sets)
				{
					members.Add(Get(circles, set));
				}

				overlap = CircleIntersection.IntersectionArea(members);
			}

			output += (overlap - area.Size) * (overlap - area.Size);
		}

		return output;
	}

	/// <summary>
	/// <c>orientateCircles</c>: moves the largest circle to the origin, turns the second largest to the orientation
	/// from it, and mirrors the third below the line through them.
	/// </summary>
	private static void OrientateCircles(List<VennCircleState> circles, double orientation)
	{
		JsSort.Sort(circles, static (a, b) => b.Radius - a.Radius);

		if (circles.Count > 0)
		{
			var largestX = circles[0].X;
			var largestY = circles[0].Y;

			foreach (var circle in circles)
			{
				circle.X -= largestX;
				circle.Y -= largestY;
			}
		}

		if (circles.Count == 2)
		{
			var dist = CircleIntersection.Distance(circles[0], circles[1]);
			if (dist < Math.Abs(circles[1].Radius - circles[0].Radius))
			{
				circles[1].X = circles[0].X + circles[0].Radius - circles[1].Radius - 1e-10;
				circles[1].Y = circles[0].Y;
			}
		}

		if (circles.Count > 1)
		{
			var rotation = JsMath.Atan2(circles[1].X, circles[1].Y) - orientation;
			var c = JsMath.Cos(rotation);
			var s = JsMath.Sin(rotation);

			foreach (var circle in circles)
			{
				var x = circle.X;
				var y = circle.Y;
				circle.X = (c * x) - (s * y);
				circle.Y = (s * x) + (c * y);
			}
		}

		if (circles.Count > 2)
		{
			var angle = JsMath.Atan2(circles[2].X, circles[2].Y) - orientation;
			while (angle < 0)
			{
				angle += 2 * Math.PI;
			}

			while (angle > 2 * Math.PI)
			{
				angle -= 2 * Math.PI;
			}

			if (angle > Math.PI)
			{
				var slope = circles[1].Y / (1e-10 + circles[1].X);
				foreach (var circle in circles)
				{
					var d = (circle.X + (slope * circle.Y)) / (1 + (slope * slope));
					circle.X = (2 * d) - circle.X;
					circle.Y = (2 * d * slope) - circle.Y;
				}
			}
		}
	}

	/// <summary><c>disjointCluster</c>: the groups of circles that overlap, by union-find in venn.js's order.</summary>
	private static List<Cluster> DisjointCluster(List<VennCircleState> circles)
	{
		var parent = new int[circles.Count];
		for (var i = 0; i < parent.Length; i++)
		{
			parent[i] = i;
		}

		int Find(int circle)
		{
			if (parent[circle] != circle)
			{
				parent[circle] = Find(parent[circle]);
			}

			return parent[circle];
		}

		for (var i = 0; i < circles.Count; ++i)
		{
			for (var j = i + 1; j < circles.Count; ++j)
			{
				var maxDistance = circles[i].Radius + circles[j].Radius;
				if (CircleIntersection.Distance(circles[i], circles[j]) + 1e-10 < maxDistance)
				{
					parent[Find(j)] = Find(i);
				}
			}
		}

		var clusters = new List<Cluster>();
		var byRoot = new Dictionary<string, Cluster>(StringComparer.Ordinal);
		for (var i = 0; i < circles.Count; ++i)
		{
			var setId = circles[Find(i)].SetId;
			if (!byRoot.TryGetValue(setId, out var cluster))
			{
				cluster = new Cluster();
				byRoot.Add(setId, cluster);
				clusters.Add(cluster);
			}

			cluster.Circles.Add(circles[i]);
		}

		return clusters;
	}

	private sealed class Cluster
	{
		public readonly List<VennCircleState> Circles = [];
		public Bounds Bounds;
		public double Size;
	}

	private readonly struct Bounds(double xMin, double xMax, double yMin, double yMax)
	{
		public double XMin { get; } = xMin;

		public double XMax { get; } = xMax;

		public double YMin { get; } = yMin;

		public double YMax { get; } = yMax;
	}

	private static Bounds GetBoundingBox(IReadOnlyList<VennCircleState> circles)
	{
		var xMax = double.NegativeInfinity;
		var xMin = double.PositiveInfinity;
		var yMax = double.NegativeInfinity;
		var yMin = double.PositiveInfinity;
		foreach (var c in circles)
		{
			xMax = Math.Max(xMax, c.X + c.Radius);
		}

		foreach (var c in circles)
		{
			xMin = Math.Min(xMin, c.X - c.Radius);
		}

		foreach (var c in circles)
		{
			yMax = Math.Max(yMax, c.Y + c.Radius);
		}

		foreach (var c in circles)
		{
			yMin = Math.Min(yMin, c.Y - c.Radius);
		}

		return new Bounds(xMin, xMax, yMin, yMax);
	}

	/// <summary>
	/// <c>normalizeSolution</c>: orients each group of overlapping circles, and puts the smaller groups beside and below
	/// the largest.
	/// </summary>
	public static JsObject<VennCircleState> NormalizeSolution(JsObject<VennCircleState> solution, double orientation)
	{
		var all = new List<VennCircleState>(solution.Count);
		foreach (var key in solution.Keys)
		{
			var circle = solution[key];
			circle.SetId = key;
			all.Add(circle.Copy());
		}

		var clusters = DisjointCluster(all);

		foreach (var cluster in clusters)
		{
			OrientateCircles(cluster.Circles, orientation);
			var bounds = GetBoundingBox(cluster.Circles);
			cluster.Size = (bounds.XMax - bounds.XMin) * (bounds.YMax - bounds.YMin);
			cluster.Bounds = bounds;
		}

		JsSort.Sort(clusters, static (a, b) => b.Size - a.Size);

		if (clusters.Count == 0)
		{
			throw new VennException("Cannot read properties of undefined (reading 'bounds')");
		}

		var circles = clusters[0].Circles;
		var returnBounds = clusters[0].Bounds;
		var spacing = (returnBounds.XMax - returnBounds.XMin) / 50;

		void AddCluster(Cluster? cluster, bool right, bool bottom)
		{
			if (cluster is null)
			{
				return;
			}

			var bounds = cluster.Bounds;
			double xOffset;
			double yOffset;

			if (right)
			{
				xOffset = returnBounds.XMax - bounds.XMin + spacing;
			}
			else
			{
				xOffset = returnBounds.XMax - bounds.XMax;
				var centreing = ((bounds.XMax - bounds.XMin) / 2) - ((returnBounds.XMax - returnBounds.XMin) / 2);
				if (centreing < 0)
				{
					xOffset += centreing;
				}
			}

			if (bottom)
			{
				yOffset = returnBounds.YMax - bounds.YMin + spacing;
			}
			else
			{
				yOffset = returnBounds.YMax - bounds.YMax;
				var centreing = ((bounds.YMax - bounds.YMin) / 2) - ((returnBounds.YMax - returnBounds.YMin) / 2);
				if (centreing < 0)
				{
					yOffset += centreing;
				}
			}

			foreach (var c in cluster.Circles)
			{
				c.X += xOffset;
				c.Y += yOffset;
				circles.Add(c);
			}
		}

		Cluster? At(int index) => index < clusters.Count ? clusters[index] : null;

		var index = 1;
		while (index < clusters.Count)
		{
			AddCluster(At(index), true, false);
			AddCluster(At(index + 1), false, true);
			AddCluster(At(index + 2), true, true);
			index += 3;

			returnBounds = GetBoundingBox(circles);
		}

		return ToObjectNotation(circles);
	}

	/// <summary>
	/// <c>scaleSolution</c>: scales and centres the circles to fill the width and height inside the padding. A solution
	/// of no width or height is returned as it is.
	/// </summary>
	public static JsObject<VennCircleState> ScaleSolution(
		JsObject<VennCircleState> solution, double width, double height, double padding)
	{
		var circles = new List<VennCircleState>(solution.Count);
		foreach (var key in solution.Keys)
		{
			var circle = solution[key];
			circle.SetId = key;
			circles.Add(circle);
		}

		width -= 2 * padding;
		height -= 2 * padding;

		var bounds = GetBoundingBox(circles);

		if (bounds.XMax == bounds.XMin || bounds.YMax == bounds.YMin)
		{
			return solution;
		}

		var xScaling = width / (bounds.XMax - bounds.XMin);
		var yScaling = height / (bounds.YMax - bounds.YMin);

		var scaling = Math.Min(yScaling, xScaling);
		var xOffset = (width - ((bounds.XMax - bounds.XMin) * scaling)) / 2;
		var yOffset = (height - ((bounds.YMax - bounds.YMin) * scaling)) / 2;

		var scaled = new List<VennCircleState>(circles.Count);
		foreach (var circle in circles)
		{
			scaled.Add(new VennCircleState(
				circle.SetId,
				padding + xOffset + ((circle.X - bounds.XMin) * scaling),
				padding + yOffset + ((circle.Y - bounds.YMin) * scaling),
				scaling * circle.Radius));
		}

		return ToObjectNotation(scaled);
	}

	private static JsObject<VennCircleState> ToObjectNotation(List<VennCircleState> circles)
	{
		var result = new JsObject<VennCircleState>();
		foreach (var circle in circles)
		{
			result[circle.SetId] = circle;
		}

		return result;
	}

	/// <summary>
	/// <c>circleMargin</c>: how far the point is inside every interior circle and outside every exterior one.
	/// </summary>
	private static double CircleMargin(
		double x, double y, List<VennCircleState> interior, List<VennCircleState> exterior)
	{
		var margin = interior[0].Radius - CircleIntersection.Distance(interior[0].X, interior[0].Y, x, y);

		for (var i = 1; i < interior.Count; ++i)
		{
			var m = interior[i].Radius - CircleIntersection.Distance(interior[i].X, interior[i].Y, x, y);
			if (m <= margin)
			{
				margin = m;
			}
		}

		for (var i = 0; i < exterior.Count; ++i)
		{
			var m = CircleIntersection.Distance(exterior[i].X, exterior[i].Y, x, y) - exterior[i].Radius;
			if (m <= margin)
			{
				margin = m;
			}
		}

		return margin;
	}

	/// <summary>
	/// <c>computeTextCentre</c>: the point that maximizes <see cref="CircleMargin"/>, from the best of five points per
	/// interior circle, with venn.js's fallbacks when it lands outside the area.
	/// </summary>
	public static VennTextCentre ComputeTextCentre(
		List<VennCircleState> interior, List<VennCircleState> exterior, bool symmetricalTextCentre = false, Action? check = null)
	{
		var points = new List<(double X, double Y)>(interior.Count * 5);
		foreach (var c in interior)
		{
			points.Add((c.X, c.Y));
			points.Add((c.X + (c.Radius / 2), c.Y));
			points.Add((c.X - (c.Radius / 2), c.Y));
			points.Add((c.X, c.Y + (c.Radius / 2)));
			points.Add((c.X, c.Y - (c.Radius / 2)));
		}

		var initial = points[0];
		var margin = CircleMargin(points[0].X, points[0].Y, interior, exterior);

		for (var i = 1; i < points.Count; ++i)
		{
			var m = CircleMargin(points[i].X, points[i].Y, interior, exterior);
			if (m >= margin)
			{
				initial = points[i];
				margin = m;
			}
		}

		var (_, solution) = Fmin.NelderMead(
			p =>
			{
				check?.Invoke();
				return -1 * CircleMargin(p[0], p[1], interior, exterior);
			},
			[initial.X, initial.Y],
			maxIterations: 500,
			minErrorDelta: 1e-10,
			minTolerance: 1e-10);

		var x = symmetricalTextCentre ? 0 : solution[0];
		var y = solution[1];

		var valid = true;
		foreach (var i in interior)
		{
			if (CircleIntersection.Distance(x, y, i.X, i.Y) > i.Radius)
			{
				valid = false;
				break;
			}
		}

		foreach (var e in exterior)
		{
			if (CircleIntersection.Distance(x, y, e.X, e.Y) < e.Radius)
			{
				valid = false;
				break;
			}
		}

		if (valid)
		{
			return new VennTextCentre(x, y, false);
		}

		if (interior.Count == 1)
		{
			return new VennTextCentre(interior[0].X, interior[0].Y, false);
		}

		var arcs = new List<VennArc>();
		CircleIntersection.IntersectionArea(interior, arcs);

		if (arcs.Count == 0)
		{
			return new VennTextCentre(0, -1000, true);
		}

		if (arcs.Count == 1)
		{
			return new VennTextCentre(arcs[0].Circle.X, arcs[0].Circle.Y, false);
		}

		if (exterior.Count > 0)
		{
			return ComputeTextCentre(interior, [], check: check);
		}

		var centerX = 0.0;
		var centerY = 0.0;
		foreach (var arc in arcs)
		{
			centerX += arc.P1X;
			centerY += arc.P1Y;
		}

		return new VennTextCentre(centerX / arcs.Count, centerY / arcs.Count, false);
	}

	/// <summary><c>getOverlappingCircles</c>: for each set, the sets whose circles hold its circle whole.</summary>
	private static JsObject<List<string>> GetOverlappingCircles(JsObject<VennCircleState> circles)
	{
		var result = new JsObject<List<string>>();
		var ids = circles.Keys;
		foreach (var id in ids)
		{
			result[id] = [];
		}

		for (var i = 0; i < ids.Count; i++)
		{
			var ci = ids[i];
			var a = circles[ci];
			for (var j = i + 1; j < ids.Count; ++j)
			{
				var cj = ids[j];
				var b = circles[cj];
				var d = CircleIntersection.Distance(a, b);

				if (d + b.Radius <= a.Radius + 1e-10)
				{
					result[cj].Add(ci);
				}
				else if (d + a.Radius <= b.Radius + 1e-10)
				{
					result[ci].Add(cj);
				}
			}
		}

		return result;
	}

	/// <summary>
	/// <c>computeTextCentres</c>: the text centre of each area, keyed by its sets joined with commas, with the circles
	/// that hold one of its sets whole left out of the exterior.
	/// </summary>
	public static JsObject<VennTextCentre> ComputeTextCentres(
		JsObject<VennCircleState> circles, IReadOnlyList<VennArea> areas, bool symmetricalTextCentre = false, Action? check = null)
	{
		var result = new JsObject<VennTextCentre>();
		var overlapped = GetOverlappingCircles(circles);
		for (var i = 0; i < areas.Count; ++i)
		{
			check?.Invoke();
			var area = areas[i].Sets;
			var areaIds = new JsObject<bool>();
			var exclude = new JsObject<bool>();

			foreach (var set in area)
			{
				areaIds[set] = true;
				foreach (var overlap in Get(overlapped, set))
				{
					exclude[overlap] = true;
				}
			}

			var interior = new List<VennCircleState>();
			var exterior = new List<VennCircleState>();
			foreach (var setId in circles.Keys)
			{
				if (areaIds.In(setId))
				{
					interior.Add(circles[setId]);
				}
				else if (!exclude.In(setId))
				{
					exterior.Add(circles[setId]);
				}
			}

			result[string.Join(',', area)] = ComputeTextCentre(interior, exterior, symmetricalTextCentre, check);
		}

		return result;
	}

	private static T Get<T>(JsObject<T> values, string key) =>
		values.TryGetValue(key, out var value)
			? value
			: throw new VennException($"Cannot read properties of undefined, the set {key}");
}
